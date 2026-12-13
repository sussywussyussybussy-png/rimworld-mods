# Round 228 of the perfect cesspit: ice hummocks on the aurora shelf, three ways (Graphic_Random). 128x128, 1x1.
#   IceHummock/IceHummockA.png  a heap of broken ice blocks pushed up together, edges catching green.
#   IceHummock/IceHummockB.png  one big slab tipped up on its edge, two small chunks at its foot.
#   IceHummock/IceHummockC.png  a low rounded hummock with a crust of rime and an old crack.
#   python art_icehummock.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'IceHummock')
S = 4
OL = (22, 34, 44, 255)
I1, I2, I3, I4 = (206, 232, 242, 255), (160, 204, 224, 255), (120, 170, 196, 255), (244, 252, 255, 255)
GREEN = (150, 250, 190, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def block(d, cx, cy, w, h, tilt, top=I1, side=I3):
    # a block seen from a little above: its top face and its front face
    c, s = math.cos(tilt), math.sin(tilt)
    def p(x, y): return (cx + x * c - y * s, cy + x * s + y * c)
    front = [p(-w / 2, 0), p(w / 2, 0), p(w / 2, h * 0.45), p(-w / 2, h * 0.45)]
    topf = [p(-w / 2, -h * 0.55), p(w / 2, -h * 0.55), p(w / 2, 0), p(-w / 2, 0)]
    d.polygon(sc(front), fill=side, outline=OL, width=int(1.8 * S))
    d.polygon(sc(topf), fill=top, outline=OL, width=int(1.8 * S))
    d.line(sc([p(-w / 2 + 2, -h * 0.5), p(w / 2 - 6, -h * 0.5)]), fill=I4, width=int(1.4 * S))
    d.line(sc([p(-w / 2 + 1, -1), p(w / 2 - 1, -1)]), fill=GREEN, width=int(1 * S))


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    for (x, y, w, h, t) in ((40, 88, 30, 20, 0.1), (86, 90, 30, 18, -0.15), (62, 80, 34, 22, 0.05),
                            (46, 64, 26, 18, -0.25), (80, 64, 28, 20, 0.3), (64, 50, 24, 18, -0.05)):
        block(d, x, y, w, h, t)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    # a thick floe-slab shoved up on edge, its top broken jagged, layers showing in it
    d.polygon(sc([(96, 100), (104, 66), (108, 44), (102, 40), (98, 62), (90, 100)]), fill=I3, outline=OL, width=int(1.8 * S))
    face = [(28, 98), (58, 102), (92, 100), (98, 62), (102, 40), (88, 34), (78, 40), (66, 24), (54, 32), (40, 28), (34, 56)]
    d.polygon(sc(face), fill=I2, outline=OL, width=int(2.2 * S))
    d.polygon(sc([(40, 28), (54, 32), (66, 24), (78, 40), (88, 34), (102, 40), (100, 48), (88, 42), (78, 48), (66, 32), (54, 40), (40, 36)]), fill=I4)
    for y in (58, 74, 88):   # layers
        d.line(sc([(32, y + 2), (60, y + 4), (95, y)]), fill=I1, width=int(1.8 * S))
        d.line(sc([(32, y + 4), (60, y + 6), (95, y + 2)]), fill=I3, width=int(1 * S))
    d.line(sc([(40, 30), (54, 34), (66, 26), (78, 42), (88, 36), (100, 42)]), fill=GREEN, width=int(1 * S))
    block(d, 22, 106, 18, 12, 0.2)
    block(d, 110, 106, 14, 10, -0.3)
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(5)
    pts = [(64 + math.cos(2 * math.pi * i / 20) * 46 * (1 + rnd.uniform(-0.06, 0.06)),
            76 + math.sin(2 * math.pi * i / 20) * 28 * (1 + rnd.uniform(-0.06, 0.06))) for i in range(20)]
    d.polygon(sc(pts), fill=I3, outline=OL, width=int(2.2 * S))
    d.ellipse(sc([(22, 50), (106, 96)]), fill=I2)
    d.ellipse(sc([(32, 52), (90, 84)]), fill=I1)
    d.ellipse(sc([(40, 56), (70, 72)]), fill=I4)
    for _ in range(26):   # rime
        x, y = rnd.uniform(30, 98), rnd.uniform(52, 90)
        k = rnd.uniform(1, 2.2)
        d.ellipse(sc([(x - k, y - k), (x + k, y + k)]), fill=(255, 255, 255, 255))
    d.line(sc([(30, 80), (46, 74), (58, 82), (74, 74), (92, 80)]), fill=OL, width=int(1.8 * S))
    d.line(sc([(31, 81), (46, 75.5), (58, 83.5), (74, 75.5), (91, 81.5)]), fill=GREEN, width=int(0.8 * S))
    return im


save(a(), 'IceHummockA')
save(b(), 'IceHummockB')
save(c(), 'IceHummockC')
print('ok')
