using Archipelago.MultiClient.Net.Enums;
using Il2CppMonomiPark.SlimeRancher.Shop.Runtime;
using SlimeRancher2AP.Data;
using SlimeRancher2AP.Patches.LocationPatches;

namespace SlimeRancher2AP.Archipelago;

/// <summary>
/// Hints the progression items a menu shows the player: checks on sale in the shop, the next craft
/// of each visible Fabricator upgrade, and the open expansion terminal. Always on. The hints are
/// real server hints that cost no points; the receiving player sees them too.
/// </summary>
/// <remarks>
/// The UI patches only report what was drawn. <see cref="Tick"/> resolves and sends one batch once
/// the menu settles. Nothing is kept while offline: reopening the menu online hints it then.
/// </remarks>
internal static class AutoHinter
{
    private const float SettleSeconds = 0.5f;

    private static readonly HashSet<long>   _locations = new();
    private static readonly HashSet<string> _upgrades  = new();
    private static ShopCategoryRuntime?     _shopCategory;
    private static float _sendAt = -1f;

    // Sent on this session. The server skips known hints, so this only saves repeat packets while
    // the hint list comes back; a new session starts over, in case the old socket lost a send.
    private static readonly HashSet<long> _requested = new();
    private static object? _requestedSession;

    /// <summary>A shop button was drawn. The whole category is on sale, scrolled into view or not.</summary>
    internal static void ShopCategoryShown(ShopCategoryRuntime? category)
    {
        if (category == null) return;
        _shopCategory = category;
        Schedule();
    }

    /// <summary>
    /// A Fabricator upgrade was drawn or crafted. Its craft is resolved when sending, so a craft
    /// just made moves on to the next tier.
    /// </summary>
    internal static void UpgradeShown(string? upgradeName)
    {
        // The one place besides FabricatorRevealPatch that may read this option: with it off, each
        // craft holds its own vanilla upgrade and there is nothing to hint.
        if (string.IsNullOrEmpty(upgradeName)) return;
        if (Plugin.Instance.ApClient.SlotData?.RandomizeFabricator != true) return;
        _upgrades.Add(upgradeName!);
        Schedule();
    }

    /// <summary>A menu showing exactly this check was opened.</summary>
    internal static void LocationShown(long locationId)
    {
        _locations.Add(locationId);
        Schedule();
    }

    // Unscaled: these menus pause the game.
    private static void Schedule() => _sendAt = UnityEngine.Time.unscaledTime + SettleSeconds;

    /// <summary>Main thread, every frame.</summary>
    internal static void Tick()
    {
        if (_sendAt < 0f || UnityEngine.Time.unscaledTime < _sendAt) return;

        var client = Plugin.Instance.ApClient;
        if (client.IsConnected && !client.IsScoutReady)
        {
            Schedule();   // the login scout says which items are progression
            return;
        }

        _sendAt = -1f;
        try
        {
            if (client.IsConnected && Plugin.Instance.ModEnabled && SaveGuard.IsSaveTrusted())
                Send(client);
        }
        catch (Exception ex)
        {
            Logger.Warning($"[AP-Hint] Auto-hint failed: {ex.Message}");
        }
        finally
        {
            _locations.Clear();
            _upgrades.Clear();
            _shopCategory = null;
        }
    }

    private static void Send(ArchipelagoClient client)
    {
        var session = client.Session!;
        if (!ReferenceEquals(session, _requestedSession))
        {
            _requested.Clear();
            _requestedSession = session;
        }

        var save = Plugin.Instance.SaveManager;
        AddShopCategory();
        foreach (var upgrade in _upgrades)
        {
            // Only the next tier: later ones are not shown until this one is crafted.
            var next = LocationTable.GetFabricatorCrafts(upgrade).FirstOrDefault(l => !save.IsChecked(l.Id));
            if (next != null) _locations.Add(next.Id);
        }

        // Checked on the server too: hinting a found location adds a pointless "(found)" hint.
        var found = new HashSet<long>(session.Locations.AllLocationsChecked);
        var ids = _locations.Where(id =>
                client.IsLocationInSeed(id)
                && !save.IsChecked(id) && !found.Contains(id)
                && !save.IsHinted(id)  && !_requested.Contains(id)
                && client.GetScoutedItem(id) is { } item
                && item.Flags.HasFlag(ItemFlags.Advancement)
                && !item.Flags.HasFlag(ItemFlags.Trap))
            .ToArray();
#if DEBUG
        // Otherwise a menu with nothing to hint looks the same in the log as a hook that never fired.
        Logger.Info($"[AP-Hint] {_locations.Count} check(s) shown, {ids.Length} to hint.");
#endif
        if (ids.Length == 0 || !client.SendHints(ids)) return;

        _requested.UnionWith(ids);
        Logger.Info($"[AP-Hint] Auto-hinted {ids.Length} progression location(s) of {_locations.Count} shown: " +
                    string.Join(", ", ids.Select(id => LocationTable.GetById(id)?.Name ?? id.ToString())));
    }

    private static void AddShopCategory()
    {
        // The game lists only what is on sale here, so zone-gated items are absent. By index: an
        // async load can change the list, and enumerating it then throws.
        var list = _shopCategory?._cachedItemList;
        if (list == null) return;
        for (int i = 0; i < list.Count; i++)
        {
            var info = ShopPatchState.GetActiveLocation(list[i]);
            // Closed catalog waves are normally filtered out of the list, but a rebuild that has
            // not been read yet still holds them.
            if (info != null && ShopCatalogHandler.IsUnlocked(info.Id)) _locations.Add(info.Id);
        }
    }
}
