namespace SlimeRancher2AP.Data;

public enum LocationType
{
    TreasurePod,
    Gordo,
    MapNode,
    SlimepediaSlimeEntry,
    SlimepediaResourceEntry,
    FabricatorCraft,
    ResearchDrone,
    /// <summary>
    /// A Research Drone's archive page (needs the Drone Archive Key). 19 of 23 drones have one.
    /// Lookup key: <c>ResearchDroneEntry.archivedEntry.name</c>.
    /// </summary>
    ResearchDroneArchive,
    GhostlyDrone,
    ShadowPlortDoor,

    /// <summary>
    /// A plort door other than the PB gate and the shadow doors (<c>randomize_puzzle_doors</c>).
    /// Lookup key: posKey.
    /// </summary>
    PuzzleDoor,

    /// <summary>
    /// Radiant Slimepedia entry, unlocked by the first radiant of that type
    /// (<see cref="SlimeRancher2AP.Archipelago.SlotData.RandomizeSlimepediaRadiant"/>).
    /// Lookup key: <c>RadiantSlimePediaEntry.name</c>.
    /// </summary>
    SlimepediaRadiantEntry,

    /// <summary>
    /// First sale of a plort type (<see cref="SlimeRancher2AP.Archipelago.SlotData.RandomizePlortMarket"/>).
    /// Lookup key: <c>IdentifiableType.name</c>.
    /// </summary>
    PlortMarket,

    /// <summary>
    /// Conversation with zone or chain access conditions — included from
    /// <see cref="ConversationCheckMode.Conditional"/> up.
    /// </summary>
    ConversationConditional,

    /// <summary>Functional gift without strong access conditions. <see cref="ConversationCheckMode.All"/> only.</summary>
    ConversationKeyGift,

    /// <summary>Decorative gift. <see cref="ConversationCheckMode.All"/> only.</summary>
    ConversationDecoGift,

    /// <summary>Story, lore or deflect dialogue. <see cref="ConversationCheckMode.All"/> only.</summary>
    ConversationNonGift,

    /// <summary>
    /// Conservatory expansion terminal (<c>randomize_conservatory_expansions</c>).
    /// Lookup key: <c>AccessDoor._id</c>.
    /// </summary>
    ConservatoryExpansion,

    /// <summary>
    /// First purchase of a Polestar Provisions item; a per-seed subset is active
    /// (<c>IsLocationInSeed</c>). Lookup key: <c>ShopRuntimeItem.AssetGuid</c> — not
    /// <c>ShopItemId</c>, which is unstable while unloaded. <c>EntryName</c> is for logs.
    /// </summary>
    PolestarShop,

    /// <summary>
    /// Region gate check (locations/bundled mode). Detected by <c>RegionGateActivatePatch</c> and
    /// <c>PlortDoorPoller</c>; the rows exist only for scouting and <see cref="LocationTable.GetById"/>.
    /// </summary>
    RegionGate,

    /// <summary>
    /// A Grey Labyrinth Harmonizer bell (<c>randomize_harmonizers</c>), checked by trying to ring
    /// it. Lookup key: the bell's world-switch ID (<c>WorldSwitchDefinition.ID</c>).
    /// <c>EntryName</c> is the ID of the Harmonizer item that rings it.
    /// </summary>
    Harmonizer,

    /// <summary>
    /// A reward on Gigi's kiosk (<c>RewardsKiosk</c>). Lookup key: the reward entry's
    /// <c>EndGameCostRewardEntry.UniqueId</c>.
    /// </summary>
    KioskReward,
}

/// <summary>Which conversations are checks (slot data <c>"conversation_checks"</c>).</summary>
public enum ConversationCheckMode
{
    /// <summary>None; ranchers give vanilla gifts.</summary>
    Off         = 0,
    /// <summary>Only conversations with zone or chain access conditions.</summary>
    Conditional = 1,
    /// <summary>Every conversation, including decorative gifts and story.</summary>
    All         = 2,
}

/// <summary>Describes a single randomizable location in the game world.</summary>
/// <param name="GameObjectName">
///   Primary key: <c>gameObject.name</c>, or a posKey (<c>"sceneName_X_Y_Z"</c>) for pods,
///   map nodes, doors and ghostly drones. Each section header below says which.
/// </param>
/// <param name="EntryName">Asset-name key for types looked up by asset (drones, pedia, fabricator).</param>
public record LocationInfo(
    long         Id,
    string       Name,
    LocationType Type,
    string       SceneName,
    string       GameObjectName,
    string?      EntryName = null
);

/// <summary>Master table of all randomizable locations. Must match the apworld's locations.py.</summary>
public static class LocationTable
{
    public static readonly IReadOnlyList<LocationInfo> All = new LocationInfo[]
    {
        // -------------------------------------------------------------------------
        // TREASURE PODS (IDs 819000–819199) — GameObjectName = posKey
        // -------------------------------------------------------------------------

        // Conservatory — 3 pods ✅
        new(LocationConstants.TreasurePod_Conservatory_01, "Treasure Pod: Conservatory - West above The Gully area",   LocationType.TreasurePod, "zoneConservatory_Arboretum", "zoneConservatory_Arboretum_511_61_502"),
        new(LocationConstants.TreasurePod_Conservatory_02, "Treasure Pod: Conservatory - Behind The Den", LocationType.TreasurePod, "zoneConservatory_Den",       "zoneConservatory_Den_686_2_50"),
        new(LocationConstants.TreasurePod_Conservatory_03, "Treasure Pod: Conservatory - Behind The Archway",  LocationType.TreasurePod, "zoneConservatory_Garden",    "zoneConservatory_Garden_836_23_289"),

        // Rainbow Fields — 18 pods ✅
        new(LocationConstants.TreasurePod_RainbowFields_01, "Treasure Pod: Rainbow Fields - Behind Tabby Puzzle Door",              LocationType.TreasurePod, "zoneFields",       "zoneFields_315_-1_345"),
        new(LocationConstants.TreasurePod_RainbowFields_02, "Treasure Pod: Rainbow Fields - Behind Phosphor Gordo",            LocationType.TreasurePod, "zoneFields",       "zoneFields_343_-3_323"),
        new(LocationConstants.TreasurePod_RainbowFields_03, "Treasure Pod: Rainbow Fields - Top of Central Mountain",              LocationType.TreasurePod, "zoneFields_Area1", "zoneFields_Area1_213_48_279"),
        new(LocationConstants.TreasurePod_RainbowFields_04, "Treasure Pod: Rainbow Fields - Behind Central Mountain",       LocationType.TreasurePod, "zoneFields_Area1", "zoneFields_Area1_210_19_287"),
        new(LocationConstants.TreasurePod_RainbowFields_05, "Treasure Pod: Rainbow Fields - Before North Sand Area",            LocationType.TreasurePod, "zoneFields_Area1", "zoneFields_Area1_268_2_398"),
        new(LocationConstants.TreasurePod_RainbowFields_06, "Treasure Pod: Rainbow Fields - After 2nd Ember Valley Teleporter Chamber",             LocationType.TreasurePod, "zoneFields_Area2", "zoneFields_Area2_250_9_541"),
        new(LocationConstants.TreasurePod_RainbowFields_07, "Treasure Pod: Rainbow Fields - Southeast Sandy Area",         LocationType.TreasurePod, "zoneFields_Area2", "zoneFields_Area2_350_-2_152"),
        new(LocationConstants.TreasurePod_RainbowFields_08, "Treasure Pod: Rainbow Fields - Behind Southeast Rock Pillar",                LocationType.TreasurePod, "zoneFields_Area2", "zoneFields_Area2_348_12_106"),
        new(LocationConstants.TreasurePod_RainbowFields_09, "Treasure Pod: Rainbow Fields - After 2nd Starlight Strand Teleporter Activated",       LocationType.TreasurePod, "zoneFields_Area2", "zoneFields_Area2_333_10_164"),
        new(LocationConstants.TreasurePod_RainbowFields_10, "Treasure Pod: Rainbow Fields - After 2nd Ember Valley Teleporter Activated",       LocationType.TreasurePod, "zoneFields_Area2", "zoneFields_Area2_279_0_512"),
        new(LocationConstants.TreasurePod_RainbowFields_11, "Treasure Pod: Rainbow Fields - Feral Pathway behind Pink Gordo",           LocationType.TreasurePod, "zoneFields_Area2", "zoneFields_Area2_224_27_415"),
        new(LocationConstants.TreasurePod_RainbowFields_12, "Treasure Pod: Rainbow Fields - Below 2nd Ember Valley Teleporter Chamber Entrance",             LocationType.TreasurePod, "zoneFields_Area2", "zoneFields_Area2_273_-4_474"),
        new(LocationConstants.TreasurePod_RainbowFields_13, "Treasure Pod: Rainbow Fields - Top of hill in front of Pink Gordo",        LocationType.TreasurePod, "zoneFields_Area3", "zoneFields_Area3_145_18_336"),
        new(LocationConstants.TreasurePod_RainbowFields_14, "Treasure Pod: Rainbow Fields - Small cave by 2nd Grey Labyrinth Teleporter",         LocationType.TreasurePod, "zoneFields_Area3", "zoneFields_Area3_88_1_294"),
        new(LocationConstants.TreasurePod_RainbowFields_15, "Treasure Pod: Rainbow Fields - Southwest Sandy Area",                   LocationType.TreasurePod, "zoneFields_Area3", "zoneFields_Area3_42_-2_158"),
        new(LocationConstants.TreasurePod_RainbowFields_16, "Treasure Pod: Rainbow Fields - Cave under Refinery Link",              LocationType.TreasurePod, "zoneFields_Area3", "zoneFields_Area3_141_-3_219"),
        new(LocationConstants.TreasurePod_RainbowFields_17, "Treasure Pod: Rainbow Fields - Behind Ember Valley Teleporter", LocationType.TreasurePod, "zoneFields_Area3", "zoneFields_Area3_-9_-2_409"),
        new(LocationConstants.TreasurePod_RainbowFields_18, "Treasure Pod: Rainbow Fields - Top of the North Spire",                 LocationType.TreasurePod, "zoneFields_Area4", "zoneFields_Area4_275_32_627"),

        // Ember Valley (zoneGorge) — 36 pods ✅
        new(LocationConstants.TreasurePod_EmberValley_01, "Treasure Pod: Ember Valley - Broken pillar alcove above first grassy geyser",                  LocationType.TreasurePod, "zoneGorge_Area1", "zoneGorge_Area1_-440_37_485"),
        new(LocationConstants.TreasurePod_EmberValley_02, "Treasure Pod: Ember Valley - Broken pillar alcove with Cuberry Tree",     LocationType.TreasurePod, "zoneGorge_Area1", "zoneGorge_Area1_-272_22_502"),
        // 819040 (TreasurePod_EmberValley_03) removed — not a valid check location
        new(LocationConstants.TreasurePod_EmberValley_04, "Treasure Pod: Ember Valley - By basalt shore entrance",           LocationType.TreasurePod, "zoneGorge_Area1", "zoneGorge_Area1_-517_6_571"),
        new(LocationConstants.TreasurePod_EmberValley_05, "Treasure Pod: Ember Valley - Behind the highest pillar",     LocationType.TreasurePod, "zoneGorge_Area1", "zoneGorge_Area1_-524_33_524"),
        new(LocationConstants.TreasurePod_EmberValley_06, "Treasure Pod: Ember Valley - In Batty Plort door behind spawn",    LocationType.TreasurePod, "zoneGorge_Area1", "zoneGorge_Area1_-207_-1_465"),
        new(LocationConstants.TreasurePod_EmberValley_07, "Treasure Pod: Ember Valley - Broken pillar above beach entrance",  LocationType.TreasurePod, "zoneGorge_Area2", "zoneGorge_Area2_-352_19_461"),
        new(LocationConstants.TreasurePod_EmberValley_08, "Treasure Pod: Ember Valley - In Angler Plort door behind ancient stone building",        LocationType.TreasurePod, "zoneGorge_Area2", "zoneGorge_Area2_-323_6_304"),
        new(LocationConstants.TreasurePod_EmberValley_09, "Treasure Pod: Ember Valley - Right geyser in Feral Slime beach area",              LocationType.TreasurePod, "zoneGorge_Area2", "zoneGorge_Area2_-451_4_404"),
        new(LocationConstants.TreasurePod_EmberValley_10, "Treasure Pod: Ember Valley - Waterfall high above Pink Angler pool",      LocationType.TreasurePod, "zoneGorge_Area2", "zoneGorge_Area2_-524_30_418"),
        new(LocationConstants.TreasurePod_EmberValley_11, "Treasure Pod: Ember Valley - Hidden beach alcove by Pink Angler pool",               LocationType.TreasurePod, "zoneGorge_Area2", "zoneGorge_Area2_-503_-4_362"),
        new(LocationConstants.TreasurePod_EmberValley_12, "Treasure Pod: Ember Valley - Secret alcove below South teleporter",              LocationType.TreasurePod, "zoneGorge_Area2", "zoneGorge_Area2_-630_25_217"),
        new(LocationConstants.TreasurePod_EmberValley_13, "Treasure Pod: Ember Valley - Stone arch overlooking South teleporter",       LocationType.TreasurePod, "zoneGorge_Area2", "zoneGorge_Area2_-588_82_279"),
        new(LocationConstants.TreasurePod_EmberValley_14, "Treasure Pod: Ember Valley - Path above outdoor Rock Gordo",            LocationType.TreasurePod, "zoneGorge_Area3", "zoneGorge_Area3_-500_48_769"),
        new(LocationConstants.TreasurePod_EmberValley_15, "Treasure Pod: Ember Valley - Ledge below Tabby Gordo",           LocationType.TreasurePod, "zoneGorge_Area3", "zoneGorge_Area3_-572_27_868"),
        new(LocationConstants.TreasurePod_EmberValley_16, "Treasure Pod: Ember Valley - Hidden path by Basalt beach entrance",              LocationType.TreasurePod, "zoneGorge_Area3", "zoneGorge_Area3_-532_-2_654"),
        new(LocationConstants.TreasurePod_EmberValley_17, "Treasure Pod: Ember Valley - Geyser jump in Boom Plort cave door",               LocationType.TreasurePod, "zoneGorge_Area3", "zoneGorge_Area3_-361_25_620"),
        new(LocationConstants.TreasurePod_EmberValley_18, "Treasure Pod: Ember Valley - Northeast Cliff Edge",         LocationType.TreasurePod, "zoneGorge_Area3", "zoneGorge_Area3_-364_5_776"),
        new(LocationConstants.TreasurePod_EmberValley_19, "Treasure Pod: Ember Valley - Above Crystal Gordo Geyser",     LocationType.TreasurePod, "zoneGorge_Area3", "zoneGorge_Area3_-512_50_680"),
        new(LocationConstants.TreasurePod_EmberValley_20, "Treasure Pod: Ember Valley - Oasis waterfall above Crystal Gordo",  LocationType.TreasurePod, "zoneGorge_Area3", "zoneGorge_Area3_-609_62_697"),
        new(LocationConstants.TreasurePod_EmberValley_21, "Treasure Pod: Ember Valley - Above Rock Gordo geyser",         LocationType.TreasurePod, "zoneGorge_Area3", "zoneGorge_Area3_-291_35_568"),
        new(LocationConstants.TreasurePod_EmberValley_22, "Treasure Pod: Ember Valley - By Powderfall Bluffs entrance",        LocationType.TreasurePod, "zoneGorge_Area3", "zoneGorge_Area3_-633_38_687"),
        new(LocationConstants.TreasurePod_EmberValley_23, "Treasure Pod: Ember Valley - Jetpack shortcut to Crystal Gordo",    LocationType.TreasurePod, "zoneGorge_Area3", "zoneGorge_Area3_-542_19_651"),
        new(LocationConstants.TreasurePod_EmberValley_24, "Treasure Pod: Ember Valley - Highest lava pool on feral path",           LocationType.TreasurePod, "zoneGorge_Area4", "zoneGorge_Area4_-634_32_518"),
        new(LocationConstants.TreasurePod_EmberValley_25, "Treasure Pod: Ember Valley - Leaf-covered hidden cave before Boom Gordo", LocationType.TreasurePod, "zoneGorge_Area4", "zoneGorge_Area4_-698_31_545"),
        new(LocationConstants.TreasurePod_EmberValley_26, "Treasure Pod: Ember Valley - First pod behind Boom Gordo",           LocationType.TreasurePod, "zoneGorge_Area4", "zoneGorge_Area4_-903_12_500"),
        new(LocationConstants.TreasurePod_EmberValley_27, "Treasure Pod: Ember Valley - Second pod behind Boom Gordo",     LocationType.TreasurePod, "zoneGorge_Area4", "zoneGorge_Area4_-905_14_500"),
        new(LocationConstants.TreasurePod_EmberValley_28, "Treasure Pod: Ember Valley - Top of Lava Cave",                LocationType.TreasurePod, "zoneGorge_Area4", "zoneGorge_Area4_-608_48_370"),
        new(LocationConstants.TreasurePod_EmberValley_29, "Treasure Pod: Ember Valley - Below southernmost lava waterfall",                LocationType.TreasurePod, "zoneGorge_Area4", "zoneGorge_Area4_-705_6_339"),
        new(LocationConstants.TreasurePod_EmberValley_30, "Treasure Pod: Ember Valley - Behind Batty Gordo",       LocationType.TreasurePod, "zoneGorge_Area4", "zoneGorge_Area4_-685_15_418"),
        new(LocationConstants.TreasurePod_EmberValley_31, "Treasure Pod: Ember Valley - Past lava pools by southernmost lava waterfall",             LocationType.TreasurePod, "zoneGorge_Area4", "zoneGorge_Area4_-679_26_304"),
        new(LocationConstants.TreasurePod_EmberValley_32, "Treasure Pod: Ember Valley - Below research drone SE of Boom Gordo",          LocationType.TreasurePod, "zoneGorge_Area4", "zoneGorge_Area4_-758_20_407"),
        new(LocationConstants.TreasurePod_EmberValley_33, "Treasure Pod: Ember Valley - Pillar in front of Boom Gordo",               LocationType.TreasurePod, "zoneGorge_Area4", "zoneGorge_Area4_-758_18_489"),
        new(LocationConstants.TreasurePod_EmberValley_34, "Treasure Pod: Ember Valley - Southmost cliff face by Angler Slimes",               LocationType.TreasurePod, "zoneGorge_Area5", "zoneGorge_Area5_-519_-2_298"),
        new(LocationConstants.TreasurePod_EmberValley_35, "Treasure Pod: Ember Valley - Low lava alcove by Amphitheatre",     LocationType.TreasurePod, "zoneGorge_Area5", "zoneGorge_Area5_-810_-3_383"),
        new(LocationConstants.TreasurePod_EmberValley_36, "Treasure Pod: Ember Valley - Behind Amphitheatre",                  LocationType.TreasurePod, "zoneGorge_Area5", "zoneGorge_Area5_-802_7_196"),

        // Starlight Strand (zoneStrand) — 33 pods ✅
        new(LocationConstants.TreasurePod_StarlightStrand_01, "Treasure Pod: Starlight Strand - Behind Honey/Rock Plort Door tunnel",  LocationType.TreasurePod, "zoneStrand",       "zoneStrand_115_2_-256"),
        new(LocationConstants.TreasurePod_StarlightStrand_02, "Treasure Pod: Starlight Strand - Northeast cove cliff face",     LocationType.TreasurePod, "zoneStrand",       "zoneStrand_92_5_-63"),
        new(LocationConstants.TreasurePod_StarlightStrand_03, "Treasure Pod: Starlight Strand - Northwest island",           LocationType.TreasurePod, "zoneStrand",       "zoneStrand_-152_-3_-46"),
        new(LocationConstants.TreasurePod_StarlightStrand_04, "Treasure Pod: Starlight Strand - Above main area entrance",         LocationType.TreasurePod, "zoneStrand",       "zoneStrand_-17_24_-112"),
        new(LocationConstants.TreasurePod_StarlightStrand_05, "Treasure Pod: Starlight Strand - Above Plort Door tunnel",       LocationType.TreasurePod, "zoneStrand",       "zoneStrand_126_27_-260"),
        new(LocationConstants.TreasurePod_StarlightStrand_06, "Treasure Pod: Starlight Strand - Hidden low alcove in the far North",            LocationType.TreasurePod, "zoneStrand",       "zoneStrand_-16_0_41"),
        new(LocationConstants.TreasurePod_StarlightStrand_07, "Treasure Pod: Starlight Strand - Top of pillar behind south Rock Plort Door", LocationType.TreasurePod, "zoneStrand_Area1", "zoneStrand_Area1_90_16_-549"),
        new(LocationConstants.TreasurePod_StarlightStrand_08, "Treasure Pod: Starlight Strand - Behind high blue ruins piece overlooking Flutter Gordo",          LocationType.TreasurePod, "zoneStrand_Area1", "zoneStrand_Area1_145_64_-541"),
        new(LocationConstants.TreasurePod_StarlightStrand_09, "Treasure Pod: Starlight Strand - Behind Hunter Plort Door under large entrance",      LocationType.TreasurePod, "zoneStrand_Area1", "zoneStrand_Area1_46_14_-427"),
        new(LocationConstants.TreasurePod_StarlightStrand_10, "Treasure Pod: Starlight Strand - Behind Hunter Gordo",             LocationType.TreasurePod, "zoneStrand_Area1", "zoneStrand_Area1_47_1_-428"),
        new(LocationConstants.TreasurePod_StarlightStrand_11, "Treasure Pod: Starlight Strand - Hidden blue cliffside alcove overlooking southwest beach",      LocationType.TreasurePod, "zoneStrand_Area1", "zoneStrand_Area1_32_37_-499"),
        new(LocationConstants.TreasurePod_StarlightStrand_12, "Treasure Pod: Starlight Strand - Behind broken blue archway on first landbridge",              LocationType.TreasurePod, "zoneStrand_Area1", "zoneStrand_Area1_-19_21_-321"),
        new(LocationConstants.TreasurePod_StarlightStrand_13, "Treasure Pod: Starlight Strand - Above first pool on southwest beach",    LocationType.TreasurePod, "zoneStrand_Area1", "zoneStrand_Area1_-42_12_-702"),
        new(LocationConstants.TreasurePod_StarlightStrand_14, "Treasure Pod: Starlight Strand - Behind Phosphor Plort Door", LocationType.TreasurePod, "zoneStrand_Area2", "zoneStrand_Area2_274_3_-225"),
        new(LocationConstants.TreasurePod_StarlightStrand_15, "Treasure Pod: Starlight Strand - Top of highest red waterfall",            LocationType.TreasurePod, "zoneStrand_Area2", "zoneStrand_Area2_288_68_-287"),
        new(LocationConstants.TreasurePod_StarlightStrand_16, "Treasure Pod: Starlight Strand - Behind Angler Plort Door in waterfall",             LocationType.TreasurePod, "zoneStrand_Area2", "zoneStrand_Area2_303_19_-326"),
        new(LocationConstants.TreasurePod_StarlightStrand_17, "Treasure Pod: Starlight Strand - Above beach by Phosphor Plort Door",       LocationType.TreasurePod, "zoneStrand_Area2", "zoneStrand_Area2_252_23_-176"),
        new(LocationConstants.TreasurePod_StarlightStrand_18, "Treasure Pod: Starlight Strand - In central tunnel between blue and red sides",             LocationType.TreasurePod, "zoneStrand_Area2", "zoneStrand_Area2_193_12_-380"),
        new(LocationConstants.TreasurePod_StarlightStrand_19, "Treasure Pod: Starlight Strand - Lower waterside cave on east beach",  LocationType.TreasurePod, "zoneStrand_Area2", "zoneStrand_Area2_241_-5_-202"),
        new(LocationConstants.TreasurePod_StarlightStrand_20, "Treasure Pod: Starlight Strand - Top of sandy arch across from Flutter Plort Door",                 LocationType.TreasurePod, "zoneStrand_Area2", "zoneStrand_Area2_375_16_-238"),
        new(LocationConstants.TreasurePod_StarlightStrand_21, "Treasure Pod: Starlight Strand - Above the central cave hole",     LocationType.TreasurePod, "zoneStrand_Area2", "zoneStrand_Area2_175_32_-405"),
        new(LocationConstants.TreasurePod_StarlightStrand_22, "Treasure Pod: Starlight Strand - In the small pool above the southeast red area",     LocationType.TreasurePod, "zoneStrand_Area3", "zoneStrand_Area3_315_43_-455"),
        new(LocationConstants.TreasurePod_StarlightStrand_23, "Treasure Pod: Starlight Strand - Above southeast Angler Gordo",       LocationType.TreasurePod, "zoneStrand_Area3", "zoneStrand_Area3_394_35_-572"),
        new(LocationConstants.TreasurePod_StarlightStrand_24, "Treasure Pod: Starlight Strand - Next to southeast Angler Gordo",        LocationType.TreasurePod, "zoneStrand_Area3", "zoneStrand_Area3_389_0_-549"),
        new(LocationConstants.TreasurePod_StarlightStrand_25, "Treasure Pod: Starlight Strand - Furthest southeast pillar",  LocationType.TreasurePod, "zoneStrand_Area3", "zoneStrand_Area3_463_52_-574"),
        new(LocationConstants.TreasurePod_StarlightStrand_26, "Treasure Pod: Starlight Strand - Under Flutter Gordo in back corner",          LocationType.TreasurePod, "zoneStrand_Area4", "zoneStrand_Area4_192_8_-669"),
        new(LocationConstants.TreasurePod_StarlightStrand_27, "Treasure Pod: Starlight Strand - Under Flutter Gordo to the right of research drone",         LocationType.TreasurePod, "zoneStrand_Area4", "zoneStrand_Area4_182_10_-644"),
        new(LocationConstants.TreasurePod_StarlightStrand_28, "Treasure Pod: Starlight Strand - In howling hole by big slime rock",               LocationType.TreasurePod, "zoneStrand_Area4", "zoneStrand_Area4_260_37_-667"),
        new(LocationConstants.TreasurePod_StarlightStrand_29, "Treasure Pod: Starlight Strand - Hidden Flutter Plort Door right of Flutter Gordo",      LocationType.TreasurePod, "zoneStrand_Area4", "zoneStrand_Area4_117_58_-687"),
        new(LocationConstants.TreasurePod_StarlightStrand_30, "Treasure Pod: Starlight Strand - Red side rock before Flutter Gordo",               LocationType.TreasurePod, "zoneStrand_Area4", "zoneStrand_Area4_241_43_-526"),
        new(LocationConstants.TreasurePod_StarlightStrand_31, "Treasure Pod: Starlight Strand - Hidden southwest sandy cave",                LocationType.TreasurePod, "zoneStrand_Area5", "zoneStrand_Area5_-242_-3_-613"),
        new(LocationConstants.TreasurePod_StarlightStrand_32, "Treasure Pod: Starlight Strand - Above east-side ruins",                LocationType.TreasurePod, "zoneStrand_Area5", "zoneStrand_Area5_348_33_-337"),
        new(LocationConstants.TreasurePod_StarlightStrand_33, "Treasure Pod: Starlight Strand - Top of large blue island",                LocationType.TreasurePod, "zoneStrand_Area5", "zoneStrand_Area5_-138_24_-236"),

        // Powderfall Bluffs (zoneBluffs) — 25 pods ✅
        new(LocationConstants.TreasurePod_PowderfallBluffs_01, "Treasure Pod: Powderfall Bluffs - Behind rock south of spawn",    LocationType.TreasurePod, "zoneBluffs_Area1", "zoneBluffs_Area1_-711_-5_1278"),
        new(LocationConstants.TreasurePod_PowderfallBluffs_02, "Treasure Pod: Powderfall Bluffs - Alcove high on southwest island",           LocationType.TreasurePod, "zoneBluffs_Area1", "zoneBluffs_Area1_-881_20_1449"),
        new(LocationConstants.TreasurePod_PowderfallBluffs_03, "Treasure Pod: Powderfall Bluffs - Highest pillar on southwest island",         LocationType.TreasurePod, "zoneBluffs_Area1", "zoneBluffs_Area1_-837_69_1492"),
        new(LocationConstants.TreasurePod_PowderfallBluffs_04, "Treasure Pod: Powderfall Bluffs - 2nd room on jetpack path right of spawn",     LocationType.TreasurePod, "zoneBluffs_Area1", "zoneBluffs_Area1_-647_-1_1483"),
        new(LocationConstants.TreasurePod_PowderfallBluffs_05, "Treasure Pod: Powderfall Bluffs - Next to western aurora bridge",   LocationType.TreasurePod, "zoneBluffs_Area1", "zoneBluffs_Area1_-838_20_1527"),
        new(LocationConstants.TreasurePod_PowderfallBluffs_06, "Treasure Pod: Powderfall Bluffs - Past fire flowers on jetpack path right of spawn",      LocationType.TreasurePod, "zoneBluffs_Area1", "zoneBluffs_Area1_-808_-3_1543"),
        new(LocationConstants.TreasurePod_PowderfallBluffs_07, "Treasure Pod: Powderfall Bluffs - Top of central ice block",          LocationType.TreasurePod, "zoneBluffs_Area1", "zoneBluffs_Area1_-728_50_1526"),
        new(LocationConstants.TreasurePod_PowderfallBluffs_08, "Treasure Pod: Powderfall Bluffs - Hidden ledge below central ice block",  LocationType.TreasurePod, "zoneBluffs_Area1", "zoneBluffs_Area1_-740_10_1496"),
        new(LocationConstants.TreasurePod_PowderfallBluffs_09, "Treasure Pod: Powderfall Bluffs - Inside northeast Feral Slime cave",       LocationType.TreasurePod, "zoneBluffs_Area2", "zoneBluffs_Area2_-656_0_1656"),
        new(LocationConstants.TreasurePod_PowderfallBluffs_10, "Treasure Pod: Powderfall Bluffs - Top of northmost pillar",          LocationType.TreasurePod, "zoneBluffs_Area2", "zoneBluffs_Area2_-901_44_1820"),
        new(LocationConstants.TreasurePod_PowderfallBluffs_11, "Treasure Pod: Powderfall Bluffs - Hidden ledge by smaller north ice curve",  LocationType.TreasurePod, "zoneBluffs_Area2", "zoneBluffs_Area2_-745_22_1765"),
        new(LocationConstants.TreasurePod_PowderfallBluffs_12, "Treasure Pod: Powderfall Bluffs - Northern Boom Slime area",       LocationType.TreasurePod, "zoneBluffs_Area2", "zoneBluffs_Area2_-730_34_1654"),
        new(LocationConstants.TreasurePod_PowderfallBluffs_13, "Treasure Pod: Powderfall Bluffs - Western solo ice pillar island",         LocationType.TreasurePod, "zoneBluffs_Area2", "zoneBluffs_Area2_-1012_21_1575"),
        new(LocationConstants.TreasurePod_PowderfallBluffs_14, "Treasure Pod: Powderfall Bluffs - Hidden waterfall cave by Boom Slimes",       LocationType.TreasurePod, "zoneBluffs_Area2", "zoneBluffs_Area2_-669_42_1683"),
        new(LocationConstants.TreasurePod_PowderfallBluffs_15, "Treasure Pod: Powderfall Bluffs - Top of the northwestern mainland",            LocationType.TreasurePod, "zoneBluffs_Area2", "zoneBluffs_Area2_-862_29_1705"),
        new(LocationConstants.TreasurePod_PowderfallBluffs_16, "Treasure Pod: Powderfall Bluffs - In northeastern waterfall via aurora bridge",       LocationType.TreasurePod, "zoneBluffs_Area2", "zoneBluffs_Area2_-624_38_1719"),
        new(LocationConstants.TreasurePod_PowderfallBluffs_17, "Treasure Pod: Powderfall Bluffs - High in central cave before Boom Slimes",       LocationType.TreasurePod, "zoneBluffs_Area2", "zoneBluffs_Area2_-689_42_1578"),
        new(LocationConstants.TreasurePod_PowderfallBluffs_18, "Treasure Pod: Powderfall Bluffs - Water's edge in northwestern inland water area",         LocationType.TreasurePod, "zoneBluffs_Area2", "zoneBluffs_Area2_-820_-5_1629"),
        new(LocationConstants.TreasurePod_PowderfallBluffs_19, "Treasure Pod: Powderfall Bluffs - Precarious snowpile on eastern cliff",        LocationType.TreasurePod, "zoneBluffs_Area3", "zoneBluffs_Area3_-563_52_1622"),
        new(LocationConstants.TreasurePod_PowderfallBluffs_20, "Treasure Pod: Powderfall Bluffs - Highest point of eastern mountain",           LocationType.TreasurePod, "zoneBluffs_Area3", "zoneBluffs_Area3_-638_123_1569"),
        new(LocationConstants.TreasurePod_PowderfallBluffs_21, "Treasure Pod: Powderfall Bluffs - Behind fire flower in northeastern cave",         LocationType.TreasurePod, "zoneBluffs_Area3", "zoneBluffs_Area3_-591_-3_1586"),
        new(LocationConstants.TreasurePod_PowderfallBluffs_22, "Treasure Pod: Powderfall Bluffs - High above largest fire flower in northeastern cave", LocationType.TreasurePod, "zoneBluffs_Area3", "zoneBluffs_Area3_-645_51_1565"),
        new(LocationConstants.TreasurePod_PowderfallBluffs_23, "Treasure Pod: Powderfall Bluffs - Up high in ghostly purple flower cave in the northeast",   LocationType.TreasurePod, "zoneBluffs_Area3", "zoneBluffs_Area3_-652_92_1584"),
        // 819130 (TreasurePod_PowderfallBluffs_24) removed — not a valid check location
        new(LocationConstants.TreasurePod_PowderfallBluffs_25, "Treasure Pod: Powderfall Bluffs - Under bridge on northwest island",     LocationType.TreasurePod, "zoneBluffs_Area4", "zoneBluffs_Area4_-1077_8_1761"),

        // Grey Labyrinth — 0 treasure pods ✅ (none exist in this zone)

        // -------------------------------------------------------------------------
        // SHADOW PLORT DOORS (IDs 819200–819224) — Grey Labyrinth only
        // GameObjectName = posKey (every door is named 'TriggerActivate')
        // -------------------------------------------------------------------------
        new(LocationConstants.ShadowPlortDoor_01, "Shadow Plort Door: Waterworks - Across from Starlight Strand entrance",  LocationType.ShadowPlortDoor, "zoneLabStrandEntrance",              "zoneLabStrandEntrance_918_56_-1238"),
        new(LocationConstants.ShadowPlortDoor_02, "Shadow Plort Door: Waterworks - Inside glass button puzzle in front of giant coral",  LocationType.ShadowPlortDoor, "zoneLabStrandEntrance",              "zoneLabStrandEntrance_1160_48_-1357"),
        new(LocationConstants.ShadowPlortDoor_03, "Shadow Plort Door: Waterworks - Hidden on long plantlife wall",  LocationType.ShadowPlortDoor, "zoneLabStrandEntranceMain_B",        "zoneLabStrandEntranceMain_B_1195_38_-1410"),
        new(LocationConstants.ShadowPlortDoor_04, "Shadow Plort Door: Waterworks - Next to button to the Impossible Sky",  LocationType.ShadowPlortDoor, "zoneLabStrandEntranceMain_B",        "zoneLabStrandEntranceMain_B_1309_81_-1444"),
        new(LocationConstants.ShadowPlortDoor_05, "Shadow Plort Door: Lava Depths - Above Rock Plort Door by the Impossible Sky entrance",  LocationType.ShadowPlortDoor, "zoneLabValleyEntrance",              "zoneLabValleyEntrance_1755_89_-1154"),
        new(LocationConstants.ShadowPlortDoor_06, "Shadow Plort Door: Lava Depths - Through Boom Plort door right of Ember Valley entrance",  LocationType.ShadowPlortDoor, "zoneLabValleyEntrance",              "zoneLabValleyEntrance_1947_71_-1103"),
        new(LocationConstants.ShadowPlortDoor_07, "Shadow Plort Door: Lava Depths - In underground lava tunnel with Rock Plort statue",  LocationType.ShadowPlortDoor, "zoneLabValleyEntrance",              "zoneLabValleyEntrance_1812_50_-1150"),
        new(LocationConstants.ShadowPlortDoor_08, "Shadow Plort Door: Lava Depths - Behind massive Slime Statue with lava waterfall in the northeast",  LocationType.ShadowPlortDoor, "zoneLabValleyEntrance_B",            "zoneLabValleyEntrance_B_1692_69_-953"),
        new(LocationConstants.ShadowPlortDoor_09, "Shadow Plort Door: Lava Depths - Above lava waterfall before Feral Slime hallway",  LocationType.ShadowPlortDoor, "zoneLabValleyEntrance_B",            "zoneLabValleyEntrance_B_1829_71_-999"),
        new(LocationConstants.ShadowPlortDoor_10, "Shadow Plort Door: Impossible Sky - Door near Gigi projector leading to Stabilizing Gate", LocationType.ShadowPlortDoor, "zoneLabyrinthHub",                   "zoneLabyrinthHub_1386_67_-1123"),
        new(LocationConstants.ShadowPlortDoor_11, "Shadow Plort Door: Impossible Sky - Overlook pointed towards Dreamland", LocationType.ShadowPlortDoor, "zoneLabyrinthHub_B",                 "zoneLabyrinthHub_B_1099_106_-1002"),
        new(LocationConstants.ShadowPlortDoor_12, "Shadow Plort Door: Impossible Sky - Far east island", LocationType.ShadowPlortDoor, "zoneLabyrinthHub_C",                 "zoneLabyrinthHub_C_1571_122_-1095"),
        new(LocationConstants.ShadowPlortDoor_13, "Shadow Plort Door: Impossible Sky - Hidden right area before Prismacore door", LocationType.ShadowPlortDoor, "zoneLabyrinthHub_C",                 "zoneLabyrinthHub_C_1496_148_-924"),
        new(LocationConstants.ShadowPlortDoor_14, "Shadow Plort Door: Impossible Sky - Top of northwest spiral tower", LocationType.ShadowPlortDoor, "zoneLabyrinthHub_C",                 "zoneLabyrinthHub_C_1372_101_-1054"),
        new(LocationConstants.ShadowPlortDoor_15, "Shadow Plort Door: Dreamland - Cave underneath southeast Stabilizing Gate", LocationType.ShadowPlortDoor, "zoneLabyrinthDreamland",             "zoneLabyrinthDreamland_1141_156_-870"),
        new(LocationConstants.ShadowPlortDoor_16, "Shadow Plort Door: Dreamland - Door to Waterworks", LocationType.ShadowPlortDoor, "zoneLabyrinthDreamland_B",           "zoneLabyrinthDreamland_B_839_154_-1059"),
        new(LocationConstants.ShadowPlortDoor_17, "Shadow Plort Door: Dreamland - Glass room looking across to the east from the west", LocationType.ShadowPlortDoor, "zoneLabyrinthDreamland_B",           "zoneLabyrinthDreamland_B_962_157_-951"),
        new(LocationConstants.ShadowPlortDoor_18, "Shadow Plort Door: Dreamland - Top of pillar before central Stabilizing Gate", LocationType.ShadowPlortDoor, "zoneLabyrinthDreamland_B",           "zoneLabyrinthDreamland_B_763_187_-796"),
        new(LocationConstants.ShadowPlortDoor_19, "Shadow Plort Door: Dreamland - Next to southern map node", LocationType.ShadowPlortDoor, "zoneLabyrinthDreamland_B",           "zoneLabyrinthDreamland_B_778_151_-987"),
        new(LocationConstants.ShadowPlortDoor_20, "Shadow Plort Door: Dreamland - Furthest northwest building before Nullifier Door", LocationType.ShadowPlortDoor, "zoneLabyrinthDreamland_C",           "zoneLabyrinthDreamland_C_719_203_-424"),
        new(LocationConstants.ShadowPlortDoor_21, "Shadow Plort Door: Terrarium - Lily pad in front of Hyper Gordo", LocationType.ShadowPlortDoor, "zoneLabyrinthTerrarium_FoyerGazebo", "zoneLabyrinthTerrarium_FoyerGazebo_2115_171_-792"),
        new(LocationConstants.ShadowPlortDoor_22, "Shadow Plort Door: Terrarium - Behind Terrarium Bell", LocationType.ShadowPlortDoor, "zoneLabyrinthTerrarium_FoyerGazebo", "zoneLabyrinthTerrarium_FoyerGazebo_2113_151_-693"),
        new(LocationConstants.ShadowPlortDoor_23, "Shadow Plort Door: Terrarium - Door to Lava Depths", LocationType.ShadowPlortDoor, "zoneLabyrinthTerrarium_JungleGlacier","zoneLabyrinthTerrarium_JungleGlacier_1926_139_-993"),
        new(LocationConstants.ShadowPlortDoor_24, "Shadow Plort Door: Terrarium - High hidden alcove in main room", LocationType.ShadowPlortDoor, "zoneLabyrinthTerrarium_JungleGlacier","zoneLabyrinthTerrarium_JungleGlacier_1972_160_-973"),
        new(LocationConstants.ShadowPlortDoor_25, "Shadow Plort Door: Terrarium - High above snow room", LocationType.ShadowPlortDoor, "zoneLabyrinthTerrarium_JungleGlacier","zoneLabyrinthTerrarium_JungleGlacier_2079_185_-975"),

        // -------------------------------------------------------------------------
        // GORDO SLIMES (IDs 819250–819299) — GameObjectName = gameObject.name
        // gordoAngler / gordoFlutter carry a " (1)" suffix: the GordoSnare template took the base name.
        // -------------------------------------------------------------------------

        // Rainbow Fields (zoneFields_*)
        new(LocationConstants.Gordo_Pink,    "Gordo - Pink",    LocationType.Gordo, "zoneFields_Area3",  "gordoPink"),
        new(LocationConstants.Gordo_Cotton,  "Gordo - Cotton",  LocationType.Gordo, "zoneFields_Area1",  "gordoCotton"),
        new(LocationConstants.Gordo_Phosphor,"Gordo - Phosphor",LocationType.Gordo, "zoneFields",        "gordoPhosphor"),

        // Ember Valley (zoneGorge_*)
        new(LocationConstants.Gordo_Rock,    "Gordo - Rock",    LocationType.Gordo, "zoneGorge_Area3",   "gordoRock"),
        new(LocationConstants.Gordo_Tabby,   "Gordo - Tabby",   LocationType.Gordo, "zoneGorge_Area3",   "gordoTabby"),
        new(LocationConstants.Gordo_Crystal, "Gordo - Crystal", LocationType.Gordo, "zoneGorge_Area3",   "gordoCrystal"),
        new(LocationConstants.Gordo_Batty,   "Gordo - Batty",   LocationType.Gordo, "zoneGorge_Area4",   "gordoBatty"),
        new(LocationConstants.Gordo_Boom,    "Gordo - Boom",    LocationType.Gordo, "zoneGorge_Area4",   "gordoBoom"),

        // Starlight Strand (zoneStrand_*)
        new(LocationConstants.Gordo_Hunter,  "Gordo - Hunter",  LocationType.Gordo, "zoneStrand_Area1",  "gordoHunter"),
        new(LocationConstants.Gordo_Honey,   "Gordo - Honey",   LocationType.Gordo, "zoneStrand_Area2",  "gordoHoney"),
        new(LocationConstants.Gordo_Ringtail,"Gordo - Ringtail",LocationType.Gordo, "zoneStrand_Area3",  "gordoRingtail"),
        new(LocationConstants.Gordo_Angler,  "Gordo - Angler",  LocationType.Gordo, "zoneStrand_Area3",  "gordoAngler (1)"),
        new(LocationConstants.Gordo_Flutter, "Gordo - Flutter", LocationType.Gordo, "zoneStrand_Area4",  "gordoFlutter (1)"),

        // Powderfall Bluffs (zoneBluffs_*)
        new(LocationConstants.Gordo_Saber,   "Gordo - Saber",   LocationType.Gordo, "zoneBluffs_Area2",  "gordoSaber"),

        // Grey Labyrinth (Goals 3 and 4 only) ✅
        // SloomberGordo really is named differently from the rest.
        new(LocationConstants.Gordo_Sloomber,"Gordo - Sloomber",LocationType.Gordo, "zoneLabyrinthDreamland_C",           "SloomberGordo"),
        new(LocationConstants.Gordo_Twin,    "Gordo - Twin",    LocationType.Gordo, "zoneLabyrinthHub_C",                 "gordoTwin"),
        new(LocationConstants.Gordo_Kinetic, "Gordo - Kinetic", LocationType.Gordo, "zoneLabyrinthTerrarium_FoyerGazebo", "gordoKinetic"),

        // -------------------------------------------------------------------------
        // MAP DATA NODES (IDs 819300–819349) — GameObjectName = posKey
        // -------------------------------------------------------------------------
        new(LocationConstants.MapNode_RainbowFields_01,    "Map Node - Rainbow Fields - Below Cotton Gordo",    LocationType.MapNode, "zoneFields_Area1",   "zoneFields_Area1_188_4_216"),
        new(LocationConstants.MapNode_RainbowFields_02,    "Map Node - Rainbow Fields - Between Starlight Strand and Ember Valley",    LocationType.MapNode, "zoneFields_Area3",   "zoneFields_Area3_103_16_290"),
        new(LocationConstants.MapNode_EmberValley_01,      "Map Node - Ember Valley - Above water geysers",      LocationType.MapNode, "zoneGorge_Area1",    "zoneGorge_Area1_-443_17_560"),
        new(LocationConstants.MapNode_EmberValley_02,      "Map Node - Ember Valley - By Powderfall Bluffs entrance",      LocationType.MapNode, "zoneGorge_Area3",    "zoneGorge_Area3_-561_47_747"),
        new(LocationConstants.MapNode_EmberValley_03,      "Map Node - Ember Valley - Overlooking Boom Gordo",      LocationType.MapNode, "zoneGorge_Area4",    "zoneGorge_Area4_-757_29_461"),
        new(LocationConstants.MapNode_StarlightStrand_01,  "Map Node - Starlight Strand - Northern beach area",  LocationType.MapNode, "zoneStrand",         "zoneStrand_-8_21_-17"),
        new(LocationConstants.MapNode_StarlightStrand_02,  "Map Node - Starlight Strand - Central area",  LocationType.MapNode, "zoneStrand_Area2",   "zoneStrand_Area2_166_13_-284"),
        new(LocationConstants.MapNode_StarlightStrand_03,  "Map Node - Starlight Strand - East of Flutter Gordo",  LocationType.MapNode, "zoneStrand_Area4",   "zoneStrand_Area4_261_54_-655"),
        new(LocationConstants.MapNode_PowderfallBluffs_01, "Map Node - Powderfall Bluffs - Northern red forest area", LocationType.MapNode, "zoneBluffs_Area2",   "zoneBluffs_Area2_-821_8_1709"),
        new(LocationConstants.MapNode_PowderfallBluffs_02, "Map Node - Powderfall Bluffs - On top of east mountain", LocationType.MapNode, "zoneBluffs_Area3",   "zoneBluffs_Area3_-575_86_1579"),
        new(LocationConstants.MapNode_GreyLabyrinth_01,    "Map Node - Grey Labyrinth - Waterworks",        LocationType.MapNode, "zoneLabStrandEntranceMain_B",        "zoneLabStrandEntranceMain_B_1275_64_-1426"),
        new(LocationConstants.MapNode_GreyLabyrinth_02,    "Map Node - Grey Labyrinth - Lava Depths",       LocationType.MapNode, "zoneLabValleyEntrance",              "zoneLabValleyEntrance_1782_66_-1165"),
        new(LocationConstants.MapNode_GreyLabyrinth_03,    "Map Node - Grey Labyrinth - The Impossible Sky",               LocationType.MapNode, "zoneLabyrinthHub",                   "zoneLabyrinthHub_1472_92_-1149"),
        new(LocationConstants.MapNode_GreyLabyrinth_04,    "Map Node - Grey Labyrinth - Dreamland (West)",LocationType.MapNode, "zoneLabyrinthDreamland_B",           "zoneLabyrinthDreamland_B_771_151_-998"),
        new(LocationConstants.MapNode_GreyLabyrinth_05,    "Map Node - Grey Labyrinth - Dreamland (North)",LocationType.MapNode, "zoneLabyrinthDreamland_C",           "zoneLabyrinthDreamland_C_926_164_-434"),
        new(LocationConstants.MapNode_GreyLabyrinth_06,    "Map Node - Grey Labyrinth - Terrarium (North)",  LocationType.MapNode, "zoneLabyrinthTerrarium_FoyerGazebo", "zoneLabyrinthTerrarium_FoyerGazebo_2171_162_-772"),
        new(LocationConstants.MapNode_GreyLabyrinth_07,    "Map Node - Grey Labyrinth - Terrarium (South)",  LocationType.MapNode, "zoneLabyrinthTerrarium_JungleGlacier","zoneLabyrinthTerrarium_JungleGlacier_2020_167_-969"),

        // -------------------------------------------------------------------------
        // SLIMEPEDIA ENTRIES (IDs 819350–819379) — EntryName = PediaEntry.name
        // All 30 'Slimes' entries, including Largo, FeralSlime, Gordo and the RadiantSlime concept.
        // -------------------------------------------------------------------------
        new(LocationConstants.Slimepedia_Pink,     "Slimepedia - Pink Slime",     LocationType.SlimepediaSlimeEntry, "", "", "Pink"),
        new(LocationConstants.Slimepedia_Cotton,   "Slimepedia - Cotton Slime",   LocationType.SlimepediaSlimeEntry, "", "", "Cotton"),
        new(LocationConstants.Slimepedia_Tabby,    "Slimepedia - Tabby Slime",    LocationType.SlimepediaSlimeEntry, "", "", "Tabby"),
        new(LocationConstants.Slimepedia_Phosphor, "Slimepedia - Phosphor Slime", LocationType.SlimepediaSlimeEntry, "", "", "Phosphor"),
        new(LocationConstants.Slimepedia_Angler,   "Slimepedia - Angler Slime",   LocationType.SlimepediaSlimeEntry, "", "", "Angler"),
        new(LocationConstants.Slimepedia_Rock,     "Slimepedia - Rock Slime",     LocationType.SlimepediaSlimeEntry, "", "", "Rock"),
        new(LocationConstants.Slimepedia_Batty,    "Slimepedia - Batty Slime",    LocationType.SlimepediaSlimeEntry, "", "", "Batty"),
        new(LocationConstants.Slimepedia_Flutter,  "Slimepedia - Flutter Slime",  LocationType.SlimepediaSlimeEntry, "", "", "Flutter"),
        new(LocationConstants.Slimepedia_Ringtail, "Slimepedia - Ringtail Slime", LocationType.SlimepediaSlimeEntry, "", "", "Ringtail"),
        new(LocationConstants.Slimepedia_Boom,     "Slimepedia - Boom Slime",     LocationType.SlimepediaSlimeEntry, "", "", "Boom"),
        new(LocationConstants.Slimepedia_Honey,    "Slimepedia - Honey Slime",    LocationType.SlimepediaSlimeEntry, "", "", "Honey"),
        new(LocationConstants.Slimepedia_Puddle,   "Slimepedia - Puddle Slime",   LocationType.SlimepediaSlimeEntry, "", "", "Puddle"),
        new(LocationConstants.Slimepedia_Crystal,  "Slimepedia - Crystal Slime",  LocationType.SlimepediaSlimeEntry, "", "", "Crystal"),
        new(LocationConstants.Slimepedia_Hunter,   "Slimepedia - Hunter Slime",   LocationType.SlimepediaSlimeEntry, "", "", "Hunter"),
        new(LocationConstants.Slimepedia_Fire,     "Slimepedia - Fire Slime",     LocationType.SlimepediaSlimeEntry, "", "", "Fire"),
        new(LocationConstants.Slimepedia_Lucky,    "Slimepedia - Lucky Slime",    LocationType.SlimepediaSlimeEntry, "", "", "Lucky"),
        new(LocationConstants.Slimepedia_Gold,     "Slimepedia - Gold Slime",     LocationType.SlimepediaSlimeEntry, "", "", "Gold"),
        new(LocationConstants.Slimepedia_Saber,    "Slimepedia - Saber Slime",    LocationType.SlimepediaSlimeEntry, "", "", "Saber"),
        new(LocationConstants.Slimepedia_Tangle,   "Slimepedia - Tangle Slime",   LocationType.SlimepediaSlimeEntry, "", "", "Tangle"),
        new(LocationConstants.Slimepedia_Dervish,  "Slimepedia - Dervish Slime",  LocationType.SlimepediaSlimeEntry, "", "", "Dervish"),
        new(LocationConstants.Slimepedia_Yolky,    "Slimepedia - Yolky Slime",    LocationType.SlimepediaSlimeEntry, "", "", "Yolky"),
        new(LocationConstants.Slimepedia_Sloomber, "Slimepedia - Sloomber Slime", LocationType.SlimepediaSlimeEntry, "", "", "Sloomber"),
        new(LocationConstants.Slimepedia_Twin,     "Slimepedia - Twin Slime",     LocationType.SlimepediaSlimeEntry, "", "", "Twin"),
        new(LocationConstants.Slimepedia_Hyper,    "Slimepedia - Hyper Slime",    LocationType.SlimepediaSlimeEntry, "", "", "Hyper"),
        new(LocationConstants.Slimepedia_Shadow,   "Slimepedia - Shadow Slime",   LocationType.SlimepediaSlimeEntry, "", "", "Shadow"),
        new(LocationConstants.Slimepedia_Tarr,       "Slimepedia - Tarr",        LocationType.SlimepediaSlimeEntry, "", "", "Tarr"),
        new(LocationConstants.Slimepedia_Largo,      "Slimepedia - Largo",       LocationType.SlimepediaSlimeEntry, "", "", "Largo"),
        new(LocationConstants.Slimepedia_FeralSlime, "Slimepedia - Feral Slime", LocationType.SlimepediaSlimeEntry, "", "", "FeralSlime"),
        new(LocationConstants.Slimepedia_Gordo,      "Slimepedia - Gordo",       LocationType.SlimepediaSlimeEntry, "", "", "Gordo"),
        new(LocationConstants.Slimepedia_RadiantSlime, "Slimepedia - Radiant Slimes", LocationType.SlimepediaSlimeEntry, "", "", "RadiantSlime"),

        // -------------------------------------------------------------------------
        // SLIMEPEDIA RESOURCES ENTRIES (IDs 819630–819684) — EntryName = PediaEntry.name
        // Grouped by where each resource is first encountered.
        // -------------------------------------------------------------------------

        // Rainbow Fields (21)
        new(LocationConstants.SlimepediaRes_CarrotVeggie,    "Slimepedia: Carrot",               LocationType.SlimepediaResourceEntry, "", "", "CarrotVeggie"),
        new(LocationConstants.SlimepediaRes_LettuceVeggie,   "Slimepedia: Water Lettuce",        LocationType.SlimepediaResourceEntry, "", "", "LettuceVeggie"),
        new(LocationConstants.SlimepediaRes_BeetVeggie,      "Slimepedia: Heart Beet",           LocationType.SlimepediaResourceEntry, "", "", "BeetVeggie"),
        new(LocationConstants.SlimepediaRes_OnionVeggie,     "Slimepedia: Odd Onion",            LocationType.SlimepediaResourceEntry, "", "", "OnionVeggie"),
        new(LocationConstants.SlimepediaRes_PogoFruit,       "Slimepedia: Pogofruit",            LocationType.SlimepediaResourceEntry, "", "", "PogoFruit"),
        new(LocationConstants.SlimepediaRes_MangoFruit,      "Slimepedia: Mint Mango",           LocationType.SlimepediaResourceEntry, "", "", "MangoFruit"),
        new(LocationConstants.SlimepediaRes_Hen,             "Slimepedia: Hen Hen",              LocationType.SlimepediaResourceEntry, "", "", "Hen"),
        new(LocationConstants.SlimepediaRes_Chick,           "Slimepedia: Chickadoo",            LocationType.SlimepediaResourceEntry, "", "", "Chick"),
        new(LocationConstants.SlimepediaRes_Rooster,         "Slimepedia: Roostro",              LocationType.SlimepediaResourceEntry, "", "", "Rooster"),
        new(LocationConstants.SlimepediaRes_PaintedHen,      "Slimepedia: Painted Hen",          LocationType.SlimepediaResourceEntry, "", "", "PaintedHen"),
        new(LocationConstants.SlimepediaRes_PaintedChick,    "Slimepedia: Painted Chick",        LocationType.SlimepediaResourceEntry, "", "", "PaintedChick"),
        new(LocationConstants.SlimepediaRes_CandiedHen,      "Slimepedia: Candied Hen",          LocationType.SlimepediaResourceEntry, "", "", "CandiedHen"),
        new(LocationConstants.SlimepediaRes_CandedChick,     "Slimepedia: Candied Chick",        LocationType.SlimepediaResourceEntry, "", "", "CandedChick"),
        new(LocationConstants.SlimepediaRes_ElderHen,        "Slimepedia: Elder Hen",            LocationType.SlimepediaResourceEntry, "", "", "ElderHen"),
        new(LocationConstants.SlimepediaRes_ElderRooster,    "Slimepedia: Elder Roostro",        LocationType.SlimepediaResourceEntry, "", "", "ElderRooster"),
        new(LocationConstants.SlimepediaRes_WildHoneyCraft,  "Slimepedia: Wild Honey",           LocationType.SlimepediaResourceEntry, "", "", "WildHoneyCraft"),
        new(LocationConstants.SlimepediaRes_BuzzWaxCraft,    "Slimepedia: Buzz Wax",             LocationType.SlimepediaResourceEntry, "", "", "BuzzWaxCraft"),
        new(LocationConstants.SlimepediaRes_JellystoneCraft, "Slimepedia: Jellystone",           LocationType.SlimepediaResourceEntry, "", "", "JellystoneCraft"),
        new(LocationConstants.SlimepediaRes_SlimeFossilCraft,"Slimepedia: Slime Fossil",         LocationType.SlimepediaResourceEntry, "", "", "SlimeFossilCraft"),
        new(LocationConstants.SlimepediaRes_RoyalJelly,      "Slimepedia: Royal Jelly",          LocationType.SlimepediaResourceEntry, "", "", "RoyalJelly"),
        new(LocationConstants.SlimepediaRes_Water,           "Slimepedia: Water",                LocationType.SlimepediaResourceEntry, "", "", "Water"),

        // Ember Valley (10)
        new(LocationConstants.SlimepediaRes_TaterVeggie,     "Slimepedia: Turbo Tater",          LocationType.SlimepediaResourceEntry, "", "", "TaterVeggie"),
        new(LocationConstants.SlimepediaRes_CuberryFruit,    "Slimepedia: Cuberry",              LocationType.SlimepediaResourceEntry, "", "", "CuberryFruit"),
        new(LocationConstants.SlimepediaRes_PomegraniteFruit,"Slimepedia: Pomegranite",          LocationType.SlimepediaResourceEntry, "", "", "PomegraniteFruit"),
        new(LocationConstants.SlimepediaRes_StonyHen,        "Slimepedia: Stony Hen",            LocationType.SlimepediaResourceEntry, "", "", "StonyHen"),
        new(LocationConstants.SlimepediaRes_StonyChick,      "Slimepedia: Stony Chick",          LocationType.SlimepediaResourceEntry, "", "", "StonyChick"),
        new(LocationConstants.SlimepediaRes_PrimordyOilCraft,"Slimepedia: Primordy Oil",         LocationType.SlimepediaResourceEntry, "", "", "PrimordyOilCraft"),
        new(LocationConstants.SlimepediaRes_LavaDustCraft,   "Slimepedia: Lava Dust",            LocationType.SlimepediaResourceEntry, "", "", "LavaDustCraft"),
        new(LocationConstants.SlimepediaRes_MagmaCombCraft,  "Slimepedia: Magma Comb",           LocationType.SlimepediaResourceEntry, "", "", "MagmaCombCraft"),
        new(LocationConstants.SlimepediaRes_RadiantOreCraft, "Slimepedia: Radiant Ore",          LocationType.SlimepediaResourceEntry, "", "", "RadiantOreCraft"),
        new(LocationConstants.SlimepediaRes_SunSapCraft,     "Slimepedia: Sun Sap",              LocationType.SlimepediaResourceEntry, "", "", "SunSapCraft"),

        // Starlight Strand (12)
        new(LocationConstants.SlimepediaRes_PearFruit,       "Slimepedia: Prickle Pear",         LocationType.SlimepediaResourceEntry, "", "", "PearFruit"),
        new(LocationConstants.SlimepediaRes_SeaHen,          "Slimepedia: Sea Hen",              LocationType.SlimepediaResourceEntry, "", "", "SeaHen"),
        new(LocationConstants.SlimepediaRes_SeaChick,        "Slimepedia: Sea Chick",            LocationType.SlimepediaResourceEntry, "", "", "SeaChick"),
        new(LocationConstants.SlimepediaRes_BriarHen,        "Slimepedia: Briar Hen",            LocationType.SlimepediaResourceEntry, "", "", "BriarHen"),
        new(LocationConstants.SlimepediaRes_BriarChick,      "Slimepedia: Briar Chick",          LocationType.SlimepediaResourceEntry, "", "", "BriarChick"),
        new(LocationConstants.SlimepediaRes_MoondewNectar,   "Slimepedia: Moondew Nectar",       LocationType.SlimepediaResourceEntry, "", "", "MoondewNectar"),
        new(LocationConstants.SlimepediaRes_DeepBrineCraft,  "Slimepedia: Deep Brine",           LocationType.SlimepediaResourceEntry, "", "", "DeepBrineCraft"),
        new(LocationConstants.SlimepediaRes_AquaGlassCraft,  "Slimepedia: Aqua Glass",           LocationType.SlimepediaResourceEntry, "", "", "AquaGlassCraft"),
        new(LocationConstants.SlimepediaRes_DreamBubbleCraft,"Slimepedia: Dream Bubble",         LocationType.SlimepediaResourceEntry, "", "", "DreamBubbleCraft"),
        new(LocationConstants.SlimepediaRes_TinPetalCraft,   "Slimepedia: Tin Petal",            LocationType.SlimepediaResourceEntry, "", "", "TinPetalCraft"),
        new(LocationConstants.SlimepediaRes_SilkySandCraft,  "Slimepedia: Silky Sand",           LocationType.SlimepediaResourceEntry, "", "", "SilkySandCraft"),
        new(LocationConstants.SlimepediaRes_StrangeDiamondCraft, "Slimepedia: Strange Diamond",  LocationType.SlimepediaResourceEntry, "", "", "StrangeDiamondCraft"),

        // Powderfall Bluffs (8)
        new(LocationConstants.SlimepediaRes_PolaricherryFruit,   "Slimepedia: Polaricherry",         LocationType.SlimepediaResourceEntry, "", "", "PolaricherryFruit"),
        new(LocationConstants.SlimepediaRes_ThunderHen,          "Slimepedia: Thundercluck",         LocationType.SlimepediaResourceEntry, "", "", "ThunderHen"),
        new(LocationConstants.SlimepediaRes_ThunderChick,        "Slimepedia: Thunder Chick",        LocationType.SlimepediaResourceEntry, "", "", "ThunderChick"),
        new(LocationConstants.SlimepediaRes_PerfectSnowflakeCraft,"Slimepedia: Perfect Snowflake",   LocationType.SlimepediaResourceEntry, "", "", "PerfectSnowflakeCraft"),
        new(LocationConstants.SlimepediaRes_StormGlassCraft,     "Slimepedia: Storm Glass",          LocationType.SlimepediaResourceEntry, "", "", "StormGlassCraft"),
        new(LocationConstants.SlimepediaRes_LightningMoteCraft,  "Slimepedia: Lightning Mote",       LocationType.SlimepediaResourceEntry, "", "", "LightningMoteCraft"),
        new(LocationConstants.SlimepediaRes_DriftCrystalCraft,   "Slimepedia: Drift Crystal",        LocationType.SlimepediaResourceEntry, "", "", "DriftCrystalCraft"),
        new(LocationConstants.SlimepediaRes_Snowball,            "Slimepedia: Snowball",             LocationType.SlimepediaResourceEntry, "", "", "Snowball"),

        // Grey Labyrinth (3)
        new(LocationConstants.SlimepediaRes_BlackIndigoniumCraft,"Slimepedia: Black Indigonium",     LocationType.SlimepediaResourceEntry, "", "", "BlackIndigoniumCraft"),
        new(LocationConstants.SlimepediaRes_PrismaPlorts,        "Slimepedia: Prisma Plorts",        LocationType.SlimepediaResourceEntry, "", "", "PrismaPlorts"),
        new(LocationConstants.SlimepediaRes_PrismaResources,     "Slimepedia: Unstable Resources",   LocationType.SlimepediaResourceEntry, "", "", "PrismaResources"),
        // Sanctuary (post-game) — only active when the randomize_sanctuary option is on.
        new(LocationConstants.SlimepediaRes_Sprinkles,           "Slimepedia: Sprinkles",            LocationType.SlimepediaResourceEntry, "", "", "Sprinkles"),

        // -------------------------------------------------------------------------
        // FABRICATOR — VACPACK UPGRADE CRAFTS (IDs 819400–819449)
        // EntryName = UpgradeDefinition.name. Order matches the apworld's FABRICATOR_LOCATIONS.
        // -------------------------------------------------------------------------
        new(LocationConstants.Fabricator_ResourceHarvester,  "Craft: Resource Harvester",   LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "ResourceNodeHarvester"),
        new(LocationConstants.Fabricator_HealthCapacity_1,   "Craft: Health Tank I",        LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "HealthCapacity"),
        new(LocationConstants.Fabricator_HealthCapacity_2,   "Craft: Health Tank II",       LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "HealthCapacity"),
        new(LocationConstants.Fabricator_HealthCapacity_3,   "Craft: Health Tank III",      LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "HealthCapacity"),
        new(LocationConstants.Fabricator_HealthCapacity_4,   "Craft: Health Tank IV",       LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "HealthCapacity"),
        new(LocationConstants.Fabricator_EnergyCapacity_1,   "Craft: Energy Tank I",        LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "EnergyCapacity"),
        new(LocationConstants.Fabricator_EnergyCapacity_2,   "Craft: Energy Tank II",       LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "EnergyCapacity"),
        new(LocationConstants.Fabricator_EnergyCapacity_3,   "Craft: Energy Tank III",      LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "EnergyCapacity"),
        new(LocationConstants.Fabricator_EnergyCapacity_4,   "Craft: Energy Tank IV",       LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "EnergyCapacity"),
        new(LocationConstants.Fabricator_EnergyCapacity_5,   "Craft: Energy Tank V",        LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "EnergyCapacity"),
        new(LocationConstants.Fabricator_AmmoSlots_1,        "Craft: Extra Tank I",         LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "AmmoSlots"),
        new(LocationConstants.Fabricator_AmmoSlots_2,        "Craft: Extra Tank II",        LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "AmmoSlots"),
        new(LocationConstants.Fabricator_Jetpack_1,          "Craft: Jetpack I",            LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "Jetpack"),
        new(LocationConstants.Fabricator_Jetpack_2,          "Craft: Jetpack II",           LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "Jetpack"),
        new(LocationConstants.Fabricator_RunEfficiency_1,    "Craft: Dash Boots I",         LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "RunEfficiency"),
        new(LocationConstants.Fabricator_RunEfficiency_2,    "Craft: Dash Boots II",        LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "RunEfficiency"),
        new(LocationConstants.Fabricator_PulseWave,          "Craft: Pulse Wave",           LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "PulseWave"),
        new(LocationConstants.Fabricator_LiquidSlot,         "Craft: Water Tank",           LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "LiquidSlot"),
        new(LocationConstants.Fabricator_AmmoCapacity_1,     "Craft: Tank Booster I",       LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "AmmoCapacity"),
        new(LocationConstants.Fabricator_AmmoCapacity_2,     "Craft: Tank Booster II",      LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "AmmoCapacity"),
        new(LocationConstants.Fabricator_AmmoCapacity_3,     "Craft: Tank Booster III",     LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "AmmoCapacity"),
        new(LocationConstants.Fabricator_AmmoCapacity_4,     "Craft: Tank Booster IV",      LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "AmmoCapacity"),
        new(LocationConstants.Fabricator_AmmoCapacity_5,     "Craft: Tank Booster V",       LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "AmmoCapacity"),
        new(LocationConstants.Fabricator_AmmoCapacity_6,     "Craft: Tank Booster VI",      LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "AmmoCapacity"),
        new(LocationConstants.Fabricator_AmmoCapacity_7,     "Craft: Tank Booster VII",     LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "AmmoCapacity"),
        new(LocationConstants.Fabricator_AmmoCapacity_8,     "Craft: Tank Booster VIII",    LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "AmmoCapacity"),
        new(LocationConstants.Fabricator_TankGuard_1,        "Craft: Tank Guard I",         LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "TankGuard"),
        new(LocationConstants.Fabricator_TankGuard_2,        "Craft: Tank Guard II",        LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "TankGuard"),
        new(LocationConstants.Fabricator_TankGuard_3,        "Craft: Tank Guard III",       LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "TankGuard"),
        new(LocationConstants.Fabricator_GoldenSureshot_1,   "Craft: Golden Sureshot I",    LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "GoldenSureshot"),
        new(LocationConstants.Fabricator_GoldenSureshot_2,   "Craft: Golden Sureshot II",   LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "GoldenSureshot"),
        new(LocationConstants.Fabricator_GoldenSureshot_3,   "Craft: Golden Sureshot III",  LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "GoldenSureshot"),
        new(LocationConstants.Fabricator_ShadowSureshot,     "Craft: Shadow Sureshot",      LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "ShadowSureshot"),
        new(LocationConstants.Fabricator_ArchiveKey,         "Craft: Drone Archive Key",    LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "ArchiveKey"),
        new(LocationConstants.Fabricator_EnergyDelay_1,      "Craft: Power Injector I",     LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "EnergyDelay"),
        new(LocationConstants.Fabricator_EnergyDelay_2,      "Craft: Power Injector II",    LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "EnergyDelay"),
        new(LocationConstants.Fabricator_EnergyRegen_1,      "Craft: Regenerator I",        LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "EnergyRegen"),
        new(LocationConstants.Fabricator_EnergyRegen_2,      "Craft: Regenerator II",       LocationType.FabricatorCraft, "zoneRanch", "Fabricator", "EnergyRegen"),

        // -------------------------------------------------------------------------
        // RESEARCH DRONES (IDs 819450–819472) — EntryName = ResearchDroneEntry name
        // GameObjectName and SceneName are informational only.
        // -------------------------------------------------------------------------

        // Conservatory sub-zones (5 drones) ✅
        new(LocationConstants.ResearchDrone_Gully,               "Research Drone: Conservatory - Gully",        LocationType.ResearchDrone, "zoneConservatory_Arboretum", "Drone_2", "ResearchDroneGully"),
        new(LocationConstants.ResearchDrone_Conservatory,        "Research Drone: Conservatory - Above Gully entrance", LocationType.ResearchDrone, "zoneConservatory_Arboretum", "Drone_2", "ResearchDroneConservatory"),
        new(LocationConstants.ResearchDrone_TheDen,              "Research Drone: Conservatory - The Den",      LocationType.ResearchDrone, "zoneConservatory_Den",       "Drone_2", "ResearchDroneTheDen"),
        new(LocationConstants.ResearchDrone_Archway,             "Research Drone: Conservatory - Archway",      LocationType.ResearchDrone, "zoneConservatory_Garden",    "Drone_2", "ResearchDroneArchway"),
        new(LocationConstants.ResearchDrone_Tidepools,           "Research Drone: Conservatory - Tidepools",    LocationType.ResearchDrone, "zoneConservatory_Pools",     "Drone_2", "ResearchDroneTidepools"),

        // Rainbow Fields (2 drones) ✅
        new(LocationConstants.ResearchDrone_FieldsExpanse,       "Research Drone: Rainbow Fields - First big area",               LocationType.ResearchDrone, "zoneFields_Area1", "Drone_2", "ResearchDroneFieldsExpanse"),
        new(LocationConstants.ResearchDrone_FieldsBluff,         "Research Drone: Rainbow Fields - By path to Starlight Strand",  LocationType.ResearchDrone, "zoneFields_Area3", "Drone_2", "ResearchDroneFieldsBluff"),

        // Ember Valley / zoneGorge (6 drones) ✅
        new(LocationConstants.ResearchDrone_GorgeOverlook,       "Research Drone: Ember Valley - Before 3-geyser main area", LocationType.ResearchDrone, "zoneGorge_Area1", "Drone_2", "ResearchDroneGorgeOverlook"),
        new(LocationConstants.ResearchDrone_GorgeRuinedOverlook, "Research Drone: Ember Valley - Below Angler ruins",        LocationType.ResearchDrone, "zoneGorge_Area2", "Drone_2", "ResearchDroneGorgeRuinedOverlook"),
        new(LocationConstants.ResearchDrone_GorgeOceanPerch,     "Research Drone: Ember Valley - Next to Tabby Gordo",       LocationType.ResearchDrone, "zoneGorge_Area3", "Drone_2", "ResearchDroneGorgeOceanPerch"),
        new(LocationConstants.ResearchDrone_GorgeCaveHub,        "Research Drone: Ember Valley - In main lava cave",         LocationType.ResearchDrone, "zoneGorge_Area4", "Drone_2", "ResearchDroneGorgeCaveHub"),
        new(LocationConstants.ResearchDrone_GorgeLabyrinthGate,  "Research Drone: Ember Valley - Grey Labyrinth Gate",       LocationType.ResearchDrone, "zoneGorge_Area4", "Drone_2", "ResearchDroneGorgeLabyrinthGate"),
        new(LocationConstants.ResearchDrone_GorgeMagmaFieldsPerch,"Research Drone: Ember Valley - Magma Fields Perch",       LocationType.ResearchDrone, "zoneGorge_Area4", "Drone_2", "ResearchDroneGorgeMagmaFieldsPerch"),

        // Starlight Strand / zoneStrand (6 drones) ✅
        new(LocationConstants.ResearchDrone_StrandField,         "Research Drone: Starlight Strand - Start of Blue area",          LocationType.ResearchDrone, "zoneStrand",       "Drone_2", "ResearchDroneStrandField"),
        new(LocationConstants.ResearchDrone_StrandMushroomAlley, "Research Drone: Starlight Strand - Mushroom Alley",              LocationType.ResearchDrone, "zoneStrand_Area1", "Drone_2", "ResearchDroneStrandMushroomAlley"),
        new(LocationConstants.ResearchDrone_StrandWaterfall,     "Research Drone: Starlight Strand - In front of Honey Gordo",     LocationType.ResearchDrone, "zoneStrand_Area2", "Drone_2", "ResearchDroneStrandWaterfall"),
        new(LocationConstants.ResearchDrone_StrandSplitTree,     "Research Drone: Starlight Strand - Central Blue/Red split area", LocationType.ResearchDrone, "zoneStrand_Area2", "Drone_2", "ResearchDroneStrandSplitTree"),
        new(LocationConstants.ResearchDrone_StrandSlopedCliff,   "Research Drone: Starlight Strand - Southeast Red path",          LocationType.ResearchDrone, "zoneStrand_Area3", "Drone_2", "ResearchDroneStrandSlopedCliff"),
        new(LocationConstants.ResearchDrone_StrandLabyrinthGate, "Research Drone: Starlight Strand - Grey Labyrinth Gate",         LocationType.ResearchDrone, "zoneStrand_Area4", "Drone_2", "ResearchDroneStrandLabyrinthGate"),

        // Powderfall Bluffs / zoneBluffs (4 drones) ✅
        new(LocationConstants.ResearchDrone_BluffsAurora,        "Research Drone: Powderfall Bluffs - Southwest Island",       LocationType.ResearchDrone, "zoneBluffs_Area1", "Drone_2", "ResearchDroneBluffsAurora"),
        new(LocationConstants.ResearchDrone_BluffsIntro,         "Research Drone: Powderfall Bluffs - Zone Entrance",          LocationType.ResearchDrone, "zoneBluffs_Area1", "Drone_2", "ResearchDroneBluffsIntro"),
        new(LocationConstants.ResearchDrone_BluffsSaber,         "Research Drone: Powderfall Bluffs - Flower Cave",            LocationType.ResearchDrone, "zoneBluffs_Area3", "Drone_2", "ResearchDroneBluffsSaber"),
        new(LocationConstants.ResearchDrone_BluffsFinal,         "Research Drone: Powderfall Bluffs - Below Eastern Map Node", LocationType.ResearchDrone, "zoneBluffs_Area3", "Drone_2", "ResearchDroneBluffsFinal"),

        // -------------------------------------------------------------------------
        // RESEARCH DRONE ARCHIVES (IDs 819473–819479, 819490–819495, 820075–820080)
        // EntryName = archivedEntry name ("<DroneEntryName>Archive"). COMPLETE: 19 of 23 drones;
        // the 4 PB drones have none. Never add rows from the naming pattern — a nonexistent
        // archive is an unreachable location. Confirm with F9 → "Dump Research Drone Archives".
        // -------------------------------------------------------------------------

        // Conservatory (5)
        new(LocationConstants.ResearchDroneArchive_Gully,               "Research Drone Archive: Conservatory - Gully",        LocationType.ResearchDroneArchive, "zoneConservatory_Arboretum", "Drone_2", "ResearchDroneGullyArchive"),
        new(LocationConstants.ResearchDroneArchive_Conservatory,        "Research Drone Archive: Conservatory - Above Gully entrance", LocationType.ResearchDroneArchive, "zoneConservatory_Arboretum", "Drone_2", "ResearchDroneConservatoryArchive"),
        new(LocationConstants.ResearchDroneArchive_TheDen,              "Research Drone Archive: Conservatory - The Den",      LocationType.ResearchDroneArchive, "zoneConservatory_Den",       "Drone_2", "ResearchDroneTheDenArchive"),
        new(LocationConstants.ResearchDroneArchive_Archway,             "Research Drone Archive: Conservatory - Archway",      LocationType.ResearchDroneArchive, "zoneConservatory_Garden",    "Drone_2", "ResearchDroneArchwayArchive"),
        new(LocationConstants.ResearchDroneArchive_Tidepools,           "Research Drone Archive: Conservatory - Tidepools",    LocationType.ResearchDroneArchive, "zoneConservatory_Pools",     "Drone_2", "ResearchDroneTidepoolsArchive"),

        // Rainbow Fields (2)
        new(LocationConstants.ResearchDroneArchive_FieldsExpanse,       "Research Drone Archive: Rainbow Fields - First big area",              LocationType.ResearchDroneArchive, "zoneFields_Area1", "Drone_2", "ResearchDroneFieldsExpanseArchive"),
        new(LocationConstants.ResearchDroneArchive_FieldsBluff,         "Research Drone Archive: Rainbow Fields - By path to Starlight Strand", LocationType.ResearchDroneArchive, "zoneFields_Area3", "Drone_2", "ResearchDroneFieldsBluffArchive"),

        // Ember Valley (6)
        new(LocationConstants.ResearchDroneArchive_GorgeOverlook,       "Research Drone Archive: Ember Valley - Before 3-geyser main area", LocationType.ResearchDroneArchive, "zoneGorge_Area1", "Drone_2", "ResearchDroneGorgeOverlookArchive"),
        new(LocationConstants.ResearchDroneArchive_GorgeRuinedOverlook, "Research Drone Archive: Ember Valley - Below Angler ruins",        LocationType.ResearchDroneArchive, "zoneGorge_Area2", "Drone_2", "ResearchDroneGorgeRuinedOverlookArchive"),
        new(LocationConstants.ResearchDroneArchive_GorgeOceanPerch,     "Research Drone Archive: Ember Valley - Next to Tabby Gordo",       LocationType.ResearchDroneArchive, "zoneGorge_Area3", "Drone_2", "ResearchDroneGorgeOceanPerchArchive"),
        new(LocationConstants.ResearchDroneArchive_GorgeCaveHub,        "Research Drone Archive: Ember Valley - In main lava cave",         LocationType.ResearchDroneArchive, "zoneGorge_Area4", "Drone_2", "ResearchDroneGorgeCaveHubArchive"),
        new(LocationConstants.ResearchDroneArchive_GorgeLabyrinthGate,  "Research Drone Archive: Ember Valley - Grey Labyrinth Gate",       LocationType.ResearchDroneArchive, "zoneGorge_Area4", "Drone_2", "ResearchDroneGorgeLabyrinthGateArchive"),
        new(LocationConstants.ResearchDroneArchive_GorgeMagmaFieldsPerch,"Research Drone Archive: Ember Valley - Magma Fields Perch",       LocationType.ResearchDroneArchive, "zoneGorge_Area4", "Drone_2", "ResearchDroneGorgeMagmaFieldsPerchArchive"),

        // Starlight Strand (6)
        new(LocationConstants.ResearchDroneArchive_StrandField,         "Research Drone Archive: Starlight Strand - Start of Blue area",    LocationType.ResearchDroneArchive, "zoneStrand",       "Drone_2", "ResearchDroneStrandFieldArchive"),
        new(LocationConstants.ResearchDroneArchive_StrandMushroomAlley, "Research Drone Archive: Starlight Strand - Mushroom Alley",        LocationType.ResearchDroneArchive, "zoneStrand_Area1", "Drone_2", "ResearchDroneStrandMushroomAlleyArchive"),
        new(LocationConstants.ResearchDroneArchive_StrandWaterfall,     "Research Drone Archive: Starlight Strand - In front of Honey Gordo",LocationType.ResearchDroneArchive, "zoneStrand_Area2", "Drone_2", "ResearchDroneStrandWaterfallArchive"),
        new(LocationConstants.ResearchDroneArchive_StrandSplitTree,     "Research Drone Archive: Starlight Strand - Central Blue/Red split area", LocationType.ResearchDroneArchive, "zoneStrand_Area2", "Drone_2", "ResearchDroneStrandSplitTreeArchive"),
        new(LocationConstants.ResearchDroneArchive_StrandSlopedCliff,   "Research Drone Archive: Starlight Strand - Southeast Red path",    LocationType.ResearchDroneArchive, "zoneStrand_Area3", "Drone_2", "ResearchDroneStrandSlopedCliffArchive"),
        new(LocationConstants.ResearchDroneArchive_StrandLabyrinthGate, "Research Drone Archive: Starlight Strand - Grey Labyrinth Gate",   LocationType.ResearchDroneArchive, "zoneStrand_Area4", "Drone_2", "ResearchDroneStrandLabyrinthGateArchive"),

        // Powderfall Bluffs — none.

        // -------------------------------------------------------------------------
        // GHOSTLY DRONES (IDs 819480–819489) — TreasurePod nodes; GameObjectName = posKey
        // -------------------------------------------------------------------------
        new(LocationConstants.GhostlyDrone_Conservatory_01,     "Ghostly Drone: Conservatory - Archway/Den/Gully",     LocationType.GhostlyDrone, "zoneConservatory",  "zoneConservatory_560_42_466"),   // parent: ComponentAcquisitionDroneConservatory
        new(LocationConstants.GhostlyDrone_Conservatory_02,     "Ghostly Drone: Conservatory - Digsite",     LocationType.GhostlyDrone, "zoneConservatory",  "zoneConservatory_589_27_27"),    // parent: ComponentAcquisitionDroneConservatory3
        new(LocationConstants.GhostlyDrone_Conservatory_03,     "Ghostly Drone: Conservatory - Tidepools",     LocationType.GhostlyDrone, "zoneConservatory",  "zoneConservatory_740_17_506"),   // parent: ComponentAcquisitionDroneConservatory2
        new(LocationConstants.GhostlyDrone_RainbowFields_01,    "Ghostly Drone: Rainbow Fields - Central Spire",     LocationType.GhostlyDrone, "zoneFields_Area1",  "zoneFields_Area1_219_62_277"),   // parent: ComponentAcquisitionDroneFields
        new(LocationConstants.GhostlyDrone_EmberValley_01,      "Ghostly Drone: Ember Valley - Hot Spring above Powderfall Bluffs Entrance",       LocationType.GhostlyDrone, "zoneGorge_Area3",  "zoneGorge_Area3_-615_82_692"),
        new(LocationConstants.GhostlyDrone_StarlightStrand_01,  "Ghostly Drone - Starlight Strand",   LocationType.GhostlyDrone, "zoneStrand_Area2", "zoneStrand_Area2_176_71_-395"),
        new(LocationConstants.GhostlyDrone_PowderfallBluffs_01, "Ghostly Drone - Powderfall Bluffs",  LocationType.GhostlyDrone, "zoneBluffs_Area4", "zoneBluffs_Area4_-1050_71_1823"),
        new(LocationConstants.GhostlyDrone_GreyLabyrinth_01,    "Ghostly Drone: Grey Labyrinth - Dreamland Entrance",   LocationType.GhostlyDrone, "zoneLabyrinthDreamland",             "zoneLabyrinthDreamland_1208_142_-834"),
        new(LocationConstants.GhostlyDrone_GreyLabyrinth_02,    "Ghostly Drone: Grey Labyrinth - Terrarium",   LocationType.GhostlyDrone, "zoneLabyrinthTerrarium_FoyerGazebo", "zoneLabyrinthTerrarium_FoyerGazebo_1941_170_-792"),
        new(LocationConstants.GhostlyDrone_GreyLabyrinth_03,    "Ghostly Drone: Grey Labyrinth - Prismacore Bridge",   LocationType.GhostlyDrone, "zoneLabyrinthCorePath",              "zoneLabyrinthCorePath_1415_57_-1008"),

        // -------------------------------------------------------------------------
        // CONVERSATION CONDITIONAL — Conditional mode and above
        // SceneName = rancher, GameObjectName = conversation debug name (for all conversations).
        // Two more Conditional rows sit in the DECO and STORY sections below.
        // -------------------------------------------------------------------------

        new(LocationConstants.Conv_Viktor_IntroCall,           "Viktor: Intro Call",                  LocationType.ConversationConditional, "Viktor", "ViktorIntroCall"),
        new(LocationConstants.Conv_Viktor_EnergyBeamNode,     "Viktor: Radiant Projector Blueprint", LocationType.ConversationConditional, "Viktor", "ViktorStoryCipher4"),
        new(LocationConstants.Conv_Mochi_IntroCall,            "Mochi: Intro Call",                   LocationType.ConversationConditional, "Mochi",  "MochiIntroCall"),
        new(LocationConstants.Conv_Ogden_IntroCall,            "Ogden: Intro Call",                   LocationType.ConversationConditional, "Ogden",  "OgdenIntroCall"),
        new(LocationConstants.Conv_Thora_IntroCall,            "Thora: Intro Call",                   LocationType.ConversationConditional, "Thora",  "ThoraIntroCall"),
        new(LocationConstants.Conv_Thora_GordoSnareAdvanced,  "Thora: Gordo Snare Advanced",         LocationType.ConversationConditional, "Thora",  "ThoraGift2"),
        new(LocationConstants.Conv_BOb_IntroCall,              "BOb: Intro Call",                     LocationType.ConversationConditional, "BOb",    "BObGift1Intro"),  // → RainbowMound blueprint
        new(LocationConstants.Conv_Mochi_ArchiveKeyComponent, "Mochi: Archive Key",                  LocationType.ConversationConditional, "Mochi",  "MochiStoryDrones3"),

        // -------------------------------------------------------------------------
        // CONVERSATION KEY GIFTS — All mode only
        // -------------------------------------------------------------------------
        new(LocationConstants.Conv_Viktor_GadgetIntro,        "Viktor: Gadget Introduction",         LocationType.ConversationKeyGift, "Viktor", "ViktorGift_GadgetIntro"),
        new(LocationConstants.Conv_Viktor_TeleporterPink,     "Viktor: Teleporter Pink",             LocationType.ConversationKeyGift, "Viktor", "ViktorGift1_TeleporterPink"),
        new(LocationConstants.Conv_Viktor_TeleporterBlue,     "Viktor: Teleporter Blue",             LocationType.ConversationKeyGift, "Viktor", "ViktorGift2_TeleporterBlue"),
        new(LocationConstants.Conv_Viktor_TeleporterGrey,     "Viktor: Teleporter Grey",             LocationType.ConversationKeyGift, "Viktor", "ViktorGift3_TeleporterGrey"),
        new(LocationConstants.Conv_Viktor_TeleporterViolet,   "Viktor: Teleporter Violet",           LocationType.ConversationKeyGift, "Viktor", "ViktorGift4_TeleporterViolet"),
        new(LocationConstants.Conv_Viktor_TeleporterHomeBlue, "Viktor: Home Teleporter Blue",        LocationType.ConversationKeyGift, "Viktor", "ViktorGift_TeleporterHome1Blue"),
        new(LocationConstants.Conv_Viktor_TeleporterHomeRed,  "Viktor: Home Teleporter Red",         LocationType.ConversationKeyGift, "Viktor", "ViktorGift_TeleporterHome2Red"),
        new(LocationConstants.Conv_Viktor_TeleporterHomeGreen,"Viktor: Home Teleporter Green",       LocationType.ConversationKeyGift, "Viktor", "ViktorGift_TeleporterHome3Green"),
        new(LocationConstants.Conv_Ogden_SuperHydroTurret,    "Ogden: Super Hydro Turret",           LocationType.ConversationKeyGift, "Ogden",  "OgdenGift1"),
        new(LocationConstants.Conv_Ogden_PortableScareSlime,  "Ogden: Portable Scare Slime",         LocationType.ConversationKeyGift, "Ogden",  "OgdenGift3"),
        new(LocationConstants.Conv_Mochi_MarketLink,          "Mochi: Market Link",                  LocationType.ConversationKeyGift, "Mochi",  "MochiGift1"),

        // -------------------------------------------------------------------------
        // CONVERSATION DECORATION GIFTS — All mode only
        // -------------------------------------------------------------------------

        // BOb — Rainbow Lumps is Conditional (EV+Strand)
        new(LocationConstants.Conv_BOb_RainbowLumps,            "BOb: Rainbow Lumps Blueprint",            LocationType.ConversationConditional, "BOb", "BObGift2"),
        new(LocationConstants.Conv_BOb_ThinCavePillar,          "BOb: Thin Cave Pillar Blueprint",         LocationType.ConversationDecoGift, "BOb", "BObGift3"),
        new(LocationConstants.Conv_BOb_RockClump,               "BOb: Rock Clump Blueprint",               LocationType.ConversationDecoGift, "BOb", "BObGift4"),
        new(LocationConstants.Conv_BOb_ShortMagmaClump,         "BOb: Short Magma Clump Blueprint",        LocationType.ConversationDecoGift, "BOb", "BObGift6"),
        new(LocationConstants.Conv_BOb_RockFragments,           "BOb: Rock Fragments Blueprint",           LocationType.ConversationDecoGift, "BOb", "BObGiftRelocated1"),
        new(LocationConstants.Conv_BOb_StalagmiteCluster,       "BOb: Stalagmite Cluster Blueprint",       LocationType.ConversationDecoGift, "BOb", "BObGiftRelocated2"),
        new(LocationConstants.Conv_BOb_RockCluster,             "BOb: Rock Cluster Blueprint",             LocationType.ConversationDecoGift, "BOb", "BObGiftRelocated3"),
        new(LocationConstants.Conv_BOb_SharpBoulder,            "BOb: Sharp Boulder Blueprint",            LocationType.ConversationDecoGift, "BOb", "BObGiftRelocated4"),

        // Mochi
        new(LocationConstants.Conv_Mochi_RootArches,            "Mochi: Root Arches Blueprint",            LocationType.ConversationDecoGift, "Mochi", "MochiGift3"),
        new(LocationConstants.Conv_Mochi_VioletSwirlShroom,     "Mochi: Violet Swirl Shroom Blueprint",    LocationType.ConversationDecoGift, "Mochi", "MochiGift4"),
        new(LocationConstants.Conv_Mochi_ShortPinkCoralColumns, "Mochi: Short Pink Coral Columns Blueprint",LocationType.ConversationDecoGift, "Mochi", "MochiGift6"),
        new(LocationConstants.Conv_Mochi_AshBlooms,             "Mochi: Ash Blooms Blueprint",             LocationType.ConversationDecoGift, "Mochi", "MochiGift7"),
        new(LocationConstants.Conv_Mochi_TallAshwood,           "Mochi: Tall Ashwood Blueprint",           LocationType.ConversationDecoGift, "Mochi", "MochiGift8"),
        new(LocationConstants.Conv_Mochi_ShortRedAshwood,       "Mochi: Short Red Ashwood Blueprint",      LocationType.ConversationDecoGift, "Mochi", "MochiGift9"),
        new(LocationConstants.Conv_Mochi_RoundedMagmaPool,      "Mochi: Rounded Magma Pool Blueprint",     LocationType.ConversationDecoGift, "Mochi", "MochiGift10"),
        new(LocationConstants.Conv_Mochi_PinkGlowShroom,        "Mochi: Pink Glow Shroom Blueprint",       LocationType.ConversationDecoGift, "Mochi", "MochiGiftRelocated1"),
        new(LocationConstants.Conv_Mochi_GnarledAshwood,        "Mochi: Gnarled Ashwood Blueprint",        LocationType.ConversationDecoGift, "Mochi", "MochiGiftRelocated2"),
        new(LocationConstants.Conv_Mochi_AzureGlowShroom,       "Mochi: Azure Glow Shroom Blueprint",      LocationType.ConversationDecoGift, "Mochi", "MochiGiftRelocated3"),
        new(LocationConstants.Conv_Mochi_MediumRedAshwood,      "Mochi: Medium Red Ashwood Blueprint",     LocationType.ConversationDecoGift, "Mochi", "MochiGiftRelocated4"),

        // Ogden
        new(LocationConstants.Conv_Ogden_TallEmeraldCypress,    "Ogden: Tall Emerald Cypress Blueprint",   LocationType.ConversationDecoGift, "Ogden", "OgdenGift4"),
        new(LocationConstants.Conv_Ogden_EmeraldShrubs,         "Ogden: Emerald Shrubs Blueprint",         LocationType.ConversationDecoGift, "Ogden", "OgdenGift6"),
        new(LocationConstants.Conv_Ogden_AmberShrubs,           "Ogden: Amber Shrubs Blueprint",           LocationType.ConversationDecoGift, "Ogden", "OgdenGift7"),
        new(LocationConstants.Conv_Ogden_OchrePoppies,          "Ogden: Ochre Poppies Blueprint",          LocationType.ConversationDecoGift, "Ogden", "OgdenGift8"),
        new(LocationConstants.Conv_Ogden_EmeraldVineTrellis,    "Ogden: Emerald Vine Trellis Blueprint",   LocationType.ConversationDecoGift, "Ogden", "OgdenGift9"),
        new(LocationConstants.Conv_Ogden_PinkBonsai,            "Ogden: Pink Bonsai Blueprint",            LocationType.ConversationDecoGift, "Ogden", "OgdenGift10"),
        new(LocationConstants.Conv_Ogden_AzureShrubs,           "Ogden: Azure Shrubs Blueprint",           LocationType.ConversationDecoGift, "Ogden", "OgdenGiftRelocated1"),
        new(LocationConstants.Conv_Ogden_AmberCypress,          "Ogden: Amber Cypress Blueprint",          LocationType.ConversationDecoGift, "Ogden", "OgdenGiftRelocated3"),
        new(LocationConstants.Conv_Ogden_MediumPinkCoralColumns,"Ogden: Medium Pink Coral Columns Blueprint",LocationType.ConversationDecoGift,"Ogden","OgdenGiftRelocated4"),

        // Thora
        new(LocationConstants.Conv_Thora_PinkMangrove,          "Thora: Pink Mangrove Blueprint",          LocationType.ConversationDecoGift, "Thora", "ThoraGift1"),
        new(LocationConstants.Conv_Thora_RainbowGrass,          "Thora: Rainbow Grass Blueprint",          LocationType.ConversationDecoGift, "Thora", "ThoraGift3"),
        new(LocationConstants.Conv_Thora_PinkGrass,             "Thora: Pink Grass Blueprint",             LocationType.ConversationDecoGift, "Thora", "ThoraGift4"),
        new(LocationConstants.Conv_Thora_AmberGrass,            "Thora: Amber Grass Blueprint",            LocationType.ConversationDecoGift, "Thora", "ThoraGift5"),
        new(LocationConstants.Conv_Thora_ShortPalm,             "Thora: Short Palm Blueprint",             LocationType.ConversationDecoGift, "Thora", "ThoraGift6"),
        new(LocationConstants.Conv_Thora_GreenGrass,            "Thora: Green Grass Blueprint",            LocationType.ConversationDecoGift, "Thora", "ThoraGift7"),
        new(LocationConstants.Conv_Thora_RedGrass,              "Thora: Red Grass Blueprint",              LocationType.ConversationDecoGift, "Thora", "ThoraGift8"),
        new(LocationConstants.Conv_Thora_GoldpetalFlowers,      "Thora: Goldpetal Flowers Blueprint",      LocationType.ConversationDecoGift, "Thora", "ThoraGiftRelocated1"),
        new(LocationConstants.Conv_Thora_AzureGrass,            "Thora: Azure Grass Blueprint",            LocationType.ConversationDecoGift, "Thora", "ThoraGiftRelocated2"),
        new(LocationConstants.Conv_Thora_CinderSpikeBlossoms,   "Thora: Cinder Spike Blossoms Blueprint",  LocationType.ConversationDecoGift, "Thora", "ThoraGiftRelocated3"),
        new(LocationConstants.Conv_Thora_SunfireDaisies,        "Thora: Sunfire Daisies Blueprint",        LocationType.ConversationDecoGift, "Thora", "ThoraGiftRelocated4"),

        // Viktor decorative
        new(LocationConstants.Conv_Viktor_PinwheelLarge,        "Viktor: Large Pinwheel Blueprint",        LocationType.ConversationDecoGift, "Viktor", "ViktorGift_PinwheelLarge"),
        new(LocationConstants.Conv_Viktor_PinwheelSmall,        "Viktor: Small Pinwheel Blueprint",        LocationType.ConversationDecoGift, "Viktor", "ViktorGift_PinwheelSmall"),
        new(LocationConstants.Conv_Viktor_Streamer,             "Viktor: Streamer Blueprint",              LocationType.ConversationDecoGift, "Viktor", "ViktorGift_StreamerSimple"),
        new(LocationConstants.Conv_Viktor_StreamerScarf,        "Viktor: Streamer Scarf Blueprint",        LocationType.ConversationDecoGift, "Viktor", "ViktorGift_StreamerScarf"),
        new(LocationConstants.Conv_Viktor_SimpleFlag,           "Viktor: Simple Flag Blueprint",           LocationType.ConversationDecoGift, "Viktor", "ViktorGift_FlagSimple"),
        new(LocationConstants.Conv_Viktor_WindSocks,            "Viktor: Wind Socks Blueprint",            LocationType.ConversationDecoGift, "Viktor", "ViktorGift_Windsocks"),
        new(LocationConstants.Conv_Viktor_FlagAttention,        "Viktor: Attention Flag Blueprint",        LocationType.ConversationDecoGift, "Viktor", "ViktorGift_FlagAttention"),
        new(LocationConstants.Conv_Viktor_FlagCautious,         "Viktor: Cautious Flag Blueprint",         LocationType.ConversationDecoGift, "Viktor", "ViktorGift_FlagCautious"),
        new(LocationConstants.Conv_Viktor_FlagCurious,          "Viktor: Curious Flag Blueprint",          LocationType.ConversationDecoGift, "Viktor", "ViktorGift_FlagCurious"),

        // -------------------------------------------------------------------------
        // CONVERSATION NON-GIFTS — All mode only (except BOb: Yolky 1, Conditional)
        // -------------------------------------------------------------------------

        new(LocationConstants.Conv_Viktor_StoryCipher1,         "Viktor: Cipher 1",                        LocationType.ConversationNonGift, "Viktor", "ViktorStoryCipher1"),
        new(LocationConstants.Conv_Viktor_StoryCipher2,         "Viktor: Cipher 2",                        LocationType.ConversationNonGift, "Viktor", "ViktorStoryCipher2"),
        new(LocationConstants.Conv_Viktor_StoryCipher3,         "Viktor: Cipher 3",                        LocationType.ConversationNonGift, "Viktor", "ViktorStoryCipher3"),
        new(LocationConstants.Conv_Viktor_Deflect1,             "Viktor: Deflect 1",                       LocationType.ConversationNonGift, "Viktor", "ViktorDeflect1"),
        new(LocationConstants.Conv_Viktor_Deflect2,             "Viktor: Deflect 2",                       LocationType.ConversationNonGift, "Viktor", "ViktorDeflect2"),
        new(LocationConstants.Conv_Viktor_Deflect3,             "Viktor: Deflect 3",                       LocationType.ConversationNonGift, "Viktor", "ViktorDeflect3"),

        new(LocationConstants.Conv_Mochi_StoryDrones1,          "Mochi: Drone Story 1",                    LocationType.ConversationNonGift, "Mochi", "MochiStoryDrones1"),
        new(LocationConstants.Conv_Mochi_StoryDrones2,          "Mochi: Drone Story 2",                    LocationType.ConversationNonGift, "Mochi", "MochiStoryDrones2"),
        new(LocationConstants.Conv_Mochi_Deflect1,              "Mochi: Deflect 1",                        LocationType.ConversationNonGift, "Mochi", "MochiDeflect1"),
        new(LocationConstants.Conv_Mochi_Deflect2,              "Mochi: Deflect 2",                        LocationType.ConversationNonGift, "Mochi", "MochiDeflect2"),
        new(LocationConstants.Conv_Mochi_Deflect3,              "Mochi: Deflect 3",                        LocationType.ConversationNonGift, "Mochi", "MochiDeflect3"),

        new(LocationConstants.Conv_Ogden_StoryRainbow1,         "Ogden: Rainbow Story 1",                  LocationType.ConversationNonGift, "Ogden", "OgdenStoryRainbow1"),
        new(LocationConstants.Conv_Ogden_StoryRainbow2,         "Ogden: Rainbow Story 2",                  LocationType.ConversationNonGift, "Ogden", "OgdenStoryRainbow2"),
        new(LocationConstants.Conv_Ogden_StoryRainbow3,         "Ogden: Rainbow Story 3",                  LocationType.ConversationNonGift, "Ogden", "OgdenStoryRainbow3"),
        new(LocationConstants.Conv_Ogden_Deflect1,              "Ogden: Deflect 1",                        LocationType.ConversationNonGift, "Ogden", "OgdenDeflect1"),
        new(LocationConstants.Conv_Ogden_Deflect2,              "Ogden: Deflect 2",                        LocationType.ConversationNonGift, "Ogden", "OgdenDeflect2"),
        new(LocationConstants.Conv_Ogden_Deflect3,              "Ogden: Deflect 3",                        LocationType.ConversationNonGift, "Ogden", "OgdenDeflect3"),

        new(LocationConstants.Conv_Thora_StoryBigNews1,         "Thora: Big News 1",                       LocationType.ConversationNonGift, "Thora", "ThoraStoryBigNews1"),
        new(LocationConstants.Conv_Thora_StoryBigNews2,         "Thora: Big News 2",                       LocationType.ConversationNonGift, "Thora", "ThoraStoryBigNews2"),
        new(LocationConstants.Conv_Thora_StoryBigNews3,         "Thora: Big News 3",                       LocationType.ConversationNonGift, "Thora", "ThoraStoryBigNews3"),
        new(LocationConstants.Conv_Thora_Deflect1,              "Thora: Deflect 1",                        LocationType.ConversationNonGift, "Thora", "ThoraDeflect1"),
        new(LocationConstants.Conv_Thora_Deflect2,              "Thora: Deflect 2",                        LocationType.ConversationNonGift, "Thora", "ThoraDeflect2"),
        new(LocationConstants.Conv_Thora_Deflect3,              "Thora: Deflect 3",                        LocationType.ConversationNonGift, "Thora", "ThoraDeflect3"),

        new(LocationConstants.Conv_BOb_Yolky1,                  "BOb: Yolky 1",                            LocationType.ConversationConditional, "BOb", "BObYolky1"),

        new(LocationConstants.Conv_Gigi_Intro,                  "Gigi: Intro",                             LocationType.ConversationNonGift, "Gigi", "GigiIntro"),
        new(LocationConstants.Conv_Gigi_IntroAlt,               "Gigi: Intro Alt",                         LocationType.ConversationNonGift, "Gigi", "GigiIntroAlt"),
        new(LocationConstants.Conv_Gigi_Hub,                    "Gigi: Hub",                               LocationType.ConversationNonGift, "Gigi", "GigiHub"),
        new(LocationConstants.Conv_Gigi_ShadowPlort,            "Gigi: Shadow Plort",                      LocationType.ConversationNonGift, "Gigi", "GigiShadowPlort"),
        new(LocationConstants.Conv_Gigi_Architecture,           "Gigi: Architecture",                      LocationType.ConversationNonGift, "Gigi", "GigiArchitecture"),
        new(LocationConstants.Conv_Gigi_Detector,               "Gigi: Detector",                          LocationType.ConversationNonGift, "Gigi", "GigiDetector"),
        new(LocationConstants.Conv_Gigi_DetectorAlt,            "Gigi: Detector Alt",                      LocationType.ConversationNonGift, "Gigi", "GigiDetectorAlt"),
        new(LocationConstants.Conv_Gigi_Secret,                 "Gigi: Secret",                            LocationType.ConversationNonGift, "Gigi", "GigiSecret"),
        new(LocationConstants.Conv_Gigi_DreamWorld,             "Gigi: Dream World",                       LocationType.ConversationNonGift, "Gigi", "GigiDreamWorld"),
        new(LocationConstants.Conv_Gigi_DreamGold,              "Gigi: Dream Gold",                        LocationType.ConversationNonGift, "Gigi", "GigiDreamGold"),
        new(LocationConstants.Conv_Gigi_EndTemp,                "Gigi: End (Temp)",                        LocationType.ConversationNonGift, "Gigi", "GigiEndTemp"),
        new(LocationConstants.Conv_Gigi_BadConnection,          "Gigi: Bad Connection",                    LocationType.ConversationNonGift, "Gigi", "GigiBadConnection"),
        new(LocationConstants.Conv_Gigi_EnteringTerrarium,      "Gigi: Entering Terrarium",                LocationType.ConversationNonGift, "Gigi", "GigiEnteringTerrarium"),
        new(LocationConstants.Conv_Gigi_MiniatureMuseum,        "Gigi: Miniature Museum",                  LocationType.ConversationNonGift, "Gigi", "GigiMiniatureMuseum"),
        new(LocationConstants.Conv_Gigi_OutsideGoldRoom,        "Gigi: Outside Gold Room",                 LocationType.ConversationNonGift, "Gigi", "GigiOutsideGoldRoom"),
        new(LocationConstants.Conv_Gigi_AlcoveWithTree,         "Gigi: Alcove With Tree",                  LocationType.ConversationNonGift, "Gigi", "GigiAlcoveWithTree"),
        new(LocationConstants.Conv_Gigi_Core_Intro,             "Gigi: Core Intro",                        LocationType.ConversationNonGift, "Gigi", "GigiCore_Intro"),
        new(LocationConstants.Conv_Gigi_RewardsKiosk,           "Gigi: Rewards Kiosk",                     LocationType.ConversationNonGift, "Gigi", "GigiRewardsKiosk"),
        new(LocationConstants.Conv_Gigi_RewardsKiosk_PlortReminder,       "Gigi: Plort Reminder",          LocationType.ConversationNonGift, "Gigi", "GigiRewardsKiosk_PlortReminder"),
        new(LocationConstants.Conv_Gigi_RewardsKiosk_HarmonizerReminder,  "Gigi: Harmonizer Reminder",     LocationType.ConversationNonGift, "Gigi", "GigiRewardsKiosk_HarmonizerReminder"),
        new(LocationConstants.Conv_Gigi_RewardsKiosk_PostGameDialog,      "Gigi: Post-Game Dialog",        LocationType.ConversationNonGift, "Gigi", "GigiRewardsKiosk_PostGameDialog"),
        new(LocationConstants.Conv_Gigi_RewardsKiosk_BossFightPrompt,     "Gigi: Boss Fight Prompt",       LocationType.ConversationNonGift, "Gigi", "GigiRewardsKiosk_BossFightPrompt"),
        new(LocationConstants.Conv_Gigi_Core_HarmonizerQuest,  "Gigi: Harmonizer Quest",                  LocationType.ConversationNonGift, "Gigi", "GigiCore_HarmonizerQuest"),
        new(LocationConstants.Conv_Gigi_Core_HydroShower,      "Gigi: Hydro Shower",                      LocationType.ConversationNonGift, "Gigi", "GigiCore_HydroShower"),
        new(LocationConstants.Conv_Gigi_Core_NeedsWaterTank,   "Gigi: Needs Water Tank",                  LocationType.ConversationNonGift, "Gigi", "GigiCore_NeedsWaterTank"),
        new(LocationConstants.Conv_Gigi_Core_StartFight,       "Gigi: Start Fight",                       LocationType.ConversationNonGift, "Gigi", "GigiCore_StartFight"),
        new(LocationConstants.Conv_Gigi_Core_StartFightAlt,    "Gigi: Start Fight Alt",                   LocationType.ConversationNonGift, "Gigi", "GigiCore_StartFightAlt"),
        new(LocationConstants.Conv_Gigi_Core_RetryFight,       "Gigi: Retry Fight",                       LocationType.ConversationNonGift, "Gigi", "GigiCore_RetryFight"),
        new(LocationConstants.Conv_Gigi_Core_FightComplete,    "Gigi: Fight Complete",                    LocationType.ConversationNonGift, "Gigi", "GigiCore_FightComplete"),
        new(LocationConstants.Conv_Gigi_Core_PostGame,         "Gigi: Post Game",                         LocationType.ConversationNonGift, "Gigi", "GigiCore_PostGame"),

        // -------------------------------------------------------------------------
        // RADIANT SLIMEPEDIA ENTRIES (819821–819842) — EntryName = RadiantSlimePediaEntry.name
        // A PediaEntry subclass, so SlimepediaPatch covers it.
        // -------------------------------------------------------------------------
        new(LocationConstants.SlimepediaRadiant_Angler,   "Radiant Slimepedia: Angler",   LocationType.SlimepediaRadiantEntry, "", "", "RadiantAngler"),
        new(LocationConstants.SlimepediaRadiant_Batty,    "Radiant Slimepedia: Batty",    LocationType.SlimepediaRadiantEntry, "", "", "RadiantBatty"),
        new(LocationConstants.SlimepediaRadiant_Boom,     "Radiant Slimepedia: Boom",     LocationType.SlimepediaRadiantEntry, "", "", "RadiantBoom"),
        new(LocationConstants.SlimepediaRadiant_Cotton,   "Radiant Slimepedia: Cotton",   LocationType.SlimepediaRadiantEntry, "", "", "RadiantCotton"),
        new(LocationConstants.SlimepediaRadiant_Crystal,  "Radiant Slimepedia: Crystal",  LocationType.SlimepediaRadiantEntry, "", "", "RadiantCrystal"),
        new(LocationConstants.SlimepediaRadiant_Dervish,  "Radiant Slimepedia: Dervish",  LocationType.SlimepediaRadiantEntry, "", "", "RadiantDervish"),
        new(LocationConstants.SlimepediaRadiant_Fire,     "Radiant Slimepedia: Fire",     LocationType.SlimepediaRadiantEntry, "", "", "RadiantFire"),
        new(LocationConstants.SlimepediaRadiant_Flutter,  "Radiant Slimepedia: Flutter",  LocationType.SlimepediaRadiantEntry, "", "", "RadiantFlutter"),
        new(LocationConstants.SlimepediaRadiant_Honey,    "Radiant Slimepedia: Honey",    LocationType.SlimepediaRadiantEntry, "", "", "RadiantHoney"),
        new(LocationConstants.SlimepediaRadiant_Hunter,   "Radiant Slimepedia: Hunter",   LocationType.SlimepediaRadiantEntry, "", "", "RadiantHunter"),
        new(LocationConstants.SlimepediaRadiant_Hyper,    "Radiant Slimepedia: Hyper",    LocationType.SlimepediaRadiantEntry, "", "", "RadiantHyper"),
        new(LocationConstants.SlimepediaRadiant_Phosphor, "Radiant Slimepedia: Phosphor", LocationType.SlimepediaRadiantEntry, "", "", "RadiantPhosphor"),
        new(LocationConstants.SlimepediaRadiant_Pink,     "Radiant Slimepedia: Pink",     LocationType.SlimepediaRadiantEntry, "", "", "RadiantPink"),
        new(LocationConstants.SlimepediaRadiant_Puddle,   "Radiant Slimepedia: Puddle",   LocationType.SlimepediaRadiantEntry, "", "", "RadiantPuddle"),
        new(LocationConstants.SlimepediaRadiant_Ringtail, "Radiant Slimepedia: Ringtail", LocationType.SlimepediaRadiantEntry, "", "", "RadiantRingtail"),
        new(LocationConstants.SlimepediaRadiant_Rock,     "Radiant Slimepedia: Rock",     LocationType.SlimepediaRadiantEntry, "", "", "RadiantRock"),
        new(LocationConstants.SlimepediaRadiant_Saber,    "Radiant Slimepedia: Saber",    LocationType.SlimepediaRadiantEntry, "", "", "RadiantSaber"),
        new(LocationConstants.SlimepediaRadiant_Sloomber, "Radiant Slimepedia: Sloomber", LocationType.SlimepediaRadiantEntry, "", "", "RadiantSloomber"),
        new(LocationConstants.SlimepediaRadiant_Tabby,    "Radiant Slimepedia: Tabby",    LocationType.SlimepediaRadiantEntry, "", "", "RadiantTabby"),
        new(LocationConstants.SlimepediaRadiant_Tangle,   "Radiant Slimepedia: Tangle",   LocationType.SlimepediaRadiantEntry, "", "", "RadiantTangle"),
        new(LocationConstants.SlimepediaRadiant_Twin,     "Radiant Slimepedia: Twin",     LocationType.SlimepediaRadiantEntry, "", "", "RadiantTwin"),
        new(LocationConstants.SlimepediaRadiant_Yolky,    "Radiant Slimepedia: Yolky",    LocationType.SlimepediaRadiantEntry, "", "", "RadiantYolky"),

        // -------------------------------------------------------------------------
        // OTHER PLORT DOORS (819847–819874) — randomize_puzzle_doors; GameObjectName = posKey
        // Excludes the shadow doors and the PB region gate.
        // -------------------------------------------------------------------------

        // Ember Valley (4)
        new(LocationConstants.PlortDoor_EmberValley_1, "Plort Door: Ember Valley - Batty (Below Spawn)", LocationType.PuzzleDoor, "zoneGorge_Area1", "zoneGorge_Area1_-193_-1_471"),
        new(LocationConstants.PlortDoor_EmberValley_2, "Plort Door: Ember Valley - Angler (Ruins)", LocationType.PuzzleDoor, "zoneGorge_Area2", "zoneGorge_Area2_-332_10_285"),
        new(LocationConstants.PlortDoor_EmberValley_3, "Plort Door: Ember Valley - 3x Boom (Cave)", LocationType.PuzzleDoor, "zoneGorge_Area3", "zoneGorge_Area3_-353_6_625"),
        new(LocationConstants.PlortDoor_EmberValley_4, "Plort Door: Ember Valley - Batty/Boom/Tabby (Powderfall Bluffs)", LocationType.PuzzleDoor, "zoneGorge_Area3", "zoneGorge_Area3_-645_34_681"),

        // Rainbow Fields (1)
        new(LocationConstants.PlortDoor_RainbowFields_1, "Plort Door: Rainbow Fields - Tabby", LocationType.PuzzleDoor, "zoneFields", "zoneFields_338_-2_348"),

        // Starlight Strand (12)
        new(LocationConstants.PlortDoor_StarlightStrand_1,  "Plort Door: Starlight Strand - Rock (Tunnel)",  LocationType.PuzzleDoor, "zoneStrand",       "zoneStrand_149_1_-257"),
        new(LocationConstants.PlortDoor_StarlightStrand_2,  "Plort Door: Starlight Strand - Honey (Tunnel)",  LocationType.PuzzleDoor, "zoneStrand",       "zoneStrand_101_1_-232"),
        new(LocationConstants.PlortDoor_StarlightStrand_3,  "Plort Door: Starlight Strand - Hunter (Behind Spawn)",  LocationType.PuzzleDoor, "zoneStrand",       "zoneStrand_-5_13_-100"),
        new(LocationConstants.PlortDoor_StarlightStrand_4,  "Plort Door: Starlight Strand - Hunter (Blue area)",  LocationType.PuzzleDoor, "zoneStrand_Area1", "zoneStrand_Area1_59_14_-423"),
        new(LocationConstants.PlortDoor_StarlightStrand_5,  "Plort Door: Starlight Strand - Hunter (Cave behind Gordo)",  LocationType.PuzzleDoor, "zoneStrand_Area1", "zoneStrand_Area1_53_2_-487"),
        new(LocationConstants.PlortDoor_StarlightStrand_6,  "Plort Door: Starlight Strand - Rock (Seaside)",  LocationType.PuzzleDoor, "zoneStrand_Area1", "zoneStrand_Area1_49_-3_-534"),
        new(LocationConstants.PlortDoor_StarlightStrand_7,  "Plort Door: Starlight Strand - Angler (Red side Waterfall)",  LocationType.PuzzleDoor, "zoneStrand_Area2", "zoneStrand_Area2_257_10_-308"),
        new(LocationConstants.PlortDoor_StarlightStrand_8,  "Plort Door: Starlight Strand - Pink (Blue Feral Area)",  LocationType.PuzzleDoor, "zoneStrand_Area2", "zoneStrand_Area2_162_16_-360"),
        new(LocationConstants.PlortDoor_StarlightStrand_9,  "Plort Door: Starlight Strand - Phosphor (Tunnel West)",  LocationType.PuzzleDoor, "zoneStrand_Area2", "zoneStrand_Area2_198_6_-207"),
        new(LocationConstants.PlortDoor_StarlightStrand_10, "Plort Door: Starlight Strand - Flutter (North Seaside)", LocationType.PuzzleDoor, "zoneStrand_Area2", "zoneStrand_Area2_308_16_-278"),
        new(LocationConstants.PlortDoor_StarlightStrand_11, "Plort Door: Starlight Strand - Phosphor (Tunnel East)", LocationType.PuzzleDoor, "zoneStrand_Area2", "zoneStrand_Area2_251_2_-232"),
        new(LocationConstants.PlortDoor_StarlightStrand_12, "Plort Door: Starlight Strand - Flutter (Blue back wall)", LocationType.PuzzleDoor, "zoneStrand_Area4", "zoneStrand_Area4_116_60_-651"),

        // Grey Labyrinth (11)
        new(LocationConstants.PlortDoor_GreyLabyrinth_1,  "Plort Door: Grey Labyrinth - Rock (Waterworks)",  LocationType.PuzzleDoor, "zoneLabStrandEntrance",              "zoneLabStrandEntrance_1159_53_-1404"),
        new(LocationConstants.PlortDoor_GreyLabyrinth_2,  "Plort Door: Grey Labyrinth - Angler/Boom (Waterworks)",  LocationType.PuzzleDoor, "zoneLabStrandEntranceMain_B",        "zoneLabStrandEntranceMain_B_1222_29_-1307"),
        new(LocationConstants.PlortDoor_GreyLabyrinth_3,  "Plort Door: Grey Labyrinth - Batty (Waterworks)",  LocationType.PuzzleDoor, "zoneLabStrandEntranceMain_B",        "zoneLabStrandEntranceMain_B_1266_50_-1435"),
        new(LocationConstants.PlortDoor_GreyLabyrinth_4,  "Plort Door: Grey Labyrinth - Rock 2 (Lava Depths)",  LocationType.PuzzleDoor, "zoneLabValleyEntrance",              "zoneLabValleyEntrance_1786_66_-1155"),
        new(LocationConstants.PlortDoor_GreyLabyrinth_5,  "Plort Door: Grey Labyrinth - Rock (Lava Depths entrance)",  LocationType.PuzzleDoor, "zoneLabValleyEntrance",              "zoneLabValleyEntrance_1811_66_-1155"),
        new(LocationConstants.PlortDoor_GreyLabyrinth_6,  "Plort Door: Grey Labyrinth - Rock (Lava Depths main room)",  LocationType.PuzzleDoor, "zoneLabValleyEntrance",              "zoneLabValleyEntrance_1767_66_-1155"),
        new(LocationConstants.PlortDoor_GreyLabyrinth_7,  "Plort Door: Grey Labyrinth - Boom (Terrarium > Lava Depths)",  LocationType.PuzzleDoor, "zoneLabValleyEntrance",              "zoneLabValleyEntrance_1919_63_-1112"),
        new(LocationConstants.PlortDoor_GreyLabyrinth_8,  "Plort Door: Grey Labyrinth - Boom (Lava Depths Feral Area)",  LocationType.PuzzleDoor, "zoneLabValleyEntrance_B",            "zoneLabValleyEntrance_B_1833_49_-1094"),
        new(LocationConstants.PlortDoor_GreyLabyrinth_9,  "Plort Door: Grey Labyrinth - Shadow/Sloomber/Twin (The Impossible Sky)",  LocationType.PuzzleDoor, "zoneLabyrinthHub_C",                 "zoneLabyrinthHub_C_1469_88_-1057"),
        new(LocationConstants.PlortDoor_GreyLabyrinth_10, "Plort Door: Grey Labyrinth - Hunter (Terrarium)", LocationType.PuzzleDoor, "zoneLabyrinthTerrarium_JungleGlacier","zoneLabyrinthTerrarium_JungleGlacier_1951_140_-854"),
        new(LocationConstants.PlortDoor_GreyLabyrinth_11, "Plort Door: Grey Labyrinth - Angler (Terrarium)", LocationType.PuzzleDoor, "zoneLabyrinthTerrarium_JungleGlacier","zoneLabyrinthTerrarium_JungleGlacier_2145_155_-856"),

        // -------------------------------------------------------------------------
        // PLORT MARKET (IDs 819896–819920) — randomize_plort_market
        // GameObjectName = IdentifiableType.name. Grouped by where the plort natively lives.
        // -------------------------------------------------------------------------

        // Rainbow Fields (7)
        new(LocationConstants.PlortMarket_Pink,     "Plort Market: Pink Plort",     LocationType.PlortMarket, "", "PinkPlort"),
        new(LocationConstants.PlortMarket_Cotton,   "Plort Market: Cotton Plort",   LocationType.PlortMarket, "", "CottonPlort"),
        new(LocationConstants.PlortMarket_Phosphor, "Plort Market: Phosphor Plort", LocationType.PlortMarket, "", "PhosphorPlort"),
        new(LocationConstants.PlortMarket_Dervish,  "Plort Market: Dervish Plort",  LocationType.PlortMarket, "", "DervishPlort"),
        new(LocationConstants.PlortMarket_Gold,     "Plort Market: Gold Plort",     LocationType.PlortMarket, "", "GoldPlort"),
        new(LocationConstants.PlortMarket_Tangle,   "Plort Market: Tangle Plort",   LocationType.PlortMarket, "", "TanglePlort"),
        new(LocationConstants.PlortMarket_Yolky,    "Plort Market: Yolky Plort",    LocationType.PlortMarket, "", "YolkyPlort"),

        // Ember Valley (6)
        new(LocationConstants.PlortMarket_Rock,     "Plort Market: Rock Plort",     LocationType.PlortMarket, "", "RockPlort"),
        new(LocationConstants.PlortMarket_Tabby,    "Plort Market: Tabby Plort",    LocationType.PlortMarket, "", "TabbyPlort"),
        new(LocationConstants.PlortMarket_Crystal,  "Plort Market: Crystal Plort",  LocationType.PlortMarket, "", "CrystalPlort"),
        new(LocationConstants.PlortMarket_Batty,    "Plort Market: Batty Plort",    LocationType.PlortMarket, "", "BattyPlort"),
        new(LocationConstants.PlortMarket_Boom,     "Plort Market: Boom Plort",     LocationType.PlortMarket, "", "BoomPlort"),
        new(LocationConstants.PlortMarket_Fire,     "Plort Market: Fire Plort",     LocationType.PlortMarket, "", "FirePlort"),

        // Starlight Strand (6)
        new(LocationConstants.PlortMarket_Hunter,   "Plort Market: Hunter Plort",   LocationType.PlortMarket, "", "HunterPlort"),
        new(LocationConstants.PlortMarket_Honey,    "Plort Market: Honey Plort",    LocationType.PlortMarket, "", "HoneyPlort"),
        new(LocationConstants.PlortMarket_Ringtail, "Plort Market: Ringtail Plort", LocationType.PlortMarket, "", "RingtailPlort"),
        new(LocationConstants.PlortMarket_Angler,   "Plort Market: Angler Plort",   LocationType.PlortMarket, "", "AnglerPlort"),
        new(LocationConstants.PlortMarket_Flutter,  "Plort Market: Flutter Plort",  LocationType.PlortMarket, "", "FlutterPlort"),
        new(LocationConstants.PlortMarket_Puddle,   "Plort Market: Puddle Plort",   LocationType.PlortMarket, "", "PuddlePlort"),

        // Powderfall Bluffs (1)
        new(LocationConstants.PlortMarket_Saber,    "Plort Market: Saber Plort",    LocationType.PlortMarket, "", "SaberPlort"),

        // Grey Labyrinth (5)
        new(LocationConstants.PlortMarket_Shadow,   "Plort Market: Shadow Plort",   LocationType.PlortMarket, "", "ShadowPlort"),
        new(LocationConstants.PlortMarket_Sloomber, "Plort Market: Sloomber Plort", LocationType.PlortMarket, "", "SloomberPlort"),
        new(LocationConstants.PlortMarket_Twin,     "Plort Market: Twin Plort",     LocationType.PlortMarket, "", "TwinPlort"),
        new(LocationConstants.PlortMarket_Hyper,    "Plort Market: Hyper Plort",    LocationType.PlortMarket, "", "HyperPlort"),
        new(LocationConstants.PlortMarket_Stable,   "Plort Market: Prisma Plort",   LocationType.PlortMarket, "", "StablePlort"),

        // =================================================================
        // CONSERVATORY EXPANSIONS: 819875–819879 — GameObjectName = AccessDoor._id
        // =================================================================
        new(LocationConstants.ConservatoryExpansion_Gully,     "Conservatory Expansion: The Gully",     LocationType.ConservatoryExpansion, "zoneConservatory", "door1733849867"), // zoneConservatory_Arboretum
        new(LocationConstants.ConservatoryExpansion_Tidepools, "Conservatory Expansion: The Tidepools", LocationType.ConservatoryExpansion, "zoneConservatory", "door0129604684"), // zoneConservatory_Pools
        new(LocationConstants.ConservatoryExpansion_Archway,   "Conservatory Expansion: The Archway",   LocationType.ConservatoryExpansion, "zoneConservatory", "door0749608168"), // zoneConservatory_Garden
        new(LocationConstants.ConservatoryExpansion_Den,       "Conservatory Expansion: The Den",       LocationType.ConservatoryExpansion, "zoneConservatory", "door0010140679"), // zoneConservatory_Den
        new(LocationConstants.ConservatoryExpansion_Digsite,   "Conservatory Expansion: The Digsite",   LocationType.ConservatoryExpansion, "zoneConservatory", "door1356553442"), // zoneConservatory_Digsite

        // =================================================================
        // REGION GATE SWITCHES: 819843–819845 (locations/bundled mode) — scouting and GetById
        // only. Excluded from _byGameObjectName: PB shares its posKey with "Plort Door - Ember Valley 4".
        // =================================================================
        new(LocationConstants.RegionGate_EmberValley,      "Region Gate - Ember Valley",      LocationType.RegionGate, "zoneFields",       "ruinSwitch"),
        new(LocationConstants.RegionGate_StarlightStrand,  "Region Gate - Starlight Strand",  LocationType.RegionGate, "zoneFields",       "ruinSwitch (2)"),
        new(LocationConstants.RegionGate_PowderfallBluffs, "Region Gate - Powderfall Bluffs", LocationType.RegionGate, "zoneGorge_Area3",  "zoneGorge_Area3_-645_34_681"),

        // =================================================================
        // POLESTAR PROVISIONS SHOP: 819926-820074 + 820081-820096 (165, randomize_shop)
        // 819926-820009 always stocked; 820010-820074 appear after visiting their zone
        // (docs/shop-location-logic.md). GameObjectName = AssetGuid; EntryName = asset name.
        // In-game category order, from docs/dumps/1.2/shop.txt.
        // =================================================================
        new(LocationConstants.PolestarShop_PinkAnemoneCluster, "Polestar Provisions: Pink Anemone Cluster", LocationType.PolestarShop, "", "007be6eaa1e0cdf46824dd2344cfee3a", "PinkAnemoneCluster"),  // 20nb
        new(LocationConstants.PolestarShop_Seashells, "Polestar Provisions: Seashells", LocationType.PolestarShop, "", "2f6abf164c092244999fd36fc11001de", "Seashells"),  // 20nb
        new(LocationConstants.PolestarShop_Seaweed, "Polestar Provisions: Seaweed", LocationType.PolestarShop, "", "35635f8c62a094942a745c9e5d121fea", "Seaweed"),  // 20nb
        new(LocationConstants.PolestarShop_SeashellCollection, "Polestar Provisions: Seashell Collection", LocationType.PolestarShop, "", "5a59f82a0e401654688b26f381d0d7c2", "SeashellCollection"),  // 20nb
        new(LocationConstants.PolestarShop_PinkAnemone, "Polestar Provisions: Pink Anemone", LocationType.PolestarShop, "", "90d5c49982f83c242a8afcd139b2cbad", "PinkAnemone"),  // 20nb
        new(LocationConstants.PolestarShop_CurlySeaweed, "Polestar Provisions: Curly Seaweed", LocationType.PolestarShop, "", "c0da3f3290101ad43a624e1caa36ae1e", "CurlySeaweed"),  // 20nb
        new(LocationConstants.PolestarShop_BlueAnemone, "Polestar Provisions: Blue Anemone", LocationType.PolestarShop, "", "c16eda45370c5fb4c8f35c5797446010", "BlueAnemone"),  // 20nb
        new(LocationConstants.PolestarShop_YellowReefBush, "Polestar Provisions: Yellow Reef Bush", LocationType.PolestarShop, "", "ea5617aaa11591740b19952835c9e15d", "YellowReefBush"),  // 20nb
        new(LocationConstants.PolestarShop_SeaGrass, "Polestar Provisions: Sea Grass", LocationType.PolestarShop, "", "f2e2b6edfa24ede47aa16eba45b4ddd1", "SeaGrass"),  // 20nb
        new(LocationConstants.PolestarShop_BlueReefBush, "Polestar Provisions: Blue Reef Bush", LocationType.PolestarShop, "", "0b84a211c9a798843a1748a22152df8c", "BlueReefBush"),  // 40nb
        new(LocationConstants.PolestarShop_PinkReefBush, "Polestar Provisions: Pink Reef Bush", LocationType.PolestarShop, "", "1af7ecc47a79e85479e00198711d741b", "PinkReefBush"),  // 40nb
        new(LocationConstants.PolestarShop_PinwheelSmallPinkLemonade, "Polestar Provisions: Small Pink Lemonade Pinwheel", LocationType.PolestarShop, "", "2d7092ae56e7665498986a2c59ccd9e5", "PinwheelSmallPinkLemonade"),  // 40nb
        new(LocationConstants.PolestarShop_PrideFlag, "Polestar Provisions: Pride Flag", LocationType.PolestarShop, "", "34ce6bcd75e13064aaf2b89a4bfb2cd7", "PrideFlag"),  // 40nb
        new(LocationConstants.PolestarShop_TallPinkReefTree, "Polestar Provisions: Tall Pink Reef Tree", LocationType.PolestarShop, "", "36e002b3c496f504d96cdd539edaf50f", "TallPinkReefTree"),  // 40nb
        new(LocationConstants.PolestarShop_BlueSwirlTree, "Polestar Provisions: Blue Swirl Tree", LocationType.PolestarShop, "", "3fb05027da1619d43b53e01432c32d10", "BlueSwirlTree"),  // 40nb
        new(LocationConstants.PolestarShop_PinwheelLargeTeal, "Polestar Provisions: Large Teal Pinwheel", LocationType.PolestarShop, "", "4094a67db675bdd45b63b9dedb3c950f", "PinwheelLargeTeal"),  // 40nb
        new(LocationConstants.PolestarShop_SandyYellowCoral, "Polestar Provisions: Sandy Yellow Coral", LocationType.PolestarShop, "", "40cafbd5bd19cd847bc04abffd649e88", "SandyYellowCoral"),  // 40nb
        new(LocationConstants.PolestarShop_PinkReefTree, "Polestar Provisions: Pink Reef Tree", LocationType.PolestarShop, "", "46f2c4aeec213554581fc0a94c6884fd", "PinkReefTree"),  // 40nb
        new(LocationConstants.PolestarShop_FlagHive, "Polestar Provisions: Hive Resource Flag", LocationType.PolestarShop, "", "6104146d15505e54da62240ecfe88ebd", "FlagHive"),  // 40nb
        new(LocationConstants.PolestarShop_PinwheelSmallTeal, "Polestar Provisions: Small Teal Pinwheel", LocationType.PolestarShop, "", "6e5a61c2a3a14cc4e9fcfabcfba85437", "PinwheelSmallTeal"),  // 40nb
        new(LocationConstants.PolestarShop_FlagMineral, "Polestar Provisions: Mineral Resource Flag", LocationType.PolestarShop, "", "8662dbcce8e24a24eb0c53e845c00a15", "FlagMineral"),  // 40nb
        new(LocationConstants.PolestarShop_ShortPinkFlowerReef, "Polestar Provisions: Short Pink Flower Reef", LocationType.PolestarShop, "", "881cf0d53b628624f97f3ee22a79d61d", "ShortPinkFlowerReef"),  // 40nb
        new(LocationConstants.PolestarShop_PinwheelLargePinkLemonade, "Polestar Provisions: Large Pink Lemonade Pinwheel", LocationType.PolestarShop, "", "8b8ce6c3228b11341995c06c1097989e", "PinwheelLargePinkLemonade"),  // 40nb
        new(LocationConstants.PolestarShop_PinkFlowerReef, "Polestar Provisions: Pink Flower Reef", LocationType.PolestarShop, "", "95625cafeeea30d46b36c4336fc9885e", "PinkFlowerReef"),  // 40nb
        new(LocationConstants.PolestarShop_FlagSpout, "Polestar Provisions: Spout Resource Flag", LocationType.PolestarShop, "", "a39e061449ead6744abb50aeb0812bed", "FlagSpout"),  // 40nb
        new(LocationConstants.PolestarShop_SlimeFlag, "Polestar Provisions: Slime Flag", LocationType.PolestarShop, "", "ddced4470f6092444aafef3c53233af8", "SlimeFlag"),  // 40nb
        new(LocationConstants.PolestarShop_TallPinkFlowerReef, "Polestar Provisions: Tall Pink Flower Reef", LocationType.PolestarShop, "", "f38cb8ec99473304a83372b479da159e", "TallPinkFlowerReef"),  // 40nb
        new(LocationConstants.PolestarShop_PinkReefTreeCluster, "Polestar Provisions: Pink Reef Tree Cluster", LocationType.PolestarShop, "", "f55cb33042cadac4ab291d2025e019cf", "PinkReefTreeCluster"),  // 40nb
        new(LocationConstants.PolestarShop_ScientistChair, "Polestar Provisions: Scientist's Chair", LocationType.PolestarShop, "", "2af4514c6e65ffe4ab559185fdb5a4ec", "ScientistChair"),  // 100nb
        new(LocationConstants.PolestarShop_MusicPillar, "Polestar Provisions: Music Pillar", LocationType.PolestarShop, "", "65215ec386b484f4aac1b61ccdbed5d5", "MusicPillar"),  // 100nb
        new(LocationConstants.PolestarShop_CouchSeat, "Polestar Provisions: Short Comfy Couch", LocationType.PolestarShop, "", "882c213ab61f6564796bb337add10a64", "CouchSeat"),  // 100nb
        new(LocationConstants.PolestarShop_DoubleCouchSeat, "Polestar Provisions: Long Comfy Couch", LocationType.PolestarShop, "", "e4f6b393dddf7404db91f1364056b9e2", "DoubleCouchSeat"),  // 100nb
        new(LocationConstants.PolestarShop_MusicTile, "Polestar Provisions: Music Tile", LocationType.PolestarShop, "", "f86907fe3fd5a8544ab5c2d775a4998b", "MusicTile"),  // 100nb
        new(LocationConstants.PolestarShop_PinkStripedLampMint, "Polestar Provisions: Mint Striped Lamp", LocationType.PolestarShop, "", "0a1fc65d471fc7a4a9b2af2b363eb6e6", "PinkStripedLampMint"),  // 150nb
        new(LocationConstants.PolestarShop_WarpDepotGreen, "Polestar Provisions: Green Warp Depot", LocationType.PolestarShop, "", "192f4344f5c75bc4f8454db2a35563d3", "WarpDepotGreen"),  // 150nb
        new(LocationConstants.PolestarShop_WarpDepotAmber, "Polestar Provisions: Amber Warp Depot", LocationType.PolestarShop, "", "2888c46188773984789b9c99541aa5e5", "WarpDepotAmber"),  // 150nb
        new(LocationConstants.PolestarShop_ReefChair, "Polestar Provisions: Reef Chair", LocationType.PolestarShop, "", "32a30fdecd52ffd4b942ac811aa23df4", "ReefChair"),  // 150nb
        new(LocationConstants.PolestarShop_UmbrellaBeachPinkLemonade, "Polestar Provisions: Pink Lemonade Beach Umbrella", LocationType.PolestarShop, "", "581dea18abd675f4f818c211d2fe5f25", "UmbrellaBeachPinkLemonade"),  // 150nb
        new(LocationConstants.PolestarShop_WarpDepotGold, "Polestar Provisions: Gold Warp Depot", LocationType.PolestarShop, "", "613306f42de27c64e882b6f800e4e408", "WarpDepotGold"),  // 150nb
        new(LocationConstants.PolestarShop_ReefTable, "Polestar Provisions: Reef Table", LocationType.PolestarShop, "", "66832d462da0c284687e994b140d9f1b", "ReefTable"),  // 150nb
        new(LocationConstants.PolestarShop_PinkStripedLampBlue, "Polestar Provisions: Blue Striped Lamp", LocationType.PolestarShop, "", "804d8f81d6667794d9d8d72452301978", "PinkStripedLampBlue"),  // 150nb
        new(LocationConstants.PolestarShop_WarpDepotRed, "Polestar Provisions: Red Warp Depot", LocationType.PolestarShop, "", "c093717d767797546a1e3808d24c362a", "WarpDepotRed"),  // 150nb
        new(LocationConstants.PolestarShop_UmbrellaBeachTeal, "Polestar Provisions: Teal Beach Umbrella", LocationType.PolestarShop, "", "ec4f8f41ad367944c9ee71f091831b56", "UmbrellaBeachTeal"),  // 150nb
        new(LocationConstants.PolestarShop_SlimeStageMonochromatic, "Polestar Provisions: Monochromatic #1 Slime Stage", LocationType.PolestarShop, "", "037ef518bee8ca740b35272a31ffcf5d", "SlimeStageMonochromatic"),  // 250nb
        new(LocationConstants.PolestarShop_SlimeStagePastel, "Polestar Provisions: Pastel #1 Slime Stage", LocationType.PolestarShop, "", "b3ecbf2d7327e2a42ab3e5403e981763", "SlimeStagePastel"),  // 250nb
        new(LocationConstants.PolestarShop_TeacupLargeMint, "Polestar Provisions: Bountiful Mint Teacup", LocationType.PolestarShop, "", "1007a47ca02bd6643ab978836cf43dc6", "TeacupLargeMint"),  // 300nb
        new(LocationConstants.PolestarShop_LargeSimpleBench, "Polestar Provisions: Large Simple Bench", LocationType.PolestarShop, "", "2b00c5e26a1b9004f81caccb00432f51", "LargeSimpleBench"),  // 300nb
        new(LocationConstants.PolestarShop_TeacupLargeBlue, "Polestar Provisions: Bountiful Blue Teacup", LocationType.PolestarShop, "", "364c01f42fa4397459379006ed7326ef", "TeacupLargeBlue"),  // 300nb
        new(LocationConstants.PolestarShop_BumperBlue, "Polestar Provisions: Blue Round Bumper", LocationType.PolestarShop, "", "5575d3075825b5b4380cbd323a6a17ca", "BumperBlue"),  // 300nb
        new(LocationConstants.PolestarShop_TeacupSmallMint, "Polestar Provisions: Dainty Mint Teacup", LocationType.PolestarShop, "", "6db1a227106536146957fa44b175d975", "TeacupSmallMint"),  // 300nb
        new(LocationConstants.PolestarShop_ScientistDesk, "Polestar Provisions: Scientist's Desk", LocationType.PolestarShop, "", "70e289375d61648439616861bc657c60", "ScientistDesk"),  // 300nb
        new(LocationConstants.PolestarShop_FanTarr, "Polestar Provisions: Tarr Fan", LocationType.PolestarShop, "", "970d49f8ff1be714bb8ff79ac84018d7", "FanTarr"),  // 300nb
        new(LocationConstants.PolestarShop_BumperMint, "Polestar Provisions: Mint Round Bumper", LocationType.PolestarShop, "", "9cee065f0c4d32c45977e6ff10e1d5ba", "BumperMint"),  // 300nb
        new(LocationConstants.PolestarShop_SlimeJailStandie, "Polestar Provisions: Slime Jail Standee", LocationType.PolestarShop, "", "c734072472794344f8c06f9d3a097389", "SlimeJailStandie"),  // 300nb
        new(LocationConstants.PolestarShop_FanPink, "Polestar Provisions: Pink Easy Breezy Fan", LocationType.PolestarShop, "", "f2bf4581a38502d4fb4731cbd989b9d3", "FanPink"),  // 300nb
        new(LocationConstants.PolestarShop_TeacupSmallBlue, "Polestar Provisions: Dainty Blue Teacup", LocationType.PolestarShop, "", "f5a24d91706c14946b928b390734bc4f", "TeacupSmallBlue"),  // 300nb
        new(LocationConstants.PolestarShop_LinkedCannonGrey, "Polestar Provisions: Grey Linked Cannon", LocationType.PolestarShop, "", "0ef9cadcf3475f0428ccca96bc51308c", "LinkedCannonGrey"),  // 500nb
        new(LocationConstants.PolestarShop_LinkedCannon, "Polestar Provisions: Blue Linked Cannon", LocationType.PolestarShop, "", "14e6142a2a5ec5649b80084c16fe2492", "LinkedCannon"),  // 500nb
        new(LocationConstants.PolestarShop_LavaLampGreen, "Polestar Provisions: Green Lava Lamp", LocationType.PolestarShop, "", "28020f3f5b796564c99893ab728c8000", "LavaLampGreen"),  // 500nb
        new(LocationConstants.PolestarShop_BoomboxPink, "Polestar Provisions: Pink Boombox", LocationType.PolestarShop, "", "33762c55bc00e9b47ba270a1cdade01d", "BoomboxPink"),  // 500nb
        new(LocationConstants.PolestarShop_SeesawMint, "Polestar Provisions: Mint Seesaw", LocationType.PolestarShop, "", "56162c9e62a2a9d4f96855b803bae1bb", "SeesawMint"),  // 500nb
        new(LocationConstants.PolestarShop_SwingMint, "Polestar Provisions: Mint Swing", LocationType.PolestarShop, "", "565e6f13c4d313640bc6b06811ecf934", "SwingMint"),  // 500nb
        new(LocationConstants.PolestarShop_SwingBlue, "Polestar Provisions: Blue Swing", LocationType.PolestarShop, "", "67465f42a55bed64b9d31321a74dc890", "SwingBlue"),  // 500nb
        new(LocationConstants.PolestarShop_LavaLampRed, "Polestar Provisions: Red Lava Lamp", LocationType.PolestarShop, "", "7a1766e1728db4e489be1874e64ffe29", "LavaLampRed"),  // 500nb
        new(LocationConstants.PolestarShop_CannonBlue, "Polestar Provisions: Blue Stunt Cannon", LocationType.PolestarShop, "", "7ac32dfa17e5ac444b12958e084e22cc", "CannonBlue"),  // 500nb
        new(LocationConstants.PolestarShop_SeesawBlue, "Polestar Provisions: Blue Seesaw", LocationType.PolestarShop, "", "8d93414dd24b9ae4982bf4dab16f8a03", "SeesawBlue"),  // 500nb
        new(LocationConstants.PolestarShop_LinkedCannonPink, "Polestar Provisions: Pink Linked Cannon", LocationType.PolestarShop, "", "a3aaa45a3b693e74584df4e671be4f3a", "LinkedCannonPink"),  // 500nb
        new(LocationConstants.PolestarShop_CannonMint, "Polestar Provisions: Mint Stunt Cannon", LocationType.PolestarShop, "", "b45c60fbcf0ef534ba90a36eb19a0e99", "CannonMint"),  // 500nb
        new(LocationConstants.PolestarShop_LavaLampBlue, "Polestar Provisions: Blue Lava Lamp", LocationType.PolestarShop, "", "cb62bbb8302756646bc6f564ff0d9925", "LavaLampBlue"),  // 500nb
        new(LocationConstants.PolestarShop_LinkedCannonRed, "Polestar Provisions: Red Linked Cannon", LocationType.PolestarShop, "", "cc8a7da2d05add64cb4471468953b2fa", "LinkedCannonRed"),  // 500nb
        new(LocationConstants.PolestarShop_LavaLampGold, "Polestar Provisions: Gold Lava Lamp", LocationType.PolestarShop, "", "cf82bd9021b34264381b388b44c0d873", "LavaLampGold"),  // 500nb
        new(LocationConstants.PolestarShop_Seesaw, "Polestar Provisions: Seesaw", LocationType.PolestarShop, "", "e62952fa2c73cf54992415ce92ec1ece", "Seesaw"),  // 500nb
        new(LocationConstants.PolestarShop_LinkedCannonGreen, "Polestar Provisions: Green Linked Cannon", LocationType.PolestarShop, "", "f261ac424d04f784d857bcfd3cd83f23", "LinkedCannonGreen"),  // 500nb
        new(LocationConstants.PolestarShop_BoomboxGrey, "Polestar Provisions: Grey Boombox", LocationType.PolestarShop, "", "ffa627108e235e2409b0c3290e53dcd3", "BoomboxGrey"),  // 500nb
        new(LocationConstants.PolestarShop_SlimeballGoal, "Polestar Provisions: Slimeball Goal", LocationType.PolestarShop, "", "2e08c84745bd4b1439f021ccda4b9c2e", "SlimeballGoal"),  // 2500nb
        new(LocationConstants.PolestarShop_ShipInABottle, "Polestar Provisions: Ship in a Bottle", LocationType.PolestarShop, "", "8f71ee5fbd9d47a408666d6ccdddfd8e", "ShipInABottle"),  // 3000nb
        new(LocationConstants.PolestarShop_CarouselMint, "Polestar Provisions: Mint Carousel", LocationType.PolestarShop, "", "1b1f4298de69a6e44927ec2e1529ea1d", "CarouselMint"),  // 3500nb
        new(LocationConstants.PolestarShop_CarouselBlue, "Polestar Provisions: Blue Carousel", LocationType.PolestarShop, "", "423e82db376a02e46a46a6f6d4010b2a", "CarouselBlue"),  // 3500nb
        new(LocationConstants.PolestarShop_FerrisWheelMint, "Polestar Provisions: Mint Ferris Wheel", LocationType.PolestarShop, "", "95c70eb4a285aa543b46ddcd318dabf4", "FerrisWheelMint"),  // 3500nb
        new(LocationConstants.PolestarShop_FerrisWheelBlue, "Polestar Provisions: Blue Ferris Wheel", LocationType.PolestarShop, "", "e582694e62a80f14987be5d13ad0dd7a", "FerrisWheelBlue"),  // 3500nb
        new(LocationConstants.PolestarShop_LaZeeDistributor, "Polestar Provisions: Distributor", LocationType.PolestarShop, "", "5b4ac9e5158b89849814ab8e9f095be2", "LaZeeDistributor"),  // 4000nb
        new(LocationConstants.PolestarShop_DreamLantern, "Polestar Provisions: Dream Lantern", LocationType.PolestarShop, "", "363b57fea0c6eba458387ba847f2ead5", "DreamLantern"),  // 5000nb
        new(LocationConstants.PolestarShop_GoldenYolkyStatue, "Polestar Provisions: Golden Yolky Statue", LocationType.PolestarShop, "", "f5de8886c775d454baafa036b5e0790d", "GoldenYolkyStatue"),  // 10000nb
        new(LocationConstants.PolestarShop_WarpDepotBerry, "Polestar Provisions: Berry Warp Depot", LocationType.PolestarShop, "", "44e1d1c30e0654747bf8636bc6bd4194", "WarpDepotBerry"),  // 150nb

        // --- Requires visited Ember Valley → region EmberValley ---
        new(LocationConstants.PolestarShop_BeachBlanketStriped, "Polestar Provisions: Striped Beach Blanket", LocationType.PolestarShop, "", "6493f2c93efb8744280bb61c82006bad", "BeachBlanketStriped"),  // 80nb
        new(LocationConstants.PolestarShop_UmbrellaCherryBlossom, "Polestar Provisions: Sakura Umbrella", LocationType.PolestarShop, "", "300f5442285fce84282bed1d11f35b21", "UmbrellaCherryBlossom"),  // 150nb
        new(LocationConstants.PolestarShop_trellisSmall, "Polestar Provisions: Small Trellis", LocationType.PolestarShop, "", "aa327acf1b1d9e040b69d8c014b16c0b", "trellisSmall"),  // 80nb
        new(LocationConstants.PolestarShop_EmeraldVineTrellisLarge, "Polestar Provisions: Wide Emerald Trellis", LocationType.PolestarShop, "", "6d42a5af6494bf14798c000be71c95e8", "EmeraldVineTrellisLarge"),  // 150nb
        new(LocationConstants.PolestarShop_TarrStandie, "Polestar Provisions: Tarr Standee", LocationType.PolestarShop, "", "8917f059e6d20ec4bb8557ec03498161", "TarrStandie"),  // 300nb
        new(LocationConstants.PolestarShop_UmbrellaSunflower, "Polestar Provisions: Sunflower Umbrella", LocationType.PolestarShop, "", "632f29c2d6c09644896aee526a93bbd9", "UmbrellaSunflower"),  // 150nb
        new(LocationConstants.PolestarShop_UmbrellaMoonflower, "Polestar Provisions: Moonflower Umbrella", LocationType.PolestarShop, "", "5c93cb94f1a3f1643919daff7d9e2d87", "UmbrellaMoonflower"),  // 150nb
        new(LocationConstants.PolestarShop_UmbrellaSunflowerPeach, "Polestar Provisions: Peach Sunflower Umbrella", LocationType.PolestarShop, "", "f13a4dd259d7cf847bf7ced40f44bb0b", "UmbrellaSunflowerPeach"),  // 150nb
        new(LocationConstants.PolestarShop_AcceleratorGold, "Polestar Provisions: Gold Accelerator", LocationType.PolestarShop, "", "424e93686557a0846af66c10cc2ff4b0", "AcceleratorGold"),  // 50nb
        new(LocationConstants.PolestarShop_AcceleratorGreen, "Polestar Provisions: Green Accelerator", LocationType.PolestarShop, "", "6e04645e3cb40ff46b070caff0270132", "AcceleratorGreen"),  // 50nb
        new(LocationConstants.PolestarShop_AcceleratorGrey, "Polestar Provisions: Grey Accelerator", LocationType.PolestarShop, "", "746a66c26b170134e85b7bab55687d7b", "AcceleratorGrey"),  // 50nb
        new(LocationConstants.PolestarShop_AcceleratorPink, "Polestar Provisions: Pink Accelerator", LocationType.PolestarShop, "", "10ab4cca9cf7b94419e9aecdead7e6eb", "AcceleratorPink"),  // 50nb
        new(LocationConstants.PolestarShop_AcceleratorPurple, "Polestar Provisions: Purple Accelerator", LocationType.PolestarShop, "", "dae9fb8bf027efc40b0507b273e02bd6", "AcceleratorPurple"),  // 50nb
        new(LocationConstants.PolestarShop_AcceleratorRed, "Polestar Provisions: Red Accelerator", LocationType.PolestarShop, "", "5d80e466ed17862478826fbfececa2fd", "AcceleratorRed"),  // 50nb

        // --- Requires visited Starlight Strand → region StarlightStrand ---
        new(LocationConstants.PolestarShop_SmallSandcastle, "Polestar Provisions: Small Sandcastle", LocationType.PolestarShop, "", "ecde008e19a76a04e8ac3417e34503a5", "SmallSandcastle"),  // 300nb
        new(LocationConstants.PolestarShop_LargeSandcastle, "Polestar Provisions: Large Sandcastle", LocationType.PolestarShop, "", "7d92ba926a5547944894c860f9bc5c17", "LargeSandcastle"),  // 300nb
        new(LocationConstants.PolestarShop_ClamThrone, "Polestar Provisions: Clam Throne", LocationType.PolestarShop, "", "b403754831d88f74e87fa1f3f4871032", "ClamThrone"),  // 300nb
        new(LocationConstants.PolestarShop_BeachBlanketWaves, "Polestar Provisions: Wavey Beach Blanket", LocationType.PolestarShop, "", "a922eaf69d10cdd449ae14b9e1208e07", "BeachBlanketWaves"),  // 80nb
        new(LocationConstants.PolestarShop_Net, "Polestar Provisions: Medium Net", LocationType.PolestarShop, "", "faafd1b0ce79398408420861e9221bd9", "Net"),  // 300nb
        new(LocationConstants.PolestarShop_NetPost, "Polestar Provisions: Small Net", LocationType.PolestarShop, "", "75e2ea89876e7944eae3eb6478eef78c", "NetPost"),  // 200nb
        new(LocationConstants.PolestarShop_NetTall, "Polestar Provisions: Large Net", LocationType.PolestarShop, "", "c1cf6c1832f68b749badba105c212fb5", "NetTall"),  // 500nb

        // --- Requires visited Powderfall Bluffs → region PowderfallBluffs ---
        new(LocationConstants.PolestarShop_SnowmanStandie, "Polestar Provisions: Snowman Standee", LocationType.PolestarShop, "", "568b60421d741a546958878ced2d1658", "SnowmanStandie"),  // 300nb

        // --- Requires visited any Grey Labyrinth zone → region GreyLabyrinth ---
        new(LocationConstants.PolestarShop_AncientRoundPillar, "Polestar Provisions: Ancient Round Pillar", LocationType.PolestarShop, "", "efe79f4e9a3e3114abc4659524a1420d", "AncientRoundPillar"),  // 80nb
        new(LocationConstants.PolestarShop_ExcavationLights, "Polestar Provisions: Excavation Lights", LocationType.PolestarShop, "", "d10fa78deb1756f4c9d41114cc5e8f4d", "ExcavationLights"),  // 80nb
        new(LocationConstants.PolestarShop_AncientArchedWall, "Polestar Provisions: Ancient Arched Wall", LocationType.PolestarShop, "", "1594d88b7e86b0640bc47ddd06929356", "AncientArchedWall"),  // 80nb
        new(LocationConstants.PolestarShop_GoldSlimeFloorPanel, "Polestar Provisions: Gold Slime Floor Panel", LocationType.PolestarShop, "", "a7ae5454dab81ab4c93a3460c2f4889f", "GoldSlimeFloorPanel"),  // 500nb
        new(LocationConstants.PolestarShop_ShadowSureShotComponent, "Polestar Provisions: Shadow Sureshot Module", LocationType.PolestarShop, "", "af8d1fe5fa05ff143a0af27e74ad8438", "ShadowSureShotComponent"),  // 5000nb
        new(LocationConstants.PolestarShop_WoodenFence, "Polestar Provisions: Wooden Fence", LocationType.PolestarShop, "", "684056d0f15a6c94f86d96217540db71", "WoodenFence"),  // 100nb
        new(LocationConstants.PolestarShop_StraightStoneFence, "Polestar Provisions: Straight Stone Fence", LocationType.PolestarShop, "", "7563a5fd89d35f948baa6d7ae6339833", "StraightStoneFence"),  // 160nb
        new(LocationConstants.PolestarShop_CurvedStoneFence, "Polestar Provisions: Curved Stone Fence", LocationType.PolestarShop, "", "0b500f09404502744a9187745f2b4ddb", "CurvedStoneFence"),  // 160nb
        new(LocationConstants.PolestarShop_TwistyOvergrownTree, "Polestar Provisions: Giant Stalks", LocationType.PolestarShop, "", "2dbf5724259cf7444bd9f0a3f36a33fe", "TwistyOvergrownTree"),  // 160nb
        new(LocationConstants.PolestarShop_OvergrownLilypad, "Polestar Provisions: Overgrown Lilypad", LocationType.PolestarShop, "", "329d1fc3b908b0148b231b8a97b22a23", "OvergrownLilypad"),  // 160nb
        new(LocationConstants.PolestarShop_BlueSwampFlower, "Polestar Provisions: Azure Water Flower", LocationType.PolestarShop, "", "650f45cc59f4beb4fa13426ebc088106", "BlueSwampFlower"),  // 160nb
        new(LocationConstants.PolestarShop_SlimeStageFloral, "Polestar Provisions: Pink Floral Slime Stage", LocationType.PolestarShop, "", "892efe2143f473d4d9c0739d07c70d00", "SlimeStageFloral"),  // 750nb
        new(LocationConstants.PolestarShop_FlowerSlimeTree, "Polestar Provisions: Blue Floral Slime Tree", LocationType.PolestarShop, "", "904f25e4e6b57cf4e8381fd4ad9ff9fc", "FlowerSlimeTree"),  // 800nb
        new(LocationConstants.PolestarShop_FlowerPillowSmall, "Polestar Provisions: Small Pink Flower Pillow", LocationType.PolestarShop, "", "aead1e021f51bac4189e01a73c647040", "FlowerPillowSmall"),  // 150nb
        new(LocationConstants.PolestarShop_FlowerPillowLarge, "Polestar Provisions: Large Blue Flower Pillow", LocationType.PolestarShop, "", "4cfb1db894581534a873890a8ae12c16", "FlowerPillowLarge"),  // 200nb
        new(LocationConstants.PolestarShop_FlowerLamp, "Polestar Provisions: Blue Flower Lamp", LocationType.PolestarShop, "", "07744a8b90a3c404b9a70b567bf5477b", "FlowerLamp"),  // 800nb
        new(LocationConstants.PolestarShop_LinkedCannonGold, "Polestar Provisions: Gold Linked Cannon", LocationType.PolestarShop, "", "cc0f0d81d2178ff45baef3a79d646382", "LinkedCannonGold"),  // 500nb
        new(LocationConstants.PolestarShop_LinkedCannonViolet, "Polestar Provisions: Violet Linked Cannon", LocationType.PolestarShop, "", "c86ed8d23cc7aba4d82dba3651691d53", "LinkedCannonViolet"),  // 500nb
        new(LocationConstants.PolestarShop_GordoSnareMaster, "Polestar Provisions: Master Gordo Snare", LocationType.PolestarShop, "", "a0ef3480839951e48943a616deb34356", "GordoSnareMaster"),  // 1200nb
        new(LocationConstants.PolestarShop_FlowerLampOrange, "Polestar Provisions: Orange Flower Lamp", LocationType.PolestarShop, "", "7ab315037583f764c9e60a6d3866a1d1", "FlowerLampOrange"),  // 800nb
        new(LocationConstants.PolestarShop_FlowerLampPink, "Polestar Provisions: Pink Flower Lamp", LocationType.PolestarShop, "", "f956c736893fcd447b9e5d665bfc3af8", "FlowerLampPink"),  // 800nb
        new(LocationConstants.PolestarShop_FlowerLampPurple, "Polestar Provisions: Purple Flower Lamp", LocationType.PolestarShop, "", "ad7b4dda010b4ba4fa847b6565c3ec40", "FlowerLampPurple"),  // 800nb
        new(LocationConstants.PolestarShop_FlowerPillowLargeCoral, "Polestar Provisions: Large Coral Flower Pillow", LocationType.PolestarShop, "", "ea1a8752468e3b544a8bd7a5b87b33f9", "FlowerPillowLargeCoral"),  // 200nb
        new(LocationConstants.PolestarShop_FlowerPillowLargePurple, "Polestar Provisions: Large Purple Flower Pillow", LocationType.PolestarShop, "", "e1ee58917d7d0b645859375f6fea0ac6", "FlowerPillowLargePurple"),  // 200nb
        new(LocationConstants.PolestarShop_FlowerPillowLargeYellow, "Polestar Provisions: Large Yellow Flower Pillow", LocationType.PolestarShop, "", "9b79cd1a1b53c8d479915f9209bfe653", "FlowerPillowLargeYellow"),  // 200nb
        new(LocationConstants.PolestarShop_FlowerPillowSmallBlue, "Polestar Provisions: Small Blue Flower Pillow", LocationType.PolestarShop, "", "2330917b630f468479a222ba199072af", "FlowerPillowSmallBlue"),  // 150nb
        new(LocationConstants.PolestarShop_FlowerPillowSmallPurple, "Polestar Provisions: Small Purple Flower Pillow", LocationType.PolestarShop, "", "e42f15a21a4f5194c8cb1f0d76007077", "FlowerPillowSmallPurple"),  // 150nb
        new(LocationConstants.PolestarShop_FlowerPillowSmallYellow, "Polestar Provisions: Small Yellow Flower Pillow", LocationType.PolestarShop, "", "eb46350230a99614088da8e4d1bd6a58", "FlowerPillowSmallYellow"),  // 150nb
        new(LocationConstants.PolestarShop_FlowerSlimeTreeCoral, "Polestar Provisions: Coral Floral Slime Tree", LocationType.PolestarShop, "", "5f5eeed9e36546e4ca7ef57f99385bd7", "FlowerSlimeTreeCoral"),  // 800nb
        new(LocationConstants.PolestarShop_FlowerSlimeTreePurple, "Polestar Provisions: Purple Floral Slime Tree", LocationType.PolestarShop, "", "472ba983c6ede8e4687c03745d53efcd", "FlowerSlimeTreePurple"),  // 800nb
        new(LocationConstants.PolestarShop_FlowerSlimeTreeYellow, "Polestar Provisions: Yellow Floral Slime Tree", LocationType.PolestarShop, "", "2e442bd596803dd4c9d6c539cec0fa04", "FlowerSlimeTreeYellow"),  // 800nb
        new(LocationConstants.PolestarShop_SlimeStageFloralBlue, "Polestar Provisions: Blue Floral Slime Stage", LocationType.PolestarShop, "", "6acdca2f391bc9c43892b943045f6cd0", "SlimeStageFloralBlue"),  // 750nb
        new(LocationConstants.PolestarShop_SlimeStageFloralPurple, "Polestar Provisions: Purple Floral Slime Stage", LocationType.PolestarShop, "", "0c315d04d970fef4da8ecbea3a41f478", "SlimeStageFloralPurple"),  // 750nb
        new(LocationConstants.PolestarShop_SlimeStageFloralYellow, "Polestar Provisions: Yellow Floral Slime Stage", LocationType.PolestarShop, "", "cc8f0bc4756c42541897d1e6c30a64d4", "SlimeStageFloralYellow"),  // 750nb
        new(LocationConstants.PolestarShop_IndigoCypress, "Polestar Provisions: Indigo Cypress", LocationType.PolestarShop, "", "ef815d15935fbaa4bbc8768c4847a3a7", "IndigoCypress"),  // 40nb
        new(LocationConstants.PolestarShop_IndigoCypressCluster, "Polestar Provisions: Indigo Cypress Cluster", LocationType.PolestarShop, "", "ffc0a16a820f10e41a86b51712efb4a3", "IndigoCypressCluster"),  // 50nb
        new(LocationConstants.PolestarShop_IndigoFlowers, "Polestar Provisions: Indigo Flowers", LocationType.PolestarShop, "", "bfaf8912aee5eb84d8deed4d7da8d5d9", "IndigoFlowers"),  // 25nb
        new(LocationConstants.PolestarShop_IndigoGrass, "Polestar Provisions: Indigo Grass", LocationType.PolestarShop, "", "9d6e63671f5a844429c1651997bfe345", "IndigoGrass"),  // 25nb
        new(LocationConstants.PolestarShop_IndigoShrubs, "Polestar Provisions: Indigo Shrubs", LocationType.PolestarShop, "", "a268b832833f7b14d9731835e9dae00a", "IndigoShrubs"),  // 40nb
        new(LocationConstants.PolestarShop_LabyrinthStandingLamp, "Polestar Provisions: Labyrinth Standing Lamp", LocationType.PolestarShop, "", "f521adf6488957b45b9e1aead5624881", "LabyrinthStandingLamp"),  // 150nb
        new(LocationConstants.PolestarShop_LabyrinthWallLamp, "Polestar Provisions: Labyrinth Wall Lamp", LocationType.PolestarShop, "", "2d22058532d2adb4fb956399a7aac726", "LabyrinthWallLamp"),  // 150nb
        new(LocationConstants.PolestarShop_TallIndigoCypress, "Polestar Provisions: Tall Indigo Cypress", LocationType.PolestarShop, "", "6497fe4cc7110324cbcacf0c2858559c", "TallIndigoCypress"),  // 40nb
        new(LocationConstants.PolestarShop_LavaLampGrey, "Polestar Provisions: Shadow Lava Lamp", LocationType.PolestarShop, "", "0e4bb9bdf192b0945abf54de809608b9", "LavaLampGrey"),  // 500nb

        // Vac palettes (1.3). Rewards route through Acquire_SpawnOrStore like any other, so
        // AcquisitionSuppressPatch covers them.
        new(LocationConstants.PolestarShop_VacPalette_Blue, "Polestar Provisions: Blue Vac Style", LocationType.PolestarShop, "", "555ed98a3ef2cf341926bbd7828460a4", "VacPalette_Blue"),  // 100nb
        new(LocationConstants.PolestarShop_VacPalette_Purple, "Polestar Provisions: Purple Vac Style", LocationType.PolestarShop, "", "ced4508c5c195f74e8ff3e49471e6b81", "VacPalette_Purple"),  // 150nb
        new(LocationConstants.PolestarShop_VacPalette_Green, "Polestar Provisions: Green Vac Style", LocationType.PolestarShop, "", "9eec905352f0ab84cbc1ad308508c175", "VacPalette_Green"),  // 200nb
        new(LocationConstants.PolestarShop_VacPalette_Red, "Polestar Provisions: Red Vac Style", LocationType.PolestarShop, "", "4d66c52691c02fb4ba5755f2c041b186", "VacPalette_Red"),  // 250nb
        new(LocationConstants.PolestarShop_VacPalette_Pink, "Polestar Provisions: Pink Vac Style", LocationType.PolestarShop, "", "b7ba7640dfca67d4a964e58844b8b9e1", "VacPalette_Pink"),  // 300nb
        new(LocationConstants.PolestarShop_VacPalette_Angelic, "Polestar Provisions: Angelic Vac Style", LocationType.PolestarShop, "", "a650a53a2984f6d4983870ccb6f95239", "VacPalette_Angelic"),  // 350nb
        new(LocationConstants.PolestarShop_VacPalette_Tidepools, "Polestar Provisions: Tidepools Vac Style", LocationType.PolestarShop, "", "43bdb823e4850ff45aecc85501ddc09d", "VacPalette_Tidepools"),  // 1500nb
        new(LocationConstants.PolestarShop_VacPalette_Magma, "Polestar Provisions: Magma Vac Style", LocationType.PolestarShop, "", "7c4a4d1f1af22aa459cdffacc7160042", "VacPalette_Magma"),  // 1500nb
        new(LocationConstants.PolestarShop_VacPalette_StarlightStrand, "Polestar Provisions: Starlight Strand Vac Style", LocationType.PolestarShop, "", "91d93b8061f604c47923eb6cecbb2495", "VacPalette_StarlightStrand"),  // 1500nb
        new(LocationConstants.PolestarShop_VacPalette_Gray, "Polestar Provisions: Gray Vac Style", LocationType.PolestarShop, "", "ec8010e7bda2a294ea16d2fd1ac38a9f", "VacPalette_Gray"),  // 500nb
        new(LocationConstants.PolestarShop_VacPalette_PowderfallBluffs, "Polestar Provisions: Powderfall Bluffs Vac Style", LocationType.PolestarShop, "", "80be4443999475249be998a4e504f8d4", "VacPalette_PowderfallBluffs"),  // 2000nb
        new(LocationConstants.PolestarShop_VacPalette_Peach, "Polestar Provisions: Peach Vac Style", LocationType.PolestarShop, "", "313294ab4ff023e4fb96cbff42f7b828", "VacPalette_Peach"),  // 800nb
        new(LocationConstants.PolestarShop_VacPalette_HotRod, "Polestar Provisions: Hotrod Vac Style", LocationType.PolestarShop, "", "b7d0aa090abec2249b1d291445f72995", "VacPalette_HotRod"),  // 1000nb
        new(LocationConstants.PolestarShop_VacPalette_Punk, "Polestar Provisions: Punk Vac Style", LocationType.PolestarShop, "", "33158edebaa3e90498e12dcb3f87ecc3", "VacPalette_Punk"),  // 1000nb
        new(LocationConstants.PolestarShop_VacPalette_LilacDaze, "Polestar Provisions: Lilac Daze Vac Style", LocationType.PolestarShop, "", "e45502f7cd655854f9a15e1dcb74581e", "VacPalette_LilacDaze"),  // 1000nb
        new(LocationConstants.PolestarShop_VacPalette_Dreamland, "Polestar Provisions: Dreamland Vac Style", LocationType.PolestarShop, "", "223b2eb72a61dd64a8db8e95e95a44b7", "VacPalette_Dreamland"),  // 2000nb

        // -------------------------------------------------------------------------
        // HARMONIZER BELLS: 820097-820101 (randomize_harmonizers)
        // Key = world-switch ID of each labySwitchBell, from "Dump World Switches" (2026-10-31).
        // EntryName = the ID of the Harmonizer item that rings it.
        // -------------------------------------------------------------------------
        new(LocationConstants.Harmonizer_Waterworks, "Ring Harmonizer - Waterworks",  LocationType.Harmonizer, "zoneLabStrandEntrance",              "switch1844039672", "819565"),
        new(LocationConstants.Harmonizer_LavaDepths, "Ring Harmonizer - Lava Depths", LocationType.Harmonizer, "zoneLabValleyEntrance_B",            "switch0920266440", "819566"),
        new(LocationConstants.Harmonizer_Dreamland,  "Ring Harmonizer - Dreamland",   LocationType.Harmonizer, "zoneLabyrinthDreamland_C",           "switch1871767908", "819567"),
        new(LocationConstants.Harmonizer_Terrarium,  "Ring Harmonizer - Terrarium",   LocationType.Harmonizer, "zoneLabyrinthTerrarium_FoyerGazebo", "switch1347880955", "819568"),
        new(LocationConstants.Harmonizer_CorePath,   "Ring Harmonizer - Core Path",   LocationType.Harmonizer, "zoneLabyrinthCorePath",              "switch0520631811", "819569"),

        // -------------------------------------------------------------------------
        // GIGI'S KIOSK: 820102. Key = the Nullifier reward's EndGameCostRewardEntry.UniqueId
        // (HighTierEndGameRewards entry 0, 20 Stable Plorts — kiosk dump, 2026-10-31).
        // -------------------------------------------------------------------------
        new(LocationConstants.Kiosk_Nullifier, "Gigi's Kiosk: Nullifier", LocationType.KioskReward, "zoneLabyrinthCoreBase", "b480587c8ecd493ebc16e58a42772906", "Harmonizer"),
    };

    // -------------------------------------------------------------------------
    // Lookup dictionaries
    // -------------------------------------------------------------------------

    /// <summary>
    /// Keyed by <c>GameObjectName</c>, for world-object types. Asset-keyed types, conversations
    /// and the region gates are excluded.
    /// </summary>
    private static readonly Dictionary<string, LocationInfo> _byGameObjectName
        = All.Where(l => l.Type != LocationType.ResearchDrone
                      && l.Type != LocationType.ResearchDroneArchive
                      && l.Type != LocationType.SlimepediaSlimeEntry
                      && l.Type != LocationType.SlimepediaResourceEntry
                      && l.Type != LocationType.SlimepediaRadiantEntry   // keyed by EntryName, GameObjectName is ""
                      && l.Type != LocationType.FabricatorCraft
                      && l.Type != LocationType.PlortMarket               // keyed by GameObjectName via _byPlortName
                      && l.Type != LocationType.PolestarShop              // keyed by GameObjectName via _byShopAssetGuid
                      && l.Type != LocationType.ConversationConditional
                      && l.Type != LocationType.ConversationKeyGift
                      && l.Type != LocationType.ConversationDecoGift
                      && l.Type != LocationType.ConversationNonGift
                      && l.Type != LocationType.RegionGate               // detected via RegionTable/PlortDoorPoller; PB posKey duplicates PlortDoor_EmberValley_4
                      && l.Type != LocationType.Harmonizer               // keyed by switch ID via _byHarmonizerSwitchId
                      && l.Type != LocationType.KioskReward)             // keyed by reward ID via _byKioskRewardId
             .ToDictionary(l => l.GameObjectName);

    /// <summary>Keyed by plort <c>IdentifiableType.name</c>.</summary>
    private static readonly Dictionary<string, LocationInfo> _byPlortName
        = All.Where(l => l.Type == LocationType.PlortMarket)
             .ToDictionary(l => l.GameObjectName);

    /// <summary>Keyed by <c>ShopRuntimeItem.AssetGuid</c>.</summary>
    private static readonly Dictionary<string, LocationInfo> _byShopAssetGuid
        = All.Where(l => l.Type == LocationType.PolestarShop)
             .ToDictionary(l => l.GameObjectName);

    /// <summary>Keyed by conversation debug name, all conversation types.</summary>
    private static readonly Dictionary<string, LocationInfo> _byConversationDebugName
        = All.Where(l => l.Type == LocationType.ConversationConditional
                      || l.Type == LocationType.ConversationKeyGift
                      || l.Type == LocationType.ConversationDecoGift
                      || l.Type == LocationType.ConversationNonGift)
             .ToDictionary(l => l.GameObjectName);

    /// <summary>
    /// Keyed by <c>EntryName</c>. Excludes FabricatorCraft, whose names repeat per tier
    /// (see <see cref="GetFabricatorCrafts"/>).
    /// </summary>
    private static readonly Dictionary<string, LocationInfo> _byEntryName
        = All.Where(l => (l.Type == LocationType.ResearchDrone
                       || l.Type == LocationType.ResearchDroneArchive
                       || l.Type == LocationType.SlimepediaSlimeEntry
                       || l.Type == LocationType.SlimepediaResourceEntry
                       || l.Type == LocationType.SlimepediaRadiantEntry)   // EntryName = RadiantXxx asset name
                      && l.EntryName != null)
             .ToDictionary(l => l.EntryName!);

    /// <summary>Harmonizer bells, keyed by world-switch ID.</summary>
    private static readonly Dictionary<string, LocationInfo> _byHarmonizerSwitchId
        = All.Where(l => l.Type == LocationType.Harmonizer)
             .ToDictionary(l => l.GameObjectName);

    /// <summary>Gigi's kiosk rewards, keyed by <c>EndGameCostRewardEntry.UniqueId</c>.</summary>
    private static readonly Dictionary<string, LocationInfo> _byKioskRewardId
        = All.Where(l => l.Type == LocationType.KioskReward)
             .ToDictionary(l => l.GameObjectName);

    /// <summary>Keyed by numeric location ID.</summary>
    private static readonly Dictionary<long, LocationInfo> _byId
        = All.ToDictionary(l => l.Id);

    // -------------------------------------------------------------------------
    // Lookup methods
    // -------------------------------------------------------------------------

    /// <summary>
    /// Extra posKeys for objects that move, so the key read when a hook fires differs from the
    /// table's (asset-dump) position. Alias → table key.
    /// </summary>
    private static readonly Dictionary<string, string> _posKeyAliases = new()
    {
        // Shadow Plort Door 2 (Waterworks glass-button puzzle): its TriggerActivate is at y=48
        // in the 1.3 dump but y=51 when ActivateOnUnlock fires.
        ["zoneLabStrandEntrance_1160_51_-1357"] = "zoneLabStrandEntrance_1160_48_-1357",
    };

    /// <summary>Look up by <c>GameObjectName</c> / posKey (including <see cref="_posKeyAliases"/>).</summary>
    public static bool TryGetByObjectName(string name, out LocationInfo? info)
    {
        if (_byGameObjectName.TryGetValue(name, out info)) return true;
        return _posKeyAliases.TryGetValue(name, out var canonical)
            && _byGameObjectName.TryGetValue(canonical, out info);
    }

    /// <summary>Look up by <c>EntryName</c>.</summary>
    public static bool TryGetByEntryName(string entryName, out LocationInfo? info)
        => _byEntryName.TryGetValue(entryName, out info);

    /// <summary>Look up a Plort Market location by plort type name.</summary>
    public static bool TryGetPlortMarketByPlortName(string plortName, out LocationInfo? info)
        => _byPlortName.TryGetValue(plortName, out info);

    /// <summary>
    /// Looks up a Polestar Provisions shop location by the item's addressables asset GUID.
    /// </summary>
    public static bool TryGetShopByAssetGuid(string assetGuid, out LocationInfo? info)
        => _byShopAssetGuid.TryGetValue(assetGuid, out info);

    /// <summary>
    /// The pedia entry names AP has locations for in a Slimepedia category. The slimepedia goal
    /// is scoped to this, never the game's runtime categories, which can hold entries with no
    /// AP location.
    /// </summary>
    public static IReadOnlyCollection<string> SlimepediaEntryNames(LocationType type)
        => All.Where(l => l.Type == type && !string.IsNullOrEmpty(l.EntryName))
              .Select(l => l.EntryName!)
              .ToHashSet();

    /// <summary>
    /// The 25 Plort Market plort names in location-ID order — the plort_seller goal's base scope.
    /// </summary>
    public static IReadOnlyList<string> AllPlortMarketPlortNames { get; }
        = All.Where(l => l.Type == LocationType.PlortMarket)
             .OrderBy(l => l.Id)
             .Select(l => l.GameObjectName)
             .ToList();

    /// <summary>All Fabricator craft entries for an upgrade, in ID order (one per tier).</summary>
    public static IReadOnlyList<LocationInfo> GetFabricatorCrafts(string upgradeName)
        => All.Where(l => l.Type == LocationType.FabricatorCraft && l.EntryName == upgradeName)
              .OrderBy(l => l.Id)
              .ToList();

    /// <summary>Look up a Harmonizer bell location by its world-switch ID.</summary>
    public static bool TryGetHarmonizerBySwitchId(string switchId, out LocationInfo? info)
        => _byHarmonizerSwitchId.TryGetValue(switchId, out info);

    /// <summary>All Harmonizer bell locations, in ID order.</summary>
    public static IReadOnlyList<LocationInfo> Harmonizers { get; }
        = All.Where(l => l.Type == LocationType.Harmonizer).OrderBy(l => l.Id).ToList();

    /// <summary>Look up a Gigi's kiosk reward location by its reward entry ID.</summary>
    public static bool TryGetKioskReward(string rewardId, out LocationInfo? info)
        => _byKioskRewardId.TryGetValue(rewardId, out info);

    /// <summary>Look up a conversation location by debug name.</summary>
    public static bool TryGetByConversation(string debugName, out LocationInfo? info)
        => _byConversationDebugName.TryGetValue(debugName, out info);

    /// <summary>Whether a conversation type is a check under the current <see cref="ConversationCheckMode"/>.</summary>
    public static bool IsConversationIncluded(LocationType type, ConversationCheckMode mode)
        => mode switch
        {
            ConversationCheckMode.Conditional => type == LocationType.ConversationConditional,
            ConversationCheckMode.All         => type == LocationType.ConversationConditional
                                             || type == LocationType.ConversationKeyGift
                                             || type == LocationType.ConversationDecoGift
                                             || type == LocationType.ConversationNonGift,
            _                                 => false,   // Off
        };

    /// <summary>Look up a location by its numeric ID.</summary>
    public static LocationInfo? GetById(long id)
        => _byId.TryGetValue(id, out var info) ? info : null;
}
