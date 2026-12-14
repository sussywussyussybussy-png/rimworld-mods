# Bar 340 (13 Dec): two items.
#   Cesspit/SpiculesItem.png        a bundle of the sponge cathedral's glass spicules, washed: long fine needles of
#                                   glass, faintly blue, tied round the middle with a twist of twine, a few loose
#   Cesspit/SpiculeGlassesItem.png  two little sake glasses melted from them at a smithy: clear, faintly blue-green,
#                                   the glass full of fine fibres running up it where the needles fused, rims bright
#   128x128 each.   python art_spiculeglass.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter
T = sys.argv[1]; S = 4; W = 128
def sc(pts): return [(x * S, y * S) for x, y in pts]
OL = (40, 60, 74, 255)


def spicules():
    rnd = random.Random(3401)
    im = Image.new('RGBA', (W * S, W * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(22, 70), (110, 92)]), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    lines = []
    for k in range(34):
        a = math.radians(-24 + rnd.gauss(0, 4)); L = rnd.uniform(36, 48); off = rnd.gauss(0, 4.5)
        cx, cy = 64 + rnd.gauss(0, 2), 64 + off
        lines.append(((cx - math.cos(a) * L, cy - math.sin(a) * L), (cx + math.cos(a) * L, cy + math.sin(a) * L)))
    for k in range(5):                                                       # a few loose ones
        a = math.radians(rnd.uniform(-60, 40)); L = rnd.uniform(20, 32); cx, cy = rnd.uniform(30, 98), rnd.uniform(82, 100)
        lines.append(((cx - math.cos(a) * L / 2, cy - math.sin(a) * L / 2), (cx + math.cos(a) * L / 2, cy + math.sin(a) * L / 2)))
    for p0, p1 in lines: d.line(sc([p0, p1]), fill=OL, width=int(1.6 * S))
    for p0, p1 in lines:
        d.line(sc([p0, p1]), fill=(196, 224, 236, 255), width=int(0.8 * S))
    for p0, p1 in lines[::3]:
        d.line(sc([p0, ((p0[0] * 2 + p1[0]) / 3, (p0[1] * 2 + p1[1]) / 3)]), fill=(250, 255, 255, 255), width=max(1, int(0.4 * S)))
    # the twine round the middle
    for k in range(5):
        x = 60 + k * 1.8
        d.line(sc([(x - 4, 50 + k * 0.6), (x + 6, 80 + k * 0.6)]), fill=(70, 50, 30, 255), width=int(2.2 * S))
        d.line(sc([(x - 4, 50 + k * 0.6), (x + 6, 80 + k * 0.6)]), fill=(176, 140, 90, 255), width=int(1.3 * S))
    d.line(sc([(70, 80), (76, 92), (72, 100)]), fill=(176, 140, 90, 255), width=int(1.2 * S))
    return im.resize((W, W), Image.LANCZOS)


def glass(im, x, y, w, h, rnd):
    d = ImageDraw.Draw(im)
    top, bot = w, w * 0.78
    body = [(x - top / 2, y - h), (x + top / 2, y - h), (x + bot / 2, y), (x - bot / 2, y)]
    d.polygon(sc(body), fill=(170, 220, 226, 150), outline=OL)
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0)); ld = ImageDraw.Draw(lay)
    for k in range(14):                                                      # the fused fibres running up it
        t = rnd.uniform(0.08, 0.92)
        xb, xt = x - bot / 2 + bot * t, x - top / 2 + top * t
        ld.line(sc([(xb, y - 1), (xt + rnd.uniform(-1, 1), y - h + 1)]), fill=(236, 252, 255, 120), width=max(1, int(0.4 * S)))
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).polygon(sc(body), fill=255)
    lay.putalpha(Image.composite(lay.getchannel('A'), Image.new('L', im.size, 0), m))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    d.line(sc([(x - top / 2 + 2, y - h + 3), (x - bot / 2 + 2, y - 3)]), fill=(255, 255, 255, 200), width=int(1.2 * S))
    d.ellipse(sc([(x - top / 2, y - h - 2.4), (x + top / 2, y - h + 2.4)]), fill=(210, 240, 244, 200), outline=OL)
    d.ellipse(sc([(x - top / 2 + 2, y - h - 1.2), (x + top / 2 - 2, y - h + 1.2)]), fill=(150, 200, 208, 160))
    d.ellipse(sc([(x - bot / 2, y - 2), (x + bot / 2, y + 2)]), fill=(150, 210, 216, 200), outline=OL)


def glasses():
    rnd = random.Random(3402)
    im = Image.new('RGBA', (W * S, W * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(24, 84), (106, 102)]), fill=(0, 0, 0, 90))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2.5 * S)))
    glass(im, 48, 92, 30, 40, rnd)
    glass(im, 80, 98, 30, 40, rnd)
    return im.resize((W, W), Image.LANCZOS)


spicules().save(os.path.join(T, 'Cesspit', 'SpiculesItem.png'))
glasses().save(os.path.join(T, 'Cesspit', 'SpiculeGlassesItem.png'))
print('ok')
