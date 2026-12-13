# Round 384 of the perfect cesspit, the brinicle field: anchor ice on the shingle. 128x128.
#   AnchorIce/AnchorIce{A,B,C}.png   in water colder than freezing, ice grows on the floor itself: rosettes of thin clear
#   platelets on the shingle's stones, building up until the ice is light enough to lift the stone off the floor and
#   float it away with whatever was living on it. A: stones each wearing a cup of platelets. B: a great lump of it
#   lifting a stone clear, an urchin caught in it. C: a crust over the stones with a sea star frozen in, half pulled up.
#   python art_anchorice.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
N = 128 * S
OUT = os.path.join(D, 'AnchorIce')
os.makedirs(OUT, exist_ok=True)
OL = (40, 46, 56, 255)
STONE = [(104, 98, 92, 255), (88, 84, 80, 255), (120, 112, 100, 255), (76, 74, 76, 255)]
PL, PL2, PLE = (214, 236, 250, 210), (176, 214, 240, 200), (250, 254, 255, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    out = np.array(im.resize((128, 128), Image.LANCZOS)).astype(float)
    yy, xx = np.mgrid[0:128, 0:128]
    edge = np.minimum(np.minimum(xx, 127 - xx), np.minimum(yy, 127 - yy))
    out[:, :, 3] *= np.clip(edge / 6.0, 0, 1)
    Image.fromarray(out.astype('uint8'), 'RGBA').save(os.path.join(OUT, name + '.png'))


def shadow(im, cx, cy, rx, ry, a=90):
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(sh).ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), fill=(20, 24, 30, a))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2.5 * S)))


def stone(im, cx, cy, r, rnd, col=None):
    shadow(im, cx + 1.5, cy + r * 0.5, r * 1.1, r * 0.6, 80)
    d = ImageDraw.Draw(im)
    col = col or rnd.choice(STONE)
    pts = []
    for i in range(24):
        a = 2 * math.pi * i / 24
        k = 1 + 0.12 * math.sin(2 * a + rnd.uniform(0, 1)) + rnd.uniform(-0.05, 0.05)
        pts.append((cx + r * k * math.cos(a), cy + r * 0.72 * k * math.sin(a)))
    d.polygon(sc(pts), fill=col, outline=OL)
    d.arc(sc([(cx - r * 0.7, cy - r * 0.6), (cx + r * 0.5, cy + r * 0.2)]), 190, 290, fill=tuple(min(255, v + 40) for v in col[:3]) + (255,), width=int(1.2 * S))


def platelet(lay, x, y, w, ang, rnd):
    # one thin clear plate of ice seen edge-on-ish: a long flat ellipse with a bright rim
    d = ImageDraw.Draw(lay)
    h = w * rnd.uniform(0.28, 0.42)
    pts = []
    for i in range(16):
        a = 2 * math.pi * i / 16
        px, py = w * math.cos(a), h * math.sin(a)
        c, s_ = math.cos(ang), math.sin(ang)
        pts.append((x + px * c - py * s_, y + px * s_ + py * c))
    d.polygon(sc(pts), fill=PL if rnd.random() < 0.6 else PL2, outline=(120, 170, 210, 230))
    d.line(sc(pts[2:7]), fill=PLE, width=int(0.7 * S))


def rosette(im, cx, cy, R, rnd, n=None):
    # a rosette of platelets standing out every way from a point, the ones behind first
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0))
    plates = []
    for k in range(n or int(10 + R * 1.2)):
        a = rnd.uniform(0, 2 * math.pi)
        rr = rnd.uniform(0.15, 0.85) * R
        x, y = cx + rr * math.cos(a), cy + rr * 0.7 * math.sin(a) - rnd.uniform(0, R * 0.5)
        plates.append((y, x, rnd.uniform(R * 0.25, R * 0.55), a + rnd.uniform(-0.6, 0.6)))
    plates.sort()
    for y, x, w, ang in plates: platelet(lay, x, y, w, ang, rnd)
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(sh).ellipse(sc([(cx - R, cy - R * 0.3), (cx + R, cy + R * 0.5)]), fill=(30, 50, 70, 60))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    im.alpha_composite(lay)
    # glints
    d = ImageDraw.Draw(im)
    for k in range(int(R * 0.6)):
        x, y = cx + rnd.uniform(-R, R) * 0.7, cy - rnd.uniform(0, R * 0.8)
        d.line(sc([(x - 1.4, y), (x + 1.4, y)]), fill=(255, 255, 255, 220), width=int(0.5 * S))
        d.line(sc([(x, y - 1.4), (x, y + 1.4)]), fill=(255, 255, 255, 220), width=int(0.5 * S))


def urchin(im, cx, cy, r, rnd):
    d = ImageDraw.Draw(im)
    for k in range(28):
        a = 2 * math.pi * k / 28 + rnd.uniform(-0.05, 0.05)
        L = r * rnd.uniform(1.5, 1.9)
        d.line(sc([(cx, cy), (cx + L * math.cos(a), cy + L * 0.8 * math.sin(a))]), fill=(120, 40, 70, 255), width=int(0.8 * S))
    d.ellipse(sc([(cx - r, cy - r * 0.85), (cx + r, cy + r * 0.85)]), fill=(150, 50, 86, 255), outline=OL)


def star(im, cx, cy, r, rnd):
    d = ImageDraw.Draw(im)
    pts = []
    for i in range(10):
        a = -math.pi / 2 + i * math.pi / 5 + 0.3
        rr = r if i % 2 == 0 else r * 0.42
        pts.append((cx + rr * math.cos(a), cy + rr * 0.85 * math.sin(a)))
    d.polygon(sc(pts), fill=(222, 120, 60, 255), outline=OL)
    for k in range(14):
        a = rnd.uniform(0, 2 * math.pi); rr = rnd.uniform(0, r * 0.5)
        d.ellipse(sc([(cx + rr * math.cos(a) - 0.7, cy + rr * math.sin(a) - 0.7), (cx + rr * math.cos(a) + 0.7, cy + rr * math.sin(a) + 0.7)]), fill=(250, 200, 160, 255))


def piece_a(rnd):
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    spots = [(40, 50, 11), (78, 42, 9), (66, 78, 13), (96, 76, 8), (30, 86, 8)]
    for x, y, r in spots: stone(im, x, y, r, rnd)
    for x, y, r in spots: rosette(im, x + rnd.uniform(-2, 2), y - r * 0.3, r * 0.9, rnd)
    for k in range(8):
        stone(im, rnd.uniform(18, 110), rnd.uniform(24, 108), rnd.uniform(2.5, 4.5), rnd)
    return im


def piece_b(rnd):
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    for k in range(9):
        stone(im, rnd.uniform(18, 110), rnd.uniform(70, 108), rnd.uniform(3, 7), rnd)
    # the great lump, the stone lifted clear in its foot: a shadow on the floor well below it
    shadow(im, 64, 96, 26, 8, 110)
    rosette(im, 64, 56, 30, rnd, 46)
    stone(im, 62, 72, 12, rnd, STONE[0])
    rosette(im, 62, 74, 14, rnd, 14)
    urchin(im, 76, 50, 5, rnd)
    rosette(im, 76, 50, 9, rnd, 9)
    return im


def piece_c(rnd):
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    for k in range(14):
        stone(im, rnd.uniform(18, 110), rnd.uniform(22, 108), rnd.uniform(4, 9), rnd)
    star(im, 58, 64, 14, rnd)
    for x, y, r in ((40, 52, 14), (64, 60, 16), (86, 70, 13), (54, 84, 11), (80, 42, 9)):
        rosette(im, x, y, r, rnd)
    return im


for name, f, seed in (('AnchorIceA', piece_a, 384), ('AnchorIceB', piece_b, 385), ('AnchorIceC', piece_c, 386)):
    save(f(random.Random(seed)), name)
print('ok')
