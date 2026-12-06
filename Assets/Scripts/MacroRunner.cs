// Gunz — M2. MacroRunner: actually PLAYS the macros.
// In M1 the sequencer was data-only — Start() was called from the UI
// but nothing ever advanced a step, so macros did nothing. This ticks
// the active macro on a timer, calls the matching Player action for
// each step, and cancels on any manual move press (a new move always
// cancels the active macro). Hold-to-repeat macros (RSS, Half Step
// RSS) loop while the button is held, hard-capped by the def.
using UnityEngine;

namespace Gunz
{
    public class MacroRunner : MonoBehaviour
    {
        public PlayerController Player;
        public MacroSequencer Sequencer;
        public bool HoldActive; // macro button held down (RSS / Half Step RSS)

        private float stepTimer;
        private float holdTimer;
        private bool running;

        void Update()
        {
            if (Sequencer == null || Player == null) return;
            if (!Sequencer.IsRunning) { running = false; return; }
            if (!running)
            {
                running = true;
                stepTimer = 0f;
                holdTimer = 0f;
                ExecuteStep(Sequencer.Active.Steps[0]);
            }
            stepTimer += Time.deltaTime;
            holdTimer += Time.deltaTime;
            var def = Sequencer.Active;
            if (def == null) return;
            int next = Sequencer.StepIndex + 1;
            if (next < def.Steps.Length && stepTimer >= def.Steps[next].DelaySeconds)
            {
                stepTimer = 0f;
                ExecuteStep(def.Steps[next]);
                Sequencer.Advance();
            }
            else if (next >= def.Steps.Length)
            {
                if (def.HoldToRepeat && HoldActive && holdTimer < def.HoldCapSeconds)
                {
                    // Loop the macro while held.
                    Sequencer.Start(def);
                    running = false;
                }
                else
                {
                    Sequencer.Cancel();
                    running = false;
                }
            }
        }

        public void Cancel()
        {
            HoldActive = false;
            Sequencer?.Cancel();
            running = false;
        }

        private void ExecuteStep(MacroStep step)
        {
            if (Player == null || !Player.IsAlive) return;
            switch (step.Kind)
            {
                case MacroStepKind.Jump: Player.Jump(); break;
                case MacroStepKind.Dash: Player.Dash(); break;
                case MacroStepKind.Slash: Player.Slash(); break;
                case MacroStepKind.Block: Player.SetBlock(true); break;
                case MacroStepKind.FireSG1:
                    Player.SwitchWeapon(PlayerController.WeaponKind.SG1);
                    Player.FireShotgun();
                    break;
                case MacroStepKind.FireSG2:
                    Player.SwitchWeapon(PlayerController.WeaponKind.SG2);
                    Player.FireShotgun();
                    break;
                case MacroStepKind.Reload: Player.Reload(); break;
                case MacroStepKind.SwordOut:
                    Player.SwitchWeapon(PlayerController.WeaponKind.Sword);
                    break;
                case MacroStepKind.SwapWeapon:
                    Player.SwitchWeapon(Player.Weapon == PlayerController.WeaponKind.Sword
                        ? PlayerController.WeaponKind.SG1
                        : PlayerController.WeaponKind.Sword);
                    break;
                case MacroStepKind.Flip: Player.SwordFlip(); break;
            }
            // Block is a tap, not a hold, inside a macro.
            if (step.Kind != MacroStepKind.Block) Player.SetBlock(false);
        }
    }
}
