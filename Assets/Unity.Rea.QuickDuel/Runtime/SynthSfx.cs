using System;
using System.Collections.Generic;
using UnityEngine;

namespace Unity.Rea.QuickDuel
{
    // Sounds the original Bushido Coda never shipped, for the events it left silent: synthesized here in code (no sample
    // files), each built once on first use and played on one player that outlives scene changes, so a cue sounded as a
    // scene is left is still heard in the next. Volume and mute come from the listener (SessionAudio), as every other
    // QuickDuel sound's do; each cue's own level sits under the original clips'.
    public static class SynthSfx
    {
        // A strike before the cue: a low, sour buzz under the taunt.
        public const string Fault = "fault";

        // Both strikes landed together: blade on blade, ringing.
        public const string Clash = "clash";

        // Neither duelist struck: a breath of wind over the arena.
        public const string Hush = "hush";

        // The match is decided and its verdict room is up: one deep gong.
        public const string Gong = "gong";

        // Backing out (the credits closed, the duel left for the menu): a short falling blip.
        public const string Back = "back";

        // A character of the intro's story typed out: a soft key tap.
        public const string Type = "type";

        private const int Rate = 44100;

        private static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        private static AudioSource player;

        // Every cue played, in order, for tests and debugging.
        public static List<string> Played { get; } = new List<string>();

        public static void Play(string cue)
        {
            Played.Add(cue);
            var clip = ClipOf(cue);
            if (clip == null)
                return;
            if (player == null)
            {
                var host = new GameObject("SynthSfx");
                UnityEngine.Object.DontDestroyOnLoad(host);
                player = host.AddComponent<AudioSource>();
                player.playOnAwake = false;
            }
            player.PlayOneShot(clip, LevelOf(cue));
        }

        private static float LevelOf(string cue)
        {
            switch (cue)
            {
                case Fault: return 0.45f;
                case Clash: return 0.55f;
                case Hush: return 0.4f;
                case Gong: return 0.6f;
                case Back: return 0.35f;
                case Type: return 0.12f;
                default: return 0.5f;
            }
        }

        private static AudioClip ClipOf(string cue)
        {
            if (clips.TryGetValue(cue, out var clip) && clip != null)
                return clip;
            var samples = Synthesize(cue);
            if (samples == null)
                return null;
            clip = AudioClip.Create("synth_" + cue, samples.Length, 1, Rate, false);
            clip.SetData(samples, 0);
            clips[cue] = clip;
            return clip;
        }

        private static float[] Synthesize(string cue)
        {
            var noise = new System.Random(cue.GetHashCode());
            switch (cue)
            {
                case Fault:
                    return Render(0.38, t =>
                    {
                        var env = Math.Exp(-t * 7) * Math.Min(1, t * 200);
                        return env * 0.5 * (Square(110 * t) + Square(116.5 * t));
                    });
                case Clash:
                    return Render(0.9, t =>
                    {
                        double ring = 0;
                        double[] partials = { 1870, 2630, 3410, 4790, 6120 };
                        for (var i = 0; i < partials.Length; i++)
                            ring += Math.Sin(2 * Math.PI * partials[i] * t) * Math.Exp(-t * (4 + i * 2)) / (i + 1);
                        var hit = t < 0.02 ? (noise.NextDouble() * 2 - 1) * (1 - t / 0.02) : 0;
                        return 0.6 * ring + 0.5 * hit;
                    });
                case Hush:
                {
                    double low = 0;
                    return Render(1.3, t =>
                    {
                        low += 0.06 * ((noise.NextDouble() * 2 - 1) - low);
                        return 2.5 * low * Math.Sin(Math.PI * t / 1.3);
                    });
                }
                case Gong:
                    return Render(2.8, t =>
                    {
                        var attack = Math.Min(1, t * 80);
                        return attack * (0.55 * Math.Sin(2 * Math.PI * 98 * t) * Math.Exp(-t * 1.2)
                            + 0.3 * Math.Sin(2 * Math.PI * 197.6 * t) * Math.Exp(-t * 1.8)
                            + 0.18 * Math.Sin(2 * Math.PI * 293 * t) * Math.Exp(-t * 2.6)
                            + 0.12 * Math.Sin(2 * Math.PI * 415 * t) * Math.Exp(-t * 3.5));
                    });
                case Back:
                {
                    double phase = 0;
                    return Render(0.08, t =>
                    {
                        phase += 2 * Math.PI * (900 - 5000 * t) / Rate;
                        return Math.Sin(phase) * (1 - t / 0.08);
                    });
                }
                case Type:
                    return Render(0.025, t => (noise.NextDouble() * 2 - 1) * Math.Exp(-t * 260));
                default:
                    return null;
            }
        }

        private static double Square(double cycles) => cycles - Math.Floor(cycles) < 0.5 ? 1 : -1;

        private static float[] Render(double seconds, Func<double, double> sample)
        {
            var samples = new float[(int)(seconds * Rate)];
            for (var i = 0; i < samples.Length; i++)
                samples[i] = Mathf.Clamp((float)sample((double)i / Rate), -1f, 1f);
            return samples;
        }
    }
}
