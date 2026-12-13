# Round 370 of the perfect cesspit, the upside-down sea: rain rings. 128x128.
#   RainRings/RainRings{A,B,C}.png   rain falling on the sea's surface from the far side, seen from underneath: each drop
#   a set of rings spreading out from where it struck, a bright crest with a shadowed trough inside it and a fainter
#   ring behind, and a dimple at the centre where the drop went in. A: a shower of small fresh rings. B: a few big
#   ones spreading and crossing. C: big drops and small together.
#   python art_rainrings.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image

D = sys.argv[1]
N = 512
OUT = os.path.join(D, 'RainRings')
os.makedirs(OUT, exist_ok=True)
yy, xx = np.mgrid[0:N, 0:N] / (N / 128.0)


def save(rgb, a, name):
    im = Image.fromarray(np.dstack([np.clip(rgb, 0, 255), np.clip(a, 0, 255)]).astype('uint8'), 'RGBA').resize((128, 128), Image.LANCZOS)
    out = np.array(im).astype(float)
    y2, x2 = np.mgrid[0:128, 0:128]
    edge = np.minimum(np.minimum(x2, 127 - x2), np.minimum(y2, 127 - y2))
    out[:, :, 3] *= np.clip(edge / 6.0, 0, 1)
    Image.fromarray(out.astype('uint8'), 'RGBA').save(os.path.join(OUT, name + '.png'))


def make(name, seed, drops):
    rnd = random.Random(seed)
    lit = np.zeros((N, N))      # + brighter, - darker
    for (n, rlo, rhi) in drops:
        for _ in range(n):
            cx, cy = rnd.uniform(18, 110), rnd.uniform(18, 110)
            r = rnd.uniform(rlo, rhi)
            fade = max(0.25, 1.0 - (r - 3.0) / 34.0)           # older, wider rings are fainter
            w = 0.6 + r * 0.06
            d = np.hypot(xx - cx, yy - cy)
            ring = np.exp(-((d - r) / w) ** 2) - 0.75 * np.exp(-((d - r + 1.6 * w) / w) ** 2)
            if r > 8:
                ring += 0.45 * (np.exp(-((d - r * 0.62) / (w * 0.8)) ** 2) - 0.6 * np.exp(-((d - r * 0.62 + 1.3 * w) / (w * 0.8)) ** 2))
            if r < 4.5:
                ring += 0.5 * np.exp(-(d / 0.9) ** 2)     # the dimple, still fresh
            lit += ring * fade * np.clip((r + 4 - d) / 2.0, 0, 1)
    lit = np.clip(lit, -1.2, 1.4)
    pos, neg = np.clip(lit, 0, None), np.clip(-lit, 0, None)
    hi = np.array([250, 254, 255.0]); lo = np.array([60, 110, 150.0])
    wsum = pos + neg + 1e-6
    rgb = (hi[None, None, :] * pos[..., None] + lo[None, None, :] * neg[..., None]) / wsum[..., None]
    a = np.clip(pos * 230 + neg * 170, 0, 235)
    save(rgb, a, name)


make('RainRingsA', 91, [(26, 2.0, 7.0)])
make('RainRingsB', 92, [(5, 14.0, 26.0), (3, 6.0, 10.0)])
make('RainRingsC', 93, [(3, 12.0, 20.0), (12, 2.0, 6.0)])
print('ok')
