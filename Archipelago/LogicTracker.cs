using Newtonsoft.Json.Linq;
using SlimeRancher2AP.Data;

namespace SlimeRancher2AP.Archipelago;

/// <summary>
/// This seed's access rules, exported by the apworld in slot data under <c>logic</c>
/// (<c>logic_export.py</c> documents the format). Rules already have the seed's options applied,
/// so evaluating them needs only item counts.
/// </summary>
public sealed class LogicModel
{
    public const int SupportedVersion = 1;

    internal enum Kind : byte { True, False, All, Any, And, Or, Reach }

    internal readonly struct Node
    {
        public readonly Kind     Kind;
        /// <summary>All/Any: item IDs. And/Or: child node indexes. Reach: one region index.</summary>
        public readonly long[]   Refs;
        /// <summary>All/Any: the count needed of each item in <see cref="Refs"/>.</summary>
        public readonly int[]    Counts;

        public Node(Kind kind, long[] refs, int[] counts) { Kind = kind; Refs = refs; Counts = counts; }
    }

    internal string[] Regions   = Array.Empty<string>();
    internal Node[]   Rules     = Array.Empty<Node>();
    /// <summary>(from region, to region, rule) per entrance.</summary>
    internal (int From, int To, int Rule)[] Entrances = Array.Empty<(int, int, int)>();
    /// <summary>Location ID → (region, rule).</summary>
    internal Dictionary<long, (int Region, int Rule)> Locations = new();
    /// <summary>
    /// Item IDs that are progression in this seed. Every received copy of these is counted, and
    /// nothing else. Item flags can't decide it: the server sends starting inventory (location -2)
    /// and cheat-console items (location -1) with no flags at all.
    /// </summary>
    internal HashSet<long> Progression = new();

    public int LocationCount => Locations.Count;

    /// <summary>Parses the slot-data value. Null, with a warning, if absent or unreadable.</summary>
    public static LogicModel? Parse(object? raw)
    {
        if (raw is null) return null;
        try
        {
            var root = raw as JToken ?? JToken.FromObject(raw);
            int version = root.Value<int?>("v") ?? 0;
            if (version != SupportedVersion)
            {
                Logger.Warning($"[AP] Slot data 'logic' is version {version}; this mod reads " +
                               $"{SupportedVersion}. Map tracker logic disabled.");
                return null;
            }

            // A seed from an older build of the export lacks a key; say which, not "null source".
            foreach (var key in new[] { "regions", "rules", "entrances", "locations", "progression" })
            {
                if (root[key] == null)
                {
                    Logger.Warning($"[AP] Slot data 'logic' has no '{key}' — the seed was generated " +
                                   "with an older apworld. Map tracker logic disabled; regenerate.");
                    return null;
                }
            }

            var m = new LogicModel
            {
                Regions = root["regions"]!.Select(t => t.Value<string>()!).ToArray(),
            };

            var rules = (JArray)root["rules"]!;
            m.Rules = new Node[rules.Count];
            for (int i = 0; i < rules.Count; i++)
                m.Rules[i] = ParseNode((JArray)rules[i], rules.Count, m.Regions.Length);

            m.Entrances = root["entrances"]!
                .Select(e => (e[0]!.Value<int>(), e[1]!.Value<int>(), e[2]!.Value<int>()))
                .ToArray();
            foreach (var (from, to, rule) in m.Entrances)
                if (from >= m.Regions.Length || to >= m.Regions.Length || rule >= m.Rules.Length)
                    throw new FormatException("entrance index out of range");

            foreach (var prop in ((JObject)root["locations"]!).Properties())
            {
                if (!long.TryParse(prop.Name, out var id)) continue;
                int region = prop.Value[0]!.Value<int>(), rule = prop.Value[1]!.Value<int>();
                if (region >= m.Regions.Length || rule >= m.Rules.Length)
                    throw new FormatException($"location {id} index out of range");
                m.Locations[id] = (region, rule);
            }

            m.Progression = new HashSet<long>(root["progression"]!.Select(t => t.Value<long>()));
            return m;
        }
        catch (Exception ex)
        {
            Logger.Warning($"[AP] Could not read slot data 'logic' — map tracker logic disabled: {ex.Message}");
            return null;
        }
    }

    private static Node ParseNode(JArray a, int ruleCount, int regionCount)
    {
        string kind = a[0]!.Value<string>()!;
        switch (kind)
        {
            case "t": return new Node(Kind.True,  Array.Empty<long>(), Array.Empty<int>());
            case "f": return new Node(Kind.False, Array.Empty<long>(), Array.Empty<int>());
            case "all":
            case "any":
            {
                var pairs = (JArray)a[1]!;
                var ids = new long[pairs.Count];
                var counts = new int[pairs.Count];
                for (int i = 0; i < pairs.Count; i++)
                {
                    ids[i]    = pairs[i][0]!.Value<long>();
                    counts[i] = pairs[i][1]!.Value<int>();
                }
                return new Node(kind == "all" ? Kind.All : Kind.Any, ids, counts);
            }
            case "and":
            case "or":
            {
                var children = a[1]!.Select(c => c.Value<long>()).ToArray();
                if (children.Any(c => c < 0 || c >= ruleCount)) throw new FormatException("rule index out of range");
                return new Node(kind == "and" ? Kind.And : Kind.Or, children, Array.Empty<int>());
            }
            case "reach":
            {
                long region = a[1]!.Value<long>();
                if (region < 0 || region >= regionCount) throw new FormatException("region index out of range");
                return new Node(Kind.Reach, new[] { region }, Array.Empty<int>());
            }
            default:
                throw new FormatException($"unknown rule kind '{kind}'");
        }
    }
}

/// <summary>
/// Which unchecked locations are in logic, for the map tracker. Counts received copies of this
/// seed's progression items (the generator's state counts nothing else) from the session's item
/// history, and saves
/// them with the AP save so logic still shows offline. Main thread.
/// </summary>
public static class LogicTracker
{
    private static readonly Dictionary<long, int> _counts = new();
    private static readonly HashSet<int> _reached = new();
    private static readonly Dictionary<long, bool> _inLogic = new();

    // What the cached result was computed from; any change recomputes.
    private static LogicModel? _model;
    private static int _snapshotCount = -2;
    private static bool _fromSave;
    private static bool _saveBound;

    /// <summary>Bumped on every recompute, so callers can skip work when nothing changed.</summary>
    public static int Version { get; private set; }

    public static LogicModel? Model => Plugin.Instance.ApClient.SlotData?.Logic;

    /// <summary>True when this seed carries logic data for the tracker.</summary>
    public static bool HasLogic => Model != null;

    /// <summary>
    /// Recomputes if the slot data or the item history changed. Cheap when nothing did: one
    /// reference compare and one count read.
    /// </summary>
    public static void Update()
    {
        var model = Model;
        var snapshot = Plugin.Instance.ApClient.Session?.Items?.AllItemsReceived;
        int count = snapshot?.Count ?? -1;
        bool fromSave = snapshot == null;
        var save = Plugin.Instance.SaveManager;
        bool bound = save.IsSaveBound;
        if (model == _model && count == _snapshotCount && fromSave == _fromSave && bound == _saveBound) return;

        _model = model;
        _snapshotCount = count;
        _fromSave = fromSave;
        _saveBound = bound;
        _counts.Clear();
        _reached.Clear();
        _inLogic.Clear();
        Version++;
        if (model == null) return;

        if (snapshot != null)
        {
            for (int i = 0; i < snapshot.Count; i++)
            {
                long id = snapshot[i].ItemId;
                if (model.Progression.Contains(id))
                    _counts[id] = _counts.TryGetValue(id, out var n) ? n + 1 : 1;
            }
            // Only the live session's own save file may take its counts.
            if (save.HasActiveSession) save.SetProgressionCounts(_counts);
        }
        else
        {
            try
            {
                foreach (var kv in save.ProgressionCounts) _counts[kv.Key] = kv.Value;
            }
            catch (InvalidOperationException)
            {
                // The save was rebinding on the connection thread; read it again next call.
                _counts.Clear();
                MarkDirty();
            }
        }

        ComputeReached(model);
        foreach (var (id, (region, rule)) in model.Locations)
            _inLogic[id] = _reached.Contains(region) && Eval(model, rule);
    }

    /// <summary>In logic, out of logic, or null when this seed has no logic data for the location.</summary>
    public static bool? InLogic(long locationId)
    {
        Update();
        return _inLogic.TryGetValue(locationId, out var v) ? v : null;
    }

    /// <summary>Forgets the cached result (e.g. after the save binding changes).</summary>
    public static void MarkDirty() => _snapshotCount = -2;

    // ── Evaluation ──────────────────────────────────────────────────────────

    private static int Count(long itemId) => _counts.TryGetValue(itemId, out var n) ? n : 0;

    private static void ComputeReached(LogicModel m)
    {
        _reached.Add(0);   // the origin region
        bool changed = true;
        while (changed)
        {
            changed = false;
            foreach (var (from, to, rule) in m.Entrances)
            {
                if (_reached.Contains(from) && !_reached.Contains(to) && Eval(m, rule))
                {
                    _reached.Add(to);
                    changed = true;
                }
            }
        }
    }

    private static bool Eval(LogicModel m, int idx)
    {
        var n = m.Rules[idx];
        switch (n.Kind)
        {
            case LogicModel.Kind.True:  return true;
            case LogicModel.Kind.False: return false;
            case LogicModel.Kind.All:
                for (int i = 0; i < n.Refs.Length; i++) if (Count(n.Refs[i]) < n.Counts[i]) return false;
                return true;
            case LogicModel.Kind.Any:
                for (int i = 0; i < n.Refs.Length; i++) if (Count(n.Refs[i]) >= n.Counts[i]) return true;
                return false;
            case LogicModel.Kind.And:
                foreach (var c in n.Refs) if (!Eval(m, (int)c)) return false;
                return true;
            case LogicModel.Kind.Or:
                foreach (var c in n.Refs) if (Eval(m, (int)c)) return true;
                return false;
            case LogicModel.Kind.Reach:
                return _reached.Contains((int)n.Refs[0]);
            default:
                return false;
        }
    }

    // ── What's missing (tooltip) ────────────────────────────────────────────

    /// <summary>
    /// Items still needed to put a location in logic, as display strings — for a choice, the
    /// option needing the fewest. Empty when it is in logic or unknown.
    /// </summary>
    public static List<string> Missing(long locationId)
    {
        Update();
        var m = _model;
        var result = new List<string>();
        if (m == null || !m.Locations.TryGetValue(locationId, out var loc)) return result;

        var need = new Dictionary<long, int>();
        Merge(need, MissingRegion(m, loc.Region, new HashSet<int>()));
        Merge(need, MissingRule(m, loc.Rule, new HashSet<int>()));
        foreach (var (id, count) in need.OrderBy(kv => ItemName(kv.Key)))
        {
            string name = ItemName(id);
            result.Add(count > 1 ? $"{name} ({Count(id)}/{count})" : name);
        }
        return result;
    }

    private static string ItemName(long id) => ItemTable.Get(id)?.Name ?? $"Item {id}";

    /// <summary>Item → total count needed. Null when unsatisfiable (a False rule).</summary>
    private static Dictionary<long, int>? MissingRule(LogicModel m, int idx, HashSet<int> regionsSeen)
    {
        var n = m.Rules[idx];
        switch (n.Kind)
        {
            case LogicModel.Kind.True:  return new();
            case LogicModel.Kind.False: return null;
            case LogicModel.Kind.All:
            {
                var need = new Dictionary<long, int>();
                for (int i = 0; i < n.Refs.Length; i++)
                    if (Count(n.Refs[i]) < n.Counts[i]) need[n.Refs[i]] = n.Counts[i];
                return need;
            }
            case LogicModel.Kind.Any:
            {
                Dictionary<long, int>? best = null;
                for (int i = 0; i < n.Refs.Length; i++)
                {
                    if (Count(n.Refs[i]) >= n.Counts[i]) return new();
                    var option = new Dictionary<long, int> { [n.Refs[i]] = n.Counts[i] };
                    best = Smaller(best, option);
                }
                return best ?? new();
            }
            case LogicModel.Kind.And:
            {
                var need = new Dictionary<long, int>();
                foreach (var c in n.Refs)
                {
                    var part = MissingRule(m, (int)c, regionsSeen);
                    if (part == null) return null;
                    Merge(need, part);
                }
                return need;
            }
            case LogicModel.Kind.Or:
            {
                Dictionary<long, int>? best = null;
                foreach (var c in n.Refs) best = Smaller(best, MissingRule(m, (int)c, regionsSeen));
                return best;
            }
            case LogicModel.Kind.Reach:
                return MissingRegion(m, (int)n.Refs[0], regionsSeen);
            default:
                return null;
        }
    }

    /// <summary>The cheapest set of items that reaches a region, through any entrance.</summary>
    private static Dictionary<long, int>? MissingRegion(LogicModel m, int region, HashSet<int> seen)
    {
        if (_reached.Contains(region)) return new();
        if (!seen.Add(region)) return null;   // a cycle: no route this way
        Dictionary<long, int>? best = null;
        foreach (var (from, to, rule) in m.Entrances)
        {
            if (to != region) continue;
            var src = MissingRegion(m, from, new HashSet<int>(seen));
            if (src == null) continue;
            var own = MissingRule(m, rule, new HashSet<int>(seen));
            if (own == null) continue;
            Merge(src, own);
            best = Smaller(best, src);
        }
        return best;
    }

    private static void Merge(Dictionary<long, int> into, Dictionary<long, int>? from)
    {
        if (from == null) return;
        foreach (var (id, c) in from)
            into[id] = into.TryGetValue(id, out var have) ? Math.Max(have, c) : c;
    }

    private static Dictionary<long, int>? Smaller(Dictionary<long, int>? a, Dictionary<long, int>? b)
    {
        if (a == null) return b;
        if (b == null) return a;
        return Cost(b) < Cost(a) ? b : a;
    }

    private static int Cost(Dictionary<long, int> need)
    {
        int total = 0;
        foreach (var (id, c) in need) total += Math.Max(0, c - Count(id));
        return total;
    }

    // ── Diagnostics ─────────────────────────────────────────────────────────

    /// <summary>F9 dump: source of the counts, reachable regions, and every out-of-logic location.</summary>
    public static void LogState()
    {
        Update();
        var m = _model;
        if (m == null)
        {
            Logger.Info("[AP-Logic] No logic data — this seed's apworld does not export it, or no slot data is loaded.");
            return;
        }
        var save = Plugin.Instance.SaveManager;
        int open = 0, inLogic = 0;
        var outOfLogic = new List<string>();
        foreach (var (id, ok) in _inLogic)
        {
            if (save.IsChecked(id)) continue;
            open++;
            if (ok) { inLogic++; continue; }
            string name = LocationTable.GetById(id)?.Name ?? $"Location {id}";
            outOfLogic.Add($"{name} — needs {string.Join(", ", Missing(id))}");
        }
        string regions = string.Join(", ", _reached.OrderBy(r => r).Select(r => m.Regions[r]));
        Logger.Info(
            $"[AP-Logic] Counts from {(_fromSave ? "the AP save (offline)" : "the session")}: " +
            $"{_counts.Count} progression item type(s), {_counts.Values.Sum()} copies. " +
            $"{m.Rules.Length} rules, {m.Locations.Count} locations. Reached: {regions}. " +
            $"Unchecked: {open} — {inLogic} in logic, {open - inLogic} out.");
        foreach (var line in outOfLogic.OrderBy(s => s)) Logger.Info($"[AP-Logic]   {line}");
    }
}
