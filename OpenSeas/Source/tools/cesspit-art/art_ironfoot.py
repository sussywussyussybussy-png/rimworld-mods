# The Ironfoot, the brine vents' leviathan (Design/PitLeviathans.md): a scaly-foot snail as big as a house, its foot
# plated in overlapping scales of iron, its shell a black coil crusted with rust and smoking in the hot water.
#   FishAnimal/Fish_Pit_Ironfoot_{east,north,south}.png   224x224, side view facing east, top view head north/south
#   Cesspit/Fish/Fish_Pit_Ironfoot.png                     128x128, the item's picture (the side view, small)
#   Cesspit/PitIronfootOperculum.png                       128x128, the door of its shell, on its edge in an iron cradle
#   python art_ironfoot.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
W = 224
OL = (14, 12, 14, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (W * S, W * S), (0, 0, 0, 0))


def outlined(im, w=1.8):
    a = im.split()[3].point(lambda v: 255 if v > 40 else 0)
    k = int(w * S) * 2 + 1
    out = Image.new('RGBA', im.size, OL)
    out.putalpha(a.filter(ImageFilter.MaxFilter(k)))
    out.alpha_composite(im)
    return out


def fit(im, pad=5):
    x0, y0, x1, y1 = im.getbbox()
    side = max(x1 - x0, y1 - y0) + pad * 2 * S
    out = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    out.alpha_composite(im.crop((x0, y0, x1, y1)), ((side - (x1 - x0)) // 2, (side - (y1 - y0)) // 2))
    return out.resize((W * S, W * S), Image.LANCZOS)


def within(im, layer):
    # keep a layer inside what is already drawn
    a = ImageChops.multiply(layer.split()[3], im.split()[3])
    layer.putalpha(a)
    im.alpha_composite(layer)


SHELL, SHELL2, SHELL3 = (40, 38, 44, 255), (62, 58, 66, 255), (24, 22, 26, 255)
RUST = (150, 82, 46, 255)
SC1, SC2, SCH = (78, 76, 82, 255), (54, 52, 58, 255), (170, 160, 140, 255)
FLESH, FLESH2 = (150, 60, 52, 255), (112, 40, 38, 255)


def scale_row(d, pts, r, rnd, hang=1.0):
    # overlapping iron scales along a line of points, pointed and hanging down like shingles, back to front
    for i, (x, y) in enumerate(pts):
        rr = r * rnd.uniform(0.9, 1.1)
        poly = [(x - rr, y - rr * 0.7), (x + rr, y - rr * 0.7), (x + rr * 0.95, y + rr * 0.25), (x + rr * 0.4, y + rr * hang * 0.95), (x, y + rr * hang * 1.2), (x - rr * 0.4, y + rr * hang * 0.95), (x - rr * 0.95, y + rr * 0.25)]
        d.polygon(sc(poly), fill=SC1 if i % 3 else SC2, outline=OL)
        d.line(sc([(x - rr * 0.8, y - rr * 0.45), (x + rr * 0.6, y - rr * 0.45)]), fill=SCH, width=int(0.9 * S))
        d.line(sc([(x + rr * 0.9, y + rr * 0.2), (x + rr * 0.35, y + rr * hang * 0.9)]), fill=(40, 38, 42, 255), width=int(0.8 * S))
        if rnd.random() < 0.2: d.ellipse(sc([(x - 1.5, y + 1), (x + 1.8, y + 3.4)]), fill=RUST)


def rust(im, cx, cy, R, rnd, n, flat=1.0):
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0)); ld = ImageDraw.Draw(lay)
    for k in range(n):
        a = rnd.uniform(0, 2 * math.pi); rr = rnd.uniform(0.4, 0.97) * R
        x = cx + rr * math.cos(a); y = cy + rr * math.sin(a) * flat
        for j in range(rnd.randint(4, 8)):
            xx = x + rnd.uniform(-6, 6); yy = y + rnd.uniform(-3, 3)
            s_ = rnd.uniform(1.0, 3.2)
            ld.ellipse(sc([(xx - s_, yy - s_ * 0.6), (xx + s_, yy + s_ * 0.6)]), fill=RUST[:3] + (150,))
    lay = lay.filter(ImageFilter.GaussianBlur(0.6 * S))
    within(im, lay)


def spiral(d, cx, cy, R, turns, col, w, flat=1.0):
    pts = []
    n = 200
    for i in range(n):
        t = i / (n - 1)
        a = t * turns * 2 * math.pi
        r = R * (1 - t) ** 1.25
        pts.append((cx + r * math.cos(a), cy + r * math.sin(a) * flat))
    d.line(sc(pts), fill=col, width=int(w * S), joint='curve')


def smoke(im, pts, rnd):
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ld = ImageDraw.Draw(lay)
    for (x, y) in pts:
        for k in range(5):
            r = 4 + k * 2.2
            yy = y - k * 7; xx = x + math.sin(k * 1.3 + x) * 3
            ld.ellipse(sc([(xx - r, yy - r * 0.8), (xx + r, yy + r * 0.8)]), fill=(220, 220, 226, int(120 - k * 20)))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(1.5 * S)))


def side():
    im = new(); d = ImageDraw.Draw(im)
    rnd = random.Random(404)
    # the foot: a long slab, flesh under the scales
    d.polygon(sc([(14, 190), (24, 140), (196, 136), (214, 160), (206, 192), (20, 196)]), fill=FLESH2)
    for row, (y, r) in enumerate(((146, 8.5), (160, 8.0), (174, 7.5), (186, 6.5))):
        pts = [(26 + i * 13 + (row % 2) * 6.5, y + 1.5 * math.sin(i * 0.7)) for i in range(16) if 26 + i * 13 + (row % 2) * 6.5 < 204]
        scale_row(d, pts, r, rnd, 1.1)
    # the head: a fleshy snout, two tentacles, an eye at their base
    d.polygon(sc([(188, 138), (216, 124), (226, 144), (220, 168), (194, 170)]), fill=FLESH, outline=OL)
    d.line(sc([(200, 158), (222, 154)]), fill=FLESH2, width=int(1.6 * S))
    for (x0, y0, x1, y1, x2, y2) in ((202, 132, 212, 106, 204, 80), (210, 132, 224, 112, 222, 88)):
        d.line(sc([(x0, y0), (x1, y1), (x2, y2)]), fill=OL, width=int(8 * S), joint='curve')
        d.line(sc([(x0, y0), (x1, y1), (x2, y2)]), fill=FLESH, width=int(5.5 * S), joint='curve')
    d.ellipse(sc([(203, 130), (211, 138)]), fill=(20, 16, 16, 255))
    d.ellipse(sc([(204, 131), (207, 134)]), fill=(230, 210, 190, 255))
    # the shell: a great black coil sitting back on the foot, ridged
    cx, cy, R = 96, 86, 64
    d.ellipse(sc([(cx - R, cy - R), (cx + R, cy + R * 0.95)]), fill=SHELL)
    for k in range(9):
        rr = R * (0.95 - k * 0.1)
        d.arc(sc([(cx - rr, cy - rr), (cx + rr, cy + rr * 0.95)]), 160, 380, fill=SHELL2, width=int(1.4 * S))
    spiral(d, cx + 6, cy - 4, R * 0.92, 3.2, SHELL3, 3.6)
    spiral(d, cx + 6.6, cy - 4.6, R * 0.92, 3.2, SHELL2, 1.2)
    # the aperture over the foot, the operculum's edge showing
    d.ellipse(sc([(cx + 28, cy + 30), (cx + 70, cy + 58)]), fill=SHELL3)
    d.ellipse(sc([(cx + 32, cy + 34), (cx + 66, cy + 56)]), fill=(92, 70, 52, 255))
    rust(im, cx, cy, R, rnd, 9)
    smoke(im, [(cx - 20, cy - R + 20), (cx + 18, cy - R + 24), (cx - 44, cy - R + 40)], rnd)
    return outlined(im, 1.8)


def top():
    im = new(); d = ImageDraw.Draw(im)
    rnd = random.Random(405)
    cx = 112
    # the foot, an oval longer than the shell, scales round its rim, pointing outwards
    d.ellipse(sc([(cx - 58, 34), (cx + 58, 214)]), fill=FLESH2)
    rim = []
    for i in range(30):
        a = 2 * math.pi * i / 30
        rim.append((cx + 52 * math.sin(a), 124 - 84 * math.cos(a)))
    rim.sort(key=lambda p: p[1])
    scale_row(d, rim, 9.0, rnd, 1.0)
    # head and tentacles at the top
    d.ellipse(sc([(cx - 22, 14), (cx + 22, 48)]), fill=FLESH, outline=OL)
    for sgn in (-1, 1):
        d.line(sc([(cx + sgn * 8, 22), (cx + sgn * 20, 8), (cx + sgn * 34, 2)]), fill=OL, width=int(8 * S), joint='curve')
        d.line(sc([(cx + sgn * 8, 22), (cx + sgn * 20, 8), (cx + sgn * 34, 2)]), fill=FLESH, width=int(5.5 * S), joint='curve')
        d.ellipse(sc([(cx + sgn * 10 - 3, 25), (cx + sgn * 10 + 3, 31)]), fill=(20, 16, 16, 255))
    # the shell from above: a round coil
    R = 62
    d.ellipse(sc([(cx - R, 130 - R), (cx + R, 130 + R)]), fill=SHELL)
    for k in range(8):
        rr = R * (0.95 - k * 0.11)
        d.ellipse(sc([(cx - rr, 130 - rr), (cx + rr, 130 + rr)]), outline=SHELL2, width=int(1.2 * S))
    spiral(d, cx, 130, R * 0.95, 3.4, SHELL3, 4.0)
    spiral(d, cx + 0.6, 129.4, R * 0.95, 3.4, SHELL2, 1.4)
    rust(im, cx, 130, R, rnd, 8)
    smoke(im, [(cx - 14, 112), (cx + 20, 128)], rnd)
    return outlined(im, 1.8)


def trophy():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(406)
    # an iron cradle
    d.polygon(sc([(26, 112), (102, 112), (108, 122), (20, 122)]), fill=OL)
    d.polygon(sc([(28, 114), (100, 114), (105, 120), (23, 120)]), fill=(84, 86, 92, 255))
    for x in (36, 92):
        d.line(sc([(x, 114), (x + (64 - x) * 0.25, 92)]), fill=OL, width=int(4 * S))
        d.line(sc([(x, 114), (x + (64 - x) * 0.25, 92)]), fill=(110, 112, 118, 255), width=int(2.4 * S))
    # the disc of horn on its edge, rings like a tree's, studded with iron scales
    cx, cy, R = 64, 60, 46
    d.ellipse(sc([(cx - R - 1.5, cy - R - 1.5), (cx + R + 1.5, cy + R + 1.5)]), fill=OL)
    d.ellipse(sc([(cx - R, cy - R), (cx + R, cy + R)]), fill=(96, 66, 40, 255))
    for k in range(1, 9):
        rr = R * (1 - k * 0.11)
        off = k * 0.9
        d.ellipse(sc([(cx - rr + off, cy - rr + off * 0.6), (cx + rr + off, cy + rr + off * 0.6)]), outline=(70, 46, 28, 255), width=int(1.0 * S))
    d.ellipse(sc([(cx + 6, cy + 4), (cx + 14, cy + 12)]), fill=(60, 40, 24, 255))
    for k in range(22):
        a = rnd.uniform(0, 2 * math.pi); rr = rnd.uniform(0.35, 0.92) * R
        x = cx + rr * math.cos(a); y = cy + rr * math.sin(a)
        s_ = rnd.uniform(2.2, 3.6)
        d.ellipse(sc([(x - s_, y - s_ * 0.8), (x + s_, y + s_ * 0.8)]), fill=OL)
        d.ellipse(sc([(x - s_ + 0.6, y - s_ * 0.8 + 0.6), (x + s_ - 0.6, y + s_ * 0.8 - 0.6)]), fill=SC1)
        d.arc(sc([(x - s_ + 1, y - s_ * 0.8 + 1), (x + s_ - 1, y + s_ * 0.8 - 1)]), 200, 330, fill=SCH, width=int(0.6 * S))
    # a sheen across the horn
    d.arc(sc([(cx - R + 6, cy - R + 6), (cx + R - 6, cy + R - 6)]), 200, 250, fill=(176, 140, 100, 200), width=int(2 * S))
    return im


def save(im, path, size):
    im.resize((size, size), Image.LANCZOS).save(path)


e = fit(side())
n = fit(top())
save(e, os.path.join(T, 'FishAnimal', 'Fish_Pit_Ironfoot_east.png'), 224)
save(n, os.path.join(T, 'FishAnimal', 'Fish_Pit_Ironfoot_north.png'), 224)
save(n.transpose(Image.FLIP_TOP_BOTTOM), os.path.join(T, 'FishAnimal', 'Fish_Pit_Ironfoot_south.png'), 224)
save(e, os.path.join(T, 'Cesspit', 'Fish', 'Fish_Pit_Ironfoot.png'), 128)
save(trophy(), os.path.join(T, 'Cesspit', 'PitIronfootOperculum.png'), 128)
print('ok')
