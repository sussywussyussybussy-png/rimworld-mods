# Round 378 of the perfect cesspit, the lava gardens: lava ropes. 128x128.
#   LavaRopes/LavaRopes{A,B,C}.png   where a flow's skin cooled while the lava under it still moved, the skin was
#   dragged into folds like coiled rope, every fold bowed the way the flow went; glassy black with a silver sheen on
#   each rope and a red glow still deep in the creases. A: one broad lobe of ropes. B: two lobes, one riding over the
#   other. C: a narrow tongue of ropes twisting round a bend.
#   python art_lavaropes.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OUT = os.path.join(D, 'LavaRopes')
os.makedirs(OUT, exist_ok=True)
SKIN, SKIN2 = (34, 32, 36, 255), (56, 54, 60, 255)
SHEEN = (150, 152, 166, 255)
CREASE = (12, 10, 12, 255)
GLOW = (255, 96, 40)
OL = (8, 8, 10, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    out = np.array(im.resize((128, 128), Image.LANCZOS)).astype(float)
    yy, xx = np.mgrid[0:128, 0:128]
    edge = np.minimum(np.minimum(xx, 127 - xx), np.minimum(yy, 127 - yy))
    out[:, :, 3] *= np.clip(edge / 6.0, 0, 1)
    Image.fromarray(out.astype('uint8'), 'RGBA').save(os.path.join(OUT, name + '.png'))


def lobe(im, cx, cy, ang, length, width, n, rnd, twist=0.0):
    """A lobe of ropes: the flow runs along ang; each rope is a fat arc across it, bowed forward, clipped to the lobe."""
    ux, uy = math.cos(ang), math.sin(ang)
    vx, vy = -uy, ux
    outline = []
    for k in range(48):
        t = k / 47 * 2 * math.pi
        x, y = math.cos(t), math.sin(t)
        along = x * length * 0.5 * (1.0 if x > 0 else 0.85)
        across = y * width * 0.5 * (1 - 0.25 * max(0, x)) * (1 + 0.06 * math.sin(5 * t))
        outline.append((cx + ux * along + vx * across, cy + uy * along + vy * across))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(x + 1.2, y + 1.6) for x, y in outline]), fill=(6, 6, 8, 120))
    layer = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ld = ImageDraw.Draw(layer)
    ld.polygon(sc(outline), fill=CREASE)
    gap = length * 0.95 / n
    ropes = []
    for k in range(n):
        f = (k + 0.5) / n
        along = -length * 0.5 + length * f * 0.95
        bow = length * 0.2 * (0.6 + f)
        w = width * 0.62
        arc = []
        for j in range(30):
            s2 = j / 29 * 2 - 1
            a2 = along + bow * (1 - s2 * s2) + twist * s2 * f * 6
            arc.append((cx + ux * a2 + vx * s2 * w, cy + uy * a2 + vy * s2 * w))
        ropes.append(arc)
    glow = Image.new('RGBA', im.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(glow)
    for arc in ropes:
        g.line(sc(arc), fill=GLOW + (220,), width=int(gap * 0.3 * S), joint="curve")
    layer.alpha_composite(glow.filter(ImageFilter.GaussianBlur(1.2 * S)))
    ld = ImageDraw.Draw(layer)
    for arc in ropes:
        fwd = [(x + ux * gap * 0.42, y + uy * gap * 0.42) for x, y in arc]
        ld.line(sc(fwd), fill=OL, width=int(gap * 0.92 * S), joint='curve')
        ld.line(sc(fwd), fill=SKIN, width=int(gap * 0.78 * S), joint='curve')
        top = [(x + ux * gap * 0.6, y + uy * gap * 0.6) for x, y in arc]
        ld.line(sc(top), fill=SKIN2, width=int(gap * 0.28 * S), joint='curve')
        sh = [(x + ux * gap * 0.68, y + uy * gap * 0.68) for x, y in arc[6:-6]]
        ld.line(sc(sh), fill=SHEEN, width=max(1, S // 2), joint='curve')
    mask = Image.new('L', im.size, 0)
    ImageDraw.Draw(mask).polygon(sc(outline), fill=255)
    a = np.array(layer).astype(float)
    a[:, :, 3] *= np.array(mask).astype(float) / 255.0
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    d = ImageDraw.Draw(im)
    d.line(sc(outline + [outline[0]]), fill=OL, width=int(1.4 * S), joint='curve')
    return outline


def make(name, seed, fn):
    rnd = random.Random(seed)
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    fn(im, rnd)
    save(im, name)


def A(im, rnd):
    lobe(im, 64, 64, math.radians(-30), 100, 62, 11, rnd)


def B(im, rnd):
    lobe(im, 56, 72, math.radians(10), 80, 60, 9, rnd)
    lobe(im, 74, 50, math.radians(40), 66, 50, 8, rnd, twist=0.4)


def C(im, rnd):
    lobe(im, 46, 76, math.radians(-60), 56, 34, 7, rnd, twist=0.6)
    lobe(im, 80, 52, math.radians(-10), 58, 34, 7, rnd, twist=-0.5)


make('LavaRopesA', 3781, A)
make('LavaRopesB', 3782, B)
make('LavaRopesC', 3783, C)
