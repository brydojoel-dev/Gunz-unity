// Gunz — fresh Unity restart. All 13 K-style macros as data + a sequencer.
// Rules: single-directional (direction = held joystick direction), air moves start
// with a jump, new move press cancels the active macro, hold loops hard-capped,
// Butterfly must NOT fly when spammed (Block after slash, no hover boost).
using System;
using System.Collections.Generic;

namespace Gunz
{
    public enum MacroStepKind { Jump, Dash, Slash, Block, FireSG1, FireSG2, Reload, SwordOut, SwapWeapon, Flip }

    public readonly struct MacroStep
    {
        public MacroStepKind Kind { get; }
        public float DelaySeconds { get; } // delay after previous step
        public MacroStep(MacroStepKind kind, float delaySeconds = 0.08f)
        {
            Kind = kind; DelaySeconds = delaySeconds;
        }
    }

    public sealed class MacroDef
    {
        public string Id;
        public string Name;
        public bool HoldToRepeat;
        public float HoldCapSeconds; // 0 = no hold loop
        public MacroStep[] Steps;
    }

    public static class MacroLibrary
    {
        public static readonly IReadOnlyList<MacroDef> All = new List<MacroDef>
        {
            new MacroDef { Id = "slash_shot", Name = "Slash Shot", Steps = new[]
            {
                new MacroStep(MacroStepKind.Dash), new MacroStep(MacroStepKind.Slash),
                new MacroStep(MacroStepKind.FireSG1),
            }},
            new MacroDef { Id = "butterfly", Name = "Butterfly", Steps = new[]
            {
                // Jump first. Block AFTER slash. No hover / fly.
                new MacroStep(MacroStepKind.Jump), new MacroStep(MacroStepKind.Dash),
                new MacroStep(MacroStepKind.Slash), new MacroStep(MacroStepKind.Block),
            }},
            new MacroDef { Id = "double_butterfly", Name = "Double Butterfly", Steps = new[]
            {
                new MacroStep(MacroStepKind.Jump), new MacroStep(MacroStepKind.Dash),
                new MacroStep(MacroStepKind.Slash), new MacroStep(MacroStepKind.Block),
                new MacroStep(MacroStepKind.Dash), new MacroStep(MacroStepKind.Slash),
                new MacroStep(MacroStepKind.Block),
            }},
            new MacroDef { Id = "triple_butterfly", Name = "Triple Butterfly", Steps = new[]
            {
                new MacroStep(MacroStepKind.Jump), new MacroStep(MacroStepKind.Dash),
                new MacroStep(MacroStepKind.Slash), new MacroStep(MacroStepKind.Block),
                new MacroStep(MacroStepKind.Dash), new MacroStep(MacroStepKind.Slash),
                new MacroStep(MacroStepKind.Block),
                new MacroStep(MacroStepKind.Dash), new MacroStep(MacroStepKind.Slash),
                new MacroStep(MacroStepKind.Block),
            }},
            new MacroDef { Id = "half_step", Name = "Half Step", Steps = new[]
            {
                new MacroStep(MacroStepKind.Jump), new MacroStep(MacroStepKind.Dash),
                new MacroStep(MacroStepKind.Slash), new MacroStep(MacroStepKind.FireSG1),
                new MacroStep(MacroStepKind.Reload), new MacroStep(MacroStepKind.SwordOut),
                new MacroStep(MacroStepKind.Dash),
            }},
            new MacroDef { Id = "double_half_step", Name = "Double Half Step", Steps = new[]
            {
                new MacroStep(MacroStepKind.Jump), new MacroStep(MacroStepKind.Dash),
                new MacroStep(MacroStepKind.Slash), new MacroStep(MacroStepKind.FireSG1),
                new MacroStep(MacroStepKind.Reload), new MacroStep(MacroStepKind.SwordOut),
                new MacroStep(MacroStepKind.Dash),
                new MacroStep(MacroStepKind.Slash), new MacroStep(MacroStepKind.FireSG1),
                new MacroStep(MacroStepKind.Reload), new MacroStep(MacroStepKind.SwordOut),
                new MacroStep(MacroStepKind.Dash),
            }},
            new MacroDef { Id = "late_dash", Name = "Late Dash", Steps = new[]
            {
                new MacroStep(MacroStepKind.Dash), new MacroStep(MacroStepKind.FireSG1),
                new MacroStep(MacroStepKind.Reload),
            }},
            // RSS: SG1 fire, Reload, SG2 fire, Reload — hold to repeat, animation-cancel faster.
            new MacroDef { Id = "rss", Name = "Reload Swap Shot", HoldToRepeat = true,
                HoldCapSeconds = GameConstants.MacroHoldCapRss, Steps = new[]
            {
                new MacroStep(MacroStepKind.FireSG1), new MacroStep(MacroStepKind.Reload),
                new MacroStep(MacroStepKind.FireSG2), new MacroStep(MacroStepKind.Reload),
            }},
            new MacroDef { Id = "half_step_rss", Name = "Half Step RSS", HoldToRepeat = true,
                HoldCapSeconds = GameConstants.MacroHoldCapHsRss, Steps = new[]
            {
                new MacroStep(MacroStepKind.Jump), new MacroStep(MacroStepKind.Dash),
                new MacroStep(MacroStepKind.Slash), new MacroStep(MacroStepKind.FireSG1),
                new MacroStep(MacroStepKind.Reload), new MacroStep(MacroStepKind.SwordOut),
                new MacroStep(MacroStepKind.Dash),
                new MacroStep(MacroStepKind.FireSG1), new MacroStep(MacroStepKind.Reload),
                new MacroStep(MacroStepKind.FireSG2), new MacroStep(MacroStepKind.Reload),
            }},
            new MacroDef { Id = "reload_slash_shot", Name = "Reload Slash Shot", Steps = new[]
            {
                new MacroStep(MacroStepKind.Slash), new MacroStep(MacroStepKind.Reload),
                new MacroStep(MacroStepKind.FireSG1),
            }},
            new MacroDef { Id = "reload_half_step", Name = "Reload Half Step", Steps = new[]
            {
                new MacroStep(MacroStepKind.Reload),
                new MacroStep(MacroStepKind.Jump), new MacroStep(MacroStepKind.Dash),
                new MacroStep(MacroStepKind.Slash), new MacroStep(MacroStepKind.FireSG1),
                new MacroStep(MacroStepKind.Reload), new MacroStep(MacroStepKind.SwordOut),
                new MacroStep(MacroStepKind.Dash),
            }},
            new MacroDef { Id = "forbidden_step", Name = "Forbidden Step", Steps = new[]
            {
                // Dash-cancel chain (K-style reference). Tune timings at M2.
                new MacroStep(MacroStepKind.Jump), new MacroStep(MacroStepKind.Dash),
                new MacroStep(MacroStepKind.Slash), new MacroStep(MacroStepKind.Dash),
                new MacroStep(MacroStepKind.FireSG1), new MacroStep(MacroStepKind.Reload),
            }},
            new MacroDef { Id = "swap_weapon_dash", Name = "Swap Weapon Dash", Steps = new[]
            {
                new MacroStep(MacroStepKind.SwapWeapon), new MacroStep(MacroStepKind.Dash),
            }},
        };
    }

    /// <summary>Sequencer: plays one macro at a time; a new move press cancels the active one.</summary>
    public sealed class MacroSequencer
    {
        public MacroDef Active { get; private set; }
        public int StepIndex { get; private set; }
        public bool IsRunning => Active != null;

        public void Start(MacroDef macro)
        {
            // New move cancels the active macro — always.
            Active = macro ?? throw new ArgumentNullException(nameof(macro));
            StepIndex = 0;
        }

        public void Cancel() { Active = null; StepIndex = 0; }

        /// <summary>Advance one step. Returns false when the macro finished.</summary>
        public bool Advance()
        {
            if (Active == null) return false;
            StepIndex++;
            if (StepIndex >= Active.Steps.Length) { Cancel(); return false; }
            return true;
        }
    }
}
