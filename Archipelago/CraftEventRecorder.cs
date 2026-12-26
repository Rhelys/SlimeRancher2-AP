using Il2CppMonomiPark.SlimeRancher.Event;
using SlimeRancher2AP.Data;
using UnityEngine;

namespace SlimeRancher2AP.Archipelago;

/// <summary>
/// Records the game's own "upgrade purchased" event for each Fabricator craft. The game does that
/// as part of granting the upgrade, which AP blocks (<c>FabricatorUpgradeBlockPatch</c>), so
/// without this the event never exists and "Viktor: Gadget Introduction", which waits on the
/// Resource Harvester's, can never be offered.
/// </summary>
/// <remarks>
/// The event record is part of the save. Its count is the number of tiers bought, so each call
/// raises only what is missing against the craft checks sent, and repeating it is harmless.
/// </remarks>
public static class CraftEventRecorder
{
    // The event's key, as stored in save files. Its data key is UpgradeDefinition.UniqueId.
    private const string EventKey = "vacUpgradePurchased";

    // Well after the spawn: raising before the save's records are restored would be overwritten.
    private const float CatchUpDelay = 5f;

    private static float _nextPoll;
    private static float _catchUpAt = -1f;
    private static bool  _caughtUp;

    /// <summary>
    /// Once per save load, a few seconds after the player spawns: records crafts that have no
    /// event yet (made before this fix, or checked by the server).
    /// </summary>
    public static void Tick()
    {
        float now = Time.unscaledTime;
        if (now < _nextPoll) return;
        _nextPoll = now + 1f;

        if (SceneContext.Instance?.Player == null) { _caughtUp = false; _catchUpAt = -1f; return; }
        if (_caughtUp) return;
        if (_catchUpAt < 0f) { _catchUpAt = now + CatchUpDelay; return; }
        if (now < _catchUpAt || !Plugin.Instance.ModEnabled || !SaveGuard.IsSaveTrusted()) return;

        _caughtUp = true;
        CatchUp();
    }

    private static void CatchUp()
    {
        try
        {
            var crafted = LocationTable.All
                .Where(l => l.Type == LocationType.FabricatorCraft && l.EntryName != null
                            && Plugin.Instance.SaveManager.IsChecked(l.Id))
                .Select(l => l.EntryName!)
                .ToHashSet();
            if (crafted.Count == 0) return;

            var producer = Resources.FindObjectsOfTypeAll<UpgradeEventProducer>()
                .FirstOrDefault(p => p != null && p.KeyPrefix == EventKey);
            if (producer == null)
            {
                Logger.Warning($"[AP] Craft events: no '{EventKey}' producer loaded — earlier crafts not recorded");
                return;
            }

            foreach (var def in Resources.FindObjectsOfTypeAll<UpgradeDefinition>())
                if (def != null && crafted.Contains(def.name))
                    Record(def, producer);
        }
        catch (Exception ex)
        {
            Logger.Warning($"[AP] Craft events: catch-up failed: {ex}");
        }
    }

    /// <summary>Brings the upgrade's event count up to the number of its craft checks sent.</summary>
    public static void Record(UpgradeDefinition? def, UpgradeEventProducer? producer)
    {
        if (def == null) return;
        try
        {
            var director  = SceneContext.Instance?.eventDirector;
            var gameEvent = producer == null ? null : producer.GetEventForData(def);
            if (director == null || gameEvent == null)
            {
                Logger.Warning($"[AP] Craft events: '{def.name}' not recorded (director={director != null}, producer={producer != null})");
                return;
            }

            int crafts   = LocationTable.GetFabricatorCrafts(def.name).Count(l => Plugin.Instance.SaveManager.IsChecked(l.Id));
            int recorded = director.GetRecordEntryForEvent(gameEvent)?.count ?? 0;
            if (recorded >= crafts) return;

            director.RaiseEvent(gameEvent, crafts - recorded);
            Logger.Info(
                $"[AP] Craft events: recorded '{def.name}' ({gameEvent.EventKey} {gameEvent.DataKey}) " +
                $"{recorded} → {director.GetRecordEntryForEvent(gameEvent)?.count ?? 0}, wanted {crafts}");
        }
        catch (Exception ex)
        {
            Logger.Warning($"[AP] Craft events: recording '{def.name}' failed: {ex}");
        }
    }
}
