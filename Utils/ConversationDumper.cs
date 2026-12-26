#if DEBUG
using Il2CppMonomiPark.SlimeRancher.Dialogue.CommStation;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppMonomiPark.SlimeRancher.Event.Query;
using Il2CppMonomiPark.SlimeRancher.UI.CommStation;
using SlimeRancher2AP.Data;
using UnityEngine;

namespace SlimeRancher2AP.Utils;

/// <summary>
/// Logs how the game picks a rancher's next call. Three layers gate a CommStation call: the rancher
/// (intro call, conditions, cooldown), its providers (conditions, cooldown, order), and the
/// conversation (conditions, skip conditions, cooldown). Gigi's calls come from projectors
/// (<c>ConversationUIActivator</c>), which stream with their zone — run it once per area.
/// </summary>
/// <remarks>Read-only: it never calls <c>GetConversation</c>, which may pick at random.</remarks>
internal static class ConversationDumper
{
    private static void Log(string line) => Logger.Info($"[AP-ConvSel] {line}");

    internal static void Dump()
    {
        if (SceneContext.Instance == null) { Log("Load a save first."); return; }

        var names = BuildGuidNames();
        double worldTime = 0;
        try { worldTime = SceneContext.Instance.TimeDirector.WorldTime(); } catch { /* informational */ }

        var ranchers = Resources.FindObjectsOfTypeAll<RancherDefinition>().OrderBy(r => r.name).ToList();
        Log($"===== CONVERSATION SELECTION ({ranchers.Count} rancher(s), world time {worldTime:F0}s) =====");
        foreach (var r in ranchers)
        {
            try { DumpRancher(r, names); }
            catch (Exception ex) { Log($"Rancher '{r.name}' failed: {ex.Message}"); }
        }
        DumpActivators(names);
        Log("===== CONVERSATION SELECTION END =====");
    }

    private static void DumpRancher(RancherDefinition r, Dictionary<string, string> names)
    {
        IEventDirector? events = null;
        try { events = r.EventDirector; } catch { /* conditions print without a verdict */ }

        var providers = r._conversationProviders;
        Log($"── {r.name}  available={Try(() => r.IsAvailable())}  shown={Try(() => r.IsShown())}  " +
            $"alert={Try(() => r.Alert())}  cooldown={r._cooldown}  onCooldown={Try(() => r.IsOnCooldown())}  " +
            $"providers={providers?.Count ?? 0}");
        if (r._introCall != null) DumpConversation("intro", r._introCall, events, names);
        Conditions("rancher conditions", r._globalConditions, events, names, "   ");
        if (providers == null) return;

        for (int p = 0; p < providers.Count; p++)
        {
            var provider = providers[p];
            if (provider == null) { Log($"   [prov {p}] NULL"); continue; }

            var list = provider.TryCast<ConversationListProvider>();
            if (list == null)
            {
                Log($"   [prov {p}] '{provider.name}' is not a ConversationListProvider: {provider.GetIl2CppType().FullName}");
                continue;
            }

            Log($"   [prov {p}] '{list.name}'  hasCall={Try(() => list.HasAvailableConversation())}  " +
                $"cooldown={list.cooldown}  onCooldown={Try(() => list.IsOnCooldown())}  " +
                $"random={list.random}  linear={list.linear}  calls={list.conversations?.Count ?? 0}");
            Conditions("provider conditions", list.providerConditions, events, names, "      ");
            if (list.conversations == null) continue;
            for (int c = 0; c < list.conversations.Count; c++)
                if (list.conversations[c] != null)
                    DumpConversation($"{c}", list.conversations[c], events, names);
        }
    }

    private static void DumpConversation(string index, FixedConversation c, IEventDirector? events,
                                         Dictionary<string, string> names)
    {
        bool mapped = LocationTable.TryGetByConversation(c.name, out var loc) && loc != null;
        Log($"      [{index}] {c.name}  played={Try(() => c.HasBeenPlayed())}  available={Try(() => c.IsAvailable())}  " +
            $"skip={Try(() => c.ShouldSkip())}  unique={c.unique}  cooldown={c.cooldown}  " +
            $"onCooldown={Try(() => c.IsOnCooldown())}  ap='{(mapped ? loc!.Name : "-")}'");
        Conditions("needs", c.conditions, events, names, "          ");
        Conditions("skipped when", c._skipConditions, events, names, "          ");
    }

    private static void DumpActivators(Dictionary<string, string> names)
    {
        IEventDirector? events = null;
        try { events = SceneContext.Instance.eventDirector.TryCast<IEventDirector>(); } catch { /* no verdicts */ }

        var found = Resources.FindObjectsOfTypeAll<ConversationUIActivator>()
            .Where(a => a != null && a.gameObject.scene.IsValid()).ToList();
        Log($"── {found.Count} projector(s) loaded here");
        foreach (var a in found)
        {
            try
            {
                Log($"   {WorldUtils.PositionKey(a.gameObject)}  object='{a.gameObject.name}'  " +
                    $"rancher='{a._rancher?.name}'  default='{a._defaultConversation?.name}'  " +
                    $"active={a.gameObject.activeInHierarchy}  offInPostGame={a._disableInPostGame}");
                Conditions("alert until", a._showAlertForDefaultUntilCondition, events, names, "      ");
                var alternates = a._alternateConversations;
                if (alternates == null) continue;
                for (int i = 0; i < alternates.Length; i++)
                {
                    var alt = alternates[i];
                    if (alt is null) continue;
                    Log($"      [alt {i}] '{alt.ConversationOptions?.name}'");
                    Conditions("used when", alt.EnabledCondition, events, names, "          ");
                }
            }
            catch (Exception ex) { Log($"   projector failed: {ex.Message}"); }
        }
    }

    private static void Conditions(string label, CompositeQueryComponent? query, IEventDirector? events,
                                   Dictionary<string, string> names, string indent)
    {
        var children = query?._children;
        if (query == null || children == null || children.Count == 0) return;
        string met = events == null ? "?" : Try(() => query.IsSatisfied(events));
        Log($"{indent}{label} ({query._operation}, met={met}):");
        LocationDumper.LogQueryChildren(Plugin.Instance.Log, children, indent + "  ", names);
    }

    private static string Try(Func<bool> read)
    {
        try { return read() ? "yes" : "no"; }
        catch (Exception ex) { return $"err:{ex.GetType().Name}"; }
    }

    /// <summary>Asset GUID → name, for the three kinds of conversation event a condition can name.</summary>
    private static Dictionary<string, string> BuildGuidNames()
    {
        var names = new Dictionary<string, string>(StringComparer.Ordinal);
        void Add(string? guid, string name) { if (!string.IsNullOrEmpty(guid)) names[guid!] = name; }

        foreach (var c in Resources.FindObjectsOfTypeAll<FixedConversation>())        Add(c.Guid, c.name);
        foreach (var p in Resources.FindObjectsOfTypeAll<ConversationListProvider>()) Add(p.Guid, $"provider {p.name}");
        foreach (var r in Resources.FindObjectsOfTypeAll<RancherDefinition>())        Add(r.Guid, $"rancher {r.name}");
        return names;
    }
}
#endif
