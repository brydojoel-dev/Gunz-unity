// Gunz — fresh Unity restart. Game constants, ported from the user spec (not Godot code).
// Unity 6000.3, Built-in Render Pipeline (URP was removed in v3 — no
// pipeline asset was ever assigned, so URP shaders rendered black).
namespace Gunz
{
    public static class GameConstants
    {
        // Movement (verbatim from spec)
        public const float WalkSpeed = 7.3f;
        public const float DashSpeed = 23f;
        public const float DashDuration = 0.23f;
        public const float JumpVelocity = 12.4f;
        public const float GravityRising = 24f;
        public const float GravityFalling = 31f;
        public const float CoyoteTime = 0.12f;

        // Camera — further back so the fighter is NOT huge in frame
        public const float CameraArm = 3.40f;
        public const float CameraFov = 58f;
        public const float CameraFovMin = 50f;
        public const float CameraFovMax = 70f;
        // Aim lock is always ON and never changes FOV.

        // HP
        public const int HpPlayer = 175;
        public const int HpAlly = 175;
        public const int HpBotMatch = 175;
        public const int HpBotDuel = 185;
        public const int HpBotHardest = 210;

        // Weapons — Breaker SG1/SG2 are 6x5, not 2x5
        public const int ShotgunShells = 6;
        public const int ShotgunPellets = 5;

        // Touch controls, px at reference resolution (web layout — user: PERFECT)
        public const float StickRingPx = 118f;
        public const float ShootPx = 82f;
        public const float SlashPx = 66f;
        public const float JumpPx = 64f;
        public const float DashPx = 60f;
        public const float BlockFlipPx = 56f;
        public const float MacroHoldSeconds = 0.20f; // hold >= 0.20s = reload version

        // Macros — hold-loop hard caps (seconds)
        public const float MacroHoldCapRss = 3.5f;
        public const float MacroHoldCapHsRss = 5.0f;

        // Duel / Clan
        public const int DuelPlayers = 4;
        public const int ClanTeamSize = 4;
        public const int ClanRoundsToWin = 4;
        public const int VersusFirstTo = 5;

        // Duel Hall pillars
        public const float PillarRadiusInner = 2.0f;
        public const float PillarRadiusOuter = 2.3f;
        public const float PillarHeight = 11f;

        // Character — target proportions (Regular base; see CHARACTER_BASE.md)
        public const float TargetHeadRatio = 8.0f;   // ~1:8 head:height
        public const float TargetLegShare = 0.51f;   // legs ~51% of height
    }
}
