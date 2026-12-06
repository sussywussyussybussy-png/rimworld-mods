# Mother Carey's two fight themes, made from YAR.mp3 (the track the player chose for her):
#
#   Music\Carey_Fair.wav     - YAR as it is: silence trimmed from both ends and the end crossfaded into the start,
#                              so it loops without a gap. 48 kHz stereo.
#   Music\Carey_Mourning.wav - YAR remixed for the mourning fight: played slow, like a tape running down (a little
#                              under three semitones lower and a sixth slower), muffled as if heard through the
#                              storm, washed in a long reverb, with a low storm rumble under it and slow swells
#                              in its loudness. 32 kHz stereo (it is muffled; the higher rate would be wasted).
#
# Music\Carey_Wind.wav still comes from CareyAudio.ps1 (run that with -WindOnly, or it will write its own synthesized
# fair and mourning themes over these).
#
# The MP3 is decoded by Windows' own media transcoder, so nothing else needs installing.
#   powershell -ExecutionPolicy Bypass -File CareyYar.ps1 -Mp3 C:\path\to\YAR.mp3
param([Parameter(Mandatory = $true)][string]$Mp3, [string]$Root = "")
if (-not $Root) { $Root = Join-Path (Split-Path -Parent $MyInvocation.MyCommand.Path) '..\..' }
$ErrorActionPreference = 'Stop'
$rootFull = (Resolve-Path $Root).Path
$mp3Full = (Resolve-Path $Mp3).Path

# ------------------------------------------------------------------ decode the MP3 to a temporary WAV
Add-Type -AssemblyName System.Runtime.WindowsRuntime
$ext = [System.WindowsRuntimeSystemExtensions].GetMethods()
$asTaskOp = ($ext | Where-Object { $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncOperation`1' })[0]
$asTaskProg = ($ext | Where-Object { $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncActionWithProgress`1' })[0]
function Wait-Op($op, [Type]$t) { $task = $asTaskOp.MakeGenericMethod($t).Invoke($null, @($op)); $task.Wait(-1) | Out-Null; $task.Result }
[Windows.Storage.StorageFile, Windows.Storage, ContentType = WindowsRuntime] | Out-Null
[Windows.Storage.StorageFolder, Windows.Storage, ContentType = WindowsRuntime] | Out-Null
[Windows.Media.Transcoding.MediaTranscoder, Windows.Media.Transcoding, ContentType = WindowsRuntime] | Out-Null
[Windows.Media.MediaProperties.MediaEncodingProfile, Windows.Media.MediaProperties, ContentType = WindowsRuntime] | Out-Null

$tmpDir = [System.IO.Path]::GetTempPath()
$tmpName = 'CareyYar_' + [Guid]::NewGuid().ToString('N') + '.wav'
$tmpWav = Join-Path $tmpDir $tmpName
$src = Wait-Op ([Windows.Storage.StorageFile]::GetFileFromPathAsync($mp3Full)) ([Windows.Storage.StorageFile])
$folder = Wait-Op ([Windows.Storage.StorageFolder]::GetFolderFromPathAsync($tmpDir.TrimEnd('\'))) ([Windows.Storage.StorageFolder])
$dst = Wait-Op ($folder.CreateFileAsync($tmpName, [Windows.Storage.CreationCollisionOption]::ReplaceExisting)) ([Windows.Storage.StorageFile])
$wavProfile = [Windows.Media.MediaProperties.MediaEncodingProfile]::CreateWav([Windows.Media.MediaProperties.AudioEncodingQuality]::High)
$tc = New-Object Windows.Media.Transcoding.MediaTranscoder
$prep = Wait-Op ($tc.PrepareFileTranscodeAsync($src, $dst, $wavProfile)) ([Windows.Media.Transcoding.PrepareTranscodeResult])
if (-not $prep.CanTranscode) { throw "Windows cannot decode $mp3Full ($($prep.FailureReason))" }
$job = $asTaskProg.MakeGenericMethod([double]).Invoke($null, @($prep.TranscodeAsync()))
$job.Wait(-1) | Out-Null
Write-Host "decoded $mp3Full"

# ------------------------------------------------------------------ the remix
Add-Type -TypeDefinition @'
using System;
using System.IO;

public static class CareyYar
{
    // ---- WAV in and out (16-bit PCM)
    public static float[][] Read(string path, out int rate)
    {
        byte[] d = File.ReadAllBytes(path);
        int ch = 2, bits = 16, at = -1, len = 0;
        rate = 44100;
        int p = 12;
        while (p + 8 <= d.Length)
        {
            string id = System.Text.Encoding.ASCII.GetString(d, p, 4);
            int l = BitConverter.ToInt32(d, p + 4);
            if (id == "fmt ") { ch = BitConverter.ToInt16(d, p + 10); rate = BitConverter.ToInt32(d, p + 12); bits = BitConverter.ToInt16(d, p + 22); }
            else if (id == "data") { at = p + 8; len = Math.Min(l, d.Length - at); break; }
            p += 8 + l + (l & 1);
        }
        if (at < 0 || bits != 16) throw new Exception("not 16-bit PCM: " + path);
        int n = len / 2 / ch;
        var x = new float[2][];
        x[0] = new float[n]; x[1] = new float[n];
        for (int i = 0; i < n; i++)
        {
            float l0 = BitConverter.ToInt16(d, at + (i * ch) * 2) / 32768f;
            float r0 = ch > 1 ? BitConverter.ToInt16(d, at + (i * ch + 1) * 2) / 32768f : l0;
            x[0][i] = l0; x[1][i] = r0;
        }
        return x;
    }

    public static void Write(string path, float[][] x, int rate)
    {
        int n = x[0].Length;
        using (var w = new BinaryWriter(File.Create(path)))
        {
            w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + n * 4);
            w.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt ")); w.Write(16); w.Write((short)1); w.Write((short)2);
            w.Write(rate); w.Write(rate * 4); w.Write((short)4); w.Write((short)16);
            w.Write(System.Text.Encoding.ASCII.GetBytes("data")); w.Write(n * 4);
            var buf = new byte[n * 4];
            for (int i = 0; i < n; i++)
                for (int c = 0; c < 2; c++)
                {
                    int v = (int)Math.Round(Math.Max(-1f, Math.Min(1f, x[c][i])) * 32767f);
                    buf[(i * 2 + c) * 2] = (byte)(v & 255); buf[(i * 2 + c) * 2 + 1] = (byte)((v >> 8) & 255);
                }
            w.Write(buf);
        }
    }

    // ---- shared steps
    static float[][] Trim(float[][] x, float floor)
    {
        int n = x[0].Length, a = 0, b = n - 1;
        while (a < n && Math.Abs(x[0][a]) < floor && Math.Abs(x[1][a]) < floor) a++;
        while (b > a && Math.Abs(x[0][b]) < floor && Math.Abs(x[1][b]) < floor) b--;
        var y = new float[2][];
        for (int c = 0; c < 2; c++) { y[c] = new float[b - a + 1]; Array.Copy(x[c], a, y[c], 0, b - a + 1); }
        return y;
    }

    // The last `fade` samples are laid over the first ones (equal power) and dropped from the end: a seamless loop.
    static float[][] Loop(float[][] x, int fade)
    {
        int n = x[0].Length;
        fade = Math.Min(fade, n / 4);
        var y = new float[2][];
        for (int c = 0; c < 2; c++)
        {
            y[c] = new float[n - fade];
            Array.Copy(x[c], 0, y[c], 0, n - fade);
            for (int i = 0; i < fade; i++)
            {
                double t = (i + 0.5) / fade;
                y[c][i] = (float)(x[c][i] * Math.Sin(t * Math.PI / 2) + x[c][n - fade + i] * Math.Cos(t * Math.PI / 2));
            }
        }
        return y;
    }

    static void Normalize(float[][] x, float peak)
    {
        float m = 0f;
        for (int c = 0; c < 2; c++) for (int i = 0; i < x[c].Length; i++) m = Math.Max(m, Math.Abs(x[c][i]));
        if (m < 1e-6f) return;
        float g = peak / m;
        for (int c = 0; c < 2; c++) for (int i = 0; i < x[c].Length; i++) x[c][i] *= g;
    }

    // RBJ biquad, run in place.
    static void Biquad(float[] x, int rate, double f, double q, bool high)
    {
        double w = 2 * Math.PI * f / rate, cs = Math.Cos(w), al = Math.Sin(w) / (2 * q);
        double b0, b1, b2, a0 = 1 + al, a1 = -2 * cs, a2 = 1 - al;
        if (high) { b0 = (1 + cs) / 2; b1 = -(1 + cs); b2 = (1 + cs) / 2; }
        else { b0 = (1 - cs) / 2; b1 = 1 - cs; b2 = (1 - cs) / 2; }
        b0 /= a0; b1 /= a0; b2 /= a0; a1 /= a0; a2 /= a0;
        double x1 = 0, x2 = 0, y1 = 0, y2 = 0;
        for (int i = 0; i < x.Length; i++)
        {
            double v = x[i], y = b0 * v + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2;
            x2 = x1; x1 = v; y2 = y1; y1 = y;
            x[i] = (float)y;
        }
    }

    // ---- the fair theme: the track itself, looping
    public static void Fair(string inWav, string outWav)
    {
        int rate;
        float[][] x = Trim(Read(inWav, out rate), 0.002f);
        x = Loop(x, rate * 3 / 2);
        Normalize(x, 0.93f);
        Write(outWav, x, rate);
    }

    // ---- the mourning theme
    public static void Mourning(string inWav, string outWav)
    {
        int inRate;
        float[][] x = Trim(Read(inWav, out inRate), 0.002f);
        const int Rate = 32000;
        const double Speed = 0.85;                       // tape-slow: about 2.8 semitones down, a sixth slower
        // a gentle low-pass ahead of the resampler, so nothing above the new rate folds back down
        for (int c = 0; c < 2; c++) { Biquad(x[c], inRate, 11000, 0.707, false); Biquad(x[c], inRate, 11000, 0.707, false); }
        double step = Speed * inRate / Rate;
        int n = (int)((x[0].Length - 3) / step);
        var y = new float[2][];
        for (int c = 0; c < 2; c++)
        {
            float[] s = x[c], o = new float[n];
            for (int i = 0; i < n; i++)
            {
                double t = i * step;
                int k = (int)t;
                double f = t - k;
                float p0 = s[Math.Max(0, k - 1)], p1 = s[k], p2 = s[k + 1], p3 = s[k + 2];
                // Catmull-Rom
                o[i] = (float)(p1 + 0.5 * f * (p2 - p0 + f * (2 * p0 - 5 * p1 + 4 * p2 - p3 + f * (3 * (p1 - p2) + p3 - p0))));
            }
            y[c] = o;
        }
        x = null;
        // muffled, as through the storm; the mud cleared out of the bottom
        for (int c = 0; c < 2; c++)
        {
            Biquad(y[c], Rate, 2600, 0.6, false);
            Biquad(y[c], Rate, 3400, 0.7, false);
            Biquad(y[c], Rate, 45, 0.707, true);
        }
        // a long, dark reverb (Freeverb's comb and all-pass layout, scaled to this rate; the right side spread wider)
        int[] combs = { 1116, 1188, 1277, 1356, 1422, 1491, 1557, 1617 };
        int[] passes = { 556, 441, 341, 225 };
        const float Room = 0.88f, Damp = 0.45f, Wet = 0.42f, Dry = 0.72f;
        var wet = new float[2][];
        for (int c = 0; c < 2; c++)
        {
            float[] s = y[c], o = new float[n];
            int spread = c == 0 ? 0 : 23;
            var cb = new float[combs.Length][];
            var ci = new int[combs.Length];
            var cf = new float[combs.Length];
            for (int j = 0; j < combs.Length; j++) cb[j] = new float[(combs[j] + spread) * Rate / 44100];
            var ab = new float[passes.Length][];
            var ai = new int[passes.Length];
            for (int j = 0; j < passes.Length; j++) ab[j] = new float[(passes[j] + spread) * Rate / 44100];
            for (int i = 0; i < n; i++)
            {
                float inp = (y[0][i] + y[1][i]) * 0.015f;
                float acc = 0f;
                for (int j = 0; j < combs.Length; j++)
                {
                    float[] b = cb[j];
                    float v = b[ci[j]];
                    cf[j] = v * (1 - Damp) + cf[j] * Damp;
                    b[ci[j]] = inp + cf[j] * Room;
                    if (++ci[j] >= b.Length) ci[j] = 0;
                    acc += v;
                }
                for (int j = 0; j < passes.Length; j++)
                {
                    float[] b = ab[j];
                    float v = b[ai[j]];
                    b[ai[j]] = acc + v * 0.5f;
                    acc = v - acc;
                    if (++ai[j] >= b.Length) ai[j] = 0;
                }
                o[i] = acc;
            }
            wet[c] = o;
        }
        double rd = 0, rw = 0;
        for (int i = 0; i < n; i += 7) { rd += y[0][i] * y[0][i]; rw += wet[0][i] * wet[0][i]; }
        Console.WriteLine("dry rms " + Math.Sqrt(rd / (n / 7)).ToString("0.0000") + ", wet rms " + Math.Sqrt(rw / (n / 7)).ToString("0.0000"));
        // the storm under it, and the slow swells
        var rnd = new Random(7);
        double brown = 0, gust = 0;
        for (int i = 0; i < n; i++)
        {
            brown = brown * 0.998 + (rnd.NextDouble() * 2 - 1) * 0.02;
            gust = gust * 0.99995 + (rnd.NextDouble() * 2 - 1) * 0.00035;
            double sec = (double)i / Rate;
            float swell = (float)(0.86 + 0.14 * Math.Sin(2 * Math.PI * sec / 11.0));
            float rumble = (float)(brown * (0.5 + 0.35 * Math.Sin(2 * Math.PI * sec / 17.0) + Math.Abs(gust) * 6));
            for (int c = 0; c < 2; c++) y[c][i] = (y[c][i] * Dry + wet[c][i] * Wet * 1.3f) * swell + rumble * 0.35f;
        }
        for (int c = 0; c < 2; c++) Biquad(y[c], Rate, 25, 0.707, true);
        y = Loop(y, Rate * 3);
        Normalize(y, 0.9f);
        Write(outWav, y, Rate);
    }
}
'@

try {
    [CareyYar]::Fair($tmpWav, (Join-Path $rootFull 'Music\Carey_Fair.wav'))
    Write-Host 'wrote Music\Carey_Fair.wav'
    [CareyYar]::Mourning($tmpWav, (Join-Path $rootFull 'Music\Carey_Mourning.wav'))
    Write-Host 'wrote Music\Carey_Mourning.wav'
}
finally { Remove-Item $tmpWav -ErrorAction SilentlyContinue }
