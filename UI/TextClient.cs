using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Helpers;
using Archipelago.MultiClient.Net.MessageLog.Messages;
using Hint = Archipelago.MultiClient.Net.Models.Hint;
using Il2CppMonomiPark.SlimeRancher.UI;
using Il2CppMonomiPark.SlimeRancher.UI.Pause;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace SlimeRancher2AP.UI;

/// <summary>
/// The "Archipelago" pause-menu entry. Injected into IL2CPP so the game's own pause list can
/// hold it: the list binds the entry and calls <see cref="InvokeBehavior"/> on submit, through
/// the vtable, with no Harmony patch.
/// </summary>
public class ApPauseItemModel : PauseItemModel
{
    public ApPauseItemModel(IntPtr ptr) : base(ptr) { }

    public override void InvokeBehavior()
    {
        try
        {
            Logger.Info("[AP-Text] Pause entry submitted.");
            TextClient.Open();
        }
        catch (Exception ex) { Logger.Warning($"[AP-Text] Opening the client failed: {ex}"); }
    }

    /// <summary>Called by the game while it builds the pause menu, so it also marks the opening.</summary>
    public override bool DisplayItem()
    {
        try { PauseMenuGoalDisplay.OnMenuOpening(); TextClient.OnMenuOpening(); }
        catch (Exception ex) { Logger.Warning($"[AP-Text] Pause menu opening hook failed: {ex.Message}"); }
        return Plugin.Instance?.ModEnabled == true;
    }
}

/// <summary>
/// In-game Archipelago text client, opened from the pause menu (in-game only — the title
/// screen has no pause menu).
///
/// The log shows the server's message feed (chat, item sends, hints, joins), coloured as the
/// server marks it, and is kept while the panel is closed. Enter sends the line as a Say packet —
/// chat, or a server command such as <c>!hint</c>. Lines starting with <c>/</c> are local
/// commands.
/// </summary>
public static class TextClient
{
    private const string Tag = "[AP-Text]";
    private const string EntryLabel = "ARCHIPELAGO";

    // ── Pause entry injection ────────────────────────────────────────────────

    private static ApPauseItemModel? _model;
    /// <summary>
    /// Keeps the model's label alive; the wrapper is a strong handle. ClassInjector never marks an
    /// injected class as having references, so the GC doesn't see the model's own field: the label
    /// was collected, its memory reused, and the entry read "Thank you, Beatrix..." (2026-12-26).
    /// </summary>
    private static LocalizedString? _modelLabel;
    private static PauseItemModelList? _list;   // the asset holding our entry
    private static int   _scannedVersion = -1;
    private static float _nextScan;

    private static ApPauseItemModel? Model
    {
        get
        {
            if (_model != null) return _model;
            var m = ScriptableObject.CreateInstance<ApPauseItemModel>();
            m.name  = "APPauseItem";
            _modelLabel = new LocalizedString();  // empty: the view holder's text is written directly
            m.label = _modelLabel;
            m.shouldPlayCueOnSubmit = true;
            m.hideFlags |= HideFlags.DontUnloadUnusedAsset;
            _model = m;
            return m;
        }
    }

    /// <summary>Puts the entry in every pause list asset and every idle pause root.</summary>
    private static void TryInject()
    {
        int version = Utils.SceneSetWatcher.Version;
        float now   = Time.unscaledTime;
        if (version == _scannedVersion || now < _nextScan) return;
        _nextScan = now + 1f;
        if (SceneContext.Instance == null) return;   // title screen: no pause menu

        var model = Model;
        if (model == null) return;

        // The asset outlives scene changes; skip the scans while it still holds the entry.
        if (_list != null && _list.items != null && Contains(_list.items, model))
        {
            _scannedVersion = version;
            return;
        }

        int listsTouched = 0, listsFound = 0;
        foreach (var list in Resources.FindObjectsOfTypeAll<PauseItemModelList>())
        {
            if (list == null || list.items == null) continue;
            listsFound++;
            if (InsertInto(list.items, model)) listsTouched++;
            _list = list;
        }
        if (listsFound == 0) return;                 // assets not loaded yet: retry in 1 s

        // A root that already ran Awake has filtered its own copy; add to that too, but only
        // while it is closed — changing a bound list under an open menu corrupts its views.
        int rootsTouched = 0;
        foreach (var root in Resources.FindObjectsOfTypeAll<PauseMenuRoot>())
        {
            if (root == null || !root.gameObject.scene.IsValid()) continue;
            if (root.gameObject.activeInHierarchy) continue;
            var items = root._pausedItems;
            if (items != null && InsertInto(items, model)) rootsTouched++;
        }

        _scannedVersion = version;
        Logger.Info($"{Tag} Pause entry: {listsFound} list asset(s), inserted into {listsTouched}; "
                    + $"{rootsTouched} idle root list(s) updated.");
    }

    private static bool Contains(Il2CppSystem.Collections.Generic.List<PauseItemModel> items, PauseItemModel model)
    {
        for (int i = 0; i < items.Count; i++)
            if (items[i] != null && items[i].Pointer == model.Pointer) return true;
        return false;
    }

    /// <summary>Inserts after the Options entry (or before the last entry). False if present.</summary>
    private static bool InsertInto(Il2CppSystem.Collections.Generic.List<PauseItemModel> items,
                                   ApPauseItemModel model)
    {
        int at = -1;
        for (int i = 0; i < items.Count; i++)
        {
            var it = items[i];
            if (it == null) continue;
            if (it.Pointer == model.Pointer) return false;
            if (it.TryCast<OptionsPauseItemModel>() != null) at = i + 1;
        }
        if (at < 0) at = Math.Max(0, items.Count - 1);
        items.Insert(at, model);
        return true;
    }

    // The pause menu's buttons, found once per scene. Cheap to walk every frame (about 8).
    private static PauseMenuButton[]? _buttons;
    private static float _nextButtonScan;
    private static float _buttonScanBackoff = 1f;
    private static float _openingUntil;

    /// <summary>The game is building the pause menu: look for its buttons at once.</summary>
    internal static void OnMenuOpening()
    {
        _openingUntil      = Time.unscaledTime + 2f;
        _nextButtonScan    = 0f;
        _buttonScanBackoff = 1f;
    }
    private static bool  _labelWarned;
    // Each button's LocalizeStringEvent we froze, so it can be thawed if the button is rebound.
    private static readonly HashSet<IntPtr> _frozen = new();

    /// <summary>
    /// Writes the entry's label every frame the pause menu is visible. Our entry has an empty
    /// string reference, so its button would show the prefab's placeholder ("Label"). The
    /// button's LocalizeStringEvent is disabled so localization can't overwrite our text.
    /// </summary>
    /// <remarks>
    /// This doesn't wait for <c>PauseMenuGoalDisplay.CachedRoot</c>: that is found by a scan
    /// that backs off, and a quick pause could show "Label" for seconds. The buttons are found
    /// directly (only while paused, since the scan is costly) and kept for the scene.
    /// <c>PauseItemViewHolder</c> doesn't exist in the scene (confirmed in game), and there is
    /// no reliable way to read a button's model, so a button is ours if its string reference
    /// is empty or it still shows the placeholder.
    /// </remarks>
    private static void TickPauseLabel()
    {
        if (_buttons == null || !ButtonsAlive())
        {
            _buttons = null;
            float now = Time.unscaledTime;
            if (now < _nextButtonScan || !PauseMenuGoalDisplay.IsGamePaused()) return;
            // Every other paused screen (conversations, shop, Fabricator) has no buttons to find,
            // so without the opening signal the costly scan backs off.
            if (now < _openingUntil) _nextButtonScan = now + 0.2f;
            else
            {
                _nextButtonScan    = now + _buttonScanBackoff;
                _buttonScanBackoff = Math.Min(_buttonScanBackoff * 2f, 8f);
            }

            var found = new List<PauseMenuButton>();
            foreach (var b in Resources.FindObjectsOfTypeAll<PauseMenuButton>())
                if (b != null && b.gameObject.scene.IsValid()) found.Add(b);
            if (found.Count == 0) return;
            _buttons = found.ToArray();
        }

        bool anyVisible = false, labelled = false;
        foreach (var b in _buttons)
        {
            if (!b.gameObject.activeInHierarchy) continue;
            anyVisible = true;

            var ev = b._label;
            if (ev == null) continue;
            var tmp = ev.GetComponent<TextMeshProUGUI>();
            if (tmp == null) continue;

            bool ours;
            try { ours = ev.StringReference == null || ev.StringReference.IsEmpty; }
            catch { ours = false; }
            string t = tmp.text ?? "";
            if (!ours) ours = t.Trim().Equals("Label", StringComparison.OrdinalIgnoreCase);

            if (ours)
            {
                if (ev.enabled) ev.enabled = false;     // freeze localization, then write
                _frozen.Add(ev.Pointer);
                if (t != EntryLabel) tmp.text = EntryLabel;
                labelled = true;
            }
            else if (_frozen.Remove(ev.Pointer))
            {
                ev.enabled = true;                      // rebound to a vanilla entry: thaw
                ev.RefreshString();
            }
        }

        // The bed's sleep menu uses PauseMenuButton too (seen in game 2026-12-26), so the known
        // buttons may be its own: while the pause menu opens, look again until our entry turns up.
        if (_openingUntil <= 0f) return;
        if (labelled) _openingUntil = 0f;
        else if (Time.unscaledTime < _openingUntil) _buttons = null;
        else
        {
            _openingUntil = 0f;
            if (!anyVisible || _labelWarned || !PauseMenuGoalDisplay.IsGamePaused()) return;
            _labelWarned = true;
            var texts = _buttons.Select(b => $"'{b._label?.GetComponent<TextMeshProUGUI>()?.text}'{(b.gameObject.activeInHierarchy ? "" : " (hidden)")}");
            Logger.Warning($"{Tag} Pause entry label not found among {_buttons.Length} pause button(s): {string.Join(", ", texts)}");
        }
    }

    private static bool ButtonsAlive()
    {
        foreach (var b in _buttons!)
            if (b == null) return false;
        return true;
    }

    // ── Message feed ─────────────────────────────────────────────────────────

    // Formatted lines from the network thread, drained into the log on the main thread.
    private static readonly ConcurrentQueue<string> _incoming = new();
    private static ArchipelagoSession? _feedSession;

    /// <summary>
    /// Follows <paramref name="session"/>'s message log (chat, item sends, hints, joins). Call
    /// after login and after each reconnect. Only the latest session's messages are kept, so a
    /// replaced session that still delivers a few lines while it closes adds nothing.
    /// </summary>
    public static void AttachSession(ArchipelagoSession session)
    {
        try
        {
            if (ReferenceEquals(_feedSession, session)) return;
            _feedSession = session;
            session.MessageLog.OnMessageReceived += msg =>
            {
                if (!ReferenceEquals(_feedSession, session)) return;
                try
                {
                    _incoming.Enqueue(Format(msg));
#if DEBUG
                    Logger.Info($"{Tag} Received ({msg.GetType().Name}): {msg}");
#endif
                }
                catch (Exception ex) { Logger.Warning($"{Tag} Could not format a server message: {ex.Message}"); }
            };

            // Every hint involving this slot, either side. Fetched ourselves rather than via
            // retrieveCurrentlyUnlockedHints, whose continuation reads t.Result unguarded.
            void OnHints(Hint[]? hints)
            {
                if (hints == null || !ReferenceEquals(_feedSession, session)) return;
                _hints = hints;
                _hintsDirty = true;
            }
            session.DataStorage.TrackHints(OnHints, retrieveCurrentlyUnlockedHints: false);
            session.DataStorage.GetHintsAsync().ContinueWith(t =>
            {
                if (t.Status == System.Threading.Tasks.TaskStatus.RanToCompletion) OnHints(t.Result);
            });
        }
        catch (Exception ex) { Logger.Warning($"{Tag} Message feed could not start: {ex.Message}"); }
    }

    /// <summary>The message as TMP rich text, in the colours the server gave each part.</summary>
    private static string Format(LogMessage msg)
    {
        var sb = new System.Text.StringBuilder();
        foreach (var part in msg.Parts)
        {
            string text = Escape(part.Text ?? "");
            if (part.PaletteColor.HasValue && !part.IsBackgroundColor)
            {
                var c = part.Color;
                sb.Append("<color=#").Append(c.R.ToString("X2")).Append(c.G.ToString("X2"))
                  .Append(c.B.ToString("X2")).Append('>').Append(text).Append("</color>");
            }
            else sb.Append(text);
        }
        return sb.ToString();
    }

    /// <summary>Moves server messages into the log. Main thread, every frame, open or not.</summary>
    private static void DrainFeed()
    {
        if (_incoming.IsEmpty) return;
        int added = 0;
        while (_incoming.TryDequeue(out var line)) { Append(line); added++; }
        if (_scroll > 0) _scroll += added;   // keep a scrolled-up view where it is
        RefreshLog();
    }

    // ── Hints ────────────────────────────────────────────────────────────────

    private static volatile Hint[]? _hints;        // latest list from the server, any thread
    private static volatile bool    _hintsDirty;
    private static readonly List<string> _hintLines = new();
    private static float _nextHintsRebuild;

    // Archipelago's dark-palette colours, as the server's own messages use them.
    private const string ColMe       = "#EE00EE";
    private const string ColOther    = "#FAFAD2";
    private const string ColLocation = "#00FF7F";
    private const string ColProg     = "#AF99EF";
    private const string ColUseful   = "#6D8BE8";
    private const string ColTrap     = "#FA8072";
    private const string ColFiller   = "#00EEEE";

    /// <summary>Rebuilds the Hints view from the latest list: open hints first, grouped by side.</summary>
    private static void BuildHintLines()
    {
        _hintLines.Clear();
        _hintsDirty = false;
        var session = Plugin.Instance?.ApClient?.Session;
        if (session == null)
        {
            _hintLines.Add(Note("Not connected. Hints show once you connect."));
            return;
        }

        int me = session.ConnectionInfo.Slot;
        int points = 0, cost = 0;
        try { points = session.RoomState.HintPoints; cost = session.RoomState.HintCost; } catch { }
        _hintLines.Add($"Hint points: <b>{points}</b>    <color={Grey}>A hint costs {cost}. "
                       + "Ask for one with !hint <noparse><item name></noparse>.</color>");
        _hintLines.Add("");

        var hints = _hints;
        if (hints == null) { _hintLines.Add(Note("Loading hints...")); return; }
        if (hints.Length == 0) { _hintLines.Add(Note("No hints yet.")); return; }

        var mine   = new List<Hint>();   // items for us, not yet found
        var others = new List<Hint>();   // items in our world for other players, not yet found
        var found  = new List<Hint>();
        foreach (var h in hints)
        {
            if (h == null) continue;
            if (h.Found) found.Add(h);
            else if (h.ReceivingPlayer == me) mine.Add(h);
            else others.Add(h);
        }
        // Progression items first, then useful, filler, traps; within those, priority before
        // unmarked before avoid; ties keep the server's order (List.Sort is not stable).
        var order = new Dictionary<Hint, int>();
        for (int i = 0; i < hints.Length; i++) if (hints[i] != null) order[hints[i]] = i;
        Comparison<Hint> byImportance = (a, b) =>
        {
            int c = Weight(b.ItemFlags).CompareTo(Weight(a.ItemFlags));
            if (c == 0) c = Rank(b.Status).CompareTo(Rank(a.Status));
            return c != 0 ? c : order[a].CompareTo(order[b]);
        };
        mine.Sort(byImportance);
        others.Sort(byImportance);

        void Section(string title, List<Hint> list, bool dim)
        {
            if (list.Count == 0) return;
            _hintLines.Add($"<b>{title}</b> <color={Grey}>({list.Count})</color>");
            foreach (var h in list) _hintLines.Add(Indent(HintLine(session, h, me, dim)));
            _hintLines.Add("");
        }
        Section("Your items still to find", mine, false);
        Section("Items in your world for other players", others, false);
        Section("Found", found, true);
    }

    private static int Rank(HintStatus s) => s switch
    {
        HintStatus.Priority   => 3,
        HintStatus.Unspecified=> 2,
        HintStatus.NoPriority => 1,
        _                     => 0,   // Avoid
    };

    private static string HintLine(ArchipelagoSession session, Hint h, int me, bool dim)
    {
        string recvGame = "", findGame = "";
        try { recvGame = session.Players.GetPlayerInfo(h.ReceivingPlayer)?.Game ?? ""; } catch { }
        try { findGame = session.Players.GetPlayerInfo(h.FindingPlayer)?.Game ?? ""; } catch { }
        string item = SafeName(() => session.Items.GetItemName(h.ItemId, recvGame), $"Item {h.ItemId}");
        string loc  = SafeName(() => session.Locations.GetLocationNameFromId(h.LocationId, findGame), $"Location {h.LocationId}");

        if (dim)
        {
            string who = h.ReceivingPlayer == me ? "Your" : PlayerName(session, h.ReceivingPlayer) + "'s";
            string where = h.FindingPlayer == me ? "your world" : PlayerName(session, h.FindingPlayer) + "'s world";
            return Note($"{Escape(who)} {Escape(item)} at {Escape(loc)} in {Escape(where)}");
        }

        string itemTxt = $"<color={ItemColour(h.ItemFlags)}>{Escape(item)}</color>";
        string locTxt  = $"<color={ColLocation}>{Escape(loc)}</color>";
        string status = h.Status switch
        {
            HintStatus.Priority   => " <color=#ff9e5e>(priority)</color>",
            HintStatus.Avoid      => $" <color={ColTrap}>(avoid)</color>",
            HintStatus.NoPriority => $" <color={Grey}>(no priority)</color>",
            _                     => "",
        };
        string entrance = string.IsNullOrEmpty(h.Entrance) || h.Entrance == "Vanilla"
            ? "" : $" <color={Grey}>via</color> {Escape(h.Entrance)}";

        if (h.ReceivingPlayer == me)
        {
            string where = h.FindingPlayer == me
                ? "your world"
                : $"<color={ColOther}>{Escape(PlayerName(session, h.FindingPlayer))}</color>'s world";
            return $"{itemTxt} is at {locTxt}{entrance} in {where}{status}";
        }
        return $"<color={ColOther}>{Escape(PlayerName(session, h.ReceivingPlayer))}</color>'s {itemTxt} "
               + $"is at {locTxt}{entrance} in your world{status}";
    }

    private static string PlayerName(ArchipelagoSession session, int slot)
    {
        try { return session.Players.GetPlayerAlias(slot) ?? $"Player {slot}"; }
        catch { return $"Player {slot}"; }
    }

    private static string SafeName(Func<string?> get, string fallback)
    {
        try { var n = get(); return string.IsNullOrEmpty(n) ? fallback : n!; }
        catch { return fallback; }
    }

    // ── Players ──────────────────────────────────────────────────────────────

    // Each slot's client status, from the server's read-only "client_status_<team>_<slot>" keys.
    // The server sets Connected when a slot's first client logs in and Unknown when its last one
    // leaves; Ready/Playing only if that game's client sends them, so they are shown as Connected.
    // Goal is permanent, online or not.
    private static readonly ConcurrentDictionary<int, ArchipelagoClientState> _slotStatus = new();
    private static ArchipelagoSession? _statusSession;   // the session whose statuses we follow
    private static volatile bool _playersDirty;
    private static readonly List<string> _playerLines = new();
    private static float _nextPlayersRebuild;

    /// <summary>
    /// Subscribes to every listed slot's status on <paramref name="session"/>, once per session.
    /// Done when the view is first shown rather than at login, so a large room costs nothing
    /// until someone looks. Both requests are async sends and never waited on.
    /// </summary>
    private static void TrackStatuses(ArchipelagoSession session, List<PlayerInfo> players)
    {
        if (ReferenceEquals(_statusSession, session)) return;
        _statusSession = session;
        _slotStatus.Clear();
        int failed = 0;
        foreach (var p in players)
        {
            int slot = p.Slot, team = p.Team;
            void OnStatus(ArchipelagoClientState s)
            {
                if (!ReferenceEquals(_statusSession, session)) return;
                _slotStatus[slot] = s;
                _playersDirty = true;
            }
            try
            {
                // Fetched ourselves: the helper's own initial fetch reads t.Result unguarded.
                session.DataStorage.TrackClientStatus(OnStatus, retrieveCurrentClientStatus: false, slot, team);
                session.DataStorage.GetClientStatusAsync(slot, team).ContinueWith(t =>
                {
                    if (t.Status == System.Threading.Tasks.TaskStatus.RanToCompletion) OnStatus(t.Result);
                });
            }
            catch (Exception ex)
            {
                if (failed++ == 0) Logger.Warning($"{Tag} Could not follow player status: {ex.Message}");
            }
        }
        Logger.Info($"{Tag} Following the status of {players.Count} player(s).");
    }

    /// <summary>Rebuilds the Players view: one row per slot on our team, in slot order.</summary>
    private static void BuildPlayerLines()
    {
        _playerLines.Clear();
        _playersDirty = false;
        var client  = Plugin.Instance?.ApClient;
        var session = client?.Session;
        if (session == null)
        {
            _playerLines.Add(Note("Not connected. Players show once you connect."));
            return;
        }

        int me = session.ConnectionInfo.Slot, team = session.ConnectionInfo.Team;
        var players = new List<PlayerInfo>();
        try
        {
            foreach (var p in session.Players.AllPlayers)
                // Slot 0 is the server; item-link groups are not players and never connect.
                if (p != null && p.Team == team && p.Slot > 0 && !p.IsGroup) players.Add(p);
        }
        catch (Exception ex) { Logger.Warning($"{Tag} Could not list players: {ex.Message}"); }
        players.Sort((a, b) => a.Slot.CompareTo(b.Slot));
        if (players.Count == 0) { _playerLines.Add(Note("Loading players...")); return; }

        if (client!.IsConnected) TrackStatuses(session, players);

        int online = 0, goaled = 0;
        foreach (var p in players)
        {
            if (!_slotStatus.TryGetValue(p.Slot, out var s)) continue;
            if (s == ArchipelagoClientState.ClientGoal) goaled++;
            else if (s != ArchipelagoClientState.ClientUnknown) online++;
        }
        _playerLines.Add($"<b>{players.Count}</b> players    <color=#7cd67c>{online} connected</color>    "
                         + $"<color={ColGoal}>{goaled} goal</color>");
        if (!client.IsConnected)
            _playerLines.Add(Note("Not connected: statuses are from before the connection dropped."));
        _playerLines.Add("");

        // Columns by position, so long names cannot push the next column out of line.
        const string ColName = "<pos=7%>", ColGame = "<pos=40%>", ColStatus = "<pos=80%>";
        _playerLines.Add($"<b>#{ColName}Name{ColGame}Game{ColStatus}Status</b>");
        foreach (var p in players)
        {
            string name = Clip(SafeName(() => p.Alias, SafeName(() => p.Name, $"Player {p.Slot}")), 30);
            if (p.Slot == me) name = $"<color={ColMe}>{Escape(name)}</color> <color={Grey}>(you)</color>";
            else name = $"<color={ColOther}>{Escape(name)}</color>";
            string game = Escape(Clip(p.Game ?? "", 36));
            string status = _slotStatus.TryGetValue(p.Slot, out var st) ? StatusLabel(st) : Note("...");
            _playerLines.Add($"{p.Slot}{ColName}{name}{ColGame}{game}{ColStatus}{status}");
        }
    }

    private const string ColGoal = "#ffd166";

    private static string StatusLabel(ArchipelagoClientState s) => s switch
    {
        ArchipelagoClientState.ClientGoal    => $"<color={ColGoal}>Goal</color>",
        ArchipelagoClientState.ClientUnknown => Note("Disconnected"),
        _                                    => "<color=#7cd67c>Connected</color>",   // Connected, Ready, Playing
    };

    private static string Clip(string s, int max) => s.Length <= max ? s : s.Substring(0, max - 3) + "...";   // ASCII: the game font may lack "…"

    // ── Panel ────────────────────────────────────────────────────────────────

    private static GameObject?      _root;
    private static TMP_InputField?  _input;
    private static TextMeshProUGUI? _log;
    private static TextMeshProUGUI? _status;
    private static TextMeshProUGUI? _hint;
    private static TextMeshProUGUI? _title;
    private enum View { Chat, Hints, Players }        // Tab cycles through them in this order
    private static View _view;
    private static int  _listScroll;                  // Hints/Players views: lines skipped at the top
    private static CanvasGroup? _hiddenGroup;         // the pause menu's, faded out while we are open
    private static float _hiddenAlpha;
    private static GameObject?      _prevSelected;
    private static PauseMenuRoot?   _unfocusedRoot;   // the pause menu, unfocused while we are open
    private static PauseMenuRoot?   _refocusRoot;     // waiting for Esc to be released
    private static UnityEngine.InputSystem.InputActionMap? _pausedMap;  // the game's paused-UI map, off while open
    private static int   _mapReenables;
    private static bool  _enterWasDown, _escWasDown, _pgUpWasDown, _pgDnWasDown, _tabWasDown;   // edge detection, set on open
    private static float _nextStatus;
    private static bool  _welcomed;

    private static readonly List<string> _lines = new();
    private const int MaxLines   = 1000;   // room for a /missing listing without losing the chat
    private const int ShownLines = 60;    // more than fit; the mask clips the oldest
    private static int _scroll;           // lines hidden below the view (0 = newest at the bottom)

    private const string Grey = "#9aa4ab";

    public static bool IsOpen => _root != null;

    internal static void Open()
    {
        if (_root != null) return;

        // Find the open pause menu ourselves. PauseMenuGoalDisplay.CachedRoot comes from a
        // backed-off scan and is still unset (or a prefab) for a second or two after pausing:
        // opening then switched off the menu's input, closed at once as "pause menu closed",
        // and never switched it back on — the paused game ignored all input (seen in game).
        var pauseRoot = FindOpenPauseRoot();
        if (pauseRoot == null)
        {
            Logger.Warning($"{Tag} No open pause menu found; panel not opened.");
            return;
        }
        _unfocusedRoot = pauseRoot;

        Build();
        if (!_welcomed)
        {
            _welcomed = true;
            Append(Note("Archipelago chat. Type a message and press Enter to send it to everyone. "
                        + "Type /help for commands."));
        }
        _scroll = 0;
        RefreshLog();

        var es = EventSystem.current;
        _prevSelected = es != null ? es.currentSelectedGameObject : null;

        // The pause list does not take its input from the EventSystem, so focusing our field
        // does not stop it. Unfocusing the menu (the way the game does when it opens a screen
        // on top) stops Esc closing it; W/S still moved the list until the paused-UI input map
        // below was switched off too. Both confirmed in game.
        try { pauseRoot.UnfocusUI(); }
        catch (Exception ex) { Logger.Warning($"{Tag} Could not unfocus the pause menu: {ex.Message}"); }

        // Its buttons showed through the panel (seen in game); fade the whole menu out.
        try
        {
            var pr = _unfocusedRoot;
            if (pr != null)
            {
                var cg = pr.GetComponent<CanvasGroup>();
                if (cg == null) cg = pr.gameObject.AddComponent<CanvasGroup>();
                _hiddenGroup = cg;
                _hiddenAlpha = cg.alpha;
                cg.alpha = 0f;
            }
        }
        catch (Exception ex) { Logger.Warning($"{Tag} Could not hide the pause menu: {ex.Message}"); }

        // Our keys are read from the Keyboard device and the text field from IMGUI events, so
        // neither needs the map. The game did not re-enable it while open (seen in game).
        _mapReenables = 0;
        try
        {
            var map = global::GameContext.Instance?.InputDirector?._paused?.Map;
            if (map != null && map.enabled) { map.Disable(); _pausedMap = map; }
        }
        catch (Exception ex) { Logger.Warning($"{Tag} Could not switch off the paused input map: {ex.Message}"); }

        // The key that opened us may still be down: start edge detection from the current state.
        var kb = UnityEngine.InputSystem.Keyboard.current;
        _enterWasDown = kb != null && (kb.enterKey.isPressed || kb.numpadEnterKey.isPressed);
        _escWasDown   = kb != null && kb.escapeKey.isPressed;
        _pgUpWasDown  = kb != null && kb.pageUpKey.isPressed;
        _pgDnWasDown  = kb != null && kb.pageDownKey.isPressed;
        _tabWasDown   = kb != null && kb.tabKey.isPressed;
        _nextStatus   = 0f;

        Focus();
        Logger.Info($"{Tag} Panel opened.");
    }

    internal static void Close(string why)
    {
        if (_root == null) return;
        UnityEngine.Object.Destroy(_root);
        _root = null; _input = null; _log = null; _status = null; _hint = null; _title = null;
        try { if (_hiddenGroup != null) _hiddenGroup.alpha = _hiddenAlpha; }
        catch { /* menu gone */ }
        _hiddenGroup = null;
        // Refocused by TickRefocus once Esc is up, so the menu can't act on the key that
        // closed us if it reacts on release.
        _refocusRoot = _unfocusedRoot;
        _unfocusedRoot = null;
        try
        {
            var es = EventSystem.current;
            if (es != null && _prevSelected != null && _prevSelected.activeInHierarchy)
                es.SetSelectedGameObject(_prevSelected);
        }
        catch { /* menu gone */ }
        _prevSelected = null;
        Logger.Info($"{Tag} Panel closed ({why}).");
    }

    internal static void Reset()
    {
        Close("scene change");
        _buttons = null;            // the next scene's pause menu has its own buttons
        _frozen.Clear();
    }

    private static string Note(string s) => $"<color={Grey}>{s}</color>";

    private static void Append(string line)
    {
        _lines.Add(line);
        if (_lines.Count > MaxLines) _lines.RemoveRange(0, _lines.Count - MaxLines);
    }

    private static void RefreshLog()
    {
        if (_log == null) return;
        if (_title != null)
        {
            static string TabName(string name, View v) => _view == v ? $"<u>{name}</u>" : $"<color={Grey}>{name}</color>";
            _title.text = "<b>Archipelago</b>      <size=24>" + TabName("Chat", View.Chat) + "    "
                + TabName("Hints", View.Hints) + "    " + TabName("Players", View.Players) + "</size>";
        }
        if (_view != View.Chat)
        {
            // A list read top-down: top-aligned, scrolled by skipping lines at the top.
            var list = _view == View.Hints ? _hintLines : _playerLines;
            _log.alignment = TextAlignmentOptions.TopLeft;
            _listScroll = Math.Clamp(_listScroll, 0, Math.Max(0, list.Count - 1));
            int n = Math.Min(ShownLines, list.Count - _listScroll);
            _log.text = string.Join("\n", list.GetRange(_listScroll, n));
            if (_hint != null)
                _hint.text = Note("Tab: next view    PageUp/PageDown or wheel: scroll    Esc: close");
            return;
        }
        _log.alignment = TextAlignmentOptions.BottomLeft;
        _scroll = Math.Clamp(_scroll, 0, Math.Max(0, _lines.Count - 1));
        int end   = _lines.Count - _scroll;
        int start = Math.Max(0, end - ShownLines);
        _log.text = string.Join("\n", _lines.GetRange(start, end - start));
        if (_hint != null)
        {
            _hint.text = _scroll > 0
                ? Note($"Scrolled up: {_scroll} newer line(s) below. PageDown returns.    Esc: close")
                : Note("Enter: send    Tab: next view    PageUp/PageDown or wheel: scroll    /help: commands    Esc: close");
        }
    }

    private static void Focus()
    {
        if (_input == null) return;
        var es = EventSystem.current;
        if (es != null && es.currentSelectedGameObject != _input.gameObject)
            es.SetSelectedGameObject(_input.gameObject);
        if (!_input.isFocused) _input.ActivateInputField();
    }

    /// <summary>
    /// The pause menu that is open now: the cached root if it is live, else a scan for an active
    /// in-scene root (~20 ms, once per open). Null when none is open.
    /// </summary>
    private static PauseMenuRoot? FindOpenPauseRoot()
    {
        var cached = PauseMenuGoalDisplay.CachedRoot;
        if (cached != null && cached.gameObject.scene.IsValid() && cached.gameObject.activeInHierarchy)
            return cached;
        foreach (var r in Resources.FindObjectsOfTypeAll<PauseMenuRoot>())
        {
            if (r == null || !r.gameObject.scene.IsValid()) continue;   // never a prefab
            if (r.gameObject.activeInHierarchy) return r;
        }
        return null;
    }

    /// <summary>Gives the pause menu its focus back after we close, once Esc is released.</summary>
    private static void TickRefocus()
    {
        if (_refocusRoot == null) return;
        var kb = UnityEngine.InputSystem.Keyboard.current;
        if (kb != null && kb.escapeKey.isPressed) return;
        try
        {
            // Only while the menu is still open: a closed menu refocuses itself when it next opens.
            if (_refocusRoot.gameObject.activeInHierarchy)
            {
                if (_pausedMap != null && !_pausedMap.enabled) _pausedMap.Enable();
                _refocusRoot.FocusUI();
            }
        }
        catch { /* menu gone */ }
        _refocusRoot = null;
        _pausedMap   = null;   // a closed menu: the game sets its maps itself on the next pause
    }

    private static void TickPanel()
    {
        if (_root == null) return;

        // The game closed the pause menu under us: close too. Watch the menu we opened over,
        // never PauseMenuGoalDisplay.CachedRoot (see Open).
        var pauseRoot = _unfocusedRoot;
        if (pauseRoot == null || !pauseRoot.gameObject.activeInHierarchy)
        {
            Close("pause menu closed");
            return;
        }

        var kb = UnityEngine.InputSystem.Keyboard.current;
        bool escDown   = kb != null && kb.escapeKey.isPressed;
        bool enterDown = kb != null && (kb.enterKey.isPressed || kb.numpadEnterKey.isPressed);
        bool pgUpDown  = kb != null && kb.pageUpKey.isPressed;
        bool pgDnDown  = kb != null && kb.pageDownKey.isPressed;
        bool tabDown   = kb != null && kb.tabKey.isPressed;
        bool tabPressed   = tabDown && !_tabWasDown;
        _tabWasDown = tabDown;
        bool escPressed   = escDown   && !_escWasDown;
        bool enterPressed = enterDown && !_enterWasDown;
        bool pgUpPressed  = pgUpDown  && !_pgUpWasDown;
        bool pgDnPressed  = pgDnDown  && !_pgDnWasDown;
        _escWasDown = escDown; _enterWasDown = enterDown; _pgUpWasDown = pgUpDown; _pgDnWasDown = pgDnDown;

        if (escPressed)
        {
            Close("Esc");
            return;
        }

        if (_input == null) return;

        if (_hiddenGroup != null && _hiddenGroup.alpha != 0f) _hiddenGroup.alpha = 0f;   // the menu may re-fade itself

        if (tabPressed) SetView((View)(((int)_view + 1) % 3));
        if (_input.text != null && _input.text.Contains('\t'))
            _input.text = _input.text.Replace("\t", "");   // Tab switches views; never type it

        float tnow = Time.unscaledTime;
        if (_view == View.Hints && (_hintsDirty || tnow >= _nextHintsRebuild))
        {
            _nextHintsRebuild = tnow + 1f;   // hint points change with no event to watch
            BuildHintLines();
            RefreshLog();
        }
        else if (_view == View.Players && (_playersDirty || tnow >= _nextPlayersRebuild))
        {
            _nextPlayersRebuild = tnow + 1f;   // picks up a connection drop, which has no event here
            BuildPlayerLines();
            RefreshLog();
        }

        if (_pausedMap != null && _pausedMap.enabled)
        {
            _pausedMap.Disable();   // the game turned it back on
            if (++_mapReenables == 1) Logger.Info($"{Tag} The game re-enabled the paused input map; switched off again.");
        }

        int scroll = 0;
        if (pgUpPressed) scroll += 10;
        if (pgDnPressed) scroll -= 10;
        var mouse = UnityEngine.InputSystem.Mouse.current;
        if (mouse != null)
        {
            float wheel = mouse.scroll.ReadValue().y;
            if (wheel > 0.01f) scroll += 3;
            else if (wheel < -0.01f) scroll -= 3;
        }
        if (scroll != 0)
        {
            if (_view != View.Chat) _listScroll -= scroll;   // up = toward the top of the list
            else _scroll += scroll;                 // up = older lines
            RefreshLog();
        }

        if (enterPressed)
        {
            string text = (_input.text ?? "").Trim();
            _input.text = "";
            if (text.Length > 0) Submit(text);
        }

        Focus();   // keep the pause menu's buttons from taking Enter/arrows

        float now = Time.unscaledTime;
        if (_status != null && now >= _nextStatus)
        {
            _nextStatus = now + 0.5f;
            _status.text = StatusText();
        }
    }

    private static string StatusText()
    {
        var client = Plugin.Instance?.ApClient;
        var session = client?.Session;
        if (client?.IsConnected != true || session == null) return "<color=#e07a7a>Not connected</color>";
        string name = "";
        try { name = session.Players.GetPlayerInfo(session.ConnectionInfo.Slot)?.Name ?? ""; }
        catch { /* players not loaded yet */ }
        return name.Length > 0
            ? $"<color=#7cd67c>Connected</color> <color={Grey}>as</color> {Escape(name)}"
            : "<color=#7cd67c>Connected</color>";
    }

    /// <summary>Runs a typed line: a local /command, or chat / a server !command sent as-is.</summary>
    private static void Submit(string text)
    {
        _scroll = 0;
        if (text.Equals("/hints", StringComparison.OrdinalIgnoreCase))   { SetView(View.Hints);   return; }
        if (text.Equals("/players", StringComparison.OrdinalIgnoreCase)) { SetView(View.Players); return; }
        if (_view != View.Chat) SetView(View.Chat);   // the reply arrives in the chat log
        if (text.StartsWith("/"))
        {
            RunLocalCommand(text);
        }
        else if (Plugin.Instance?.ApClient?.SendChat(text) == true)
        {
            // Not echoed here: the server sends chat back to everyone, us included.
            Logger.Info($"{Tag} Sent: {text}");
        }
        else
        {
            Append($"<color=#ffd966>></color> {Escape(text)}");
            Append(Note("Not connected: the message was not sent."));
        }
        RefreshLog();
    }

    private static void RunLocalCommand(string text)
    {
        Append($"<color=#ffd966>></color> {Escape(text)}");
        int space = text.IndexOf(' ');
        string cmd = (space < 0 ? text : text.Substring(0, space)).ToLowerInvariant();
        switch (cmd)
        {
            case "/help":
                Append(Note("Commands:"));
                Append(Note("  <message>         chat with everyone in the multiworld"));
                Append(Note("  !hint <item>      ask the server for a hint (uses hint points)"));
                Append(Note("  !hint             show your hint points and the hints you have"));
                Append(Note("  !help             list every server command"));
                Append(Note("  /hints            show your hints (or press Tab)"));
                Append(Note("  /players          show the players in this multiworld (or press Tab)"));
                Append(Note("  /received [text]  items you have received, optionally filtered"));
                Append(Note("  /missing [text]   locations not yet checked, optionally filtered"));
                Append(Note("  /checked          how many locations you have checked"));
                Append(Note("  /clear            clear this log"));
                Append(Note("  /help             this list"));
                break;
            case "/received":
                ListReceived(space < 0 ? "" : text.Substring(space + 1).Trim());
                break;
            case "/missing":
                ListMissing(space < 0 ? "" : text.Substring(space + 1).Trim());
                break;
            case "/checked":
                CountChecked();
                break;
            case "/clear":
                _lines.Clear();
                break;
            default:
                Append(Note($"Unknown command {Escape(cmd)}. Server commands start with ! "
                            + "(for example !hint Water Tank). Type /help for the list."));
                break;
        }
    }

    /// <summary>A line whose wrapped continuation stays indented too.</summary>
    private static string Indent(string line) => $"<indent=18>{line}</indent>";

    private static string ItemColour(ItemFlags f) =>
        (f & ItemFlags.Advancement) != 0  ? ColProg
        : (f & ItemFlags.Trap) != 0         ? ColTrap
        : (f & ItemFlags.NeverExclude) != 0 ? ColUseful
        : ColFiller;

    /// <summary>
    /// The installed session — also during an outage, when the dead session still answers from
    /// the history it holds. Null (with a note in the log) if there has been no login.
    /// </summary>
    private static ArchipelagoSession? SessionForCommand()
    {
        var session = Plugin.Instance?.ApClient?.Session;
        if (session == null) Append(Note("Not connected."));
        return session;
    }

    private static bool Matches(string name, string filter) =>
        filter.Length == 0 || name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0;

    /// <summary>/received: every item received, grouped by name, progression first.</summary>
    private static void ListReceived(string filter)
    {
        var session = SessionForCommand();
        if (session == null) return;
        int me = session.ConnectionInfo.Slot;

        var groups = new Dictionary<string, (int count, ItemFlags flags, int sender)>();
        int total = 0;
        foreach (var item in session.Items.AllItemsReceived)
        {
            if (item == null) continue;
            string name = item.ItemDisplayName;
            if (!Matches(name, filter)) continue;
            total++;
            int sender = item.Player?.Slot ?? -1;
            groups[name] = groups.TryGetValue(name, out var g)
                ? (g.count + 1, g.flags | item.Flags, sender)
                : (1, item.Flags, sender);
        }

        string what = filter.Length > 0 ? $" matching \"{Escape(filter)}\"" : "";
        if (total == 0) { Append(Note($"No items received{what}.")); return; }
        Append(Note($"Received {total} item(s){what}, {groups.Count} different:"));

        var names = new List<string>(groups.Keys);
        names.Sort((a, b) =>
        {
            int ra = Weight(groups[a].flags), rb = Weight(groups[b].flags);
            return ra != rb ? rb.CompareTo(ra) : string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
        });
        foreach (var name in names)
        {
            var g = groups[name];
            string line = $"<color={ItemColour(g.flags)}>{Escape(name)}</color>";
            if (g.count > 1) line += $" <color={Grey}>x{g.count}</color>";
            else if (g.sender >= 0)
                line += g.sender == me
                    ? $" <color={Grey}>from your world</color>"
                    : $" <color={Grey}>from</color> <color={ColOther}>{Escape(PlayerName(session, g.sender))}</color>";
            Append(Indent(line));
        }
    }

    private static int Weight(ItemFlags f) =>
        (f & ItemFlags.Advancement) != 0 ? 3 : (f & ItemFlags.NeverExclude) != 0 ? 2 : (f & ItemFlags.Trap) != 0 ? 0 : 1;

    /// <summary>
    /// /missing: this seed's locations not yet checked. Counts checks made offline (the save) as
    /// well as the server's list, so an outage does not show them as missing.
    /// </summary>
    private static void ListMissing(string filter)
    {
        var session = SessionForCommand();
        if (session == null) return;
        var save = Plugin.Instance?.SaveManager;

        var serverChecked = new HashSet<long>(session.Locations.AllLocationsChecked);
        var missing = new List<(string name, bool hinted)>();
        foreach (var id in session.Locations.AllLocations)
        {
            if (serverChecked.Contains(id) || (save?.IsChecked(id) ?? false)) continue;
            string name = SafeName(() => session.Locations.GetLocationNameFromId(id), $"Location {id}");
            if (!Matches(name, filter)) continue;
            missing.Add((name, save?.IsHinted(id) ?? false));
        }

        string what = filter.Length > 0 ? $" matching \"{Escape(filter)}\"" : "";
        if (missing.Count == 0) { Append(Note($"No unchecked locations{what}.")); return; }
        missing.Sort((a, b) => string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase));
        Append(Note($"{missing.Count} location(s) not yet checked{what}:"));
        foreach (var (name, hinted) in missing)
            Append(Indent($"<color={ColLocation}>{Escape(name)}</color>"
                          + (hinted ? " <color=#ff9e5e>(hinted)</color>" : "")));
    }

    /// <summary>/checked: progress through this seed's locations.</summary>
    private static void CountChecked()
    {
        var session = SessionForCommand();
        if (session == null) return;
        var save = Plugin.Instance?.SaveManager;
        var serverChecked = new HashSet<long>(session.Locations.AllLocationsChecked);
        int total = 0, done = 0;
        foreach (var id in session.Locations.AllLocations)
        {
            total++;
            if (serverChecked.Contains(id) || (save?.IsChecked(id) ?? false)) done++;
        }
        int pct = total > 0 ? (int)Math.Round(100.0 * done / total) : 0;
        Append($"Checked <b>{done}</b> of {total} locations ({pct}%). <color={Grey}>/missing lists the rest.</color>");
    }

    private static void SetView(View view)
    {
        _view = view;
        _listScroll = 0;
        if (view == View.Hints)   { BuildHintLines();   _nextHintsRebuild   = Time.unscaledTime + 1f; }
        if (view == View.Players) { BuildPlayerLines(); _nextPlayersRebuild = Time.unscaledTime + 1f; }
        RefreshLog();
    }

    /// <summary>Stops text from being read as TMP rich-text tags.</summary>
    private static string Escape(string s) => s.Replace("<", "<noparse><</noparse>");

    private static void Build()
    {
        var root = new GameObject("AP_TextClient");
        _root = root;
        UnityEngine.Object.DontDestroyOnLoad(root);
        var canvas = root.AddComponent<Canvas>();
        canvas.renderMode   = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5000;
        var scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode         = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight  = 0.5f;
        root.AddComponent<GraphicRaycaster>();
        var rootRt = root.GetComponent<RectTransform>();

        // Dims the pause menu and swallows clicks meant for it.
        var backdrop = MakeRect(rootRt, "Backdrop");
        Stretch(backdrop);
        var bdImg = backdrop.gameObject.AddComponent<Image>();
        bdImg.color = new Color(0f, 0f, 0f, 0.55f);

        var window = MakeRect(rootRt, "Window");
        window.anchorMin = window.anchorMax = window.pivot = new Vector2(0.5f, 0.5f);
        window.sizeDelta = new Vector2(1200f, 760f);
        var winImg = window.gameObject.AddComponent<Image>();
        winImg.color = new Color(0.04f, 0.10f, 0.15f, 1f);

        _title = MakeText(window, "Title", 30f, TextAlignmentOptions.MidlineLeft);
        Anchor(_title.rectTransform, top: 0f, height: 56f, left: 24f, right: 24f);

        _status = MakeText(window, "Status", 22f, TextAlignmentOptions.MidlineRight);
        Anchor(_status.rectTransform, top: 0f, height: 56f, left: 24f, right: 24f);

        // Bottom-aligned text that grows upward past the area's top, where the mask clips the
        // oldest lines — newest always visible, no line-height arithmetic.
        var logArea = MakeRect(window, "LogArea");
        logArea.anchorMin = new Vector2(0f, 0f);
        logArea.anchorMax = new Vector2(1f, 1f);
        logArea.offsetMin = new Vector2(24f, 110f);
        logArea.offsetMax = new Vector2(-24f, -64f);
        logArea.gameObject.AddComponent<RectMask2D>();
        _log = MakeText(logArea, "Log", 22f, TextAlignmentOptions.BottomLeft);
        _log.enableWordWrapping = true;
        _log.overflowMode = TextOverflowModes.Overflow;
        Stretch(_log.rectTransform);

        _hint = MakeText(window, "Hint", 18f, TextAlignmentOptions.MidlineLeft);
        Anchor(_hint.rectTransform, bottom: 8f, height: 28f, left: 24f, right: 24f);

        _input = BuildInput(window);
    }

    private static TMP_InputField BuildInput(RectTransform window)
    {
        // Built inactive: TMP_InputField's OnEnable needs its text component already wired.
        var go = new GameObject("Input");
        go.SetActive(false);
        var rt = go.AddComponent<RectTransform>();
        rt.SetParent(window, false);
        Anchor(rt, bottom: 44f, height: 52f, left: 24f, right: 24f);
        var bg = go.AddComponent<Image>();
        bg.color = new Color(0.10f, 0.18f, 0.24f, 1f);

        var area = MakeRect(rt, "TextArea");
        Stretch(area);
        area.offsetMin = new Vector2(14f, 6f);
        area.offsetMax = new Vector2(-14f, -6f);
        area.gameObject.AddComponent<RectMask2D>();

        var placeholder = MakeText(area, "Placeholder", 22f, TextAlignmentOptions.MidlineLeft);
        Stretch(placeholder.rectTransform);
        placeholder.text = "<i>Type a message...</i>";
        placeholder.color = new Color(1f, 1f, 1f, 0.35f);

        var text = MakeText(area, "Text", 22f, TextAlignmentOptions.MidlineLeft);
        Stretch(text.rectTransform);
        text.richText = false;

        var field = go.AddComponent<TMP_InputField>();
        field.textViewport   = area;
        field.textComponent  = text;
        field.placeholder    = placeholder;
        field.targetGraphic  = bg;
        field.lineType       = TMP_InputField.LineType.SingleLine;
        field.characterLimit = 400;
        field.richText       = false;
        field.onFocusSelectAll = false;
        field.restoreOriginalTextOnEscape = false;
        field.caretWidth     = 2;
        field.customCaretColor = true;
        field.caretColor     = Color.white;
        field.selectionColor = new Color(0.3f, 0.55f, 0.9f, 0.5f);
        var nav = field.navigation;
        nav.mode = Navigation.Mode.None;   // arrow keys move the caret, not the selection
        field.navigation = nav;

        go.SetActive(true);
        return field;
    }

    private static RectTransform MakeRect(RectTransform parent, string name)
    {
        var go = new GameObject(name);
        var rt = go.AddComponent<RectTransform>();
        rt.SetParent(parent, false);
        return rt;
    }

    private static TextMeshProUGUI MakeText(RectTransform parent, string name, float size, TextAlignmentOptions align)
    {
        var rt = MakeRect(parent, name);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        // TMP's default font, not the game's all-caps one.
        t.fontSize = size;
        t.color = Color.white;
        t.richText = true;
        t.enableWordWrapping = false;
        t.raycastTarget = false;
        t.alignment = align;
        return t;
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    /// <summary>A full-width row pinned to the top (when <paramref name="top"/> is set) or bottom.</summary>
    private static void Anchor(RectTransform rt, float height, float left, float right,
                               float? top = null, float? bottom = null)
    {
        if (top.HasValue)
        {
            rt.anchorMin = new Vector2(0f, 1f); rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.offsetMin = new Vector2(left, -top.Value - height);
            rt.offsetMax = new Vector2(-right, -top.Value);
        }
        else
        {
            rt.anchorMin = new Vector2(0f, 0f); rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.offsetMin = new Vector2(left, bottom ?? 0f);
            rt.offsetMax = new Vector2(-right, (bottom ?? 0f) + height);
        }
    }

    // ── Tick ─────────────────────────────────────────────────────────────────

    private static bool _disabled;

    internal static void Tick()
    {
        if (_disabled || Plugin.Instance?.ModEnabled != true) return;
        try
        {
            TryInject();
            TickPauseLabel();
            DrainFeed();
            TickPanel();
            TickRefocus();
        }
        catch (Exception ex)
        {
            _disabled = true;
            Logger.Warning($"{Tag} Text client disabled after an error: {ex}");
            try { Close("error"); } catch { }
        }
    }
}
