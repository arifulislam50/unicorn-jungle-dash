using UnityEngine;

namespace UnicornJungle
{
    /// <summary>
    /// Tiny sound effects generated in code, so the game has sound with no audio files.
    /// Replace any of them later with your own AudioClips if you like.
    /// </summary>
    public static class Sfx
    {
        public static AudioClip Jump, DoubleJump, Land, Crystal, Fruit, Power, Hit, Win, Click;
        static AudioSource source;

        public static void Init(GameObject host)
        {
            source = host.AddComponent<AudioSource>();
            source.playOnAwake = false;
            Jump = Sweep("jump", 380, 720, 0.14f, 0.35f);
            DoubleJump = Sweep("double", 520, 1040, 0.16f, 0.35f);
            Land = Noise("land", 0.06f, 0.18f);
            Crystal = Chime("crystal", new[] { 1320f, 1760f }, 0.12f, 0.3f);
            Fruit = Chime("fruit", new[] { 880f, 1110f, 1320f }, 0.2f, 0.3f);
            Power = Chime("power", new[] { 660f, 880f, 1100f, 1320f }, 0.35f, 0.3f);
            Hit = Sweep("hit", 300, 90, 0.35f, 0.45f);
            Win = Chime("win", new[] { 523f, 659f, 784f, 1046f }, 0.6f, 0.35f);
            Click = Chime("click", new[] { 900f }, 0.05f, 0.25f);
        }

        public static void Play(AudioClip clip)
        {
            if (source == null || clip == null || !SaveData.Sound) return;
            source.PlayOneShot(clip);
        }

        const int Rate = 22050;

        static AudioClip Sweep(string name, float f0, float f1, float len, float vol)
        {
            int n = (int)(Rate * len);
            var data = new float[n];
            float phase = 0;
            for (int i = 0; i < n; i++)
            {
                float k = i / (float)n;
                phase += 2f * Mathf.PI * Mathf.Lerp(f0, f1, k) / Rate;
                data[i] = Mathf.Sin(phase) * vol * (1f - k);
            }
            return Make(name, data);
        }

        static AudioClip Chime(string name, float[] notes, float len, float vol)
        {
            int n = (int)(Rate * len);
            var data = new float[n];
            int per = n / notes.Length;
            for (int i = 0; i < n; i++)
            {
                int ni = Mathf.Min(i / Mathf.Max(1, per), notes.Length - 1);
                float local = (i - ni * per) / (float)Mathf.Max(1, per);
                data[i] = Mathf.Sin(2f * Mathf.PI * notes[ni] * i / Rate) * vol * (1f - local * 0.7f) * (1f - i / (float)n * 0.5f);
            }
            return Make(name, data);
        }

        static AudioClip Noise(string name, float len, float vol)
        {
            int n = (int)(Rate * len);
            var data = new float[n];
            var r = new System.Random(7);
            for (int i = 0; i < n; i++) data[i] = ((float)r.NextDouble() * 2f - 1f) * vol * (1f - i / (float)n);
            return Make(name, data);
        }

        static AudioClip Make(string name, float[] data)
        {
            var clip = AudioClip.Create(name, data.Length, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
