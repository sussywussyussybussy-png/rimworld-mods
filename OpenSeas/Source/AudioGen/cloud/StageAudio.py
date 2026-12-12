# Voices for the music stage's instruments (Source/BarStage.cs, StageInstrument.sound). Python's own library only,
# 32 kHz 16-bit stereo as BarAudio.py. Two short phrases each, in the old five-note scales.
# Run from the mod's root:  python3 Source/AudioGen/cloud/StageAudio.py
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

def fade_out(b, secs=0.25):
    n = int(secs * RATE)
    for i in range(n): b[len(b) - 1 - i] *= i / float(n)

# ---- the taiko: a big skin, a low thud that falls in pitch, a slap of noise on top; "ka" is the stick on the rim
def drum(buf, at, f, g, rnd):
    n0 = int(at * RATE); ph = 0.0; lp = 0.0
    for i in range(int(1.2 * RATE)):
        if n0 + i >= len(buf): break
        t = i / float(RATE)
        ph += 2 * math.pi * f * (1.0 + 0.6 * math.exp(-t * 18)) / RATE
        lp += (rnd.uniform(-1, 1) - lp) * 0.12
        s = math.sin(ph) * math.exp(-t * 3.2) + 0.5 * math.sin(ph * 1.58) * math.exp(-t * 7) + lp * 1.2 * math.exp(-t * 30)
        buf[n0 + i] += g * s * min(1.0, t * 2000)

def rim(buf, at, g, rnd):
    n0 = int(at * RATE); prev = 0.0; hp = 0.0
    for i in range(int(0.08 * RATE)):
        if n0 + i >= len(buf): break
        t = i / float(RATE); x = rnd.uniform(-1, 1)
        hp = 0.6 * (hp + x - prev); prev = x
        buf[n0 + i] += g * (hp * 0.6 + math.sin(2 * math.pi * 1900 * t) * 0.5) * math.exp(-t * 90)

def taiko(name, seed, pattern):
    rnd = random.Random(seed); b = [0.0] * int(3.6 * RATE)
    for at, kind, g in pattern:
        if kind == 'don': drum(b, at, rnd.uniform(62, 68), g, rnd)
        else: rim(b, at, g * 0.5, rnd)
    fade_out(b); save(name, b, [v * 0.95 for v in b])

# ---- plucked strings (as BarAudio.pluck), with a press: the koto player bends a note up by pushing the string
def pluck(buf, start, f, secs, gain=1.0, seed=0, bright=0.58, bend=0.0, buzz=0.0):
    rnd = random.Random(seed); n0 = int(start * RATE); period = max(2, int(RATE / f))
    line = [rnd.uniform(-1, 1) for k in range(period)]
    mean = sum(line) / period; line = [v - mean for v in line]
    m = min(len(buf) - n0, int(secs * RATE)); j = 0.0; prev = 0.0
    for i in range(m):
        t = i / float(RATE)
        step = 1.0 + bend * min(1.0, max(0.0, (t - 0.12) * 6))      # the press: the loop read faster, the note higher
        k = int(j) % period
        s = line[k]
        line[k] = 0.994 * ((1 - bright) * s + bright * prev); prev = s
        j += step
        if buzz > 0.0: s = math.tanh(s * (1 + buzz * 6)) * (1.0 / (1 + buzz))      # the biwa's sawari: a buzz against the fret
        buf[n0 + i] += gain * s

def strings(name, secs, notes, bright, buzz=0.0):
    b = [0.0] * int(secs * RATE)
    for k, n in enumerate(notes):
        at, f, length, g = n[0], n[1], n[2], n[3]
        bend = n[4] if len(n) > 4 else 0.0
        pluck(b, at, f, length, g, k + 61, bright, bend, buzz)
    fade_out(b); save(name, b, [v * 0.97 for v in b])

# ---- breath: the shakuhachi and the conch. A few harmonics with a slow swell, a wobble, and noise for the air.
def blow(buf, at, f, secs, g, rnd, harm, breath, bend_from=0.0, vib=5.0):
    n0 = int(at * RATE); ph = 0.0; lp = 0.0; bp = 0.0
    n = int(secs * RATE)
    for i in range(n):
        if n0 + i >= len(buf): break
        t = i / float(RATE)
        env = min(1.0, t / 0.18) * min(1.0, (secs - t) / 0.25)
        fr = f * (1.0 - bend_from * math.exp(-t * 6)) * (1.0 + 0.006 * math.sin(2 * math.pi * vib * t) * min(1.0, t * 2))
        ph += 2 * math.pi * fr / RATE
        tone = 0.0
        for h, a in harm: tone += a * math.sin(ph * h)
        x = rnd.uniform(-1, 1); lp += (x - lp) * 0.25; bp += (lp - bp) * 0.05
        buf[n0 + i] += g * env * (tone + breath * (lp - bp))

def shakuhachi(name, seed, notes):
    rnd = random.Random(seed); b = [0.0] * int(5.0 * RATE)
    for at, f, secs, bend in notes: blow(b, at, f, secs, 1.0, rnd, [(1, 1.0), (2, 0.18), (3, 0.06)], 0.55, bend)
    fade_out(b); save(name, b, [v * 0.96 for v in b])

def conch(name, seed, notes):
    rnd = random.Random(seed); b = [0.0] * int(4.4 * RATE)
    for at, f, secs in notes: blow(b, at, f, secs, 1.0, rnd, [(1, 1.0), (2, 0.7), (3, 0.45), (4, 0.25), (5, 0.12)], 0.25, -0.04, 3.0)
    fade_out(b, 0.4); save(name, b, [v * 0.94 for v in b])

# ---- the bone xylophone (round 1294): struck hollow bone, a soft knock and a note with the high, unharmonic
# overtones of a bar, dying fast, the lowest a little longer
def bonebar(buf, at, f, g):
    n0 = int(at * RATE)
    for i in range(int(1.4 * RATE)):
        if n0 + i >= len(buf): break
        t = i / float(RATE)
        s = (math.sin(2 * math.pi * f * t) * math.exp(-t * 4.5) + 0.35 * math.sin(2 * math.pi * f * 3.93 * t) * math.exp(-t * 14)
             + 0.12 * math.sin(2 * math.pi * f * 9.2 * t) * math.exp(-t * 32) + 0.3 * math.sin(2 * math.pi * f * 0.5 * t) * math.exp(-t * 9))
        knock = math.sin(2 * math.pi * 900 * t) * math.exp(-t * 160) * 0.4
        buf[n0 + i] += g * (s + knock) * min(1.0, t * 3000)

def bones(name, secs, notes):
    b = [0.0] * int(secs * RATE)
    for at, f, g in notes: bonebar(b, at, f, g)
    fade_out(b); save(name, b, [v * 0.96 for v in b])

if __name__ == '__main__':
    D, E, F, A, Bb = 293.7, 329.6, 349.2, 440.0, 466.2
    taiko('Taiko1', 1, [(0.0, 'don', 1.0), (0.5, 'don', 0.8), (1.0, 'ka', 1.0), (1.25, 'ka', 0.8), (1.5, 'don', 1.0),
                         (2.0, 'don', 0.7), (2.25, 'don', 0.7), (2.5, 'don', 1.0)])
    taiko('Taiko2', 2, [(0.0, 'don', 1.0), (0.33, 'ka', 0.9), (0.66, 'don', 0.8), (1.0, 'don', 1.0), (1.5, 'ka', 0.9),
                         (1.66, 'ka', 0.8), (1.83, 'ka', 0.9), (2.0, 'don', 1.0), (2.15, 'don', 1.0)])
    strings('Koto1', 4.2, [(0.0, D, 1.6, 1.0), (0.3, E, 1.4, 0.9), (0.6, F, 1.4, 0.9), (0.9, A, 1.6, 1.0), (1.2, Bb, 1.4, 0.9),
                           (1.5, D * 2, 2.0, 1.0), (2.3, A, 1.8, 0.9, 0.06), (3.0, D, 1.2, 0.8), (3.02, A / 2, 1.2, 0.5)], 0.7)
    strings('Koto2', 4.0, [(0.0, A, 2.0, 1.0, 0.06), (0.9, F, 1.2, 0.8), (1.2, E, 1.2, 0.8), (1.5, D, 1.8, 1.0),
                           (2.2, Bb / 2, 1.6, 0.8), (2.5, D, 1.4, 0.7), (2.8, A / 2, 1.2, 1.0)], 0.7)
    shakuhachi('Shakuhachi1', 3, [(0.0, D * 2, 1.4, 0.06), (1.5, F * 2, 1.0, 0.0), (2.6, E * 2, 1.8, 0.05)])
    shakuhachi('Shakuhachi2', 4, [(0.0, A, 1.8, 0.07), (1.9, D * 2, 0.8, 0.0), (2.8, A, 1.9, 0.04)])
    strings('Biwa1', 3.6, [(0.0, A / 2, 1.6, 1.0), (0.02, D, 1.6, 0.7), (0.04, A, 1.6, 0.5), (0.9, Bb / 2, 0.8, 0.8),
                           (1.3, A / 2, 1.4, 0.9), (2.2, D / 2, 1.4, 1.0), (2.22, A / 2, 1.4, 0.6)], 0.45, 0.5)
    strings('Biwa2', 3.4, [(0.0, D, 0.5, 1.0), (0.25, E, 0.5, 0.8), (0.5, F, 0.9, 0.9), (1.2, E, 0.6, 0.8),
                           (1.6, D, 1.6, 1.0), (1.62, A / 2, 1.6, 0.8), (1.64, D / 2, 1.6, 0.6)], 0.45, 0.5)
    conch('Conch1', 5, [(0.0, 174.6, 3.8)])
    conch('Conch2', 6, [(0.0, 146.8, 1.4), (1.5, 196.0, 2.6)])
    bones('BoneXylophone1', 3.2, [(0.0, D * 2, 1.0), (0.2, E * 2, 0.8), (0.4, F * 2, 0.9), (0.6, A * 2, 1.0), (0.8, Bb * 2, 0.8),
                                  (1.0, A * 2, 0.9), (1.4, F * 2, 0.9), (1.6, D * 2, 1.0), (1.62, D, 0.6)])
    bones('BoneXylophone2', 3.0, [(0.0, A, 1.0), (0.15, A, 0.6), (0.3, D * 2, 1.0), (0.6, F * 2, 0.9), (0.75, E * 2, 0.8),
                                  (0.9, D * 2, 0.9), (1.2, Bb, 0.8), (1.5, A, 1.0), (1.52, D, 0.5)])
