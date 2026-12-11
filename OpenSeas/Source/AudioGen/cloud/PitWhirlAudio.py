# The whirlpool's pull (on request, 11 Dec), made in a cloud session with nothing but Python's own library.
# 32 kHz, 16 bit, stereo, as the mod's other sounds are. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitWhirlAudio.py
#  - WhirlPull (OS_Pit_WhirlPull, CesspitWhirl.cs): an eight-second seamless loop played from the whirlpool's centre as
#    long as the cesspit's surface is on screen. A deep rushing drain: low churning water going round (the roar swings
#    slowly from side to side, once round every two seconds), a hollow sucking throat under it that breathes in and out,
#    and gulps and gurgles of water being pulled under.
import math, os, random, struct, wave

RATE = 32000
OUT = 'Sounds/OpenSeas/Cesspit/'
DUR = 8.0

def save(name, left, right):
    peak = max(1e-6, max(max(abs(v) for v in left), max(abs(v) for v in right)))
    k = 0.89 * 32767 / peak
    os.makedirs(OUT, exist_ok=True)
    w = wave.open(OUT + name + '.wav', 'wb')
    w.setnchannels(2); w.setsampwidth(2); w.setframerate(RATE)
    w.writeframes(b''.join(struct.pack('<hh', int(l * k), int(r * k)) for l, r in zip(left, right)))
    w.close()

def lowpass(buf, cut, passes=1):
    a = math.exp(-2 * math.pi * cut / RATE)
    for _ in range(passes):
        y = 0.0
        for i in range(len(buf)):
            y = (1 - a) * buf[i] + a * y; buf[i] = y
    return buf

def highpass(buf, cut):
    lo = lowpass(list(buf), cut)
    return [b - l for b, l in zip(buf, lo)]

def looped_noise(rnd, n, lo_cut, hi_cut, passes=2):
    # noise one and a half loops long, filtered, then the tail folded over the head so the loop has no seam
    extra = n // 2
    raw = [rnd.uniform(-1, 1) for _ in range(n + extra)]
    f = lowpass(raw, hi_cut, passes)
    if lo_cut: f = highpass(f, lo_cut)
    out = f[:n]
    for i in range(extra):
        x = i / extra
        out[i] = out[i] * math.sin(0.5 * math.pi * x) + f[n + i] * math.cos(0.5 * math.pi * x)
    return out

def whirl():
    rnd = random.Random(1258)
    n = int(DUR * RATE)
    l = [0.0] * n; r = [0.0] * n
    roar = looped_noise(rnd, n, 60, 700)          # the churning body of water
    hiss = looped_noise(rnd, n, 1200, 4000, 1)    # froth on the arms
    rumble = looped_noise(rnd, n, 0, 90, 3)       # the deep pull
    for i in range(n):
        t = i / RATE
        turn = 2 * math.pi * t / 2.0              # once round every two seconds (four times a loop)
        breathe = 0.75 + 0.25 * math.sin(2 * math.pi * t / DUR)
        pan = math.sin(turn)
        # the throat: a hollow low tone that sags and rises, like water drawn down a drain
        ph = 2 * math.pi * (46 * t - 6 * 4.0 / (2 * math.pi) * math.cos(2 * math.pi * t / 4.0))
        throat = 0.35 * math.sin(ph) + 0.12 * math.sin(2 * ph) + 0.05 * math.sin(3 * ph)
        swell = 0.8 + 0.2 * math.sin(turn * 2)
        body = 1.4 * roar[i] * swell + 2.2 * rumble[i] + throat * breathe
        froth = 0.35 * hiss[i] * (0.6 + 0.4 * math.sin(turn + 1.3))
        l[i] = body * (1 - 0.25 * pan) + froth * (1 - 0.6 * pan)
        r[i] = body * (1 + 0.25 * pan) + froth * (1 + 0.6 * pan)
    # gulps: short sinking bubbles of water pulled under, placed so none crosses the loop's end
    for g in range(14):
        start = rnd.uniform(0.1, DUR - 0.6)
        dur = rnd.uniform(0.12, 0.3)
        f1 = rnd.uniform(180, 320)
        p = rnd.uniform(-0.8, 0.8)
        amp = rnd.uniform(0.25, 0.45)
        s0 = int(start * RATE); m = int(dur * RATE)
        ph = 0.0
        for k in range(m):
            x = k / m
            f = f1 * (1 - 0.55 * x)               # falling: pulled down
            ph += 2 * math.pi * f / RATE
            e = amp * math.sin(math.pi * x) ** 1.5
            v = e * math.sin(ph)
            l[s0 + k] += v * (1 - p) * 0.5
            r[s0 + k] += v * (1 + p) * 0.5
    save('WhirlPull', l, r)

if __name__ == '__main__':
    whirl()
