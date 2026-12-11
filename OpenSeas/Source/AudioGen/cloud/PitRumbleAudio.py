# The leviathan's road shaking (Source/PitRoad.cs, round 1196), made in a cloud session with nothing but Python's own
# library: a deep rumble swelling and dying over about five seconds (brown noise under two slow low tones, heard
# through water, the top taken off), with a scatter of small stones and bones rattling as it peaks. 32 kHz, 16 bit,
# stereo, as the mod's other sounds are. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitRumbleAudio.py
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
    a = math.exp(-2 * math.pi * cut / RATE)
    for _ in range(passes):
        y = 0.0
        for i in range(len(buf)):
            y = (1 - a) * buf[i] + a * y; buf[i] = y
    return buf

def rumble(name, seed, dur, peak_at, f1, f2):
    rnd = random.Random(seed)
    n = int(dur * RATE)
    def env(t):
        if t < peak_at: u = t / peak_at; return u * u * (3 - 2 * u)
        u = (t - peak_at) / (dur - peak_at); return (1 - u) ** 1.6
    chans = []
    for c in range(2):
        b = 0.0; noise = [0.0] * n
        for i in range(n):                                                    # brown noise
            b += rnd.uniform(-1, 1) * 0.04; b *= 0.998; noise[i] = b
        lowpass(noise, 90)
        out = [0.0] * n
        ph1 = rnd.uniform(0, 6.28); ph2 = rnd.uniform(0, 6.28)
        for i in range(n):
            t = i / RATE
            wob = 1 + 0.08 * math.sin(2 * math.pi * 0.7 * t + c)
            ph1 += 2 * math.pi * f1 * wob / RATE; ph2 += 2 * math.pi * f2 / RATE
            out[i] = env(t) * (noise[i] * 9.0 + 0.35 * math.sin(ph1) + 0.2 * math.sin(ph2))
        chans.append(out)
    for k in range(rnd.randint(18, 26)):                                       # stones and bones rattling near the peak
        t0 = rnd.gauss(peak_at, dur * 0.18)
        if t0 < 0.1 or t0 > dur - 0.3: continue
        i0 = int(t0 * RATE); f = rnd.uniform(500, 1400); amp = rnd.uniform(0.04, 0.12) * env(t0); side = rnd.random()
        for j in range(int(0.05 * RATE)):
            v = amp * math.exp(-j / (0.008 * RATE)) * math.sin(2 * math.pi * f * j / RATE)
            chans[0][i0 + j] += v * (1 - side); chans[1][i0 + j] += v * side
    for c in range(2): lowpass(chans[c], 1800, 1)                              # through water
    save(name, chans[0], chans[1])

if __name__ == '__main__':
    rumble('Rumble1', 1196, 5.0, 1.8, 38, 57)
    rumble('Rumble2', 1197, 5.5, 2.3, 33, 49)
