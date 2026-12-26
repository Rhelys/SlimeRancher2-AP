namespace SlimeRancher2AP.Data;

/// <summary>
/// World (x, z) positions for map-tracker locations whose <see cref="LocationInfo.GameObjectName"/>
/// is not a position key: gordos, research drones and their archive pages, Conservatory expansion
/// terminals, harmonizer bells, the EV/SS region gate switches and Gigi's kiosk.
/// Captured in game on 2026-12-12 by a debug-only collector (removed; see git history for
/// <c>Utils/MapPositionCollector.cs</c> if positions ever need re-capturing).
/// </summary>
public static class MapPositions
{
    // Captured 2026-12-12 (game 1.3). Archive pages share their drone's position.
    private static readonly Dictionary<long, (int X, int Z)> _known = new()
    {
        [819250] = (161, 397), // Gordo - Pink
        [819252] = (217, 186), // Gordo - Cotton
        [819253] = (360, 315), // Gordo - Phosphor
        [819254] = (-323, 571), // Gordo - Rock
        [819255] = (-582, 884), // Gordo - Tabby
        [819256] = (-531, 688), // Gordo - Crystal
        [819257] = (-676, 410), // Gordo - Batty
        [819258] = (-892, 508), // Gordo - Boom
        [819259] = (80, -448), // Gordo - Hunter
        [819260] = (228, -239), // Gordo - Honey
        [819261] = (337, -529), // Gordo - Ringtail
        [819262] = (393, -566), // Gordo - Angler
        [819263] = (198, -625), // Gordo - Flutter
        [819264] = (-619, 1655), // Gordo - Saber
        [819265] = (917, -383), // Gordo - Sloomber
        [819266] = (1450, -950), // Gordo - Twin
        [819267] = (2174, -792), // Gordo - Kinetic
        [819450] = (552, 480), // Research Drone: Conservatory - Gully
        [819451] = (536, 427), // Research Drone: Conservatory - Above Gully entrance
        [819452] = (616, 139), // Research Drone: Conservatory - The Den
        [819453] = (885, 267), // Research Drone: Conservatory - Archway
        [819454] = (748, 567), // Research Drone: Conservatory - Tidepools
        [819455] = (226, 336), // Research Drone: Rainbow Fields - First big area
        [819456] = (141, 243), // Research Drone: Rainbow Fields - By path to Starlight Strand
        [819457] = (-443, 509), // Research Drone: Ember Valley - Before 3-geyser main area
        [819458] = (-308, 309), // Research Drone: Ember Valley - Below Angler ruins
        [819459] = (-559, 888), // Research Drone: Ember Valley - Next to Tabby Gordo
        [819460] = (-604, 368), // Research Drone: Ember Valley - In main lava cave
        [819461] = (-921, 500), // Research Drone: Ember Valley - Grey Labyrinth Gate
        [819462] = (-758, 413), // Research Drone: Ember Valley - Magma Fields Perch
        [819463] = (51, -261), // Research Drone: Starlight Strand - Start of Blue area
        [819464] = (63, -477), // Research Drone: Starlight Strand - Mushroom Alley
        [819465] = (235, -274), // Research Drone: Starlight Strand - In front of Honey Gordo
        [819466] = (177, -352), // Research Drone: Starlight Strand - Central Blue/Red split area
        [819467] = (375, -432), // Research Drone: Starlight Strand - Southeast Red path
        [819468] = (194, -650), // Research Drone: Starlight Strand - Grey Labyrinth Gate
        [819469] = (-823, 1484), // Research Drone: Powderfall Bluffs - Southwest Island
        [819470] = (-675, 1402), // Research Drone: Powderfall Bluffs - Zone Entrance
        [819471] = (-583, 1568), // Research Drone: Powderfall Bluffs - Flower Cave
        [819472] = (-534, 1569), // Research Drone: Powderfall Bluffs - Below Eastern Map Node
        [819473] = (552, 480), // Research Drone Archive: Conservatory - Gully
        [819474] = (536, 427), // Research Drone Archive: Conservatory - Above Gully entrance
        [819475] = (616, 139), // Research Drone Archive: Conservatory - The Den
        [819476] = (885, 267), // Research Drone Archive: Conservatory - Archway
        [819477] = (748, 567), // Research Drone Archive: Conservatory - Tidepools
        [819478] = (226, 336), // Research Drone Archive: Rainbow Fields - First big area
        [819479] = (141, 243), // Research Drone Archive: Rainbow Fields - By path to Starlight Strand
        [819490] = (-443, 509), // Research Drone Archive: Ember Valley - Before 3-geyser main area
        [819491] = (-308, 309), // Research Drone Archive: Ember Valley - Below Angler ruins
        [819492] = (-921, 500), // Research Drone Archive: Ember Valley - Grey Labyrinth Gate
        [819493] = (51, -261), // Research Drone Archive: Starlight Strand - Start of Blue area
        [819494] = (235, -274), // Research Drone Archive: Starlight Strand - In front of Honey Gordo
        [819495] = (194, -650), // Research Drone Archive: Starlight Strand - Grey Labyrinth Gate
        [819843] = (110, 404), // Region Gate - Ember Valley
        [819844] = (132, 161), // Region Gate - Starlight Strand
        [819875] = (536, 420), // Conservatory Expansion: The Gully
        [819876] = (664, 534), // Conservatory Expansion: The Tidepools
        [819877] = (603, 325), // Conservatory Expansion: The Archway
        [819878] = (563, 254), // Conservatory Expansion: The Den
        [819879] = (556, 109), // Conservatory Expansion: The Digsite
        [820075] = (177, -352), // Research Drone Archive: Starlight Strand - Central Blue/Red split area
        [820076] = (-559, 888), // Research Drone Archive: Ember Valley - Next to Tabby Gordo
        [820077] = (-604, 368), // Research Drone Archive: Ember Valley - In main lava cave
        [820078] = (-758, 413), // Research Drone Archive: Ember Valley - Magma Fields Perch
        [820079] = (63, -477), // Research Drone Archive: Starlight Strand - Mushroom Alley
        [820080] = (375, -432), // Research Drone Archive: Starlight Strand - Southeast Red path
        [820097] = (976, -1357), // Ring Harmonizer - Waterworks
        [820098] = (1847, -974), // Ring Harmonizer - Lava Depths
        [820099] = (962, -591), // Ring Harmonizer - Dreamland
        [820100] = (2113, -703), // Ring Harmonizer - Terrarium
        [820101] = (1469, -949), // Ring Harmonizer - Core Path
        [820102] = (2212, -142), // Gigi's Kiosk: Nullifier
    };

    /// <summary>Location types that take their map position from this table.</summary>
    public static bool UsesTable(LocationType t) => t is LocationType.Gordo
        or LocationType.ResearchDrone or LocationType.ResearchDroneArchive
        or LocationType.ConservatoryExpansion or LocationType.Harmonizer
        or LocationType.RegionGate or LocationType.KioskReward;

    public static bool TryGet(long id, out (int X, int Z) pos) => _known.TryGetValue(id, out pos);
}
