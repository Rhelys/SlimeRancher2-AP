using HarmonyLib;
using Il2CppMonomiPark.SlimeRancher;
using SlimeRancher2AP.Archipelago;
using SlimeRancher2AP.Data;

namespace SlimeRancher2AP.Patches.PlayerPatches;

/// <summary>
/// Forwards Prismacore room states to GoalHandler (POST_FIGHT wins), and sends the Gigi checks the
/// player can no longer get.
/// </summary>
[HarmonyPatch(typeof(CoreRoomController), nameof(CoreRoomController.UpdateState))]
internal static class CoreRoomControllerPatch
{
    private static void Postfix(CoreRoomController.CoreRoomState state)
    {
#if DEBUG
        SlimeRancher2AP.Utils.DebugTrace.Once("CoreRoomControllerPatch.Postfix — first entry");
#endif
        if (!Plugin.Instance.ModEnabled) return;
        GoalHandler.OnCoreRoomStateChanged(state);
        if (state == CoreRoomController.CoreRoomState.POST_FIGHT) SendMissedGigiChecks();
    }

    /// <summary>
    /// Most of Gigi's projectors shut down after the ending (<c>_disableInPostGame</c>), and with
    /// any goal but the fight the seed goes on, so a talk skipped until then would be lost.
    /// Also runs when a finished save loads; <c>SendCheck</c> ignores repeats.
    /// </summary>
    private static void SendMissedGigiChecks()
    {
        var client = Plugin.Instance.ApClient;
        if (client?.SlotData?.RandomizeGigiConversations != true) return;
        foreach (var talk in LocationTable.GigiConversations)
        {
            if (Plugin.Instance.SaveManager.IsChecked(talk.Id)) continue;
            Logger.Info($"[AP-Conv] Prismacore stabilized — sending missed check '{talk.Name}'");
            client.SendCheck(talk.Id);
        }
    }
}
