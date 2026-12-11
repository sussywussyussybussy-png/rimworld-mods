# The divers' gear heard (round 1197), made in a cloud session with nothing but Python's own library. 32 kHz, 16 bit,
# stereo, as the mod's other sounds are. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitGearAudio.py
#  - FlareHiss1/2 (OS_Pit_FlareHiss, PitFlares.cs): a striker's scrape, the catch, and a hissing, spitting burn under
#    water, muffled, a second and a half, dying down to a steady seethe.
#  - BaitPlop1/2 (OS_Pit_BaitPlop, PitBait.cs): a line whipping out, and the weight and the meat landing with a dull
#    underwater thud and a little cloud of bubbles.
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

def flare(name, seed):
    rnd = random.Random(seed)
    dur = 2.4; n = int(dur * RATE)
    chans = []
    for c in range(2):
        noise = [rnd.uniform(-1, 1) for _ in range(n)]
        hiss = highpass(lowpass(noise, 5200), 900)
        out = [0.0] * n
        for i in range(n):
            t = i / RATE
            if t < 0.12: e = 0.5 * (t / 0.12)                                         # the scrape
            elif t < 0.22: e = 0.4 + 6.0 * (t - 0.12)                                 # the catch
            else: e = 1.0 * math.exp(-(t - 0.22) * 1.1) + 0.35                        # the burn, settling
            if t > dur - 0.4: e *= (dur - t) / 0.4
            sput = 1.0 + (0.8 if rnd.random() < 0.004 else 0.0)                         # spitting
            out[i] = hiss[i] * e * sput
        chans.append(lowpass(out, 3800))
    for k in range(rnd.randint(20, 30)):                                              # crackles
        t0 = rnd.uniform(0.25, dur - 0.3); i0 = int(t0 * RATE); amp = rnd.uniform(0.2, 0.6); side = rnd.random()
        for j in range(int(0.006 * RATE)):
            v = amp * rnd.uniform(-1, 1) * (1 - j / (0.006 * RATE))
            chans[0][i0 + j] += v * (1 - side); chans[1][i0 + j] += v * side
    save(name, chans[0], chans[1])

def plop(name, seed):
    rnd = random.Random(seed)
    dur = 1.6; n = int(dur * RATE)
    l = [0.0] * n; r = [0.0] * n
    noise = [rnd.uniform(-1, 1) for _ in range(n)]
    whip = highpass(lowpass(list(noise), 3000), 600)
    for i in range(int(0.35 * RATE)):                                                 # the line whipping out, left to right
        t = i / RATE; e = math.sin(math.pi * t / 0.35) ** 2 * 0.35; pan = t / 0.35
        l[i] += whip[i] * e * (1 - pan); r[i] += whip[i] * e * pan
    t_hit = 0.42; i0 = int(t_hit * RATE); f = 90.0; ph = 0.0
    for j in range(int(0.5 * RATE)):                                                  # the thud: a falling low tone
        t = j / RATE; f = 70 + 80 * math.exp(-t * 18); ph += 2 * math.pi * f / RATE
        v = math.sin(ph) * math.exp(-t * 9) * 0.9
        l[i0 + j] += v * 0.7; r[i0 + j] += v
    for k in range(rnd.randint(14, 22)):                                              # bubbles: little rising chirps
        t0 = t_hit + rnd.uniform(0.02, 0.9); b0 = int(t0 * RATE); f0 = rnd.uniform(300, 900); amp = rnd.uniform(0.08, 0.25); side = rnd.random(); ph = 0.0
        for j in range(int(0.04 * RATE)):
            t = j / RATE; ph += 2 * math.pi * f0 * (1 + 8 * t) / RATE
            v = amp * math.sin(ph) * math.exp(-t * 90)
            if b0 + j < n: l[b0 + j] += v * (1 - side); r[b0 + j] += v * side
    save(name, lowpass(l, 2600), lowpass(r, 2600))

if __name__ == '__main__':
    flare('FlareHiss1', 1197); flare('FlareHiss2', 1198)
    plop('BaitPlop1', 1199); plop('BaitPlop2', 1200)
