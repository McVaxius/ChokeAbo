using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Numerics;
using AethertekUI;
using AethertekUI.Dalamud;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Windowing;
using Dalamud.Interface;
using Dalamud.Interface.ImGuiFileDialog;
using Dalamud.Interface.ManagedFontAtlas;

namespace ChokeAbo.Ui;

internal sealed class ChokeAppearance : IDisposable
{
    private readonly Plugin plugin;
    private MaterialTextHost? shapedText;
    private UiText text;
    private ChokeFonts? fonts;
    private MaterialTheme theme;
    private readonly Dictionary<Dalamud.Interface.Windowing.Window, AethertekUI.Dalamud.MaterialAppearanceTitleBar> appearanceTitleBars = new();
    private readonly MaterialWindowFold fontStatusMotion = new();
    private readonly MaterialWindowDecorations fontStatusDecorations = new();
    private readonly Dictionary<string, MaterialWindowOpacity> windowOpacities = new();
    private readonly MaterialOptions<string> languages = new(UiText.Languages.Select(l => new MaterialOption<string>(l.Code, l.Code, l.Name)).ToArray());
    private string appliedLanguage = "";
    private uint appliedAccent;
    private Vector3 accentDraft;
    private MaterialColorSettings colorDraft = new();
    private MaterialColorSettings? appliedColors;
    private MaterialColorSettings? appliedSavedColors;
    private int checkedGeneration = -1;
    private bool fontCoverageValid;
    private Exception? reportedLoadError;
    private Exception? fontCreationError;
    private bool retryFonts;
    private MaterialUiSoundPlayer? uiSoundPlayer;
    private bool appliedSoundsMuted = true;
    private readonly Dictionary<Window, TitleBarButton> soundTitleButtons = new();

    private readonly FileDialogManager imagePicker = new();
    private MaterialGlassRenderer? backgroundGlass;
    internal bool BackgroundEnabled => plugin.Configuration.UiStylingEnabled &&
        (colorDraft.HasBackgroundBlur(colorDraft.Mode) || colorDraft.Mode == MaterialColorMode.Glassmorphism && colorDraft.GlassBackground == MaterialGlassBackground.Image);

    private void Apply()
    {
        var language = UiText.Languages.Any(l => l.Code == plugin.Configuration.UiLanguage) ? plugin.Configuration.UiLanguage : "en";
        if (language != appliedLanguage)
        {
            ReleaseFonts();
            text.Dispose();
            text = new(language, PushFont);
            appliedLanguage = language;
        }
        var savedColors = plugin.Configuration.UiColors ?? new MaterialColorSettings();
        if (savedColors != appliedSavedColors)
        {
            colorDraft = savedColors;
            appliedSavedColors = savedColors;
        }
        if (theme is null || appliedAccent != (plugin.Configuration.UiAccentRgb & 0xFFFFFF) || colorDraft != appliedColors)
        {
            appliedAccent = plugin.Configuration.UiAccentRgb & 0xFFFFFF;
            appliedColors = colorDraft;
            theme = ChokePresentation.Theme(appliedAccent, colorDraft);
        theme.Feedback = PlayLcarsSound;
        if (!theme.IsLcars) uiSoundPlayer?.Stop();
            var rgb = ChokePresentation.Rgb(appliedAccent);
            accentDraft = new(rgb.X, rgb.Y, rgb.Z);
        }
        theme.HighlightContrastPercent = plugin.Configuration.UiHighlightContrastPercent;
        theme.Density = plugin.Configuration.UiCompact ? MaterialDensity.Compact : MaterialDensity.Standard;
        if (appliedSoundsMuted != plugin.Configuration.UiLcarsSoundsMuted)
        {
            appliedSoundsMuted = plugin.Configuration.UiLcarsSoundsMuted;
            if (appliedSoundsMuted) uiSoundPlayer?.Stop();
        }
    }

    internal void Draw(WindowSystem windows)
    {
        try { DrawCore(windows); }
        catch { backgroundGlass?.EndFrame(false); throw; }
    }

    private void DrawCore(WindowSystem windows)
    {
        Apply();
        if (!windows.Windows.Any(window => window.IsOpen))
        {
            ReleaseWindowResources();
            return;
        }
        shapedText ??= new(Plugin.TextureProvider);
        if (retryFonts)
            ReleaseFonts();
        if (fonts is null && fontCreationError is null)
        {
            try
            {
                var ranges = text.GlyphRanges();
                var atlas = Plugin.PluginInterface.UiBuilder.CreateFontAtlas(FontAtlasAutoRebuildMode.OnNewFrame, true, "ChokeAbo UI");
                fonts = new(atlas, ranges, appliedLanguage, Plugin.PluginInterface.AssemblyLocation.DirectoryName!);
            }
            catch (Exception ex)
            {
                fontCreationError = ex;
            }
        }
        using var resources = text.Enter();
        using var shaping = shapedText.Push();
        if (fonts is { Ready: true } && checkedGeneration != fonts.Generation)
        {
            checkedGeneration = fonts.Generation;
            fontCoverageValid = false;
            try
            {
                foreach (var role in Enum.GetValues<UiFontRole>())
                    shapedText.Renderer.CheckGlyphs(text.RequiredText, ChokePresentation.AtlasHeight(role) * ImGuiHelpers.GlobalScale);
                fonts.CheckGlyphs(text.RequiredText.Select(MaterialText.NativeGlyphText));
                var hindiLabel = UiText.Languages.Single(l => l.Code == "hi").Name;
                var hindiAvailable = true;
                foreach (var size in Enum.GetValues<UiFontRole>())
                    hindiAvailable &= shapedText.Renderer.TryCheckGlyphs([hindiLabel], ChokePresentation.AtlasHeight(size) * ImGuiHelpers.GlobalScale, out _);
                languages.Replace(UiText.Languages.Select(l => new MaterialOption<string>(l.Code, l.Code,
                    l.Code == "hi" && !hindiAvailable ? "Hindi (unavailable)" : l.Name,
                    l.Code == "hi" && !hindiAvailable)).ToArray());
                fontCoverageValid = true;
            }
            catch (Exception ex)
            {
                Plugin.Log.Error(ex, $"[ChokeAbo] UI glyph coverage failed for {appliedLanguage}, atlas generation {checkedGeneration}.");
            }
        }
        using var palette = MaterialTheme.Push(theme, ImGuiHelpers.GlobalScale,
            plugin.Configuration.UiStylingEnabled ? MaterialStyleMode.ColorsOnly : MaterialStyleMode.Native);
        using var chrome = plugin.Configuration.UiStylingEnabled ? MaterialWindowChrome.Push() : default;
        if (fonts is not { Ready: true } || checkedGeneration != fonts.Generation || !fontCoverageValid)
        {
            DisposeBackgroundGlass();
            var loadError = fontCreationError ?? fonts?.LoadException;
            if (loadError is not null && !ReferenceEquals(loadError, reportedLoadError))
            {
                Plugin.Log.Error(loadError, $"[ChokeAbo] UI font load failed for {appliedLanguage}.");
                reportedLoadError = loadError;
            }
            ImGui.SetNextWindowSize(new Vector2(460 * ImGuiHelpers.GlobalScale, 0));
            fontStatusMotion.PreDraw("Choke-abo##FontStatus", null, null, reducedMotion: !plugin.Configuration.UiStylingEnabled,
                prepareDecorations: plugin.Configuration.UiStylingEnabled ? fontStatusDecorations.Prepare : null);
            bool statusVisible;
            using (var backdrop = MaterialSkin.BackdropStyle())
                statusVisible = ImGui.Begin("Choke-abo##FontStatus", ImGuiWindowFlags.AlwaysAutoResize |
                    (plugin.Configuration.UiWindowsLocked ? ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoResize : ImGuiWindowFlags.None));
            try
            {
                if (statusVisible)
                {
                    MaterialSkin.Backdrop();
                    if (plugin.Configuration.UiStylingEnabled) fontStatusDecorations.Paint();
                    var failed = loadError is not null || fonts is { Ready: true } && checkedGeneration == fonts.Generation;
                    ImGui.TextWrapped(failed ? "UI fonts failed to load. See the plugin log." : "Loading UI fonts...");
                    if (failed && ImGui.Button("Retry fonts"))
                        retryFonts = true;
                    if (failed && appliedLanguage != "en" && ImGui.Button("Use English"))
                    {
                        plugin.Configuration.UiLanguage = "en";
                        plugin.Configuration.Save();
                    }
                }
            }
            finally
            {
                ImGui.End();
                if (plugin.Configuration.UiStylingEnabled) fontStatusDecorations.Paint();
                fontStatusMotion.PostDraw();
                ApplyWindowOpacity("Choke-abo##FontStatus");
            }
            return;
        }
        var blur = plugin.Configuration.UiStylingEnabled && colorDraft.HasBackgroundBlur(colorDraft.Mode);
        var image = plugin.Configuration.UiStylingEnabled && colorDraft.Mode == MaterialColorMode.Glassmorphism &&
            colorDraft.GlassBackground == MaterialGlassBackground.Image;
        if (blur || image)
        {
            backgroundGlass ??= new(Plugin.PluginInterface, Plugin.Log);
            backgroundGlass.BeginFrame(blur, image);
            backgroundGlass.ConfigureImage(Plugin.TextureProvider, image, colorDraft.GlassImagePath);
        }
        else
        {
            DisposeBackgroundGlass();
        }
        var restoreBackground = blur || image
            ? windows.Windows.Where(window => (window.Flags & ImGuiWindowFlags.NoBackground) == 0).ToArray()
            : Array.Empty<Window>();
        var completed = false;
        using (MaterialSkin.PushBackgroundRenderer(blur || image ? backgroundGlass : null, blur, colorDraft.BackgroundBlurPercent / 100f))
        {
            try
            {
                using var style = new MaterialStyleScope();
                var s = ImGuiHelpers.GlobalScale;
                if (plugin.Configuration.UiStylingEnabled)
                {
                    style.Style(ImGuiStyleVar.WindowPadding, new Vector2(plugin.Configuration.UiCompact ? 12 : 20) * s);
                    style.Style(ImGuiStyleVar.ItemSpacing, new Vector2(plugin.Configuration.UiCompact ? 8 : 12, plugin.Configuration.UiCompact ? 5 : 10) * s);
                    style.Style(ImGuiStyleVar.FramePadding, new Vector2(plugin.Configuration.UiCompact ? 10 : 14, plugin.Configuration.UiCompact ? 4 : 7) * s);
                    style.Style(ImGuiStyleVar.CellPadding, new Vector2(plugin.Configuration.UiCompact ? 6 : 10, plugin.Configuration.UiCompact ? 4 : 8) * s);
                    style.Style(ImGuiStyleVar.FrameRounding, 4 * s);
                    style.Style(ImGuiStyleVar.ChildRounding, 4 * s);
                    if (ChokePresentation.IsMaterial) style.Color(ImGuiCol.ChildBg, Vector4.Zero);
                }
                using var body = fonts.Push(UiFontRole.Body);
                PrepareAppearanceTitleBars(windows);
                foreach (var window in windows.Windows) window.AllowBackgroundBlur = false;
                foreach (var window in restoreBackground) window.Flags |= ImGuiWindowFlags.NoBackground;
                windows.Draw();
                foreach (var (window, titlebar) in appearanceTitleBars)
                {
                    PrepareBackgroundOpacity(window.WindowName);
                    titlebar.DrawPopups();
                }
                foreach (var window in windows.Windows)
                    if (window.IsOpen) ApplyWindowOpacity(window.WindowName);
                completed = true;
            }
            finally
            {
                foreach (var window in restoreBackground) window.Flags &= ~ImGuiWindowFlags.NoBackground;
                backgroundGlass?.EndFrame((blur || image) && completed);
            }
        }
        using (fonts.Push(UiFontRole.Body)) imagePicker.Draw();
    }

    internal void DrawSelector()
    {
        using var controls = MaterialControls.Push(ChokePresentation.Controls());
        DrawTitleBarColour();
        ImGui.Spacing();
        var language = appliedLanguage;
        if (!MaterialAppearanceSelector.DrawLanguage("appearance", ref language, languages, 140)) return;
        plugin.Configuration.UiLanguage = language;
        plugin.Configuration.Save();
    }

    internal float LanguageWidth()
    {
        var controls = ChokePresentation.Controls();
        return Math.Max(140 * MaterialTheme.Metrics.Scale, MathF.Ceiling(MaterialText.Measure(languages.LabelFor(appliedLanguage)).X
            + controls.Height + 3 * controls.Gap + Math.Min(controls.IconSize, controls.Height)));
    }

    internal void DrawAccentSelector()
    {
        using var controls = MaterialControls.Push(ChokePresentation.Controls());
        if (!MaterialAppearanceSelector.DrawAccent("appearance", ref accentDraft,
            new(UiText.T("Color"), UiText.T("Language"), UiText.T("Teal"), UiText.T("Blue"), UiText.T("Pink"), UiText.T("Custom RGB")))) return;
        plugin.Configuration.UiAccentRgb = ((uint)Math.Clamp((int)MathF.Round(accentDraft.X * 255), 0, 255) << 16)
            | ((uint)Math.Clamp((int)MathF.Round(accentDraft.Y * 255), 0, 255) << 8) | (uint)Math.Clamp((int)MathF.Round(accentDraft.Z * 255), 0, 255);
        plugin.Configuration.Save();
    }

    internal void DrawLanguageSelector()
    {
        var language = appliedLanguage;
        using var controls = MaterialControls.Push(ChokePresentation.Controls());
        if (!MaterialAppearanceSelector.DrawLanguage("appearance", ref language, languages, 140)) return;
        plugin.Configuration.UiLanguage = language;
        plugin.Configuration.Save();
    }

    internal ChokeAppearance(Plugin plugin)
    {
        this.plugin = plugin;
        appliedLanguage = UiText.Languages.Any(l => l.Code == plugin.Configuration.UiLanguage) ? plugin.Configuration.UiLanguage : "en";
        text = new(appliedLanguage, PushFont);
        appliedAccent = plugin.Configuration.UiAccentRgb & 0xFFFFFF;
        colorDraft = plugin.Configuration.UiColors ?? new MaterialColorSettings();
        appliedSavedColors = appliedColors = colorDraft;
        theme = ChokePresentation.Theme(appliedAccent, colorDraft);
        theme.Feedback = PlayLcarsSound;
        if (!theme.IsLcars) uiSoundPlayer?.Stop();
        var rgb = ChokePresentation.Rgb(appliedAccent);
        accentDraft = new(rgb.X, rgb.Y, rgb.Z);
        Plugin.PluginInterface.UiBuilder.ResizeBuffers += ReleaseBackgroundResources;
    }
    private IDisposable PushFont(UiFontRole role) => fonts!.Push(role);
    // These two callers render game-owned DTR text, outside the ImGui shaping host.
    internal string Label(string english) => text.Language == "hi" ? english : text.Label(english);
    internal string Format(string english, params object?[] args) => text.Language == "hi"
        ? string.Format(System.Globalization.CultureInfo.InvariantCulture, english, args) : text.Format(english, args);

    private void ReleaseBackgroundResources() => backgroundGlass?.ReleaseResources();

    private void DisposeBackgroundGlass()
    {
        backgroundGlass?.Dispose();
        backgroundGlass = null;
    }

    private void ReleaseWindowResources()
    {
        if (fonts is null && shapedText is null && fontCreationError is null) return;
        imagePicker.Reset();
        DisposeBackgroundGlass();
        uiSoundPlayer?.Dispose();
        uiSoundPlayer = null;
        ReleaseFonts();
        shapedText?.Dispose();
        shapedText = null;
    }

    private void ReleaseFonts()
    {
        fonts?.Dispose();
        fonts = null;
        checkedGeneration = -1;
        fontCoverageValid = false;
        reportedLoadError = null;
        fontCreationError = null;
        retryFonts = false;
    }

    private bool LcarsActive => plugin.Configuration.UiStylingEnabled && plugin.Configuration.UiColors?.Mode == MaterialColorMode.Lcars;

    internal bool TryApplyCommand(string arguments)
    {
        switch (arguments.Trim().ToLowerInvariant())
        {
            case "lock": plugin.Configuration.UiWindowsLocked = true; break;
            case "unlock": plugin.Configuration.UiWindowsLocked = false; break;
            case "style": case "styling": SetStyling(!plugin.Configuration.UiStylingEnabled); return true;
            case "style on": case "styling on": SetStyling(true); return true;
            case "style off": case "styling off": SetStyling(false); return true;
            default: return false;
        }
        plugin.Configuration.Save();
        return true;
    }

    private void SetStyling(bool enabled)
    {
        plugin.Configuration.UiStylingEnabled = enabled;
        if (!enabled) uiSoundPlayer?.Stop();
        plugin.Configuration.Save();
    }

    internal void PrepareBackgroundOpacity(string windowName, bool appearing = false)
    {
        if (backgroundGlass == null) return;
        var owner = ImGuiP.FindWindowByName(windowName);
        appearing |= !owner.IsNull && owner.Appearing;
        backgroundGlass.Opacity = !plugin.Configuration.UiTransparencyEnabled ? 1 : appearing || !windowOpacities.TryGetValue(windowName, out var opacity)
            ? plugin.Configuration.UiWindowOpacityPercent / 100f : opacity.CurrentOpacity;
    }



    private void PlayLcarsSound(MaterialUiSoundCue cue)
    {
        if (!LcarsActive || plugin.Configuration.UiLcarsSoundsMuted) return;
        (uiSoundPlayer ??= new MaterialUiSoundPlayer()).TryPlay(cue);
    }

    internal void SetLcarsSounds(bool enabled)
    {
        plugin.Configuration.UiLcarsSoundsMuted = !enabled;
        if (!enabled) uiSoundPlayer?.Stop();
        plugin.Configuration.Save();
    }

    private void DrawLcarsSounds()
    {
        MaterialSettings.Section(UiText.T("LCARS UI sounds"));
        ImGui.BeginDisabled(!LcarsActive);
        try
        {
            var enabled = !plugin.Configuration.UiLcarsSoundsMuted;
            if (UiGui.Checkbox("UI sounds", ref enabled)) SetLcarsSounds(enabled);
            UiGui.TextWrapped("Custom UI tones. The titlebar speaker toggles the same setting.");
            ImGui.BeginDisabled(plugin.Configuration.UiLcarsSoundsMuted);
            try
            {
                var activeTheme = MaterialTheme.Current;
                var feedback = activeTheme.Feedback;
                bool preview;
                try { activeTheme.Feedback = null; preview = UiGui.Button("Preview sound"); }
                finally { activeTheme.Feedback = feedback; }
                MaterialLcars.Feedback(preview, MaterialUiSoundCue.Preview);
            }
            finally { ImGui.EndDisabled(); }
            if (uiSoundPlayer?.Error is not null) UiGui.TextWrapped("Audio output is unavailable.");
        }
        finally { ImGui.EndDisabled(); }
        if (!LcarsActive) UiGui.TextDisabled("Select LCARS to use UI sounds.");
        else if (plugin.Configuration.UiLcarsSoundsMuted) UiGui.TextDisabled("Turn on UI sounds to preview.");
    }

    public void Dispose()
    {
        Plugin.PluginInterface.UiBuilder.ResizeBuffers -= ReleaseBackgroundResources;
        ReleaseWindowResources();
        text.Dispose();
    }

    private void ApplyWindowOpacity(string windowName)
    {
        if (!windowOpacities.TryGetValue(windowName, out var opacity))
            windowOpacities.Add(windowName, opacity = new MaterialWindowOpacity());
        opacity.Apply(windowName, plugin.Configuration.UiWindowOpacityPercent / 100f,
            plugin.Configuration.UiTransparencyEnabled, plugin.Configuration.UiAutoFade,
            plugin.Configuration.UiFadedOpacityPercent / 100f, plugin.Configuration.UiUnfocusedDelaySeconds);
    }

    internal void DrawTransparencyToggle()
    {
        var enabled = plugin.Configuration.UiTransparencyEnabled;
        if (UiGui.Checkbox("Transparency##MainWindow", ref enabled))
        { plugin.Configuration.UiTransparencyEnabled = enabled; plugin.Configuration.Save(); }
    }

    internal void DrawWindowAppearanceSettings()
    {
        if (!MaterialText.CollapsingHeader(UiText.T("Window appearance") + "###UiWindowAppearance")) return;
        var styling = plugin.Configuration.UiStylingEnabled;
        if (MaterialSelection.Checkbox("UI styling", UiText.T("UI styling"), ref styling, Math.Max(1, ImGui.GetContentRegionAvail().X))) SetStyling(styling);
        var locked = plugin.Configuration.UiWindowsLocked;
        if (MaterialSelection.Checkbox("Lock window movement and resizing", UiText.T("Lock window movement and resizing"), ref locked, Math.Max(1, ImGui.GetContentRegionAvail().X)))
        { plugin.Configuration.UiWindowsLocked = locked; plugin.Configuration.Save(); }
        var showTitlebarStatus = plugin.Configuration.UiShowTitlebarStatus;
        if (UiGui.Checkbox(UiText.T("Show titlebar status") + "###UiShowTitlebarStatus", ref showTitlebarStatus))
        { plugin.Configuration.UiShowTitlebarStatus = showTitlebarStatus; plugin.Configuration.Save(); }
        var detailedTitlebarStatus = plugin.Configuration.UiDetailedTitlebarStatus;
        if (UiGui.Checkbox(UiText.T("Detailed titlebar status") + "###UiDetailedTitlebarStatus", ref detailedTitlebarStatus))
        { plugin.Configuration.UiDetailedTitlebarStatus = detailedTitlebarStatus; plugin.Configuration.Save(); }
        var compact = plugin.Configuration.UiCompact;
        if (UiGui.Checkbox("Compact mode", ref compact))
        { plugin.Configuration.UiCompact = compact; plugin.Configuration.Save(); }
        DrawSelector();
        var compactVisible = plugin.Configuration.UiCompactVisibleOnMainWindow;
        if (UiGui.Checkbox("Compact visible on main window", ref compactVisible))
        { plugin.Configuration.UiCompactVisibleOnMainWindow = compactVisible; plugin.Configuration.Save(); }
        var transparencyVisible = plugin.Configuration.UiTransparencyVisibleOnMainWindow;
        if (UiGui.Checkbox("Transparency visible on main window", ref transparencyVisible))
        { plugin.Configuration.UiTransparencyVisibleOnMainWindow = transparencyVisible; plugin.Configuration.Save(); }
        var languageVisible = plugin.Configuration.UiLanguageVisibleOnMainWindow;
        if (UiGui.Checkbox("Language visible on main window", ref languageVisible))
        { plugin.Configuration.UiLanguageVisibleOnMainWindow = languageVisible; plugin.Configuration.Save(); }
        DrawTransparencySettings();
        DrawLcarsSounds();
    }

    private void PrepareAppearanceTitleBars(Dalamud.Interface.Windowing.WindowSystem windows)
    {
        foreach (var window in windows.Windows.OfType<Dalamud.Interface.Windowing.Window>())
        {
            if ((window.Flags & ImGuiWindowFlags.NoTitleBar) != 0) continue;
            if (!appearanceTitleBars.ContainsKey(window))
            {
                var actions = AethertekUI.Dalamud.MaterialAppearanceTitleBar.Register(window,
                    () => new(UiText.T("Language"), UiText.T("Compact mode"), UiText.T("Transparency"), UiText.T("Color")),
                    DrawLanguageSelector,
                    () => { plugin.Configuration.UiCompact = !plugin.Configuration.UiCompact; plugin.Configuration.Save(); },
                    DrawTransparencySettings, DrawTitleBarColour,
                    () => window is global::ChokeAbo.Windows.MainWindow
                        ? new(plugin.Configuration.UiLanguageVisibleOnMainWindow, plugin.Configuration.UiCompactVisibleOnMainWindow,
                            plugin.Configuration.UiTransparencyVisibleOnMainWindow, true)
                        : new(true, true, true, true));
                actions.RegisterWindowControls(() => SetStyling(!plugin.Configuration.UiStylingEnabled),
                    () => UiText.T(plugin.Configuration.UiStylingEnabled ? "Use native UI" : "Use styled UI"),
                    () => { plugin.Configuration.UiWindowsLocked = !plugin.Configuration.UiWindowsLocked; plugin.Configuration.Save(); },
                    () => UiText.T(plugin.Configuration.UiWindowsLocked ? "Unlock windows" : "Lock windows"));
                appearanceTitleBars.Add(window, actions);
            }
            appearanceTitleBars[window].RefreshVisibility();
            appearanceTitleBars[window].SetLcarsIcons(LcarsActive);
            if (!soundTitleButtons.TryGetValue(window, out var sound))
            {
                sound = new TitleBarButton
                {
                    Priority = (int)Math.Max(int.MinValue + 1L, window.TitleBarButtons.Select(static button => (long)button.Priority).DefaultIfEmpty(0).Min() - 1),
                    IconOffset = new(2, 1),
                    Click = mouse => { if (mouse == ImGuiMouseButton.Left && LcarsActive) SetLcarsSounds(plugin.Configuration.UiLcarsSoundsMuted); },
                    ShowTooltip = () => MaterialText.SetTooltip(UiText.T(plugin.Configuration.UiLcarsSoundsMuted ? "UI sounds muted" : "UI sounds on")),
                };
                soundTitleButtons.Add(window, sound);
            }
            sound.Icon = plugin.Configuration.UiLcarsSoundsMuted ? FontAwesomeIcon.VolumeMute : FontAwesomeIcon.VolumeUp;
            if (LcarsActive && !window.TitleBarButtons.Contains(sound)) window.TitleBarButtons.Add(sound);
            else if (!LcarsActive) window.TitleBarButtons.Remove(sound);
        }
    }

    private void DrawTitleBarColour()
    {
        var contrast = plugin.Configuration.UiHighlightContrastPercent;
        MaterialText.Text(UiText.T("Highlight contrast"), System.Math.Max(1f, ImGui.GetContentRegionAvail().X));
        ImGui.SetNextItemWidth(MaterialLayout.FitNextItemWidth(280 * MaterialTheme.Metrics.Scale, 120 * MaterialTheme.Metrics.Scale));
        var changed = false;
        using (var field = MaterialSkin.NativeFieldStyle())
        {
            if (ImGui.SliderInt("##UiHighlightContrastPercent", ref contrast, 0, 100, "%d%%", ImGuiSliderFlags.AlwaysClamp))
                plugin.Configuration.UiHighlightContrastPercent = contrast;
            changed = ImGui.IsItemDeactivatedAfterEdit();
        }
        MaterialText.Text(UiText.T("Makes controls and selection states more distinct."), System.Math.Max(1f, ImGui.GetContentRegionAvail().X));
        ImGui.Spacing();
        changed |= MaterialAppearanceSelector.DrawColors("appearance", ref colorDraft, ref accentDraft,
                new(UiText.T("Color"), UiText.T("Language"), UiText.T("Teal"), UiText.T("Blue"), UiText.T("Pink"), UiText.T("Custom RGB")),
                new(UiText.T("Auto"), UiText.T("Picker"), UiText.T("Default"), UiText.T("Background, controls and text follow your theme."),
                    UiText.T("Theme colour"), UiText.T("Choose each colour independently."), UiText.T("Background"), UiText.T("Controls"),
                    UiText.T("Text"), UiText.T("Aa  Preview text"), UiText.T("Control"),
                    UiText.T("Switch to Picker to set each colour yourself."), UiText.T("Switch back to Auto to use the automatic theme."))
                    {
                        Lcars = UiText.T("LCARS"), LcarsHelp = UiText.T("LCARS panels, bars and controls"),
                        Glassmorphism = UiText.T("Glassmorphism"), Spatial = UiText.T("Spatial"), Cyberpunk = UiText.T("Cyberpunk"),
                        LcarsBar1 = UiText.T("LCARS bar 1"), LcarsBar2 = UiText.T("LCARS bar 2"), LcarsBar3 = UiText.T("LCARS bar 3"),
                        Reset = UiText.T("Reset"), ResetColors = UiText.T("Reset colours"),
                        Animation = UiText.T("Animation"), AnimationSpeed = UiText.T("Animation speed (0.1–10x; default 1x)"),
                        WaveColors = UiText.T("Wave colours"), GlassWave1 = UiText.T("Wave colour 1"),
                        GlassWave2 = UiText.T("Wave colour 2"), GlassWave3 = UiText.T("Wave colour 3"),
                        ResetWaveColors = UiText.T("Reset wave colours"),
                        BackgroundMode = UiText.T("Background mode"), Waves = UiText.T("Waves"), Lights = UiText.T("Lights"), Image = UiText.T("Image"),
                        LightEffect = UiText.T("Light effect"), AmbientGlows = UiText.T("Ambient glows"), SweepingBeams = UiText.T("Sweeping beams"),
                        PointerGlow = UiText.T("Mouse-following glow"), ImageFile = UiText.T("Image file"), BrowseImage = UiText.T("Browse..."),
                        LoadImage = UiText.T("Load image"), ImageHelp = UiText.T("The image fills the window. Blur (%) applies to the image."),
                        LightColors = UiText.T("Light colours"), GlassLight1 = UiText.T("Light colour 1"), GlassLight2 = UiText.T("Light colour 2"),
                        GlassLight3 = UiText.T("Light colour 3"), ResetLightColors = UiText.T("Reset light colours"),
                        BackgroundBlur = UiText.T("Background blur"), BlurPercent = UiText.T("Blur (%)"),
                    }, new MaterialColorSettings(), MaterialColorSettings.Rgb(ChokePresentation.ReferenceAccent),
                BrowseImage, plugin.Configuration.UiCompact ? 298 : 316);
        if (changed)
        {
            plugin.Configuration.UiColors = colorDraft;
            plugin.Configuration.UiAccentRgb = MaterialColorSettings.ToRgb(accentDraft);
            plugin.Configuration.Save();
        }
        DrawScreenshotPause("colour");
        if (backgroundGlass?.ImageProblem is { } problem) UiGui.TextWrapped(problem);
    }

    private void BrowseImage()
        => imagePicker.OpenFileDialog(UiText.T("Choose background image") + "###ChokeAboBackgroundImagePicker",
            UiText.T("Images") + "{.png,.jpg,.jpeg,.bmp,.gif,.webp,.tif,.tiff,.dds,.tga},.*", (accepted, path) =>
            {
                if (!accepted) return;
                var previous = plugin.Configuration.UiColors?.GlassImagePath;
                plugin.Configuration.UiColors = colorDraft = colorDraft with { GlassImagePath = path };
                if (path != previous) plugin.Configuration.Save();
            });

    private void DrawScreenshotPause(string id)
    {
        var paused = backgroundGlass?.ScreenshotsPaused == true;
        if (!paused && colorDraft.Mode == MaterialColorMode.Glassmorphism && colorDraft.GlassBackground == MaterialGlassBackground.Image)
        { UiGui.TextWrapped("Image backgrounds remain visible to screenshots."); return; }
        ImGui.PushID(id);
        ImGui.BeginDisabled(!paused && backgroundGlass?.CanPauseForScreenshots != true);
        try
        {
            if (MaterialSelection.Checkbox("##pause-backdrop", UiText.T("Pause backdrop for screenshots"), ref paused,
                Math.Max(1, ImGui.GetContentRegionAvail().X))) backgroundGlass?.TrySetScreenshotsPaused(paused);
        }
        finally { ImGui.EndDisabled(); ImGui.PopID(); }
    }

    private void DrawTransparencySettings()
    {
        DrawScreenshotPause("transparency");
        var enabled = plugin.Configuration.UiTransparencyEnabled;
        if (UiGui.Checkbox("Transparency", ref enabled))
        { plugin.Configuration.UiTransparencyEnabled = enabled; plugin.Configuration.Save(); }
        MaterialText.Text(UiText.T("Opacity (%)"));
        ImGui.SetNextItemWidth(MaterialLayout.FitNextItemWidth(160 * MaterialTheme.Metrics.Scale, 80 * MaterialTheme.Metrics.Scale));
        var normalOpacity = plugin.Configuration.UiWindowOpacityPercent;
        using (var field = MaterialSkin.NativeFieldStyle())
            if (ImGui.InputInt("##UiWindowOpacityPercent", ref normalOpacity))
            { plugin.Configuration.UiWindowOpacityPercent = normalOpacity; plugin.Configuration.Save(); }
        var autoFade = plugin.Configuration.UiAutoFade;
        if (UiGui.Checkbox("Auto-fade when unfocused", ref autoFade))
        { plugin.Configuration.UiAutoFade = autoFade; plugin.Configuration.Save(); }
        ImGui.BeginDisabled(!autoFade);
        MaterialText.Text(UiText.T("Unfocused opacity (%)"));
        ImGui.SetNextItemWidth(MaterialLayout.FitNextItemWidth(160 * MaterialTheme.Metrics.Scale, 80 * MaterialTheme.Metrics.Scale));
        var fadedOpacity = plugin.Configuration.UiFadedOpacityPercent;
        using (var field = MaterialSkin.NativeFieldStyle())
            if (ImGui.InputInt("##UiFadedOpacityPercent", ref fadedOpacity))
            { plugin.Configuration.UiFadedOpacityPercent = fadedOpacity; plugin.Configuration.Save(); }
        MaterialText.Text(UiText.T("Unfocused delay (seconds)"));
        ImGui.SetNextItemWidth(MaterialLayout.FitNextItemWidth(160 * MaterialTheme.Metrics.Scale, 80 * MaterialTheme.Metrics.Scale));
        var delay = plugin.Configuration.UiUnfocusedDelaySeconds;
        using (var field = MaterialSkin.NativeFieldStyle())
            if (ImGui.InputInt("##UiUnfocusedDelaySeconds", ref delay))
            { plugin.Configuration.UiUnfocusedDelaySeconds = delay; plugin.Configuration.Save(); }
        ImGui.EndDisabled();
    }
}
