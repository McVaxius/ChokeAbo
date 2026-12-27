using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Windowing;
using ChokeAbo.Services;
using Lumina.Excel.Sheets;
using AethertekUI;
using AethertekUI.Dalamud;
using ChokeAbo.Ui;

namespace ChokeAbo.Windows;

public sealed class MainWindow : Window, IDisposable
{
    private readonly MaterialWindowMotion windowMotion = new();
    private readonly MaterialWindowLock movementLock = new();
    private bool materialBackdropPending;
    private readonly Plugin plugin;
    private readonly ChocoboStatsService chocoboStatsService;
    private TargetCycleStatus? progressionStatus;
    private IReadOnlyList<ChocoboInventoryForm> breedingStock = Array.Empty<ChocoboInventoryForm>();
    private DateTime nextProgressionRefreshUtc;
    private ulong progressionContentId;
    private StockCleanupPreview? stockCleanupPreview;
    private bool[] stockCleanupSelected = [];
    private bool cleanupFledglings = true;
    private bool cleanupRetired = true;
    private bool cleanupPermissions;

    public MainWindow(Plugin plugin, ChocoboStatsService chocoboStatsService)
        : base($"{PluginInfo.DisplayName}##Main")
    {
        this.plugin = plugin;
        this.chocoboStatsService = chocoboStatsService;
        Flags |= ImGuiWindowFlags.HorizontalScrollbar;
        Size = new Vector2(1120, 880);
        SizeCondition = ImGuiCond.FirstUseEver;
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(640f, 440f),
            MaximumSize = new Vector2(1500f, 1300f),
        };
        TitleBarButtons.Add(new()
        {
            Icon = FontAwesomeIcon.Cog, Priority = 0, IconOffset = new(2, 1),
            Click = button => { if (button == ImGuiMouseButton.Left) plugin.ToggleConfigUi(); },
            ShowTooltip = () => MaterialText.SetTooltip(UiText.T("Settings")),
        });
        TitleBarButtons.Add(new()
        {
            Icon = FontAwesomeIcon.PlayCircle, Priority = -10, IconOffset = new(2, 1),
            Click = button => { if (button == ImGuiMouseButton.Left) RunProgressionCommandFromUi("resume"); },
            ShowTooltip = () => ShowProgressionTitleTooltip("Resume"),
        });
        TitleBarButtons.Add(new()
        {
            Icon = FontAwesomeIcon.Pause, Priority = -20, IconOffset = new(2, 1),
            Click = button => { if (button == ImGuiMouseButton.Left) RunProgressionCommandFromUi("pause"); },
            ShowTooltip = () => ShowProgressionTitleTooltip("Pause"),
        });
        TitleBarButtons.Add(new()
        {
            Icon = FontAwesomeIcon.StopCircle, Priority = -30, IconOffset = new(2, 1),
            Click = button => { if (button == ImGuiMouseButton.Left) StopProgressionFromUi(); },
            ShowTooltip = () => ShowProgressionTitleTooltip("Stop"),
        });
        TitleBarButtons.Add(new()
        {
            Icon = FontAwesomeIcon.Play, Priority = -40, IconOffset = new(2, 1),
            Click = button => { if (button == ImGuiMouseButton.Left) plugin.StartFullCycle(); },
            ShowTooltip = () => MaterialText.SetTooltip(UiText.T("Run Full Cycle") + "\n" + UiText.T(plugin.CleanupStatusText)),
        });
        TitleBarButtons.Add(new()
        {
            Icon = FontAwesomeIcon.Stop, Priority = -50, IconOffset = new(2, 1),
            Click = button => { if (button == ImGuiMouseButton.Left) plugin.StopAutomation(); },
            ShowTooltip = () => MaterialText.SetTooltip(UiText.T("Stop") + "\n" + UiText.T("Manual training and feed purchases") + "\n" + UiText.T(plugin.CleanupStatusText)),
        });
    }

    public void Dispose()
    {
    }

    public override void PreDraw()
    {
        UiGui.ReserveTitleSpace(this, $"{PluginInfo.DisplayName} v{typeof(Plugin).Assembly.GetName().Version}", 640);
        windowMotion.Prepare(this, reducedMotion: !plugin.Configuration.UiStylingEnabled, roundedCorners: plugin.Configuration.UiStylingEnabled);
        materialBackdropPending = UiGui.PrepareMaterialBackdrop(plugin.Appearance.BackgroundEnabled);
        movementLock.Apply(this, plugin.Configuration.UiWindowsLocked);
    }

    public override void PostDraw()
    {
        movementLock.Restore(this);
        UiGui.RestoreMaterialBackdrop(ref materialBackdropPending);
        windowMotion.Restore(this);
        UiGui.PaintTitleWithImageAndStatus(this, PluginInfo.DisplayName + " v" + (typeof(Plugin).Assembly.GetName().Version?.ToString() ?? "0.0.0.0"), status: plugin.TitlebarStatus);
    }

    public override void Draw()
    {
        UiGui.RestoreMaterialBackdrop(ref materialBackdropPending);
        plugin.Appearance.PrepareBackgroundOpacity(WindowName, ImGui.IsWindowAppearing());
        MaterialSkin.Backdrop();
        using var structuralBackgrounds = MaterialSkin.StructuralBackgroundStyle();
        windowMotion.DrawChrome();
        var cfg = plugin.Configuration;
        DrawPresentation(chocoboStatsService.Snapshot, chocoboStatsService.BuildProjection(cfg),
            chocoboStatsService.BuildPurchasePlan(cfg), ChocoboStatsService.GetPlannedTrainingCount(cfg));
    }

    internal void DrawPresentation(ChocoboTrainingSnapshot snapshot, ChocoboTrainingSnapshot projected, FeedPurchasePlan purchasePlan, int plannedSessions)
    {
        var cfg = plugin.Configuration;

        using var controls = MaterialControls.Push(MaterialControlContext.Toolbar);

        var enabled = cfg.PluginEnabled;
        if (UiGui.Checkbox("Enabled", ref enabled))
        {
            cfg.PluginEnabled = enabled;
            cfg.Save();
            plugin.UpdateDtrBar();
        }

        UiGui.SameLineIfFits(UiGui.CheckboxWidth("DTR Bar"));
        var dtr = cfg.DtrBarEnabled;
        if (UiGui.Checkbox("DTR Bar", ref dtr))
        {
            cfg.DtrBarEnabled = dtr;
            cfg.Save();
            plugin.UpdateDtrBar();
        }

        UiGui.SameLineIfFits(UiGui.ButtonWidth("Settings", MaterialIcon.Settings));
        if (UiGui.Button("Settings", icon: MaterialIcon.Settings))
            plugin.ToggleConfigUi();

        UiGui.SameLineIfFits(UiGui.ButtonWidth("Refresh Chocobo Data", MaterialIcon.Refresh));
        if (UiGui.Button("Refresh Chocobo Data", icon: MaterialIcon.Refresh))
            chocoboStatsService.RequestRefresh();

        UiGui.SameLineIfFits(UiGui.ButtonWidth("Status to chat", MaterialIcon.Info));
        if (UiGui.Button("Status to chat", icon: MaterialIcon.Info))
            plugin.PrintStatus(BuildStatusLine(snapshot, plannedSessions));

        UiGui.SameLineIfFits(UiGui.ButtonWidth("Ko-fi", MaterialIcon.Heart));
        if (UiGui.Button("Ko-fi", icon: MaterialIcon.Heart))
            Process.Start(new ProcessStartInfo { FileName = PluginInfo.SupportUrl, UseShellExecute = true });
        if (ImGui.IsItemHovered())
            UiGui.SetTooltip("Support on Ko-fi");

        DrawProgressionOverview(snapshot);
        ImGui.Spacing();
        var planSummary = UiText.F("Planned trainings this cycle: {0}", plannedSessions);
        if (snapshot.IsLoaded)
            planSummary += "  ·  " + UiText.F("Session cap: {0}", snapshot.SessionsAvailable);
        if (!UiGui.CollapsingHeader("Manual training and feed purchases", planSummary))
            return;

        if (snapshot.IsLoaded && plannedSessions > snapshot.SessionsAvailable)
        {
            UiGui.TextColored(
                new Vector4(1.0f, 0.70f, 0.35f, 1.0f),
                UiText.Interpolated($"Planned trainings exceed sessions available: {plannedSessions}/{snapshot.SessionsAvailable}. Extra planned trainings will not fit this cycle."));
        }

        using (var training = new ChokePanel("##TrainingPresentation", padding: 10))
            if (training.Visible)
                DrawPlanEditor(cfg, snapshot, projected, purchasePlan);

        using (var purchase = new ChokePanel("##PurchasePresentation", padding: 10))
            if (purchase.Visible)
                DrawPurchasePlan(purchasePlan);
    }

    private void RunProgressionCommandFromUi(string action)
    {
        if (Plugin.PlayerState.ContentId != 0)
            Plugin.CommandManager.ProcessCommand("/vmx chocobo " + action);
    }

    private void StopProgressionFromUi()
    {
        if (Plugin.PlayerState.ContentId == 0) return;
        if (plugin.CharacterStateService.GetCurrent().ExecutionOwner == BreedingExecutionOwner.Target)
            RunProgressionCommandFromUi("stop");
        else plugin.StopAutomation();
    }

    private void ShowProgressionTitleTooltip(string action)
        => MaterialText.SetTooltip(UiText.T(action) + "\n" + UiText.T("Chocobo progression") + "\n" + UiText.T(
            Plugin.PlayerState.ContentId == 0 ? "Log into a character to see chocobo progression." : plugin.BreedingService.StatusText));

    private void DrawProgressionOverview(ChocoboTrainingSnapshot snapshot)
    {
        var contentId = Plugin.PlayerState.ContentId;
        var now = DateTime.UtcNow;
        if (contentId == 0)
        {
            UiGui.TextDisabled("Log into a character to see chocobo progression.");
            return;
        }
        if (contentId != progressionContentId || now >= nextProgressionRefreshUtc)
        {
            progressionContentId = contentId;
            progressionStatus = plugin.BreedingService.GetTargetCycleStatus(contentId);
            breedingStock = ChocoboInventoryModel.Enumerate(plugin.InventoryService);
            nextProgressionRefreshUtc = now.AddSeconds(1);
        }
        var state = plugin.CharacterStateService.GetCurrent();
        var status = progressionStatus!;
        var scale = MaterialTheme.Metrics.Scale;
        var available = ImGui.GetContentRegionAvail().X;
        var gap = ImGui.GetStyle().ItemSpacing.X;
        var progressionWidth = MathF.Floor((available - gap) * .58f);
        var paired = progressionWidth >= 380 * scale && available - progressionWidth - gap >= 250 * scale;
        ImGui.BeginGroup();
        DrawProgressionCard(snapshot, state, status, now, paired ? progressionWidth : available);
        ImGui.EndGroup();
        if (paired)
            ImGui.SameLine();
        DrawBreedingStock(paired ? available - progressionWidth - gap : available);
    }

    private void DrawProgressionCard(ChocoboTrainingSnapshot snapshot, BreedingCharacterState state, TargetCycleStatus status, DateTime now, float width)
    {
        using var panel = new ChokePanel("##ProgressionPresentation", width, padding: 10);
        if (!panel.Visible)
            return;

        UiGui.Text("Chocobo progression");
        var phase = UiText.T(state.Phase == BreedingPhase.Paused ? "Paused" : DescribePhase(state, status));
        RightAlignIfFits(MaterialText.Measure(phase).X);
        MaterialText.TextColored(MaterialTheme.Current.Colors.Secondary, phase);
        if (ImGui.IsItemHovered())
            UiGui.SetTooltip(DescribePhase(state, status));

        using (var action = new MaterialStyleScope())
        {
            action.Color(ImGuiCol.Button, MaterialTheme.Current.Colors.Primary);
            action.Color(ImGuiCol.Text, MaterialTheme.Current.Colors.OnPrimary);
            if (UiGui.Button("Resume##Progression"))
                RunProgressionCommandFromUi("resume");
        }
        UiGui.SameLineIfFits(UiGui.ButtonWidth("Pause"));
        if (UiGui.Button("Pause##Progression"))
            RunProgressionCommandFromUi("pause");
        UiGui.SameLineIfFits(UiGui.ButtonWidth("Stop"));
        if (UiGui.Button("Stop##Progression"))
            StopProgressionFromUi();
        RightAlignIfFits(UiGui.ButtonWidth("Open VERMAXION settings", MaterialIcon.ExternalLink));
        if (UiGui.Button("Open VERMAXION settings", icon: MaterialIcon.ExternalLink))
            Plugin.CommandManager.ProcessCommand("/vmx chocobo settings");
        if (ImGui.IsItemHovered())
            UiGui.SetTooltip("VERMAXION owns progression settings. Choke-abo carries out feeding and breeding.");

        var pedigree = status.Pedigree > 0 ? status.Pedigree.ToString(UiText.Current.Culture) : UiText.T("Unknown");
        var goal = state.ExecutionOwner != BreedingExecutionOwner.Target || state.TargetPedigree < 2 ? UiText.T("Not configured")
            : state.OffspringGoal == OffspringGoal.ReachPedigree ? UiText.F("Pedigree G{0}", state.TargetPedigree)
            : UiText.T(state.OffspringGoal == OffspringGoal.AbilityOffspring ? "Offspring printer" : "Colour seeker");
        UiGui.Text(UiText.T("Pedigree") + " " + pedigree + "  ·  " + UiText.T("Goal") + " " + goal);
        var rank = status.RacingRank > 0 ? status.RacingRank.ToString(UiText.Current.Culture) : UiText.T("Unknown");
        var rankText = UiText.T("Racing rank") + " " + rank;
        UiGui.SameLineIfFits(MaterialText.Measure(rankText).X);
        MaterialText.Text(rankText);
        if (Plugin.DataManager.GetExcelSheet<Stain>().TryGetRow(snapshot.ColourId, out var colour))
        {
            UiGui.SameLineIfFits(40 * MaterialTheme.Metrics.Scale + MaterialText.Measure(colour.Name.ExtractText()).X);
            DrawColourSwatch(colour.Color);
            ImGui.SameLine();
            MaterialText.TextWrapped(colour.Name.ExtractText());
        }
        else UiGui.Text(UiText.T("Colour") + " · " + UiText.T("Unknown"));

        DrawAbility("Inherited ability", snapshot.InheritedAbilityId);
        DrawAbility("Learned ability", snapshot.LearnedAbilityId);
        var eligible = status.NextCoveringEligibilityUtc;
        var remaining = eligible?.UtcDateTime - now;
        var covering = remaining.HasValue
            ? (remaining.Value > TimeSpan.Zero ? remaining.Value.ToString(@"hh\:mm\:ss", UiText.Current.Culture) : UiText.T("Ready"))
            : UiText.T("Unknown");
        UiGui.Text(UiText.T("Covering ready in") + " · " + covering);
        if (eligible.HasValue && ImGui.IsItemHovered())
            UiGui.SetTooltip(eligible.Value.ToLocalTime().ToString("g", UiText.Current.Culture));
        UiGui.TextWrapped(UiText.T("Next action") + " · " + UiText.T(status.Reason));

        if (state.ExecutionOwner == BreedingExecutionOwner.Target && state.TargetPedigree >= 2)
        {
            if (state.OffspringGoal != OffspringGoal.ReachPedigree)
            {
                UiGui.Text(UiText.F("Matching G9 offspring: {0:N0} / {1:N0}", status.MatchingOffspringProduced, status.MatchingOffspringRequested));
                var progress = status.MatchingOffspringRequested > 0
                    ? Math.Clamp((float)status.MatchingOffspringProduced / status.MatchingOffspringRequested, 0, 1) : 0;
                var progressCaption = UiText.T("Matching offspring retained unregistered");
                var shapedProgressCaption = MaterialText.RequiresShaping(progressCaption);
                using (MaterialText.PushLineHeight(progressCaption))
                {
                    ImGui.ProgressBar(progress, new Vector2(-1, 0), shapedProgressCaption ? string.Empty : progressCaption);
                    if (shapedProgressCaption && ImGui.IsItemVisible())
                    {
                        var min = ImGui.GetItemRectMin();
                        var max = ImGui.GetItemRectMax();
                        var captionSize = MaterialText.Measure(progressCaption);
                        var captionPadding = ImGui.GetStyle().FramePadding.X;
                        var captionPosition = new Vector2(
                            Math.Clamp(min.X + (max.X - min.X) * progress + ImGui.GetStyle().ItemSpacing.X,
                                min.X + captionPadding, Math.Max(min.X + captionPadding, max.X - captionSize.X - captionPadding)),
                            min.Y + (max.Y - min.Y - captionSize.Y) * .5f);
                        var drawList = ImGui.GetWindowDrawList();
                        drawList.PushClipRect(min, max, true);
                        try { MaterialText.AddText(drawList, captionPosition, ImGui.GetColorU32(ImGuiCol.Text), progressCaption); }
                        finally { drawList.PopClipRect(); }
                    }
                }
                if (state.OffspringGoal == OffspringGoal.AbilityOffspring) DrawAbility("Desired inherited ability", state.DesiredInheritedAbilityId);
                else foreach (var colourId in state.AcceptableColourIds)
                    if (Plugin.DataManager.GetExcelSheet<Stain>().TryGetRow(colourId, out var acceptableColour))
                    {
                        ImGui.PushID((int)colourId);
                        DrawColourSwatch(acceptableColour.Color);
                        ImGui.PopID();
                        ImGui.SameLine(); MaterialText.Text(acceptableColour.Name.ExtractText());
                    }
            }
            UiGui.Text(UiText.F("Breeding mode: {0}", UiText.T(state.BreedingMode == BreedingMode.OwnedParents ? "Owned parents" : "NPC covering permits")));
            if (state.BreedingMode == BreedingMode.NpcPermits) UiGui.TextDisabled(state.OffspringGoal != OffspringGoal.ReachPedigree ? "Permit objective: produce G9 offspring"
                : state.ProduceCounterpart ? "Permit objective: produce a missing current-pedigree counterpart" : "Permit objective: advance pedigree");
            UiGui.Text(UiText.F("Reserves: {0:N0} gil    {1:N0} MGP", state.GilReserve, state.MgpReserve));
            var feedPolicy = state.FeedPolicy switch { InsufficientFeedPolicy.FallBack => "Fall back to Grade 1, then skip", InsufficientFeedPolicy.Stop => "Stop until Resume", _ => "Skip this feeding round" };
            UiGui.Text(UiText.F("Feed: Grade {0}    If unavailable: {1}", state.PreferredFeedGrade, UiText.T(feedPolicy)));
        }
        else UiGui.TextWrapped("Choose your progression goal, reserves and feeding policy in VERMAXION settings, then Resume to begin.");
        if (status.RacingRank == 0) UiGui.TextDisabled(snapshot.IsLoaded ? "No registered racing chocobo." : "Registered racer data is unavailable.");
    }

    private void DrawBreedingStock(float width)
    {
        var scale = MaterialTheme.Metrics.Scale;
        float CellWidth(string heading, IEnumerable<string> values) => MathF.Ceiling(values.Prepend(UiText.T(heading)).Max(value => MaterialText.Measure(value).X));
        var pedigreeWidth = CellWidth("Pedigree", breedingStock.Select(form => form.Pedigree > 0 ? form.Pedigree.ToString(UiText.Current.Culture) : UiText.T("Covering proof")));
        var sexWidth = CellWidth("Sex", breedingStock.Select(form => UiText.T(form.Sex.ToString())));
        var quantityWidth = CellWidth("Quantity", breedingStock.Select(form => form.Quantity.ToString(UiText.Current.Culture)));
        var coveringsWidth = CellWidth("Coverings left", breedingStock.Select(form => form.Kind == ChocoboFormKind.Retired ? form.Capacity.ToString(UiText.Current.Culture) : "-"));
        var minimumStockWidth = Math.Max(160 * scale, MaterialText.Measure(UiText.T("Item")).X) + pedigreeWidth + sexWidth + quantityWidth + coveringsWidth
            + 10 * (ChokePresentation.Compact ? 6 : 10) * scale + 6 * scale;
        using (var stock = new ChokePanel("##StockPresentation", width, padding: 10))
        {
            if (!stock.Visible) return;
            UiGui.Text("Breeding stock");
            if (breedingStock.Count == 0)
                UiGui.TextDisabled("No breeding forms or covering proof in inventory.");
            UiGui.TextDisabled("Offspring sex is random. Two coverings do not guarantee a male and a female.");
            using var stockTableStyle = new MaterialStyleScope();
            stockTableStyle.Style(ImGuiStyleVar.CellPadding, new Vector2(ChokePresentation.Compact ? 6 : 10, ChokePresentation.Compact ? 4 : 8) * scale);
            using var tightRows = ChokePresentation.Compact ? MaterialTable.PushTightRows() : default;
            var padding = 2 * ImGui.GetStyle().CellPadding.X;
            var available = ImGui.GetContentRegionAvail().X;
            var scrollStock = minimumStockWidth > available;
            var stockWidth = Math.Max(available, minimumStockWidth);
            var normalColumn = stockWidth / 7.5f;
            var stockFlags = ImGuiTableFlags.SizingStretchProp | ImGuiTableFlags.RowBg | ImGuiTableFlags.Borders;
            if (scrollStock)
                stockFlags |= ImGuiTableFlags.ScrollX | ImGuiTableFlags.ScrollY;
            var stockHeight = scrollStock ? (Math.Min(breedingStock.Count, 4) + 1) * 56 * scale : 0;
            if (breedingStock.Count != 0 && ImGui.BeginTable("BreedingStock", 5, stockFlags, new Vector2(available, stockHeight), scrollStock ? stockWidth : 0))
            {
                ImGui.TableSetupColumn("Item", ImGuiTableColumnFlags.WidthStretch, 3, 0);
                ImGui.TableSetupColumn("Pedigree / sex", ImGuiTableColumnFlags.WidthFixed, Math.Max(pedigreeWidth, normalColumn - padding), 1);
                ImGui.TableSetupColumn("Sex", ImGuiTableColumnFlags.WidthFixed, Math.Max(sexWidth, normalColumn - padding), 4);
                ImGui.TableSetupColumn("Quantity", ImGuiTableColumnFlags.WidthFixed, Math.Max(quantityWidth, normalColumn - padding), 2);
                ImGui.TableSetupColumn("Coverings left", ImGuiTableColumnFlags.WidthFixed, Math.Max(coveringsWidth, normalColumn * 1.5f - padding), 3);
                UiGui.TableHeadersRow(static name => name == "Pedigree / sex" ? "Pedigree" : name);
                foreach (var form in breedingStock)
                {
                    ImGui.TableNextRow(); ImGui.TableSetColumnIndex(0);
                    if (Plugin.DataManager.GetExcelSheet<Item>().TryGetRow(form.ItemId, out var item)) { DrawGameIcon(item.Icon, ChokePresentation.Compact ? 32 : 36); ImGui.SameLine(); }
                    MaterialText.TextWrapped(form.ItemName);
                    if (ChocoboInventoryModel.TryReadInheritedAbility(form, out var stockAbilityId))
                    { var stockAbility = Plugin.DataManager.GetExcelSheet<ChocoboRaceAbility>().GetRow(stockAbilityId); DrawGameIcon(stockAbility.Icon); ImGui.SameLine(); MaterialText.Text(stockAbility.Name.ExtractText()); }
                    if (ChocoboInventoryModel.TryReadColour(form, out var colourId))
                    { var colour = Plugin.DataManager.GetExcelSheet<Stain>().GetRow(colourId); ImGui.PushID($"StockColour{form.Container}{form.Slot}"); DrawColourSwatch(colour.Color); ImGui.PopID(); ImGui.SameLine(); MaterialText.Text(colour.Name.ExtractText()); }
                    ImGui.TableSetColumnIndex(1); MaterialText.Text(form.Pedigree > 0 ? form.Pedigree.ToString(UiText.Current.Culture) : UiText.T("Covering proof"));
                    ImGui.TableSetColumnIndex(2); UiGui.Text(form.Sex.ToString());
                    ImGui.TableSetColumnIndex(3); MaterialText.Text(form.Quantity.ToString(UiText.Current.Culture));
                    ImGui.TableSetColumnIndex(4); MaterialText.Text(form.Kind == ChocoboFormKind.Retired ? form.Capacity.ToString(UiText.Current.Culture) : "-");
                }
                ImGui.EndTable();
            }
            DrawStockCleanup();
        }
    }

    private void DrawStockCleanup()
    {
        var service = plugin.BreedingService;
        ImGui.BeginDisabled(service.StockCleanupRunning);
        if (UiGui.Button("Clean up G1-G8 stock"))
        {
            cleanupFledglings = cleanupRetired = true;
            cleanupPermissions = false;
            RefreshStockCleanupPreview();
            ImGui.OpenPopup("##StockCleanup");
        }
        ImGui.EndDisabled();
        if (service.StockCleanupTotal > 0)
            MaterialText.Text(UiText.F("Stock cleanup: {0:N0} / {1:N0} removed.", service.StockCleanupRemoved, service.StockCleanupTotal));
        if (service.StockCleanupStatus != "Idle") UiGui.TextWrapped(service.StockCleanupStatus);
        if (service.StockCleanupRunning && UiGui.Button("Cancel cleanup")) service.CancelStockCleanup();

        var scale = MaterialTheme.Metrics.Scale;
        ImGui.SetNextWindowSize(new Vector2(600 * scale, 0));
        if (!UiGui.BeginPopup("##StockCleanup")) return;
        try
        {
            UiGui.Text("Clean up G1-G8 stock");
            UiGui.TextWrapped("Discard is permanent. G9 stock, covering proof and selected breeding inputs are protected.");
            var changed = UiGui.Toggle("Fledglings", ref cleanupFledglings);
            changed |= UiGui.Toggle("Retired registrations", ref cleanupRetired);
            changed |= UiGui.Toggle("Purchased covering permissions", ref cleanupPermissions);
            if (changed || UiGui.Button("Preview cleanup")) RefreshStockCleanupPreview();
            if (stockCleanupPreview is { } preview)
            {
                if (UiGui.BeginChild("##CleanupStockRows", new Vector2(0, Math.Min(300 * scale,
                    Math.Max(60 * scale, preview.Items.Count * ImGui.GetFrameHeightWithSpacing()))), true))
                {
                    for (var index = 0; index < preview.Items.Count; index++)
                    {
                        var item = preview.Items[index];
                        ImGui.PushID(index);
                        try
                        {
                            ImGui.Checkbox("##selected", ref stockCleanupSelected[index]);
                            ImGui.SameLine();
                            MaterialText.TextWrapped(item.ItemName + "  × " + item.Quantity.ToString(UiText.Current.Culture));
                        }
                        finally { ImGui.PopID(); }
                    }
                }
                ImGui.EndChild();
                var selected = preview.Items.Where((_, index) => stockCleanupSelected[index]).ToArray();
                ImGui.BeginDisabled(selected.Length == 0);
                if (UiGui.Button("Discard selected stock") && service.StartStockCleanup(preview, selected))
                {
                    stockCleanupPreview = null;
                    ImGui.CloseCurrentPopup();
                }
                ImGui.EndDisabled();
            }
            UiGui.TextWrapped(service.StockCleanupStatus);
            if (UiGui.Button("Cancel")) { stockCleanupPreview = null; ImGui.CloseCurrentPopup(); }
        }
        finally { ImGui.EndPopup(); }
    }

    private void RefreshStockCleanupPreview()
    {
        stockCleanupPreview = plugin.BreedingService.PreviewStockCleanup(cleanupFledglings, cleanupRetired, cleanupPermissions);
        stockCleanupSelected = stockCleanupPreview?.Items.Select(_ => true).ToArray() ?? [];
    }

    private static string DescribePhase(BreedingCharacterState state, TargetCycleStatus status) => state.Phase switch
    {
        BreedingPhase.CoveringWait => "Covering in progress",
        BreedingPhase.AdoptionPendingCapture => "Collecting offspring",
        BreedingPhase.RegistrationPendingCapture => "Registering offspring",
        BreedingPhase.RetirementPendingCapture => state.OffspringGoal == OffspringGoal.ReachPedigree ? "Retiring the intermediate racer" : "Retiring the G9 breeding parent",
        BreedingPhase.CoveringPendingCapture => "Preparing covering",
        BreedingPhase.Paused => "Paused - Resume is required",
        BreedingPhase.Blocked => "Needs attention",
        BreedingPhase.TargetReady => status.ProductionComplete ? "Offspring goal reached" : status.ProgressionComplete ? "Progression complete" : "Verifying the registered racer",
        BreedingPhase.Racing => "Ready for racing", BreedingPhase.Feeding => "Feeding the racer",
        BreedingPhase.PurchasingFeed or BreedingPhase.PurchasingSupplies => "Purchasing supplies",
        _ => "Ready to plan the next action",
    };

    private static void DrawAbility(string label, uint abilityId)
    {
        if (abilityId != 0 && Plugin.DataManager.GetExcelSheet<ChocoboRaceAbility>().TryGetRow(abilityId, out var ability))
        {
            DrawGameIcon(ability.Icon);
            ImGui.SameLine();
            UiGui.TextWrapped(UiText.Interpolated($"{UiText.T(label)}: {ability.Name.ExtractText()}"));
        }
        else
            UiGui.TextDisabled(UiText.Interpolated($"{UiText.T(label)}: none"));
    }

    private static void DrawGameIcon(uint iconId, float size = 24)
    {
        var texture = Plugin.TextureProvider.GetFromGameIcon(iconId).GetWrapOrDefault();
        if (texture != null)
            ImGui.Image(texture.Handle, new Vector2(size) * MaterialTheme.Metrics.Scale);
    }

    private static void DrawColourSwatch(uint rgb)
        => ImGui.ColorButton("##RacerColour", new Vector4(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, 1),
            ImGuiColorEditFlags.NoTooltip, new Vector2(ChokePresentation.Compact ? 28 : 32) * MaterialTheme.Metrics.Scale);

    private void DrawPlanEditor(Configuration cfg, ChocoboTrainingSnapshot snapshot, ChocoboTrainingSnapshot projected, FeedPurchasePlan purchasePlan)
    {
        UiGui.TextUnformatted("Training Plan");
        var status = UiText.T(chocoboStatsService.StatusText);
        RightAlignIfFits(MaterialText.Measure(status).X);
        MaterialText.TextColored(MaterialTheme.Current.Colors.Secondary, status);

        if (snapshot.IsLoaded)
        {
            UiGui.Text(UiText.F("Racing rank: {0}/50", snapshot.Rank) + "  ·  "
                + UiText.F("Rating: {0}", snapshot.Rating) + "  ·  " + UiText.F("Pedigree: G{0}", snapshot.PedigreeLevel)
                + "  ·  " + UiText.F("XP: {0:N0}/{1:N0}", snapshot.ExperienceCurrent, snapshot.ExperienceMax));
            var balances = UiText.F("Gil: {0:N0}", purchasePlan.CurrentGil) + "  ·  " + UiText.F("MGP: {0:N0}", purchasePlan.CurrentMgp);
            RightAlignIfFits(MaterialText.Measure(balances).X);
            MaterialText.Text(balances);
            if (!string.IsNullOrWhiteSpace(snapshot.Source))
                UiGui.TextDisabled(snapshot.Source);
        }
        else
        {
            UiGui.TextDisabled("No chocobo data loaded yet.");
        }

        using var fields = MaterialControls.Push(MaterialControlContext.Dense);
        using var tightRows = MaterialTable.PushTightRows();
        var changed = false;
        var scale = MaterialTheme.Metrics.Scale;
        var cellPadding = 2 * ImGui.GetStyle().CellPadding.X;
        float ColumnWidth(string label, float minimum, string sample = "")
            => MathF.Ceiling(Math.Max(minimum * scale,
                Math.Max(MaterialText.Measure(UiText.T(label)).X, MaterialText.Measure(sample).X)));
        var starsWidth = ColumnWidth("Stars", 58, UiText.F("{0} stars", 4));
        var nowWidth = ColumnWidth("Now", 64, "000.0/000.0");
        var afterWidth = ColumnWidth("After", 64, "000.0/000.0");
        var quantityWidth = ColumnWidth("Qty", 58, "-00000") + 2 * ImGui.GetStyle().FramePadding.X;
        float GradeWidth(string label) => ColumnWidth(label, 48) + ImGui.GetFrameHeight() / 2;
        var statWidth = new[] { "Maximum Speed", "Acceleration", "Endurance", "Stamina", "Cunning" }
            .Max(label => MaterialText.Measure(UiText.T(label)).X);
        var tableWidth = statWidth + starsWidth + nowWidth + afterWidth + quantityWidth + 8 * cellPadding
            + GradeWidth("Grade 1") + GradeWidth("Grade 2") + GradeWidth("Grade 3") + 8 * scale;
        var available = ImGui.GetContentRegionAvail().X;
        var scroll = available < tableWidth;
        var tableFlags = ImGuiTableFlags.SizingStretchProp | ImGuiTableFlags.BordersInnerV | ImGuiTableFlags.PadOuterX;
        if (scroll)
            tableFlags |= ImGuiTableFlags.ScrollX | ImGuiTableFlags.ScrollY;
        var scrollHeight = 6 * (ImGui.GetFrameHeight() + 4 * scale) + ImGui.GetStyle().ScrollbarSize;
        if (ImGui.BeginTable("ChokeAboPlanTable", 8, tableFlags,
                new Vector2(available, scroll ? scrollHeight : 0), scroll ? tableWidth : 0))
        {
            ImGui.TableSetupColumn("Stat", ImGuiTableColumnFlags.WidthStretch);
            ImGui.TableSetupColumn("Stars", ImGuiTableColumnFlags.WidthFixed, starsWidth);
            ImGui.TableSetupColumn("Now", ImGuiTableColumnFlags.WidthFixed, nowWidth);
            ImGui.TableSetupColumn("After", ImGuiTableColumnFlags.WidthFixed, afterWidth);
            ImGui.TableSetupColumn("Qty", ImGuiTableColumnFlags.WidthFixed, quantityWidth);
            ImGui.TableSetupColumn("Grade 1", ImGuiTableColumnFlags.WidthFixed, GradeWidth("Grade 1"));
            ImGui.TableSetupColumn("Grade 2", ImGuiTableColumnFlags.WidthFixed, GradeWidth("Grade 2"));
            ImGui.TableSetupColumn("Grade 3", ImGuiTableColumnFlags.WidthFixed, GradeWidth("Grade 3"));
            UiGui.TableHeadersRow();

            var plannedMaximumSpeed = cfg.PlannedMaximumSpeedTrainings;
            var maximumSpeedGrade = cfg.MaximumSpeedFeedGrade;
            changed |= DrawPlanRow("Maximum Speed", ref plannedMaximumSpeed, ref maximumSpeedGrade, snapshot.MaximumSpeed, projected.MaximumSpeed, "MaximumSpeed");
            cfg.PlannedMaximumSpeedTrainings = plannedMaximumSpeed;
            cfg.MaximumSpeedFeedGrade = maximumSpeedGrade;

            var plannedAcceleration = cfg.PlannedAccelerationTrainings;
            var accelerationGrade = cfg.AccelerationFeedGrade;
            changed |= DrawPlanRow("Acceleration", ref plannedAcceleration, ref accelerationGrade, snapshot.Acceleration, projected.Acceleration, "Acceleration");
            cfg.PlannedAccelerationTrainings = plannedAcceleration;
            cfg.AccelerationFeedGrade = accelerationGrade;

            var plannedEndurance = cfg.PlannedEnduranceTrainings;
            var enduranceGrade = cfg.EnduranceFeedGrade;
            changed |= DrawPlanRow("Endurance", ref plannedEndurance, ref enduranceGrade, snapshot.Endurance, projected.Endurance, "Endurance");
            cfg.PlannedEnduranceTrainings = plannedEndurance;
            cfg.EnduranceFeedGrade = enduranceGrade;

            var plannedStamina = cfg.PlannedStaminaTrainings;
            var staminaGrade = cfg.StaminaFeedGrade;
            changed |= DrawPlanRow("Stamina", ref plannedStamina, ref staminaGrade, snapshot.Stamina, projected.Stamina, "Stamina");
            cfg.PlannedStaminaTrainings = plannedStamina;
            cfg.StaminaFeedGrade = staminaGrade;

            var plannedCunning = cfg.PlannedCunningTrainings;
            var cunningGrade = cfg.CunningFeedGrade;
            changed |= DrawPlanRow("Cunning", ref plannedCunning, ref cunningGrade, snapshot.Cunning, projected.Cunning, "Cunning");
            cfg.PlannedCunningTrainings = plannedCunning;
            cfg.CunningFeedGrade = cunningGrade;

            ImGui.EndTable();
        }

        ImGui.Spacing();
        if (UiGui.Button("Clear Plan"))
        {
            plugin.ClearPlan();
            return;
        }

        if (changed)
            cfg.Save();

    }

    private void DrawPurchasePlan(FeedPurchasePlan purchasePlan)
    {
        using var tightRows = ChokePresentation.Compact ? MaterialTable.PushTightRows() : default;
        UiGui.TextUnformatted("Purchase Plan");
        var gilColor = purchasePlan.TotalGil == 0 || purchasePlan.CanAffordGil
            ? new Vector4(0.42f, 1.0f, 0.56f, 1.0f)
            : new Vector4(1.0f, 0.58f, 0.58f, 1.0f);
        var mgpColor = purchasePlan.TotalMgp == 0 || purchasePlan.CanAffordMgp
            ? new Vector4(0.42f, 1.0f, 0.56f, 1.0f)
            : new Vector4(1.0f, 0.58f, 0.58f, 1.0f);
        var gil = UiText.F("Total gil needed: {0:N0}", purchasePlan.TotalGil);
        var mgp = UiText.F("Total MGP needed: {0:N0}", purchasePlan.TotalMgp);
        RightAlignIfFits(MaterialText.Measure(gil).X + ImGui.GetStyle().ItemSpacing.X + MaterialText.Measure(mgp).X);
        MaterialText.TextColored(gilColor, gil);
        UiGui.SameLineIfFits(MaterialText.Measure(mgp).X);
        MaterialText.TextColored(mgpColor, mgp);

        if (!purchasePlan.IsLoaded)
        {
            UiGui.TextDisabled("Load racing chocobo data first so the purchase plan can compare against sessions available.");
        }
        else if (purchasePlan.PlannedTrainings > purchasePlan.SessionsAvailable)
        {
            UiGui.TextColored(
                new Vector4(1.0f, 0.70f, 0.35f, 1.0f),
                UiText.Interpolated($"Plan exceeds sessions available: {purchasePlan.PlannedTrainings}/{purchasePlan.SessionsAvailable}. The shopping list below still reflects the full plan."));
        }

        float PurchaseWidth(string heading, float minimum, IEnumerable<string> values) => MathF.Ceiling(Math.Max(minimum * MaterialTheme.Metrics.Scale,
            values.Prepend(UiText.T(heading)).Max(value => MaterialText.Measure(value).X)));
        var plannedWidth = PurchaseWidth("Plan", 44, purchasePlan.Entries.Select(entry => entry.PlannedQuantity.ToString(UiText.Current.Culture)));
        var onHandWidth = PurchaseWidth("Qty on hand", 88, purchasePlan.Entries.Select(entry => entry.OnHandQuantity.ToString(UiText.Current.Culture)));
        var currencyWidth = PurchaseWidth("Currency", 72, purchasePlan.Entries.Select(entry => UiText.T(entry.CurrencyKind == FeedCurrencyKind.Gil ? "Gil" : "MGP")));
        var totalWidth = PurchaseWidth("Total", 86, purchasePlan.Entries.Select(entry => entry.TotalCost.ToString("N0", UiText.Current.Culture)));
        var tableWidth = Math.Max(ImGui.GetContentRegionAvail().X, Math.Max(160 * MaterialTheme.Metrics.Scale, MaterialText.Measure(UiText.T("Feed")).X)
            + plannedWidth + onHandWidth + currencyWidth + totalWidth + 10 * ImGui.GetStyle().CellPadding.X + 6 * MaterialTheme.Metrics.Scale);
        if (ImGui.BeginTable("ChokeAboPurchasePlanTable", 5, ImGuiTableFlags.SizingStretchProp | ImGuiTableFlags.BordersInnerV | ImGuiTableFlags.PadOuterX, new Vector2(tableWidth, 0)))
        {
            ImGui.TableSetupColumn("Feed");
            ImGui.TableSetupColumn("Plan", ImGuiTableColumnFlags.WidthFixed, plannedWidth);
            ImGui.TableSetupColumn("Qty on hand", ImGuiTableColumnFlags.WidthFixed, onHandWidth);
            ImGui.TableSetupColumn("Currency", ImGuiTableColumnFlags.WidthFixed, currencyWidth);
            ImGui.TableSetupColumn("Total", ImGuiTableColumnFlags.WidthFixed, totalWidth);
            UiGui.TableHeadersRow();

            if (purchasePlan.Entries.Count == 0)
            {
                ImGui.TableNextRow();
                ImGui.TableSetColumnIndex(0);
                UiGui.TextDisabled("No planned feed purchases.");
            }
            else
            {
                foreach (var entry in purchasePlan.Entries)
                {
                    ImGui.TableNextRow();
                    ImGui.TableSetColumnIndex(0);
                    MaterialText.TextWrapped(entry.FeedName);
                    ImGui.TableSetColumnIndex(1);
                    MaterialText.Text(entry.PlannedQuantity.ToString(UiText.Current.Culture));
                    ImGui.TableSetColumnIndex(2);
                    MaterialText.Text(entry.OnHandQuantity.ToString(UiText.Current.Culture));
                    ImGui.TableSetColumnIndex(3);
                    UiGui.TextUnformatted(entry.CurrencyKind == FeedCurrencyKind.Gil ? "Gil" : "MGP");
                    ImGui.TableSetColumnIndex(4);
                    UiGui.TextUnformatted(UiText.Interpolated($"{entry.TotalCost:N0}"));
                }
            }

            ImGui.EndTable();
        }

        if (!purchasePlan.CanAffordGil || !purchasePlan.CanAffordMgp)
        {
            UiGui.TextColored(
                new Vector4(1.0f, 0.70f, 0.35f, 1.0f),
                "Current currency is below the planned purchase total. Adjust the plan or stock up before the buy loop is enabled.");
        }

        ImGui.Spacing();
        if (UiGui.Button("Buy Needed Feed"))
            plugin.StartBuyOnly();

        UiGui.SameLineIfFits(UiGui.ButtonWidth("Feed Planned Sessions"));
        if (UiGui.Button("Feed Planned Sessions"))
            plugin.StartFeedOnly();

        UiGui.SameLineIfFits(UiGui.ButtonWidth("Run Full Cycle"));
        if (UiGui.Button("Run Full Cycle"))
            plugin.StartFullCycle();

        UiGui.SameLineIfFits(UiGui.ButtonWidth("Start / Resume Breeding"));
        if (UiGui.Button("Start / Resume Breeding"))
            plugin.StartBreeding();

        UiGui.SameLineIfFits(UiGui.ButtonWidth("Stop"));
        if (UiGui.Button("Stop"))
            plugin.StopAutomation();

        UiGui.TextDisabled("Automation uses the session-capped plan and subtracts feed already on hand before buying.");
        UiGui.Text(UiText.Interpolated($"Cleanup status: {UiText.T(plugin.CleanupStatusText)}"));
        UiGui.Text(UiText.Interpolated($"Buy status: {UiText.T(plugin.VendorPurchaseService.StatusText)}"));
        UiGui.Text(UiText.Interpolated($"Feed status: {UiText.T(plugin.StableFeedingService.StatusText)}"));
        UiGui.Text(UiText.Interpolated($"Breeding status: {UiText.T(plugin.BreedingService.StatusText)}"));
    }

    private static bool DrawPlanInput(string label, ref int value)
    {
        var local = value;
        if (!UiGui.InputInt(label, ref local))
            return false;

        value = Math.Max(0, local);
        return true;
    }

    private static bool DrawPlanRow(
        string label,
        ref int plannedTrainings,
        ref int selectedGrade,
        ChocoboStatSnapshot current,
        ChocoboStatSnapshot projected,
        string idPrefix)
    {
        var changed = false;
        selectedGrade = Math.Clamp(selectedGrade, 1, 3);

        ImGui.TableNextRow();
        ImGui.TableSetColumnIndex(0);
        UiGui.TextWrapped(label);

        ImGui.TableSetColumnIndex(1);
        UiGui.Text(current.Stars == 1 ? "1 star" : UiText.F("{0} stars", current.Stars));
        ImGui.TableSetColumnIndex(2);
        MaterialText.Text(FormatStatPair(current, UiText.Current.Culture));
        ImGui.TableSetColumnIndex(3);
        var afterColor = projected.Current > current.Current
            ? new Vector4(0.42f, 1.0f, 0.56f, 1.0f)
            : MaterialTheme.Current.Colors.OnSurface;
        MaterialText.TextColored(afterColor, FormatStatPair(projected, UiText.Current.Culture));

        ImGui.TableSetColumnIndex(4);
        ImGui.SetNextItemWidth(-1);
        changed |= DrawPlanInput($"##Qty{idPrefix}", ref plannedTrainings);
        ImGui.TableSetColumnIndex(5);
        changed |= DrawGradeRadioButton(ref selectedGrade, 1, $"##{idPrefix}G1");
        ImGui.TableSetColumnIndex(6);
        changed |= DrawGradeRadioButton(ref selectedGrade, 2, $"##{idPrefix}G2");
        ImGui.TableSetColumnIndex(7);
        changed |= DrawGradeRadioButton(ref selectedGrade, 3, $"##{idPrefix}G3");

        return changed;
    }

    private static bool DrawGradeRadioButton(ref int selectedGrade, int grade, string id)
    {
        var localSelected = selectedGrade == grade;
        if (!ImGui.RadioButton(id, localSelected))
            return false;

        selectedGrade = grade;
        return true;
    }

    private static void RightAlignIfFits(float width)
    {
        var right = ImGui.GetCursorScreenPos().X + ImGui.GetContentRegionAvail().X;
        if (ImGui.GetItemRectMax().X + ImGui.GetStyle().ItemSpacing.X + width > right)
            return;
        ImGui.SameLine();
        ImGui.SetCursorScreenPos(new Vector2(right - width, ImGui.GetCursorScreenPos().Y));
    }

    private static string BuildStatusLine(ChocoboTrainingSnapshot snapshot, int plannedSessions)
    {
        if (!snapshot.IsLoaded)
            return $"Chocobo stats unavailable. Planned trainings: {plannedSessions}.";

        return $"Rank {snapshot.Rank}, rating {snapshot.Rating}, pedigree {snapshot.PedigreeLevel}, XP {snapshot.ExperienceCurrent}/{snapshot.ExperienceMax}, sessions {snapshot.SessionsAvailable}, plan {plannedSessions}, speed {FormatStatWithStars(snapshot.MaximumSpeed)}, acceleration {FormatStatWithStars(snapshot.Acceleration)}, endurance {FormatStatWithStars(snapshot.Endurance)}, stamina {FormatStatWithStars(snapshot.Stamina)}, cunning {FormatStatWithStars(snapshot.Cunning)}.";
    }

    private static string FormatStatWithStars(ChocoboStatSnapshot stat)
        => $"{FormatStatPair(stat)} ({FormatStars(stat)})";

    private static string FormatStatPair(ChocoboStatSnapshot stat, CultureInfo? culture = null)
        => $"{FormatStat(stat.Current, culture)}/{FormatStat(stat.Maximum, culture)}";

    private static string FormatStars(ChocoboStatSnapshot stat)
        => stat.Stars == 1 ? "1 star" : $"{stat.Stars} stars";

    private static string FormatStat(decimal value, CultureInfo? culture = null)
        => value.ToString("0.#", culture ?? CultureInfo.InvariantCulture);
}
