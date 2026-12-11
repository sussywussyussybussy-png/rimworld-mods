# Wonder (round 1201), made in a cloud session with nothing but Python's own library. 32 kHz, 16 bit, stereo, as the
# mod's other sounds are. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitWonderAudio.py
#  - Wonder1/2/3 (OS_Pit_Wonder: meeting one of the rare creatures (PitRareMeet), finding a landmark (PitLandmarks)):
#    a few soft glassy notes rising, bell-like, each ringing on, over a breath of shimmering air, through water.
#    Gentle: it should feel like a held breath, not a fanfare. About three seconds.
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

def wonder(name, seed, root, steps):
    rnd = random.Random(seed)
    dur = 3.4; n = int(dur * RATE)
    l = [0.0] * n; r = [0.0] * n
    for k, st in enumerate(steps):                                                 # the notes, rising, each ringing on
        f = root * 2 ** (st / 12.0); t0 = 0.05 + k * 0.28 + rnd.uniform(-0.02, 0.02); i0 = int(t0 * RATE)
        side = 0.25 + 0.5 * k / max(1, len(steps) - 1)
        for j in range(n - i0):
            t = j / RATE
            env = (min(1.0, t / 0.012)) * math.exp(-t * 1.6)
            v = env * (math.sin(2 * math.pi * f * t) + 0.35 * math.sin(2 * math.pi * f * 2.76 * t) * math.exp(-t * 4) + 0.15 * math.sin(2 * math.pi * f * 5.4 * t) * math.exp(-t * 7))
            v *= 0.5 * (1 + 0.04 * math.sin(2 * math.pi * 5.5 * t))
            l[i0 + j] += v * (1 - side); r[i0 + j] += v * side
    air = [rnd.uniform(-1, 1) for _ in range(n)]
    lo = lowpass(list(air), 2500); hi = lowpass(list(air), 9000)
    for i in range(n):                                                             # the shimmer
        e = 0.07 * math.sin(math.pi * i / n) ** 2
        v = (hi[i] - lo[i]) * e
        l[i] += v; r[i] += v * 0.8
    save(name, lowpass(l, 5000), lowpass(r, 5000))

if __name__ == '__main__':
    wonder('Wonder1', 1201, 523.25, [0, 4, 7, 11, 14])
    wonder('Wonder2', 1202, 587.33, [0, 3, 7, 10, 14])
    wonder('Wonder3', 1203, 493.88, [0, 5, 9, 12, 16])
