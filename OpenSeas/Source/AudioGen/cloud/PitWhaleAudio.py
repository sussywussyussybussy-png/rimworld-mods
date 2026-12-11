# The mourning whale's song (Source/PitWhaleSong.cs), made in a cloud session with nothing but Python's own library:
# a long low moan that rises and falls, a few harmonics with a slow wobble, heard from far off through water (the top
# taken off, a faint echo behind it). 32 kHz, 16 bit, stereo, as the mod's other sounds are. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitWhaleAudio.py
import math, os, random, struct, wave

RATE = 32000
OUT = 'Sounds/OpenSeas/Cesspit/'

def save(name, left, right):
    peak = max(1e-6, max(max(abs(v) for v in left), max(abs(v) for v in right)))
    k = 0.89 * 32767 / peak
    os.makedirs(OUT, exist_ok=True)
    w = wave.open(OUT + name + '.wav', 'wb')
    w.setnchannels(2); w.setsampwidth(2); w.setframerate(RATE)
    w.writeframes(b''.join(struct.pack('<hh', int(l * k), int(r * k)) for l, r in zip(left, right)))
    w.close()

def lowpass(buf, cut):
    a = math.exp(-2 * math.pi * cut / RATE)
    for _ in range(2):
        y = 0.0
        for i in range(len(buf)):
            y = (1 - a) * buf[i] + a * y; buf[i] = y
    return buf

def song(name, seed, shape):
    # shape: list of (time, pitch) the moan passes through, pitch in Hz
    rnd = random.Random(seed)
    dur = shape[-1][0]; n = int((dur + 1.5) * RATE)
    l = [0.0] * n; r = [0.0] * n
    ph = 0.0
    for i in range(int(dur * RATE)):
        t = i / RATE
        for k in range(len(shape) - 1):
            if shape[k][0] <= t <= shape[k + 1][0]:
                u = (t - shape[k][0]) / (shape[k + 1][0] - shape[k][0]); u = u * u * (3 - 2 * u)
                f = shape[k][1] + (shape[k + 1][1] - shape[k][1]) * u
                break
        f *= 1 + 0.012 * math.sin(2 * math.pi * 4.7 * t)
        ph += 2 * math.pi * f / RATE
        env = min(1.0, t / 0.6) * min(1.0, (dur - t) / 0.9)
        s = math.sin(ph) + 0.45 * math.sin(2 * ph + 0.3) + 0.22 * math.sin(3 * ph) + 0.08 * math.sin(5 * ph)
        s *= env * (0.85 + 0.15 * math.sin(2 * math.pi * 0.7 * t))
        l[i] += s; r[i] += s * 0.92
    # the far wall gives it back, softer and late
    d = int(0.42 * RATE)
    for i in range(n - 1, d - 1, -1):
        l[i] += 0.3 * r[i - d]; r[i] += 0.3 * l[i - d]
    save(name, lowpass(l, 700), lowpass(r, 650))

song('WhaleSong1', 5, [(0, 90), (1.4, 150), (2.6, 130), (4.2, 70), (5.2, 62)])
song('WhaleSong2', 6, [(0, 70), (1.0, 72), (2.2, 190), (3.0, 175), (4.6, 95)])
