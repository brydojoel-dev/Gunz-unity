// Gunz — M2. MatchManager: Duel rotation + Clan War 4v4, in one place.
// Duel (4 players, 1v1 bouts in line): winner stays in, loser sits and
// waits, next fighter in line enters. Clan War (4v4, 4 rounds to win):
// a round ends when one team is wiped; everyone respawns at fixed team
// spawns and the map rotates DuelHall <-> Town. Spawns are fixed after
// every rotation — fighters always come back to their team spots.
// The manager owns the fighter registry, so bots can find their
// nearest living ENEMY (not always the player) and the aim-lock / HUD
// can read the live state. It does NOT move fighters itself — the
// controllers do that; it only enables/disables, respawns and scores.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Gunz
{
    public class MatchManager : MonoBehaviour
    {
        public class Entry
        {
            public GameObject Root;
            public PlayerController Player;
            public BotController Bot;
            public int Team;                 // 0 = player side, 1 = enemy side
            public bool IsPlayer;
            public string Name;
            public Vector3 Spawn;
            public bool Waiting;             // Duel: sitting out this bout
            public bool InBout;
            public bool IsAlive => Player != null ? Player.IsAlive : (Bot != null && Bot.IsAlive);
        }

        public MatchMode Mode = MatchMode.Duel;
        public System.Action<MapKind> OnRotateMap; // GameBootstrap rebuilds the map
        public int[] Score = new int[2];
        public int Round = 1;
        public bool MatchOver;
        public string ResultText = "";

        private readonly List<Entry> fighters = new List<Entry>();
        private readonly List<Entry> duelLine = new List<Entry>();
        private Entry boutA, boutB; // current Duel bout (A = winner-stays side)
        private float boutEndTimer = -1f;
        private MapKind currentMap = MapKind.DuelHall;

        public IReadOnlyList<Entry> Fighters => fighters;

        public void SetMap(MapKind map) { currentMap = map; }

        public void Register(GameObject root, int team, bool isPlayer, string name, Vector3 spawn)
        {
            fighters.Add(new Entry
            {
                Root = root,
                Player = root.GetComponent<PlayerController>(),
                Bot = root.GetComponent<BotController>(),
                Team = team,
                IsPlayer = isPlayer,
                Name = name,
                Spawn = spawn,
            });
        }

        public void StartMatch()
        {
            Score[0] = 0; Score[1] = 0;
            Round = 1; MatchOver = false; ResultText = "";
            if (Mode == MatchMode.Duel) StartDuel();
            else StartClanRound();
        }

        // --- Duel: 4 in line, winner stays --------------------------------
        private void StartDuel()
        {
            duelLine.Clear();
            foreach (var f in fighters) { f.Waiting = false; f.InBout = false; SetFrozen(f, true); }
            // Line order: player first, then bots in spawn order.
            var line = new List<Entry>(fighters);
            line.Sort((a, b) => (a.IsPlayer ? 0 : 1).CompareTo(b.IsPlayer ? 0 : 1));
            duelLine.AddRange(line);
            NextBout();
        }

        private void NextBout()
        {
            if (duelLine.Count < 2) { MatchOver = true; ResultText = "DUEL OVER"; return; }
            boutA = duelLine[0]; duelLine.RemoveAt(0);
            boutB = duelLine[0]; duelLine.RemoveAt(0);
            foreach (var f in new[] { boutA, boutB })
            {
                f.InBout = true; f.Waiting = false;
                SetFrozen(f, false);
                // Move to the bout spots WITHOUT resetting HP — the winner
                // stays in with the HP they have left.
                f.Root.transform.position = f.Spawn;
            }
            // The rest wait on the sideline, in fighting stance, frozen.
            foreach (var f in duelLine)
            {
                f.Waiting = true; f.InBout = false;
                SetFrozen(f, true);
                MoveToSideline(f);
            }
        }

        private void MoveToSideline(Entry f)
        {
            // Sideline spots along the east wall, out of the bout.
            int idx = duelLine.IndexOf(f);
            if (idx < 0) idx = 0;
            f.Root.transform.position = new Vector3(26f, 0f, -10f + idx * 10f);
            f.Root.transform.rotation = Quaternion.LookRotation(Vector3.left);
        }

        // --- Clan War: 4v4 rounds ------------------------------------------
        private void StartClanRound()
        {
            foreach (var f in fighters)
            {
                f.Waiting = false; f.InBout = true;
                SetFrozen(f, false);
                RespawnAt(f, f.Spawn);
            }
        }

        void Update()
        {
            if (MatchOver) return;
            if (Mode == MatchMode.Duel) UpdateDuel();
            else UpdateClan();
        }

        private void UpdateDuel()
        {
            if (boutA == null || boutB == null) return;
            if (boutEndTimer >= 0f)
            {
                boutEndTimer -= Time.deltaTime;
                if (boutEndTimer <= 0f) NextBout();
                return;
            }
            Entry loser = null, winner = null;
            if (!boutA.IsAlive) { loser = boutA; winner = boutB; }
            else if (!boutB.IsAlive) { loser = boutB; winner = boutA; }
            if (loser == null) return;
            // Winner stays in (keeps HP, as in the original) and goes to
            // the FRONT of the line. Loser waits: full HP, back of line.
            loser.InBout = false; loser.Waiting = true;
            SetFrozen(loser, true);
            RespawnAt(loser, loser.Spawn); // full HP for the next bout
            duelLine.Insert(0, winner);
            duelLine.Add(loser);
            winner.InBout = false;
            boutEndTimer = 1.2f; // beat before the next bout starts
        }

        private void UpdateClan()
        {
            int alive0 = 0, alive1 = 0;
            foreach (var f in fighters)
            {
                if (!f.IsAlive) continue;
                if (f.Team == 0) alive0++; else alive1++;
            }
            if (alive0 > 0 && alive1 > 0) return;
            int roundWinner = alive0 > 0 ? 0 : 1;
            Score[roundWinner]++;
            if (Score[roundWinner] >= GameConstants.ClanRoundsToWin)
            {
                MatchOver = true;
                ResultText = roundWinner == 0 ? "CLAN WAR WON" : "CLAN WAR LOST";
                return;
            }
            Round++;
            // Rotate the map, then respawn everyone at fixed team spawns.
            currentMap = currentMap == MapKind.DuelHall ? MapKind.Town : MapKind.DuelHall;
            OnRotateMap?.Invoke(currentMap);
            StartClanRound();
        }

        // --- helpers ---------------------------------------------------------
        public Entry NearestEnemy(Transform from, int team)
        {
            Entry best = null;
            float bestD = float.MaxValue;
            foreach (var f in fighters)
            {
                if (f.Team == team || f.Waiting || !f.IsAlive) continue;
                float d = Vector3.Distance(from.position, f.Root.transform.position);
                if (d < bestD) { bestD = d; best = f; }
            }
            return best;
        }

        public void ReturnToLobby()
        {
            SceneManager.LoadScene("Lobby");
        }

        private void SetFrozen(Entry f, bool frozen)
        {
            if (f.Bot != null) f.Bot.Frozen = frozen;
            if (f.Player != null) f.Player.Frozen = frozen;
        }

        private void RespawnAt(Entry f, Vector3 spawn)
        {
            f.Root.transform.position = spawn;
            var anim = f.Root.GetComponentInChildren<ProceduralAnimator>();
            if (f.Player != null) f.Player.Respawn();
            if (f.Bot != null) f.Bot.Respawn();
            anim?.Respawn();
        }
    }
}
