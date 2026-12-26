using System.Collections.Concurrent;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.Models;

namespace SlimeRancher2AP.Archipelago;

/// <summary>
/// Follows the server's hint list for this slot and records which locations in this world have
/// been hinted, for the map tracker. Hints are persisted in the AP save, so they show offline.
///
/// The library raises hint updates on its network thread; they are queued here and written to
/// the save on the main thread by <see cref="Tick"/>. Both server requests it makes (SetNotify
/// and Get) go through <c>SendPacketAsync</c> and are never waited on, so a dead socket cannot
/// hang the caller (see "Never send synchronously" in CLAUDE.md).
/// </summary>
public static class HintTracker
{
    private static readonly ConcurrentQueue<long> _incoming = new();

    /// <summary>
    /// Subscribes to <paramref name="session"/>'s hints. Call once per installed session — after
    /// login and after each reconnect. A dead session's subscription simply never fires again.
    /// </summary>
    public static void Start(ArchipelagoSession session)
    {
        try
        {
            int slot = session.ConnectionInfo.Slot;
            void OnHints(Hint[]? hints)
            {
                if (hints == null) return;
                // The list holds hints this slot finds AND hints it receives; only the former
                // are locations in this world.
                foreach (var h in hints)
                    if (h != null && h.FindingPlayer == slot) _incoming.Enqueue(h.LocationId);
            }

            // Fetch the current list ourselves rather than via retrieveCurrentlyUnlockedHints:
            // the library's continuation reads t.Result unguarded and throws if the Get faults.
            session.DataStorage.TrackHints(OnHints, retrieveCurrentlyUnlockedHints: false);
            session.DataStorage.GetHintsAsync().ContinueWith(t =>
            {
                if (t.Status == TaskStatus.RanToCompletion) OnHints(t.Result);
                else Logger.Warning($"[AP] Hint fetch failed: {t.Exception?.GetBaseException().Message ?? t.Status.ToString()}");
            });
        }
        catch (Exception ex)
        {
            Logger.Warning($"[AP] Hint tracking could not start: {ex.Message}");
        }
    }

    /// <summary>Writes queued hints into the bound save. Main thread, every frame.</summary>
    public static void Tick()
    {
        if (_incoming.IsEmpty) return;
        var save = Plugin.Instance?.SaveManager;
        if (save == null || !save.IsSaveBound) return;   // keep them until a save is bound

        int before = save.HintedCount;
        while (_incoming.TryDequeue(out var id)) save.MarkHinted(id);
        int added = save.HintedCount - before;
        if (added > 0) Logger.Info($"[AP] Hints: {added} new hinted location(s) in this world ({save.HintedCount} total).");
    }
}
