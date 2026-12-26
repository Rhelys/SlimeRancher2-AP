using System.Text.RegularExpressions;
using BepInEx.Configuration;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppMonomiPark.SlimeRancher.UI.Map;
using SlimeRancher2AP.Archipelago;
using SlimeRancher2AP.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MapView = Il2CppMonomiPark.SlimeRancher.UI.Map.Map;

namespace SlimeRancher2AP.UI;

/// <summary>
/// In-game map tracker: draws a marker on the vanilla map for every AP location with a known
/// world position, showing whether it is unchecked, hinted or checked (PopTracker-style).
///
/// Polled from the Update loop — no Harmony patch. The map is open while
/// <c>MapDirector._viewModel</c> is set. Facts established in game (prototype, 2026-12-12):
/// <list type="bullet">
/// <item>A map position is the world (x, z), centre-relative, one unit to one unit.</item>
/// <item>Zoom and pan scale/move a parent of the <c>Map</c>, so markers parented to it follow
///   with no repositioning. They are counter-scaled by the view model's zoom to keep a constant
///   on-screen size, like the game's own markers.</item>
/// <item>Two pages: <c>MainWorldMap</c> and <c>LabyrinthMap</c>. Labyrinth coordinates overlap
///   the main world, so markers are filtered by page.</item>
/// <item>The map canvas is ScreenSpaceOverlay, so a RectTransform's position is in screen pixels.</item>
/// <item><c>FindObjectOfType&lt;MapUI&gt;</c> misses the open map; FindObjectsOfTypeAll finds it.</item>
/// </list>
/// Locations with no position in their key take it from <see cref="MapPositions"/>.
/// A legend panel on the map doubles as a filter: clicking a row hides or shows that check type
/// (saved to the config, so it can also be set there — the only way with a gamepad).
/// </summary>
public static class MapTracker
{
    // ── Settings ────────────────────────────────────────────────────────────

    public static ConfigEntry<bool>? EnabledEntry;
    public static ConfigEntry<bool>? ShowCheckedEntry;

    public static void BindConfig(ConfigFile config)
    {
        EnabledEntry = config.Bind("Map Tracker", "Enabled", true,
            "Show Archipelago locations on the in-game map (unchecked, hinted, checked).");
        ShowCheckedEntry = config.Bind("Map Tracker", "ShowChecked", true,
            "Keep checked locations on the map, dimmed. False hides them.");
        foreach (var c in Categories)
            _show[c.Cat] = config.Bind("Map Tracker", "Show" + c.Key, true,
                $"Show {c.Label} on the map. Also toggled by clicking its row in the map legend.");
    }

    private static bool IsShown(Category c) => !_show.TryGetValue(c, out var e) || e.Value;

    public static bool Enabled
    {
        get => EnabledEntry?.Value ?? true;
        set { if (EnabledEntry != null) EnabledEntry.Value = value; }
    }

    private static bool ShowChecked => ShowCheckedEntry?.Value ?? true;

    // ── Look ────────────────────────────────────────────────────────────────

    private const float BaseSize    = 14f;    // canvas units at zoom 1 (≈19 px at 1440p)
    private const float HintedScale = 1.2f;
    private const float CheckedScale = 0.75f;
    private const float RingScale   = 2.1f;   // ring diameter relative to the dot
    private static readonly Color HintColor    = new(1f, 0.35f, 0.85f);
    private static readonly Color CheckedColor = new(0.6f, 0.6f, 0.6f, 0.55f);

    /// <summary>
    /// An unchecked location the seed's logic does not expect yet: its type colour, washed out
    /// toward grey and faded. Full size, so it stays distinct from a (smaller) checked marker.
    /// </summary>
    private static Color OutOfLogic(Color c)
    {
        var w = Color.Lerp(c, new Color(0.55f, 0.55f, 0.55f), 0.6f);
        w.a = 0.5f;
        return w;
    }

    // ── Categories (the filter's granularity) ──────────────────────────────

    private enum Category
    {
        TreasurePods, Gordos, MapNodes, ResearchDrones, GhostlyDrones, ShadowDoors, PlortDoors,
        RegionGates, ConservatoryExpansions, Harmonizers, Kiosk, Other,
    }

    /// <summary>Legend order. Key = config name suffix. A drone's archive page shares its category.</summary>
    private static readonly (Category Cat, string Key, string Label, LocationType Swatch)[] Categories =
    {
        (Category.TreasurePods,           "TreasurePods",           "Treasure Pods",            LocationType.TreasurePod),
        (Category.Gordos,                 "Gordos",                 "Gordos",                   LocationType.Gordo),
        (Category.MapNodes,               "MapNodes",               "Map Nodes",                LocationType.MapNode),
        (Category.ResearchDrones,         "ResearchDrones",         "Research Drones & Archives", LocationType.ResearchDrone),
        (Category.GhostlyDrones,          "GhostlyDrones",          "Ghostly Drones",           LocationType.GhostlyDrone),
        (Category.ShadowDoors,            "ShadowPlortDoors",       "Shadow Plort Doors",       LocationType.ShadowPlortDoor),
        (Category.PlortDoors,             "PlortDoors",             "Plort Doors",              LocationType.PuzzleDoor),
        (Category.RegionGates,            "RegionGates",            "Region Gates",             LocationType.RegionGate),
        (Category.ConservatoryExpansions, "ConservatoryExpansions", "Conservatory Expansions",  LocationType.ConservatoryExpansion),
        (Category.Harmonizers,            "Harmonizers",            "Ring Harmonizers",         LocationType.Harmonizer),
        (Category.Kiosk,                  "GigisKiosk",             "Gigi's Kiosk",             LocationType.KioskReward),
    };

    private static readonly Dictionary<Category, ConfigEntry<bool>> _show = new();

    private static Category CategoryFor(LocationType t) => t switch
    {
        LocationType.TreasurePod           => Category.TreasurePods,
        LocationType.Gordo                 => Category.Gordos,
        LocationType.MapNode               => Category.MapNodes,
        LocationType.ResearchDrone         => Category.ResearchDrones,
        LocationType.ResearchDroneArchive  => Category.ResearchDrones,
        LocationType.GhostlyDrone          => Category.GhostlyDrones,
        LocationType.ShadowPlortDoor       => Category.ShadowDoors,
        LocationType.PuzzleDoor            => Category.PlortDoors,
        LocationType.RegionGate            => Category.RegionGates,
        LocationType.ConservatoryExpansion => Category.ConservatoryExpansions,
        LocationType.Harmonizer            => Category.Harmonizers,
        LocationType.KioskReward           => Category.Kiosk,
        _                                  => Category.Other,
    };

    private static Color ColorFor(LocationType t) => t switch
    {
        LocationType.TreasurePod     => new Color(1f, 0.85f, 0.1f),
        LocationType.ShadowPlortDoor => new Color(0.7f, 0.3f, 1f),
        LocationType.PuzzleDoor      => new Color(1f, 0.5f, 0.1f),
        LocationType.MapNode         => new Color(0.2f, 0.9f, 1f),
        LocationType.GhostlyDrone    => Color.white,
        LocationType.RegionGate      => new Color(1f, 0.2f, 0.2f),
        LocationType.Gordo           => new Color(0.4f, 1f, 0.4f),
        LocationType.ResearchDrone   => new Color(0.35f, 0.55f, 1f),
        LocationType.ResearchDroneArchive  => new Color(0.65f, 0.78f, 1f),
        LocationType.ConservatoryExpansion => new Color(0.1f, 0.8f, 0.65f),
        LocationType.Harmonizer      => new Color(1f, 0.95f, 0.6f),
        LocationType.KioskReward     => new Color(0.85f, 0.85f, 0.95f),
        _                            => new Color(0.4f, 1f, 0.4f),
    };

    // ── State ───────────────────────────────────────────────────────────────

    private enum State { None, Open, Hinted, Checked }

    private sealed class Marker
    {
        public LocationInfo  Info  = null!;
        public Category      Cat;
        public RectTransform Rect  = null!;
        public Image         Dot   = null!;
        public Image         Ring  = null!;
        public State         State;
        /// <summary>Unchecked and not in logic (only when the seed exports logic).</summary>
        public bool          OutOfLogic;
        /// <summary>Map position (world x, z).</summary>
        public Vector2       Pos;
        /// <summary>Screen-space nudge for markers that share a position, in unzoomed map units.</summary>
        public Vector2       Nudge;
    }

    /// <summary>World (x, z) of a location: its position key, else <see cref="MapPositions"/>.</summary>
    private static bool TryGetPos(LocationInfo info, out Vector2 pos)
    {
        var m = PosKey.Match(info.GameObjectName ?? "");
        if (m.Success) { pos = new Vector2(int.Parse(m.Groups[1].Value), int.Parse(m.Groups[3].Value)); return true; }
        if (MapPositions.UsesTable(info.Type) && MapPositions.TryGet(info.Id, out var p)) { pos = new Vector2(p.X, p.Z); return true; }
        pos = default;
        return false;
    }

    private const string OverlayName = "AP_MapTracker";
    private static readonly Regex PosKey = new(@"_(-?\d+)_(-?\d+)_(-?\d+)$", RegexOptions.Compiled);

    private static MapUI?         _mapUI;
    private static MapView?       _map;
    private static string         _page = "";
    private static RectTransform? _overlay;
    private static readonly List<Marker> _markers = new();
    private static readonly List<Marker> _hinted  = new();
    private static bool   _wasOpen;
    private static int    _openFrames;
    private static float  _zoom = float.NaN;
    private static float  _nextRefresh;
    private static bool   _showCheckedApplied = true;
    private static int    _filterVersion, _filterApplied;
    private static bool   _faulted;
    private static Marker? _hovered;
    private static Vector2 _mouseGui;

    private static Sprite? _dotSprite, _ringSprite;

    // ── Tick ────────────────────────────────────────────────────────────────

    public static void Tick()
    {
        var save = Plugin.Instance?.SaveManager;
        if (_faulted || !Enabled || Plugin.Instance?.ModEnabled != true || save == null || !save.IsSaveBound)
        {
            if (_wasOpen) Teardown();
            return;
        }

        try
        {
            var md   = SceneContext.Instance?.MapDirector;
            bool open = md != null && md._viewModel != null;
            if (!open)
            {
                if (_wasOpen) Teardown();
                return;
            }

            if (!_wasOpen) { _wasOpen = true; _openFrames = 0; }
            _openFrames++;

            // The view model can exist before the MapUI is active; retry while open.
            if (_mapUI == null)
            {
                if (_openFrames % 5 != 1) return;
                _mapUI = FindMapUI();
                if (_mapUI == null) return;
            }

            var map = _mapUI._map;
            if (map == null) return;
            string page = _mapUI.CurrentMapDefinition?.name ?? "";
            if (_map == null || _map.Pointer != map.Pointer || page != _page || _overlay == null)
                Build(map, page);

            UpdateScale();
            UpdateLegend();
            if (Time.unscaledTime >= _nextRefresh || ShowChecked != _showCheckedApplied || _filterVersion != _filterApplied)
            {
                _nextRefresh = Time.unscaledTime + 0.5f;
                RefreshStates();
            }
            PulseHinted();
            UpdateHover();
            if (!_tipBroken)
            {
                // Isolated: a stripped TMP member would otherwise turn the whole tracker off.
                try { UpdateTooltip(); }
                catch (Exception ex)
                {
                    _tipBroken = true;
                    Logger.Warning($"[AP-Map] Hover tooltip disabled after an error: {ex}");
                    if (_tip != null) UnityEngine.Object.Destroy(_tip.gameObject);
                    _tip = null; _tipText = null;
                }
            }
        }
        catch (Exception ex)
        {
            // One warning, then stay off for the session rather than spam every frame.
            _faulted = true;
            Logger.Warning($"[AP-Map] Map tracker disabled after an error: {ex}");
            Teardown();
        }
    }

    private static void Teardown()
    {
        if (_overlay != null) UnityEngine.Object.Destroy(_overlay.gameObject);
        if (_legend != null) UnityEngine.Object.Destroy(_legend.gameObject);
        _legend = null; _legendRows.Clear();
        _overlay = null; _map = null; _mapUI = null; _page = "";
        _markers.Clear(); _hinted.Clear();
        _hovered = null;
        if (_tip != null) UnityEngine.Object.Destroy(_tip.gameObject);
        _tip = null; _tipText = null; _tipFor = null;
        _wasOpen = false;
        _zoom = float.NaN;
    }

    /// <summary>An active, in-scene MapUI — directly, or as the parent of an active Map.</summary>
    private static MapUI? FindMapUI()
    {
        foreach (var c in Resources.FindObjectsOfTypeAll<MapUI>())
            if (c != null && c.gameObject.scene.IsValid() && c.gameObject.activeInHierarchy) return c;

        foreach (var m in Resources.FindObjectsOfTypeAll<MapView>())
        {
            if (m == null || !m.gameObject.scene.IsValid() || !m.gameObject.activeInHierarchy) continue;
            var parent = m.GetComponentInParent<MapUI>();
            if (parent != null) return parent;
        }
        return null;
    }

    // ── Build ───────────────────────────────────────────────────────────────

    /// <summary>Scene → map page. Only the Grey Labyrinth has its own page.</summary>
    private static string PageFor(LocationInfo info) =>
        (info.SceneName ?? "").StartsWith("zoneLab", StringComparison.Ordinal) ? "LabyrinthMap" : "MainWorldMap";

    private static void Build(MapView map, string page)
    {
        if (_overlay != null) UnityEngine.Object.Destroy(_overlay.gameObject);
        _markers.Clear(); _hinted.Clear(); _hovered = null;
        _map  = map;
        _page = page;
        _zoom = float.NaN;
        EnsureSprites();

        var go = new GameObject(OverlayName);
        var overlay = go.AddComponent<RectTransform>();
        go.transform.SetParent(map.transform, false);
        go.layer = map.gameObject.layer;
        overlay.anchorMin = overlay.anchorMax = new Vector2(0.5f, 0.5f);
        overlay.pivot     = new Vector2(0.5f, 0.5f);
        overlay.sizeDelta = Vector2.zero;
        overlay.anchoredPosition = Vector2.zero;
        // Just above the game's static markers: over the fog, under the home marker and zone labels.
        var statics = map.StaticMarkerContainer;
        if (statics != null && statics.parent == map.transform) go.transform.SetSiblingIndex(statics.GetSiblingIndex() + 1);
        else go.transform.SetAsLastSibling();
        _overlay = overlay;

        var save = Plugin.Instance.SaveManager;
        bool filterBySeed = save.ScoutCount > 0;

        foreach (var info in LocationTable.All)
        {
            if (PageFor(info) != page) continue;
            if (!TryGetPos(info, out var pos)) continue;
            // Only this seed's locations; before the first scout, every positioned one.
            if (filterBySeed && save.GetScout(info.Id) == null) continue;

            var markerGo = new GameObject($"AP_{info.Id}");
            markerGo.layer = go.layer;
            var rt = markerGo.AddComponent<RectTransform>();
            markerGo.transform.SetParent(overlay, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(BaseSize, BaseSize);
            rt.anchoredPosition = pos;

            // Ring first so the dot draws over it.
            var ringGo = new GameObject("Ring");
            ringGo.layer = go.layer;
            var ringRt = ringGo.AddComponent<RectTransform>();
            ringGo.transform.SetParent(rt, false);
            ringRt.anchorMin = ringRt.anchorMax = ringRt.pivot = new Vector2(0.5f, 0.5f);
            ringRt.sizeDelta = new Vector2(BaseSize * RingScale, BaseSize * RingScale);
            var ring = ringGo.AddComponent<Image>();
            ring.sprite = _ringSprite;
            ring.raycastTarget = false;
            ring.color = HintColor;
            ringGo.SetActive(false);

            var dotGo = new GameObject("Dot");
            dotGo.layer = go.layer;
            var dotRt = dotGo.AddComponent<RectTransform>();
            dotGo.transform.SetParent(rt, false);
            dotRt.anchorMin = Vector2.zero; dotRt.anchorMax = Vector2.one;
            dotRt.offsetMin = dotRt.offsetMax = Vector2.zero;
            var dot = dotGo.AddComponent<Image>();
            dot.sprite = _dotSprite;
            dot.raycastTarget = false;

            _markers.Add(new Marker { Info = info, Cat = CategoryFor(info.Type), Rect = rt, Dot = dot, Ring = ring, State = State.None, Pos = pos });
        }

        // Markers at the same spot (a drone and its archive page, the PB gate and its plort door)
        // are spread side by side; UpdateScale keeps the spread constant on screen.
        foreach (var group in _markers.GroupBy(k => (Mathf.RoundToInt(k.Pos.x / 4f), Mathf.RoundToInt(k.Pos.y / 4f))))
        {
            int n = group.Count();
            if (n < 2) continue;
            int i = 0;
            foreach (var k in group.OrderBy(k => k.Info.Id))
                k.Nudge = new Vector2((i++ - (n - 1) / 2f) * BaseSize * 0.8f, 0f);
        }

        BuildLegendSafe();
        RefreshStates();
        _nextRefresh = Time.unscaledTime + 0.5f;

        int c = _markers.Count(k => k.State == State.Checked), h = _hinted.Count;
        Logger.Info($"[AP-Map] '{page}': {_markers.Count} location(s) shown — {c} checked, {h} hinted" +
                    (filterBySeed ? "." : " (no scout data yet, showing every positioned location)."));
    }

    // ── State refresh ───────────────────────────────────────────────────────

    private static bool IsHinted(long id)
    {
        return Plugin.Instance.SaveManager.IsHinted(id);
    }

    private static void RefreshStates()
    {
        var save = Plugin.Instance.SaveManager;
        bool showChecked = ShowChecked;
        bool force   = showChecked != _showCheckedApplied || _filterVersion != _filterApplied;
        bool changed = force;
        _showCheckedApplied = showChecked;
        _filterApplied      = _filterVersion;

        foreach (var k in _markers)
        {
            var s = save.IsChecked(k.Info.Id) ? State.Checked
                  : IsHinted(k.Info.Id)       ? State.Hinted
                  :                             State.Open;
            bool outOfLogic = s != State.Checked && LogicTracker.InLogic(k.Info.Id) == false;
            if (s == k.State && outOfLogic == k.OutOfLogic && !force) continue;
            k.State = s;
            k.OutOfLogic = outOfLogic;
            changed = true;

            k.Rect.gameObject.SetActive(IsShown(k.Cat) && (s != State.Checked || showChecked));
            k.Ring.gameObject.SetActive(s == State.Hinted);
            k.Dot.color = s == State.Checked ? CheckedColor
                        : outOfLogic         ? OutOfLogic(ColorFor(k.Info.Type))
                        :                      ColorFor(k.Info.Type);
            float scale = s switch { State.Hinted => HintedScale, State.Checked => CheckedScale, _ => 1f };
            k.Rect.sizeDelta = new Vector2(BaseSize * scale, BaseSize * scale);
            // Hinted markers draw over their neighbours.
            if (s == State.Hinted) k.Rect.SetAsLastSibling();
        }

        if (!changed) return;
        _hinted.Clear();
        foreach (var k in _markers) if (k.State == State.Hinted) _hinted.Add(k);
        RefreshLegendText();
    }

    private static void PulseHinted()
    {
        if (_hinted.Count == 0) return;
        float a = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 4f);
        var col = new Color(HintColor.r, HintColor.g, HintColor.b, a);
        foreach (var k in _hinted) k.Ring.color = col;
    }

    /// <summary>Counter-scales markers so they keep a constant on-screen size at any zoom.</summary>
    private static void UpdateScale()
    {
        float zoom = _mapUI?._viewModel?._mapZoom ?? 1f;
        if (zoom <= 0.01f || float.IsNaN(zoom)) zoom = 1f;
        if (Mathf.Abs(zoom - _zoom) < 0.0001f) return;
        _zoom = zoom;
        var s = Vector3.one / zoom;
        foreach (var k in _markers)
        {
            k.Rect.localScale = s;
            if (k.Nudge != Vector2.zero) k.Rect.anchoredPosition = k.Pos + k.Nudge / zoom;
        }
    }

    // ── Legend / filter ─────────────────────────────────────────────────────
    // A panel on the map canvas, left edge: one row per check type present on this page (swatch,
    // name, checked/total), plus a "Checked locations" row. Clicking a row toggles it. Hit-tested
    // by hand from the Update loop, like the hover; the panel's Image is a raycast target so a
    // click on it does not also reach the map.

    private sealed class LegendRow
    {
        public RectTransform   Rect   = null!;
        public Image           Swatch = null!;
        public TextMeshProUGUI Label  = null!;
        public TextMeshProUGUI Count  = null!;
        /// <summary>Null for the "Checked locations" row.</summary>
        public Category?       Cat;
        public Color           SwatchColor;
    }

    private static RectTransform? _legend;
    private static readonly List<LegendRow> _legendRows = new();
    private static bool _legendBroken;

    private const float LegendW = 360f, LegendPad = 10f, LegendRowH = 28f, LegendTitleH = 26f;
    private const float LegendFont = 18f;
    private const float LegendCountW = 66f;   // right-hand column for "5/113" / "shown"
    private const float LegendMarginX = 32f;   // canvas units from the screen's left edge

    private static void BuildLegendSafe()
    {
        if (_legendBroken || _mapUI == null) return;
        try { BuildLegend(_mapUI.transform); }
        catch (Exception ex) { DisableLegend(ex); }
    }

    private static void DisableLegend(Exception ex)
    {
        _legendBroken = true;
        Logger.Warning($"[AP-Map] Map legend disabled after an error: {ex}");
        if (_legend != null) UnityEngine.Object.Destroy(_legend.gameObject);
        _legend = null; _legendRows.Clear();
    }

    private static void BuildLegend(Transform canvasRoot)
    {
        if (_legend != null) UnityEngine.Object.Destroy(_legend.gameObject);
        _legend = null; _legendRows.Clear();

        var present = new HashSet<Category>(_markers.Select(k => k.Cat));
        var cats = Categories.Where(c => present.Contains(c.Cat)).ToList();
        if (cats.Count == 0) return;

        var go = new GameObject("AP_MapLegend");
        go.layer = canvasRoot.gameObject.layer;
        var rt = go.AddComponent<RectTransform>();
        go.transform.SetParent(canvasRoot, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0f, 0.5f);
        rt.sizeDelta = new Vector2(LegendW, LegendPad * 2 + LegendTitleH + (cats.Count + 1) * LegendRowH);
        var bg = go.AddComponent<Image>();
        bg.color = new Color(0.04f, 0.10f, 0.15f, 0.85f);
        bg.raycastTarget = true;

        var title = MakeText(rt, "Title", LegendFont * 0.85f, TextAlignmentOptions.MidlineLeft);
        Place(title.rectTransform, LegendPad, LegendPad, LegendW - 2 * LegendPad, LegendTitleH);
        title.text = "<b>Archipelago</b>  <color=#9aa4ab>click to filter</color>";

        int i = 0;
        foreach (var c in cats) AddRow(rt, i++, c.Cat, c.Label, ColorFor(c.Swatch));
        AddRow(rt, i, null, "Checked locations", new Color(CheckedColor.r, CheckedColor.g, CheckedColor.b, 1f));

        _legend = rt;
        if (_tip != null) _tip.SetAsLastSibling();
        RefreshLegendText();
    }

    private static void AddRow(RectTransform panel, int index, Category? cat, string label, Color swatch)
    {
        var go = new GameObject("Row");
        go.layer = panel.gameObject.layer;
        var rt = go.AddComponent<RectTransform>();
        go.transform.SetParent(panel, false);
        Place(rt, LegendPad, LegendPad + LegendTitleH + index * LegendRowH, LegendW - 2 * LegendPad, LegendRowH);

        var swGo = new GameObject("Swatch");
        swGo.layer = go.layer;
        var swRt = swGo.AddComponent<RectTransform>();
        swGo.transform.SetParent(rt, false);
        swRt.anchorMin = swRt.anchorMax = new Vector2(0f, 0.5f);
        swRt.pivot = new Vector2(0f, 0.5f);
        swRt.sizeDelta = new Vector2(16f, 16f);
        swRt.anchoredPosition = new Vector2(2f, 0f);
        var sw = swGo.AddComponent<Image>();
        sw.sprite = _dotSprite;
        sw.raycastTarget = false;

        var lbl = MakeText(rt, "Label", LegendFont, TextAlignmentOptions.MidlineLeft);
        Stretch(lbl.rectTransform, 26f);
        // Stop short of the count column (widest: "113/113"), so a long label can never run
        // into it; anything still too long ends in an ellipsis rather than overlapping.
        lbl.rectTransform.offsetMax = new Vector2(-LegendCountW, 0f);
        lbl.overflowMode = TextOverflowModes.Ellipsis;
        lbl.text = label;
        var cnt = MakeText(rt, "Count", LegendFont * 0.9f, TextAlignmentOptions.MidlineRight);
        Stretch(cnt.rectTransform, 0f);

        _legendRows.Add(new LegendRow { Rect = rt, Swatch = sw, Label = lbl, Count = cnt, Cat = cat, SwatchColor = swatch });
    }

    /// <summary>Fixed-size placement from the parent's top-left corner.</summary>
    private static void Place(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x, -y);
    }

    private static void Stretch(RectTransform rt, float left)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(left, 0f);
        rt.offsetMax = Vector2.zero;
    }

    private static TextMeshProUGUI MakeText(RectTransform parent, string name, float size, TextAlignmentOptions align)
    {
        var go = new GameObject(name);
        go.layer = parent.gameObject.layer;
        go.AddComponent<RectTransform>();
        go.transform.SetParent(parent, false);
        var t = go.AddComponent<TextMeshProUGUI>();
        // TMP's default font, not the game's all-caps one.
        t.fontSize = size;
        t.color = Color.white;
        t.richText = true;
        t.enableWordWrapping = false;
        t.raycastTarget = false;
        t.alignment = align;
        return t;
    }

    private static void RefreshLegendText()
    {
        if (_legend == null) return;
        try
        {
            foreach (var r in _legendRows)
            {
                bool on;
                if (r.Cat is Category cat)
                {
                    on = IsShown(cat);
                    int total = 0, done = 0;
                    foreach (var k in _markers)
                        if (k.Cat == cat) { total++; if (k.State == State.Checked) done++; }
                    r.Count.text = $"{done}/{total}";
                }
                else
                {
                    on = ShowChecked;
                    r.Count.text = on ? "shown" : "hidden";
                }
                r.Label.color  = on ? Color.white : new Color(1f, 1f, 1f, 0.35f);
                r.Count.color  = on ? new Color(0.85f, 0.9f, 0.92f) : new Color(1f, 1f, 1f, 0.3f);
                r.Swatch.color = new Color(r.SwatchColor.r, r.SwatchColor.g, r.SwatchColor.b, on ? 1f : 0.2f);
            }
        }
        catch (Exception ex) { DisableLegend(ex); }
    }

    /// <summary>Keeps the legend on the left edge and handles clicks on its rows.</summary>
    private static void UpdateLegend()
    {
        if (_legend == null || _legendBroken) return;
        try
        {
            float s = _legend.lossyScale.x;
            _legend.position = new Vector3(LegendMarginX * s, Screen.height * 0.5f, 0f);

            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (mouse == null || !mouse.leftButton.wasPressedThisFrame) return;
            Vector2 mp = mouse.position.ReadValue();
            foreach (var r in _legendRows)
            {
                if (!Contains(r.Rect, mp)) continue;
                if (r.Cat is Category cat) { if (_show.TryGetValue(cat, out var e)) e.Value = !e.Value; }
                else if (ShowCheckedEntry != null) ShowCheckedEntry.Value = !ShowCheckedEntry.Value;
                bool nowOn = r.Cat is Category c2 ? IsShown(c2) : ShowChecked;
                Logger.Info($"[AP-Map] Filter: {r.Label.text} {(nowOn ? "shown" : "hidden")}.");
                _filterVersion++;   // RefreshStates reapplies visibility and the legend this frame
                break;
            }
        }
        catch (Exception ex) { DisableLegend(ex); }
    }

    /// <summary>Screen-pixel hit test. ScreenSpaceOverlay canvas: position is in screen pixels.</summary>
    private static bool Contains(RectTransform rt, Vector2 mp)
    {
        Vector3 p = rt.position;
        var size  = rt.rect.size;
        float w = size.x * rt.lossyScale.x, h = size.y * rt.lossyScale.y;
        float x0 = p.x - rt.pivot.x * w, y0 = p.y - rt.pivot.y * h;
        return mp.x >= x0 && mp.x <= x0 + w && mp.y >= y0 && mp.y <= y0 + h;
    }

    // ── Hover tooltip ───────────────────────────────────────────────────────

    private static void UpdateHover()
    {
        _hovered = null;
        var mouse = UnityEngine.InputSystem.Mouse.current;
        if (mouse == null || _markers.Count == 0) return;
        Vector2 mp = mouse.position.ReadValue();
        _mouseGui = new Vector2(mp.x, Screen.height - mp.y);
        if (_legend != null && Contains(_legend, mp)) return;

        // ScreenSpaceOverlay canvas: position is already in screen pixels.
        float radius = Mathf.Max(12f, BaseSize * 0.9f * Screen.height / 1080f);
        float best = radius * radius;
        foreach (var k in _markers)
        {
            if (!k.Rect.gameObject.activeSelf) continue;
            Vector3 p = k.Rect.position;
            float d = (new Vector2(p.x, p.y) - mp).sqrMagnitude;
            // Prefer hinted, then unchecked, when markers overlap.
            if (k.State == State.Hinted) d *= 0.5f;
            else if (k.State == State.Checked) d *= 1.5f;
            if (d < best) { best = d; _hovered = k; }
        }
    }

    // Drawn on the map's own canvas (uGUI + TextMeshPro), not IMGUI: the IMGUI box is
    // translucent, its text small and unreadable over the light fog, and a custom GUIStyle can't
    // be made (the copy constructor is stripped).
    private static RectTransform?   _tip;
    private static TextMeshProUGUI? _tipText;
    private static Marker?          _tipFor;
    private static State            _tipState;
    private static int              _tipLogic;
    private static bool             _tipBroken;

    private const float TipFontSize = 20f;   // canvas units (canvas scale ≈1.33 at 1440p)
    private const float TipPadX = 12f, TipPadY = 8f;

    private static void UpdateTooltip()
    {
        var k = _hovered;
        if (k == null || _mapUI == null)
        {
            if (_tip != null) _tip.gameObject.SetActive(false);
            _tipFor = null;
            return;
        }

        if (_tip == null) CreateTooltip(_mapUI.transform);
        if (_tip == null || _tipText == null) return;

        if (_tipFor != k || _tipState != k.State || _tipLogic != LogicTracker.Version)
        {
            _tipFor = k; _tipState = k.State; _tipLogic = LogicTracker.Version;
            _tipText.text = TooltipText(k);
            var pref = _tipText.GetPreferredValues(_tipText.text);
            _tip.sizeDelta = new Vector2(pref.x + TipPadX * 2, pref.y + TipPadY * 2);
        }
        if (!_tip.gameObject.activeSelf) _tip.gameObject.SetActive(true);

        // ScreenSpaceOverlay: position is in screen pixels; size is in canvas units × lossy scale.
        float scale = _tip.lossyScale.x;
        var px = _tip.sizeDelta * scale;
        Vector2 mp = new(_mouseGui.x, Screen.height - _mouseGui.y);
        bool flipX = mp.x + 22 + px.x > Screen.width;
        bool flipY = mp.y - 14 - px.y < 0;
        _tip.pivot = new Vector2(flipX ? 1f : 0f, flipY ? 0f : 1f);
        _tip.position = new Vector3(mp.x + (flipX ? -14 : 22), mp.y + (flipY ? 14 : -14), 0f);
    }

    private static string TooltipText(Marker k)
    {
        string status;
        switch (k.State)
        {
            case State.Checked:
                status = "<color=#9aa4ab>Checked</color>";
                break;
            case State.Hinted:
                var scout = Plugin.Instance.SaveManager.GetScout(k.Info.Id);
                status = scout == null
                    ? "<color=#ff66d9>Hinted</color>"
                    : $"<color=#ff66d9>Hinted:</color> {Esc(scout.ItemName)} <color=#9aa4ab>({Esc(scout.PlayerName)})</color>";
                break;
            default:
                status = "<color=#d8e4ea>Not checked</color>";
                break;
        }
        if (k.State != State.Checked && LogicTracker.InLogic(k.Info.Id) is bool inLogic)
        {
            if (inLogic)
                status += "  <color=#7fdc8a>In logic</color>";
            else
            {
                status += "  <color=#e0a35c>Out of logic</color>";
                var missing = LogicTracker.Missing(k.Info.Id);
                if (missing.Count > 0)
                    status += $"\n<color=#9aa4ab>Needs:</color> {Esc(string.Join(", ", missing))}";
            }
        }
        return $"<b>{Esc(k.Info.Name)}</b>\n<size=85%>{status}</size>";
    }

    /// <summary>Stops item or player names from being read as TMP rich-text tags.</summary>
    private static string Esc(string s) => s.Replace("<", "<noparse><</noparse>");

    private static void CreateTooltip(Transform canvasRoot)
    {
        var go = new GameObject("AP_MapTooltip");
        go.layer = canvasRoot.gameObject.layer;
        var rt = go.AddComponent<RectTransform>();
        go.transform.SetParent(canvasRoot, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0f, 1f);
        go.transform.SetAsLastSibling();
        var bg = go.AddComponent<Image>();
        bg.color = new Color(0.04f, 0.10f, 0.15f, 0.92f);
        bg.raycastTarget = false;

        var textGo = new GameObject("Text");
        textGo.layer = go.layer;
        var trt = textGo.AddComponent<RectTransform>();
        textGo.transform.SetParent(rt, false);
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
        trt.offsetMin = new Vector2(TipPadX, TipPadY);
        trt.offsetMax = new Vector2(-TipPadX, -TipPadY);
        var text = textGo.AddComponent<TextMeshProUGUI>();
        // TMP's default font, not the game's: the game font is all-caps (see ConnectionUI).
        text.fontSize = TipFontSize;
        text.color = Color.white;
        text.richText = true;
        text.enableWordWrapping = false;
        text.raycastTarget = false;
        text.alignment = TextAlignmentOptions.TopLeft;

        _tip = rt; _tipText = text; _tipFor = null;
        go.SetActive(false);
    }

    // ── Sprites ─────────────────────────────────────────────────────────────

    private static void EnsureSprites()
    {
        if (_dotSprite == null)  _dotSprite  = MakeSprite("AP_MapDot",  64, DotPixel);
        if (_ringSprite == null) _ringSprite = MakeSprite("AP_MapRing", 64, RingPixel);
    }

    /// <summary>White disc with a dark rim — the tint colours the inside and leaves the rim dark.</summary>
    private static Color32 DotPixel(float r)
    {
        const float outer = 30f, rim = 6f;
        float a = Mathf.Clamp01(outer - r + 0.5f);
        float t = Mathf.Clamp01(r - (outer - rim) + 0.5f);   // 0 inside, 1 on the rim
        byte v = (byte)Mathf.RoundToInt(Mathf.Lerp(255f, 25f, t));
        return new Color32(v, v, v, (byte)Mathf.RoundToInt(a * 255f));
    }

    /// <summary>White annulus, soft edges.</summary>
    private static Color32 RingPixel(float r)
    {
        const float outer = 30f, inner = 22f;
        float a = Mathf.Clamp01(outer - r + 0.5f) * Mathf.Clamp01(r - inner + 0.5f);
        return new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
    }

    private static Sprite? MakeSprite(string name, int size, Func<float, Color32> pixel)
    {
        try
        {
            var px = new Color32[size * size];
            float c = (size - 1) / 2f;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float dx = x - c, dy = y - c;
                    px[y * size + x] = pixel(Mathf.Sqrt(dx * dx + dy * dy));
                }

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = name };
            try
            {
                var raw = new byte[px.Length * 4];
                for (int i = 0; i < px.Length; i++)
                { raw[i * 4] = px[i].r; raw[i * 4 + 1] = px[i].g; raw[i * 4 + 2] = px[i].b; raw[i * 4 + 3] = px[i].a; }
                tex.LoadRawTextureData(new Il2CppStructArray<byte>(raw));
            }
            catch
            {
                tex.SetPixels32(new Il2CppStructArray<Color32>(px));   // if LoadRawTextureData is stripped
            }
            tex.Apply();
            // Pinned: only the map's Images reference these, and UnloadUnusedAssets would destroy
            // them between map openings.
            tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
            var sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            sprite.name = name;
            sprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
            return sprite;
        }
        catch (Exception ex)
        {
            Logger.Warning($"[AP-Map] Could not build sprite {name} ({ex.Message}) — markers will be squares.");
            return null;
        }
    }
}
