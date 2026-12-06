// GodAudio.cs - procedural audio for the Open Seas final boss, "God".
//
// Everything is synthesized from nothing: no samples, no downloads, no libraries.
// C# 5 only (compiles with the .NET Framework csc.exe).
//
//   csc -nologo -optimize+ -out:godaudio.exe GodAudio.cs
//   godaudio.exe <mod root> [theme|shots|verify]
//
// Writes  Music\God.wav                 (the looping boss theme)
//         Sounds\OpenSeas\God\*.wav     (one-shots)
// All files: 16-bit PCM, mono, 44100 Hz, plain RIFF/WAVE with only "fmt " and "data".
//
// The theme is an original composition: D minor, 48 BPM, 4/4, 20 bars = 100.0 s exactly,
// rendered with a 10 s tail that is wrapped round and mixed into the start so it loops.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;

namespace OpenSeasAudioGen
{
    // ------------------------------------------------------------------ small DSP parts

    sealed class Rng
    {
        uint s;
        public Rng(uint seed)
        {
            s = seed * 2654435761u + 12345u;
            if (s == 0) s = 1;
            for (int i = 0; i < 8; i++) NextU();
        }
        public uint NextU() { s ^= s << 13; s ^= s >> 17; s ^= s << 5; return s; }
        public double Uni() { return NextU() * (1.0 / 4294967296.0); }
        public double Bi() { return Uni() * 2.0 - 1.0; }
        public double Range(double a, double b) { return a + (b - a) * Uni(); }
    }

    /// <summary>Zavalishin TPT state-variable filter; safe to modulate.</summary>
    sealed class Svf
    {
        double ic1, ic2, a1, a2, a3;
        public double K = 1.0;
        public double Low, Band, High;
        public void Set(double fc, double q)
        {
            if (fc > Program.SR * 0.45) fc = Program.SR * 0.45;
            if (fc < 8.0) fc = 8.0;
            double g = Math.Tan(Math.PI * fc / Program.SR);
            K = 1.0 / q;
            a1 = 1.0 / (1.0 + g * (g + K));
            a2 = g * a1;
            a3 = g * a2;
        }
        public void Tick(double x)
        {
            double v3 = x - ic2;
            double v1 = a1 * ic1 + a2 * v3;
            double v2 = ic2 + a2 * ic1 + a3 * v3;
            ic1 = 2.0 * v1 - ic1;
            ic2 = 2.0 * v2 - ic2;
            Low = v2; Band = v1; High = x - K * v1 - v2;
        }
        /// <summary>Band-pass with unity gain at the centre frequency.</summary>
        public double BandN { get { return Band * K; } }
    }

    /// <summary>RBJ biquad, transposed direct form II.</summary>
    sealed class Biquad
    {
        double b0, b1, b2, a1, a2, z1, z2;
        Biquad(double nb0, double nb1, double nb2, double na0, double na1, double na2)
        {
            b0 = nb0 / na0; b1 = nb1 / na0; b2 = nb2 / na0; a1 = na1 / na0; a2 = na2 / na0;
        }
        public static Biquad LP(double f, double q)
        {
            double w = 2.0 * Math.PI * f / Program.SR, c = Math.Cos(w), al = Math.Sin(w) / (2.0 * q);
            return new Biquad((1 - c) / 2, 1 - c, (1 - c) / 2, 1 + al, -2 * c, 1 - al);
        }
        public static Biquad HP(double f, double q)
        {
            double w = 2.0 * Math.PI * f / Program.SR, c = Math.Cos(w), al = Math.Sin(w) / (2.0 * q);
            return new Biquad((1 + c) / 2, -(1 + c), (1 + c) / 2, 1 + al, -2 * c, 1 - al);
        }
        public static Biquad BP(double f, double q)
        {
            double w = 2.0 * Math.PI * f / Program.SR, c = Math.Cos(w), al = Math.Sin(w) / (2.0 * q);
            return new Biquad(al, 0, -al, 1 + al, -2 * c, 1 - al);
        }
        public static Biquad Peak(double f, double q, double db)
        {
            double A = Math.Pow(10.0, db / 40.0);
            double w = 2.0 * Math.PI * f / Program.SR, c = Math.Cos(w), al = Math.Sin(w) / (2.0 * q);
            return new Biquad(1 + al * A, -2 * c, 1 - al * A, 1 + al / A, -2 * c, 1 - al / A);
        }
        public static Biquad HighShelf(double f, double db)
        {
            double A = Math.Pow(10.0, db / 40.0);
            double w = 2.0 * Math.PI * f / Program.SR, c = Math.Cos(w), al = Math.Sin(w) / 2.0 * Math.Sqrt(2.0);
            double sq = 2.0 * Math.Sqrt(A) * al;
            return new Biquad(A * ((A + 1) + (A - 1) * c + sq), -2 * A * ((A - 1) + (A + 1) * c), A * ((A + 1) + (A - 1) * c - sq),
                              (A + 1) - (A - 1) * c + sq, 2 * ((A - 1) - (A + 1) * c), (A + 1) - (A - 1) * c - sq);
        }
        public static Biquad LowShelf(double f, double db)
        {
            double A = Math.Pow(10.0, db / 40.0);
            double w = 2.0 * Math.PI * f / Program.SR, c = Math.Cos(w), al = Math.Sin(w) / 2.0 * Math.Sqrt(2.0);
            double sq = 2.0 * Math.Sqrt(A) * al;
            return new Biquad(A * ((A + 1) - (A - 1) * c + sq), 2 * A * ((A - 1) - (A + 1) * c), A * ((A + 1) - (A - 1) * c - sq),
                              (A + 1) + (A - 1) * c + sq, -2 * ((A - 1) + (A + 1) * c), (A + 1) + (A - 1) * c - sq);
        }
        public double Tick(double x)
        {
            double y = b0 * x + z1;
            z1 = b1 * x - a1 * y + z2;
            z2 = b2 * x - a2 * y;
            return y;
        }
        public void Run(double[] x)
        {
            for (int i = 0; i < x.Length; i++) x[i] = Tick(x[i]);
        }
    }

    /// <summary>Low-passed noise with unit standard deviation; used for turbulence and jitter.</summary>
    sealed class SlowNoise
    {
        double y, c, norm;
        Rng r;
        public SlowNoise(double fc, Rng rng)
        {
            c = 1.0 - Math.Exp(-2.0 * Math.PI * fc / Program.SR);
            norm = 1.0 / Math.Sqrt((1.0 / 3.0) * c / (2.0 - c));
            r = rng;
        }
        public double Next() { y += c * (r.Bi() - y); return y * norm; }
    }

    /// <summary>Parameters of one bowed-string section (or the solo violin, or the choir source).</summary>
    sealed class StrP
    {
        public int Voices = 4;
        public double Detune = 8.0;      // +/- cents spread over the desks
        public double Attack = 0.15;     // s
        public double Release = 0.30;    // s
        public double VibDepth = 12.0;   // +/- cents
        public double VibRate = 5.5;     // Hz
        public double VibDelay = 0.30;   // s before vibrato starts
        public double VibRamp = 0.50;    // s to reach full depth
        public double LpBase = 500.0;    // Hz, cutoff with no bow pressure
        public double LpRange = 2500.0;  // Hz, added at full bow pressure
        public double LpQ = 0.75;
        public double Noise = 0.05;      // bow noise
        public double Drift = 3.0;       // cents of slow intonation wander
        public double Swell = 0.15;      // messa di voce depth over the note
    }

    static class Program
    {
        public const int SR = 44100;
        const double TwoPi = Math.PI * 2.0;
        const int CTRL = 16; // control-rate divider (must be a power of two)

        // ------------------------------------------------------------------ helpers

        static double Smooth(double u)
        {
            if (u <= 0.0) return 0.0;
            if (u >= 1.0) return 1.0;
            return u * u * (3.0 - 2.0 * u);
        }
        static double Midi(double m) { return 440.0 * Math.Pow(2.0, (m - 69.0) / 12.0); }
        static double Db(double v) { return 20.0 * Math.Log10(Math.Max(v, 1e-12)); }
        static double FromDb(double d) { return Math.Pow(10.0, d / 20.0); }
        static string F(double v, int digits) { return v.ToString("F" + digits, CultureInfo.InvariantCulture); }

        static double Peak(double[] x)
        {
            double p = 0;
            for (int i = 0; i < x.Length; i++) { double a = Math.Abs(x[i]); if (a > p) p = a; }
            return p;
        }
        static double Rms(double[] x, int from, int to)
        {
            if (from < 0) from = 0;
            if (to > x.Length) to = x.Length;
            if (to <= from) return 0;
            double s = 0;
            for (int i = from; i < to; i++) s += x[i] * x[i];
            return Math.Sqrt(s / (to - from));
        }
        static double Rms(double[] x) { return Rms(x, 0, x.Length); }
        static double MaxWinRms(double[] x, double winSec)
        {
            int w = (int)(winSec * SR), hop = w / 2;
            double best = 0;
            if (w >= x.Length) return Rms(x);
            for (int s = 0; s + w <= x.Length; s += hop)
            {
                double r = Rms(x, s, s + w);
                if (r > best) best = r;
            }
            return best;
        }
        static void Scale(double[] x, double g) { for (int i = 0; i < x.Length; i++) x[i] *= g; }
        static void NormPeak(double[] x, double peak)
        {
            double p = Peak(x);
            if (p > 1e-12) Scale(x, peak / p);
        }
        static void Fade(double[] x, double inSec, double outSec)
        {
            int ni = (int)(inSec * SR), no = (int)(outSec * SR), n = x.Length;
            for (int i = 0; i < ni && i < n; i++) x[i] *= Smooth(i / (double)ni);
            for (int i = 0; i < no && i < n; i++) x[n - 1 - i] *= Smooth(i / (double)no);
        }
        static void AddBuf(double[] dst, double[] src, int pos, double amp)
        {
            for (int i = 0; i < src.Length; i++)
            {
                int j = pos + i;
                if (j >= 0 && j < dst.Length) dst[j] += amp * src[i];
            }
        }
        static void AddBufCirc(double[] dst, double[] src, int pos, double amp)
        {
            int n = dst.Length;
            for (int i = 0; i < src.Length; i++)
            {
                int j = (pos + i) % n;
                if (j < 0) j += n;
                dst[j] += amp * src[i];
            }
        }
        /// <summary>tanh waveshaper; the result has peak 1.</summary>
        static void SoftClip(double[] x, double drive)
        {
            double p = Peak(x);
            if (p < 1e-12) return;
            double k = 1.0 / Math.Tanh(drive);
            for (int i = 0; i < x.Length; i++) x[i] = Math.Tanh(drive * x[i] / p) * k;
        }

        /// <summary>Look-ahead peak limiter: gain ramps down before a peak and recovers after it.
        /// With circular=true the gain curve is continuous across the loop seam.</summary>
        static void Limit(double[] x, double ceil, bool circular)
        {
            int n = x.Length;
            double[] g = new double[n];
            for (int i = 0; i < n; i++)
            {
                double a = Math.Abs(x[i]);
                g[i] = a > ceil ? ceil / a : 1.0;
            }
            double up = 1.0 / (0.006 * SR);   // look-ahead slope
            double rel = 1.0 / (0.120 * SR);  // release slope
            int passes = circular ? 2 : 1;
            for (int p = 0; p < passes; p++)
            {
                for (int i = n - 1; i >= 0; i--)
                {
                    double next = (i == n - 1) ? (circular ? g[0] : 1.0) : g[i + 1];
                    if (g[i] > next + up) g[i] = next + up;
                }
            }
            for (int p = 0; p < passes; p++)
            {
                for (int i = 0; i < n; i++)
                {
                    double prev = (i == 0) ? (circular ? g[n - 1] : 1.0) : g[i - 1];
                    if (g[i] > prev + rel) g[i] = prev + rel;
                }
            }
            for (int i = 0; i < n; i++) x[i] *= g[i];
        }

        // ------------------------------------------------------------------ reverb

        /// <summary>Hall reverb: 4 series allpass diffusers into an 8-line feedback delay network
        /// (Hadamard feedback matrix) with one-pole damping in each line. Returns the wet signal only.</summary>
        static double[] Reverb(double[] x, double rt60, double damp, double preDelay, double size)
        {
            int n = x.Length;
            double[] y = new double[n];
            int[] baseD = { 1423, 1777, 2137, 2503, 2909, 3331, 3767, 4211 };
            const int K = 8;
            int[] d = new int[K];
            double[][] buf = new double[K][];
            int[] pos = new int[K];
            double[] g = new double[K];
            double[] lp = new double[K];
            double[] o = new double[K];
            for (int k = 0; k < K; k++)
            {
                d[k] = Math.Max(8, (int)(baseD[k] * size));
                buf[k] = new double[d[k]];
                g[k] = Math.Pow(10.0, -3.0 * d[k] / (rt60 * SR));
            }
            int[] apD = { 223, 337, 443, 557 };
            double[][] ap = new double[4][];
            int[] apPos = new int[4];
            for (int a = 0; a < 4; a++) ap[a] = new double[Math.Max(4, (int)(apD[a] * Math.Sqrt(size)))];
            const double apG = 0.6;
            int pd = Math.Max(1, (int)(preDelay * SR));
            double[] pdb = new double[pd];
            int pdPos = 0;
            double norm = 1.0 / Math.Sqrt(8.0);
            for (int i = 0; i < n; i++)
            {
                double inp = pdb[pdPos];
                pdb[pdPos] = x[i];
                if (++pdPos >= pd) pdPos = 0;
                for (int a = 0; a < 4; a++)
                {
                    double[] ab = ap[a];
                    int p = apPos[a];
                    double dl = ab[p];
                    double ov = dl - apG * inp;
                    ab[p] = inp + apG * ov;
                    if (++p >= ab.Length) p = 0;
                    apPos[a] = p;
                    inp = ov;
                }
                double sum = 0;
                for (int k = 0; k < K; k++)
                {
                    double v = buf[k][pos[k]];
                    lp[k] = v + damp * (lp[k] - v);
                    o[k] = lp[k] * g[k];
                    sum += ((k & 1) == 0) ? o[k] : -o[k];
                }
                y[i] = sum;
                for (int len = 1; len < K; len <<= 1)
                {
                    for (int j = 0; j < K; j += len << 1)
                    {
                        for (int m = j; m < j + len; m++)
                        {
                            double a = o[m], b = o[m + len];
                            o[m] = a + b; o[m + len] = a - b;
                        }
                    }
                }
                for (int k = 0; k < K; k++)
                {
                    buf[k][pos[k]] = inp + o[k] * norm;
                    if (++pos[k] >= d[k]) pos[k] = 0;
                }
            }
            return y;
        }

        /// <summary>Adds reverb in place; wetDb is the wet RMS relative to the dry RMS.</summary>
        static void AddReverb(double[] x, double rt60, double wetDb, double damp, double size)
        {
            double[] send = new double[x.Length];
            Biquad hp = Biquad.HP(90.0, 0.707);
            for (int i = 0; i < x.Length; i++) send[i] = hp.Tick(x[i]);
            double[] wet = Reverb(send, rt60, damp, 0.012, size);
            double rw = Rms(wet), rd = Rms(x);
            if (rw < 1e-12) return;
            double g = rd * FromDb(wetDb) / rw;
            for (int i = 0; i < x.Length; i++) x[i] += g * wet[i];
        }

        // ------------------------------------------------------------------ bowed string

        /// <summary>One bowed note for a whole section: several slightly detuned polyBLEP sawtooth
        /// voices with delayed vibrato and intonation drift, pitch-synchronous bow noise, and a
        /// low-pass that opens with bow pressure (the envelope). Optional portamento from fromMidi
        /// and an optional per-sample pitch offset curve (semitones).</summary>
        static void StringNote(double[] bus, double t0, double dur, double midi, double fromMidi, double glide,
                               double vel, StrP p, Rng rng, double[] pitchOfs)
        {
            int start = (int)Math.Round(t0 * SR);
            if (start < 0) start = 0;
            int nOn = Math.Max(1, (int)Math.Round(dur * SR));
            int nRel = Math.Max(1, (int)(p.Release * SR));
            int full = nOn + nRel;
            int total = full;
            if (start + total > bus.Length) total = bus.Length - start;
            if (total <= 0) return;
            int V = p.Voices;
            double[] ph = new double[V], inc = new double[V], det = new double[V];
            double[] vph = new double[V], vinc = new double[V], vdep = new double[V];
            double[] dph = new double[V], dinc = new double[V], vg = new double[V];
            for (int v = 0; v < V; v++)
            {
                ph[v] = rng.Uni();
                det[v] = V == 1 ? 0.0 : p.Detune * (2.0 * v / (V - 1) - 1.0) + rng.Bi() * p.Detune * 0.25;
                vph[v] = rng.Uni() * TwoPi;
                vinc[v] = TwoPi * p.VibRate * (1.0 + 0.06 * rng.Bi()) * CTRL / SR;
                vdep[v] = p.VibDepth * (1.0 + 0.2 * rng.Bi());
                dph[v] = rng.Uni() * TwoPi;
                dinc[v] = TwoPi * rng.Range(0.15, 0.5) * CTRL / SR;
                vg[v] = 1.0 + 0.15 * rng.Bi();
            }
            double f0 = Midi(midi);
            bool glideOn = !double.IsNaN(fromMidi) && glide > 0.0;
            double glideSemi = glideOn ? fromMidi - midi : 0.0;
            Svf lp = new Svf();
            double norm = 1.0 / Math.Sqrt(V);
            double env = 0.0, envStep = 0.0, last0 = 0.0, noiseAmt = p.Noise;
            const double K = 0.00057762265; // ln(2)/1200: cents to frequency ratio, first order
            double brightVel = 0.45 + 0.55 * vel;
            for (int i = 0; i < total; i++)
            {
                if ((i & (CTRL - 1)) == 0)
                {
                    int j = i + CTRL;
                    double t = j / (double)SR;
                    double a = t < p.Attack ? 0.5 - 0.5 * Math.Cos(Math.PI * t / p.Attack) : 1.0;
                    double r = j < nOn ? 1.0 : (j >= full ? 0.0 : 0.5 + 0.5 * Math.Cos(Math.PI * (j - nOn) / (double)nRel));
                    double sw = 1.0 - p.Swell + p.Swell * Math.Sin(Math.PI * Math.Min(1.0, t / dur));
                    envStep = (a * r * sw - env) / CTRL;

                    double tc = i / (double)SR;
                    double semi = 0.0;
                    if (glideOn && tc < glide) semi += glideSemi * (1.0 - Smooth(tc / glide));
                    if (pitchOfs != null) semi += pitchOfs[Math.Min(pitchOfs.Length - 1, i)];
                    double fb = semi == 0.0 ? f0 : f0 * Math.Pow(2.0, semi / 12.0);
                    double vibAmt = (tc - p.VibDelay) / p.VibRamp;
                    if (vibAmt < 0) vibAmt = 0; else if (vibAmt > 1) vibAmt = 1;
                    for (int v = 0; v < V; v++)
                    {
                        vph[v] += vinc[v];
                        dph[v] += dinc[v];
                        double cents = det[v] + p.Drift * Math.Sin(dph[v]) + vdep[v] * vibAmt * Math.Sin(vph[v]);
                        inc[v] = fb * (1.0 + cents * K) / SR;
                    }
                    lp.Set(p.LpBase + p.LpRange * env * brightVel, p.LpQ);
                    noiseAmt = p.Noise * (1.0 + 2.0 * Math.Exp(-tc / 0.06)); // scratchier at the bow change
                }
                env += envStep;
                double s = 0.0;
                for (int v = 0; v < V; v++)
                {
                    double dt = inc[v];
                    double q = ph[v] + dt;
                    if (q >= 1.0) q -= 1.0;
                    ph[v] = q;
                    double saw = 2.0 * q - 1.0;
                    if (q < dt) { double u = q / dt; saw -= (u + u - u * u - 1.0); }
                    else if (q > 1.0 - dt) { double u = (q - 1.0) / dt; saw -= (u * u + u + u + 1.0); }
                    if (v == 0) last0 = saw;
                    s += saw * vg[v];
                }
                double xin = (s * norm + rng.Bi() * noiseAmt * (0.7 + 0.5 * last0)) * env;
                lp.Tick(xin);
                bus[start + i] += lp.Low * vel;
            }
        }

        /// <summary>Instrument body: fixed resonances in parallel with some of the direct signal.</summary>
        static void Body(double[] x, double scale, double dry, double wet)
        {
            double[] f = { 280, 450, 700, 1100, 2800 };
            double[] q = { 5.0, 5.0, 4.0, 3.5, 2.2 };
            double[] g = { 1.0, 0.9, 0.6, 0.55, 0.7 };
            Biquad[] b = new Biquad[5];
            for (int k = 0; k < 5; k++) b[k] = Biquad.BP(f[k] * scale, q[k]);
            for (int i = 0; i < x.Length; i++)
            {
                double s = x[i];
                double y = dry * s;
                for (int k = 0; k < 5; k++) y += wet * g[k] * b[k].Tick(s);
                x[i] = y;
            }
        }

        /// <summary>Slowly morphing "oh/ah" vowel filter for the choir pad.</summary>
        static void Formant(double[] x)
        {
            Svf f1 = new Svf(), f2 = new Svf(), f3 = new Svf(), f4 = new Svf();
            f3.Set(2550, 11); f4.Set(3250, 12);
            for (int i = 0; i < x.Length; i++)
            {
                if ((i & 63) == 0)
                {
                    double t = i / (double)SR;
                    f1.Set(500 + 110 * Math.Sin(TwoPi * 0.050 * t), 5.0);
                    f2.Set(880 + 190 * Math.Sin(TwoPi * 0.037 * t + 1.0), 7.5);
                }
                double s = x[i];
                f1.Tick(s); f2.Tick(s); f3.Tick(s); f4.Tick(s);
                x[i] = 0.07 * s + 1.0 * f1.BandN + 0.6 * f2.BandN + 0.24 * f3.BandN + 0.12 * f4.BandN;
            }
        }

        // ------------------------------------------------------------------ percussion and clockwork

        /// <summary>Soft timpani stroke with a bass-drum layer underneath.</summary>
        static void Timp(double[] bus, double t0, double midi, double vel, Rng rng)
        {
            int start = (int)Math.Round(t0 * SR);
            int n = (int)(2.8 * SR);
            if (start + n > bus.Length) n = bus.Length - start;
            if (n <= 0) return;
            double f = Midi(midi);
            double[] ratio = { 1.0, 1.5, 1.99, 2.44, 2.89 };
            double[] amps = { 1.0, 0.5, 0.28, 0.16, 0.09 };
            double[] taus = { 0.85, 0.55, 0.40, 0.28, 0.20 };
            double[] ph = new double[5], e = new double[5], dec = new double[5];
            for (int p = 0; p < 5; p++)
            {
                e[p] = amps[p] * Math.Pow(vel, 0.5 * p);
                dec[p] = Math.Exp(-1.0 / (taus[p] * SR));
            }
            Svf th = new Svf();
            th.Set(300 + 500 * vel, 0.7);
            double thE = 0.5, thDec = Math.Exp(-1.0 / (0.010 * SR));
            double subE = 0.7, subDec = Math.Exp(-1.0 / (0.28 * SR));
            double bendE = 0.035 * vel, bendDec = Math.Exp(-1.0 / (0.035 * SR));
            double subB = 14.0, subBDec = Math.Exp(-1.0 / (0.03 * SR));
            double subPh = 0;
            for (int i = 0; i < n; i++)
            {
                double att = i < 176 ? i / 176.0 : 1.0;
                double bend = 1.0 + bendE; bendE *= bendDec;
                double s = 0;
                for (int p = 0; p < 5; p++)
                {
                    ph[p] += f * ratio[p] * bend / SR;
                    if (ph[p] >= 1.0) ph[p] -= 1.0;
                    s += e[p] * Math.Sin(TwoPi * ph[p]);
                    e[p] *= dec[p];
                }
                th.Tick(rng.Bi() * thE); thE *= thDec;
                subPh += (46.0 + subB) / SR; subB *= subBDec;
                if (subPh >= 1.0) subPh -= 1.0;
                double sub = subE * Math.Sin(TwoPi * subPh); subE *= subDec;
                bus[start + i] += vel * att * (s + th.Low * 2.0 + sub);
            }
        }

        static void AddDamped(double[] x, double t0, double f, double tau, double amp, double phase)
        {
            int s = (int)(t0 * SR);
            int n = (int)(tau * 9.0 * SR);
            for (int i = 0; i < n; i++)
            {
                int j = s + i;
                if (j < 0 || j >= x.Length) continue;
                double t = i / (double)SR;
                double att = t < 0.0003 ? t / 0.0003 : 1.0;
                x[j] += amp * att * Math.Exp(-t / tau) * Math.Sin(TwoPi * f * t + phase);
            }
        }

        static void AddClick(double[] x, double t0, double fc, double amp, Rng rng)
        {
            int s = (int)(t0 * SR);
            int n = (int)(0.012 * SR);
            Svf bp = new Svf();
            bp.Set(fc, 1.5);
            for (int i = 0; i < n; i++)
            {
                int j = s + i;
                if (j < 0 || j >= x.Length) break;
                double t = i / (double)SR;
                bp.Tick(rng.Bi() * Math.Exp(-t / 0.0006));
                x[j] += amp * 2.2 * bp.BandN;
            }
        }

        const double TickLead = 0.008; // the main impulse sits this far into a MakeTick buffer

        /// <summary>One watch tick (escapement: unlock, impulse, drop) with a small metallic ring.
        /// ps scales every pitch; the result has peak 1.</summary>
        static double[] MakeTick(double ps, uint seed)
        {
            int n = (int)(0.25 * SR);
            double[] x = new double[n];
            Rng rng = new Rng(seed);
            AddClick(x, 0.0015, 5200 * ps, 0.22, rng);
            AddClick(x, TickLead, 2700 * ps, 1.0, rng);
            AddClick(x, 0.0150, 3600 * ps, 0.30, rng);
            AddDamped(x, TickLead, 410 * ps, 0.011, 0.90, 0.0);
            AddDamped(x, TickLead, 830 * ps, 0.007, 0.45, 1.0);
            AddDamped(x, TickLead, 1630 * ps, 0.005, 0.30, 2.0);
            AddDamped(x, TickLead, 3150 * ps, 0.040, 0.10, 0.5);
            AddDamped(x, TickLead, 4730 * ps, 0.030, 0.075, 1.1);
            AddDamped(x, TickLead, 6390 * ps, 0.022, 0.05, 2.0);
            AddDamped(x, TickLead, 8120 * ps, 0.014, 0.03, 0.3);
            Fade(x, 0.0, 0.01);
            NormPeak(x, 1.0);
            return x;
        }

        // ------------------------------------------------------------------ the theme

        const double BPM = 48.0;
        const double BEAT = 60.0 / BPM; // 1.25 s
        const int BARS = 20;

        const int DM = 0, DMC = 1, CM = 2, BB = 3, AM = 4, ASUS = 5, FM = 6, GM = 7;
        static readonly string[] ChordName = { "Dm", "Dm/C", "C", "Bb", "A", "Asus4", "F", "Gm" };
        //                                     Dm  Dm/C  C   Bb   A  Asus  F   Gm
        static readonly int[] BassNote =   { 26, 36, 36, 34, 33, 33, 29, 31 }; // contrabasses
        static readonly int[] CelloRoot =  { 38, 36, 36, 34, 33, 33, 41, 43 }; // cellos, root
        static readonly int[] CelloFifth = { 45, 45, 43, 41, 40, 40, 36, 38 }; // cellos, fifth
        static readonly int[] PulseNote =  { 38, 36, 36, 34, 33, 33, 41, 43 };
        static readonly int[][] PadNotes =
        {
            new int[] { 50, 57, 62, 65 }, // Dm    D3 A3 D4 F4
            new int[] { 50, 57, 62, 65 }, // Dm/C
            new int[] { 48, 55, 60, 64 }, // C     C3 G3 C4 E4
            new int[] { 50, 58, 62, 65 }, // Bb    D3 Bb3 D4 F4
            new int[] { 52, 57, 61, 64 }, // A     E3 A3 C#4 E4
            new int[] { 52, 57, 62, 64 }, // Asus4 E3 A3 D4 E4
            new int[] { 53, 57, 60, 65 }, // F     F3 A3 C4 F4
            new int[] { 50, 55, 58, 62 }  // Gm    D3 G3 Bb3 D4
        };

        // One entry per bar; -1 = two beats Bb then two beats A, -2 = two beats Asus4 then two beats A.
        static readonly int[] BarChord = { DM, DMC, BB, AM,  DM, CM, BB, AM,  FM, CM, GM, AM,  DM, BB, FM, CM,  GM, -1, DM, -2 };

        //                                     1     2     3     4     5     6     7     8     9     10    11    12    13    14    15    16    17    18    19    20
        static readonly double[] LowDyn =   { 0.56, 0.56, 0.58, 0.60, 0.64, 0.64, 0.66, 0.68, 0.76, 0.76, 0.80, 0.84, 0.96, 0.96, 1.00, 1.00, 1.00, 0.96, 0.66, 0.54 };
        static readonly double[] PadDyn =   { 0.00, 0.00, 0.26, 0.32, 0.48, 0.50, 0.52, 0.55, 0.66, 0.68, 0.72, 0.78, 0.92, 0.94, 1.00, 1.00, 1.00, 0.95, 0.50, 0.26 };
        static readonly int[] PadCount =    { 0,    0,    2,    2,    3,    3,    3,    3,    4,    4,    4,    4,    4,    4,    4,    4,    4,    4,    4,    2 };
        static readonly double[] ChoirDyn = { 0.00, 0.00, 0.00, 0.00, 0.00, 0.00, 0.00, 0.00, 0.00, 0.00, 0.35, 0.50, 0.80, 0.85, 1.00, 1.00, 1.00, 0.90, 0.40, 0.00 };
        static readonly double[] TimpDyn =  { 0.32, 0.30, 0.32, 0.34, 0.42, 0.40, 0.42, 0.45, 0.58, 0.55, 0.60, 0.65, 0.95, 0.80, 0.90, 0.85, 0.95, 0.80, 0.50, 0.32 };
        static readonly double[] PulseDyn = { 0.00, 0.00, 0.00, 0.00, 0.00, 0.00, 0.00, 0.00, 0.45, 0.45, 0.50, 0.55, 0.70, 0.70, 0.75, 0.75, 0.75, 0.70, 0.00, 0.00 };
        static readonly double[] SoloDyn =  { 0.00, 0.00, 0.00, 0.00, 0.62, 0.62, 0.66, 0.68, 0.78, 0.80, 0.80, 0.84, 1.00, 1.00, 1.00, 1.00, 1.00, 0.95, 0.60, 0.00 };

        // The melody (original). Columns: bar, beat (0-based), length in beats, MIDI note, portamento into it, accent.
        static readonly double[,] Melody =
        {
            // statement, bars 5-8 (Dm | C | Bb | A)
            { 5, 0.0, 2.0, 62, 0, 0.90 }, { 5, 2.0, 1.0, 69, 1, 1.00 }, { 5, 3.0, 0.5, 65, 0, 0.85 }, { 5, 3.5, 0.5, 67, 0, 0.85 },
            { 6, 0.0, 3.0, 64, 0, 0.95 }, { 6, 3.0, 1.0, 67, 0, 0.90 },
            { 7, 0.0, 1.5, 65, 0, 0.95 }, { 7, 1.5, 0.5, 64, 0, 0.85 }, { 7, 2.0, 1.0, 62, 0, 0.90 }, { 7, 3.0, 1.0, 70, 1, 1.00 },
            { 8, 0.0, 2.5, 69, 0, 1.00 }, { 8, 2.5, 0.5, 67, 0, 0.85 }, { 8, 3.0, 1.0, 64, 0, 0.85 },
            // answer, bars 9-12 (F | C | Gm | A)
            { 9, 0.0, 2.0, 72, 1, 1.00 }, { 9, 2.0, 1.0, 69, 0, 0.90 }, { 9, 3.0, 0.5, 72, 0, 0.90 }, { 9, 3.5, 0.5, 74, 0, 0.95 },
            { 10, 0.0, 1.5, 76, 0, 1.00 }, { 10, 1.5, 0.5, 74, 0, 0.90 }, { 10, 2.0, 1.0, 72, 0, 0.90 }, { 10, 3.0, 1.0, 67, 0, 0.85 },
            { 11, 0.0, 2.0, 70, 0, 0.95 }, { 11, 2.0, 0.5, 69, 0, 0.85 }, { 11, 2.5, 0.5, 67, 0, 0.85 }, { 11, 3.0, 1.0, 74, 1, 1.00 },
            { 12, 0.0, 3.0, 73, 0, 1.00 }, { 12, 3.0, 1.0, 76, 1, 1.00 },
            // the big statement, an octave up, bars 13-18 (Dm | Bb | F | C | Gm | Bb A)
            { 13, 0.0, 2.0, 74, 0, 1.00 }, { 13, 2.0, 1.0, 81, 1, 1.00 }, { 13, 3.0, 0.5, 77, 0, 0.90 }, { 13, 3.5, 0.5, 79, 0, 0.90 },
            { 14, 0.0, 1.5, 77, 0, 0.95 }, { 14, 1.5, 0.5, 76, 0, 0.90 }, { 14, 2.0, 1.0, 74, 0, 0.90 }, { 14, 3.0, 1.0, 82, 1, 1.00 },
            { 15, 0.0, 2.5, 81, 0, 1.00 }, { 15, 2.5, 0.5, 79, 0, 0.90 }, { 15, 3.0, 1.0, 77, 0, 0.90 },
            { 16, 0.0, 1.5, 76, 0, 0.95 }, { 16, 1.5, 0.5, 77, 0, 0.90 }, { 16, 2.0, 2.0, 79, 0, 1.00 },
            { 17, 0.0, 2.0, 82, 1, 1.00 }, { 17, 2.0, 0.5, 81, 0, 0.90 }, { 17, 2.5, 0.5, 79, 0, 0.90 }, { 17, 3.0, 1.0, 74, 0, 0.90 },
            { 18, 0.0, 1.0, 77, 0, 0.95 }, { 18, 1.0, 1.0, 74, 0, 0.90 }, { 18, 2.0, 1.5, 76, 0, 0.95 }, { 18, 3.5, 0.5, 73, 0, 0.85 },
            // the last long tonic, dying away, bar 19
            { 19, 0.0, 3.0, 74, 0, 1.00 }
        };

        static double BarBeat(int bar1, double beat) { return ((bar1 - 1) * 4 + beat) * BEAT; }

        static void MixBus(string name, double[] bus, double targetDb, double sendAmt, double[] dry, double[] send, bool byPeak)
        {
            double m = byPeak ? Peak(bus) : MaxWinRms(bus, 5.0);
            if (m < 1e-9) return;
            double g = FromDb(targetDb) / m;
            for (int i = 0; i < bus.Length; i++)
            {
                double v = bus[i] * g;
                dry[i] += v;
                send[i] += v * sendAmt;
            }
            Console.WriteLine("    bus {0,-8} gain {1,7} dB  -> {2} {3} dB", name, F(Db(g), 1), byPeak ? "peak" : "loudest-5s-rms", F(targetDb, 1));
        }

        static double[] MakeTheme()
        {
            int beatN = (int)Math.Round(BEAT * SR); // 55125
            int L = beatN * 4 * BARS;               // 4,410,000 samples = 100.0 s
            int tailN = 10 * SR;
            int N = L + tailN;
            double[] dry = new double[N];
            double[] send = new double[N];
            Rng rng = new Rng(4801);

            // harmonic segments
            List<int> sBar = new List<int>(); List<double> sBeat = new List<double>();
            List<double> sLen = new List<double>(); List<int> sCh = new List<int>();
            for (int b = 1; b <= BARS; b++)
            {
                int c = BarChord[b - 1];
                if (c >= 0) { sBar.Add(b); sBeat.Add(0); sLen.Add(4); sCh.Add(c); }
                else
                {
                    sBar.Add(b); sBeat.Add(0); sLen.Add(2); sCh.Add(c == -1 ? BB : ASUS);
                    sBar.Add(b); sBeat.Add(2); sLen.Add(2); sCh.Add(AM);
                }
            }
            int nSeg = sBar.Count;

            StrP pBass = new StrP(); pBass.Voices = 3; pBass.Detune = 6; pBass.Attack = 0.25; pBass.Release = 0.55;
            pBass.VibDepth = 4; pBass.VibRate = 5.0; pBass.VibDelay = 0.5; pBass.LpBase = 260; pBass.LpRange = 1300; pBass.Noise = 0.06; pBass.Swell = 0.2;
            StrP pCello = new StrP(); pCello.Voices = 4; pCello.Detune = 7; pCello.Attack = 0.20; pCello.Release = 0.50;
            pCello.VibDepth = 8; pCello.VibRate = 5.3; pCello.VibDelay = 0.4; pCello.LpBase = 360; pCello.LpRange = 2000; pCello.Noise = 0.05; pCello.Swell = 0.2;
            StrP pPulse = new StrP(); pPulse.Voices = 3; pPulse.Detune = 6; pPulse.Attack = 0.06; pPulse.Release = 0.25;
            pPulse.VibDepth = 3; pPulse.LpBase = 400; pPulse.LpRange = 1800; pPulse.Noise = 0.06; pPulse.Swell = 0.0;
            StrP pPad = new StrP(); pPad.Voices = 4; pPad.Detune = 9; pPad.Attack = 0.22; pPad.Release = 0.50;
            pPad.VibDepth = 10; pPad.VibRate = 5.5; pPad.VibDelay = 0.35; pPad.LpBase = 500; pPad.LpRange = 2600; pPad.Noise = 0.05; pPad.Swell = 0.25;
            StrP pSolo = new StrP(); pSolo.Voices = 1; pSolo.Detune = 0; pSolo.Attack = 0.12; pSolo.Release = 0.20;
            pSolo.VibDepth = 20; pSolo.VibRate = 5.6; pSolo.VibDelay = 0.28; pSolo.VibRamp = 0.55; pSolo.LpBase = 900; pSolo.LpRange = 4500;
            pSolo.Noise = 0.035; pSolo.Drift = 2; pSolo.Swell = 0.2;
            StrP pSoloPorta = new StrP(); pSoloPorta.Voices = 1; pSoloPorta.Detune = 0; pSoloPorta.Attack = 0.07; pSoloPorta.Release = 0.20;
            pSoloPorta.VibDepth = 20; pSoloPorta.VibRate = 5.6; pSoloPorta.VibDelay = 0.34; pSoloPorta.VibRamp = 0.55; pSoloPorta.LpBase = 900; pSoloPorta.LpRange = 4500;
            pSoloPorta.Noise = 0.035; pSoloPorta.Drift = 2; pSoloPorta.Swell = 0.2;
            StrP pSoloLast = new StrP(); pSoloLast.Voices = 1; pSoloLast.Detune = 0; pSoloLast.Attack = 0.14; pSoloLast.Release = 2.2;
            pSoloLast.VibDepth = 18; pSoloLast.VibRate = 5.4; pSoloLast.VibDelay = 0.4; pSoloLast.VibRamp = 0.8; pSoloLast.LpBase = 900; pSoloLast.LpRange = 4000;
            pSoloLast.Noise = 0.035; pSoloLast.Drift = 2; pSoloLast.Swell = 0.1;
            StrP pDbl = new StrP(); pDbl.Voices = 5; pDbl.Detune = 10; pDbl.Attack = 0.16; pDbl.Release = 0.3;
            pDbl.VibDepth = 12; pDbl.VibRate = 5.5; pDbl.VibDelay = 0.3; pDbl.LpBase = 700; pDbl.LpRange = 3000; pDbl.Noise = 0.05; pDbl.Swell = 0.2;
            StrP pChoir = new StrP(); pChoir.Voices = 5; pChoir.Detune = 14; pChoir.Attack = 0.8; pChoir.Release = 1.0;
            pChoir.VibDepth = 14; pChoir.VibRate = 5.0; pChoir.VibDelay = 0.6; pChoir.VibRamp = 1.0; pChoir.LpBase = 800; pChoir.LpRange = 2000;
            pChoir.Noise = 0.10; pChoir.Drift = 5; pChoir.Swell = 0.2;

            // ---- contrabasses and cellos: long bowed roots and fifths
            {
                double[] bass = new double[N], cello = new double[N];
                for (int s = 0; s < nSeg; s++)
                {
                    double t0 = BarBeat(sBar[s], sBeat[s]), dur = sLen[s] * BEAT + 0.05;
                    double dyn = LowDyn[sBar[s] - 1];
                    int c = sCh[s];
                    StringNote(bass, t0, dur, BassNote[c], double.NaN, 0, dyn, pBass, rng, null);
                    StringNote(cello, t0, dur, CelloRoot[c], double.NaN, 0, dyn, pCello, rng, null);
                    StringNote(cello, t0, dur, CelloFifth[c], double.NaN, 0, dyn * 0.8, pCello, rng, null);
                }
                Body(bass, 0.40, 0.6, 0.8);
                Body(cello, 0.55, 0.6, 0.8);
                MixBus("bass", bass, -8.0, 0.5, dry, send, false);
                MixBus("cello", cello, -9.5, 0.7, dry, send, false);
            }

            // ---- cellos again: a slow octave pulse on the eighths (root on the beat, octave on the "and")
            {
                double[] pulse = new double[N];
                for (int s = 0; s < nSeg; s++)
                {
                    double dyn = PulseDyn[sBar[s] - 1];
                    if (dyn <= 0) continue;
                    int c = sCh[s];
                    int steps = (int)(sLen[s] * 2);
                    for (int k = 0; k < steps; k++)
                    {
                        double beat = sBeat[s] + k * 0.5;
                        bool on = (k % 2) == 0;
                        double v = dyn * (on ? (beat == 0.0 ? 1.0 : 0.85) : 0.7);
                        StringNote(pulse, BarBeat(sBar[s], beat), 0.42, PulseNote[c] + (on ? 0 : 12), double.NaN, 0, v, pPulse, rng, null);
                    }
                }
                Body(pulse, 0.55, 0.6, 0.8);
                MixBus("pulse", pulse, -17.0, 0.6, dry, send, false);
            }

            // ---- violas and violins: the chords in slow half-note bow strokes
            {
                double[] pad = new double[N];
                for (int s = 0; s < nSeg; s++)
                {
                    int bar = sBar[s];
                    double dyn = PadDyn[bar - 1];
                    if (dyn <= 0) continue;
                    int c = sCh[s];
                    int strokes = (int)(sLen[s] / 2);
                    for (int k = 0; k < strokes; k++)
                    {
                        double t0 = BarBeat(bar, sBeat[s] + k * 2);
                        double v = dyn * ((k % 2) == 0 ? 1.0 : 0.9);
                        for (int j = 0; j < PadCount[bar - 1]; j++)
                            StringNote(pad, t0, 2 * BEAT + 0.05, PadNotes[c][j], double.NaN, 0, v, pPad, rng, null);
                        if (bar >= 13 && bar <= 18)
                        {
                            StringNote(pad, t0, 2 * BEAT + 0.05, PadNotes[c][2] + 12, double.NaN, 0, v * 0.7, pPad, rng, null);
                            StringNote(pad, t0, 2 * BEAT + 0.05, PadNotes[c][3] + 12, double.NaN, 0, v * 0.6, pPad, rng, null);
                        }
                    }
                }
                Body(pad, 0.85, 0.5, 0.9);
                Biquad.LP(4500.0, 0.6).Run(pad);
                MixBus("pad", pad, -12.0, 1.0, dry, send, false);
            }

            // ---- solo violin, and in the big statement a violin section doubling it an octave below
            {
                double[] solo = new double[N], dbl = new double[N];
                int nm = Melody.GetLength(0);
                double prev = double.NaN;
                for (int m = 0; m < nm; m++)
                {
                    int bar = (int)Melody[m, 0];
                    double t0 = BarBeat(bar, Melody[m, 1]);
                    double dur = Melody[m, 2] * BEAT;
                    double note = Melody[m, 3];
                    bool porta = Melody[m, 4] > 0.5 && !double.IsNaN(prev);
                    double v = SoloDyn[bar - 1] * Melody[m, 5];
                    StrP p = bar == 19 ? pSoloLast : (porta ? pSoloPorta : pSolo);
                    double glide = Math.Abs(note - prev) > 6 ? 0.20 : 0.15;
                    StringNote(solo, t0, dur, note, porta ? prev : double.NaN, porta ? glide : 0, v, p, rng, null);
                    if (bar >= 13 && bar <= 18)
                        StringNote(dbl, t0, dur, note - 12, double.NaN, 0, v, pDbl, rng, null);
                    prev = note;
                }
                Body(solo, 1.0, 0.45, 1.0);
                Biquad.LP(4800.0, 0.6).Run(solo); // take the synthetic fizz off the top of the saw
                Body(dbl, 1.0, 0.5, 0.9);
                MixBus("solo", solo, -11.5, 1.0, dry, send, false);
                MixBus("dbl", dbl, -17.0, 1.0, dry, send, false);
            }

            // ---- low wordless choir, second half only
            {
                double[] choir = new double[N];
                for (int s = 0; s < nSeg; s++)
                {
                    int bar = sBar[s];
                    double dyn = ChoirDyn[bar - 1];
                    if (dyn <= 0) continue;
                    int c = sCh[s];
                    double t0 = BarBeat(bar, sBeat[s]), dur = sLen[s] * BEAT;
                    for (int j = 0; j < 3; j++)
                        StringNote(choir, t0, dur, PadNotes[c][j], double.NaN, 0, dyn * (j == 0 ? 1.0 : 0.85), pChoir, rng, null);
                }
                Formant(choir);
                MixBus("choir", choir, -15.0, 1.2, dry, send, false);
            }

            // ---- soft timpani / bass drum on the downbeats
            {
                double[] timp = new double[N];
                int si = 0;
                for (int b = 1; b <= BARS; b++)
                {
                    while (sBar[si] != b) si++;
                    Timp(timp, BarBeat(b, 0), PulseNote[sCh[si]], TimpDyn[b - 1], rng);
                    if (b >= 13 && b <= 18)
                    {
                        int c2 = (si + 1 < nSeg && sBar[si + 1] == b) ? sCh[si + 1] : sCh[si];
                        Timp(timp, BarBeat(b, 2), PulseNote[c2], TimpDyn[b - 1] * 0.5, rng);
                    }
                }
                // a quiet roll under the last two beats of bar 12, swelling into the big statement
                for (int k = 0; k < 24; k++)
                    Timp(timp, BarBeat(12, 2.0 + k / 12.0), 45, 0.05 + 0.30 * Math.Pow(k / 23.0, 1.5), rng);
                MixBus("timp", timp, -7.0, 0.6, dry, send, true);
            }

            // ---- hall
            Biquad sendHp = Biquad.HP(100.0, 0.707);
            sendHp.Run(send);
            double[] wet = Reverb(send, 4.4, 0.28, 0.030, 1.0);
            Biquad wetLp = Biquad.LP(6500.0, 0.707);
            wetLp.Run(wet);
            double wetG = Rms(dry, 0, L) * FromDb(-3.5) / Math.Max(1e-12, Rms(wet, 0, L));
            for (int i = 0; i < N; i++) dry[i] += wetG * wet[i];
            Console.WriteLine("    hall wet gain {0} dB (wet sits 3.5 dB under the dry mix)", F(Db(wetG), 1));

            // ---- master tone: clear the subsonics, ease the deepest octave a little
            Biquad hp = Biquad.HP(27.0, 0.707);
            hp.Run(dry);
            Biquad shelf = Biquad.LowShelf(90.0, MasterLowShelfDb); // 0 dB = flat; kept as the one knob for the deepest octave
            shelf.Run(dry);

            // ---- wrap the tail round onto the start: this is what makes the loop seamless
            double[] o = new double[L];
            for (int i = 0; i < L; i++) o[i] = dry[i];
            for (int i = 0; i < tailN; i++) o[i] += dry[L + i];

            // ---- the watch: tick on every beat, softer tock on every "and"; dry
            double musicRms = Rms(o);
            double[] tick = MakeTick(1.0, 7001), tock = MakeTick(0.8, 7002);
            int lead = (int)Math.Round(TickLead * SR);
            for (int k = 0; k < BARS * 4; k++)
            {
                AddBufCirc(o, tick, k * beatN - lead, musicRms * FromDb(TickDb));
                AddBufCirc(o, tock, k * beatN + beatN / 2 - lead, musicRms * FromDb(TickDb - 3.5));
            }

            // ---- level: about -17.5 dBFS RMS, peaks held at -1 dBFS by a look-ahead limiter
            double ceil = FromDb(-1.0);
            double pk = Peak(o), rms = Rms(o);
            double rmsAtPeak = Db(rms * ceil / pk);
            double g;
            if (rmsAtPeak < -18.0) g = FromDb(-17.3) / rms;
            else if (rmsAtPeak > -16.0) g = FromDb(-16.5) / rms;
            else g = ceil / pk;
            Scale(o, g);
            Console.WriteLine("    pre-limit: crest {0} dB, peak after gain {1} dBFS", F(Db(pk / rms), 1), F(Db(pk * g), 1));
            Limit(o, ceil, true);
            return o;
        }

        const double MasterLowShelfDb = 0.0;
        const double TickDb = -4.0;

        // ------------------------------------------------------------------ one-shots

        static void FinishShot(double[] x, double peakDb, double fadeIn, double fadeOut, double drive)
        {
            if (drive > 0) SoftClip(x, drive);
            Biquad.HP(18.0, 0.707).Run(x); // no DC offset (an asymmetric wave through the shaper leaves one)
            Fade(x, fadeIn, fadeOut);
            NormPeak(x, FromDb(peakDb));
        }

        static double[] MakeHorn()
        {
            int n = (int)(5.0 * SR);
            double[] x = new double[n];
            Rng rng = new Rng(21);
            const double f0 = 124.0;
            const int H = 26;
            double[] hAmp = new double[H + 1];
            for (int h = 1; h <= H; h++)
                hAmp[h] = (h % 2 == 1) ? 1.0 / Math.Pow(h, 1.0) : 0.16 / Math.Pow(h, 1.1); // hollow: odd harmonics rule
            SlowNoise drift = new SlowNoise(1.3, rng), buzz = new SlowNoise(40, rng);
            Svf b1 = new Svf(), b2 = new Svf(), bh = new Svf();
            bh.Set(1800, 0.7);
            double ph = 0;
            for (int i = 0; i < n; i++)
            {
                double t = i / (double)SR;
                double env = Smooth((t - 0.10) / 0.65) * (0.55 + 0.45 * Smooth((t - 0.5) / 1.4)) * (1.0 - Smooth((t - 2.7) / 1.0));
                double cents = -75.0 * Math.Exp(-t / 0.20)
                             + 9.0 * Math.Sin(TwoPi * 4.3 * t + 1.5 * Math.Sin(TwoPi * 0.7 * t)) * Smooth((t - 0.6) / 0.9)
                             + 6.0 * drift.Next()
                             - 50.0 * Smooth((t - 3.0) / 0.7);
                double f = f0 * Math.Pow(2.0, cents / 1200.0);
                ph += f / SR;
                if (ph >= 1.0) ph -= 1.0;
                double r = Math.Pow(Math.Max(env, 1e-6), 0.28), e = 1.0, s = 0.0;
                for (int h = 1; h <= H; h++)
                {
                    s += hAmp[h] * e * Math.Sin(TwoPi * h * ph);
                    e *= r; // upper harmonics arrive as the player blows harder
                }
                s *= 1.0 + 0.05 * buzz.Next();
                if ((i & 15) == 0) { b1.Set(3.0 * f, 3.0); b2.Set(5.0 * f, 3.0); }
                double nz = rng.Bi();
                b1.Tick(nz); b2.Tick(nz); bh.Tick(nz);
                double breathEnv = 0.9 * Smooth(t / 0.04) * Math.Exp(-t / 0.30) + 0.10 * env;
                double breath = breathEnv * (1.2 * b1.BandN + 0.8 * b2.BandN + 0.25 * bh.High);
                x[i] = 0.5 * env * s + 0.45 * breath;
            }
            Biquad cav = Biquad.Peak(430, 2.0, 5.0), cav2 = Biquad.Peak(1150, 3.0, 3.0), top = Biquad.LP(5200, 0.707);
            for (int i = 0; i < n; i++) x[i] = top.Tick(cav2.Tick(cav.Tick(x[i])));
            AddReverb(x, 3.0, -5.0, 0.3, 1.0);
            FinishShot(x, -2.0, 0.003, 0.5, 0);
            return x;
        }

        static double[] MakeTickShot(bool tock)
        {
            double[] x = MakeTick(tock ? 0.78 : 1.0, tock ? 5002u : 5001u);
            // a little extra case weight for the close-up version
            AddDamped(x, TickLead, tock ? 150 : 190, 0.014, 0.35, 0.0);
            FinishShot(x, -3.0, 0.0, 0.02, 0);
            return x;
        }

        static double[] MakeWind()
        {
            int n = (int)(2.5 * SR);
            double[] x = new double[n];
            Rng rng = new Rng(41);
            double t = 0.04;
            // two turns of the crown: each a ratcheting run that speeds up and rises in pitch
            for (int run = 0; run < 2; run++)
            {
                int count = run == 0 ? 11 : 13;
                for (int k = 0; k < count; k++)
                {
                    double u = k / (double)(count - 1);
                    double ps = (run == 0 ? 0.80 : 1.0) + (run == 0 ? 0.7 : 0.9) * u;
                    double amp = 0.55 + 0.35 * u + 0.08 * rng.Bi();
                    AddClick(x, t, 2400 * ps, amp, rng);
                    AddDamped(x, t, 1500 * ps, 0.0045, amp * 0.5, 0.0);
                    AddDamped(x, t, 3450 * ps, 0.0030, amp * 0.3, 1.0);
                    AddDamped(x, t, 330 * ps, 0.0040, amp * 0.35, 0.0);
                    t += (run == 0 ? 0.075 : 0.064) - (run == 0 ? 0.030 : 0.030) * u + 0.003 * rng.Bi();
                }
                t += 0.12;
            }
            // the single bell-like "ting"
            double tt = t + 0.10;
            double[] ratio = { 1.0, 2.756, 5.404, 8.933 };
            double[] amps = { 1.0, 0.5, 0.25, 0.08 };
            double[] taus = { 0.34, 0.22, 0.12, 0.06 };
            for (int p = 0; p < 4; p++)
            {
                AddDamped(x, tt, 1760.0 * ratio[p], taus[p], 0.7 * amps[p], 0.0);
                AddDamped(x, tt, 1760.0 * ratio[p] * 1.004, taus[p] * 0.9, 0.3 * amps[p], 0.7);
            }
            AddClick(x, tt, 5000, 0.35, rng);
            AddReverb(x, 0.9, -14.0, 0.2, 0.5);
            FinishShot(x, -3.0, 0.0, 0.08, 0);
            return x;
        }

        static double[] MakeStop()
        {
            int n = (int)(2.5 * SR);
            double[] x = new double[n];
            Rng rng = new Rng(61);
            // the big tick
            double[] tk = MakeTick(0.72, 611);
            AddBuf(x, tk, (int)(0.02 * SR), 0.75);
            AddDamped(x, 0.028, 105, 0.060, 0.65, 0.0);
            AddDamped(x, 0.028, 58, 0.090, 0.40, 0.0);
            // everything sucked down a drain
            const double w0 = 0.14, w1 = 1.60;
            Svf bp = new Svf(), bp2 = new Svf();
            double ph1 = 0, ph2 = 0, ph3 = 0;
            int i0 = (int)(w0 * SR), i1 = (int)(w1 * SR);
            for (int i = i0; i < i1; i++)
            {
                double u = (i - i0) / (double)(i1 - i0);
                double a = Smooth(u / 0.12) * (0.2 + 0.8 * Math.Pow(u, 1.6)) * (1.0 - Smooth((u - 0.965) / 0.035));
                double fc = 5200.0 * Math.Pow(70.0 / 5200.0, Math.Pow(u, 0.85));
                if ((i & 15) == 0) { bp.Set(fc, 2.2); bp2.Set(fc * 0.5, 1.5); }
                double nz = rng.Bi();
                bp.Tick(nz); bp2.Tick(nz);
                double f = 950.0 * Math.Pow(52.0 / 950.0, u);
                ph1 += f / SR; ph2 += f * 1.007 / SR; ph3 += f * 0.5 / SR;
                double tone = 0;
                for (int h = 1; h <= 6; h++) tone += Math.Sin(TwoPi * h * ph1) / h;
                tone = 0.40 * tone + 0.3 * Math.Sin(TwoPi * ph2) + 0.22 * (1.0 - u) * Math.Sin(TwoPi * ph3);
                x[i] += 1.5 * a * (2.6 * bp.BandN + 1.6 * bp2.BandN + 0.5 * tone);
            }
            // dead silence, except a faint high ringing left in the ears
            for (int i = i1; i < n; i++)
            {
                double t = (i - i1) / (double)SR;
                x[i] += 0.040 * Math.Exp(-t / 0.45) * Math.Sin(TwoPi * 6850 * t) + 0.020 * Math.Exp(-t / 0.35) * Math.Sin(TwoPi * 9420 * t);
            }
            FinishShot(x, -1.5, 0.0, 0.05, 0);
            return x;
        }

        static double[] MakeRewind()
        {
            int n = (int)(3.0 * SR);
            double[] x = new double[n];
            Rng rng = new Rng(71);
            const double tc = 2.80; // the closing click
            // bell-ish notes with a hall on them, rendered forwards, then turned round
            int nf = (int)((tc - 0.02) * SR);
            double[] fw = new double[nf];
            double[] tf = { 0.06, 0.62, 1.22, 1.90 };
            double[] ff = { 988, 740, 554, 415 };
            double[] pr = { 1.0, 2.0, 3.01, 4.2 };
            double[] pa = { 1.0, 0.5, 0.3, 0.15 };
            for (int k = 0; k < 4; k++)
                for (int p = 0; p < 4; p++)
                {
                    AddDamped(fw, tf[k], ff[k] * pr[p], 0.40 / (1.0 + 0.3 * p), pa[p] * 0.6, 0.0);
                    AddDamped(fw, tf[k], ff[k] * pr[p] * 1.006, 0.36 / (1.0 + 0.3 * p), pa[p] * 0.4, 1.0);
                }
            AddReverb(fw, 1.6, -4.0, 0.3, 0.8);
            NormPeak(fw, 1.0);
            for (int i = 0; i < nf; i++) x[i] += 0.8 * fw[nf - 1 - i];
            // tape spooling back: a rising whine with accelerating flutter
            Svf nb = new Svf();
            double ph = 0, fl = 0;
            int ic = (int)(tc * SR);
            for (int i = 0; i < ic; i++)
            {
                double u = i / (double)ic;
                double f = 180.0 * Math.Pow(2600.0 / 180.0, Math.Pow(u, 1.3));
                ph += f / SR; if (ph >= 1.0) ph -= 1.0;
                fl += (9.0 + 36.0 * u) / SR;
                double tone = 0;
                for (int h = 1; h <= 5; h++) tone += Math.Sin(TwoPi * h * ph) / (h * h);
                if ((i & 15) == 0) nb.Set(f * 2.0, 4.0);
                nb.Tick(rng.Bi());
                double a = Smooth(u / 0.05) * (0.3 + 0.7 * u) * (1.0 + 0.5 * Math.Sin(TwoPi * fl));
                x[i] += a * (0.22 * tone + 0.5 * nb.BandN);
            }
            // cut dead, then the click
            int cutN = (int)(0.004 * SR);
            for (int i = ic - cutN; i < n; i++) x[i] *= 1.0 - Smooth((i - (ic - cutN)) / (double)cutN);
            NormPeak(x, 0.8);
            double[] tk = MakeTick(1.25, 711);
            AddBuf(x, tk, ic - (int)(TickLead * SR), 1.0);
            FinishShot(x, -2.0, 0.01, 0.02, 0);
            return x;
        }

        static double[] MakeSlam()
        {
            int n = (int)(2.0 * SR);
            double[] x = new double[n];
            Rng rng = new Rng(81);
            int i0 = (int)(0.02 * SR);
            Svf crackHp = new Svf(); crackHp.Set(1500, 0.7);
            Svf crackBp = new Svf(); crackBp.Set(3500, 1.2);
            Svf rum = new Svf(), rum2 = new Svf();
            Svf wat = new Svf(); wat.Set(1800, 0.7);
            Svf slapLp = new Svf(); slapLp.Set(2500, 0.7);
            SlowNoise wob = new SlowNoise(9, rng);
            double phS = 0, phK = 0;
            for (int i = i0; i < n; i++)
            {
                double t = (i - i0) / (double)SR;
                phS += (44.0 + 40.0 * Math.Exp(-t / 0.045)) / SR;
                phK += (140.0 + 50.0 * Math.Exp(-t / 0.03)) / SR;
                double sub = Math.Tanh(2.2 * Math.Sin(TwoPi * phS)) * Math.Exp(-t / 0.32) * Smooth(t / 0.003);
                double sub2 = 0.5 * Math.Sin(TwoPi * 58.0 * t) * Math.Exp(-t / 0.22) * Smooth(t / 0.004);
                double knock = 0.9 * Math.Sin(TwoPi * phK) * Math.Exp(-t / 0.06) + 0.5 * Math.Sin(TwoPi * 310.0 * t) * Math.Exp(-t / 0.035);
                double nz = rng.Bi();
                crackHp.Tick(nz); crackBp.Tick(nz); slapLp.Tick(nz);
                double crack = 2.2 * crackHp.High * Math.Exp(-t / 0.014) + 3.0 * crackBp.BandN * Math.Exp(-t / 0.005)
                             + 1.4 * slapLp.Low * Math.Exp(-t / 0.03); // the flat of the hand
                if ((i & 15) == 0) { double fc = 110.0 + 500.0 * Math.Exp(-t / 0.35); rum.Set(fc, 0.7); rum2.Set(fc, 0.7); }
                double nz2 = rng.Bi();
                rum.Tick(nz2); rum2.Tick(rum.Low);
                double rumble = 8.0 * rum2.Low * Smooth(t / 0.02) * Math.Exp(-t / 0.60) * (1.0 + 0.4 * wob.Next());
                wat.Tick(rng.Bi());
                double water = 1.0 * wat.BandN * Smooth(t / 0.08) * Math.Exp(-t / 0.35);
                x[i] = sub + sub2 + knock + crack + rumble + water;
            }
            // debris coming down afterwards
            for (int k = 0; k < 14; k++)
            {
                double t = 0.15 + 1.15 * Math.Pow(rng.Uni(), 1.3);
                double amp = (0.18 + 0.36 * rng.Uni()) * (1.3 - t);
                AddDamped(x, t, rng.Range(90, 420), rng.Range(0.015, 0.05), amp, 0.0);
                AddClick(x, t, rng.Range(900, 2600), amp * 0.5, rng);
            }
            AddReverb(x, 1.3, -10.0, 0.35, 0.8);
            FinishShot(x, -1.0, 0.0, 0.25, 1.6);
            return x;
        }

        static double[] MakeGale()
        {
            int n = (int)(4.0 * SR);
            double[] x = new double[n];
            Rng rng = new Rng(91);
            Svf b1 = new Svf(), b2 = new Svf(), body = new Svf(), hiss = new Svf(), thLp = new Svf();
            body.Set(180, 0.7); hiss.Set(4000, 0.7); thLp.Set(480, 0.9);
            SlowNoise m1 = new SlowNoise(5, rng), m2 = new SlowNoise(7, rng), jit = new SlowNoise(25, rng);
            double ph = 0;
            for (int i = 0; i < n; i++)
            {
                double t = i / (double)SR;
                double env = Smooth(t / 0.28) * (1.0 - 0.35 * Smooth((t - 0.4) / 1.6)) * Math.Pow(1.0 - Smooth((t - 1.9) / 2.0), 1.5);
                double a = m1.Next(), b = m2.Next();
                if ((i & 15) == 0)
                {
                    b1.Set(380 + 500 * env + 110 * a, 1.1);
                    b2.Set(1500 + 900 * env + 300 * b, 1.6);
                }
                double nz = rng.Bi();
                b1.Tick(nz); b2.Tick(nz); body.Tick(nz); hiss.Tick(nz);
                double wind = 1.6 * b1.BandN + 1.0 * b2.BandN + 2.2 * body.Low + 0.12 * env * hiss.High;
                // the throat under the breath
                double f = (62.0 + 10.0 * env) * (1.0 + 0.02 * jit.Next());
                double dt = f / SR;
                ph += dt; if (ph >= 1.0) ph -= 1.0;
                double saw = 2.0 * ph - 1.0;
                if (ph < dt) { double u = ph / dt; saw -= (u + u - u * u - 1.0); }
                else if (ph > 1.0 - dt) { double u = (ph - 1.0) / dt; saw -= (u * u + u + u + 1.0); }
                thLp.Tick(saw * (1.0 + 0.4 * Math.Sin(TwoPi * 27.0 * t)));
                x[i] = env * (wind * (1.0 + 0.22 * a) + 0.55 * thLp.Low);
            }
            AddReverb(x, 1.5, -12.0, 0.3, 0.8);
            FinishShot(x, -2.0, 0.005, 0.3, 1.3);
            return x;
        }

        static double[] MakeInhale()
        {
            int n = (int)(3.5 * SR);
            double[] x = new double[n];
            Rng rng = new Rng(101);
            Svf b1 = new Svf(), b2 = new Svf(), body = new Svf(), thLp = new Svf();
            body.Set(220, 0.7); thLp.Set(520, 0.9);
            SlowNoise m1 = new SlowNoise(6, rng), jit = new SlowNoise(25, rng);
            double ph = 0, trem = 0;
            const double peakT = 3.15;
            for (int i = 0; i < n; i++)
            {
                double t = i / (double)SR;
                double u = Math.Min(1.0, t / peakT);
                double env = (0.04 + 0.96 * Math.Pow(u, 2.2)) * Smooth(t / 0.15) * (1.0 - Smooth((t - peakT) / 0.22));
                double a = m1.Next();
                if ((i & 15) == 0)
                {
                    double fc = 220.0 * Math.Pow(2400.0 / 220.0, Math.Pow(u, 1.2)) * (1.0 + 0.06 * a);
                    b1.Set(fc, 2.5); b2.Set(fc * 2.6, 3.0);
                }
                double nz = rng.Bi();
                b1.Tick(nz); b2.Tick(nz); body.Tick(nz);
                double wind = 2.0 * b1.BandN + 0.9 * b2.BandN + 1.4 * body.Low;
                double f = (48.0 + 47.0 * u) * (1.0 + 0.02 * jit.Next());
                double dt = f / SR;
                ph += dt; if (ph >= 1.0) ph -= 1.0;
                double saw = 2.0 * ph - 1.0;
                if (ph < dt) { double v = ph / dt; saw -= (v + v - v * v - 1.0); }
                else if (ph > 1.0 - dt) { double v = (ph - 1.0) / dt; saw -= (v * v + v + v + 1.0); }
                thLp.Tick(saw);
                trem += (6.0 + 22.0 * u) / SR;
                x[i] = env * (wind * (1.0 + 0.18 * a) * (1.0 + 0.15 * u * Math.Sin(TwoPi * trem)) + 0.45 * thLp.Low);
            }
            AddReverb(x, 1.2, -13.0, 0.3, 0.7);
            FinishShot(x, -2.0, 0.005, 0.12, 1.3);
            return x;
        }

        static void AddRip(double[] x, double t0, double dur, double amp, Rng rng)
        {
            Svf bp = new Svf(); bp.Set(2600, 0.7);
            Svf hp = new Svf(); hp.Set(900, 0.7);
            int s = (int)(t0 * SR), n = (int)(dur * SR);
            double grain = 0, next = 0;
            double dec = Math.Exp(-1.0 / (0.0025 * SR));
            for (int i = 0; i < n; i++)
            {
                if (s + i >= x.Length) break;
                double u = i / (double)n;
                if (i >= next)
                {
                    grain = 0.5 + 0.5 * rng.Uni();
                    next = i + SR / (80.0 + 260.0 * u) * (0.5 + rng.Uni()); // threads letting go, faster and faster
                }
                grain *= dec;
                double nz = rng.Bi() * grain;
                bp.Tick(nz);
                hp.Tick(bp.BandN + 0.5 * nz);
                double e = Smooth(u / 0.05) * (1.0 - Smooth((u - 0.85) / 0.15)) * (0.6 + 0.4 * u);
                x[s + i] += amp * e * hp.High;
            }
        }

        static double[] MakeWail()
        {
            int n = (int)(6.0 * SR);
            double[] x = new double[n];
            Rng rng = new Rng(111);
            double[] pt = { 0.0, 0.9, 2.0, 3.2, 4.2, 5.0, 6.0 };
            double[] pf = { 62, 78, 150, 380, 540, 600, 400 };
            Svf f1 = new Svf(), f2 = new Svf(), f3 = new Svf(), f4 = new Svf(), chest = new Svf();
            f3.Set(2700, 8); f4.Set(3600, 8);
            SlowNoise jit = new SlowNoise(30, rng), jit2 = new SlowNoise(22, rng);
            double phA = 0, phB = 0, phC = 0, phSub = 0;
            int seg = 0;
            for (int i = 0; i < n; i++)
            {
                double t = i / (double)SR;
                while (seg < pt.Length - 2 && t >= pt[seg + 1]) seg++;
                double u = (t - pt[seg]) / (pt[seg + 1] - pt[seg]);
                double w = 0.5 - 0.5 * Math.Cos(Math.PI * Math.Min(1.0, Math.Max(0.0, u)));
                double fA = Math.Exp(Math.Log(pf[seg]) * (1.0 - w) + Math.Log(pf[seg + 1]) * w);
                double cents = 35.0 * Math.Sin(TwoPi * 6.2 * t) * Smooth((t - 2.5) / 1.5) + 25.0 * jit.Next();
                fA *= Math.Pow(2.0, cents / 1200.0);
                double fB = fA + 5.0 + 22.0 * Smooth((t - 1.0) / 4.0) + 3.0 * jit2.Next(); // the second voice: beats against the first
                double fC = fA * 1.498 + 3.0;
                double climb = Smooth((t - 1.2) / 2.6);
                double sA = Saw(ref phA, fA / SR), sB = Saw(ref phB, fB / SR), sC = Saw(ref phC, fC / SR);
                phSub += 0.5 * fA / SR;
                double rough = 1.0 + (0.25 + 0.4 * climb) * Math.Sin(TwoPi * phSub); // period doubling
                double src = (sA + 0.85 * sB + 0.35 * climb * sC) * rough;
                if ((i & 15) == 0)
                {
                    f1.Set(500 + 450 * climb, 4.0);
                    f2.Set(1000 + 700 * climb, 6.0);
                    chest.Set(300 + 500 * climb, 0.7);
                }
                f1.Tick(src); f2.Tick(src); f3.Tick(src); f4.Tick(src); chest.Tick(src);
                double v = 1.0 * f1.BandN + 0.7 * f2.BandN + 0.4 * f3.BandN + 0.25 * f4.BandN + 0.35 * chest.Low;
                double env = Smooth(t / 0.25) * (0.55 + 0.45 * Smooth((t - 1.0) / 2.5)) * (1.0 - Smooth((t - 5.0) / 1.0));
                x[i] = Math.Tanh(1.8 * env * v);
            }
            // the suit tearing
            double[] rt = { 0.08, 0.42, 0.85, 1.25, 1.62 };
            double[] rd = { 0.28, 0.20, 0.30, 0.22, 0.32 };
            double[] rips = new double[n];
            for (int k = 0; k < 5; k++) AddRip(rips, rt[k], rd[k], 1.0, rng);
            NormPeak(rips, 0.55);
            for (int i = 0; i < n; i++) x[i] += rips[i];
            AddReverb(x, 2.2, -9.0, 0.3, 1.0);
            FinishShot(x, -1.5, 0.003, 0.4, 1.2);
            return x;
        }

        static double Saw(ref double ph, double dt)
        {
            ph += dt;
            if (ph >= 1.0) ph -= 1.0;
            double s = 2.0 * ph - 1.0;
            if (ph < dt) { double u = ph / dt; s -= (u + u - u * u - 1.0); }
            else if (ph > 1.0 - dt) { double u = (ph - 1.0) / dt; s -= (u * u + u + u + 1.0); }
            return s;
        }

        static double[] MakeVoice(int which)
        {
            int n = (int)(1.2 * SR);
            double[] x = new double[n];
            Rng rng = new Rng((uint)(900 + which * 17));
            double[] st, du, fz, am; int[] vw;
            if (which == 1)
            {
                st = new double[] { 0.03, 0.40, 0.72 }; du = new double[] { 0.30, 0.25, 0.38 };
                vw = new int[] { 1, 0, 2 }; fz = new double[] { 64, 60, 55 }; am = new double[] { 0.9, 1.0, 0.8 };
            }
            else if (which == 2)
            {
                st = new double[] { 0.03, 0.50 }; du = new double[] { 0.40, 0.55 };
                vw = new int[] { 2, 0 }; fz = new double[] { 57, 67 }; am = new double[] { 0.85, 1.0 };
            }
            else
            {
                st = new double[] { 0.02, 0.25, 0.47, 0.74 }; du = new double[] { 0.19, 0.18, 0.22, 0.36 };
                vw = new int[] { 0, 3, 1, 2 }; fz = new double[] { 69, 65, 62, 54 }; am = new double[] { 1.0, 0.85, 0.9, 0.8 };
            }
            // vowel formants (a, o, u, e), pulled down for a throat the size of a house
            double[,] vf = { { 730, 1090, 2440 }, { 570, 840, 2410 }, { 300, 870, 2240 }, { 530, 1840, 2480 } };
            const double sc = 0.80;
            double[] closed = { 250, 700, 2200 };
            int ns = st.Length;
            double lastEnd = st[ns - 1] + du[ns - 1];
            Svf r1 = new Svf(), r2 = new Svf(), r3 = new Svf(), chest = new Svf(), asp = new Svf();
            chest.Set(260, 0.8); asp.Set(1500, 0.7);
            SlowNoise jit = new SlowNoise(18, rng);
            double c1 = closed[0], c2 = closed[1], c3 = closed[2], env = 0, pitch = fz[0], ph = 0, tilt = 0;
            double kForm = 1.0 - Math.Exp(-1.0 / (0.025 * SR));
            double kEnv = 1.0 - Math.Exp(-1.0 / (0.008 * SR));
            double kPitch = 1.0 - Math.Exp(-1.0 / (0.040 * SR));
            double kTilt = 1.0 - Math.Exp(-TwoPi * 1800.0 / SR);
            for (int i = 0; i < n; i++)
            {
                double t = i / (double)SR;
                int cur = -1, nxt = ns - 1;
                for (int s = 0; s < ns; s++)
                {
                    if (t >= st[s] && t < st[s] + du[s]) cur = s;
                    if (t < st[s]) { nxt = s; break; }
                }
                double t1, t2, t3, te, tp, fall = 1.0;
                if (cur >= 0)
                {
                    double tau = t - st[cur];
                    t1 = vf[vw[cur], 0] * sc; t2 = vf[vw[cur], 1] * sc; t3 = vf[vw[cur], 2] * sc;
                    te = am[cur] * Smooth(tau / 0.05) * (1.0 - Smooth((tau - (du[cur] - 0.09)) / 0.09));
                    tp = fz[cur];
                    fall = 1.0 - 0.04 * tau / du[cur];
                }
                else
                {
                    t1 = closed[0]; t2 = closed[1]; t3 = closed[2];
                    te = (t > st[0] && t < lastEnd) ? 0.10 : 0.0; // lips closed: a murmur between syllables
                    tp = fz[nxt];
                }
                c1 += kForm * (t1 - c1); c2 += kForm * (t2 - c2); c3 += kForm * (t3 - c3);
                env += kEnv * (te - env);
                pitch += kPitch * (tp - pitch);
                if ((i & 15) == 0) { r1.Set(c1, 4.5); r2.Set(c2, 6.5); r3.Set(c3, 8.0); }
                double f = pitch * fall * (1.0 + 0.012 * jit.Next());
                double saw = Saw(ref ph, f / SR);
                tilt += kTilt * (saw - tilt);
                asp.Tick(rng.Bi());
                double src = tilt + 0.04 * asp.High;
                r1.Tick(src); r2.Tick(src); r3.Tick(src); chest.Tick(src);
                x[i] = env * (1.0 * r1.BandN + 0.8 * r2.BandN + 0.4 * r3.BandN + 0.07 * chest.Low);
            }
            AddReverb(x, 1.0, -13.0, 0.35, 0.6);
            FinishShot(x, -2.0, 0.003, 0.06, 1.2);
            return x;
        }

        static double[] MakeAppear()
        {
            int n = (int)(9.0 * SR);
            double[] x = new double[n];
            Rng rng = new Rng(121);
            // low strings swelling up, and rising three semitones into pitch as they come
            double[] pc = new double[n];
            for (int i = 0; i < n; i++) pc[i] = -3.0 * (1.0 - Smooth(i / (4.6 * SR)));
            StrP lo = new StrP(); lo.Voices = 4; lo.Detune = 8; lo.Attack = 4.7; lo.Release = 3.3;
            lo.VibDepth = 6; lo.VibDelay = 2.0; lo.VibRamp = 2.0; lo.LpBase = 220; lo.LpRange = 3000; lo.Noise = 0.06; lo.Swell = 0.0;
            StrP hi = new StrP(); hi.Voices = 4; hi.Detune = 9; hi.Attack = 4.9; hi.Release = 3.2;
            hi.VibDepth = 10; hi.VibDelay = 2.5; hi.VibRamp = 2.0; hi.LpBase = 300; hi.LpRange = 3400; hi.Noise = 0.05; hi.Swell = 0.0;
            double[] low = new double[n], up = new double[n];
            StringNote(low, 0, 5.4, 26, double.NaN, 0, 1.0, lo, rng, pc);
            StringNote(low, 0, 5.4, 38, double.NaN, 0, 1.0, lo, rng, pc);
            StringNote(low, 0, 5.4, 45, double.NaN, 0, 0.8, lo, rng, pc);
            StringNote(up, 0, 5.5, 50, double.NaN, 0, 0.9, hi, rng, pc);
            StringNote(up, 0, 5.5, 53, double.NaN, 0, 0.8, hi, rng, pc);
            StringNote(up, 0, 5.5, 57, double.NaN, 0, 0.8, hi, rng, pc);
            StringNote(up, 0, 5.5, 62, double.NaN, 0, 0.7, hi, rng, pc);
            Body(low, 0.5, 0.6, 0.8);
            Body(up, 0.85, 0.5, 0.9);
            NormPeak(low, 1.0); NormPeak(up, 0.85);
            for (int i = 0; i < n; i++) x[i] = low[i] + up[i];
            // sub-bass sweeping up underneath
            double ph = 0;
            for (int i = 0; i < n; i++)
            {
                double t = i / (double)SR;
                double f = 28.0 + 27.0 * Smooth(t / 4.9);
                ph += f / SR; if (ph >= 1.0) ph -= 1.0;
                double a = Math.Pow(Smooth(t / 4.9), 2.0) * (t > 5.2 ? Math.Exp(-(t - 5.2) / 1.4) : 1.0);
                x[i] += 0.32 * a * (Math.Sin(TwoPi * ph) + 0.35 * Math.Sin(TwoPi * 2.0 * ph));
            }
            // one toll of a great bell at the peak, with a drum under it
            const double tb = 5.0;
            double[] ratio = { 0.5, 1.0, 1.2, 1.5, 2.0, 2.51, 3.01, 4.17 };
            double[] amps = { 0.8, 1.0, 0.7, 0.4, 0.6, 0.25, 0.2, 0.1 };
            double[] taus = { 3.0, 2.3, 1.8, 1.3, 1.1, 0.8, 0.6, 0.4 };
            double[] bell = new double[n];
            for (int p = 0; p < 8; p++)
            {
                AddDamped(bell, tb, 146.83 * ratio[p], taus[p] / 2.2, amps[p] * 0.6, 0.0);
                AddDamped(bell, tb, 146.83 * ratio[p] * 1.003, taus[p] / 2.4, amps[p] * 0.4, 0.5);
            }
            AddClick(bell, tb, 1800, 0.5, rng);
            double[] drum = new double[n];
            Timp(drum, tb, 38, 1.0, rng);
            NormPeak(bell, 0.75); NormPeak(drum, 0.7);
            for (int i = 0; i < n; i++) x[i] += bell[i] + drum[i];
            AddReverb(x, 3.6, -5.0, 0.3, 1.0);
            Biquad hp = Biquad.HP(24.0, 0.707);
            hp.Run(x);
            Limit(x, Peak(x) * 0.8, false);
            FinishShot(x, -1.5, 0.01, 0.9, 0);
            return x;
        }

        static double[] MakeDeath()
        {
            int n = (int)(8.0 * SR);
            double[] x = new double[n];
            Rng rng = new Rng(131);
            // a great D minor chord, struck whole, then sinking through the floor
            double[] pc = new double[n];
            for (int i = 0; i < n; i++)
            {
                double u = Math.Min(1.0, i / (6.5 * SR));
                pc[i] = -30.0 * Math.Pow(u, 2.2);
            }
            StrP sp = new StrP(); sp.Voices = 4; sp.Detune = 10; sp.Attack = 0.05; sp.Release = 2.0;
            sp.VibDepth = 10; sp.VibDelay = 0.3; sp.LpBase = 500; sp.LpRange = 2600; sp.Noise = 0.06; sp.Swell = 0.0;
            StrP cp = new StrP(); cp.Voices = 5; cp.Detune = 14; cp.Attack = 0.12; cp.Release = 2.0;
            cp.VibDepth = 14; cp.VibRate = 5.0; cp.LpBase = 800; cp.LpRange = 2000; cp.Noise = 0.10; cp.Swell = 0.0;
            double[] str = new double[n], choir = new double[n];
            int[] notes = { 26, 38, 45, 50, 57, 62, 65, 69, 74 };
            double[] vel = { 1.0, 1.0, 0.85, 0.8, 0.8, 0.8, 0.75, 0.7, 0.65 };
            for (int k = 0; k < notes.Length; k++)
                StringNote(str, 0.0, 5.0, notes[k], double.NaN, 0, vel[k], sp, rng, pc);
            int[] cn = { 50, 57, 62, 65 };
            for (int k = 0; k < cn.Length; k++)
                StringNote(choir, 0.0, 5.0, cn[k], double.NaN, 0, 0.9, cp, rng, pc);
            Body(str, 0.8, 0.55, 0.85);
            Formant(choir);
            NormPeak(str, 1.0); NormPeak(choir, 0.45);
            Svf rum = new Svf(); rum.Set(140, 0.7);
            for (int i = 0; i < n; i++)
            {
                double t = i / (double)SR;
                rum.Tick(rng.Bi());
                double rumble = 1.6 * rum.Low * Smooth(t / 1.5) * (1.0 - Smooth((t - 4.0) / 2.5));
                x[i] = (str[i] + choir[i]) * Math.Exp(-t / 3.0) + 0.5 * rumble;
            }
            double[] drum = new double[n];
            Timp(drum, 0.0, 38, 1.0, rng);
            NormPeak(drum, 0.8);
            for (int i = 0; i < n; i++) x[i] += drum[i];
            AddReverb(x, 3.0, -6.0, 0.3, 1.0);
            NormPeak(x, 1.0);
            // the watch running down: ticks slowing, sinking, stopping
            double tt = 0.25, gap = 0.10;
            int k2 = 0;
            double[] clock = new double[n];
            while (tt < 6.7)
            {
                double u = tt / 6.7;
                double[] tk = MakeTick(((k2 % 2) == 0 ? 1.0 : 0.8) * (1.0 - 0.45 * u), (uint)(1310 + k2));
                AddBuf(clock, tk, (int)(tt * SR), 0.55 - 0.2 * u);
                tt += gap;
                gap *= 1.12;
                k2++;
            }
            double[] last = MakeTick(0.42, 1399); // the mainspring lets go
            AddBuf(clock, last, (int)(tt * SR), 0.6);
            AddDamped(clock, tt + TickLead, 95, 0.05, 0.4, 0.0);
            AddReverb(clock, 1.2, -16.0, 0.3, 0.7);
            for (int i = 0; i < n; i++) x[i] += clock[i];
            Biquad hp = Biquad.HP(24.0, 0.707);
            hp.Run(x);
            Limit(x, Peak(x) * 0.8, false);
            FinishShot(x, -1.5, 0.002, 0.4, 0);
            return x;
        }

        // ------------------------------------------------------------------ WAV out

        static void WriteWav(string path, double[] x)
        {
            int n = x.Length;
            byte[] data = new byte[n * 2];
            for (int i = 0; i < n; i++)
            {
                int s = (int)Math.Round(x[i] * 32767.0);
                if (s > 32767) s = 32767;
                if (s < -32767) s = -32767;
                data[2 * i] = (byte)(s & 0xFF);
                data[2 * i + 1] = (byte)((s >> 8) & 0xFF);
            }
            using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            using (BinaryWriter w = new BinaryWriter(fs))
            {
                w.Write(Encoding.ASCII.GetBytes("RIFF"));
                w.Write((int)(36 + data.Length));
                w.Write(Encoding.ASCII.GetBytes("WAVE"));
                w.Write(Encoding.ASCII.GetBytes("fmt "));
                w.Write((int)16);
                w.Write((short)1);        // PCM
                w.Write((short)1);        // mono
                w.Write((int)SR);
                w.Write((int)(SR * 2));   // byte rate
                w.Write((short)2);        // block align
                w.Write((short)16);       // bits
                w.Write(Encoding.ASCII.GetBytes("data"));
                w.Write((int)data.Length);
                w.Write(data);
            }
        }

        // ------------------------------------------------------------------ verification

        static void Fft(double[] re, double[] im)
        {
            int n = re.Length;
            for (int i = 1, j = 0; i < n; i++)
            {
                int bit = n >> 1;
                for (; (j & bit) != 0; bit >>= 1) j ^= bit;
                j ^= bit;
                if (i < j)
                {
                    double tr = re[i]; re[i] = re[j]; re[j] = tr;
                    double ti = im[i]; im[i] = im[j]; im[j] = ti;
                }
            }
            for (int len = 2; len <= n; len <<= 1)
            {
                double ang = -TwoPi / len;
                double wlr = Math.Cos(ang), wli = Math.Sin(ang);
                for (int i = 0; i < n; i += len)
                {
                    double wr = 1.0, wi = 0.0;
                    int half = len >> 1;
                    for (int j = 0; j < half; j++)
                    {
                        int a = i + j, b = a + half;
                        double vr = re[b] * wr - im[b] * wi, vi = re[b] * wi + im[b] * wr;
                        re[b] = re[a] - vr; im[b] = im[a] - vi;
                        re[a] += vr; im[a] += vi;
                        double nwr = wr * wlr - wi * wli;
                        wi = wr * wli + wi * wlr;
                        wr = nwr;
                    }
                }
            }
        }

        /// <summary>Averaged power spectrum of x[from..to), NF/2 bins (Hann, 50% overlap; short input is zero-padded).</summary>
        static double[] PowerSpectrum(double[] x, int from, int to, int NF)
        {
            if (from < 0) from = 0;
            if (to > x.Length) to = x.Length;
            double[] p = new double[NF / 2];
            double[] re = new double[NF], im = new double[NF];
            int len = to - from;
            if (len <= 0) return p;
            int w = Math.Min(NF, len);
            for (int s = from; s == from || s + w <= to; s += Math.Max(1, w / 2))
            {
                for (int i = 0; i < NF; i++)
                {
                    re[i] = i < w ? x[s + i] * (0.5 - 0.5 * Math.Cos(TwoPi * i / w)) : 0.0;
                    im[i] = 0;
                }
                Fft(re, im);
                for (int k = 0; k < NF / 2; k++) p[k] += re[k] * re[k] + im[k] * im[k];
                if (w == len) break;
            }
            return p;
        }

        static double[] BandEnergy(double[] x, int from, int to, double[] edges)
        {
            const int NF = 16384;
            double[] p = PowerSpectrum(x, from, to, NF);
            double[] e = new double[edges.Length + 1];
            for (int k = 1; k < NF / 2; k++)
            {
                double f = k * (double)SR / NF;
                int b = 0;
                while (b < edges.Length && f >= edges[b]) b++;
                e[b] += p[k];
            }
            return e;
        }

        static string BandLine(double[] x, int from, int to)
        {
            double[] e = BandEnergy(x, from, to, new double[] { 120, 500, 2000 });
            double tot = e[0] + e[1] + e[2] + e[3];
            if (tot <= 0) return "(silent)";
            return string.Format("<120 Hz {0,5}%   120-500 Hz {1,5}%   500-2000 Hz {2,5}%   >2000 Hz {3,5}%",
                F(100 * e[0] / tot, 1), F(100 * e[1] / tot, 1), F(100 * e[2] / tot, 1), F(100 * e[3] / tot, 1));
        }

        /// <summary>Spectral centroid and strongest spectral peak of a slice, in Hz.</summary>
        static void Tone(double[] x, int from, int to, out double centroid, out double peakHz)
        {
            const int NF = 16384;
            double[] p = PowerSpectrum(x, from, to, NF);
            double num = 0, den = 0, best = 0;
            int bi = 0;
            for (int k = 2; k < NF / 2; k++)
            {
                double f = k * (double)SR / NF;
                num += f * p[k]; den += p[k];
                if (p[k] > best) { best = p[k]; bi = k; }
            }
            centroid = den > 0 ? num / den : 0;
            peakHz = bi * (double)SR / NF;
        }

        /// <summary>Numeric stand-in for listening: loudness over time, and how the tone moves.</summary>
        static void Shape(string name, double[] x)
        {
            int n = x.Length;
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat("  {0,-8} rms in 8 slices (dBFS):", name);
            for (int s = 0; s < 8; s++) sb.Append(" " + F(Db(Rms(x, s * n / 8, (s + 1) * n / 8)), 0).PadLeft(4));
            sb.Append("   centroid/peak Hz by third:");
            for (int s = 0; s < 3; s++)
            {
                double c, p;
                Tone(x, s * n / 3, (s + 1) * n / 3, out c, out p);
                sb.Append(" " + F(c, 0) + "/" + F(p, 0));
            }
            Console.WriteLine(sb.ToString());
            Console.WriteLine("           {0}", BandLine(x, 0, n));
        }

        /// <summary>Reads a file back the way the mod does: by hand, chunk by chunk.</summary>
        static double[] ReadWav(string path, out string chunks, out string fmt, out int fullScaleRun)
        {
            byte[] b = File.ReadAllBytes(path);
            chunks = ""; fmt = "?"; fullScaleRun = 0;
            if (b.Length < 12 || Encoding.ASCII.GetString(b, 0, 4) != "RIFF" || Encoding.ASCII.GetString(b, 8, 4) != "WAVE")
            {
                chunks = "NOT RIFF/WAVE";
                return new double[0];
            }
            int riffSize = BitConverter.ToInt32(b, 4);
            if (riffSize != b.Length - 8) chunks = "BAD-RIFF-SIZE ";
            int pos = 12;
            double[] x = new double[0];
            int ch = 0, bits = 0;
            while (pos + 8 <= b.Length)
            {
                string id = Encoding.ASCII.GetString(b, pos, 4);
                int size = BitConverter.ToInt32(b, pos + 4);
                chunks += (chunks.Length > 0 && !chunks.EndsWith(" ") ? "," : "") + "'" + id + "'";
                if (id == "fmt ")
                {
                    int tag = BitConverter.ToInt16(b, pos + 8);
                    ch = BitConverter.ToInt16(b, pos + 10);
                    int rate = BitConverter.ToInt32(b, pos + 12);
                    bits = BitConverter.ToInt16(b, pos + 22);
                    fmt = (tag == 1 ? "PCM" : "tag" + tag) + " " + bits + "-bit " + (ch == 1 ? "mono" : ch + "ch") + " " + rate + " Hz";
                }
                else if (id == "data" && bits == 16 && ch == 1)
                {
                    int n = size / 2;
                    x = new double[n];
                    int run = 0;
                    for (int i = 0; i < n; i++)
                    {
                        short s = BitConverter.ToInt16(b, pos + 8 + 2 * i);
                        x[i] = s / 32768.0;
                        if (s >= 32767 || s <= -32767) { run++; if (run > fullScaleRun) fullScaleRun = run; }
                        else run = 0;
                    }
                }
                pos += 8 + size + (size & 1);
            }
            return x;
        }

        static bool Verify(string root, string[] rel)
        {
            bool allOk = true;
            Console.WriteLine();
            Console.WriteLine("VERIFY (files read back from disk)");
            Console.WriteLine("{0,-34} {1,8} {2,10} {3,10} {4,6}  {5,-13} {6}", "file", "dur s", "peak dBFS", "rms dBFS", "FSrun", "chunks", "format / result");
            for (int k = 0; k < rel.Length; k++)
            {
                string path = Path.Combine(root, rel[k]);
                if (!File.Exists(path))
                {
                    Console.WriteLine("{0,-34} MISSING", rel[k]);
                    allOk = false;
                    continue;
                }
                string chunks, fmt; int run;
                double[] x = ReadWav(path, out chunks, out fmt, out run);
                double pk = Peak(x), rms = Rms(x);
                bool okFmt = fmt == "PCM 16-bit mono 44100 Hz" && chunks == "'fmt ','data'";
                bool okClip = run <= 2;
                bool okSilent = x.Length > 0 && Db(pk) > -20.0 && Db(rms) > -45.0;
                double dc = 0;
                for (int i = 0; i < x.Length; i++) dc += x[i];
                if (x.Length > 0) dc /= x.Length;
                bool okDc = Math.Abs(dc) < 0.003;
                bool ok = okFmt && okClip && okSilent && okDc;
                if (!ok) allOk = false;
                Console.WriteLine("{0,-34} {1,8} {2,10} {3,10} {4,6}  {5,-13} {6} {7}", rel[k], F(x.Length / (double)SR, 3), F(Db(pk), 2), F(Db(rms), 2),
                    run, chunks, fmt, ok ? "OK" : ("FAIL" + (okFmt ? "" : " format") + (okClip ? "" : " clipping") + (okSilent ? "" : " silent") + (okDc ? "" : " dc-offset")));
            }

            string themePath = Path.Combine(root, rel[0]);
            if (File.Exists(themePath))
            {
                string chunks, fmt; int run;
                double[] x = ReadWav(themePath, out chunks, out fmt, out run);
                int n = x.Length;
                Console.WriteLine();
                Console.WriteLine("THEME  {0}", rel[0]);
                double bar = 4 * BEAT;
                Console.WriteLine("  length {0} samples = {1} s = {2} bars of {3} s (bar-aligned: {4})", n, F(n / (double)SR, 4), F(n / (bar * SR), 4), F(bar, 2),
                    (n % (int)Math.Round(bar * SR)) == 0 ? "yes" : "NO");
                // seam
                double seam = Math.Abs(x[0] - x[n - 1]);
                double sum = 0, mx = 0;
                int cnt = 0;
                for (int i = 1; i <= 500; i++)
                {
                    double d1 = Math.Abs(x[i] - x[i - 1]), d2 = Math.Abs(x[n - i] - x[n - i - 1]);
                    sum += d1 + d2; cnt += 2;
                    if (d1 > mx) mx = d1;
                    if (d2 > mx) mx = d2;
                }
                double mean = sum / cnt;
                // second difference across the seam versus nearby: catches a kink as well as a step
                double kink = Math.Abs(x[1] - 2 * x[0] + x[n - 1]) + Math.Abs(x[0] - 2 * x[n - 1] + x[n - 2]);
                double kinkRef = 0;
                for (int i = 2; i <= 500; i++)
                {
                    double k1 = Math.Abs(x[i + 1] - 2 * x[i] + x[i - 1]), k2 = Math.Abs(x[n - i] - 2 * x[n - i - 1] + x[n - i - 2]);
                    if (k1 > kinkRef) kinkRef = k1;
                    if (k2 > kinkRef) kinkRef = k2;
                }
                bool seamOk = seam <= mx * 1.5 + 2.0 / 32768.0;
                Console.WriteLine("  seam: |last-first| = {0} (= {1} LSB); neighbouring |diff| over 500 samples each side: mean {2}, max {3}  -> {4}",
                    F(seam, 6), F(seam * 32768, 1), F(mean, 6), F(mx, 6), seamOk ? "OK" : "FAIL");
                Console.WriteLine("  seam curvature: 2nd difference across seam {0}, largest nearby {1}  -> {2}", F(kink / 2, 6), F(kinkRef, 6), kink / 2 <= kinkRef * 1.5 + 2.0 / 32768.0 ? "OK" : "FAIL");
                // The seam falls on a beat, where a tick lands. Compare it with the same instant of other beats inside the piece.
                int beatN2 = (int)Math.Round(BEAT * SR);
                StringBuilder sbb = new StringBuilder("  for comparison, |x[k]-x[k-1]| at the beats that start bars 2, 3, 4, 11, 20:");
                int[] cmpBars = { 2, 3, 4, 11, 20 };
                for (int c = 0; c < cmpBars.Length; c++)
                {
                    int k = (cmpBars[c] - 1) * 4 * beatN2;
                    if (k > 0 && k < n) sbb.Append(" " + F(Math.Abs(x[k] - x[k - 1]), 6));
                }
                Console.WriteLine(sbb.ToString());
                double r0 = Db(Rms(x, 0, 2 * SR)), r1 = Db(Rms(x, n - 2 * SR, n));
                bool endsOk = Math.Abs(r0 - r1) <= 6.0;
                Console.WriteLine("  first 2 s rms {0} dBFS, last 2 s rms {1} dBFS, difference {2} dB  -> {3}", F(r0, 2), F(r1, 2), F(r0 - r1, 2), endsOk ? "OK" : "FAIL");
                if (!seamOk || !endsOk) allOk = false;
                Console.Write("  rms by 10 s window (dBFS):");
                for (int s = 0; s + 10 * SR <= n; s += 10 * SR) Console.Write(" {0}", F(Db(Rms(x, s, s + 10 * SR)), 1));
                Console.WriteLine();
                Console.Write("  rms by bar (dBFS):        ");
                int barN = (int)Math.Round(bar * SR);
                for (int s = 0; s + barN <= n; s += barN) Console.Write(" {0}", F(Db(Rms(x, s, s + barN)), 1));
                Console.WriteLine();
                Console.WriteLine("  spectral balance, share of energy");
                Console.WriteLine("    whole piece      {0}", BandLine(x, 0, n));
                Console.WriteLine("    bars 1-4         {0}", BandLine(x, 0, 4 * barN));
                Console.WriteLine("    bars 5-12        {0}", BandLine(x, 4 * barN, 12 * barN));
                Console.WriteLine("    bars 13-18       {0}", BandLine(x, 12 * barN, 18 * barN));
                Console.WriteLine("    bars 19-20       {0}", BandLine(x, 18 * barN, 20 * barN));
            }

            Console.WriteLine();
            Console.WriteLine("ONE-SHOT SHAPES");
            for (int k = 1; k < rel.Length; k++)
            {
                string path = Path.Combine(root, rel[k]);
                if (!File.Exists(path)) continue;
                string chunks, fmt; int run;
                double[] x = ReadWav(path, out chunks, out fmt, out run);
                Shape(Path.GetFileNameWithoutExtension(path), x);
            }
            Console.WriteLine();
            Console.WriteLine(allOk ? "ALL CHECKS PASSED" : "SOME CHECKS FAILED");
            return allOk;
        }

        // ------------------------------------------------------------------ main

        static void Save(string root, string rel, double[] x, Stopwatch sw)
        {
            string path = Path.Combine(root, rel);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            WriteWav(path, x);
            Console.WriteLine("  wrote {0,-34} {1,7} s   (t+{2} s)", rel, F(x.Length / (double)SR, 2), F(sw.Elapsed.TotalSeconds, 1));
        }

        static int Main(string[] args)
        {
            if (args.Length < 1)
            {
                Console.WriteLine("usage: godaudio <mod root> [theme|shots|verify]");
                return 2;
            }
            string root = args[0];
            string mode = args.Length > 1 ? args[1].ToLowerInvariant() : "all";
            if (!Directory.Exists(root))
            {
                Console.WriteLine("mod root not found: " + root);
                return 2;
            }
            string sd = Path.Combine("Sounds", Path.Combine("OpenSeas", "God"));
            string[] names = { "Horn", "Tick", "Tock", "Wind", "Stop", "Rewind", "Slam", "Gale", "Inhale", "Wail", "Voice1", "Voice2", "Voice3", "Appear", "Death" };
            string[] rel = new string[names.Length + 1];
            rel[0] = Path.Combine("Music", "God.wav");
            for (int i = 0; i < names.Length; i++) rel[i + 1] = Path.Combine(sd, names[i] + ".wav");

            Stopwatch sw = Stopwatch.StartNew();
            if (mode == "all" || mode == "theme")
            {
                Console.WriteLine("Theme: D minor, {0} BPM, {1} bars of 4/4", F(BPM, 0), BARS);
                Console.Write("  chords:");
                for (int b = 0; b < BARS; b++)
                {
                    int c = BarChord[b];
                    Console.Write(" | " + (c >= 0 ? ChordName[c] : (c == -1 ? "Bb A" : "Asus4 A")));
                }
                Console.WriteLine(" |");
                Save(root, rel[0], MakeTheme(), sw);
            }
            if (mode == "all" || mode == "shots")
            {
                Console.WriteLine("One-shots:");
                Save(root, rel[1], MakeHorn(), sw);
                Save(root, rel[2], MakeTickShot(false), sw);
                Save(root, rel[3], MakeTickShot(true), sw);
                Save(root, rel[4], MakeWind(), sw);
                Save(root, rel[5], MakeStop(), sw);
                Save(root, rel[6], MakeRewind(), sw);
                Save(root, rel[7], MakeSlam(), sw);
                Save(root, rel[8], MakeGale(), sw);
                Save(root, rel[9], MakeInhale(), sw);
                Save(root, rel[10], MakeWail(), sw);
                Save(root, rel[11], MakeVoice(1), sw);
                Save(root, rel[12], MakeVoice(2), sw);
                Save(root, rel[13], MakeVoice(3), sw);
                Save(root, rel[14], MakeAppear(), sw);
                Save(root, rel[15], MakeDeath(), sw);
            }
            bool ok = Verify(root, rel);
            Console.WriteLine("total time {0} s", F(sw.Elapsed.TotalSeconds, 1));
            return ok ? 0 : 1;
        }
    }
}
