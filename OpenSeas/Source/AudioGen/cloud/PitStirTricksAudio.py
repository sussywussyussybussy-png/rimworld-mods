# Sounds for the cesspit's creature tricks (PitTricks.cs, PitMarch.cs), made in a cloud session with nothing but
# Python's own library. 32 kHz, 16 bit, stereo, as the mod's other sounds are. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitStirTricksAudio.py
#  - SnailTick1/2 (round 1655): the clockwork snail, heard close: a small brass tick and tock, slow and even, as a
#    mantel clock would sound with its case full of water.
#  - SnailHurry1 (round 1655): the same works near the end of their spring, ticking fast and a little unevenly.
#  - SnailStop1 (round 1655): the spring running out: a last few ticks slowing, a soft whirr and a dull click.
#  - CrabMarch1/2 (round 1656): the snow crabs marching across the ice grotto, heard close: a dry pattering of
#    hundreds of pointed legs on ice, coming up out of nothing, passing from one side to the other, and going.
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

def lowpass(buf, cut, passes=2):
    # the water takes the edge off
    a = math.exp(-2 * math.pi * cut / RATE)
    for _ in range(passes):
        y = 0.0
        for i in range(len(buf)):
            y = (1 - a) * buf[i] + a * y; buf[i] = y
    return buf

def tick(l, r, at, rnd, pitch, gain, pan):
    # one tick: a dry little burst of noise and a short brass ping
    i0 = int(at * RATE)
    for j in range(int(0.09 * RATE)):
        if i0 + j >= len(l): break
        t = j / RATE
        v = rnd.uniform(-1, 1) * math.exp(-t * 700) * 0.7
        v += math.sin(2 * math.pi * pitch * t) * math.exp(-t * 90) * 0.55
        v += math.sin(2 * math.pi * pitch * 2.7 * t) * math.exp(-t * 160) * 0.25
        l[i0 + j] += v * gain * (1 - pan); r[i0 + j] += v * gain * pan

def snail_tick(name, seed):
    rnd = random.Random(seed); n = int(2.2 * RATE)
    l = [0.0] * n; r = [0.0] * n; pan = rnd.uniform(0.4, 0.6)
    f = rnd.uniform(2300, 2600)
    for k in range(4):                                  # tick, tock, tick, tock: two a second
        tick(l, r, 0.05 + k * 0.5 + rnd.uniform(-0.01, 0.01), rnd, f if k % 2 == 0 else f * 0.84, 1.0 if k % 2 == 0 else 0.8, pan)
    save(name, lowpass(l, 2600), lowpass(r, 2600))

def snail_hurry(name, seed):
    rnd = random.Random(seed); n = int(2.2 * RATE)
    l = [0.0] * n; r = [0.0] * n; pan = 0.5
    f = 2500; t = 0.04; k = 0
    while t < 2.05:                                     # about seven a second, not quite even
        tick(l, r, t, rnd, f if k % 2 == 0 else f * 0.84, 0.9 if k % 2 == 0 else 0.7, pan)
        t += 0.14 + rnd.uniform(-0.025, 0.025); k += 1
    save(name, lowpass(l, 2600), lowpass(r, 2600))

def snail_stop(name, seed):
    rnd = random.Random(seed); n = int(3.0 * RATE)
    l = [0.0] * n; r = [0.0] * n; pan = 0.5
    t = 0.04; gap = 0.16; k = 0
    while t < 1.5:                                      # the last ticks, each a little later than the one before
        tick(l, r, t, rnd, 2500 if k % 2 == 0 else 2100, 0.9 - k * 0.05, pan)
        t += gap; gap *= 1.35; k += 1
    w0 = int(1.55 * RATE)
    for j in range(int(0.6 * RATE)):                    # the spring lets go: a falling soft whirr
        t2 = j / RATE; u = t2 / 0.6
        v = math.sin(2 * math.pi * (60 - 40 * u) * t2 * 6) * rnd.uniform(0.6, 1.0) * 0.07 * math.sin(math.pi * u)
        l[w0 + j] += v; r[w0 + j] += v
    c0 = int(2.25 * RATE)
    for j in range(int(0.25 * RATE)):                   # and a dull click as it comes to rest
        t2 = j / RATE
        v = math.sin(2 * math.pi * 420 * t2) * math.exp(-t2 * 40) * 0.3 + rnd.uniform(-1, 1) * math.exp(-t2 * 400) * 0.2
        l[c0 + j] += v; r[c0 + j] += v
    save(name, lowpass(l, 2200), lowpass(r, 2200))

def crab_march(name, seed):
    rnd = random.Random(seed); dur = 3.6; n = int(dur * RATE)
    l = [0.0] * n; r = [0.0] * n
    left_to_right = rnd.random() < 0.5
    for _ in range(1400):                               # every leg a tiny hard click on the ice
        t = rnd.uniform(0.0, dur - 0.02); u = t / dur
        swell = math.sin(math.pi * u) ** 1.5
        if rnd.random() > swell: continue
        pan = u if left_to_right else 1 - u
        pan = min(1.0, max(0.0, pan + rnd.uniform(-0.2, 0.2)))
        f = rnd.uniform(3000, 5200); a = rnd.uniform(0.2, 0.6); i0 = int(t * RATE)
        for j in range(int(0.012 * RATE)):
            tt = j / RATE
            v = a * (math.sin(2 * math.pi * f * tt) * 0.6 + rnd.uniform(-1, 1) * 0.4) * math.exp(-tt * 900)
            l[i0 + j] += v * (1 - pan); r[i0 + j] += v * pan
    save(name, lowpass(l, 3800, 1), lowpass(r, 3800, 1))

if __name__ == '__main__':
    snail_tick('SnailTick1', 1655); snail_tick('SnailTick2', 1656)
    snail_hurry('SnailHurry1', 1657)
    snail_stop('SnailStop1', 1658)
    crab_march('CrabMarch1', 1661); crab_march('CrabMarch2', 1662)
