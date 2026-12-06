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

# ---- the room, and a phrase of music (added for the "bar murmur" round)

def murmur(name, seed, secs=6.0):
    # People talking low, no words to be made out: each voice is a buzz at a speaking pitch pushed through two
    # resonances that wander as a mouth does, and switched on and off in the rhythm of syllables and of turns.
    rnd = random.Random(seed); n = int(secs * RATE)
    l = [0.0] * n; r = [0.0] * n
    for v in range(7):
        pitch = rnd.uniform(95, 210); pan = rnd.uniform(0.2, 0.8); gain = rnd.uniform(0.5, 1.0)
        ph = 0.0; y1 = [0.0, 0.0]; y2 = [0.0, 0.0]
        f1 = rnd.uniform(350, 750); f2 = rnd.uniform(1000, 2000); t1 = f1; t2 = f2
        syl = rnd.uniform(3.2, 5.0); sph = rnd.uniform(0, 6.283)
        talking = rnd.random() < 0.6; until = rnd.uniform(0.3, 1.6); lvl = 0.0
        drift = 0.0
        for i in range(n):
            t = i / RATE
            if t > until:
                talking = not talking
                until = t + (rnd.uniform(0.5, 2.2) if talking else rnd.uniform(0.3, 1.4))
            if i % 2400 == 0:
                t1 = rnd.uniform(300, 800); t2 = rnd.uniform(900, 2200); drift = rnd.uniform(-0.12, 0.12)
            f1 += (t1 - f1) * 0.0004; f2 += (t2 - f2) * 0.0004
            lvl += ((1.0 if talking else 0.0) - lvl) * 0.0008
            env = lvl * (0.35 + 0.65 * max(0.0, math.sin(2 * math.pi * syl * t + sph)) ** 2)
            ph += pitch * (1 + drift * math.sin(2 * math.pi * 0.7 * t)) / RATE
            if ph >= 1.0: ph -= 1.0
            src = (1.0 - 2.0 * ph) * 0.6 + rnd.uniform(-0.08, 0.08)       # a saw for the buzz, and some breath
            out = 0.0
            for f, y, bw in ((f1, y1, 90.0), (f2, y2, 140.0)):
                rr = math.exp(-math.pi * bw / RATE)
                a1 = 2 * rr * math.cos(2 * math.pi * f / RATE); a2 = -rr * rr
                s = src * (1 - rr) + a1 * y[0] + a2 * y[1]
                y[1] = y[0]; y[0] = s
                out += s
            out *= env * gain
            l[i] += out * (1 - pan); r[i] += out * pan
    # in and out gently, so one clip can follow another
    fade = int(0.6 * RATE)
    for i in range(fade):
        k = i / fade
        l[i] *= k; r[i] *= k; l[n - 1 - i] *= k; r[n - 1 - i] *= k
    save(name, l, r)

def pluck(buf, start, f, secs, gain=1.0, seed=0):
    # a plucked string: a burst of noise going round a loop the length of the note and losing its edge each time.
    # The skin of a shamisen answers the plectrum with a short knock, added at the front.
    rnd = random.Random(seed); n0 = int(start * RATE); period = max(2, int(RATE / f))
    line = [rnd.uniform(-1, 1) for k in range(period)]
    for k in range(1, period): line[k] = 0.6 * line[k] + 0.4 * line[k - 1]
    mean = sum(line) / period
    line = [v - mean for v in line]                 # no standing offset: it would outlast the note
    m = min(len(buf) - n0, int(secs * RATE)); j = 0; prev = 0.0
    for i in range(m):
        s = line[j]
        line[j] = 0.992 * (0.42 * s + 0.58 * prev); prev = s
        j += 1
        if j >= period: j = 0
        t = i / RATE
        knock = math.exp(-t * 90) * math.sin(2 * math.pi * 320 * t) * 0.5 if t < 0.06 else 0.0
        buf[n0 + i] += gain * (s + knock)

def shamisen(name):
    n = int(3.6 * RATE); b = [0.0] * n
    # a short falling phrase in the old five-note scale: A, B flat, D, E, F
    notes = [(0.00, 440.0, 0.5), (0.22, 466.2, 0.5), (0.44, 440.0, 0.7), (0.80, 349.2, 0.6), (1.02, 329.6, 0.6),
             (1.24, 293.7, 0.9), (1.75, 233.1, 0.5), (1.92, 220.0, 1.6), (1.95, 440.0, 1.5)]
    for k, (at, f, secs) in enumerate(notes): pluck(b, at, f, secs, 1.0 if k != 8 else 0.5, k + 1)
    save(name, b)

if __name__ == '__main__':
    murmur('Murmur1', 11); murmur('Murmur2', 12)
    shamisen('Shamisen1')
