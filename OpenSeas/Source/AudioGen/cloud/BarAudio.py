# Sounds for the sushi bar (Source/SushiBar.cs), made in a cloud session with nothing but Python's own library:
# coins landing on the bar, the small bell when a diner sits down, and the gong for a banquet or the critic.
# 32 kHz, 16 bit, stereo, as the mod's other sounds are. Run from the mod's root:
#   python3 Source/AudioGen/cloud/BarAudio.py
import math, os, random, struct, wave

RATE = 32000
OUT = 'Sounds/OpenSeas/Bar/'

def save(name, left, right=None):
    right = right or left
    peak = max(1e-6, max(max(abs(v) for v in left), max(abs(v) for v in right)))
    k = 0.89 * 32767 / peak
    os.makedirs(OUT, exist_ok=True)
    w = wave.open(OUT + name + '.wav', 'wb')
    w.setnchannels(2); w.setsampwidth(2); w.setframerate(RATE)
    w.writeframes(b''.join(struct.pack('<hh', int(l * k), int(r * k)) for l, r in zip(left, right)))
    w.close()

def ring(buf, start, partials, decay, gain=1.0):
    # a struck piece of metal: a handful of partials that are not quite harmonics, each dying at its own rate
    n0 = int(start * RATE)
    for f, a, d in partials:
        for i in range(n0, len(buf)):
            t = (i - n0) / RATE
            e = math.exp(-t * decay * d)
            if e < 0.0005: break
            buf[i] += gain * a * e * math.sin(2 * math.pi * f * t) * min(1.0, t * 900)

def coins(name, seed):
    rnd = random.Random(seed); n = int(0.75 * RATE)
    l = [0.0] * n; r = [0.0] * n
    t = 0.0
    for k in range(rnd.randint(4, 6)):
        f = rnd.uniform(3800, 5200)
        parts = [(f, 1.0, 1.0), (f * 1.52, 0.6, 1.3), (f * 2.31, 0.35, 1.8), (f * 0.48, 0.25, 0.8)]
        pan = rnd.uniform(0.3, 0.7); g = rnd.uniform(0.6, 1.0)
        ring(l, t, parts, 22, g * (1 - pan)); ring(r, t, parts, 22, g * pan)
        t += rnd.uniform(0.035, 0.09)
    save(name, l, r)

def bell(name, f):
    n = int(1.6 * RATE); b = [0.0] * n
    ring(b, 0, [(f, 1.0, 1.0), (f * 2.0, 0.5, 1.6), (f * 2.76, 0.4, 2.2), (f * 5.4, 0.2, 3.5), (f * 8.9, 0.1, 5.0)], 3.2)
    save(name, b)

def gong(name):
    rnd = random.Random(7); n = int(4.0 * RATE)
    l = [0.0] * n; r = [0.0] * n
    base = 92.0
    for k in range(16):
        f = base * (1 + k * 0.83 + rnd.uniform(-0.1, 0.1)); a = 1.0 / (1 + k * 0.45); d = 0.6 + k * 0.22
        ring(l, 0, [(f, a, d)], 1.1); ring(r, 0, [(f * 1.003, a, d)], 1.1)
    # the shimmer that swells a moment after the stroke
    for i in range(n):
        t = i / RATE
        s = math.sin(2 * math.pi * 1870 * t) * math.sin(2 * math.pi * 2411 * t) * 0.12 * (t * 3) * math.exp(-t * 2.4)
        l[i] += s; r[i] -= s * 0.8
    save(name, l, r)

coins('Coins1', 1); coins('Coins2', 2); coins('Coins3', 3)
bell('Bell1', 1560.0); bell('Bell2', 1750.0)
gong('Gong1')
