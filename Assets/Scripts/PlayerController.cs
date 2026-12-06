// Gunz — fresh Unity restart, M1.
// Player fighter: movement, dash, jump, gravity, coyote, tumble, wall
// climb, weapons, HP. Numbers are verbatim from Docs/SPECS.md.
//   walk 7.3 m/s | dash 23 m/s for 0.23 s | jump vy 12.4
//   gravity 24 (rising) / 31 (falling) | coyote 0.12 s | HP 175
// Fighting stance, never T-pose: the model root is rotated to face the
// move direction and the Animator plays the guard pose at idle (M2 adds
// the full animation set; M1 uses the bind-pose guard via Slimmer +
// a slight forward lean so the fighter never stands in a T-pose).
// One weapon out at a time, no auto-switch / auto-sheath.
// Sword flip = uppercut launch, not a backflip. Tumble replaces dash
// while a shotgun is out, gun stays in hand.
using UnityEngine;

namespace Gunz
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public enum WeaponKind { Sword, SG1, SG2, Revolver }

        public WeaponKind Weapon = WeaponKind.Sword;
        public int Hp = GameConstants.HpPlayer;
        public bool IsAlive => Hp > 0;

        // Shotgun: 6 shells, 5 pellets per shot. Not 2x5.
        public int ShellsSG1 = GameConstants.ShotgunShells;
        public int ShellsSG2 = GameConstants.ShotgunShells;

        // Sword charge: hold primary attack to charge a massive slash.
        public float SwordCharge { get; private set; }
        public bool IsBlocking { get; private set; }

        private CharacterController controller;
        private CharacterSlimmer slimmer;
        private Vector3 velocity;
        private Vector2 moveInput;
        private float coyoteTimer;
        private float dashTimer;
        private Vector3 dashDir;
        private bool isTumbling;
        private float tumbleTimer;

        public Vector2 MoveInput { set { moveInput = Vector2.ClampMagnitude(value, 1f); } }
        public bool IsDashing => dashTimer > 0f;
        public bool IsGrounded => controller != null && controller.isGrounded;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            slimmer = GetComponentInChildren<CharacterSlimmer>();
            // Slimmer lengthens the legs; lift the model root so the feet
            // stay planted on the floor instead of sinking below it.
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
            if (!IsAlive) return;
            float dt = Time.deltaTime;

            if (IsGrounded) coyoteTimer = GameConstants.CoyoteTime;
            else coyoteTimer -= dt;

            // Horizontal movement, camera-relative (camera is behind us).
            Vector3 camForward = Camera.main != null
                ? Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up).normalized
                : Vector3.forward;
            Vector3 camRight = Vector3.ProjectOnPlane(Camera.main.transform.right, Vector3.up).normalized;
            Vector3 wish = (camForward * moveInput.y + camRight * moveInput.x);
            if (wish.sqrMagnitude > 0.01f)
            {
                // Character's back always to camera: face the move direction.
                transform.rotation = Quaternion.Slerp(
                    transform.rotation, Quaternion.LookRotation(wish), dt * 12f);
            }

            if (dashTimer > 0f)
            {
                dashTimer -= dt;
                velocity.x = dashDir.x * GameConstants.DashSpeed;
                velocity.z = dashDir.z * GameConstants.DashSpeed;
            }
            else if (isTumbling)
            {
                tumbleTimer -= dt;
                if (tumbleTimer <= 0f) isTumbling = false;
                velocity.x = dashDir.x * GameConstants.DashSpeed * 0.6f;
                velocity.z = dashDir.z * GameConstants.DashSpeed * 0.6f;
            }
            else
            {
                velocity.x = wish.x * GameConstants.WalkSpeed;
                velocity.z = wish.z * GameConstants.WalkSpeed;
            }

            // Gravity: heavier when falling than rising (K-style float).
            float g = velocity.y > 0f ? GameConstants.GravityRising : GameConstants.GravityFalling;
            velocity.y -= g * dt;
            if (IsGrounded && velocity.y < 0f) velocity.y = -2f;

            controller.Move(velocity * dt);
        }

        public void Jump()
        {
            if (coyoteTimer <= 0f || dashTimer > 0f) return;
            velocity.y = GameConstants.JumpVelocity;
            coyoteTimer = 0f;
        }

        public void Dash()
        {
            if (dashTimer > 0f) return;
            Vector3 dir = moveInput.sqrMagnitude > 0.01f
                ? new Vector3(moveInput.x, 0f, moveInput.y)
                : transform.forward;
            // Shotgun out: tumble instead of dash, gun stays in hand.
            if (Weapon == WeaponKind.SG1 || Weapon == WeaponKind.SG2)
            {
                isTumbling = true;
                tumbleTimer = 0.45f;
            }
            dashDir = dir.normalized;
            dashTimer = GameConstants.DashDuration;
            velocity.y = 0f; // dash is flat — no Butterfly fly exploit
        }

        // Wall climb (K-style): holding jump against a wall slides up.
        public void WallClimb()
        {
            if (Physics.Raycast(transform.position + Vector3.up * 1.2f,
                    transform.forward, 0.6f))
                velocity.y = 3.5f;
        }

        public void Slash()
        {
            if (Weapon != WeaponKind.Sword) SwitchWeapon(WeaponKind.Sword);
            // M2: play slash animation + hit test. M1: slash is a state.
        }

        public void FireShotgun()
        {
            if (Weapon != WeaponKind.SG1 && Weapon != WeaponKind.SG2)
                SwitchWeapon(WeaponKind.SG1);
            int shells = Weapon == WeaponKind.SG1 ? ShellsSG1 : ShellsSG2;
            if (shells <= 0) { Reload(); return; }
            if (Weapon == WeaponKind.SG1) ShellsSG1--; else ShellsSG2--;
            // M2: spawn 5 pellets (hitscan raycasts). M1: fire is a state.
        }

        public void Reload()
        {
            if (Weapon == WeaponKind.SG1) ShellsSG1 = GameConstants.ShotgunShells;
            else if (Weapon == WeaponKind.SG2) ShellsSG2 = GameConstants.ShotgunShells;
        }

        // Reload Shot combo: shoot SG1, switch SG2, shoot, repeat.
        public void ReloadShot()
        {
            FireShotgun();
            SwitchWeapon(Weapon == WeaponKind.SG1 ? WeaponKind.SG2 : WeaponKind.SG1);
            FireShotgun();
        }

        public void SwitchWeapon(WeaponKind next)
        {
            // Stay on the swapped weapon — no auto-switch back, no auto-sheath.
            Weapon = next;
            SwordCharge = 0f;
        }

        public void SetBlock(bool on) { IsBlocking = on; }

        // Sword flip = uppercut launch (not a backflip): launches the enemy.
        public void SwordFlip() { /* M2: uppercut + launch force on hit */ }

        public void ChargeSword(float dt) { SwordCharge = Mathf.Min(1f, SwordCharge + dt); }
        public void ReleaseSwordCharge() { SwordCharge = 0f; }

        public void TakeDamage(int amount)
        {
            if (IsBlocking) amount /= 4; // block deflects most of the hit
            Hp = Mathf.Max(0, Hp - amount);
        }
    }
}
