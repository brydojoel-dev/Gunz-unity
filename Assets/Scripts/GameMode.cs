// Gunz — M2. GameMode: what the Lobby picked, read by GameBootstrap.
// Modes: Duel (4-player rotation, 1v1 bouts) or ClanWar (4v4, 4 rounds
// to win). Maps: DuelHall or Town — the Town button plays Duel rules
// on the Town map; Clan War rotates DuelHall <-> Town every round.
namespace Gunz
{
    public enum MatchMode { Duel, ClanWar }
    public enum MapKind { DuelHall, Town }

    public static class GameMode
    {
        public static MatchMode Mode = MatchMode.Duel;
        public static MapKind Map = MapKind.DuelHall;
        // Outfit set picked in the Store (PlayerPrefs key, see ShopManager).
        public static string EquippedSetId = "clan_war";
    }
}
