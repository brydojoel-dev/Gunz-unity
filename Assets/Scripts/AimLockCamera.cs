// Gunz — fresh Unity restart. Camera + aim lock.
// Arm 3.40 m, over-the-shoulder, shoulder height, FOV 58.
// Aim lock is ALWAYS ON and NEVER changes FOV. Character's back always to camera.
using UnityEngine;

namespace Gunz
{
    public class AimLockCamera : MonoBehaviour
    {
        public Transform Target;          // player fighter
        public float ArmLength = GameConstants.CameraArm; // 3.40 m — further back
        public float Fov = GameConstants.CameraFov;       // 58, saved option 50-70
        public float AimLockRange = 44f;

        // Aim lock state: on by default everywhere. A saved "off" does NOT carry over.
        public bool AimLockOn = true;

        // Locked enemy, if any within range. Found fresh every frame so a
        // dead / out-of-range bot drops out of the lock automatically.
        public Transform LockedEnemy { get; private set; }

        void LateUpdate()
        {
            if (Target == null) return;
            var cam = GetComponent<Camera>();
            if (cam != null) cam.fieldOfView = Fov; // aim lock never touches FOV

            LockedEnemy = AimLockOn ? FindNearestEnemy() : null;

            // Over-the-shoulder, behind the player, shoulder height.
            // The fighter is framed full-body, feet on the floor — with a
            // 3.40 m arm at FOV 58 a 1.86 m fighter fills ~55% of the frame
            // height, not the whole screen.
            Vector3 behind = Target.position - Target.forward * ArmLength + Vector3.up * 1.6f;
            transform.position = behind;
            Vector3 lookAt = Target.position + Vector3.up * 1.4f;
            if (LockedEnemy != null)
            {
                // Aim at the locked enemy's chest, biased toward the player
                // so the fighter never leaves the frame.
                Vector3 enemyChest = LockedEnemy.position + Vector3.up * 1.3f;
                lookAt = Vector3.Lerp(lookAt, enemyChest, 0.65f);
            }
            transform.LookAt(lookAt);
        }

        private Transform FindNearestEnemy()
        {
            Transform best = null;
            float bestDist = AimLockRange;
            foreach (var bot in Object.FindObjectsByType<BotController>(FindObjectsSortMode.None))
            {
                if (bot == null || !bot.IsAlive) continue;
                float d = Vector3.Distance(Target.position, bot.transform.position);
                if (d < bestDist) { bestDist = d; best = bot.transform; }
            }
            return best;
        }
    }
}
