# Sounds for the field of bells (Source/PitBells.cs), made in a cloud session with nothing but Python's own library.
# Clap: a small brass diving bell knocked from inside as a clapper bird goes in or out of its nest, heard through
# water (dull, the high partials gone quickly). Toll: a great sunken bell knocked by a bell ringer's head at night,
# very low and long, with the slow beat of a bell that is not quite round.
# 32 kHz, 16 bit, stereo, as the mod's other sounds are. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitBellAudio.py
import math, os, random, struct, wave

RATE = 32000
OUT = 'Sounds/OpenSeas/Cesspit/'

def save(name, left, right=None):
    right = right or left
    peak = max(1e-6, max(max(abs(v) for v in left), max(abs(v) for v in right)))
    k = 0.89 * 32767 / peak
    os.makedirs(OUT, exist_ok=True)
    w = wave.open(OUT + name + '.wav', 'wb')
    w.setnchannels(2); w.setsampwidth(2); w.setframerate(RATE)
    w.writeframes(b''.join(struct.pack('<hh', int(l * k), int(r * k)) for l, r in zip(left, right)))
    w.close()

def ring(buf, start, partials, decay, gain=1.0, beat=0.0):
    n0 = int(start * RATE)
    for f, a, d in partials:
        for i in range(n0, len(buf)):
            t = (i - n0) / RATE
            e = math.exp(-t * decay * d)
            if e < 0.0005: break
            w = 1.0 + beat * math.sin(2 * math.pi * 1.3 * t)
            buf[i] += gain * a * e * w * math.sin(2 * math.pi * f * t) * min(1.0, t * 400)

def lowpass(buf, cut):
    # one pole, twice: the water takes the edge off
    a = math.exp(-2 * math.pi * cut / RATE)
    for _ in range(2):
        y = 0.0
        for i in range(len(buf)):
            y = (1 - a) * buf[i] + a * y; buf[i] = y
    return buf

def clap(name, seed):
    rnd = random.Random(seed); n = int(1.8 * RATE)
    f = rnd.uniform(520, 700)
    parts = [(f, 1.0, 1.0), (f * 2.0, 0.55, 1.7), (f * 2.62, 0.4, 2.3), (f * 4.1, 0.25, 3.4), (f * 0.5, 0.3, 0.7)]
    l = [0.0] * n; r = [0.0] * n
    pan = rnd.uniform(0.35, 0.65)
    ring(l, 0, parts, 3.0, 1 - pan * 0.5); ring(r, 0, parts, 3.0, 0.5 + pan * 0.5)
    # the bird knocks it a second time, softer, going in
    t2 = rnd.uniform(0.12, 0.25)
    ring(l, t2, parts, 3.4, 0.35); ring(r, t2, parts, 3.4, 0.35)
    save(name, lowpass(l, 1800), lowpass(r, 1800))

def toll(name, seed):
    rnd = random.Random(seed); n = int(6.0 * RATE)
    f = rnd.uniform(68, 82)
    parts = [(f * 0.5, 0.7, 0.6), (f, 1.0, 1.0), (f * 1.19, 0.5, 1.2), (f * 1.5, 0.4, 1.5), (f * 2.0, 0.45, 1.9),
             (f * 2.5, 0.2, 2.6), (f * 3.0, 0.15, 3.2)]
    l = [0.0] * n; r = [0.0] * n
    ring(l, 0, parts, 0.75, 1.0, 0.25); ring(r, 0.012, [(p[0] * 1.004, p[1], p[2]) for p in parts], 0.75, 1.0, 0.25)
    # the dull thud of the head on brass
    for i in range(int(0.06 * RATE)):
        t = i / RATE; s = rnd.uniform(-1, 1) * math.exp(-t * 70) * 0.6
        l[i] += s; r[i] += s
    save(name, lowpass(l, 900), lowpass(r, 900))

for i in range(3): clap('BellClap%d' % (i + 1), 31 + i)
for i in range(2): toll('BellToll%d' % (i + 1), 77 + i)
