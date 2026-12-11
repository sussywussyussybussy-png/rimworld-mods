# The deep's own sounds (round 1202), made in a cloud session with nothing but Python's own library. 32 kHz, 16 bit,
# stereo, as the mod's other sounds are. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitDeepAudio.py
# Played now and then, on the camera, while a cesspit layer is on screen (PitDeepSounds.cs, OS_Pit_Deep), quiet, so
# the layer is never quite silent:
#  - DeepCreak1/2: rock settling somewhere far off, a slow groaning creak and a small knock.
#  - DeepGroan1/2: something very large and very far away calling once, low, bending, swallowed by the water.
#  - DeepDrift1/2: a stream of bubbles going up past, near then gone, from one side to the other.
#  - DeepCrackle1: the snapping shrimp, a dry fizz of clicks all round, swelling and fading.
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

def bed(rnd, n, amp):
    b = 0.0; out = [0.0] * n
    for i in range(n): b += rnd.uniform(-1, 1) * 0.03; b *= 0.997; out[i] = b
    out = lowpass(out, 120)
    return [v * amp * math.sin(math.pi * i / n) for i, v in enumerate(out)]

def creak(name, seed):
    rnd = random.Random(seed)
    dur = 3.5; n = int(dur * RATE); l = bed(rnd, n, 6.0); r = list(l)
    i = int(0.4 * RATE); end = int(2.6 * RATE); side = rnd.uniform(0.2, 0.8)
    while i < end:
        u = (i - 0.4 * RATE) / (end - 0.4 * RATE)
        period = int(RATE / (14 + 30 * u + rnd.uniform(-3, 3))); f = 140 + 90 * u; a = 0.5 * math.sin(math.pi * u) + 0.08
        for j in range(min(period, n - i)):
            t = j / RATE; v = a * math.sin(2 * math.pi * f * t) * math.exp(-t * 60)
            l[i + j] += v * (1 - side); r[i + j] += v * side
        i += period
    k0 = int(2.9 * RATE)
    for j in range(int(0.3 * RATE)):                                              # the knock
        t = j / RATE; v = 0.6 * math.sin(2 * math.pi * 95 * t) * math.exp(-t * 22)
        l[k0 + j] += v * (1 - side); r[k0 + j] += v * side
    save(name, lowpass(l, 900), lowpass(r, 900))

def groan(name, seed, f0):
    rnd = random.Random(seed)
    dur = 5.0; n = int(dur * RATE); l = bed(rnd, n, 5.0); r = list(l); ph = 0.0
    for i in range(int(0.3 * RATE), int(4.4 * RATE)):
        t = (i / RATE - 0.3) / 4.1
        f = f0 * (1 + 0.25 * math.sin(math.pi * t) - 0.15 * t)
        ph += 2 * math.pi * f / RATE
        e = math.sin(math.pi * t) ** 2
        v = e * (math.sin(ph) + 0.4 * math.sin(2 * ph) + 0.15 * math.sin(3 * ph)) * 0.5
        l[i] += v * 0.8; r[i] += v
    echo = int(0.45 * RATE)
    for i in range(n - 1, echo, -1): l[i] += 0.3 * l[i - echo]; r[i] += 0.3 * r[i - echo]
    save(name, lowpass(l, 500, 2), lowpass(r, 500, 2))

def drift(name, seed):
    rnd = random.Random(seed)
    dur = 4.0; n = int(dur * RATE); l = bed(rnd, n, 4.0); r = list(l)
    for k in range(70):
        s = rnd.uniform(0.2, 3.4); i0 = int(s * RATE); pan = (s - 0.2) / 3.2
        near = math.sin(math.pi * pan); f0 = rnd.uniform(400, 1100); a = 0.25 * near * rnd.uniform(0.4, 1.0); ph = 0.0
        for j in range(int(0.04 * RATE)):
            if i0 + j >= n: break
            t = j / RATE; ph += 2 * math.pi * f0 * (1 + 10 * t) / RATE
            v = a * math.sin(ph) * math.exp(-t * 90)
            l[i0 + j] += v * (1 - pan); r[i0 + j] += v * pan
    save(name, lowpass(l, 2500), lowpass(r, 2500))

def crackle(name, seed):
    rnd = random.Random(seed)
    dur = 4.0; n = int(dur * RATE); l = bed(rnd, n, 3.0); r = list(l)
    for k in range(900):
        s = rnd.uniform(0.0, dur - 0.01); i0 = int(s * RATE)
        e = math.sin(math.pi * s / dur) ** 1.5; a = rnd.uniform(0.1, 0.5) * e; side = rnd.random()
        for j in range(int(0.002 * RATE)):
            v = a * rnd.uniform(-1, 1) * (1 - j / (0.002 * RATE))
            l[i0 + j] += v * (1 - side); r[i0 + j] += v * side
    save(name, lowpass(l, 6000), lowpass(r, 6000))

if __name__ == '__main__':
    creak('DeepCreak1', 1202); creak('DeepCreak2', 1203)
    groan('DeepGroan1', 1204, 62); groan('DeepGroan2', 1205, 48)
    drift('DeepDrift1', 1206); drift('DeepDrift2', 1207)
    crackle('DeepCrackle1', 1208)
