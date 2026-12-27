using System.Numerics;
using ChokeAbo.Services;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;
using AethertekUI;
using AethertekUI.Dalamud;
using ChokeAbo.Ui;

namespace ChokeAbo.Windows;

public sealed class PopupCaptureWindow : Window
{
    private readonly MaterialWindowMotion windowMotion = new();
    private readonly MaterialWindowLock movementLock = new();
    private bool materialBackdropPending;
    private readonly Plugin plugin;
    private static readonly (string Id, string Caption, PopupCaptureKind Kind, MaterialIcon Icon)[] CaptureActions =
    [
        ("Start/Stop Retirement", "Retirement", PopupCaptureKind.Retirement, MaterialIcon.Play),
        ("Start/Stop Covering Selector", "Covering Selector", PopupCaptureKind.CoveringSelector, MaterialIcon.Person),
        ("Start/Stop Fledgling Selector", "Fledgling Selector", PopupCaptureKind.FledglingSelector, MaterialIcon.Egg),
        ("Start/Stop Adoption", "Adoption", PopupCaptureKind.Adoption, MaterialIcon.Home),
    ];

    public PopupCaptureWindow(Plugin plugin)
        : base("Choke-abo Popup Capture##ChokeAboPopupCapture")
    {
        this.plugin = plugin;
        Size = new Vector2(410, 248);
        SizeCondition = ImGuiCond.FirstUseEver;
    }

    public override void PreDraw()
    {
        var scale = MaterialTheme.Metrics.Scale;
        var widest = CaptureActions.Max(action => CaptureWidth(action.Id, action.Caption))
            + 2 * ImGui.GetStyle().WindowPadding.X + ImGui.GetStyle().ScrollbarSize;
        var minimumWidth = Math.Max(340, widest / scale);
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(minimumWidth, 198),
            MaximumSize = new Vector2(1500, 1000),
        };
        UiGui.ReserveTitleSpace(this, "Choke-abo \u2014 " + UiText.T("Popup Capture"), minimumWidth);
        windowMotion.Prepare(this, reducedMotion: !plugin.Configuration.UiStylingEnabled, roundedCorners: plugin.Configuration.UiStylingEnabled);
        materialBackdropPending = UiGui.PrepareMaterialBackdrop(plugin.Appearance.BackgroundEnabled);
        movementLock.Apply(this, plugin.Configuration.UiWindowsLocked);
    }

    public override void PostDraw()
    {
        movementLock.Restore(this);
        UiGui.RestoreMaterialBackdrop(ref materialBackdropPending);
        windowMotion.Restore(this);
        UiGui.PaintTitleWithImageAndStatus(this, "Choke-abo \u2014 " + UiText.T("Popup Capture"), status: plugin.TitlebarStatus);
    }

    public override void Draw()
    {
        UiGui.RestoreMaterialBackdrop(ref materialBackdropPending);
        plugin.Appearance.PrepareBackgroundOpacity(WindowName, ImGui.IsWindowAppearing());
        MaterialSkin.Backdrop();
        using var structuralBackgrounds = MaterialSkin.StructuralBackgroundStyle();
        windowMotion.DrawChrome();
        UiGui.TitleWithButtons("Choke-abo Popup Capture", "Choke-abo \u2014 " + UiText.T("Popup Capture"), this);

        var english = UiText.Current.Culture.TwoLetterISOLanguageName == "en";
        UiGui.TextWrapped(english ? "Start / stop capture" : "Popup Capture");
        using var controls = MaterialControls.Push(MaterialControlContext.Toolbar);
        var width = ImGui.GetContentRegionAvail().X;
        var cellWidth = MathF.Floor((width - ImGui.GetStyle().ItemSpacing.X) / 2);
        var paired = CaptureActions.All(action => CaptureWidth(action.Id, action.Caption) <= cellWidth);
        for (var index = 0; index < CaptureActions.Length; index++)
        {
            if (paired && index % 2 == 1)
                ImGui.SameLine();
            var (id, caption, kind, icon) = CaptureActions[index];
            if (UiGui.Button(id, new Vector2(paired ? cellWidth : -1, 0), icon, CaptureCaption(id, caption)))
                plugin.TogglePopupCapture(kind);
            if (ImGui.IsItemHovered())
                UiGui.SetTooltip(id);
        }

        ImGui.Separator();
        var folderWidth = UiGui.ButtonWidth("Open Folder", MaterialIcon.Folder);
        ImGui.SetCursorPosX(ImGui.GetCursorPosX() + Math.Max(0, ImGui.GetContentRegionAvail().X - folderWidth));
        if (UiGui.Button("Open Folder", icon: MaterialIcon.Folder))
            plugin.PopupCaptureRecorder.OpenFolder();
    }

    private static string CaptureCaption(string id, string caption)
        => UiText.Current.Culture.TwoLetterISOLanguageName == "en" ? caption : UiText.T(id);

    private static float CaptureWidth(string id, string caption)
        => MaterialText.Measure(CaptureCaption(id, caption)).X + 2 * ImGui.GetStyle().FramePadding.X
            + 28 * MaterialTheme.Metrics.Scale;
}
