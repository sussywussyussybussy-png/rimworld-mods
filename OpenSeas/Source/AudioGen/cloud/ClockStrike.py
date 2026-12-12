# THE CLOCK STRIKES (Source/SushiBar.cs: ClockStrikes, round 1580): the bar clock chimes the hour softly while the
# bar is open, one stroke on a coiled gong, and at the closing two. A low warm fundamental with a few inharmonic
# partials dying away at their own rates, a dry click of the hammer, and a long soft tail. Made with nothing but
# Python's own library; 32 kHz, 16 bit, stereo. Run from the mod's root:
#   python3 Source/AudioGen/cloud/ClockStrike.py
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

def stroke(left, right, start):
    f = 392.0
    s0 = int(start * RATE)
    parts = ((1.0, 1.0, 0.9), (2.02, 0.35, 1.7), (2.93, 0.22, 2.6), (4.16, 0.12, 4.0), (5.43, 0.06, 6.0))
    for i in range(s0, len(left)):
        t = (i - s0) / float(RATE)
        if t > 3.2: break
        v = 0.0
        for m, a, d in parts:
            v += a * math.exp(-t * d) * math.sin(2 * math.pi * f * m * t + m)
        v *= min(1.0, t / 0.003)
        # the hammer's click, a few milliseconds of something dry
        if t < 0.012: v += 0.5 * math.sin(2 * math.pi * 3100 * t) * (1 - t / 0.012)
        # the case rings a little behind, slightly to the right
        left[i] += v * 0.55; right[i] += v * 0.45 + 0.04 * math.sin(2 * math.pi * f * 1.004 * t) * math.exp(-t * 0.7)

def strike(name, times):
    n = int((1.4 * (times - 1) + 3.4) * RATE)
    left = [0.0] * n; right = [0.0] * n
    for k in range(times): stroke(left, right, 1.4 * k)
    save(name, left, right)

strike('ClockStrike1', 1)
strike('ClockStrike2', 2)
