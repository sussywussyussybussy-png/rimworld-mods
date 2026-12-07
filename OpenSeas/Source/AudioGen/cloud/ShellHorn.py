# ANSWERING THE SONG (Source/Leviathan.cs: Song): a colonist answers the Devil Whale on a shell horn. One long
# breathy note that swells, wavers and falls away a little at the end, close by, with a short tail of the shore's
# echo. Made with nothing but Python's own library; 32 kHz, 16 bit, stereo. Run from the mod's root:
#   python3 Source/AudioGen/cloud/ShellHorn.py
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

def horn(name, seed):
    rnd = random.Random(seed); secs = 5.0; n = int(secs * RATE)
    dry = [0.0] * n
    ph = 0.0; breath = 0.0
    blow = int(3.4 * RATE)
    for i in range(blow):
        t = i / float(blow)
        f = 174.0 * (1.0 + 0.02 * min(1.0, t * 6.0)) * (1.0 - 0.05 * max(0.0, t - 0.8) / 0.2)
        f *= 1.0 + 0.006 * math.sin(2 * math.pi * 5.1 * i / RATE)
        ph += 2 * math.pi * f / RATE
        env = min(1.0, t / 0.12) * (1.0 if t < 0.8 else max(0.0, 1.0 - (t - 0.8) / 0.2) ** 1.5)
        s = math.sin(ph) + 0.6 * math.sin(2 * ph) + 0.42 * math.sin(3 * ph + 0.3) + 0.2 * math.sin(4 * ph) + 0.1 * math.sin(6 * ph)
        breath += 0.2 * (rnd.uniform(-1, 1) - breath)
        dry[i] = (s + 0.5 * breath) * env
    left = list(dry); right = list(dry)
    for (delay, gain, pan) in ((0.31, 0.28, 0.3), (0.67, 0.16, 0.7), (1.05, 0.08, 0.5)):
        d = int(delay * RATE)
        for i in range(d, n):
            left[i] += dry[i - d] * gain * (1.0 - pan)
            right[i] += dry[i - d] * gain * pan
    save(name, left, right)

horn('Horn1', 270)
