# Sounds of the shallows and the clam beds (round 1198), made in a cloud session with nothing but Python's own library.
# 32 kHz, 16 bit, stereo, as the mod's other sounds are. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitWaterAudio.py
#  - ShoalSplash1/2/3 (OS_Pit_ShoalSplash, PitBoil.cs): a shoal boiling at the surface, two seconds of small fish
#    breaking the water all at once, quick bright splashes and drops scattered left and right over a hiss of froth.
#  - ClamCreak1/2 (OS_Pit_ClamCreak, PitClams.cs): a giant clam's hinge giving under a knife, a slow wet creak.
#  - ClamSnap1 (OS_Pit_ClamSnap, PitClams.cs): the shell clapping shut, a hard dull clack.
import math, os, random, struct, wave

RATE = 32000
OUT = 'Sounds/OpenSeas/Cesspit/'

def save(name, left, right):
    peak = max(1e-6, max(max(abs(v) for v in left), max(abs(v) for v in right)))
    k = 0.89 * 32767 / peak
    os.makedirs(OUT, exist_ok=True)
    w = wave.open(OUT + name + '.wav', 'wb')
    w.setnchannels(2); w.setsampwidth(2); w.setframerate(RATE)
    w.writeframes(b''.join(struct.pack('<hh', int(l * k), int(r * k)) for l, r in zip(left, right)))
    w.close()

def lowpass(buf, cut, passes=1):
    a = math.exp(-2 * math.pi * cut / RATE)
    for _ in range(passes):
        y = 0.0
        for i in range(len(buf)):
            y = (1 - a) * buf[i] + a * y; buf[i] = y
    return buf

def highpass(buf, cut):
    lo = lowpass(list(buf), cut)
    return [b - l for b, l in zip(buf, lo)]

def splash(name, seed):
    rnd = random.Random(seed)
    dur = 2.2; n = int(dur * RATE)
    l = [0.0] * n; r = [0.0] * n
    froth = highpass(lowpass([rnd.uniform(-1, 1) for _ in range(n)], 6000), 1500)
    for i in range(n):
        t = i / RATE; e = 0.12 * math.sin(math.pi * t / dur) ** 0.6
        l[i] += froth[i] * e; r[i] += froth[i] * e * 0.9
    for k in range(rnd.randint(28, 40)):                                             # fish breaking the water
        t0 = rnd.uniform(0.05, dur - 0.25); i0 = int(t0 * RATE); side = rnd.random(); amp = rnd.uniform(0.25, 0.8)
        burst = highpass(lowpass([rnd.uniform(-1, 1) for _ in range(int(0.09 * RATE))], rnd.uniform(3000, 7000)), 700)
        for j in range(len(burst)):
            v = burst[j] * amp * math.exp(-j / (0.022 * RATE))
            l[i0 + j] += v * (1 - side); r[i0 + j] += v * side
        if rnd.random() < 0.6:                                                       # a drop falling back
            d0 = i0 + int(rnd.uniform(0.08, 0.2) * RATE); f0 = rnd.uniform(900, 2200); ph = 0.0
            for j in range(int(0.03 * RATE)):
                if d0 + j >= n: break
                t = j / RATE; ph += 2 * math.pi * f0 * (1 + 6 * t) / RATE
                v = 0.15 * amp * math.sin(ph) * math.exp(-t * 120)
                l[d0 + j] += v * (1 - side); r[d0 + j] += v * side
    save(name, l, r)

def creak(name, seed):
    rnd = random.Random(seed)
    dur = 1.4; n = int(dur * RATE)
    l = [0.0] * n; r = [0.0] * n
    t = 0.0; i = int(0.05 * RATE)
    while i < n - int(0.15 * RATE):                                                  # a stick-slip creak: pulses, slowing, rising
        u = i / float(n)
        period = int(RATE / (38 + 50 * u + rnd.uniform(-4, 4)))
        f = 300 + 260 * u; amp = 0.6 * math.sin(math.pi * min(1.0, u * 1.2)) + 0.1
        for j in range(min(period, n - i)):
            tt = j / RATE
            v = amp * math.sin(2 * math.pi * f * tt) * math.exp(-tt * 140)
            l[i + j] += v; r[i + j] += v * 0.85
        i += period
    l = lowpass(l, 2200); r = lowpass(r, 2200)
    wet = lowpass([rnd.uniform(-1, 1) for _ in range(n)], 900)                       # wet meat
    for k in range(n): e = 0.6 * math.sin(math.pi * k / n); l[k] += wet[k] * e; r[k] += wet[k] * e
    save(name, l, r)

def snap(name, seed):
    rnd = random.Random(seed)
    dur = 0.7; n = int(dur * RATE)
    l = [0.0] * n; r = [0.0] * n
    clack = lowpass([rnd.uniform(-1, 1) for _ in range(n)], 2500)
    ph = 0.0
    for i in range(n):
        t = i / RATE
        ph += 2 * math.pi * (180 + 120 * math.exp(-t * 40)) / RATE
        v = clack[i] * 1.6 * math.exp(-t * 60) + 0.7 * math.sin(ph) * math.exp(-t * 14)
        l[i] = v; r[i] = v * 0.92
    save(name, lowpass(l, 3000), lowpass(r, 3000))

if __name__ == '__main__':
    splash('ShoalSplash1', 1198); splash('ShoalSplash2', 1199); splash('ShoalSplash3', 1200)
    creak('ClamCreak1', 1201); creak('ClamCreak2', 1202)
    snap('ClamSnap1', 1203)
