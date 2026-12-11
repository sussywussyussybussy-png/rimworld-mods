# A hunter turns (round 1200), made in a cloud session with nothing but Python's own library. 32 kHz, 16 bit, stereo,
# as the mod's other sounds are. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitHuntAudio.py
#  - HunterTurns1/2/3 (OS_Pit_HunterTurns, PitHunt, when a creature of the layer turns on a diver): two heavy beats
#    close together, like a heart jumping, under a low pressure-wave that swells and bends down, and a sour pair of
#    tones grinding against each other, heard through water. About two and a half seconds.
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

def turns(name, seed, base, gap):
    rnd = random.Random(seed)
    dur = 2.6; n = int(dur * RATE)
    l = [0.0] * n; r = [0.0] * n
    for k, t0 in enumerate((0.0, gap)):                                            # the two beats
        i0 = int(t0 * RATE); ph = 0.0
        for j in range(int(0.45 * RATE)):
            t = j / RATE; ph += 2 * math.pi * (52 + 60 * math.exp(-t * 25)) / RATE
            v = (1.0 if k == 0 else 0.8) * math.sin(ph) * math.exp(-t * 9)
            l[i0 + j] += v; r[i0 + j] += v
    ph1 = ph2 = ph3 = 0.0
    for i in range(int(0.15 * RATE), n):                                           # the swell, bending down
        t = i / RATE; u = (t - 0.15) / (dur - 0.15)
        e = math.sin(math.pi * min(1.0, u * 1.4)) ** 1.5 * (1 - u) ** 0.5
        f = base * (1 - 0.18 * u)
        ph1 += 2 * math.pi * f / RATE; ph2 += 2 * math.pi * f * 1.06 / RATE; ph3 += 2 * math.pi * f * 0.5 / RATE   # the sour pair, and an octave under
        v = e * (0.32 * math.sin(ph1) + 0.28 * math.sin(ph2) + 0.4 * math.sin(ph3))
        l[i] += v * (0.9 + 0.1 * math.sin(t * 3)); r[i] += v * (0.9 - 0.1 * math.sin(t * 3))
    noise = lowpass([rnd.uniform(-1, 1) for _ in range(n)], 160, 2)                # the water moving
    for i in range(n):
        e = math.sin(math.pi * i / n) * 6.0
        l[i] += noise[i] * e; r[i] += noise[i] * e * 0.95
    save(name, lowpass(l, 1600), lowpass(r, 1600))

if __name__ == '__main__':
    turns('HunterTurns1', 1200, 110, 0.32)
    turns('HunterTurns2', 1201, 98, 0.28)
    turns('HunterTurns3', 1202, 123, 0.36)
