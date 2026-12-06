// Gunz — fresh Unity restart. Touch controls: layout constants + hold-to-aim.
// Web layout was PERFECT (user, Dec 4) — copy it, don't redesign it.
using UnityEngine;

namespace Gunz
{
    /// <summary>
    /// Touch layout (reference resolution, px). Direction stick bottom-left,
    /// controls/macros right, weapon cluster top-right. Orthodox + custom mapping
    /// that saves (PlayerPrefs, loaded at start). Hold SHOOT/SLASH + swipe aims.
    /// Full implementation at M1 (Unity Input System, on-screen buttons).
    /// </summary>
    public static class TouchLayout
    {
        public static readonly Vector2 StickCenter = new Vector2(120f, 160f);
        public const float StickRingRadius = GameConstants.StickRingPx;

        // Right cluster, bottom to top (portrait, bottom-right origin).
        public static readonly Vector2 ShootPos = new Vector2(1080f, 200f);
        public static readonly Vector2 SlashPos = new Vector2(960f, 320f);
        public static readonly Vector2 JumpPos = new Vector2(1200f, 340f);
        public static readonly Vector2 DashPos = new Vector2(1080f, 460f);
        public static readonly Vector2 BlockFlipPos = new Vector2(920f, 480f);
    }
}
