# Round 382 of the perfect cesspit, the mirror floor: quicksilver beads. 128x128.
#   Quicksilver/Quicksilver{A,B,C}.png   the old mirrors were backed with tin and quicksilver, and so is this floor; where
#   the backing has sweated through a crack the quicksilver lies on the glass in beads and pools, each one a little round
#   mirror of its own with the dark water above in it. A: one pool and a scatter of beads round it. B: a string of beads
#   run along a crack in the glass, biggest at the low end. C: quicksilver welling up out of a star of cracks, a pool in
#   the middle and beads thrown out along every arm.
#   python art_quicksilver.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
N = 128 * S
OUT = os.path.join(D, 'Quicksilver')
os.makedirs(OUT, exist_ok=True)
OL = (46, 48, 58, 255)
CRACK = (120, 112, 96, 200)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    out = np.array(im.resize((128, 128), Image.LANCZOS)).astype(float)
    yy, xx = np.mgrid[0:128, 0:128]
    edge = np.minimum(np.minimum(xx, 127 - xx), np.minimum(yy, 127 - yy))
    out[:, :, 3] *= np.clip(edge / 6.0, 0, 1)
    Image.fromarray(out.astype('uint8'), 'RGBA').save(os.path.join(OUT, name + '.png'))


def blob_pts(cx, cy, r, rnd, lobes=0.18, n=48):
    ph = [rnd.uniform(0, 6.28) for _ in range(3)]
    pts = []
    for i in range(n):
        t = 2 * math.pi * i / n
        k = 1 + lobes * (0.5 * math.sin(2 * t + ph[0]) + 0.3 * math.sin(3 * t + ph[1]) + 0.2 * math.sin(5 * t + ph[2]))
        pts.append((cx + r * k * math.cos(t), cy + r * 0.82 * k * math.sin(t)))
    return pts


def bead(im, cx, cy, r, rnd, lobes=0.0):
    """A bead or pool of quicksilver: a soft shadow, a dark rim, the body shading from the grey of the water it shows
    down to the bright of the lamp it shows, a band of the dark water across it, and one hard white glint."""
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0))
    pts = blob_pts(cx + r * 0.18 + 0.6, cy + r * 0.25 + 0.6, r * 1.02, rnd, lobes)
    ImageDraw.Draw(sh).polygon(sc(pts), fill=(70, 62, 50, 90))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(max(1, r * 0.25) * S)))
    pts = blob_pts(cx, cy, r, rnd, lobes)
    mask = Image.new('L', im.size, 0)
    ImageDraw.Draw(mask).polygon(sc(pts), fill=255)
    x0, y0, x1, y1 = mask.getbbox()
    yy, xx = np.mgrid[y0:y1, x0:x1].astype(float)
    u = (xx / S - cx) / r; v = (yy / S - cy) / (r * 0.82)
    rr = np.clip(np.sqrt(u * u + v * v), 0, 1)
    # light from the upper left; the rim darker, the dome bright
    lit = np.clip(0.55 - 0.45 * (u * 0.6 + v * 0.8) + 0.25 * (1 - rr ** 2), 0, 1)
    band = np.exp(-((v + 0.15 * u - 0.28) / 0.16) ** 2)              # the dark water above, reflected across the lower middle
    base = 70 + 175 * lit
    col = np.stack([base - 6, base - 2, base + 6], axis=-1)
    col = col * (1 - 0.55 * band[..., None]) + np.array([30, 40, 62]) * 0.55 * band[..., None]
    col = col * (1 - 0.35 * rr[..., None] ** 6)
    layer = np.zeros((y1 - y0, x1 - x0, 4))
    layer[..., :3] = np.clip(col, 0, 255)
    layer[..., 3] = np.array(mask.crop((x0, y0, x1, y1)))
    im.alpha_composite(Image.fromarray(layer.astype('uint8'), 'RGBA'), (x0, y0))
    d = ImageDraw.Draw(im)
    d.line(sc(pts + [pts[0]]), fill=OL, width=max(1, int(min(1.2, r * 0.3) * S)), joint='curve')
    g = max(0.35, r * 0.22)
    gx, gy = cx - r * 0.38, cy - r * 0.34
    d.ellipse(sc([(gx - g, gy - g * 0.7), (gx + g, gy + g * 0.7)]), fill=(255, 255, 255, 255))
    if r > 3:
        g2 = g * 0.45
        d.ellipse(sc([(cx + r * 0.3 - g2, cy + r * 0.42 - g2), (cx + r * 0.3 + g2, cy + r * 0.42 + g2)]), fill=(210, 220, 235, 220))


def crack(im, pts, w=0.7):
    d = ImageDraw.Draw(im)
    d.line(sc(pts), fill=CRACK, width=max(1, int(w * S)), joint='curve')
    d.line(sc([(x + 0.5, y + 0.5) for x, y in pts]), fill=(250, 244, 226, 120), width=max(1, int(0.4 * S)))


def wander(x, y, a, n, step, rnd):
    pts = [(x, y)]
    for _ in range(n):
        a += rnd.uniform(-0.35, 0.35)
        x += math.cos(a) * step; y += math.sin(a) * step
        pts.append((x, y))
    return pts


def piece_a(rnd):
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    crack(im, wander(46, 70, -0.3, 6, 6, rnd))
    bead(im, 62, 62, 19, rnd, lobes=0.22)
    for _ in range(16):
        a = rnd.uniform(0, 6.28); dd = rnd.uniform(24, 44)
        bead(im, 62 + math.cos(a) * dd, 62 + math.sin(a) * dd * 0.85, rnd.uniform(1.2, 4.2), rnd, lobes=0.05)
    return im


def piece_b(rnd):
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    pts = wander(18, 34, 0.62, 16, 6.2, rnd)
    crack(im, pts, 0.9)
    for i, (x, y) in enumerate(pts[1:-1]):
        if rnd.random() < 0.25: continue
        r = 1.4 + 7.5 * (i / len(pts)) ** 1.6 * rnd.uniform(0.75, 1.1)
        bead(im, x + rnd.uniform(-1.5, 1.5), y + rnd.uniform(-1.5, 1.5), r, rnd, lobes=0.08)
    x, y = pts[-1]
    bead(im, x - 2, y - 2, 13, rnd, lobes=0.25)
    return im


def piece_c(rnd):
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    arms = []
    for k in range(7):
        a = k * 2 * math.pi / 7 + rnd.uniform(-0.25, 0.25)
        p = wander(64, 64, a, rnd.randint(5, 8), 6, rnd)
        crack(im, p, 0.8)
        arms.append(p)
    for p in arms:
        for j, (x, y) in enumerate(p[2:]):
            if rnd.random() < 0.45:
                bead(im, x, y, max(1.1, 4.2 - j * 0.6) * rnd.uniform(0.7, 1.1), rnd, lobes=0.05)
    bead(im, 64, 63, 15, rnd, lobes=0.3)
    return im


for name, f, seed in (('QuicksilverA', piece_a, 382), ('QuicksilverB', piece_b, 383), ('QuicksilverC', piece_c, 384)):
    save(f(random.Random(seed)), name)
print('ok')
