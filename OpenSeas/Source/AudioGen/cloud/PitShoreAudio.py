# The crystal shallows' small sounds, the ShoreSurface rounds (made in a cloud session with nothing but Python's own
# library). 32 kHz, 16 bit, stereo, as the mod's other sounds are. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitShoreAudio.py            (everything; or name the functions to run)
#  - CarpBlow1/2/3 (OS_Pit_CarpBubbleBlow, PitBubble.cs, round 1607): a bubble carp blowing its bubble, a little run of
#    wet bloops, each rising in pitch as the air leaves it, the last one longer and fuller as the bubble swells.
#  - CarpPop1/2/3 (OS_Pit_CarpBubblePop): the bubble bursting, a soft wet click with a small high ring after it.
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

def carp():
    for k in (1, 2, 3): carpblow('CarpBlow%d' % k, 16070 + k)
    for k in (1, 2, 3): carppop('CarpPop%d' % k, 16075 + k)

if __name__ == '__main__':
    names = sys.argv[1:] or ['carp']
    for nm in names: globals()[nm]()
