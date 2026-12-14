# Round 381 of the perfect cesspit, the pearl beds: sand collars. 128x128.
#   SandCollars/SandCollars{A,B,C}.png   a moon snail lays its eggs in a collar of sand glued with its own jelly: a
#   ribbon of sand curled round into a ring like the collar off a shirt, one end overlapping the other, thin as card
#   and a hand high, speckled with its eggs and stiff enough to stand on its edge. A: one big collar standing whole.
#   B: two, one tipped over and half buried. C: a broken collar, and the snail that laid it beside it, its round pale
#   shell ploughing a furrow off through the sand.
#   python art_sandcollars.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
N = 128 * S
OUT = os.path.join(D, 'SandCollars')
os.makedirs(OUT, exist_ok=True)
OL = (92, 74, 54, 255)
SAND, SAND2, SAND3 = (214, 196, 160, 255), (190, 170, 132, 255), (236, 224, 196, 255)
SHELL, SHELL2 = (238, 226, 214, 255), (196, 170, 150, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    out = np.array(im.resize((128, 128), Image.LANCZOS)).astype(float)
    yy, xx = np.mgrid[0:128, 0:128]
    edge = np.minimum(np.minimum(xx, 127 - xx), np.minimum(yy, 127 - yy))
    out[:, :, 3] *= np.clip(edge / 6.0, 0, 1)
    Image.fromarray(out.astype('uint8'), 'RGBA').save(os.path.join(OUT, name + '.png'))


def shadow(im, cx, cy, rx, ry, a=80):
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(sh).ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), fill=(70, 56, 40, a))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))


def grain(im, poly_mask, rnd, n, cols):
    d = ImageDraw.Draw(im)
    x0, y0, x1, y1 = poly_mask.getbbox()
    for k in range(n):
        x, y = rnd.uniform(x0, x1) / S, rnd.uniform(y0, y1) / S
        if poly_mask.getpixel((int(x * S), int(y * S))) < 128: continue
        r = rnd.uniform(0.35, 0.8)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=cols[k % len(cols)])


def collar(im, cx, cy, rx, ry, h, rnd, tilt=0.0, gap=40.0, buried=0.0):
    """A collar standing on its edge, seen from above and a little in front: the ring of its top rim, the outside face
    showing below the rim at the front, the inside face showing at the back; the ends overlap at the gap."""
    shadow(im, cx + 3, cy + h * 0.6 + 2, rx + 4, ry + 3)
    face = Image.new('L', im.size, 0)
    fd = ImageDraw.Draw(face)
    a0 = math.radians(gap)
    top, bot = [], []
    for i in range(90):
        t = a0 + (2 * math.pi - a0 * 0.5) * i / 89          # most of the way round, a little more than a circle's worth less the gap
        x = cx + rx * math.cos(t + tilt)
        y = cy + ry * math.sin(t + tilt)
        hh = h * (1 - buried * max(0.0, math.sin(t + tilt)))
        top.append((x, y - hh)); bot.append((x, y))
    # the back half (inside face) first, then the front half (outside face)
    d = ImageDraw.Draw(im)
    for half in (0, 1):
        for i in range(len(top) - 1):
            mid_t = a0 + (2 * math.pi - a0 * 0.5) * (i + 0.5) / 89 + tilt
            front = math.sin(mid_t) > 0
            if front != (half == 1): continue
            q = [top[i], top[i + 1], bot[i + 1], bot[i]]
            shade = 0.5 + 0.5 * math.cos(mid_t - 0.8)
            c = tuple(int(SAND2[j] + (SAND3[j] - SAND2[j]) * shade) for j in range(3)) + (255,)
            if not front: c = tuple(int(v * 0.86) for v in c[:3]) + (255,)
            d.polygon(sc(q), fill=c)
            fd.polygon(sc(q), fill=255)
        if half == 0:
            pass
    # the rim, a thin lip along the top, and an outline
    d.line(sc(top), fill=OL, width=int(1.4 * S), joint='curve')
    d.line(sc([(x, y + 0.6) for x, y in top]), fill=SAND3, width=int(0.8 * S), joint='curve')
    for i in range(len(bot) - 1):
        if math.sin(a0 + (2 * math.pi - a0 * 0.5) * (i + 0.5) / 89 + tilt) > 0:
            d.line(sc([bot[i], bot[i + 1]]), fill=OL, width=int(1.2 * S))
    d.line(sc([top[0], bot[0]]), fill=OL, width=int(1.2 * S))
    d.line(sc([top[-1], bot[-1]]), fill=OL, width=int(1.2 * S))
    # grain and the eggs, little pale dots in rows
    grain(im, face, rnd, 500, [SAND2, (204, 186, 150, 255), (176, 156, 118, 255)])
    d = ImageDraw.Draw(im)
    for i in range(3, len(top) - 3, 3):
        for k in range(2):
            f = 0.3 + 0.35 * k
            x = top[i][0] + (bot[i][0] - top[i][0]) * f
            y = top[i][1] + (bot[i][1] - top[i][1]) * f
            d.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=(246, 238, 214, 200))


def snail(im, cx, cy, r, rnd):
    shadow(im, cx + 2, cy + 3, r + 2, r * 0.7)
    d = ImageDraw.Draw(im)
    # the foot spread round it like a skirt, pale and shiny
    d.ellipse(sc([(cx - r * 1.5, cy - r * 0.9), (cx + r * 1.5, cy + r * 1.1)]), fill=OL)
    d.ellipse(sc([(cx - r * 1.4, cy - r * 0.8), (cx + r * 1.4, cy + r * 1.0)]), fill=(226, 196, 178, 255))
    d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=OL)
    d.ellipse(sc([(cx - r + 1.2, cy - r + 1.2), (cx + r - 1.2, cy + r - 1.2)]), fill=SHELL)
    pts = []
    for i in range(60):
        t = i / 59 * 3.2 * math.pi
        rr = (r - 2) * (1 - i / 66)
        pts.append((cx + rr * math.cos(t) * 0.9, cy + rr * math.sin(t) * 0.9))
    d.line(sc(pts), fill=SHELL2, width=int(1.1 * S), joint='curve')
    d.ellipse(sc([(cx - 1.4, cy - 1.4), (cx + 1.4, cy + 1.4)]), fill=(150, 110, 90, 255))


def furrow(im, pts):
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ld = ImageDraw.Draw(lay)
    ld.line(sc(pts), fill=(170, 146, 108, 90), width=int(8 * S), joint='curve')
    ld.line(sc(pts), fill=(236, 224, 196, 90), width=int(3 * S), joint='curve')
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(2.4 * S)))


def A():
    rnd = random.Random(3811)
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    collar(im, 64, 72, 36, 22, 13, rnd, tilt=0.3, gap=34)
    return im


def B():
    rnd = random.Random(3812)
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    collar(im, 46, 54, 24, 14, 10, rnd, tilt=1.2, gap=40, buried=0.7)
    collar(im, 78, 84, 28, 17, 11, rnd, tilt=-0.5, gap=30)
    return im


def C():
    rnd = random.Random(3813)
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    furrow(im, [(72, 60), (88, 52), (104, 46), (118, 30)])
    collar(im, 44, 74, 28, 17, 10, rnd, tilt=2.2, gap=120, buried=0.4)
    snail(im, 76, 58, 11, rnd)
    return im


save(A(), 'SandCollarsA')
save(B(), 'SandCollarsB')
save(C(), 'SandCollarsC')
