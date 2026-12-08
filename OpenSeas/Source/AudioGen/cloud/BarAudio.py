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


# ---- the kitchen (added for the "kitchen sounds" round): two loops for the recipes' working sound. A knife on
# the board for dishes that are cut, and oil in a pan for those that are fried or grilled. Each is made to run
# into its own beginning, since the game plays it round and round for as long as the cook is at it.

def knife(name, seed):
    rnd = random.Random(seed); n = int(2.6 * RATE)
    l = [0.0] * n; r = [0.0] * n
    t = 0.08
    while t < 2.3:
        run = rnd.randint(4, 7); gap = rnd.uniform(0.11, 0.15)
        for k in range(run):
            if t > 2.3: break
            n0 = int(t * RATE); g = rnd.uniform(0.7, 1.0); f = rnd.uniform(150, 210); pan = rnd.uniform(0.42, 0.58)
            lp = 0.0
            for i in range(n0, min(n, n0 + int(0.09 * RATE))):
                tt = (i - n0) / RATE
                thump = math.sin(2 * math.pi * f * tt) * math.exp(-tt * 55) * 0.9          # the board
                lp += (rnd.uniform(-1, 1) - lp) * 0.55
                click = lp * math.exp(-tt * 260) * 0.8                                       # the edge going through
                s = g * (thump + click) * min(1.0, tt * 4000)
                l[i] += s * (1 - pan); r[i] += s * pan
            t += gap * rnd.uniform(0.92, 1.08)
        t += rnd.uniform(0.25, 0.45)            # the knife lifted, the fish turned
    save(name, l, r)

def sizzle(name, seed):
    rnd = random.Random(seed); body = int(3.0 * RATE); fade = int(0.4 * RATE); n = body + fade
    l = [0.0] * n; r = [0.0] * n
    for ch in (l, r):
        prev = 0.0; hp = 0.0; swell = 0.6; target = 0.6; pop = 0.0
        for i in range(n):
            x = rnd.uniform(-1, 1)
            hp = 0.82 * (hp + x - prev); prev = x             # the hiss: noise with the bottom taken out
            if i % 1600 == 0: target = rnd.uniform(0.45, 0.8)
            swell += (target - swell) * 0.002
            if rnd.random() < 0.0012: pop = rnd.uniform(0.6, 1.4)      # a spit of fat
            pop *= 0.985
            ch[i] = hp * (swell * 0.5 + pop * 0.5)
    # the tail is laid over the head, so the end runs into the beginning
    for i in range(fade):
        k = i / fade
        l[i] = l[i] * k + l[body + i] * (1 - k); r[i] = r[i] * k + r[body + i] * (1 - k)
    save(name, l[:body], r[:body])

# ---- the fireworks over the bar after a good festival night: the thump of the shell going off, far up, and
# the crackle of the stars as they burn out and drift.

def firework(name, seed):
    rnd = random.Random(seed); n = int(1.9 * RATE)
    l = [0.0] * n; r = [0.0] * n
    lp = 0.0
    for i in range(int(0.5 * RATE)):                       # the thump: a falling low note and a puff of noise
        t = i / RATE
        f = 95 - 110 * t
        lp += (rnd.uniform(-1, 1) - lp) * 0.08
        s = (math.sin(2 * math.pi * f * t) * math.exp(-t * 9) + lp * 1.5 * math.exp(-t * 14)) * min(1.0, t * 600)
        l[i] += s; r[i] += s
    t = 0.18
    while t < 1.7:                                          # the crackle: sharp ticks, thick at first, thinning
        n0 = int(t * RATE); g = rnd.uniform(0.25, 0.6) * (1.0 - t / 1.9); pan = rnd.uniform(0.2, 0.8)
        hp = 0.0; prev = 0.0
        for i in range(n0, min(n, n0 + int(0.012 * RATE))):
            tt = (i - n0) / RATE
            x = rnd.uniform(-1, 1)
            hp = 0.7 * (hp + x - prev); prev = x
            s = g * hp * math.exp(-tt * 420)
            l[i] += s * (1 - pan); r[i] += s * pan
        t += rnd.uniform(0.004, 0.02) * (1.0 + t * 2.5)
    save(name, l, r)

# ---- the pot and the cup: a low simmer for the stews and the stock pot (a loop, as the pan is), and the short
# pour of tea or sake into a cup at the bar.

def simmer(name, seed):
    rnd = random.Random(seed); body = int(3.0 * RATE); fade = int(0.4 * RATE); n = body + fade
    l = [0.0] * n; r = [0.0] * n
    lp = 0.0
    for i in range(n):                                      # the roll of the water: noise with the top taken off
        lp += (rnd.uniform(-1, 1) - lp) * 0.015
        l[i] += lp * 0.9; r[i] += lp * 0.9
    t = 0.0
    while t < n / float(RATE) - 0.09:                       # the bubbles: short notes that rise as they break
        n0 = int(t * RATE); f = rnd.uniform(170, 420); g = rnd.uniform(0.08, 0.2); pan = rnd.uniform(0.25, 0.75)
        ph = 0.0
        for i in range(n0, n0 + int(0.07 * RATE)):
            tt = (i - n0) / float(RATE)
            ph += 2 * math.pi * (f * (1.0 + 5.0 * tt)) / RATE
            s = g * math.sin(ph) * math.sin(math.pi * tt / 0.07) ** 2
            l[i] += s * (1 - pan); r[i] += s * pan
        t += rnd.uniform(0.03, 0.16)
    for i in range(fade):
        k = i / float(fade)
        l[i] = l[i] * k + l[body + i] * (1 - k); r[i] = r[i] * k + r[body + i] * (1 - k)
    save(name, l[:body], r[:body])

def pour(name, seed):
    rnd = random.Random(seed); secs = rnd.uniform(0.8, 1.0); n = int((secs + 0.25) * RATE)
    l = [0.0] * n; r = [0.0] * n
    bp = 0.0; bp2 = 0.0; prev = 0.0; ph = 0.0
    for i in range(n):
        t = i / float(RATE)
        k = min(1.0, t / secs)
        env = min(1.0, t * 30) * (1.0 if t < secs else math.exp(-(t - secs) * 30))
        x = rnd.uniform(-1, 1)
        # the stream: noise through a narrow band that climbs as the cup fills
        f = 700 + 1500 * k
        w = 2 * math.pi * f / RATE
        bp += w * (x - bp - 0.35 * bp2); bp2 += w * bp
        hp = 0.6 * (x - prev); prev = x
        # the cup itself singing, higher as the air in it shrinks
        ph += 2 * math.pi * (420 + 900 * k * k) / RATE
        s = env * (bp2 * 0.5 + hp * 0.12 + math.sin(ph) * 0.07 * (0.5 + 0.5 * math.sin(t * 90 + seed)))
        l[i] = s; r[i] = s * 0.92
    save(name, l, r)

def hand_bell(name):
    # the cook's hand bell: two quick strokes of a small bright bell
    n = int(1.6 * RATE); buf = [0.0] * n
    parts = [(2480.0, 1.0, 1.0), (2480.0 * 2.76, 0.45, 1.8), (2480.0 * 5.4, 0.2, 3.0), (2496.0, 0.5, 1.1)]
    ring(buf, 0.0, parts, 4.5)
    ring(buf, 0.22, parts, 4.5, 0.9)
    save(name, buf)

# ---- more tunes for the house musician: a slow one, a bright one, and one for festival nights only.

def tune(name, secs, notes):
    n = int(secs * RATE); b = [0.0] * n
    for k, (at, f, length, g) in enumerate(notes): pluck(b, at, f, length, g, k + 21)
    save(name, b)

def more_tunes():
    A, Bb, D, E, F = 220.0, 233.1, 293.7, 329.6, 349.2
    # slow: long notes climbing and settling, with the low string under the last
    tune('Shamisen2', 4.0, [(0.00, A, 1.0, 1.0), (0.60, D, 0.9, 0.9), (1.20, E, 0.9, 0.9), (1.80, F, 0.7, 1.0),
                            (2.15, E, 1.0, 0.9), (2.75, D, 1.2, 1.0), (2.78, A / 2, 1.2, 0.5)])
    # bright: quick, an octave up, with the repeated notes a plectrum likes
    tune('Shamisen3', 3.4, [(0.00, A * 2, 0.3, 1.0), (0.14, A * 2, 0.3, 0.8), (0.28, Bb * 2, 0.3, 0.9), (0.42, A * 2, 0.4, 1.0),
                            (0.64, F, 0.3, 0.9), (0.78, E, 0.3, 0.9), (0.92, F, 0.3, 0.9), (1.06, A * 2, 0.5, 1.0),
                            (1.34, D * 2, 0.3, 1.0), (1.48, D * 2, 0.3, 0.8), (1.62, A * 2, 0.4, 0.9), (1.90, F, 0.3, 0.9),
                            (2.04, E, 0.4, 0.9), (2.26, D, 1.1, 1.0), (2.28, D * 2, 1.0, 0.5)])
    # festival: a dance, in the brighter scale (D, E, F sharp, A, B), struck in pairs
    Fs, B = 370.0, 493.9
    tune('ShamisenFestival1', 3.8, [(0.00, D, 0.3, 1.0), (0.00, A * 2, 0.3, 0.6), (0.20, D, 0.2, 0.7), (0.30, Fs, 0.3, 1.0),
                                    (0.50, A * 2, 0.3, 1.0), (0.70, A * 2, 0.2, 0.7), (0.80, B, 0.3, 1.0), (1.00, A * 2, 0.4, 1.0),
                                    (1.30, Fs, 0.3, 0.9), (1.50, E, 0.3, 0.9), (1.60, Fs, 0.2, 0.7), (1.80, A * 2, 0.3, 1.0),
                                    (2.00, B, 0.3, 1.0), (2.20, D * 2, 0.4, 1.0), (2.50, B, 0.2, 0.8), (2.60, A * 2, 0.3, 0.9),
                                    (2.80, D * 2, 0.9, 1.0), (2.82, D, 0.9, 0.6)])

if __name__ == '__main__':
    more_tunes()

    hand_bell('HandBell1')

    simmer('Simmer1', 51)
    pour('Pour1', 52)
    pour('Pour2', 53)

    knife('Knife1', 31)
    sizzle('Sizzle1', 32)
    firework('Firework1', 41)
    firework('Firework2', 42)


# ---- KETTLE ON (SushiBar.cs: tea poured in Finished, BeginCeremony): a kettle's short rising whistle, and the
# soft rhythmic brush of a bamboo whisk for the matcha of the tea ceremony.

def kettle(name, seed):
    rnd = random.Random(seed); secs = 1.4; n = int((secs + 0.2) * RATE)
    l = [0.0] * n; r = [0.0] * n
    ph = 0.0; bp = 0.0; bp2 = 0.0
    for i in range(n):
        t = i / float(RATE)
        k = min(1.0, t / secs)
        # the whistle comes in breathy and rises, then is lifted off the heat
        env = min(1.0, t * 3.0) * (1.0 if t < secs else math.exp(-(t - secs) * 25))
        f = 900 + 1300 * (k ** 0.6) + 25 * math.sin(2 * math.pi * 6.0 * t)
        ph += 2 * math.pi * f / RATE
        x = rnd.uniform(-1, 1)
        w = 2 * math.pi * f / RATE
        bp += w * (x - bp - 0.2 * bp2); bp2 += w * bp
        tone = math.sin(ph) * (0.25 + 0.75 * k)
        s = env * (tone * 0.6 + bp2 * 0.25 * (1.2 - k))
        l[i] = s; r[i] = s * 0.95
    save(name, l, r)

def whisk(name, seed):
    rnd = random.Random(seed); secs = 1.8; n = int(secs * RATE)
    l = [0.0] * n; r = [0.0] * n
    prev = 0.0; lp = 0.0
    for i in range(n):
        t = i / float(RATE)
        # quick strokes back and forth, about nine a second, slowing a little at the end
        rate = 9.0 - 2.0 * (t / secs)
        stroke = max(0.0, math.sin(2 * math.pi * rate * t)) ** 2
        env = min(1.0, t * 8) * min(1.0, (secs - t) * 4)
        x = rnd.uniform(-1, 1)
        hp = x - prev; prev = x
        lp += 0.35 * (hp - lp)
        s = env * stroke * lp
        pan = 0.5 + 0.15 * math.sin(2 * math.pi * rate * t)
        l[i] = s * (1.2 - pan); r[i] = s * (0.2 + pan)
    save(name, l, r)

if __name__ == '__main__':
    kettle('Kettle1', 61)
    whisk('Whisk1', 62)


# ---- WEDDING TUNE (SushiBar.cs: Tune, at a wedding party): a fourth phrase, kept for weddings. Slow and stately,
# in the brighter scale, each note struck with its octave, rising to a held close.
def wedding_tune():
    D, E, Fs, A, B = 293.7, 329.6, 370.0, 440.0, 493.9
    tune('ShamisenWedding1', 5.0, [(0.00, D, 0.9, 1.0), (0.02, D / 2, 0.9, 0.5), (0.70, Fs, 0.7, 0.9), (1.30, A, 0.8, 1.0),
                                   (1.32, A / 2, 0.8, 0.4), (2.00, B, 0.6, 0.9), (2.50, A, 0.6, 0.9), (3.00, Fs, 0.5, 0.8),
                                   (3.40, E, 0.5, 0.8), (3.80, D * 2, 1.2, 1.0), (3.82, D, 1.2, 0.6), (3.84, A, 1.2, 0.4)])

if __name__ == '__main__':
    wedding_tune()
