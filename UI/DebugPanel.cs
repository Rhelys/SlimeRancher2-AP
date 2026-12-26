#if DEBUG
using Il2CppMonomiPark.SlimeRancher.Player.PlayerItems;
using SlimeRancher2AP.Archipelago;
using SlimeRancher2AP.Data;
using SlimeRancher2AP.Utils;
using UnityEngine;

namespace SlimeRancher2AP.UI;

/// <summary>
/// Debug-only IMGUI panel for testing item grants and location checks without
/// an Archipelago server. Only compiled and registered in Debug builds.
/// Toggle with F9. Use Q/E to page through sections.
/// </summary>
public class DebugPanel : MonoBehaviour
{
    public DebugPanel(IntPtr handle) : base(handle) { }

    private bool _visible = false;
    private int  _page    = 0;

    private CursorLockMode _savedLockMode;
    private bool           _savedCursorVisible;

    // Fake item indices for grants; far above any real one.
    private int _debugItemIndex = 9000;

    // PanelX is computed from Screen.width: right-anchored, clear of the StatusHUD.
    private const float PanelY  = 10;
    private const float PanelW  = 340;
    private const float BtnH    = 26;
    private const float Gap     = 4;
    private const float LabelH  = 20;
    private const int   Pages   = 12;

    private float _tpX = 0f;
    private float _tpY = 0f;
    private float _tpZ = 0f;

    private void Awake() => Instance = this;

    private void Update()
    {
        var kb = UnityEngine.InputSystem.Keyboard.current;

        if (kb?.f9Key.wasPressedThisFrame == true)
        {
            _visible = !_visible;
            if (_visible)
            {
                _savedLockMode      = Cursor.lockState;
                _savedCursorVisible = Cursor.visible;
                Cursor.lockState    = CursorLockMode.None;
                Cursor.visible      = true;
            }
            else
            {
                Cursor.lockState = _savedLockMode;
                Cursor.visible   = _savedCursorVisible;
            }
        }

        // In Update, not OnGUI, which would double-fire.
        if (_visible)
        {
            if (kb?.qKey.wasPressedThisFrame == true) PagePrev();
            if (kb?.eKey.wasPressedThisFrame == true) PageNext();
        }
    }

    // Profiled: OnGUI dispatches every frame even while hidden.
    private static readonly System.Action _drawBody = () => Instance?.DrawGui();
    private static DebugPanel? Instance;

    private void OnGUI() => ModProfiler.Time("DebugPanel.OnGUI", _drawBody);

    private void DrawGui()
    {
        if (!_visible) return;

        try
        {
            float x = Screen.width - PanelW - 10;
            float y = PanelY;

            GUI.Box(new Rect(x, y, PanelW, 28), $"AP Debug  [F9 close]  [Page {_page + 1}/{Pages}  Q/E prev/next]");
            y += 32;

            // Player coordinates, on every page
            var playerGo = SceneContext.Instance?.Player;
            string coordText = playerGo != null
                ? $"Pos: ({playerGo.transform.position.x:F1}, {playerGo.transform.position.y:F1}, {playerGo.transform.position.z:F1})"
                : "Pos: (no player / main menu)";
            var coordPrev = GUI.color;
            GUI.color = new Color(0.7f, 1f, 0.7f);
            GUI.Label(new Rect(x + 4, y, PanelW - 8, LabelH), coordText);
            GUI.color = coordPrev;
            y += LabelH + 4;

            switch (_page)
            {
                case 0: DrawPageRegionAndUpgrades(x, y);  break;
                case 1: DrawPageGadgetsTeleporters(x, y); break;
                case 2: DrawPageGadgetsDeployment(x, y);  break;
                case 3: DrawPageFiller(x, y);              break;
                case 4: DrawPageDumps(x, y);               break;
                case 5: DrawPageDumps2(x, y);              break;
                case 6: DrawPageMisc(x, y);                break;
                case 7: DrawPageMisc2(x, y);               break;
                case 8: { float ny = DrawPageRadiant(x, y); DrawPageWeatherDumps(x, ny); break; }
                case 9: { float ny = DrawPageTeleport(x, y); DrawPageGoals(x, ny); break; }
                case 10: DrawPagePlortsA(x, y);            break;
                case 11: DrawPagePlortsB(x, y);            break;
            }

            // Bottom-anchored, so an overflowing page can't cover them.
            float navY = Screen.height - BtnH - 10;
            if (GUI.Button(new Rect(x,                 navY, 100, BtnH), "◀ Prev (Q)")) PagePrev();
            if (GUI.Button(new Rect(x + PanelW - 100,  navY, 100, BtnH), "Next ▶ (E)")) PageNext();
        }
        catch (System.Exception ex)
        {
            Logger.Error($"[AP] DebugPanel.OnGUI exception: {ex}");
        }
    }

    // -------------------------------------------------------------------------
    // Pages
    // -------------------------------------------------------------------------

    private void DrawPageRegionAndUpgrades(float x, float y)
    {
        y = SectionLabel(x, y, "Region Access");
        y = ItemBtn(x, y, "Ember Valley Access",      ItemTable.EmberValleyAccess);
        y = ItemBtn(x, y, "Starlight Strand Access",  ItemTable.StarlightStrandAccess);
        y = ItemBtn(x, y, "Powderfall Bluffs Access", ItemTable.PowderfallBluffsAccess);

        y = SectionLabel(x, y, "Upgrades");
        y = ItemBtn(x, y, "Progressive Health Tank",        ItemTable.ProgressiveHealthTank);
        y = ItemBtn(x, y, "Progressive Energy Tank",        ItemTable.ProgressiveEnergyTank);
        y = ItemBtn(x, y, "Progressive Extra Tank",         ItemTable.ProgressiveExtraTank);
        y = ItemBtn(x, y, "Progressive Jetpack",            ItemTable.ProgressiveJetpack);
        y = ItemBtn(x, y, "Water Tank",                     ItemTable.WaterTank);
        y = ItemBtn(x, y, "Progressive Dash Boots",         ItemTable.ProgressiveDashBoots);
        y = ItemBtn(x, y, "Progressive Tank Booster",       ItemTable.ProgressiveTankBooster);
        y = ItemBtn(x, y, "Progressive Power Injector",     ItemTable.ProgressivePowerInjector);
        y = ItemBtn(x, y, "Progressive Regenerator",        ItemTable.ProgressiveRegenerator);
        y = ItemBtn(x, y, "Progressive Golden Sureshot",    ItemTable.ProgressiveGoldenSureshot);
        y = ItemBtn(x, y, "Progressive Shadow Sureshot",    ItemTable.ProgressiveShadowSureshot);
        y = ItemBtn(x, y, "Progressive Tank Guard",         ItemTable.ProgressiveTankGuard);
        y = ItemBtn(x, y, "Pulse Wave",           ItemTable.PulseWave);
        y = ItemBtn(x, y, "Resource Harvester",   ItemTable.ResourceHarvester);
        y = ItemBtn(x, y, "Drone Archive Key",    ItemTable.DroneArchiveKey);

    }

    private void DrawPageGadgetsTeleporters(float x, float y)
    {
        y = SectionLabel(x, y, "Crafting Components");
        y = ItemBtn(x, y, "Archive Key Component",  ItemTable.ArchiveKeyComponent);
        y = ItemBtn(x, y, "Sureshot Module",         ItemTable.SureshotModule);
        y = ItemBtn(x, y, "Tank Liner",              ItemTable.TankLiner);
        y = ItemBtn(x, y, "Heart Cell",              ItemTable.HeartCell);
        y = ItemBtn(x, y, "Power Chip",              ItemTable.PowerChip);
        y = ItemBtn(x, y, "Dash Boot Module",        ItemTable.DashBootModule);
        y = ItemBtn(x, y, "Jetpack Drive",           ItemTable.JetpackDrive);
        y = ItemBtn(x, y, "Storage Cell",            ItemTable.StorageCell);
        y = ItemBtn(x, y, "Shadow Sureshot Module",  ItemTable.ShadowSureshotModule);
        y = ItemBtn(x, y, "Injector Module",         ItemTable.InjectorModule);
        y = ItemBtn(x, y, "Regen Module",            ItemTable.RegenModule);
        y = ItemBtn(x, y, "Vac Tank",                ItemTable.VacTank);

        y = SectionLabel(x, y, "Zone Teleporters");
        y = ItemBtn(x, y, "Teleporter (Ember Valley)",      ItemTable.TeleporterEmberValley);
        y = ItemBtn(x, y, "Teleporter (Starlight Strand)",  ItemTable.TeleporterStarlightStrand);
        y = ItemBtn(x, y, "Teleporter (Powderfall Bluffs)", ItemTable.TeleporterPowderfallBluffs);
        y = ItemBtn(x, y, "Teleporter (Grey Labyrinth)",    ItemTable.TeleporterGreyLabyrinth);

        y = SectionLabel(x, y, "Home Teleporters");
        y = ItemBtn(x, y, "Home Teleporter Blue",   ItemTable.HomeTeleporterBlue);
        y = ItemBtn(x, y, "Home Teleporter Green",  ItemTable.HomeTeleporterGreen);
        y = ItemBtn(x, y, "Home Teleporter Red",    ItemTable.HomeTeleporterRed);
        y = ItemBtn(x, y, "Home Teleporter Yellow", ItemTable.HomeTeleporterYellow);
    }

    private void DrawPageGadgetsDeployment(float x, float y)
    {
        y = SectionLabel(x, y, "Warp Depots");
        y = ItemBtn(x, y, "Warp Depot (Grey/Ember Valley)", ItemTable.WarpDepotGrey);
        y = ItemBtn(x, y, "Warp Depot (Berry)",             ItemTable.WarpDepotBerry);
        y = ItemBtn(x, y, "Warp Depot (Violet)",            ItemTable.WarpDepotViolet);
        y = ItemBtn(x, y, "Warp Depot (Snowy)",             ItemTable.WarpDepotSnowy);

        y = SectionLabel(x, y, "Functional Gadgets");
        y = ItemBtn(x, y, "Market Link",          ItemTable.MarketLink);
        y = ItemBtn(x, y, "Super Hydro Turret",   ItemTable.SuperHydroTurret);
        y = ItemBtn(x, y, "Portable Scare Slime", ItemTable.PortableScareSlime);
        y = ItemBtn(x, y, "Gordo Snare Advanced", ItemTable.GordoSnareAdvanced);
        y = ItemBtn(x, y, "Med Station",          ItemTable.MedStation);
        y = ItemBtn(x, y, "Dream Lantern T2",     ItemTable.DreamLanternT2);
        y = ItemBtn(x, y, "Refinery Link",        ItemTable.RefineryLink);
        y = ItemBtn(x, y, "Portable Fabricator",  ItemTable.PortableFabricator);

        y = SectionLabel(x, y, "Special Access");
        GUI.color = new Color(1f, 1f, 0.6f);
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Unlock: Radiant Projector Blueprint (?)"))
            ItemHandler.DebugGrantRadiantProjector();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Grant: Radiant Projector Unit (skip craft)"))
            ItemHandler.DebugGrantRadiantProjectorUnit();
        y += BtnH + Gap;
        GUI.color = Color.white;

        y = SectionLabel(x, y, $"Treasure Pod Keys  (mode: {Plugin.Instance.ApClient.SlotData?.TreasurePodKeys ?? "-"})");
        y = ItemBtn(x, y, "Treasure Pod Key",                     ItemTable.TreasurePodKey);
        y = ItemBtn(x, y, "Treasure Pod Key - Rainbow Fields",    ItemTable.TreasurePodKeyRainbowFields);
        y = ItemBtn(x, y, "Treasure Pod Key - Ember Valley",      ItemTable.TreasurePodKeyEmberValley);
        y = ItemBtn(x, y, "Treasure Pod Key - Starlight Strand",  ItemTable.TreasurePodKeyStarlightStrand);
        y = ItemBtn(x, y, "Treasure Pod Key - Powderfall Bluffs", ItemTable.TreasurePodKeyPowderfallBluffs);

        y = SectionLabel(x, y, $"Drone Access Key  (on: {Plugin.Instance.ApClient.SlotData?.DroneAccessKey.ToString() ?? "-"})");
        y = ItemBtn(x, y, "Drone Access Key",                     ItemTable.DroneAccessKey);

        y = SectionLabel(x, y, $"Rancher Contact  (on: {Archipelago.RancherCallTuner.IsActive}, held {Archipelago.RancherCallTuner.Held}/{Archipelago.RancherCallTuner.Total})");
        y = ItemBtn(x, y, "Progressive Rancher Contact",          ItemTable.ProgressiveRancherContact);
    }

    private float DrawPageFiller(float x, float y)
    {
        y = SectionLabel(x, y, "Useful");
        y = ItemBtn(x, y, "Quantum Drone Station", ItemTable.QuantumDroneStation);

        y = SectionLabel(x, y, "Newbucks");
        y = ItemBtn(x, y, "250 Newbucks",  ItemTable.Newbucks250);
        y = ItemBtn(x, y, "500 Newbucks",  ItemTable.Newbucks500);
        y = ItemBtn(x, y, "1000 Newbucks", ItemTable.Newbucks1000);

        y = SectionLabel(x, y, "Plort Caches (10x random assortment → Refinery)");
        y = ItemBtn(x, y, "Common Plort Cache",   ItemTable.CommonPlortCache);
        y = ItemBtn(x, y, "Uncommon Plort Cache", ItemTable.UncommonPlortCache);
        y = ItemBtn(x, y, "Rare Plort Cache",     ItemTable.RarePlortCache);

        y = SectionLabel(x, y, "Craft Caches (10x random assortment → Refinery)");
        y = ItemBtn(x, y, "Rainbow Fields Craft Cache",    ItemTable.RainbowFieldsCraftCache);
        y = ItemBtn(x, y, "Ember Valley Craft Cache",      ItemTable.EmberValleyCraftCache);
        y = ItemBtn(x, y, "Starlight Strand Craft Cache",  ItemTable.StarlightStrandCraftCache);
        y = ItemBtn(x, y, "Powderfall Bluffs Craft Cache", ItemTable.PowderfallBluffsCraftCache);
        y = ItemBtn(x, y, "Grey Labyrinth Craft Cache",    ItemTable.GreyLabyrinthCraftCache);
        y = ItemBtn(x, y, "Rare Craft Cache",              ItemTable.RareCraftCache);

        // Only gate anything while the matching option is on.
        y = SectionLabel(x, y, "Ranch Plots (debug counter grants)");
        y = ItemBtn(x, y, "Ranch Plot: Conservatory",  ItemTable.RanchPlotConservatory);
        y = ItemBtn(x, y, "Ranch Plot: The Gully",     ItemTable.RanchPlotGully);
        y = ItemBtn(x, y, "Ranch Plot: The Tidepools", ItemTable.RanchPlotTidepools);
        y = ItemBtn(x, y, "Ranch Plot: The Archway",   ItemTable.RanchPlotArchway);
        y = ItemBtn(x, y, "Ranch Plot: The Den",       ItemTable.RanchPlotDen);
        y = ItemBtn(x, y, "Ranch Plot: The Digsite",   ItemTable.RanchPlotDigsite);
        y = ItemBtn(x, y, "Corral Plans",              ItemTable.CorralPlans);
        y = ItemBtn(x, y, "Garden Plans",              ItemTable.GardenPlans);
        y = ItemBtn(x, y, "Corral Upgrade: Walls",     ItemTable.CorralUpgradeWalls);
        y = ItemBtn(x, y, "Coop Upgrade: Walls",       ItemTable.CoopUpgradeWalls);

        return y;
    }

    private void DrawPageMisc(float x, float y)
    {
        y = SectionLabel(x, y, "Filler (misc)");
        y = ItemBtn(x, y, "Slime Ring",          ItemTable.SlimeRing);

        y = SectionLabel(x, y, "Traps");
        y = ItemBtn(x, y, "Tarr Spawn Trap",     ItemTable.TrapTarrSpawn);
        y = ItemBtn(x, y, "Teleport Trap",       ItemTable.TrapTeleport);
        y = ItemBtn(x, y, "Weather Change",      ItemTable.WeatherChange);
        y = ItemBtn(x, y, "Tarr Rain Trap",      ItemTable.TrapTarrRain);
        y = ItemBtn(x, y, "Vacpack Spew Trap",   ItemTable.TrapVacExpel);
        y = ItemBtn(x, y, "Vacpack Fill Trap",   ItemTable.TrapVacFill);

        y = SectionLabel(x, y, "Diagnostics");
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Plort IdentifiableType Names → Log"))
        {
            var types = Resources.FindObjectsOfTypeAll<IdentifiableType>();
            var plorts = System.Linq.Enumerable.OrderBy(
                System.Linq.Enumerable.Where(types, t => t.name.Contains("Plort", System.StringComparison.OrdinalIgnoreCase)),
                t => t.name);
            Logger.Info("[AP-Debug] Plort IdentifiableType names:");
            foreach (var t in plorts)
                Logger.Info($"  {t.name}");
        }
        y += BtnH + Gap;

        y = SectionLabel(x, y, "Vacpack Spew (manual test)");
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Spew — dump all slots"))
        {
            var playerState = SceneContext.Instance?.PlayerState;
            var vac  = playerState?.VacuumItem;
            var ammo = playerState?.Ammo;
            if (vac == null || ammo == null)
            {
                Logger.Warning("[AP-Debug] VacpackSpew: PlayerState/VacuumItem/Ammo null — load into a game first");
            }
            else
            {
                var slots = ammo.Slots;
                int expelled = 0;
                for (int i = 0; i < slots.Count; i++)
                {
                    var slot = slots[i];
                    if (slot == null || slot.Id == null || slot.Count <= 0) continue;
                    int count = slot.Count;
                    var meta  = slot.Metadata;
                    Logger.Info($"[AP-Debug] VacpackSpew: slot {i} has {count}× '{slot.Id.name}' — expelling");
                    for (int j = 0; j < count; j++)
                        vac.Expel(meta, false, 0f, false);
                    ammo.Clear(i);  // remove from slot data after spawning world objects
                    expelled += count;
                }
                Logger.Info($"[AP-Debug] VacpackSpew: expelled {expelled} total item(s)");
            }
        }
        y += BtnH + Gap;

        y = SectionLabel(x, y, "Location Checks");
        y = CheckBtn(x, y, "Treasure Pod 1", 819000);
        y = CheckBtn(x, y, "Gordo 1",        819250);
        y = CheckBtn(x, y, "Map Node 1",     819300);

        y = SectionLabel(x, y, "Ghost Drone Spawners");

        GUI.color = new Color(0.7f, 1f, 0.9f);
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Ghost Drone Spawners (→ log)"))
            LocationDumper.DumpGhostDroneSpawners();
        y += BtnH + Gap;

        GUI.color = new Color(0.4f, 1f, 0.7f);
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Force Spawn Ghost Drones Now (bypass guards)"))
            SlimeRancher2AP.Patches.LocationPatches.ComponentAcqDroneSpawnerFix.ForceSpawnAllDebug();
        y += BtnH + Gap;

        GUI.color = Color.white;

        y = SectionLabel(x, y, "Plort Market (debug)");
        GUI.color = new Color(1f, 0.4f, 0.4f);
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Saturate Market (max saturation / min prices)"))
        {
            if (!SlimeRancher2AP.Patches.EconomyPatches.PlortMarketModePatch.DebugForceSaturate())
                Logger.Warning("[AP-Debug] Market: PlortEconomyDirector not ready — load into a game first.");
        }
        y += BtnH + Gap;

        GUI.color = new Color(0.4f, 0.8f, 1f);
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Apply 20% Market Recovery"))
        {
            if (!SlimeRancher2AP.Patches.EconomyPatches.PlortMarketModePatch.DebugApplyRecoveryStep(0.20f))
                Logger.Warning("[AP-Debug] Market: PlortEconomyDirector not ready — load into a game first.");
        }
        y += BtnH + Gap;

        GUI.color = new Color(0.4f, 0.8f, 1f);
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Apply 10% Market Recovery"))
        {
            if (!SlimeRancher2AP.Patches.EconomyPatches.PlortMarketModePatch.DebugApplyRecoveryStep(0.10f))
                Logger.Warning("[AP-Debug] Market: PlortEconomyDirector not ready — load into a game first.");
        }
        y += BtnH + Gap;

        GUI.color = Color.white;

        GUI.color = Color.white;
    }

    /// <summary>
    /// Second half of the Misc page. Long pages are split because they run off-screen and IMGUI
    /// scroll views are stripped in IL2CPP.
    /// </summary>
    private void DrawPageMisc2(float x, float y)
    {
        y = SectionLabel(x, y, "DeathLink");
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Kill Player (DeathLink)"))
            DeathLinkHandler.KillPlayer();
        y += BtnH + Gap;

        y = SectionLabel(x, y, "Save Guard");
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Associate current save with AP slot"))
            SaveGuard.ForceAssociateCurrentSave();
        y += BtnH + Gap;

        // Straight to the queue (TierFor needs AP flags) — shows the rate limit too.
        y = SectionLabel(x, y, "Prismacore Hunt");
        GUI.Label(new Rect(x + 4, y, PanelW - 8, LabelH),
            $"Prisma Shards: {Archipelago.PrismaShardHandler.Progress}   " +
            $"encounter {(Archipelago.PrismaShardHandler.IsEncounterUnlocked ? "UNLOCKED" : "SEALED")}");
        y += LabelH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Grant Prisma Shard"))
            ItemHandler.ApplyById(ItemTable.PrismaShard, -1);
        y += BtnH + Gap;
        y = ItemBtn(x, y, "Nullifier", ItemTable.Nullifier);
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Ring all loaded Harmonizer bells"))
            PrismacoreFulfiller.RingAllBells();
        y += BtnH + Gap;

        y = SectionLabel(x, y, $"Harmonizers  (randomized: {Archipelago.HarmonizerHandler.IsActive})");
        y = ItemBtn(x, y, "Harmonizer - Waterworks",  ItemTable.HarmonizerWaterworks);
        y = ItemBtn(x, y, "Harmonizer - Lava Depths", ItemTable.HarmonizerLavaDepths);
        y = ItemBtn(x, y, "Harmonizer - Dreamland",   ItemTable.HarmonizerDreamland);
        y = ItemBtn(x, y, "Harmonizer - Terrarium",   ItemTable.HarmonizerTerrarium);
        y = ItemBtn(x, y, "Harmonizer - Core Path",   ItemTable.HarmonizerCorePath);

        y = SectionLabel(x, y, "Shop Catalog");
        GUI.Label(new Rect(x + 4, y, PanelW - 8, LabelH),
            Archipelago.ShopCatalogHandler.IsActive
                ? $"Catalog {Archipelago.ShopCatalogHandler.Held}/" +
                  $"{Archipelago.ShopCatalogHandler.Total}   " +
                  $"{Archipelago.ShopCatalogHandler.LockedCount()} locked"
                : "Not active in this seed");
        y += LabelH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Grant Progressive Shop Catalog"))
            ItemHandler.ApplyById(ItemTable.ProgressiveShopCatalog, -1);
        y += BtnH + Gap;

        y = SectionLabel(x, y, "Vac Palettes");
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Grant next unowned palette"))
            ItemHandler.DebugGrantNextPalette();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Log palette ownership"))
            ItemHandler.DebugLogPaletteOwnership();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Repair owned palettes (unlock pedia)"))
            ItemHandler.DebugRepairOwnedPalettes();
        y += BtnH + Gap;

        y = SectionLabel(x, y, "Item Notifications");
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Test: Major popup"))
            ItemNotifier.DebugShowMajor("Progressive Vacpack Upgrade");
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Test: Burst of 8 (rate limit)"))
            for (int i = 1; i <= 8; i++) ItemNotifier.DebugShowMajor($"Test Item {i}");
        y += BtnH + Gap;

        y = SectionLabel(x, y, "Performance");
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Log Mod Frame Cost (per-Tick ms)"))
            ModProfiler.Report();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Reset Frame Cost Counters"))
        {
            ModProfiler.Reset();
            Logger.Info("[AP-Perf] Counters reset — play for a while, then log again.");
        }
        y += BtnH + Gap;

        // Log-and-cancel instead of enforcing, for free roaming.
        y = SectionLabel(x, y, "Zone Protection");
        bool suppressed = GateReturnEnforcer.SuppressReturn;
        GUI.color = suppressed ? new Color(1f, 0.75f, 0.4f) : new Color(0.4f, 1f, 0.4f);
        if (GUI.Button(new Rect(x, y, PanelW, BtnH),
                suppressed ? "Gate return SUPPRESSED (click to enforce)"
                           : "Gate return ENFORCED (click to suppress)"))
            GateReturnEnforcer.SuppressReturn = !suppressed;
        GUI.color = Color.white;
        y += BtnH + Gap;
    }

    private float DrawPageRadiant(float x, float y)
    {
        y = SectionLabel(x, y, "Radiant Spawn Rate");

        GUI.color = new Color(1f, 0.85f, 0.4f);
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Set All Bag Sizes → 2  (every other spawn radiant)"))
            LocationDumper.SetRadiantBagSizes(2);
        y += BtnH + Gap;

        GUI.color = new Color(0.5f, 1f, 0.5f);
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Force Radiant Spawn ON  (Harmony Postfix override)"))
            LocationDumper.SetForceRadiantSpawn(true);
        y += BtnH + Gap;

        GUI.color = new Color(1f, 0.5f, 0.5f);
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Force Radiant Spawn OFF (restore normal bag draws)"))
            LocationDumper.SetForceRadiantSpawn(false);
        y += BtnH + Gap;

        GUI.color = Color.white;
        y = SectionLabel(x, y, "Gold / Lucky Spawn Weight");

        GUI.color = new Color(1f, 0.85f, 0.4f);
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Set Gold/Lucky Weight → 1000  (near-guaranteed spawn)"))
            LocationDumper.SetGoldLuckySpawnWeight(1000f);
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Set Gold/Lucky Weight → 100   (very frequent)"))
            LocationDumper.SetGoldLuckySpawnWeight(100f);
        y += BtnH + Gap;

        GUI.color = Color.white;
        return y;
    }

    private float DrawPageGoals(float x, float y)
    {
        y = SectionLabel(x, y, "Goal Triggers");

        GUI.color = new Color(0.6f, 1f, 0.6f);
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Force Goal Complete"))
            GoalHandler.NotifyGoalComplete();
        y += BtnH + Gap;

        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Force Check (newbucks / slimepedia / plorts)"))
            GoalHandler.DebugForceCheck();
        y += BtnH + Gap;

        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Set Lifetime Newbucks = Goal Amount"))
            GoalHandler.DebugSetLifetimeNewbucksToGoal();
        y += BtnH + Gap;

        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Sim: Prismacore — Stabilize"))
            GoalHandler.DebugSimPrismacore();
        y += BtnH + Gap;

        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Sim: Labyrinth — Open Both Gates"))
            GoalHandler.DebugSimLabyrinth();
        y += BtnH + Gap;

        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Sim: Plort Sales — Fill All To Target"))
            GoalHandler.DebugSimPlortSales();
        y += BtnH + Gap;

        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Log Slimepedia Goal Progress"))
            GoalHandler.LogSlimepediaProgress();
        y += BtnH + Gap;

        GUI.color = Color.white;

        y = SectionLabel(x, y, "Upgrade Components");
        y = ItemBtn(x, y, "Grant: Archive Key Component", ItemTable.ArchiveKeyComponent);
        return y;
    }

    private float DrawPageDumps(float x, float y)
    {
        GUI.color = new Color(1f, 0.9f, 0.5f);

        y = SectionLabel(x, y, "Location / Asset Dumps (→ BepInEx log)");
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Locations"))
            LocationDumper.DumpAll();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Gadget Names"))
            LocationDumper.DumpGadgets();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Pedia Entries"))
            LocationDumper.DumpPedia();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Upgrade Components"))
            LocationDumper.DumpUpgradeComponents();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump IdentifiableTypes"))
            LocationDumper.DumpIdentifiableTypes();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Slime Zones (NativeZones)"))
            LocationDumper.DumpSlimeZones();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump IdentType Zones (showForZones)"))
            LocationDumper.DumpIdentifiableTypeZones();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Conversations (gifts)"))
            LocationDumper.DumpConversations();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Conversation Conditions"))
            LocationDumper.DumpConversationConditions();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Conversation Selection (cooldowns, state)"))
            ConversationDumper.Dump();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Prismacore State"))
            LocationDumper.DumpPrismacoreState();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump World Switches (gate IDs)"))
            LocationDumper.DumpWorldSwitches();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Access Doors"))
            LocationDumper.DumpAccessDoors();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Slime Gates"))
            LocationDumper.DumpSlimeGates();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Puzzle Slot Lockables"))
            LocationDumper.DumpPuzzleSlotLockables();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Scene Groups"))
            LocationDumper.DumpSceneGroups();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Shop Items (open shop UI first)"))
            LocationDumper.DumpShopItems();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Shop UI Images (select item first)"))
            LocationDumper.DumpShopUiImages();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Shop Conditions (open shop UI first)"))
            LocationDumper.DumpShopItemConditions();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Research Drone Archives"))
            LocationDumper.DumpResearchDroneArchives();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Research Drone State (read flags)"))
            LocationDumper.DumpResearchDroneState();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Land Plots (open a plot UI once first)"))
            LocationDumper.DumpLandPlots();
        y += BtnH + Gap;

        GUI.color = Color.white;
        return y;
    }

    /// <summary>Second half of the dumps page (see <see cref="DrawPageMisc2"/> on splitting).</summary>
    private float DrawPageDumps2(float x, float y)
    {
        GUI.color = new Color(1f, 0.9f, 0.5f);

        y = SectionLabel(x, y, "Palettes");
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Palettes (all vac/ranch styles)"))
            LocationDumper.DumpPalettes();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Gigi Rewards Kiosk"))
            LocationDumper.DumpRewardsKiosk();
        y += BtnH + Gap;

        y = SectionLabel(x, y, "Spawn Weights");

        // ── Live loaded-scene list ────────────────────────────────────────────
        // Zone scenes highlighted — check a new sub-area has loaded before exporting.
        var prevColor = GUI.color;
        int sceneCount = UnityEngine.SceneManagement.SceneManager.sceneCount;
        for (int si = 0; si < sceneCount; si++)
        {
            var sc = UnityEngine.SceneManagement.SceneManager.GetSceneAt(si);
            bool isZone = sc.name.StartsWith("zone", System.StringComparison.OrdinalIgnoreCase);
            GUI.color = isZone ? new Color(0.4f, 1f, 0.7f) : new Color(0.4f, 0.4f, 0.5f);
            GUI.Label(new Rect(x + 4, y, PanelW - 8, LabelH), sc.name);
            y += LabelH;
        }
        if (sceneCount == 0)
        {
            GUI.color = new Color(0.4f, 0.4f, 0.5f);
            GUI.Label(new Rect(x + 4, y, PanelW - 8, LabelH), "(no scenes loaded)");
            y += LabelH;
        }
        GUI.color = prevColor;
        y += Gap;

        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Slime Spawn Weights (PeriodicActorSpawner)"))
            LocationDumper.DumpSlimeSpawnWeights();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Export Spawn JSON (append/merge)"))
            LocationDumper.ExportSpawnRatesJson();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Clear Spawn JSON"))
            LocationDumper.ClearSpawnRatesJson();
        y += BtnH + Gap;

        y = SectionLabel(x, y, "Radiant Dumps");
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Radiant Slimes (pedia + bag sizes)"))
            LocationDumper.DumpRadiantSlimes();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Radiant Bag State"))
            LocationDumper.DumpRadiantBagState();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Allow Radiant Query"))
            LocationDumper.DumpAllowRadiantQuery();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Feral Spawner Radiant Flags"))
            LocationDumper.DumpFeralSpawners();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Gold/Lucky Spawn Weights"))
            LocationDumper.DumpGoldLuckySpawnWeights();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Map Tracker Logic"))
            Archipelago.LogicTracker.LogState();
        y += BtnH + Gap;

        GUI.color = Color.white;
        return y;
    }

    private float DrawPageWeatherDumps(float x, float y)
    {
        GUI.color = new Color(0.7f, 0.9f, 1f);

        y = SectionLabel(x, y, "Weather Dumps (→ BepInEx log)");

        GUI.color = new Color(1f, 0.9f, 0.5f);
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Weather Patterns (transition graphs)"))
            LocationDumper.DumpWeatherPatterns();
        y += BtnH + Gap;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Dump Weather Registry (runtime state)"))
            LocationDumper.DumpWeatherRegistry();
        y += BtnH + Gap;

        GUI.color = Color.white;
        return y;
    }

    private float DrawPageTeleport(float x, float y)
    {
        // ── NoClip toggle ────────────────────────────────────────────────────
        y = SectionLabel(x, y, "Movement");
        bool noclip = NoClipManager.IsActive;
        GUI.color = noclip ? new Color(0.4f, 1f, 0.4f) : Color.white;
        if (GUI.Button(new Rect(x, y, PanelW, BtnH),
                noclip ? "NoClip  ON  [Space=up  LCtrl=down  LShift=5x]  (click to disable)"
                       : "NoClip  OFF  (click to enable)"))
            NoClipManager.Toggle();
        GUI.color = Color.white;
        y += BtnH + Gap;

        // ── Current position readout ─────────────────────────────────────────
        y = SectionLabel(x, y, "Coordinate Teleport");
        try
        {
            var pos = GetMotor()?._transientPosition;
            if (pos.HasValue)
            {
                GUI.color = new Color(0.6f, 1f, 0.6f);
                GUI.Label(new Rect(x + 4, y, PanelW - 8, LabelH),
                    $"Current:  X {pos.Value.x:F1}   Y {pos.Value.y:F1}   Z {pos.Value.z:F1}");
                GUI.color = Color.white;
            }
        }
        catch { /* SceneContext not ready */ }
        y += LabelH + Gap;

        if (!noclip)
        {
            GUI.color = new Color(1f, 0.75f, 0.4f);
            GUI.Label(new Rect(x + 4, y, PanelW - 8, LabelH), "Enable NoClip above to use teleport.");
            GUI.color = Color.white;
            return y + LabelH + Gap;
        }

        // ── Coordinate input ─────────────────────────────────────────────────
        // Clipboard paste (all three or per axis), plus ± step buttons.
        GUI.color = new Color(0.8f, 0.8f, 1f);
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), "Paste X Y Z from Clipboard"))
        {
            if (TryParseThreeFloats(GUIUtility.systemCopyBuffer, out float px, out float py, out float pz))
            {
                _tpX = px; _tpY = py; _tpZ = pz;
                Logger.Info($"[AP] TeleportPage: pasted X={px:F2} Y={py:F2} Z={pz:F2}");
            }
            else
                Logger.Warning($"[AP] TeleportPage: clipboard '{GUIUtility.systemCopyBuffer}' could not be parsed as X Y Z");
        }
        GUI.color = Color.white;
        y += BtnH + Gap;

        y = DrawCoordRow(x, y, "X", ref _tpX);
        y = DrawCoordRow(x, y, "Y", ref _tpY);
        y = DrawCoordRow(x, y, "Z", ref _tpZ);
        y += 4;

        // ── Action buttons ───────────────────────────────────────────────────
        float half = (PanelW - Gap) / 2f;

        GUI.color = new Color(0.4f, 1f, 0.4f);
        if (GUI.Button(new Rect(x, y, half, BtnH), "Teleport"))
        {
            try
            {
                GetMotor()?.SetPosition(new Vector3(_tpX, _tpY, _tpZ));
                Logger.Info($"[AP] Teleport → ({_tpX:F2}, {_tpY:F2}, {_tpZ:F2})");
            }
            catch (System.Exception ex)
            {
                Logger.Error($"[AP] Teleport failed: {ex.Message}");
            }
        }

        GUI.color = new Color(0.7f, 0.7f, 1f);
        if (GUI.Button(new Rect(x + half + Gap, y, half, BtnH), "Fill from Current"))
        {
            try
            {
                var pos = GetMotor()?._transientPosition;
                if (pos.HasValue) { _tpX = pos.Value.x; _tpY = pos.Value.y; _tpZ = pos.Value.z; }
            }
            catch { /* SceneContext not ready */ }
        }

        GUI.color = Color.white;
        y += BtnH + Gap;
        return y;
    }

    /// <summary>
    /// A coordinate row: value, clipboard Paste (GUI.TextField is stripped in IL2CPP) and ± steps.
    /// Returns the next Y.
    /// </summary>
    private float DrawCoordRow(float x, float y, string label, ref float val)
    {
        var ci = System.Globalization.CultureInfo.InvariantCulture;
        var ns = System.Globalization.NumberStyles.Float |
                 System.Globalization.NumberStyles.AllowLeadingSign;

        GUI.color = Color.white;
        const float pasteW = 52f;
        GUI.Label(new Rect(x, y, PanelW - pasteW - Gap, LabelH),
            $"  {label}:  {val.ToString("F2", ci)}");

        GUI.color = new Color(0.8f, 0.8f, 1f);
        if (GUI.Button(new Rect(x + PanelW - pasteW, y, pasteW, LabelH), $"Paste {label}"))
        {
            var clip = GUIUtility.systemCopyBuffer?.Trim();
            if (!string.IsNullOrEmpty(clip) && float.TryParse(clip, ns, ci, out float parsed))
                val = parsed;
            else
                Logger.Warning($"[AP] TeleportPage: clipboard '{clip}' is not a valid float for {label}");
        }
        GUI.color = Color.white;
        y += LabelH + 2;

        float[] steps = { 0.5f, 5f, 50f, 500f };
        float btnW = (PanelW - Gap * (steps.Length * 2 - 1)) / (steps.Length * 2);
        float bx = x;

        for (int i = steps.Length - 1; i >= 0; i--)
        {
            GUI.color = new Color(1f, 0.5f, 0.5f);
            if (GUI.Button(new Rect(bx, y, btnW, BtnH), $"−{steps[i]}")) val -= steps[i];
            bx += btnW + Gap;
        }
        for (int i = 0; i < steps.Length; i++)
        {
            GUI.color = new Color(0.5f, 1f, 0.5f);
            if (GUI.Button(new Rect(bx, y, btnW, BtnH), $"+{steps[i]}")) val += steps[i];
            bx += btnW + Gap;
        }

        GUI.color = Color.white;
        return y + BtnH + Gap + 2;
    }

    /// <summary>Parses "x, y, z", "(x, y, z)" or "Pos: (x, y, z)".</summary>
    private static bool TryParseThreeFloats(string? s, out float a, out float b, out float c)
    {
        a = b = c = 0f;
        if (string.IsNullOrWhiteSpace(s)) return false;

        s = s.Replace("Pos:", "").Replace("(", "").Replace(")", "").Trim();

        var parts = s.Split(new[] { ',', ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 3) return false;

        var ci = System.Globalization.CultureInfo.InvariantCulture;
        var ns = System.Globalization.NumberStyles.Float |
                 System.Globalization.NumberStyles.AllowLeadingSign;
        return float.TryParse(parts[0], ns, ci, out a)
            && float.TryParse(parts[1], ns, ci, out b)
            && float.TryParse(parts[2], ns, ci, out c);
    }

    /// <summary>Returns the player's <see cref="KinematicCharacterController.KinematicCharacterMotor"/>, or null if unavailable.</summary>
    private static KinematicCharacterController.KinematicCharacterMotor? GetMotor()
    {
        var player = SceneContext.Instance?.Player;
        return player?.GetComponent<Il2CppMonomiPark.SlimeRancher.Player.CharacterController.SRCharacterController>()?._motor;
    }

    // 1× each to the vacpack, for plort door testing
    private void DrawPagePlortsA(float x, float y)
    {
        y = SectionLabel(x, y, "Common Plorts ×1 → Vacpack");
        y = PlortBtn(x, y, "Pink",      "PinkPlort");
        y = PlortBtn(x, y, "Tabby",     "TabbyPlort");
        y = PlortBtn(x, y, "Rock",      "RockPlort");
        y = PlortBtn(x, y, "Phosphor",  "PhosphorPlort");
        y = PlortBtn(x, y, "Cotton",    "CottonPlort");
        y = PlortBtn(x, y, "Honey",     "HoneyPlort");
        y = PlortBtn(x, y, "Crystal",   "CrystalPlort");
        y = PlortBtn(x, y, "Boom",      "BoomPlort");
        y = PlortBtn(x, y, "Batty",     "BattyPlort");

        y = SectionLabel(x, y, "Uncommon Plorts ×1 → Vacpack");
        y = PlortBtn(x, y, "Dervish",   "DervishPlort");
        y = PlortBtn(x, y, "Tangle",    "TanglePlort");
        y = PlortBtn(x, y, "Hunter",    "HunterPlort");
        y = PlortBtn(x, y, "Ringtail",  "RingtailPlort");
        y = PlortBtn(x, y, "Flutter",   "FlutterPlort");
        y = PlortBtn(x, y, "Angler",    "AnglerPlort");
        y = PlortBtn(x, y, "Yolky",     "YolkyPlort");
    }

    private void DrawPagePlortsB(float x, float y)
    {
        y = SectionLabel(x, y, "Rare Plorts ×1 → Vacpack");
        y = PlortBtn(x, y, "Hyper",     "HyperPlort");
        y = PlortBtn(x, y, "Twin",      "TwinPlort");
        y = PlortBtn(x, y, "Saber",     "SaberPlort");
        y = PlortBtn(x, y, "Shadow",    "ShadowPlort");
        y = PlortBtn(x, y, "Gold",      "GoldPlort");
        y = PlortBtn(x, y, "Puddle",    "PuddlePlort");
        y = PlortBtn(x, y, "Sloomber",  "SloomberPlort");
        y = PlortBtn(x, y, "Fire",      "FirePlort");
        y = PlortBtn(x, y, "Unstable",  "UnstablePlort");
        y = PlortBtn(x, y, "Stable",    "StablePlort");

        y = SectionLabel(x, y, "Bulk Plorts → Vacpack ×20");
        GUI.color = new Color(1f, 0.85f, 0.2f);
        y = FoodBtn(x, y, "Gold Plort ×20", "GoldPlort");
        GUI.color = new Color(0.7f, 0.5f, 1f);
        y = FoodBtn(x, y, "Shadow Plort ×20 (Shadow Door testing)", "ShadowPlort");
        GUI.color = new Color(0.5f, 0.9f, 1f);
        y = FoodBtn(x, y, "Prisma Plort ×20 (Prismacore testing)", "StablePlort");
        GUI.color = Color.white;

        y = SectionLabel(x, y, "Food → Vacpack ×20 (?) [gordo testing]");
        GUI.color = new Color(1f, 0.9f, 0.6f);
        y = FoodBtn(x, y, "Hen ×20",            "Hen");
        y = FoodBtn(x, y, "Rooster ×20",        "Rooster");
        y = FoodBtn(x, y, "PogoFruit ×20",      "PogoFruit");
        y = FoodBtn(x, y, "MoondewNectar ×20",  "MoondewNectar");
        y = FoodBtn(x, y, "CarrotVeggie ×20",   "CarrotVeggie");
        y = FoodBtn(x, y, "BeetVeggie ×20",     "BeetVeggie");
        GUI.color = Color.white;
    }

    // -------------------------------------------------------------------------
    // Helpers
    // -------------------------------------------------------------------------

    private float SectionLabel(float x, float y, string text)
    {
        var prev = GUI.color;
        GUI.color = new Color(0.7f, 0.9f, 1f);
        GUI.Label(new Rect(x, y, PanelW, LabelH), $"── {text} ──");
        GUI.color = prev;
        return y + LabelH;
    }

    private float ItemBtn(float x, float y, string label, long itemId)
    {
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), label))
            ItemHandler.ApplyById(itemId, _debugItemIndex++);
        return y + BtnH + Gap;
    }

    private float PlortBtn(float x, float y, string label, string typeName)
    {
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), $"{label} Plort ×1"))
            ItemHandler.DebugGrantFoodToVacpack(typeName, 1);
        return y + BtnH + Gap;
    }

    private float FoodBtn(float x, float y, string label, string typeName)
    {
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), label))
            ItemHandler.DebugGrantFoodToVacpack(typeName, 20);
        return y + BtnH + Gap;
    }

private float CheckBtn(float x, float y, string label, long locationId)
    {
        if (GUI.Button(new Rect(x, y, PanelW, BtnH), $"Check: {label}"))
            Plugin.Instance.ApClient.SendCheck(locationId);
        return y + BtnH + Gap;
    }

    private void PageNext() => _page = (_page + 1) % Pages;
    private void PagePrev() => _page = (_page + Pages - 1) % Pages;
}
#endif
