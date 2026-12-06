// Gunz — M2. SoundBank: realistic layered sounds, generated in code.
// There are NO audio clips on disk anywhere in the project or vendor
// folders, and binary audio must not be invented — so every clip here
// is synthesised at runtime into an AudioClip (float samples) and
// played through a small AudioSource pool. These are layered, not
// single beeps: a gunshot is a noise crack + a low thump + a quiet
// echo; a blade hit is inharmonic metallic partials; a swing is a
// noise whoosh. Real recorded clips are still missing — this is a
// placeholder that sounds like the right THING, to be swapped for
// real clips when they exist. Nothing here is a plain sine beep.
using System.Collections.Generic;
using UnityEngine;

namespace Gunz
{
    public class SoundBank : MonoBehaviour
    {
        private const int SampleRate = 22050;
        private readonly List<AudioSource> pool = new List<AudioSource>();
        private AudioClip shotClip, swingClip, clangClip, hitClip, reloadClip,
            blockClip, stepClip, flipClip, ambientClip;
        private System.Random rng = new System.Random(12345);

        void Awake()
        {
            for (int i = 0; i < 10; i++)
            {
                var src = gameObject.AddComponent<AudioSource>();
                src.playOnAwake = false;
                pool.Add(src);
            }
            shotClip = MakeGunshot();
            swingClip = MakeSwing();
            clangClip = MakeClang(0.45f, 1f);
            hitClip = MakeThud();
            reloadClip = MakeReload();
            blockClip = MakeClang(0.16f, 0.7f);
            stepClip = MakeStep();
            flipClip = MakeSwingLong();
            ambientClip = MakeAmbient();
        }

        void Start()
        {
            // Quiet wind loop under everything.
            var amb = gameObject.AddComponent<AudioSource>();
            amb.clip = ambientClip;
            amb.loop = true;
            amb.volume = 0.12f;
            amb.Play();
        }

        private AudioSource FreeSource()
        {
            foreach (var s in pool) if (!s.isPlaying) return s;
            return pool[0];
        }

        private void Play(AudioClip clip, float volume, float pitch = 1f)
        {
            if (clip == null) return;
            var src = FreeSource();
            src.clip = clip;
            src.volume = volume;
            src.pitch = pitch * (0.95f + (float)rng.NextDouble() * 0.1f);
            src.Play();
        }

        public void PlayShot() { Play(shotClip, 0.9f); }
        public void PlaySwing() { Play(swingClip, 0.55f); }
        public void PlayClang() { Play(clangClip, 0.7f); }
        public void PlayHit() { Play(hitClip, 0.7f); }
        public void PlayReload() { Play(reloadClip, 0.6f); }
        public void PlayBlock() { Play(blockClip, 0.6f); }
        public void PlayStep() { Play(stepClip, 0.25f); }
        public void PlayFlip() { Play(flipClip, 0.6f); }

        // --- synthesis -----------------------------------------------------
        private AudioClip MakeClip(string name, float seconds, System.Func<float, float> fn)
        {
            int n = (int)(SampleRate * seconds);
            var data = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / SampleRate;
                data[i] = Mathf.Clamp(fn(t), -1f, 1f);
            }
            var clip = AudioClip.Create(name, n, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private float Noise() { return (float)rng.NextDouble() * 2f - 1f; }

        // Gunshot: sharp noise crack (fast decay) + low thump + quiet echo.
        private AudioClip MakeGunshot()
        {
            float[] noise = PreNoise(0.3f);
            return MakeClip("Gunshot", 0.30f, t =>
            {
                int i = (int)(t * SampleRate);
                float crack = noise[i] * Mathf.Exp(-t * 55f);
                float thump = Mathf.Sin(2f * Mathf.PI * 62f * t) * Mathf.Exp(-t * 22f) * 0.8f;
                float echo = t > 0.09f ? noise[i - (int)(0.09f * SampleRate)] * Mathf.Exp(-(t - 0.09f) * 40f) * 0.25f : 0f;
                return crack * 0.9f + thump + echo;
            });
        }

        // Blade swing: noise whoosh, amplitude swells then falls.
        private AudioClip MakeSwing()
        {
            float[] noise = PreNoise(0.32f);
            return MakeClip("Swing", 0.32f, t =>
            {
                int i = (int)(t * SampleRate);
                float env = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / 0.32f));
                // Frequency sweep feel: modulate noise by a rising sine.
                float mod = 0.6f + 0.4f * Mathf.Sin(2f * Mathf.PI * (200f + 1400f * t) * t);
                return noise[i] * env * env * mod * 0.7f;
            });
        }

        private AudioClip MakeSwingLong()
        {
            float[] noise = PreNoise(0.45f);
            return MakeClip("SwingLong", 0.45f, t =>
            {
                int i = (int)(t * SampleRate);
                float env = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / 0.45f));
                return noise[i] * env * env * 0.8f;
            });
        }

        // Metallic clang: inharmonic partials, exponential decay.
        private AudioClip MakeClang(float seconds, float vol)
        {
            float[] partials = { 523f, 791f, 1180f, 1670f, 2310f };
            return MakeClip("Clang", seconds, t =>
            {
                float s = 0f;
                for (int p = 0; p < partials.Length; p++)
                    s += Mathf.Sin(2f * Mathf.PI * partials[p] * t) * (1f / (p + 1));
                return s * Mathf.Exp(-t * 14f) * 0.45f * vol;
            });
        }

        // Body hit: low thud — sine drop + noise thump.
        private AudioClip MakeThud()
        {
            float[] noise = PreNoise(0.18f);
            return MakeClip("Thud", 0.18f, t =>
            {
                int i = (int)(t * SampleRate);
                float s = Mathf.Sin(2f * Mathf.PI * (120f - 400f * t) * t) * Mathf.Exp(-t * 30f);
                return s * 0.8f + noise[i] * Mathf.Exp(-t * 60f) * 0.3f;
            });
        }

        // Reload: two clicks (shell out, shell in).
        private AudioClip MakeReload()
        {
            float[] noise = PreNoise(0.5f);
            return MakeClip("Reload", 0.5f, t =>
            {
                int i = (int)(t * SampleRate);
                float c1 = Click(t, 0.00f, noise, i);
                float c2 = Click(t, 0.28f, noise, i);
                return (c1 + c2) * 0.7f;
            });
        }

        private float Click(float t, float at, float[] noise, int i)
        {
            if (t < at || t > at + 0.03f) return 0f;
            return noise[i] * Mathf.Exp(-(t - at) * 220f);
        }

        // Footstep: short low noise tap.
        private AudioClip MakeStep()
        {
            float[] noise = PreNoise(0.08f);
            return MakeClip("Step", 0.08f, t =>
            {
                int i = (int)(t * SampleRate);
                return noise[i] * Mathf.Exp(-t * 90f) * 0.5f
                    + Mathf.Sin(2f * Mathf.PI * 90f * t) * Mathf.Exp(-t * 70f) * 0.3f;
            });
        }

        // Ambient wind: slow-varying low noise loop (2 s, loops cleanly-ish).
        private AudioClip MakeAmbient()
        {
            float[] noise = PreNoise(2.0f);
            return MakeClip("Ambient", 2.0f, t =>
            {
                int i = (int)(t * SampleRate);
                // Smooth the noise by averaging neighbours (low-pass feel).
                float a = noise[i];
                float b = noise[(i + 220) % noise.Length];
                return (a * 0.6f + b * 0.4f) * 0.25f
                    * (0.7f + 0.3f * Mathf.Sin(2f * Mathf.PI * 0.25f * t));
            });
        }

        private float[] PreNoise(float seconds)
        {
            int n = (int)(SampleRate * seconds);
            var arr = new float[n];
            for (int i = 0; i < n; i++) arr[i] = Noise();
            return arr;
        }
    }
}
