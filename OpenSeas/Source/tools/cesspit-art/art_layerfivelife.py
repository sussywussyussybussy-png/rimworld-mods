# Layer five's new life (PitLayerFiveLife.cs): four creatures, one for each of the fifth layer's seasons.
#   Fish_Pit_Daggertooth     a long slim silver fish with no scales, a little fin far back, and long jaws with one
#                            great fang standing up in the lower one
#   Fish_Pit_Atolla          a deep red crown jelly, a dome in a grooved ring, a skirt of lappets, short tentacles and
#                            one long trailing one, and its alarm: a pinwheel of blue light running round the rim
#   Fish_Pit_Coffinfish      a sea toad: a round boxy body, pink and orange with yellow-green spots, puffed up with
#                            water, an upturned mouth and a lure on its snout, walking on its arm-like fins
#   Fish_Pit_Pyrosome        a giant fire-body: a long hollow tube of jelly, pink and see-through, studded all over with the
#                            little animals it is made of, each with a point of blue-green light, open at one end
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_layerfivelife.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
W = 224
OL = (10, 12, 14, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (W * S, W * S), (0, 0, 0, 0))


def outlined(im, w=1.8):
    # a thick dark outline round everything drawn, under it
    a = im.split()[3].point(lambda v: 255 if v > 40 else 0)
    k = int(w * S) * 2 + 1
    grown = a.filter(ImageFilter.MaxFilter(k if k % 2 else k + 1))
    out = Image.new('RGBA', im.size, OL)
    out.putalpha(grown)
    out.alpha_composite(im)
    return out


def fit(im, pad=6):
    bb = im.getbbox()
    x0, y0, x1, y1 = bb
    side = max(x1 - x0, y1 - y0) + pad * 2 * S
    out = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    out.alpha_composite(im.crop(bb), ((side - (x1 - x0)) // 2, (side - (y1 - y0)) // 2))
    return out.resize((W * S, W * S), Image.LANCZOS)


def save_all(name, east, north, flip=False):
    # east must face right (head to the right); flip=True for a side view drawn head to the left
    e, n = fit(east), fit(north)
    if flip: e = e.transpose(Image.FLIP_LEFT_RIGHT)
    e.resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_east.png'))
    n.resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_north.png'))
    n.transpose(Image.FLIP_TOP_BOTTOM).resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_south.png'))
    e.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cesspit', 'Fish', name + '.png'))


def shade(im, mask, col, blur):
    # a soft tone laid over the drawing, kept inside it
    g = Image.new('RGBA', im.size, col[:3] + (0,))
    m = mask.filter(ImageFilter.GaussianBlur(blur * S))
    m = ImageChops.multiply(m, im.split()[3])
    g.putalpha(m.point(lambda v: int(v * col[3] / 255)))
    im.alpha_composite(g)


def eye(d, x, y, r, iris=(40, 30, 20, 255)):
    d.ellipse(sc([(x - r - 0.8, y - r - 0.8), (x + r + 0.8, y + r + 0.8)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(236, 226, 170, 255))
    d.ellipse(sc([(x - r * 0.62, y - r * 0.62), (x + r * 0.62, y + r * 0.62)]), fill=iris)
    d.ellipse(sc([(x - r * 0.55, y - r * 0.75), (x - r * 0.1, y - r * 0.3)]), fill=(255, 255, 255, 230))

def seg_body(d, spine, widths, fills, outline_w=0.9, bands=None):
    """A shrimp's abdomen as a tube along a spine of points (tail first), its width given at each point, with a line
    across at every joint and the plates shaded alternately."""
    top, bot = [], []
    for i in range(len(spine)):
        x0, y0 = spine[max(0, i - 1)]; x1, y1 = spine[min(len(spine) - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0)
        nx, ny = -math.sin(a), math.cos(a)
        w = widths[i] / 2.0
        top.append((spine[i][0] - nx * w, spine[i][1] - ny * w)); bot.append((spine[i][0] + nx * w, spine[i][1] + ny * w))
    for i in range(len(spine) - 1):
        d.polygon(sc([top[i], top[i + 1], bot[i + 1], bot[i]]), fill=fills[i % len(fills)])
    d.line(sc(top), fill=OL, width=int(outline_w * S), joint='curve')
    d.line(sc(bot), fill=OL, width=int(outline_w * S), joint='curve')
    d.line(sc([top[0], bot[0]]), fill=OL, width=int(outline_w * S))
    for i in range(1, len(spine) - 1):
        d.line(sc([top[i], bot[i]]), fill=(0, 0, 0, 90), width=int(0.8 * S))
    return top, bot


def feeler(d, pts, col, w=1.2):
    d.line(sc(pts), fill=OL, width=int((w + 1.0) * S), joint='curve')
    d.line(sc(pts), fill=col, width=int(w * S), joint='curve')


def curve(p0, p1, p2, n=24):
    out = []
    for i in range(n + 1):
        t = i / n
        out.append(((1 - t) ** 2 * p0[0] + 2 * (1 - t) * t * p1[0] + t * t * p2[0], (1 - t) ** 2 * p0[1] + 2 * (1 - t) * t * p1[1] + t * t * p2[1]))
    return out


def blob(cx, cy, rx, ry, n=90, wob=None):
    pts = []
    for i in range(n):
        a = 2 * math.pi * i / n
        k = 1.0 if wob is None else wob(a)
        pts.append((cx + rx * math.cos(a) * k, cy + ry * math.sin(a) * k))
    return pts


def mask_of(pts):
    m = Image.new('L', (W * S, W * S), 0)
    ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    return m


def smooth(ps, n=6):
    out = []
    for i in range(len(ps) - 1):
        out += curve(ps[i], ((ps[i][0] + ps[i + 1][0]) / 2, (ps[i][1] + ps[i + 1][1]) / 2), ps[i + 1], n)
    return out


def tube(spine, widths):
    # the outline of a body along a spine of points, its width given at each
    top, bot = [], []
    for i in range(len(spine)):
        x0, y0 = spine[max(0, i - 1)]; x1, y1 = spine[min(len(spine) - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        top.append((spine[i][0] - nx * widths[i] / 2, spine[i][1] - ny * widths[i] / 2))
        bot.append((spine[i][0] + nx * widths[i] / 2, spine[i][1] + ny * widths[i] / 2))
    return top, bot


def mottle(im, body_pts, rnd, n, cols, rmin, rmax, blur=1.2):
    m = new(); md = ImageDraw.Draw(m)
    xs = [p[0] for p in body_pts]; ys = [p[1] for p in body_pts]
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        r = rnd.uniform(rmin, rmax)
        md.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=rnd.choice(cols))
    m = m.filter(ImageFilter.GaussianBlur(blur * S))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body_pts)))
    im.alpha_composite(m)


def tubei(spine, ws):
    # tube() with the widths given at a few points and spread along the spine
    n = len(spine)
    out = []
    for i in range(n):
        f = i / max(1, n - 1) * (len(ws) - 1); k = min(int(f), len(ws) - 2)
        out.append(ws[k] + (ws[k + 1] - ws[k]) * (f - k))
    return tube(spine, out)


def glow_of(im, col, blur, gain=1.0):
    a = im.split()[3].filter(ImageFilter.GaussianBlur(blur * S)).point(lambda v: min(255, int(v * gain)))
    g = Image.new('RGBA', im.size, col[:3] + (0,))
    g.putalpha(a)
    return g


# ---------------------------------------------------------------- the daggertooth
DG, DG2, DGL = (196, 204, 212, 255), (120, 130, 146, 255), (240, 244, 248, 255)


def dagger_side():
    rnd = random.Random(51)
    im = new(); d = ImageDraw.Draw(im)
    # a long slim silver body, no scales, a small fin far back on top and a forked tail
    spine = smooth([(30, 104), (70, 100), (120, 100), (170, 104), (196, 108)])
    top, bot = tubei(spine, [26, 30, 26, 14, 7])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=DG)
    shade(im, mask_of(blob(110, 92, 80, 8)), DG2[:3] + (190,), 5)
    shade(im, mask_of(blob(100, 114, 70, 5)), DGL[:3] + (200,), 4)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(150, 98), (160, 84), (168, 98)]), fill=DG2, outline=OL)
    d.polygon(sc([(146, 112), (160, 124), (166, 110)]), fill=DG2, outline=OL)
    d.polygon(sc([(194, 106), (214, 88), (206, 108), (214, 126), (194, 112)]), fill=DG2, outline=OL)
    d.polygon(sc([(92, 108), (110, 120), (108, 108)]), fill=DG2, outline=OL)
    d.polygon(sc(body), outline=OL, width=int(1.0 * S))
    # the head: long jaws a little open, and the dagger: one great fang in the lower jaw, others behind it
    d.polygon(sc([(36, 96), (8, 92), (10, 98), (36, 104)]), fill=DG, outline=OL)
    d.polygon(sc([(36, 108), (6, 112), (10, 106), (36, 104)]), fill=DG, outline=OL)
    d.polygon(sc([(13, 109), (16, 82), (21, 108)]), fill=(250, 248, 236, 255), outline=OL)
    for k in range(4):
        x = 22 + k * 4
        d.polygon(sc([(x, 107), (x + 1, 101), (x + 2.5, 107)]), fill=(250, 248, 236, 255))
        d.polygon(sc([(x, 97), (x + 1, 101), (x + 2.5, 97)]), fill=(250, 248, 236, 255))
    eye(d, 42, 98, 5.5, iris=(20, 40, 60, 255))
    return outlined(im, 1.3)


def dagger_top():
    im = new(); d = ImageDraw.Draw(im)
    spine = smooth([(112, 26), (112, 70), (112, 120), (112, 170), (112, 196)])
    top, bot = tubei(spine, [12, 20, 18, 10, 5])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=DG)
    shade(im, mask_of(blob(112, 110, 4, 80)), DG2[:3] + (200,), 3)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(112, 192), (98, 214), (112, 206), (126, 214)]), fill=DG2, outline=OL)
    for s in (1, -1):
        d.polygon(sc([(112 + s * 8, 70), (112 + s * 22, 86), (112 + s * 8, 80)]), fill=DG2, outline=OL)
    d.polygon(sc(body), outline=OL, width=int(1.0 * S))
    d.polygon(sc([(107, 28), (109, 6), (115, 6), (117, 28)]), fill=DG, outline=OL)
    eye(d, 104, 32, 3.5, iris=(20, 40, 60, 255)); eye(d, 120, 32, 3.5, iris=(20, 40, 60, 255))
    return outlined(im, 1.3)


# ---------------------------------------------------------------- the atolla jelly
AT, AT2, ATL = (150, 24, 40, 255), (96, 12, 28, 255), (206, 70, 86, 255)
ALARM = (80, 170, 255)


def wave(x0, y0, x1, y1, amp, k, n=40):
    # a line from one point to another, waving
    dx, dy = x1 - x0, y1 - y0; L = math.hypot(dx, dy); nx, ny = -dy / L, dx / L
    return [(x0 + dx * t + nx * amp * math.sin(t * k * math.pi) * t, y0 + dy * t + ny * amp * math.sin(t * k * math.pi) * t) for t in [i / n for i in range(n + 1)]]


def atolla_top():
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    # the long trailing tentacle, curling out
    tl = wave(cx + 20, cy + 50, cx + 100, cy + 96, 14, 3)
    feeler(d, tl, ATL, 2.4)
    # short tentacles round the rim
    for k in range(22):
        a = 2 * math.pi * k / 22
        x0, y0 = cx + math.cos(a) * 60, cy + math.sin(a) * 60
        x1, y1 = cx + math.cos(a + 0.12) * 74, cy + math.sin(a + 0.12) * 74
        feeler(d, [(x0, y0), (x1, y1)], ATL, 1.0)
    # the lappets: a scalloped skirt
    skirt = blob(cx, cy, 66, 66, 220, lambda a: 1 + 0.06 * abs(math.sin(11 * a)))
    d.polygon(sc(skirt), fill=AT2)
    # the grooved ring, then the dome
    d.ellipse(sc([(cx - 54, cy - 54), (cx + 54, cy + 54)]), fill=AT)
    for k in range(22):
        a = 2 * math.pi * k / 22
        d.line(sc([(cx + math.cos(a) * 36, cy + math.sin(a) * 36), (cx + math.cos(a) * 54, cy + math.sin(a) * 54)]), fill=AT2, width=int(1.1 * S))
    d.ellipse(sc([(cx - 36, cy - 36), (cx + 36, cy + 36)]), fill=AT2)
    d.ellipse(sc([(cx - 32, cy - 32), (cx + 32, cy + 32)]), fill=AT)
    shade(im, mask_of(blob(cx - 10, cy - 12, 22, 18)), (255, 160, 170, 120), 6)
    d = ImageDraw.Draw(im)
    d.polygon(sc(skirt), outline=OL, width=int(1.0 * S))
    # the stomach seen through the dome: a dark cross
    for a in (0.3, 0.3 + math.pi / 2):
        d.line(sc([(cx - math.cos(a) * 14, cy - math.sin(a) * 14), (cx + math.cos(a) * 14, cy + math.sin(a) * 14)]), fill=(60, 6, 16, 220), width=int(3 * S))
    out = outlined(im, 1.2)
    # the alarm: a pinwheel of blue light round the ring
    z = new(); zd = ImageDraw.Draw(z)
    for k in range(3):
        a0 = k * 2 * math.pi / 3
        pts = [(cx + math.cos(a0 + t * 0.05) * (46 + t * 0.6), cy + math.sin(a0 + t * 0.05) * (46 + t * 0.6)) for t in range(18)]
        zd.line(sc(pts), fill=ALARM + (255,), width=int(3 * S), joint='curve')
        for t in range(0, 18, 3):
            x, y = pts[t]
            zd.ellipse(sc([(x - 2.2, y - 2.2), (x + 2.2, y + 2.2)]), fill=(200, 235, 255, 255))
    out.alpha_composite(glow_of(z, ALARM, 4, 1.4))
    out.alpha_composite(z.filter(ImageFilter.GaussianBlur(0.5 * S)))
    return out


def atolla_side():
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 90
    tl = wave(cx + 10, cy + 30, cx + 30, cy + 132, 16, 3)
    feeler(d, tl, ATL, 2.4)
    for k in range(14):
        x = cx - 64 + k * 9.8
        feeler(d, [(x, cy + 24), (x + 2, cy + 44 + (k % 3) * 4)], ATL, 1.0)
    # the skirt seen edge on, the lappets hanging
    skirt = [(cx - 70, cy + 22)]
    for k in range(15):
        x = cx - 70 + k * 10
        skirt += [(x + 5, cy + 32), (x + 10, cy + 22)]
    skirt += [(cx + 74, cy + 10), (cx - 74, cy + 10)]
    d.polygon(sc(skirt), fill=AT2)
    # the ring and the dome above it
    d.polygon(sc(smooth([(cx - 74, cy + 12), (cx - 60, cy - 4), (cx - 30, cy - 10), (cx + 30, cy - 10), (cx + 60, cy - 4), (cx + 74, cy + 12)])), fill=AT)
    d.pieslice(sc([(cx - 52, cy - 44), (cx + 52, cy + 24)]), 180, 360, fill=AT)
    for k in range(13):
        x = cx - 66 + k * 11
        d.line(sc([(x, cy - 2), (x + 1, cy + 12)]), fill=AT2, width=int(1.1 * S))
    shade(im, mask_of(blob(cx - 12, cy - 28, 14, 10)), (255, 160, 170, 140), 5)
    out = outlined(im, 1.2)
    z = new(); zd = ImageDraw.Draw(z)
    for k in range(5):
        x = cx - 60 + k * 30
        zd.line(sc([(x - 8, cy + 4), (x + 8, cy + 6)]), fill=ALARM + (255,), width=int(3 * S))
    out.alpha_composite(glow_of(z, ALARM, 4, 1.4))
    out.alpha_composite(z.filter(ImageFilter.GaussianBlur(0.5 * S)))
    return out


# ---------------------------------------------------------------- the coffinfish (a sea toad)
CF, CF2, CFL, CFS = (226, 120, 98, 255), (180, 80, 70, 255), (246, 176, 150, 255), (196, 204, 90, 200)


def coffin_side():
    rnd = random.Random(61)
    im = new(); d = ImageDraw.Draw(im)
    # the walking fins first: arm-like pectorals planted on the floor, a pelvic pair in front
    for (hx, hy, fx, fy) in ((118, 140, 128, 182), (88, 146, 74, 184)):
        feeler(d, [(hx, hy), ((hx + fx) / 2 + 6, (hy + fy) / 2), (fx, fy)], CF2, 6)
        d.polygon(sc([(fx - 9, fy), (fx + 9, fy), (fx + 4, fy - 6), (fx - 4, fy - 6)]), fill=CF2, outline=OL)
    # the body: a box gone round, puffed up
    body = smooth([(44, 110), (54, 76), (92, 60), (140, 66), (168, 90), (184, 110), (168, 126), (140, 146), (92, 152), (56, 140), (44, 110)])
    d.polygon(sc(body), fill=CF)
    shade(im, mask_of(blob(100, 80, 46, 20)), CFL[:3] + (170,), 8)
    shade(im, mask_of(blob(110, 146, 60, 14)), CF2[:3] + (150,), 6)
    sp = new(); sd = ImageDraw.Draw(sp)
    for k in range(40):
        x, y = rnd.uniform(50, 176), rnd.uniform(66, 146); r = rnd.uniform(2, 5)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=CFS)
        sd.ellipse(sc([(x - r * 0.4, y - r * 0.4), (x + r * 0.4, y + r * 0.4)]), fill=(150, 90, 60, 200))
    sp.putalpha(ImageChops.multiply(sp.split()[3], mask_of(body)))
    im.alpha_composite(sp)
    d = ImageDraw.Draw(im)
    # the tail fin, a small rounded paddle
    d.polygon(sc(smooth([(180, 104), (206, 88), (212, 110), (206, 132), (180, 118)])), fill=CF2, outline=OL)
    d.polygon(sc(body), outline=OL, width=int(1.0 * S))
    # the upturned mouth, the lure folded on the snout, the eye high up
    d.line(sc(smooth([(46, 104), (58, 112), (72, 108)])), fill=OL, width=int(1.6 * S))
    feeler(d, [(56, 78), (46, 66), (40, 70)], CFL, 1.4)
    d.ellipse(sc([(36, 66), (44, 74)]), fill=(250, 230, 160, 255), outline=OL)
    eye(d, 74, 76, 6, iris=(30, 50, 60, 255))
    # a gill slit, and a few spinules
    d.line(sc(smooth([(108, 92), (112, 104), (108, 116)])), fill=CF2, width=int(1.4 * S))
    return outlined(im, 1.3)


def coffin_top():
    rnd = random.Random(62)
    im = new(); d = ImageDraw.Draw(im)
    for s in (1, -1):
        feeler(d, [(112 + s * 30, 116), (112 + s * 58, 126), (112 + s * 64, 150)], CF2, 6)
        feeler(d, [(112 + s * 20, 92), (112 + s * 44, 84), (112 + s * 52, 70)], CF2, 5)
    body = blob(112, 112, 52, 64, 120, lambda a: 1 - 0.05 * math.cos(4 * a))
    d.polygon(sc(body), fill=CF)
    shade(im, mask_of(blob(112, 104, 30, 40)), CFL[:3] + (160,), 8)
    sp = new(); sd = ImageDraw.Draw(sp)
    for k in range(46):
        x, y = rnd.uniform(60, 164), rnd.uniform(48, 176); r = rnd.uniform(2, 5)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=CFS)
    sp.putalpha(ImageChops.multiply(sp.split()[3], mask_of(body)))
    im.alpha_composite(sp)
    d = ImageDraw.Draw(im)
    d.polygon(sc(smooth([(104, 174), (96, 204), (112, 198), (128, 204), (120, 174)])), fill=CF2, outline=OL)
    d.polygon(sc(body), outline=OL, width=int(1.0 * S))
    eye(d, 96, 66, 5, iris=(30, 50, 60, 255)); eye(d, 128, 66, 5, iris=(30, 50, 60, 255))
    feeler(d, [(112, 52), (112, 40), (116, 36)], CFL, 1.4)
    d.ellipse(sc([(113, 31), (121, 39)]), fill=(250, 230, 160, 255), outline=OL)
    return outlined(im, 1.3)


# ---------------------------------------------------------------- the pyrosome
PY, PY2, PYL = (236, 170, 186, 150), (200, 120, 150, 190), (255, 220, 230, 170)
FIRE = (90, 255, 210)


def pyrosome(top):
    rnd = random.Random(71 if top else 72)
    im = new(); d = ImageDraw.Draw(im)
    # a long hollow tube lying along the view, narrowing to the shut end, open at the other
    n = 40
    spine = [(24 + i * 4.6, 112 + (math.sin(i * 0.12) * 6 if top else 0)) for i in range(n)]
    widths = [30 + 18 * (i / (n - 1)) for i in range(n)]
    widths[0] = 18; widths[1] = 24
    t, b = tube(spine, widths)
    body = t + b[::-1]
    d.polygon(sc(body), fill=PY)
    shade(im, mask_of(t + [(p[0], p[1] + 8) for p in t[::-1]]), PYL[:3] + (120,), 3)
    shade(im, mask_of(b + [(p[0], p[1] - 8) for p in b[::-1]]), PY2[:3] + (120,), 3)
    # the zooids: little bumps all over in rows, each a point of light
    lit = new(); ld = ImageDraw.Draw(lit)
    d = ImageDraw.Draw(im)
    for i in range(2, n - 1, 2):
        w = widths[i]
        for k in range(-3, 4):
            off = (k + (0.5 if (i // 2) % 2 else 0)) * w / 7.5
            if abs(off) > w / 2 - 3: continue
            x, y = spine[i][0] + rnd.uniform(-0.6, 0.6), spine[i][1] + off
            d.ellipse(sc([(x - 2.2, y - 1.6), (x + 2.2, y + 1.6)]), fill=(250, 200, 210, 200), outline=(170, 100, 130, 200))
            if rnd.random() < 0.55:
                ld.ellipse(sc([(x - 1.0, y - 1.0), (x + 1.0, y + 1.0)]), fill=FIRE + (255,))
    d.polygon(sc(body), outline=(130, 70, 100, 230), width=int(1.0 * S))
    # the open end: a ring and the dark inside
    ex, ey = spine[-1]
    d.ellipse(sc([(ex - 7, ey - widths[-1] / 2), (ex + 7, ey + widths[-1] / 2)]), fill=(90, 40, 70, 210), outline=(130, 70, 100, 255), width=int(1.4 * S))
    out = outlined(im, 1.0)
    out.alpha_composite(glow_of(lit, FIRE, 3, 2.0))
    out.alpha_composite(lit)
    if not top:
        return out
    return out.rotate(90, resample=Image.BICUBIC)


save_all('Fish_Pit_Daggertooth', dagger_side(), dagger_top(), flip=True)
save_all('Fish_Pit_Atolla', atolla_side(), atolla_top())
save_all('Fish_Pit_Coffinfish', coffin_side(), coffin_top(), flip=True)
save_all('Fish_Pit_Pyrosome', pyrosome(False), pyrosome(True))
print('ok')
