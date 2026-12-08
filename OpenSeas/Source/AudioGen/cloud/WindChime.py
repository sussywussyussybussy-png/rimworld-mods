# THE CHIME RINGS (Source/SushiBar.cs: ChimeRings): the summer wind chime on the bar stirs. Five to seven thin
# metal tubes touched at random by the wind, from a pentatonic set, soft, each with its own long shimmering tail
# and slightly out-of-tune upper partials, panned about. Two takes. Python's own library only; 32 kHz, 16 bit,
# stereo. Run from the mod's root:  python3 Source/AudioGen/cloud/WindChime.py
import math, os, random, struct, wave

RATE = 32000
OUT = 'Sounds/OpenSeas/Bar/'
NOTES = [1046.5, 1174.7, 1318.5, 1568.0, 1760.0, 2093.0, 2349.3]

def save(name, left, right):
    peak = max(1e-6, max(max(abs(v) for v in left), max(abs(v) for v in right)))
    k = 0.5 * 32767 / peak
    os.makedirs(OUT, exist_ok=True)
    w = wave.open(OUT + name + '.wav', 'wb')
    w.setnchannels(2); w.setsampwidth(2); w.setframerate(RATE)
    w.writeframes(b''.join(struct.pack('<hh', int(l * k), int(r * k)) for l, r in zip(left, right)))
    w.close()

def chime(name, seed):
    rnd = random.Random(seed)
    n = int(4.0 * RATE)
    left = [0.0] * n; right = [0.0] * n
    t0 = 0.0
    for k in range(rnd.randint(5, 7)):
        f = rnd.choice(NOTES)
        pan = rnd.uniform(0.2, 0.8)
        amp = rnd.uniform(0.45, 1.0)
        s0 = int(t0 * RATE)
        for i in range(s0, n):
            t = (i - s0) / float(RATE)
            env = min(1.0, t / 0.003) * math.exp(-t * 1.6) * amp
            if env < 1e-4: break
            v = math.sin(2 * math.pi * f * t) + 0.35 * math.sin(2 * math.pi * f * 2.71 * t) * math.exp(-t * 4.0) + 0.12 * math.sin(2 * math.pi * f * 5.15 * t) * math.exp(-t * 9.0)
            v *= env * (1.0 + 0.04 * math.sin(2 * math.pi * 5.5 * t))
            left[i] += v * (1.0 - pan); right[i] += v * pan
        t0 += rnd.uniform(0.12, 0.45)
    fade = int(0.3 * RATE)
    for i in range(fade):
        g = i / float(fade)
        left[n - 1 - i] *= g; right[n - 1 - i] *= g
    save(name, left, right)

chime('WindChime1', 7)
chime('WindChime2', 23)
