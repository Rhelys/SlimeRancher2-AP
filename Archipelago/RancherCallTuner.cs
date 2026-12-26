using Il2CppMonomiPark.SlimeRancher.Dialogue.CommStation;
using Il2CppMonomiPark.SlimeRancher.Event.Query;
using UnityEngine;

namespace SlimeRancher2AP.Archipelago;

/// <summary>
/// CommStation calls: <c>conversation_wait_time</c> scales every wait between them, and
/// <c>progressive_rancher_contact</c> holds back each rancher's intro call until its copy arrives.
/// </summary>
/// <remarks>
/// <para>Both work by editing the numbers in the game's own call conditions, with no Harmony
/// patch. Every list of calls a rancher has waits, directly or through a story call, on their
/// intro call — so a rancher whose intro cannot be met is simply one the player has not met yet,
/// a state the game handles. Never lock by refusing <c>ShowConversation</c>: that opens an empty
/// dialogue and softlocks.</para>
/// <para>The definitions are shared ScriptableObjects. Each vanilla number is recorded the first
/// time it is seen and every pass writes <c>vanilla × percent</c>, so re-applying is harmless.
/// It re-applies when a setting or the held count changes, on disconnect (back to vanilla), and
/// after each scene change in case the game reloaded an asset.</para>
/// </remarks>
public static class RancherCallTuner
{
    /// <summary>Intro call names, in the order the copies unlock them (the apworld's RANCHER_CONTACT_ORDER).</summary>
    private static readonly (string Rancher, string IntroCall)[] Order =
    {
        ("Viktor", "ViktorIntroCall"),
        ("Mochi",  "MochiIntroCall"),
        ("Ogden",  "OgdenIntroCall"),
        ("Thora",  "ThoraIntroCall"),
        ("BOb",    "BObGift1Intro"),
    };

    // Unreachable values for a locked intro call: ~27,000 in-game years, and an event count.
    private const double LockedDays  = 1e7;
    private const int    LockedCount = int.MaxValue;

    // ── Held copies ─────────────────────────────────────────────────────────────────────────

    private static int  _cachedSnapshot;
    private static bool _countDirty = true;

    public static void MarkDirty() => _countDirty = true;

    public static void Reset()
    {
        _cachedSnapshot = 0;
        _countDirty     = true;
    }

    /// <summary>True when this seed locks the ranchers' calls (<c>progressive_rancher_contact</c>).</summary>
    public static bool IsActive => Plugin.Instance.ApClient.SlotData?.ProgressiveRancherContact ?? false;

    /// <summary>Contact copies in a seed that has them: one per rancher.</summary>
    public static int Total => Order.Length;

    /// <summary>
    /// Copies the player holds: the larger of the server snapshot and the persisted count, since
    /// the snapshot reads 0 offline.
    /// </summary>
    public static int Held
    {
        get
        {
            if (_countDirty)
            {
                var snapshot = Plugin.Instance.ApClient.Session?.Items?.AllItemsReceived;
                if (snapshot != null)   // else stay dirty — retry once a session exists
                {
                    int count = 0;
                    for (int i = 0; i < snapshot.Count; i++)
                        if (snapshot[i].ItemId == Data.ItemTable.ProgressiveRancherContact) count++;
                    _cachedSnapshot = count;
                    _countDirty     = false;
                }
            }
            return Math.Max(_cachedSnapshot, Plugin.Instance.SaveManager.RancherContactsHeld);
        }
    }

    /// <summary>The rancher that copy number <paramref name="copy"/> (from 1) unlocks, or null.</summary>
    public static string? RancherForCopy(int copy)
        => copy >= 1 && copy <= Order.Length ? Order[copy - 1].Rancher : null;

    // ── Applying ────────────────────────────────────────────────────────────────────────────

    private static int _appliedPct      = 100;
    private static int _appliedUnlocked = Order.Length;   // ranchers allowed to call
    private static int   _rescansLeft;
    private static float _nextRescan;

    // Vanilla numbers, by "assetInstanceId/path within it".
    private static readonly Dictionary<string, double> _vanilla = new();

    /// <summary>Per-frame. Cheap unless something changed or a rescan is due.</summary>
    public static void Tick()
    {
        int pct = 100, unlocked = Order.Length;
        if (Plugin.Instance.ModEnabled && Plugin.Instance.ApClient?.SlotData is { } sd)
        {
            pct = sd.ConversationWaitTime;
            if (sd.ProgressiveRancherContact) unlocked = Math.Min(Held, Order.Length);
        }

        if (pct != _appliedPct || unlocked != _appliedUnlocked)
        {
            Apply(pct, unlocked, log: true);
            return;
        }

        if (_rescansLeft <= 0 || Time.unscaledTime < _nextRescan) return;
        _rescansLeft--;
        _nextRescan = Time.unscaledTime + 3f;
        if (pct == 100 && unlocked == Order.Length && _vanilla.Count == 0) return;   // never touched
        Apply(pct, unlocked, log: false);
    }

    /// <summary>Scene change: one pass right away (a lock must beat the first look at the station), one 3 s later.</summary>
    public static void OnSceneChanged()
    {
        _rescansLeft = 2;
        _nextRescan  = 0f;
    }

    private static void Apply(int pct, int unlocked, bool log)
    {
        _appliedPct      = pct;
        _appliedUnlocked = unlocked;
        try
        {
            var pass = new Pass(pct / 100.0, unlocked);
            var ranchers = Resources.FindObjectsOfTypeAll<RancherDefinition>();
            foreach (var r in ranchers) pass.Rancher(r);

            if (log || pass.Changed > 0)
                Logger.Info(
                    $"[AP-Calls] Waits {pct}%, {unlocked}/{Order.Length} ranchers can call: " +
                    $"{pass.Changed} value(s) changed across {ranchers.Length} rancher definition(s), " +
                    $"{pass.IntrosSeen}/{Order.Length} intro call(s) found");
        }
        catch (Exception ex)
        {
            Logger.Warning($"[AP-Calls] Applying call settings failed: {ex}");
        }
    }

    /// <summary>One walk over the definitions. Assets shared between ranchers are visited once.</summary>
    private sealed class Pass
    {
        private readonly double _scale;
        private readonly int    _unlocked;
        private readonly HashSet<int> _seen = new();

        internal int Changed;
        internal int IntrosSeen;

        internal Pass(double scale, int unlocked) { _scale = scale; _unlocked = unlocked; }

        internal void Rancher(RancherDefinition r)
        {
            if (r == null || !_seen.Add(r.GetInstanceID())) return;
            string id = r.GetInstanceID().ToString();
            float cooldown = Scaled($"{id}/cooldown", r._cooldown);
            if (cooldown != r._cooldown) { r._cooldown = cooldown; Changed++; }
            Conditions(r._globalConditions, $"{id}/global", locked: false);
            Conversation(r._introCall);

            var providers = r._conversationProviders;
            if (providers == null) return;
            for (int p = 0; p < providers.Count; p++)
            {
                var list = providers[p]?.TryCast<ConversationListProvider>();
                if (list == null || !_seen.Add(list.GetInstanceID())) continue;
                string lid = list.GetInstanceID().ToString();
                float wait = Scaled($"{lid}/cooldown", list.cooldown);
                if (wait != list.cooldown) { list.cooldown = wait; Changed++; }
                Conditions(list.providerConditions, $"{lid}/conditions", locked: false);

                var calls = list.conversations;
                if (calls == null) continue;
                for (int c = 0; c < calls.Count; c++) Conversation(calls[c]);
            }
        }

        private void Conversation(FixedConversation? c)
        {
            if (c == null || !_seen.Add(c.GetInstanceID())) return;
            string id = c.GetInstanceID().ToString();
            float cooldown = Scaled($"{id}/cooldown", c.cooldown);
            if (cooldown != c.cooldown) { c.cooldown = cooldown; Changed++; }

            string name = c.name;
            int intro = Array.FindIndex(Order, o => o.IntroCall == name);
            if (intro >= 0) IntrosSeen++;
            Conditions(c.conditions, $"{id}/conditions", locked: intro >= _unlocked);
        }

        private void Conditions(CompositeQueryComponent? query, string path, bool locked)
        {
            var children = query?._children;
            if (children == null) return;
            for (int i = 0; i < children.Count; i++)
            {
                var child = children[i];
                if (child == null) continue;
                string key = $"{path}/{i}";

                if (child.TryCast<CompositeQueryComponent>() is { } nested)
                    Conditions(nested, key, locked);
                else if (child.TryCast<GameTimeSinceEventComponent>() is { } wait)
                {
                    double vanilla = Vanilla(key, wait._daysSinceEvent);
                    double want    = locked ? LockedDays : vanilla * _scale;
                    if (wait._daysSinceEvent != want) { wait._daysSinceEvent = want; Changed++; }
                }
                else if (child.TryCast<GameEventQueryComponent>() is { } evt)
                {
                    int vanilla = (int)Vanilla(key, evt.Count);
                    int want    = locked ? LockedCount : vanilla;
                    if (evt.Count != want) { evt.Count = want; Changed++; }
                }
            }
        }

        private float Scaled(string key, float current) => (float)(Vanilla(key, current) * _scale);

        private static double Vanilla(string key, double current)
        {
            if (!_vanilla.TryGetValue(key, out double value)) _vanilla[key] = value = current;
            return value;
        }
    }
}
