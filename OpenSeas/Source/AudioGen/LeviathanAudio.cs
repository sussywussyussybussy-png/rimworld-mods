// Generates the leviathan's sounds as .wav files (run once; not part of the mod DLL).
//   csc LeviathanAudio.cs && LeviathanAudio.exe <outDir>
// Wails: long haunting cries - a slow climbing glide, vowel-like formants that morph, a ghostly high overtone, a
// sub-bass swell, all in a huge underwater reverb. Roars: a distorted, growling bellow with a burst of churned
// water. Groans: low creaking calls (like a hull under strain). Splash and slam: lunge impact and tail slam.
using System;
using System.IO;

static class LeviathanAudio
{
    const int SR = 22050;
    static Random rnd = new Random(7);

    static void Main(string[] args)
    {
        string dir = args.Length > 0 ? args[0] : ".";
        Directory.CreateDirectory(dir);
        for (int i = 0; i < 3; i++) Save(Path.Combine(dir, "Wail" + (i + 1) + ".wav"), Wail(i));
        for (int i = 0; i < 2; i++) Save(Path.Combine(dir, "Roar" + (i + 1) + ".wav"), Roar(i));
        for (int i = 0; i < 2; i++) Save(Path.Combine(dir, "Groan" + (i + 1) + ".wav"), Groan(i));
        Save(Path.Combine(dir, "Splash.wav"), Splash());
        Save(Path.Combine(dir, "Slam.wav"), Slam());
        Console.WriteLine("done");
    }

    // ---------------------------------------------------------------- helpers
    static double Smooth(double t) { t = Math.Max(0, Math.Min(1, t)); return t * t * (3 - 2 * t); }
    static double Env(double t, double len, double a, double r)
    {
        if (t < a) return Smooth(t / a);
        if (t > len - r) return Smooth((len - t) / r);
        return 1;
    }
    static double Formant(double f, double center, double width) { double x = (f - center) / width; return Math.Exp(-x * x); }

    class OnePole { double y; public double a; public OnePole(double cutoff) { a = Math.Exp(-2 * Math.PI * cutoff / SR); } public double Do(double x) { y = (1 - a) * x + a * y; return y; } }

    class Biquad
    {
        double b0, b1, b2, a1, a2, x1, x2, y1, y2;
        public static Biquad Band(double f, double q)
        {
            var b = new Biquad();
            double w = 2 * Math.PI * f / SR, al = Math.Sin(w) / (2 * q), c = Math.Cos(w), a0 = 1 + al;
            b.b0 = al / a0; b.b1 = 0; b.b2 = -al / a0; b.a1 = -2 * c / a0; b.a2 = (1 - al) / a0;
            return b;
        }
        public static Biquad Low(double f, double q)
        {
            var b = new Biquad();
            double w = 2 * Math.PI * f / SR, al = Math.Sin(w) / (2 * q), c = Math.Cos(w), a0 = 1 + al;
            b.b0 = (1 - c) / 2 / a0; b.b1 = (1 - c) / a0; b.b2 = (1 - c) / 2 / a0; b.a1 = -2 * c / a0; b.a2 = (1 - al) / a0;
            return b;
        }
        public static Biquad High(double f, double q)
        {
            var b = new Biquad();
            double w = 2 * Math.PI * f / SR, al = Math.Sin(w) / (2 * q), c = Math.Cos(w), a0 = 1 + al;
            b.b0 = (1 + c) / 2 / a0; b.b1 = -(1 + c) / a0; b.b2 = (1 + c) / 2 / a0; b.a1 = -2 * c / a0; b.a2 = (1 - al) / a0;
            return b;
        }
        public double Do(double x) { double y = b0 * x + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2; x2 = x1; x1 = x; y2 = y1; y1 = y; return y; }
    }

    static double Noise() { return rnd.NextDouble() * 2 - 1; }

    // Schroeder reverb: 4 combs + 2 allpasses.
    static double[] Reverb(double[] dry, double wet, double decay, double damp)
    {
        int[] combs = { 1557, 1617, 1491, 1422 };
        int[] alls = { 225, 556 };
        double scale = SR / 44100.0;
        int tail = (int)(SR * 3.5);
        var outp = new double[dry.Length + tail];
        var bufs = new double[4][]; var idx = new int[4]; var lp = new double[4];
        for (int c = 0; c < 4; c++) bufs[c] = new double[(int)(combs[c] * scale * 2.2)];
        var abufs = new double[2][]; var aidx = new int[2];
        for (int a = 0; a < 2; a++) abufs[a] = new double[(int)(alls[a] * scale * 2.2)];
        for (int i = 0; i < outp.Length; i++)
        {
            double x = i < dry.Length ? dry[i] : 0;
            double s = 0;
            for (int c = 0; c < 4; c++)
            {
                double y = bufs[c][idx[c]];
                lp[c] = y * (1 - damp) + lp[c] * damp;
                bufs[c][idx[c]] = x + lp[c] * decay;
                idx[c] = (idx[c] + 1) % bufs[c].Length;
                s += y;
            }
            s *= 0.25;
            for (int a = 0; a < 2; a++)
            {
                double b = abufs[a][aidx[a]];
                double y = -s + b;
                abufs[a][aidx[a]] = s + b * 0.5;
                aidx[a] = (aidx[a] + 1) % abufs[a].Length;
                s = y;
            }
            outp[i] = x * (1 - wet) + s * wet * 2.2;
        }
        return outp;
    }

    static void Save(string path, double[] data)
    {
        double peak = 1e-9;
        foreach (double v in data) peak = Math.Max(peak, Math.Abs(v));
        double g = 0.89 / peak;
        // Trim silent tail.
        int end = data.Length;
        while (end > SR && Math.Abs(data[end - 1] * g) < 0.0008) end--;
        using (var w = new BinaryWriter(File.Create(path)))
        {
            int bytes = end * 2;
            w.Write(new[] { 'R', 'I', 'F', 'F' }); w.Write(36 + bytes); w.Write(new[] { 'W', 'A', 'V', 'E' });
            w.Write(new[] { 'f', 'm', 't', ' ' }); w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(SR); w.Write(SR * 2); w.Write((short)2); w.Write((short)16);
            w.Write(new[] { 'd', 'a', 't', 'a' }); w.Write(bytes);
            for (int i = 0; i < end; i++)
            {
                double fade = i > end - 400 ? (end - i) / 400.0 : 1;
                w.Write((short)Math.Round(Math.Max(-1, Math.Min(1, data[i] * g * fade)) * 32000));
            }
        }
    }

    // ---------------------------------------------------------------- the calls
    static double[] Wail(int v)
    {
        double len = 7.5 + v * 0.8;
        int n = (int)(len * SR);
        var o = new double[n];
        double[] ph = new double[10];
        double phHigh = 0, phSub = 0;
        double peak = 165 + v * 22, low = 52 + v * 6;
        var breath = Biquad.Band(420 + v * 60, 2.5);
        for (int i = 0; i < n; i++)
        {
            double t = (double)i / SR, u = t / len;
            // Glide: rise, a long held cry with a second swell, then a falling moan.
            double f = low + (peak - low) * Smooth(u / 0.32);
            f += (peak * 0.18) * Math.Sin(Math.PI * Smooth((u - 0.35) / 0.3)) * (u > 0.35 && u < 0.65 ? 1 : 0);
            f -= (peak - low * 0.9) * Smooth((u - 0.68) / 0.32);
            f *= 1 + 0.028 * Math.Sin(2 * Math.PI * 4.6 * t + v) * Smooth(u / 0.2);   // vibrato
            f *= 1 + 0.01 * Math.Sin(2 * Math.PI * 0.7 * t);
            double vowel = 0.5 + 0.5 * Math.Sin(2 * Math.PI * (0.18 + v * 0.04) * t);   // "oo" <-> "aa"
            double f1 = 260 + 420 * vowel, f2 = 780 + 500 * vowel;
            double s = 0;
            for (int k = 1; k <= 9; k++)
            {
                ph[k] += 2 * Math.PI * f * k / SR;
                double a = Math.Pow(k, -0.75) * (0.35 + Formant(f * k, f1, 160) + 0.7 * Formant(f * k, f2, 260));
                s += a * Math.Sin(ph[k]);
            }
            phHigh += 2 * Math.PI * (f * 6.5 + 40 * Math.Sin(2 * Math.PI * 0.3 * t)) / SR;
            s += 0.06 * Math.Sin(phHigh) * (0.5 + 0.5 * Math.Sin(2 * Math.PI * 3.1 * t));   // ghostly overtone
            s += 0.05 * breath.Do(Noise());
            phSub += 2 * Math.PI * (30 + 4 * Math.Sin(2 * Math.PI * 0.15 * t)) / SR;
            s += 0.28 * Math.Sin(phSub) * Smooth(u / 0.4) * Smooth((1 - u) / 0.3);
            o[i] = s * Env(t, len, 0.9, 2.2);
        }
        return Reverb(o, 0.5, 0.86, 0.45);
    }

    static double[] Roar(int v)
    {
        double len = 4.2 + v * 0.6;
        int n = (int)(len * SR);
        var o = new double[n];
        double ph = 0, growl = 0;
        var lowN = Biquad.Low(700, 0.8);
        var bodyLp = Biquad.Low(1400, 0.7);
        var res = Biquad.Band(320 + v * 40, 1.8);
        for (int i = 0; i < n; i++)
        {
            double t = (double)i / SR, u = t / len;
            double f = 44 + 34 * Math.Sin(Math.PI * Smooth(u / 0.7)) - 10 * Smooth((u - 0.7) / 0.3) + v * 6;
            f *= 1 + 0.06 * Noise() * 0.3;
            ph += 2 * Math.PI * f / SR;
            // Saw-ish source.
            double saw = 0;
            for (int k = 1; k <= 18; k++) saw += Math.Sin(ph * k) / k;
            // Growl: irregular amplitude flutter.
            growl += (Noise() * 0.5 - growl) * 0.004;
            double am = 0.65 + 0.35 * Math.Sin(2 * Math.PI * (27 + 8 * growl) * t) + 0.25 * growl;
            double s = bodyLp.Do(saw * am);
            s += 0.8 * res.Do(s);
            s += 0.55 * lowN.Do(Noise()) * (0.4 + 0.6 * Math.Exp(-t * 1.5));          // churned water / breath
            s = Math.Tanh(s * 2.2);
            o[i] = s * Env(t, len, 0.12, 1.4);
        }
        return Reverb(o, 0.32, 0.82, 0.5);
    }

    static double[] Groan(int v)
    {
        double len = 3.2 + v * 0.7;
        int n = (int)(len * SR);
        var o = new double[n];
        double[] ph = new double[8];
        var creak = Biquad.Band(190 + v * 30, 3);
        for (int i = 0; i < n; i++)
        {
            double t = (double)i / SR, u = t / len;
            double f = 38 + 30 * Math.Sin(Math.PI * Smooth(u)) + v * 5;
            double s = 0;
            for (int k = 1; k <= 7; k++)
            {
                ph[k] += 2 * Math.PI * f * k / SR;
                s += Math.Pow(k, -0.6) * (0.4 + Formant(f * k, 210, 90)) * Math.Sin(ph[k]);
            }
            double pulse = Math.Pow(0.5 + 0.5 * Math.Sin(2 * Math.PI * (7 + 3 * u) * t), 6);  // creaking
            s = s * (0.55 + 0.45 * pulse) + 0.25 * creak.Do(Noise()) * pulse;
            o[i] = s * Env(t, len, 0.5, 1.2);
        }
        return Reverb(o, 0.45, 0.84, 0.5);
    }

    static double[] Splash()
    {
        double len = 2.4;
        int n = (int)(len * SR);
        var o = new double[n];
        var low = Biquad.Low(900, 0.7); var hiss = Biquad.High(2600, 0.7);
        double ph = 0;
        for (int i = 0; i < n; i++)
        {
            double t = (double)i / SR;
            ph += 2 * Math.PI * (52 - 18 * t) / SR;
            double thump = Math.Sin(ph) * Math.Exp(-t * 5) * 1.2;
            double body = low.Do(Noise()) * Math.Exp(-t * 2.2) * 1.4;
            double spray = hiss.Do(Noise()) * Math.Exp(-t * 3.5) * 0.35 * Smooth(t / 0.05);
            o[i] = Math.Tanh((thump + body + spray) * 1.5);
        }
        return Reverb(o, 0.25, 0.78, 0.5);
    }

    static double[] Slam()
    {
        double len = 3.0;
        int n = (int)(len * SR);
        var o = new double[n];
        var low = Biquad.Low(600, 0.7); var crack = Biquad.Band(1800, 1.2); var rush = Biquad.Low(1500, 0.6);
        double ph = 0;
        for (int i = 0; i < n; i++)
        {
            double t = (double)i / SR;
            ph += 2 * Math.PI * (38 - 12 * t) / SR;
            double thump = Math.Sin(ph) * Math.Exp(-t * 3) * 1.6;
            double c = crack.Do(Noise()) * Math.Exp(-t * 22) * 1.3;
            double body = low.Do(Noise()) * Math.Exp(-t * 1.6) * 1.2;
            double r = rush.Do(Noise()) * Smooth((t - 0.2) / 0.4) * Math.Exp(-(t - 0.2) * 1.1) * 0.6;
            o[i] = Math.Tanh((thump + c + body + r) * 1.4);
        }
        return Reverb(o, 0.3, 0.8, 0.5);
    }
}
