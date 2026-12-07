# A PAINTED STAR (Source/SushiBar.cs: StarCheck): the bar has gained a star. Three small bright bell notes rising,
# each with a soft shimmer of upper partials, and a short tail. Made with nothing but Python's own library;
# 32 kHz, 16 bit, stereo. Run from the mod's root:
#   python3 Source/AudioGen/cloud/StarChime.py
import math, os, struct, wave

RATE = 32000
OUT = 'Sounds/OpenSeas/Bar/'

def save(name, left, right):
    peak = max(1e-6, max(max(abs(v) for v in left), max(abs(v) for v in right)))
    k = 0.6 * 32767 / peak
    os.makedirs(OUT, exist_ok=True)
    w = wave.open(OUT + name + '.wav', 'wb')
    w.setnchannels(2); w.setsampwidth(2); w.setframerate(RATE)
    w.writeframes(b''.join(struct.pack('<hh', int(l * k), int(r * k)) for l, r in zip(left, right)))
    w.close()

def chime(name):
    n = int(2.6 * RATE)
    left = [0.0] * n; right = [0.0] * n
    for k, (f, start, pan) in enumerate(((1318.5, 0.0, 0.35), (1568.0, 0.16, 0.5), (2093.0, 0.32, 0.65))):
        s0 = int(start * RATE)
        for i in range(s0, n):
            t = (i - s0) / float(RATE)
            env = min(1.0, t / 0.004) * math.exp(-t * 2.6)
            v = math.sin(2 * math.pi * f * t) + 0.45 * math.sin(2 * math.pi * f * 2.76 * t) * math.exp(-t * 6.0) + 0.2 * math.sin(2 * math.pi * f * 5.4 * t) * math.exp(-t * 11.0)
            v *= env
            left[i] += v * (1.0 - pan); right[i] += v * pan
    save(name, left, right)

chime('StarChime1')
