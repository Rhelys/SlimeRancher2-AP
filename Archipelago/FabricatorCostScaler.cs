using Il2CppMonomiPark.SlimeRancher.Economy;
using Il2CppMonomiPark.SlimeRancher.Player.Component;
using UnityEngine;

namespace SlimeRancher2AP.Archipelago;

/// <summary>
/// <c>fabricator_resource_cost</c> / <c>fabricator_newbucks_cost</c>: scales the plort/resource
/// amounts and the Newbucks price of every Fabricator recipe — each
/// <c>UpgradeDefinition</c> level's <c>_costs</c> and each <c>GadgetDefinition.CraftingCosts</c>.
/// </summary>
/// <remarks>
/// <para>A <c>PurchaseCost</c> keeps three lists: <c>_currencyCosts</c> (Newbucks),
/// <c>IdentCosts</c> (plorts, craft resources) and <c>ComponentCosts</c> (the upgrade
/// components — AP items). Only the first two are touched, so a component requirement can never
/// change. As a second guard, an ident cost whose type is an upgrade component's identifiable
/// type is skipped too.</para>
/// <para>Recipes are shared ScriptableObjects, not per-scene objects, so this can't scale on
/// Awake like the gordo and shadow-plort options. The vanilla amount of each entry is recorded
/// the first time it is seen and every pass sets <c>vanilla × percent</c>, so re-applying is
/// harmless. It re-applies when the percentages change (connect, offline restore, disconnect →
/// vanilla) and shortly after each scene change, in case the game reloaded an asset.</para>
/// <para><c>PurchaseCost</c> is a value type and its getter returns a boxed copy, but the copy
/// shares the asset's lists — writing into them changes the asset. No Harmony patch: the
/// Fabricator screen, its affordability check, the spend and the pinned-recipe HUD all read
/// these same lists.</para>
/// </remarks>
public static class FabricatorCostScaler
{
    private static int _appliedResource = 100;
    private static int _appliedNewbucks = 100;

    // Vanilla amounts, by (asset instance ID, level — -1 for a gadget, entry index).
    private static readonly Dictionary<(int, int, int), int> _origIdent    = new();
    private static readonly Dictionary<(int, int, int), int> _origCurrency = new();

    // Re-applies after a scene change: assets that streamed in late, or were reloaded vanilla.
    private static bool  _rescanPending  = false;
    private static float _nextRescan     = 0f;

    private static bool _warnedLayout = false;

    // Assets already set to the current percentages, by instance ID. A rescan skips them, so
    // it only pays for assets that loaded since. Cleared when the percentages change, since
    // every asset then needs rewriting.
    private static readonly HashSet<int> _done = new();
    // Found on the full pass and kept until the percentages change: each FindObjectsOfTypeAll
    // costs ~10 ms even on a ScriptableObject type (measured in game), and these never change.
    private static HashSet<string>? _componentIdents;

    /// <summary>Per-frame. Cheap unless the percentages changed or a rescan is due.</summary>
    public static void Tick()
    {
        int res = 100, nb = 100;
        if (Plugin.Instance.ModEnabled)
        {
            var sd = Plugin.Instance.ApClient?.SlotData;
            if (sd != null) { res = sd.FabricatorResourceCost; nb = sd.FabricatorNewbucksCost; }
        }

        if (res != _appliedResource || nb != _appliedNewbucks)
        {
            Apply(res, nb, log: true);
            return;
        }

        if (!_rescanPending || Time.unscaledTime < _nextRescan) return;
        _rescanPending = false;
        // Nothing has ever been scaled → nothing to restore or maintain.
        if (res == 100 && nb == 100 && _origIdent.Count == 0 && _origCurrency.Count == 0) return;
        Apply(res, nb, log: false);
    }

    /// <summary>
    /// Called on scene change: one gadget-only pass 2 s later. Measured in game: loading a save
    /// brings in 4 gadgets after the connect-time pass, all present by that first rescan; a
    /// second rescan 8 s later never found anything, and all 15 upgrades are present from the
    /// start. Each rescan is one ~10 ms <c>FindObjectsOfTypeAll</c>.
    /// </summary>
    public static void OnSceneChanged()
    {
        _rescanPending = true;
        _nextRescan    = Time.unscaledTime + 2f;
    }

    /// <param name="log">Full pass (percentages changed): upgrades too, and the summary line.
    /// A rescan does gadgets only.</param>
    private static void Apply(int resPct, int nbPct, bool log)
    {
        if (resPct != _appliedResource || nbPct != _appliedNewbucks)
        {
            _done.Clear();
            _componentIdents = null;
        }
        _appliedResource = resPct;
        _appliedNewbucks = nbPct;

        var sw = System.Diagnostics.Stopwatch.StartNew();
        double tComponents = 0, tUpgrades = 0, tFindGadgets = 0;
        int newAssets = 0, seenGadgets = 0;
        try
        {
            var componentIdents = _componentIdents ??= ComponentIdentNames();
            tComponents = sw.Elapsed.TotalMilliseconds;
            var seenLists       = new HashSet<IntPtr>();
            int idents = 0, prices = 0, upgrades = 0, gadgets = 0;

            var allUpgrades = log
                ? Resources.FindObjectsOfTypeAll<UpgradeDefinition>()
                : System.Array.Empty<UpgradeDefinition>();
            foreach (var def in allUpgrades)
            {
                var levels = def?._levels;
                if (levels == null) continue;
                int id = def!.GetInstanceID();
                if (!_done.Add(id)) continue;
                newAssets++;
                bool any = false;
                for (int lvl = 0; lvl < levels.Count; lvl++)
                {
                    var level = levels[lvl];
                    if (level is null) continue;
                    var (i, p) = Scale(level._costs, id, lvl, resPct, nbPct, componentIdents, seenLists,
                                       log ? $"{def.name}[{lvl}]" : null);
                    idents += i; prices += p;
                    any |= i + p > 0;
                }
                if (any) upgrades++;
            }

            tUpgrades = sw.Elapsed.TotalMilliseconds;
            var allGadgets = Resources.FindObjectsOfTypeAll<GadgetDefinition>();
            tFindGadgets = sw.Elapsed.TotalMilliseconds;
            foreach (var def in allGadgets)
            {
                if (def == null) continue;
                seenGadgets++;
                int gid = def.GetInstanceID();
                if (!_done.Add(gid)) continue;
                newAssets++;
                var (i, p) = Scale(def.CraftingCosts, gid, -1, resPct, nbPct,
                                   componentIdents, seenLists, null);
                idents += i; prices += p;
                if (i + p > 0) gadgets++;
            }

            if (log)
                Logger.Info(
                    $"[AP-FabCost] Fabricator costs set to resources {resPct}%, Newbucks {nbPct}%: " +
                    $"{idents} ingredient amount(s) and {prices} price(s) changed across " +
                    $"{upgrades} upgrade(s) and {gadgets} gadget(s)");

#if DEBUG
            Logger.Info(
                $"[AP-FabCost] {(log ? "Full pass" : "Rescan")}: {newAssets} new asset(s) of " +
                $"{seenGadgets} gadget(s); {sw.Elapsed.TotalMilliseconds:F1} ms total — components " +
                $"{tComponents:F1}, upgrades {tUpgrades - tComponents:F1}, find gadgets " +
                $"{tFindGadgets - tUpgrades:F1}, scale gadgets {sw.Elapsed.TotalMilliseconds - tFindGadgets:F1}");
#endif
        }
        catch (Exception ex)
        {
            Logger.Warning($"[AP-FabCost] Applying Fabricator cost scaling failed: {ex}");
        }
    }

    /// <summary>Sets one recipe's amounts from their vanilla values. Returns (idents, prices) changed.</summary>
    private static (int, int) Scale(
        PurchaseCost? cost, int assetId, int level, int resPct, int nbPct,
        HashSet<string> componentIdents, HashSet<IntPtr> seenLists, string? debugName)
    {
        if (cost is null) return (0, 0);
        int changedIdents = 0, changedPrices = 0;
#if DEBUG
        var notes = debugName != null ? new List<string>() : null;
#endif

        var idents = cost.IdentCosts;
        if (idents is not null && seenLists.Add(idents.Pointer))
        {
            for (int j = 0; j < idents.Count; j++)
            {
                var entry = idents[j];
                // `is null`, never `== null`: IdentCostEntry's interop operator== unboxes both
                // sides and throws a NullReferenceException on a null operand.
                if (entry is null) continue;
                var type = entry.IdentType;
                if (type != null && componentIdents.Contains(type.name)) continue;

                var key = (assetId, level, j);
                if (!_origIdent.TryGetValue(key, out int orig))
                    _origIdent[key] = orig = entry.Amount;

                int want = ScaleAmount(orig, resPct);
                if (entry.Amount == want) continue;

                if (!WriteIdentAmount(idents.Pointer, j, type, entry.Amount, want)) continue;
                changedIdents++;
#if DEBUG
                notes?.Add($"{type?.name ?? "?"} {orig}→{want}");
#endif
            }
        }

        var currencies = cost._currencyCosts;
        if (currencies is not null && seenLists.Add(currencies.Pointer))
        {
            for (int k = 0; k < currencies.Count; k++)
            {
                var entry = currencies[k];
                if (entry is null || !IsNewbucks(entry)) continue;

                var key = (assetId, level, k);
                if (!_origCurrency.TryGetValue(key, out int orig))
                    _origCurrency[key] = orig = entry._amount;

                int want = ScaleAmount(orig, nbPct);
                if (entry._amount == want) continue;

                entry._amount = want;
                changedPrices++;
#if DEBUG
                notes?.Add($"Newbucks {orig}→{want}");
#endif
            }
        }

#if DEBUG
        if (notes is { Count: > 0 })
            Logger.Info($"[AP-FabCost]   {debugName}: {string.Join(", ", notes)}");
#endif
        return (changedIdents, changedPrices);
    }

    // ── Direct element write ────────────────────────────────────────────────────────────────
    // The List<IdentCostEntry> indexer returns a boxed COPY, and assigning through it
    // (`idents[j] = entry`) does not store the struct — confirmed in game, it wrote garbage over
    // the element (IdentType null → "key cannot be null" errors, Amount → junk). So the Amount
    // field is written in place in the list's backing array, after checking that the computed
    // address holds the IdentType pointer and Amount the game reported for that element.

    private static bool   _layoutReady;
    private static bool   _layoutBroken;
    private static int    _elemSize, _amountOff, _identOff;

    private static bool EnsureLayout()
    {
        if (_layoutReady) return !_layoutBroken;
        _layoutReady = true;
        try
        {
            IntPtr klass = Il2CppInterop.Runtime.Il2CppClassPointerStore<IdentCostEntry>.NativeClassPtr;
            uint align = 0;
            _elemSize = Il2CppInterop.Runtime.IL2CPP.il2cpp_class_value_size(klass, ref align);
            // A value type's field offsets include the boxed-object header (klass + monitor).
            int header = 2 * IntPtr.Size;
            IntPtr amountField = Il2CppInterop.Runtime.IL2CPP.GetIl2CppField(klass, "Amount");
            IntPtr identField  = Il2CppInterop.Runtime.IL2CPP.GetIl2CppField(klass, "IdentType");
            if (klass == IntPtr.Zero || amountField == IntPtr.Zero || identField == IntPtr.Zero)
            {
                _layoutBroken = true;
                Logger.Warning("[AP-FabCost] IdentCostEntry fields not found — ingredient amounts stay vanilla");
                return false;
            }
            _amountOff = (int)Il2CppInterop.Runtime.IL2CPP.il2cpp_field_get_offset(amountField) - header;
            _identOff  = (int)Il2CppInterop.Runtime.IL2CPP.il2cpp_field_get_offset(identField) - header;
            _layoutBroken = _elemSize <= 0 || _amountOff < 0 || _identOff < 0
                            || _amountOff + 4 > _elemSize || _identOff + IntPtr.Size > _elemSize;
            Logger.Info($"[AP-FabCost] IdentCostEntry layout: size={_elemSize} " +
                        $"IdentType@{_identOff} Amount@{_amountOff}{(_layoutBroken ? " — UNUSABLE" : "")}");
        }
        catch (Exception ex)
        {
            _layoutBroken = true;
            Logger.Warning($"[AP-FabCost] Could not read IdentCostEntry layout: {ex}");
        }
        return !_layoutBroken;
    }

    /// <summary>Writes element <paramref name="index"/>'s Amount in place. False if anything fails to verify.</summary>
    private static bool WriteIdentAmount(IntPtr listPtr, int index, IdentifiableType? type, int expected, int value)
    {
        if (!EnsureLayout()) return false;
        try
        {
            IntPtr listClass = Il2CppInterop.Runtime.IL2CPP.il2cpp_object_get_class(listPtr);
            IntPtr itemsField = Il2CppInterop.Runtime.IL2CPP.GetIl2CppField(listClass, "_items");
            if (itemsField == IntPtr.Zero) return Refuse("List has no _items field");
            IntPtr array = System.Runtime.InteropServices.Marshal.ReadIntPtr(
                listPtr, (int)Il2CppInterop.Runtime.IL2CPP.il2cpp_field_get_offset(itemsField));
            if (array == IntPtr.Zero) return Refuse("backing array is null");
            if (index >= Il2CppInterop.Runtime.IL2CPP.il2cpp_array_length(array))
                return Refuse("index past the backing array");

            // Il2CppArray header: klass, monitor, bounds, max_length.
            IntPtr elem = array + 4 * IntPtr.Size + index * _elemSize;

            IntPtr typePtr = type is null ? IntPtr.Zero : type.Pointer;
            if (System.Runtime.InteropServices.Marshal.ReadIntPtr(elem, _identOff) != typePtr)
                return Refuse("IdentType at the computed address does not match");
            if (System.Runtime.InteropServices.Marshal.ReadInt32(elem, _amountOff) != expected)
                return Refuse("Amount at the computed address does not match");

            System.Runtime.InteropServices.Marshal.WriteInt32(elem, _amountOff, value);
            return true;
        }
        catch (Exception ex)
        {
            return Refuse(ex.Message);
        }
    }

    private static bool Refuse(string why)
    {
        if (!_warnedLayout)
        {
            _warnedLayout = true;
            Logger.Warning($"[AP-FabCost] Ingredient amount left unscaled: {why}");
        }
        return false;
    }

    private static int ScaleAmount(int vanilla, int pct)
        => vanilla <= 0 || pct == 100
            ? vanilla
            : Math.Max(1, (int)Math.Ceiling(vanilla * pct / 100.0));

    // A null currency resolves to Newbucks (GetCurrencyOrDefault).
    private static bool IsNewbucks(CurrencyCostEntry entry)
    {
        var currency = entry._currency;
        return currency == null
            || currency.name.Contains("Newbucks", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Identifiable-type names of every upgrade component — never scaled.</summary>
    private static HashSet<string> ComponentIdentNames()
    {
        var names = new HashSet<string>();
        foreach (var comp in Resources.FindObjectsOfTypeAll<UpgradeComponent>())
        {
            if (comp == null) continue;
            names.Add(comp.name);
            try
            {
                if (comp.TryGetIdentifiableType(out var ident) && ident != null)
                    names.Add(ident.name);
            }
            catch { /* name alone still guards */ }
        }
        return names;
    }
}
