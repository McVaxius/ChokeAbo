## 2026-12-26 - 2.0.0.31 - Compact training workspace

- **Updated the training workspace.** Progression and stock share the overview. Training and feed purchases open from one section with the planned sessions visible in its header.
- **Updated Popup Capture.** The four capture actions use two columns when there is room. Open Folder stays below them.

## 2026-12-14 - Localized chocobo breeding (2.0.0.30)

- **Fixed chocobo breeding on translated clients.** ChokeAbo reads registration, retirement, covering and adoption menu text from the game, including on global clients using a Traditional Chinese text patch.

## 2026-12-07 - CN chocobo confirmations (2.0.0.28)

- **Fixed CN chocobo prompts.** ChokeAbo recognizes localized covering, registration and retirement prompts and uses the game's Yes and No buttons directly.

## 2026-12-04 - DTR commands (2.0.0.27)

- **Added DTR commands.** Use `/chokeabo dtron` or `/chokeabo dtroff` to show or hide this plugin's server info bar entry.

2026-12-01 - 2.0.0.26 - Font startup recovery

- Remove an unused black-circle glyph from required atlas coverage so it can no longer block the interface.
- Report missing required glyphs by font role and atlas generation. Retry a failed font load or switch back to English from the recovery window.

2026-11-28 - 2.0.0.24 - On-demand interface resources

- **Reduced interface memory use while windows are closed.** The plugin loads fonts and backdrop resources when needed and releases them when the last window closes.

2026-11-22 - 2.0.0.23 - Portable interface fonts

- **Updated interface fonts.** Dalamud loads bundled fonts on Windows and Wine.

2026-11-12 - 2.0.0.22 - Highlight contrast

- Add a saved Highlight contrast control in Appearance and the Colour menu, defaulting to 50%, with translated captions and help.

2026-11-09 - 2.0.0.21 - Shared UI library update

- Update shared text controls and glass rendering to the reviewed AethertekUI 0.3.1 baseline.
- The shared-library rollout to other existing plugins is in progress.

2026-10-29 - 2.0.0.20 - Shared glass backgrounds and window controls

- Add actual glass Background rendering, Waves/Lights/Image choices, image browsing and screenshot pause in Colour and Transparency. Preserve palettes, languages, opacity/fade and native actions.
- Add native/styled UI and window movement/resize locks in Settings and native titles, with `/chokeabo style`, `style on`, `style off`, `lock` and `unlock`. Preserve the existing fallback behavior for `ui`, `ui on` and `ui off`.
- Release the image picker on unload and derive popup opacity from its actual owner, including when reopening a window. Retain foreground switch fills under glass and the existing native checkbox when styling is off.
- Include the shared renderer dependencies and Glasswork MIT notice. Host GPU and screenshot acceptance remain separate from local compilation.

2026-10-26 - 2.0.0.19 - Approved material styles and colour controls

- Add Glassmorphism, Spatial and Cyberpunk across Main, Settings, Popup Capture and supporting surfaces, retaining Auto, Picker and LCARS.
- Add independent palettes and resets, LCARS Background/three-bar colours, and Glass animation, speed and separately resettable wave colours through the existing settings. Translate the controls in all fifteen catalogs.
- Preserve native actions, IDs, flags, fonts, density, opacity and progression/feeding/shopping/capture behavior. Update the existing CI library pin to the published revision used by the integration.

2026-10-23 - LCARS appearance (unreleased)

- Add LCARS after Auto and Picker using the existing saved appearance settings. Retain the automatic palette, manual RGB choices, progression/stock data and five real racing stats.
- Use shared segmented headers, panel frames, outlined native actions and blue switches across Main, Settings and Popup Capture, preserving control IDs and existing confirmation/command gates.
- Add optional default-muted UI tones with one saved setting shared by Settings and the titlebar speaker. Own and dispose only this plugin's UI playback.
- Translate the eleven new captions across fifteen catalogs and pin the published compatible UI library in existing workflows. Keep version 2.0.0.17.

2026-10-22 - Align inspection and shaped progress captions

- Use the production inherited-ability decoder in inspection output and remove obsolete candidate/disabled wording from both inspection commands.
- Render shaped offspring-progress captions through the existing text renderer so Hindi displays correctly inside the native progress bar.
- Validation: current-source offline window checks passed in all fifteen languages, including complete progress-caption glyphs. The native test reload retained pause and all four collections.

2026-10-20 - Independent UI colours

- Add Auto and Picker colour choices in the native Colour popup and Appearance settings. Auto preserves the existing theme; Picker saves independent Background, Controls and Text choices through the existing configuration.
- Retain picker colours when returning to Auto, existing language and opacity controls, native window identities and game colour swatches.

2026-10-17 - Collect one covering and pause

- Add a dedicated V3 collection operation that verifies the existing eligible covering, records the actual offspring and matching count together, and pauses before another covering. Reaching the requested matching quantity still completes the production batch.
- Preserve eligibility for paused or interrupted owned collections, retain older IPC response rules, and keep ordinary Pause/Stop immediate.
- Persist the existing pause when collection-only work is suspended for reload, preserving its receipt evidence. Show retained covering readiness in paused, blocked and interrupted collection states.
- Keep the overview focused on progression settings, feeding and breeding; the daily racing budget belongs to VERMAXION's selected Lazyparasite test workflow.
- Label racing rank explicitly and show the real next breeding action instead of obsolete capture-reference warnings for already verified native interactions. An elapsed covering wait now says the offspring is ready for collection.
- Describe G9 breeding-parent preparation accurately when raising a non-matching counterpart, with the same guidance in every supported language.
- Give each selected target-colour swatch its own widget identity in the progression overview.
- Keep the Popup Capture title readable at its minimum width alongside the appearance controls.
- Preserve shaped Hindi label overhangs inside the progression and feeding tables.

2026-10-16 - Collect eligible G9 counterpart coverings

- Accept pedigree-9 parents during collection of an already submitted covering. Keep the result capped at pedigree9 and retain the original deadline, exact proof quantity and parent evidence checks.
- Restore a known owned covering when resuming after a blocked collection or changing future pairing settings. Preserve its original deadline and parents instead of treating the retained proof as unowned.

2026-10-15 - Verify G9 printer-parent retirement

- Recheck the current breeding plan before confirming retirement. Allow a matching rank-40-or-higher G9 parent in explicit offspring production while retaining G9 during ordinary pedigree progression.
- Preserve the selected trait, inventory-space checks and older IPC retirement boundaries.
- For explicit G9 counterpart preparation, use a retained G9 parent with a G9 permit when available, and raise the replacement to retirement rank40. Ordinary G9 progression still stops at racing rank50.

2026-10-11 - Culture-safe game confirmation prices (I538)

- Match supported English MGP purchase and covering-fee confirmation prices using the game's comma grouping, independently of the operating-system number format. Preserve existing item, quantity, parent-dialog and selected-stock checks.

2026-10-11 - Native titlebar status (I536)

- Show breeding, racing, training and purchasing states, current pedigree and blockers in native main, settings and capture titles. Keep concise state and available numeric progress when detailed wording is off; hover retains full details.
- Add saved Show titlebar status and Detailed titlebar status controls in Appearance, both enabled by default. Preserve native window identities, geometry and title actions.
- Use the packaged plugin icon in settings and auxiliary titlebars. Translate the new controls and status labels in every supported language.

2026-10-11 - Appearance titlebar shortcuts (I532)

- Move Main's language, compact and transparency shortcuts into the native titlebar and add a colour palette shortcut. Other titled windows expose the same actions; retained Appearance settings and main-control visibility choices use the existing save path.
- Preserve existing title actions, window identities, geometry, complete-window opacity and release version. Popup ownership and collapsed-window actions remain subject to native and game verification.

2026-10-10 - Compact defaults and main appearance controls (I521)

- Apply Compact on once, with main Compact and Transparency controls hidden. Keep both controls and independent visibility choices in Appearance settings; preserve later choices, opacity, automation and unknown saved fields. Advance the release from 2.0.0.5 to 2.0.0.6.

2026-10-09 - Tight compact planning grids (I503/I509)


- Apply adjacent table rows and narrow column insets to compact training, purchase-plan and breeding-stock grids. Preserve editor padding, purchasing actions, inventory data and regular-mode spacing.

2026-10-09 - Separate XA Slave log-tools shortcut (I512)

- Add Open XA Slave log tools beside the existing manual support exporter when XA Slave is loaded. The new action opens Utility > XA Mods only; preserve the Copy / ZIP button, its handler and cap warning. No automatic cleanup, provider loading or settings changes.

2026-10-09 - Manual Dalamud support log export (I506)

- Add Copy / ZIP Dalamud log and Open Export Folder to the existing settings/support interface. At 100 MiB or above, warn that logging may have stopped and recent activity may be missing; require another explicit click to export. Exports stay local and can be shared or removed manually. Preserve saved settings and release versions.

2026-10-08 - Dedicated Window appearance settings (I505)

- Move colour, language, compact mode and transparency controls into their own settings tab or sidebar page. Retain the existing controls, native IDs, saved preferences and actions; keep normal settings visible without an appearance block above them. Versions and client configuration are unchanged. Local build checks and game visual acceptance are recorded separately in the selected task checkpoint.

2026-10-08 - GitHub Actions shared-library repair

- Build against published AethertekUI main so current shared APIs are available. Retain repository-specific read-only SSH deploy keys, which do not expire, and disabled credential persistence. Publish library APIs before consumer changes.

# Changelog

## Unreleased - Hindi font availability and recovery

- Treat the Hindi language-menu caption as optional while retaining mandatory selected/English catalogue checks. Refresh the stable Hindi option's availability with the existing font generation; unavailable captions use disabled ASCII `Hindi (unavailable)` without blocking ordinary languages.
- Keep font-failure status readable in ASCII and offer an explicit Use English action for selected Hindi through the existing configuration save route. Retain atlas roles, merges, dimensions and native control IDs.
- Source integration is complete; compilation, native availability/recovery checks and Linux/Wine acceptance remain pending.

## Unreleased - Original plugin images and UI guidance

- Replace Main's drawn emblem with the existing embedded plugin icon and add original-colour images to Main titles, including collapsed windows. Retain existing body geometry, title text, native actions and saved window placement; borrowed host textures keep aspect ratio and a blank reservation while unavailable.
- Clarify shared appearance controls and this plugin's existing automation/setup ownership in the README.
- Source integration is complete; compilation, native image/title/control checks and game acceptance remain pending.

## Unreleased - Button sizing

- Use local Toolbar metrics for ordinary and progression buttons, growing for the active font and original icons. Use natural heights for support and capture-window buttons while retaining their requested widths.
- Current Debug/x64 compilation passes. Final actual-product native checks pass 9714 assertions across 32 focused scenes and 112 pointer activations, with integer exit 0 in all 2 routes. Coverage uses English/Hindi captions, original exercised font roles, both densities, 100/150 percent scale and enlarged text; game/GPU acceptance remains separate.

## Unreleased - Managed CJK font atlas

- Merge one bundled CJK face per font role, selecting the active language's regional forms. Set both managed atlas dimensions to 4096 on every rebuild; preserve font heights, required glyph ranges, symbol merges and host-language coverage.
- Current compilation and guarded production callback/rebuild checks pass, together with bounded native glyph checks for the checked text. Managed-host readiness, complete displayed glyph coverage, language/scale host rebuilds and game/GPU acceptance remain unverified.

## Unreleased - Native titlebar shortcuts

- Add Settings, progression Resume/Pause/Stop, Run Full Cycle and manual automation Stop to the native main titlebar, retaining all body controls. Progression Stop rechecks current character ownership and stays distinct from manual automation.
- Reserve title and button space before window motion and keep custom title text clear of native buttons.
- Validate the current Debug/x64 build through the unchanged launcher: zero warnings and errors. Focused English installed-host Settings/progression checks pass across both densities/scales and settled collapsed/expanded windows, rechecking synthetic current character/owner admission and invoking each original progression command once. Manual Full Cycle/Stop runtime effects, managed-icon, GPU and game acceptance remain pending.

## Unreleased - Manual lower-generation stock cleanup

- Add a confirmed G1-G8 cleanup preview in Breeding stock, with individually selectable stacks and categories. Fledglings and retired registrations start selected; purchased covering permissions start off. No cleanup preference is saved.
- Require settled breeding and evidence that G9 has been reached. Protect G9 forms, covering proof, selected parents and pending inputs. Recheck character, territory, ownership, loaded inventory slots, quantities and native item metadata before each dispatch; count removal only after the exact loaded slot is empty. Stop on changed or unobserved state without retries, retaining partial results and manual cancellation.

## Unreleased - Community invite

- Update the existing Discord community action to https://discord.gg/ac6gjDvR8R.

## 2026-10-06 - Actions shared-library revision

- Pin the existing AethertekUI checkout to published commit 6c193cf06ac67f954c549cafc2033ac0efdd630a so fresh builds receive the Hindi shaping APIs required by this consumer. Preserve existing credentials, build/package paths and release behavior; hosted execution is verified separately against each published commit.

## 2026-10-06 - Hindi UI integration

- Add the complete 399-entry Hindi catalog through the existing saved-language/resource path. Route translated measurements, window/status text, captions, tooltips, selectors and retained text editors through the shared Windows shaping host while preserving native IDs, automation and saved values.
- Keep game-owned DTR status and tooltip text in English when Hindi is selected; the ImGui shaping host cannot render game SeStrings. Other DTR language choices and configured glyphs retain their existing behavior. Validate each original font role's shaped text before checking the atlas for other scripts. Current-product verification and user-controlled game acceptance remain pending.

## 2026-10-06 - Duty selection inspection

- Include the native highlighted duty and bounded selected-duty entries in the existing Contents Finder inspection, so queue verification failures can be diagnosed without guessing callback mappings.
- Keep native inspection on the existing command path; remove the temporary constructor capture that accessed game objects outside the framework thread.

## 2026-10-06 - Window appearance and transparency

- Move colour configuration into the existing Settings Window appearance section, retaining compact/language access there. Independently hide or show the main-window compact and language controls, both visible by default. Add the main Transparency toggle without changing automation actions or native control identities.
- Persist full-window opacity through the existing configuration: 100% normal opacity, automatic fade enabled, 50% unfocused opacity after 10 seconds. Clamp opacity to 10-100% and delay to 0-3600 seconds. Apply one shared opacity pass per owner after native drawing and motion restoration, including collapsed and font-status windows; retain native chrome, image alpha and owned child/pop-up content.
- Translate the eight new appearance labels in all 14 existing catalogs. Current-version compilation, focused persistence/focus checks and game acceptance remain pending for this source change.

## 2026-10-05 - Rounded outer window chrome

- Adopt shared rounded chrome and native minimize in Main, Settings, capture and font status, preserving native IDs, constraints, saved geometry and actions. Native and game verification remain pending.

## 2026-10-05 - Readable retained windows

- Include the selected UI culture's number-group separator in the existing font requirements so grouped offspring, XP, currency and purchase totals retain their proper spacing. Keep original font roles, sources and merge order.
- Match retained regular/compact controls to the approved 52/48-pixel heights, add rounded gradient card borders and the progression summary, and size borrowed breeding-stock artwork at 36/32 pixels. Keep original control IDs, keyboard focus, callbacks and automation behavior.
- Measure translated breeding-stock and purchase-plan headings, retain horizontal access, and keep title/header glyph bearings and descenders inside their native clips. Measure the capture popup before native Begin so translated controls remain readable.
- Use the existing generated status-template matcher without backtracking to prevent rendering-time match timeouts. Initialize matching templates only when their authored prefix is reached, reducing unused matcher allocation. Retain template order, timeout, captured values and nested authored translation; all fourteen catalogs pass the comparison against the prior engine.

## 2026-10-04 - Permit purchase cleanup

- Keep the verified purchase receipt when the currency shop reappears after an asynchronous purchase refresh. Use the existing native action cadence and owned-shop checks to finish closing it, then require event release before covering. Never replay the retained permit purchase.

## 2026-10-04 - Additional interface languages

- Add Vietnamese, Brazilian Portuguese, Indonesian, Polish and Turkish to the existing language selector and embedded interface/status catalogs. Retain the original nine choices and the existing configuration, DTR, command and automation behavior.
- Include the added resource text and native selector names in the existing required-glyph route. Whole-window reference and managed-host/game acceptance remain pending.

## 2026-10-03 - AethertekUI presentation

- Show the current assembly version in the main title while retaining the saved window ID. Keep translated controls on one line, reflow whole actions, retain readable field/training-column minima and horizontal access, and restore filled support artwork and the progression header action placement.
- Clip translated native field labels and measure their layout bounds without changing DTR/configuration or training input IDs. Preserve the purchase callback command as raw text in its localized diagnostic wrapper.
- Apply the approved regular and compact Choke-abo layouts: branded header, progression and breeding-stock cards, retained manual planner, and separate capture controls. Share compact density across the existing windows and preserve their native control identities and automation actions.
- Add nine embedded UI languages, translated service-status copies and DTR text, managed Latin/Cyrillic/CJK/symbol fonts, and relative whole-theme colour selection. Reuse the existing configuration save path without changing its version or resetting settings.
- Measure translated controls and wrap action rows, retain game-sourced names and command/log text, and reference the shared AethertekUI project. Use typed interpolation for selected-locale UI numbers and check the captured font generation before accepting glyph coverage. Existing launcher Debug and direct Release builds passed locally; the package contains all nine 391-entry resources and AethertekUI 0.3.0. Host glyph readiness and game visual acceptance remain pending; those launcher checks did not run tests or clients.
- Apply inherited UI alpha once when painting native button and checkbox labels; retain their original IDs, callbacks and configuration writes. The final source review preserves progression build marker 95 and the combined permit addon/agent cleanup.


## 2026-10-02 - Build and release repair

- Pin GitHub builds to SDK 10.0.201 and pass the downloaded Dalamud library path. Restore and build plugin projects with matching configuration, platform and runtime; stop on restore failure.
- Keep build tokens read-only and release writes in a separate job. Use packaged manifest versions for untagged releases.
- Local launchers build the plugin directly in the pinned environment and return its exit status.

- Release the verified permit vendor's addon and shop agent together after inventory confirms receipt. Keep purchase evidence until the interaction releases; a failed cleanup still pauses for reconciliation instead of purchasing again. Fresh combined cleanup acceptance is pending the next permit transaction.

- Build only the plugin project in GitHub Actions so test and regression projects do not block production artifacts.

- Add separate V3 workflow operations for pedigree-9 ability printing and colour seeking, with saved independent match counts and requested quantities. Retain matching offspring unregistered, validate each newly collected exact slot before counting, and save counting with collection reconciliation. VERMAXION provides goal selection, quantities, progress, Resume and explicit new batches. Reuse owned or permit covering, reserves and stop controls; permit no lower-generation rebuilding. Live G9 production acceptance remains pending.
- Verify FULL STOP cancels an owned pending race queue and keeps progression paused across a VERMAXION reload. Explicit Resume restores racing with reserves, feeding policy and daily consumption preserved. Remove the temporary development test hooks after native acceptance.
- Show inherited abilities on breeding-stock rows using Lumina names/icons. The combined native fields agree with seven exact form tooltips and the ability read from a freshly registered racer; full G9 production verification remains pending.

- Replace the rejected single-field ability inspection with an explicitly labelled combined-field candidate. Resolve it through Lumina in bounded native inspection; offspring matching remains disabled pending verification.

## Unreleased - progression overview (runtime acceptance pending)

- Put progression, the next action, local covering readiness, retained stock and remaining parent coverings on the main screen. Keep the manual training planner in a collapsible section and stack its panels at narrow widths.
- Distinguish pedigree from racing rank and feed grade. Show reserves and feeding policy, with progression Pause/Resume/Stop routed through VERMAXION's existing controls.
- Open VERMAXION's daily settings directly and show setup guidance before a progression cycle exists, instead of displaying G0 and unset feed/reserve values.
- Read inherited ability, learned ability and feather colour from the native racer structure. Show Lumina ability names, game icons, named colour swatches and inventory item icons; expose optional racer details through compatible IPC status fields. Native offspring-form matching and the new production modes remain unfinished.
- Extend the existing bounded inspector with racer abilities/colour and declared inventory fields for fledgling/retired forms. Record those fields as raw observations for native matching research; do not interpret them as confirmed offspring attributes or add a watcher.
- Include ItemDetail in the existing selected breeding capture and bounded visible-window inspection, so item details can be compared with raw fledgling fields when researching ability/colour matching. No metadata decoding or additional UI callback is inferred.
- Add a bounded native inventory-tooltip inspection for retained and fledgling forms through `/chokeabo inspect forms`. Verify the exact container, slot and item before recording details, close only the owned tooltip, and cancel on Stop, unload or loss of idle character readiness. Offspring matching remains unverified.
- Show retained and fledgling colours with Lumina names and swatches. Validate the current exact inventory slot and use the colour field confirmed against seven observed form tooltips. Reject the tested ability-field candidate because its Lumina names disagreed with those tooltips; ability matching and productive batches remain unfinished. Remove the temporary automatic UI inspection after development readback; native tooltip refresh failures stop the manual inspection explicitly.
- Keep redundant intermediate same-sex fledglings unregistered when a usable parent of that pedigree/sex is already retained. A missing sex, an exhausted parent replacement and the final target racer remain eligible for registration; preserve the reached pedigree floor.
- Add an explicit permit counterpart objective: a retained parent one pedigree below the reached floor plus its opposite-sex permit produces another offspring at that floor. Never rent a lower pair, register a redundant intermediate or lower the final progression target. Use dedicated V3 operations so older builds cannot silently advance instead; purchase re-planning uses the same objective. Runtime verification is pending.

## Unreleased — pedigree progression V3 (runtime acceptance pending)

- Close the verified permit vendor through the native addon-close operation after inventory confirms purchase. Agent hiding alone left the currency-exchange window and vendor event active during a fresh transaction. Keep purchase evidence until the interaction releases, and report a retained-item cleanup timeout specifically.
- Reconcile a retained permit during reload cleanup even while its purchase baseline remains pending, only when the matching item's inventory increase proves receipt. Keep the baseline for the normal purchase-completion check after the window closes.
- Complete retained-permit receipt reconciliation after the shop and vendor event are closed even if Resume cleanup cleared the NPC target. Closing a visible shop still requires the verified supplier and matching active addon.
- Collect through the observed breeder's Fledgling Adoption menu. Save the exact proof and both possible offspring counts before dispatch; require proof consumption and one matching fledgling, and reconcile interrupted collection before retrying. Open the observed Race Chocobo Registration menu before selecting the form and randomized name. Live collection and registration are verified for permit-bred G2 and owned-parent G2/G3 offspring; interrupted collection-resume verification remains pending.
- Buy a missing owned G1 form at the observed Feathertrader through its native shop handler. Verify the item, price and gil reserve before dispatch, persist intent, and require inventory growth before registration. Unresolved purchases remain blocked without replay; the G1 female purchase is live verified.
- Add V3 breeding mode, gil/MGP reserves, explicit Resume, and current pedigree/racing-rank status while retaining V1/V2 endpoints. Older callers cannot downgrade a V3 cycle's spending limits. Reload suspension preserves pending action evidence; executor work requires an active VERMAXION handoff.
- During a missing-counterpart covering wait, allow racing only when a racer is actually registered. Owned G1 covering is live verified: both retained parent capacities decreased and proof appeared without a permit purchase.
- Keep the highest retained pedigree as the progression floor, including exhausted parents. Never register/race a lower-generation offspring, cover a pair that produces below that floor, or restart from G1 after advancing. An owned pair may produce another current-generation parent; missing stock otherwise blocks for explicit permit selection. Intermediate racers retire at rank 40; the target is retained through rank 50.
- Preserve a submitted covering's parent evidence and original collection deadline when changing the next pairing's settings. Collection still verifies the actual submitted pedigree before planning another covering.
- Use stocked preferred-grade feed first, check reserves immediately before purchase/confirmation, and support Fall back, Skip (default), and Stop. Skipping bypasses the current racer/rank feeding round; Stop requires explicit Resume.
- Add `/chokeabo inspect [addon]` using the existing recorder to capture bounded current racer, inventory, visible windows, agent ownership, values, nodes and registered events without operating the UI or adding a new report.
- Load current racer data before planning and distinguish an empty racer from unloaded data. Register an exact fledgling form through native item selection, word-list naming and the owned confirmation; require form consumption plus matching current pedigree/sex. Cancel inventory sessions through their native owner and reconcile interrupted registration or feeding against unchanged item/session state.
- Gate initial feeding on the native racing unlock, approach the registrar's training course through observed menu entries, and hand its queue to VERMAXION. V3 carries race admission so the tutorial respects Stop and, only during selected Lazyparasite testing, the test budget.
- Reassess feeding/racing when returning to the registrar sets the native racing-unlocked flag; stop looking for the initial tutorial-only menu after that state change.
- Refresh unloaded racer data through the observed native Chocobo tab event, reuse an already open Gold Saucer window, and preserve specific refresh errors.
- Release the owned Feathertrader shop through its native shop handler and shop/inventory agents, including a stranded post-purchase interaction. Wait for the native transaction to settle and OccupiedInEvent to clear before registration. Treat OccupiedInEvent as unavailable for travel.
- After a verified permit purchase, close the matching MGP shop through its native agent and wait for the vendor interaction to release before travelling to the breeder. Recover a stranded shop only when the selected permit is already in inventory; preserve it instead of buying again. Live recovery released the vendor event and completed G3 permit covering without another purchase.
- Capture active conditions, teleport action status and Gold Saucer teleport availability in bounded native inspection. Breeding registration travel now dispatches once per action instead of repeating a failed Lifestream trip.
- Dispatch vendor/trainer travel once and wait for Lifestream and player readiness before movement. Release purchase intent after a verified failure before any purchase callback and close a stranded travel destination window during its reload reconciliation.
- Reuse the existing multi-buy planner and vendor queue for all available target training sessions. Subtract stock and check the full batch against reserves; persist each missing item's purchase target and require the full inventory result before feeding.
- Release the owned trainer feeding inventory when the VERMAXION lease ends or either plugin reloads. Preserve its exact item/session evidence for Resume so an interrupted inventory window cannot block world readiness indefinitely. Live recovery released a stranded trainer session, resumed automatically and consumed retained feed without another purchase.
- On explicit Resume, reconcile a blocked feeding attempt only for a known feed item with unchanged inventory/training allowance and a released trainer session. Keep the vendor-to-trainer interaction path usable while blocking travel during OccupiedInEvent.
- Reconcile an interrupted, unconsumed training session when the active owner reconnects after reload; keep explicit Stop paused. Reconcile a late completed feed batch on Resume from its saved item targets.
- Apply the selected feed policy if reserves change before an unsent purchase, retaining any stock already bought. Fall back also considers available Grade1 stock when inventory space or vendor access prevents the preferred batch.
- Randomize both registration name parts from the native naming word list's enabled options. Match the owned confirmation to the two displayed words instead of a fixed name.
- Open the observed retirement menu by its native list entry and recognize the trainer's icon menu while awaiting inspection, preventing repeated NPC interaction.
- Confirm the observed intermediate-racer retirement prompt only at rank40 with room for the retained form. Persist its expected item quantity before dispatch, require both that increase and a cleared racer, and cancel an untouched owned confirmation during Stop/reload cleanup.
- Handle the observed farewell and ability-retention choice through its enabled native list entry. Reconcile a cancelled retirement against the retained racer and unchanged form inventory before resuming.
- Expose required breeding supplies as a separate progression phase. Buy the matching permit through the existing vendor queue after checking the live MGP shop's item, price and reserve; persist the item baseline and require inventory growth. Unverified purchases are not replayed, and required-purchase failures pause independently of optional feeding policy.
- Debug x64 builds use isolated output; release version remains 1.1.0.1. Permit-cycle and owned-parent collection, randomized G2/G3 registration, and intermediate rank-40 retirement have live verification. Interrupted collection recovery and G9/rank-50 acceptance remain outstanding.
- Adopt an interrupted required-permit purchase from its exact native confirmation without replaying the purchase. Match the parent shop, item, quantity and live price, recheck reserves, and require inventory growth after the observed Yes button.
- Reach the breeder on foot and select exact retained stock through the native inventory menu. Verify the game's reserved stock slots and displayed fee before Commence and its owned confirmation; preserve the gil reserve and reconcile Proof of Covering before starting the existing 24-hour wait.

## 2026-08-28 - I237 race chocobo breeding

- Added per-character target-pedigree planning with deterministic enumeration of every fledgling, retired form, covering permission, and proof in item range `9560-9614`. Plans retain exact container/slot evidence, deterministic capacity and slot tie-breaking, target feeding, useful-candidate racing, missing-sex recovery, and 24-hour covering eligibility.
- Added persisted target-cycle ownership, requested inputs, phases, exact selection/action evidence, pause requests, transition times, and one-time migration of legacy covering waits. Purchases and one-session adaptive feed rounds persist intent before acting and reconcile fresh inventory/stat evidence before advancing.
- Retained the fail-open `ChokeAbo.Breeding.ShouldBlockRacing.V1` bool endpoint and added strict JSON V2 Ensure, Status, and Pause endpoints for VERMAXION target mode. Manual breeding no longer auto-starts, and V2 pause requests stop only target-owned work at a safe boundary.
- Added `/chokeabo dpopup`, a passive one-session-at-a-time recorder for retirement, covering selector, fledgling selector, and adoption evidence. Capture sessions append addon lifecycle/setup/node/event/list-owner, racer, and exact inventory delta data to Markdown files in the plugin configuration folder.
- Removed guessed first-row and generic dialog selections. Retirement, covering, fledgling registration, and adoption stop at named capture boundaries until the operator supplies `retirement.md`, `cselector.md`, `fselector.md`, and `adoption.md`; live target-cycle acceptance remains pending.
- The Debug x64 project builds successfully without a version bump or new dependency. Runtime dialog mapping and live-game verification were not performed.

## 2026-07-01

- Restored the delayed GoldSaucerInfo Chocobo tab callback sequence with payload `130` and payload `131` fallback: `/callback GoldSaucerInfo true 0 1 130`, `/callback GoldSaucerInfo true 19 0 130`, `/callback GoldSaucerInfo true 0 1 131`, and `/callback GoldSaucerInfo true 19 0 131`.

## 2026-03-25

- Bootstrapped the `Choke-abo` repository shell.
- Added the Dalamud project, solution, plugin manifest, windows, and DTR/Ko-fi baseline.
- Added icon assets at `images\iconHQ.png` and `images\icon.png`.
- Added the initial import guide and README.
