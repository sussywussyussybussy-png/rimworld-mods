# The crystal shallows' small sounds, the ShoreSurface rounds (made in a cloud session with nothing but Python's own
# library). 32 kHz, 16 bit, stereo, as the mod's other sounds are. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitShoreAudio.py            (everything; or name the functions to run)
#  - CarpBlow1/2/3 (OS_Pit_CarpBubbleBlow, PitBubble.cs, round 1607): a bubble carp blowing its bubble, a little run of
#    wet bloops, each rising in pitch as the air leaves it, the last one longer and fuller as the bubble swells.
#  - CarpPop1/2/3 (OS_Pit_CarpBubblePop): the bubble bursting, a soft wet click with a small high ring after it.
#  - GullCry1/2/3/4 (OS_Pit_GullCry, PitGulls.cs, round 1608): an ordinary herring gull over the boil, not the storm
#    gull's boat-sized throat: a run of two to four bright "kee-ow" notes, each rising a little then falling away, a
#    buzzy reed of a sound through two nasal formants with a rasp on it, and a thin echo off the water.
import math, os, random, struct, sys, wave

RATE = 32000
OUT = 'Sounds/OpenSeas/Cesspit/'

def save(name, left, right, level=0.89):
    peak = max(1e-6, max(max(abs(v) for v in left), max(abs(v) for v in right)))
    k = level * 32767 / peak
    os.makedirs(OUT, exist_ok=True)
    w = wave.open(OUT + name + '.wav', 'wb')
    w.setnchannels(2); w.setsampwidth(2); w.setframerate(RATE)
    w.writeframes(b''.join(struct.pack('<hh', int(l * k), int(r * k)) for l, r in zip(left, right)))
    w.close()

def bloop(buf, t0, f0, f1, dur, amp, pan):
    # one bubble: a sine that sweeps up as it goes, a quick swell and a fall, the way air leaving water sounds
    l, r = buf
    start = int(t0 * RATE); n = int(dur * RATE); ph = 0.0
    for i in range(n):
        if start + i >= len(l): break
        t = i / float(n)
        f = f0 * (f1 / f0) ** (t ** 0.7)
        ph += 2 * math.pi * f / RATE
        e = min(1.0, t / 0.08) * math.exp(-t * 3.2)
        v = amp * e * (math.sin(ph) + 0.12 * math.sin(2 * ph))
        l[start + i] += v * (1 - pan); r[start + i] += v * pan

def carpblow(name, seed):
    rnd = random.Random(seed)
    dur = 1.1; n = int(dur * RATE)
    buf = ([0.0] * n, [0.0] * n)
    t = 0.02; pan = rnd.uniform(0.35, 0.65)
    for k in range(rnd.randint(3, 5)):
        f0 = rnd.uniform(260, 420); bloop(buf, t, f0, f0 * rnd.uniform(1.8, 2.6), rnd.uniform(0.06, 0.1), rnd.uniform(0.4, 0.7), pan + rnd.uniform(-0.1, 0.1))
        t += rnd.uniform(0.07, 0.14)
    f0 = rnd.uniform(180, 240)
    bloop(buf, t + 0.04, f0, f0 * 1.6, 0.32, 1.0, pan)            # the bubble itself, swelling out
    l, r = buf
    for i in range(n):
        g = min(1.0, i / (0.01 * RATE), (n - i) / (0.15 * RATE))
        l[i] *= g; r[i] *= g
    save(name, l, r)

def carppop(name, seed):
    rnd = random.Random(seed)
    dur = 0.4; n = int(dur * RATE)
    l = [0.0] * n; r = [0.0] * n
    pan = rnd.uniform(0.35, 0.65)
    ring = rnd.uniform(2300, 3200)
    low = rnd.uniform(500, 700)
    for i in range(n):
        t = i / RATE
        click = (rnd.random() * 2 - 1) * math.exp(-t / 0.0025)                     # the film tearing
        body = math.sin(2 * math.pi * low * (1 + 1.5 * t) * t) * math.exp(-t / 0.03) * 0.7   # the air let go
        tone = math.sin(2 * math.pi * ring * t) * math.exp(-t / 0.05) * 0.25        # a small high ring
        v = click * 0.8 + body + tone
        l[i] += v * (1 - pan); r[i] += v * pan
    for k in range(rnd.randint(2, 3)):                                              # a few drops falling back
        t0 = rnd.uniform(0.08, 0.2); f = rnd.uniform(1400, 2200)
        s = int(t0 * RATE)
        for i in range(int(0.05 * RATE)):
            if s + i >= n: break
            t = i / RATE
            v = 0.3 * math.sin(2 * math.pi * f * (1 + 4 * t) * t) * math.exp(-t / 0.012)
            l[s + i] += v * (1 - pan); r[s + i] += v * pan
    for i in range(n):
        g = min(1.0, (n - i) / (0.05 * RATE))
        l[i] *= g; r[i] *= g
    save(name, l, r)

def gullcry(name, seed):
    rnd = random.Random(seed)
    notes = rnd.randint(2, 4)
    dur = 0.25 + notes * 0.42 + 0.3; n = int(dur * RATE)
    dry = [0.0] * n
    t0 = 0.03
    top = rnd.uniform(1050, 1250)
    for k in range(notes):
        ln = rnd.uniform(0.26, 0.36) * (1.25 if k == 0 else 1.0)
        peak = top * rnd.uniform(0.95, 1.05) * (1.0 - 0.04 * k)
        ph = 0.0; s0 = int(t0 * RATE)
        for i in range(int(ln * RATE)):
            if s0 + i >= n: break
            t = i / float(int(ln * RATE))
            f = peak * (0.9 + 0.1 * min(1.0, t / 0.18)) if t < 0.18 else peak * (1.0 - 0.38 * ((t - 0.18) / 0.82) ** 1.3)
            ph += 2 * math.pi * f / RATE
            e = min(1.0, t / 0.05) * (1 - t) ** 1.4
            rasp = 0.75 + 0.25 * math.sin(2 * math.pi * 95 * i / RATE) + 0.1 * (rnd.random() - 0.5)
            v = 0.0
            for h in range(1, 9):
                fh = f * h
                w = math.exp(-((fh - 2300) / 650) ** 2) + 0.6 * math.exp(-((fh - 3700) / 700) ** 2) + 0.25 / h
                v += w * math.sin(h * ph)
            dry[s0 + i] += 0.4 * e * rasp * v
        t0 += ln + rnd.uniform(0.07, 0.16)
    n = min(n, int((t0 + 0.2) * RATE)); dry = dry[:n]       # no long silence after the last note
    l = [0.0] * n; r = [0.0] * n
    pan = rnd.uniform(0.3, 0.7)
    echo = int(rnd.uniform(0.11, 0.16) * RATE)
    prev = 0.0
    for i in range(n):
        x = dry[i] + (0.22 * dry[i - echo] if i >= echo else 0.0)
        prev = prev + 0.55 * (x - prev)                  # a little softened by the distance
        l[i] = prev * (1 - pan) + 0.15 * prev; r[i] = prev * pan + 0.15 * prev
    for i in range(n):
        g = min(1.0, i / (0.01 * RATE), (n - i) / (0.1 * RATE))
        l[i] *= g; r[i] *= g
    save(name, l, r)

def gulls():
    for k in (1, 2, 3, 4): gullcry('GullCry%d' % k, 16080 + k)

def carp():
    for k in (1, 2, 3): carpblow('CarpBlow%d' % k, 16070 + k)
    for k in (1, 2, 3): carppop('CarpPop%d' % k, 16075 + k)

if __name__ == '__main__':
    names = sys.argv[1:] or ['carp', 'gulls']
    for nm in names: globals()[nm]()
