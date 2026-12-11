# The crystal shallows' own sounds (round 1203), made in a cloud session with nothing but Python's own library.
# 32 kHz, 16 bit, stereo, as the mod's other sounds are. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitShallowsAudio.py
# Played now and then, on the camera, while the cesspit's own sea (the surface map) is on screen (PitDeepSounds.cs,
# OS_Pit_Shallows), quiet, with the storm gulls' own far cries (OpenSeas/Gull/Cry1-3) among them:
#  - ShallowLap1/2/3: small waves running up the sand and drawing back, two or three of them, unhurried.
#  - ShallowPlink1/2: glass minnows jumping in the crystal water: little bright drops, each with a faint glassy ring,
#    as if the water itself were glass.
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

def lap(name, seed, waves):
    rnd = random.Random(seed)
    per = 2.6; dur = per * waves + 1.0; n = int(dur * RATE)
    noise = [rnd.uniform(-1, 1) for _ in range(n)]
    hi = lowpass(list(noise), 3500); lo = lowpass(list(noise), 300)
    wash = [h - l for h, l in zip(hi, lo)]
    l = [0.0] * n; r = [0.0] * n
    for w in range(waves):
        t0 = 0.2 + w * per + rnd.uniform(-0.2, 0.2); side = rnd.uniform(0.3, 0.7)
        for i in range(int(t0 * RATE), min(n, int((t0 + 2.3) * RATE))):
            t = i / RATE - t0
            e = (t / 0.6) ** 2 if t < 0.6 else math.exp(-(t - 0.6) * 2.2)          # up the sand, and drawing back
            fizz = 1.0 if t < 0.6 else 0.6 + 0.4 * math.exp(-(t - 0.6) * 3)
            v = wash[i] * e * fizz * 0.8
            l[i] += v * (1 - side); r[i] += v * side
    save(name, l, r)

def plink(name, seed):
    rnd = random.Random(seed)
    dur = 4.0; n = int(dur * RATE)
    l = [0.0] * n; r = [0.0] * n
    for k in range(rnd.randint(7, 11)):
        s = rnd.uniform(0.1, 3.3); i0 = int(s * RATE); side = rnd.random(); a = rnd.uniform(0.4, 1.0)
        splash = lowpass([rnd.uniform(-1, 1) for _ in range(int(0.05 * RATE))], 6000)
        for j in range(len(splash)):                                               # the drop
            v = splash[j] * a * 0.5 * math.exp(-j / (0.01 * RATE))
            l[i0 + j] += v * (1 - side); r[i0 + j] += v * side
        f = rnd.choice([1568, 1760, 1975.5, 2093, 2349.3]); ph = 0.0                  # the glass ring
        for j in range(int(0.9 * RATE)):
            if i0 + j >= n: break
            t = j / RATE
            v = a * 0.22 * math.sin(2 * math.pi * f * t) * math.exp(-t * 5)
            l[i0 + j] += v * (1 - side); r[i0 + j] += v * side
    save(name, lowpass(l, 7000), lowpass(r, 7000))

if __name__ == '__main__':
    lap('ShallowLap1', 1203, 2); lap('ShallowLap2', 1204, 3); lap('ShallowLap3', 1205, 2)
    plink('ShallowPlink1', 1206); plink('ShallowPlink2', 1207)
