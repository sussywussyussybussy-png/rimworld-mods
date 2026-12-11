# The dive heard (round 1199), made in a cloud session with nothing but Python's own library. 32 kHz, 16 bit, stereo,
# as the mod's other sounds are. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitDiveAudio.py
#  - DiveDown1/2 (OS_Pit_DiveDown, CesspitDive.Move, arriving on a layer): the whirlpool's rush swirling round from ear
#    to ear and falling away below, a gulp of bubbles, then the deep quiet of the layer and the pressure in the ears.
#  - DiveUp1/2 (OS_Pit_DiveUp, arriving at the crystal water): bubbles streaming up and rising in pitch, and the head
#    breaking the surface with a splash and the air all at once.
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

def sweep_lowpass(buf, cut0, cut1):
    y = 0.0; n = len(buf); out = [0.0] * n
    for i in range(n):
        c = cut0 + (cut1 - cut0) * i / n; a = math.exp(-2 * math.pi * c / RATE)
        y = (1 - a) * buf[i] + a * y; out[i] = y
    return out

def bubbles(l, r, rnd, t0, t1, count, f_lo, f_hi, amp, rise):
    n = len(l)
    for k in range(count):
        s = rnd.uniform(t0, t1); i0 = int(s * RATE); f0 = rnd.uniform(f_lo, f_hi); a = amp * rnd.uniform(0.5, 1.0); side = rnd.random(); ph = 0.0
        for j in range(int(0.045 * RATE)):
            if i0 + j >= n: break
            t = j / RATE; ph += 2 * math.pi * f0 * (1 + rise * t) / RATE
            v = a * math.sin(ph) * math.exp(-t * 80)
            l[i0 + j] += v * (1 - side); r[i0 + j] += v * side

def down(name, seed):
    rnd = random.Random(seed)
    dur = 3.2; n = int(dur * RATE)
    noise = [rnd.uniform(-1, 1) for _ in range(n)]
    rush = sweep_lowpass(noise, 2400, 250)                                         # the rush, darkening as it goes down
    l = [0.0] * n; r = [0.0] * n
    for i in range(n):
        t = i / RATE
        e = (t / 0.25 if t < 0.25 else math.exp(-(t - 0.25) * 1.3))
        pan = 0.5 + 0.45 * math.sin(2 * math.pi * (1.6 - 0.35 * t) * t)            # swirling ear to ear, slowing
        l[i] = rush[i] * e * (1 - pan) * 1.6; r[i] = rush[i] * e * pan * 1.6
    bubbles(l, r, rnd, 0.05, 0.9, 26, 350, 900, 0.35, 9)
    ph = 0.0
    for i in range(int(1.0 * RATE), n):                                            # the pressure: a low hum swelling in
        t = (i - RATE) / RATE; ph += 2 * math.pi * 46 / RATE
        v = 0.12 * math.sin(ph) * min(1.0, t / 0.8) * (1 - (i / float(n)) ** 3)
        l[i] += v; r[i] += v
    save(name, lowpass(l, 3000), lowpass(r, 3000))

def up(name, seed):
    rnd = random.Random(seed)
    dur = 2.6; n = int(dur * RATE)
    l = [0.0] * n; r = [0.0] * n
    bubbles(l, r, rnd, 0.0, 1.3, 40, 300, 700, 0.3, 14)                            # streaming up
    bubbles(l, r, rnd, 0.6, 1.4, 20, 700, 1500, 0.25, 18)
    t_br = 1.45; i0 = int(t_br * RATE)
    noise = [rnd.uniform(-1, 1) for _ in range(n - i0)]
    burst = lowpass(noise, 7000)
    lo = lowpass(list(noise), 600)
    for j in range(n - i0):                                                        # breaking the surface: a bright splash
        t = j / RATE; e = math.exp(-t * 4.5)
        v = (burst[j] - lo[j]) * e * 0.9
        l[i0 + j] += v; r[i0 + j] += v * 0.9
    for j in range(int(0.9 * RATE)):                                               # water running off, and air
        if i0 + j + 1600 >= n: break
        t = j / RATE
        v = rnd.uniform(-1, 1) * 0.08 * math.exp(-t * 2.2)
        l[i0 + 1600 + j] += v; r[i0 + 1600 + j] += v
    save(name, l, r)

if __name__ == '__main__':
    down('DiveDown1', 1199); down('DiveDown2', 1200)
    up('DiveUp1', 1201); up('DiveUp2', 1202)
