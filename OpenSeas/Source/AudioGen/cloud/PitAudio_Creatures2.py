# Sounds for the fossil bed's creatures (Source/PitFossils.cs), made in a cloud session with nothing but Python's own
# library. 32 kHz, 16 bit, stereo, as the mod's other sounds are. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitAudio_Creatures2.py            (everything)
#   python3 Source/AudioGen/cloud/PitAudio_Creatures2.py leeds      (one, by its function's name)
#  - LeedsPass1/2 (round 1669): the leedsichthys going over, heard from below: the water pulled through a mouth like a
#    cave and out of the gills, a long low rush like wind through a barn, swelling and fading over seven seconds, with
#    the slow beat of the gill covers opening and the soft hiss of the rakers sieving, moving from one side to the other.
import math, os, random, struct, sys, wave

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

def lowpass(buf, cut, passes=2):
    # the water takes the edge off
    a = math.exp(-2 * math.pi * cut / RATE)
    for _ in range(passes):
        y = 0.0
        for i in range(len(buf)):
            y = (1 - a) * buf[i] + a * y; buf[i] = y
    return buf

def highpass(buf, cut):
    lo = lowpass(list(buf), cut, 1)
    return [b - c for b, c in zip(buf, lo)]

def leeds_pass(name, seed):
    rnd = random.Random(seed); dur = 7.0; n = int(dur * RATE)
    left_to_right = rnd.random() < 0.5
    rush = lowpass([rnd.uniform(-1, 1) for _ in range(n)], 220, 3)          # the great slow rush of water
    hiss = highpass(lowpass([rnd.uniform(-1, 1) for _ in range(n)], 3200, 1), 1400)   # the rakers sieving it
    beat = rnd.uniform(0.42, 0.5)                                            # the gill covers, about twice in five seconds
    ph = rnd.uniform(0, 2 * math.pi)
    l = [0.0] * n; r = [0.0] * n
    for i in range(n):
        t = i / RATE; u = t / dur
        swell = math.sin(math.pi * u) ** 1.6
        gills = 0.55 + 0.45 * (0.5 + 0.5 * math.sin(2 * math.pi * beat * t + ph)) ** 2
        hum = math.sin(2 * math.pi * 38 * t) * 0.25 + math.sin(2 * math.pi * 57 * t) * 0.12   # the body's own size
        v = (rush[i] * 9.0 * gills + hum * swell * 0.6) * swell + hiss[i] * 0.22 * swell * gills
        pan = u if left_to_right else 1 - u
        pan = 0.2 + 0.6 * pan
        l[i] = v * (1 - pan); r[i] = v * pan
    save(name, lowpass(l, 1800, 1), lowpass(r, 1800, 1))

def leeds():
    leeds_pass('LeedsPass1', 1669); leeds_pass('LeedsPass2', 1670)

if __name__ == '__main__':
    names = sys.argv[1:] or ['leeds']
    for nm in names: globals()[nm]()
