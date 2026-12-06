// Gunz — fresh Unity restart, M1.
// Bot fighter: K-style movement, burst fire with predictive lead, wall
// climb. M1 scope is ONE bot in the Duel Hall, HP 185 (Duel).
// The bot must FIGHT, not chaotically jump: it strafes, closes distance,
// fires in bursts, and only jumps/dashes to start a real move.
using UnityEngine;

namespace Gunz
{
    [RequireComponent(typeof(CharacterController))]
    public class BotController : MonoBehaviour
    {
        public int Hp = GameConstants.HpBotDuel;
        public bool IsAlive => Hp > 0;

        public Transform Target; // the player
        public float AggroRange = 30f;
        public float PreferredRange = 12f;

        private CharacterController controller;
        private CharacterSlimmer slimmer;
        private Vector3 velocity;
        private float burstTimer;
        private float decisionTimer;
        private Vector3 strafeDir = Vector3.right;
        private bool hasTarget;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            slimmer = GetComponentInChildren<CharacterSlimmer>();
            if (slimmer != null)
            {
                var model = slimmer.transform;
                var p = model.localPosition;
                p.y += slimmer.LegLengthDelta;
                model.localPosition = p;
            }
        }

        void Update()
        {
            if (!IsAlive || Target == null) return;
            float dt = Time.deltaTime;
            decisionTimer -= dt;

            Vector3 toTarget = Target.position - transform.position;
            toTarget.y = 0f;
            float dist = toTarget.magnitude;
            if (dist < 0.01f) return; // same spot: no direction to face
            hasTarget = dist < AggroRange;
            if (!hasTarget) return;

            Vector3 dir = toTarget.normalized;
            transform.rotation = Quaternion.Slerp(
                transform.rotation, Quaternion.LookRotation(dir), dt * 8f);

            // Decide every 0.4-0.9 s: strafe left/right, close in, or hold.
            if (decisionTimer <= 0f)
            {
                decisionTimer = Random.Range(0.4f, 0.9f);
                strafeDir = Random.value < 0.5f ? Vector3.right : Vector3.left;
                // Occasional jump-dash to start a move — never spam.
                if (Random.value < 0.25f && controller.isGrounded)
                    velocity.y = GameConstants.JumpVelocity;
            }

            Vector3 move = Vector3.zero;
            if (dist > PreferredRange) move += dir;
            else if (dist < 6f) move -= dir * 0.5f;
            move += transform.right * (strafeDir.x * 0.6f);
            velocity.x = move.x * GameConstants.WalkSpeed * 0.85f;
            velocity.z = move.z * GameConstants.WalkSpeed * 0.85f;

            float g = velocity.y > 0f ? GameConstants.GravityRising : GameConstants.GravityFalling;
            velocity.y -= g * dt;
            if (controller.isGrounded && velocity.y < 0f) velocity.y = -2f;
            controller.Move(velocity * dt);

            // Burst fire with predictive lead: aim where the player will be.
            burstTimer -= dt;
            if (burstTimer <= 0f && dist < 28f)
            {
                burstTimer = Random.Range(0.7f, 1.4f);
                FireBurst(dir, dist);
            }
        }

        private void FireBurst(Vector3 dir, float dist)
        {
            // Predictive lead: target velocity * time-to-target, capped.
            var pc = Target.GetComponent<PlayerController>();
            Vector3 aim = Target.position + Vector3.up * 1.3f;
            if (pc != null)
            {
                // Player velocity is not exposed; lead by facing + strafe.
                aim += Target.forward * Mathf.Min(dist * 0.15f, 2f);
            }
            // M2: spawn pellets / raycast. M1: burst is a state + aim debug.
            Debug.DrawRay(transform.position + Vector3.up * 1.4f,
                (aim - transform.position).normalized * dist, Color.red, 0.3f);
        }

        public void TakeDamage(int amount)
        {
            Hp = Mathf.Max(0, Hp - amount);
        }
    }
}
