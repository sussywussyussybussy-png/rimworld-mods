# THE SONG AT NIGHT (Source/Leviathan.cs: Song): the Devil Whale heard far off on the night after it passed in
# peace. Two long calls, low and sliding, with a faint echo, as if from a long way over water. Made with
# nothing but Python's own library; 32 kHz, 16 bit, stereo, as the mod's other sounds are. Run from the mod's root:
#   python3 Source/AudioGen/cloud/WhaleSong.py
import math, os, random, struct, wave

RATE = 32000
OUT = 'Sounds/OpenSeas/Leviathan/'

def save(name, left, right):
    peak = max(1e-6, max(max(abs(v) for v in left), max(abs(v) for v in right)))
    k = 0.6 * 32767 / peak
    os.makedirs(OUT, exist_ok=True)
    w = wave.open(OUT + name + '.wav', 'wb')
    w.setnchannels(2); w.setsampwidth(2); w.setframerate(RATE)
    w.writeframes(b''.join(struct.pack('<hh', int(l * k), int(r * k)) for l, r in zip(left, right)))
    w.close()

def call(buf, start, secs, f0, f1, f2, gain):
    n = int(secs * RATE); ph = 0.0
    for i in range(n):
        t = i / float(n)
        f = f0 + (f1 - f0) * math.sin(math.pi * t) + (f2 - f0) * t * t
        f *= 1.0 + 0.012 * math.sin(2 * math.pi * 4.3 * i / RATE)
        ph += 2 * math.pi * f / RATE
        env = math.sin(math.pi * t) ** 1.5
        s = math.sin(ph) + 0.45 * math.sin(2 * ph + 0.4) + 0.2 * math.sin(3 * ph + 1.1) + 0.08 * math.sin(5 * ph)
        j = start + i
        if j < len(buf): buf[j] += s * env * gain

def song(name, seed):
    rnd = random.Random(seed); secs = 9.0; n = int(secs * RATE)
    dry = [0.0] * n
    call(dry, int(0.3 * RATE), 3.2, 96, 150, 82, 1.0)
    call(dry, int(4.0 * RATE), 3.6, 120, 178, 70, 0.8)
    # far off: the top taken off, a breath of sea noise under it, and two soft echoes
    lp = 0.0; nl = 0.0
    for i in range(n):
        lp += 0.09 * (dry[i] - lp)
        nl += 0.004 * (rnd.uniform(-1, 1) - nl)
        dry[i] = lp + nl * 0.6
    l = [0.0] * n; r = [0.0] * n
    d1 = int(0.41 * RATE); d2 = int(0.87 * RATE)
    for i in range(n):
        a = dry[i]
        b = dry[i - d1] * 0.35 if i >= d1 else 0.0
        c = dry[i - d2] * 0.2 if i >= d2 else 0.0
        fade = min(1.0, i / (0.2 * RATE)) * min(1.0, (n - i) / (0.8 * RATE))
        l[i] = (a + b * 0.6 + c) * fade
        r[i] = (a * 0.9 + b + c * 0.6) * fade
    save(name, l, r)

if __name__ == '__main__':
    song('Song1', 71)
