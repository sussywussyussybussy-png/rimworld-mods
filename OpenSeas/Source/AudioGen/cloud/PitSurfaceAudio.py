# The crystal shallows' sounds, the Surface rounds (made in a cloud session with nothing but Python's own library).
# 32 kHz, 16 bit, stereo, as the mod's other sounds are. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitSurfaceAudio.py
#  - RibbonShimmer1/2/3 (OS_Pit_RibbonShimmer, PitRibbons.cs): the crystal ribbons dancing in the evening, as a wet
#    finger round the rim of a glass sounds: two or three clear tones that swell and fade, beating slowly against
#    each other, the sound going round from one ear to the other as the ring of fish goes round.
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

def shimmer(name, seed, tones):
    rnd = random.Random(seed)
    dur = 4.2; n = int(dur * RATE)
    l = [0.0] * n; r = [0.0] * n
    turn = rnd.uniform(0.35, 0.5)                        # the ring going round, in turns a second
    start = rnd.uniform(0, 2 * math.pi)
    for k, f in enumerate(tones):
        t0 = 0.15 + k * rnd.uniform(0.35, 0.6)
        beat = rnd.uniform(0.6, 1.6)                     # the slow beating of a rubbed glass
        a = 0.5 / (1 + k * 0.4)
        for i in range(int(t0 * RATE), n):
            t = i / RATE - t0
            rise = min(1.0, t / 1.1) ** 2                # swelling in
            fall = math.exp(-max(0.0, t - 1.4) * 1.3)    # and fading
            e = rise * fall * (0.75 + 0.25 * math.sin(2 * math.pi * beat * t))
            v = a * e * (math.sin(2 * math.pi * f * t) + 0.18 * math.sin(2 * math.pi * f * 2.01 * t))
            side = 0.5 + 0.35 * math.sin(start + 2 * math.pi * turn * (i / RATE))
            l[i] += v * (1 - side); r[i] += v * side
    for i in range(n):                                   # no click at either end
        g = min(1.0, i / (0.05 * RATE), (n - i) / (0.3 * RATE))
        l[i] *= g; r[i] *= g
    save(name, l, r)

if __name__ == '__main__':
    shimmer('RibbonShimmer1', 2101, [1318.5, 1975.5])
    shimmer('RibbonShimmer2', 2102, [1174.7, 1760.0, 2349.3])
    shimmer('RibbonShimmer3', 2103, [1568.0, 2093.0])
