using Raylib_cs;

namespace OutRun.Procedural;

public static class SoundFactory
{
    private const int SampleRate = 44100;

    public static Sound CreateTone(float frequency, float durationSeconds, float volume = 0.5f, int harmonics = 1, float decay = 3.5f, bool square = false)
    {
        int sampleCount = Math.Max(1, (int)(SampleRate * durationSeconds));
        short[] samples = new short[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)SampleRate;
            float env = MathF.Pow(1f - (i / (float)sampleCount), decay);
            float wave = 0f;
            for (int h = 1; h <= harmonics; h++)
            {
                float freq = frequency * h;
                float amp = 1f / h;
                float phase = 2f * MathF.PI * freq * t;
                wave += (square ? MathF.Sign(MathF.Sin(phase)) : MathF.Sin(phase)) * amp;
            }
            wave = Math.Clamp(wave, -1f, 1f);
            samples[i] = (short)(wave * env * volume * short.MaxValue);
        }

        return LoadSoundFromSamples(samples, SampleRate, 1);
    }

    public static Sound CreateSweep(float startFreq, float endFreq, float durationSeconds, float volume = 0.45f, bool noise = false)
    {
        int sampleCount = Math.Max(1, (int)(SampleRate * durationSeconds));
        short[] samples = new short[sampleCount];
        Random rng = new(1234);

        for (int i = 0; i < sampleCount; i++)
        {
            float p = i / (float)sampleCount;
            float t = i / (float)SampleRate;
            float freq = startFreq + (endFreq - startFreq) * p;
            float env = MathF.Pow(1f - p, 2.2f);
            float wave;
            if (noise)
            {
                wave = ((float)rng.NextDouble() * 2f - 1f) * 0.6f;
                wave += MathF.Sin(2f * MathF.PI * freq * t) * 0.4f;
            }
            else
            {
                wave = MathF.Sin(2f * MathF.PI * freq * t);
                wave += MathF.Sin(2f * MathF.PI * freq * 0.5f * t) * 0.35f;
            }
            samples[i] = (short)(Math.Clamp(wave, -1f, 1f) * env * volume * short.MaxValue);
        }

        return LoadSoundFromSamples(samples, SampleRate, 1);
    }

    public static Sound CreateCheckpoint()
    {
        int sr = SampleRate;
        float dur = 0.55f;
        int n = (int)(sr * dur);
        short[] s = new short[n];
        float[] notes = { 659.25f, 880f, 1318.5f };
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)sr;
            int noteIndex = Math.Min(notes.Length - 1, (int)(t / 0.14f));
            float local = (t - noteIndex * 0.14f);
            float env = MathF.Exp(-local * 8f);
            float f = notes[noteIndex];
            float wave = MathF.Sin(2f * MathF.PI * f * t) * 0.7f + MathF.Sin(2f * MathF.PI * f * 2f * t) * 0.2f;
            s[i] = (short)(Math.Clamp(wave, -1f, 1f) * env * 0.45f * short.MaxValue);
        }
        return LoadSoundFromSamples(s, sr, 1);
    }

    public static Sound CreateCountdownBeep(bool isGo)
    {
        float freq = isGo ? 880f : 440f;
        float dur = isGo ? 0.28f : 0.12f;
        return CreateTone(freq, dur, 0.5f, harmonics: 3, decay: 4f, square: false);
    }

    public static Music CreateMusicLoop(float bpm = 118f, int bars = 4)
    {
        int sr = SampleRate;
        float secondsPerBeat = 60f / bpm;
        float duration = bars * 4 * secondsPerBeat;
        int n = (int)(sr * duration);
        short[] samples = new short[n];

        // A minor synthwave-ish progression: Am F C G
        int[] roots = { 57, 53, 60, 55 }; // A3, F3, C4, G3 (MIDI-ish)
        int[] scale = { 0, 3, 7, 12 };   // minor arpeggio
        Random rng = new(7);

        for (int i = 0; i < n; i++)
        {
            float t = i / (float)sr;
            float beatPos = t / secondsPerBeat;
            int beat = (int)beatPos;
            int bar = (beat / 4) % bars;
            float beatFrac = beatPos - beat;

            int root = roots[bar % roots.Length];
            float bassFreq = MidiToFreq(root - 12);
            float arpNote = MidiToFreq(root + scale[beat % scale.Length]);
            float padFreq = MidiToFreq(root);

            // kick on beats 0 and 2
            float kick = 0f;
            if (beat % 2 == 0)
            {
                float kenv = MathF.Exp(-beatFrac * 18f);
                float kfreq = 55f + 90f * MathF.Exp(-beatFrac * 40f);
                kick = MathF.Sin(2f * MathF.PI * kfreq * t) * kenv * 0.55f;
            }

            // bass
            float bassEnv = MathF.Exp(-beatFrac * 6f) * 0.75f + 0.2f;
            float bass = (MathF.Sign(MathF.Sin(2f * MathF.PI * bassFreq * t)) * 0.6f + MathF.Sin(2f * MathF.PI * bassFreq * t) * 0.4f) * bassEnv * 0.22f;

            // arp
            float arpEnv = MathF.Exp(-beatFrac * 10f);
            float arp = MathF.Sin(2f * MathF.PI * arpNote * t) * arpEnv * 0.12f;

            // pad (soft detuned)
            float pad = (MathF.Sin(2f * MathF.PI * padFreq * t) + MathF.Sin(2f * MathF.PI * (padFreq * 1.005f) * t)) * 0.04f;

            // hi-hat noise on offbeats
            float hat = 0f;
            if (beatFrac > 0.5f)
            {
                float henv = MathF.Exp(-(beatFrac - 0.5f) * 40f);
                hat = ((float)rng.NextDouble() * 2f - 1f) * henv * 0.05f;
            }

            float mix = kick + bass + arp + pad + hat;
            mix = MathF.Tanh(mix * 1.2f);
            samples[i] = (short)(mix * 0.7f * short.MaxValue);
        }

        // Loop-friendly fade edges (tiny) to avoid click
        int fade = Math.Min(200, n / 20);
        for (int i = 0; i < fade; i++)
        {
            float a = i / (float)fade;
            samples[i] = (short)(samples[i] * a);
            samples[n - 1 - i] = (short)(samples[n - 1 - i] * a);
        }

        return LoadMusicFromSamples(samples, sr, 1);
    }

    public static Music CreateEngineLoop()
    {
        int sr = SampleRate;
        float duration = 0.5f;
        int n = (int)(sr * duration);
        short[] samples = new short[n];
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)sr;
            float baseFreq = 90f;
            float wave = 0f;
            wave += MathF.Sin(2f * MathF.PI * baseFreq * t) * 0.45f;
            wave += MathF.Sin(2f * MathF.PI * baseFreq * 2f * t) * 0.25f;
            wave += MathF.Sign(MathF.Sin(2f * MathF.PI * baseFreq * 1.5f * t)) * 0.12f;
            wave += MathF.Sin(2f * MathF.PI * baseFreq * 4.02f * t) * 0.08f;
            // subtle vibrato
            wave *= 0.9f + 0.1f * MathF.Sin(2f * MathF.PI * 18f * t);
            samples[i] = (short)(Math.Clamp(wave, -1f, 1f) * 0.35f * short.MaxValue);
        }
        // Seamless loop fade
        int fade = 300;
        for (int i = 0; i < fade; i++)
        {
            float a = i / (float)fade;
            short blendedStart = (short)(samples[i] * a + samples[n - fade + i] * (1f - a));
            samples[i] = blendedStart;
            samples[n - fade + i] = (short)(samples[n - fade + i] * a + samples[i] * (1f - a));
        }
        return LoadMusicFromSamples(samples, sr, 1);
    }

    private static float MidiToFreq(int midi) => 440f * MathF.Pow(2f, (midi - 69) / 12f);

    private static Sound LoadSoundFromSamples(short[] samples, int sampleRate, int channels)
    {
        byte[] wav = BuildWav(samples, sampleRate, channels);
        Wave wave = Raylib.LoadWaveFromMemory(".wav", wav);
        Sound sound = Raylib.LoadSoundFromWave(wave);
        Raylib.UnloadWave(wave);
        return sound;
    }

    private static Music LoadMusicFromSamples(short[] samples, int sampleRate, int channels)
    {
        byte[] wav = BuildWav(samples, sampleRate, channels);
        // Raylib.LoadMusicStreamFromMemory keeps a copy internally in recent versions,
        // but to be safe we keep the managed bytes alive by pinning through the stream lifetime is not possible.
        // In practice raylib copies the data; this works for small loops.
        Music music = Raylib.LoadMusicStreamFromMemory(".wav", wav);
        music.Looping = true;
        return music;
    }

    private static byte[] BuildWav(short[] samples, int sampleRate, int channels)
    {
        int bitsPerSample = 16;
        int byteRate = sampleRate * channels * (bitsPerSample / 8);
        short blockAlign = (short)(channels * (bitsPerSample / 8));
        int dataSize = samples.Length * sizeof(short);

        using var ms = new MemoryStream(44 + dataSize);
        using var bw = new BinaryWriter(ms);
        bw.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
        bw.Write(36 + dataSize);
        bw.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
        bw.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
        bw.Write(16);
        bw.Write((short)1); // PCM
        bw.Write((short)channels);
        bw.Write(sampleRate);
        bw.Write(byteRate);
        bw.Write(blockAlign);
        bw.Write((short)bitsPerSample);
        bw.Write(System.Text.Encoding.ASCII.GetBytes("data"));
        bw.Write(dataSize);
        foreach (short s in samples)
            bw.Write(s);
        bw.Flush();
        return ms.ToArray();
    }
}
