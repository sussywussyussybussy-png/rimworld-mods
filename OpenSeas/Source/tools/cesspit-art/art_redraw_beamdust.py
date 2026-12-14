# Redraw: two more of the plainest creatures of the pit.
#   Fish_Pit_BeamRay   the drowned lighthouse's beam ray: was a dark line with one light. Now seen from above, a wide
#                      dark ray, wings spread, a long whip of a tail, and on its back a ring of small white lights of
#                      which one arc is bright and the rest dimmer and dimmer round the circle, the beam going over
#   Fish_Pit_DustBear  the hollow moon's dust bear: was a pale grub. Now a proper tardigrade, side on: a plump barrel of
#                      a body in soft creased segments, eight stubby legs (the far four darker) each with a little
#                      bunch of hooked claws, a tube of a snout with a round mouth, two dark eyespots, dust in its creases
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_beamdust.py "<mod>/Textures/OpenSeas"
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


def spline(ps, n=10):
    # a Catmull-Rom curve through the points
    out = []
    P = [ps[0]] + list(ps) + [ps[-1]]
    for i in range(1, len(P) - 2):
        p0, p1, p2, p3 = P[i - 1], P[i], P[i + 1], P[i + 2]
        for k in range(n):
            t = k / n
            t2, t3 = t * t, t * t * t
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t2 + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t3) for j in (0, 1)))
    out.append(ps[-1])
    return out






def poly(top, bot): return top + bot[::-1]


def rot90(im): return im.rotate(90, resample=Image.BICUBIC, expand=False)


# ---------------------------------------------------------------- the beam ray
RAY, RAYD, RAYL = (40, 52, 74, 255), (20, 26, 40, 255), (80, 100, 130, 255)


def beamray():
    rnd = random.Random(4330)
    im = new(); d = ImageDraw.Draw(im)
    # the tail, a long whip out behind (west)
    tail = spline([(80, 112), (50, 114), (24, 110), (6, 114)], 8)
    top, bot = tubei(tail, [7, 4, 2, 1])
    d.polygon(sc(poly(top, bot)), fill=RAYD)
    # the disc: a wide diamond with rounded wing tips, head to the east
    disc = spline([(196, 112), (170, 98), (140, 64), (112, 26), (96, 40), (84, 80), (76, 112), (84, 144), (96, 184), (112, 198), (140, 160), (170, 126), (196, 112)], 10)
    d.polygon(sc(disc), fill=RAY)
    shade(im, mask_of(blob(130, 112, 34, 46)), RAYL[:3] + (120,), 10)
    shade(im, mask_of(poly([(x, y) for x, y in disc if y < 70], [(140, 70), (100, 70)])), RAYD[:3] + (120,), 6)
    d = ImageDraw.Draw(im)
    mottle(im, disc, rnd, 50, [RAYD[:3] + (90,), RAYL[:3] + (60,)], 2, 6, 1.6)
    d = ImageDraw.Draw(im)
    # the head lobes and the eyes on top, the spiracles behind them
    d.polygon(sc(spline([(196, 112), (204, 104), (208, 112), (204, 120), (196, 112)], 4)), fill=RAY)
    for s in (-1, 1):
        eye(d, 178, 112 + s * 9, 3.0, iris=(120, 140, 160, 255))
        d.ellipse(sc([(166, 112 + s * 11 - 1.6), (170, 112 + s * 11 + 1.6)]), fill=RAYD)
    # the pelvic fins at the back of the disc
    for s in (-1, 1):
        d.polygon(sc([(84, 112 + s * 6), (68, 112 + s * 20), (76, 112 + s * 6)]), fill=RAY)
    out = outlined(im)
    # the ring of lights: one arc bright, then dimmer and dimmer round the circle
    cx, cy, R = 130, 112, 30
    n = 18
    lights = []
    for k in range(n):
        a = 2 * math.pi * k / n
        x, y = cx + math.cos(a) * R, cy + math.sin(a) * R * 1.15
        bright = max(0.12, 1.0 - k / 7.0) if k < 8 else 0.12 + 0.04 * ((k - 8) % 3)
        lights.append((x, y, bright))
    # the beam itself: a faint wedge of light thrown off the brightest arc
    beam = new(); bd = ImageDraw.Draw(beam)
    bd.polygon(sc([(cx, cy), (cx + math.cos(0.0) * 90, cy - 30), (cx + math.cos(0.7) * 90, cy + math.sin(0.7) * 110)]), fill=(255, 250, 220, 60))
    beam = beam.filter(ImageFilter.GaussianBlur(6 * S))
    out.alpha_composite(beam)
    g = new(); gd = ImageDraw.Draw(g)
    for x, y, b in lights:
        r = 1.6 + b * 2.4
        gd.ellipse(sc([(x - r * 2.2, y - r * 2.2), (x + r * 2.2, y + r * 2.2)]), fill=(255, 250, 220, int(200 * b)))
    out.alpha_composite(g.filter(ImageFilter.GaussianBlur(2.5 * S)))
    od = ImageDraw.Draw(out)
    for x, y, b in lights:
        r = 1.2 + b * 1.6
        od.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(255, 255, int(200 + 55 * b), int(110 + 145 * b)))
    # a scatter of tiny lights besides, dim
    for _ in range(14):
        x, y = rnd.uniform(96, 170), rnd.uniform(60, 164)
        if mask_of(disc).getpixel((int(x * S), int(y * S))) and abs(math.hypot(x - cx, (y - cy) / 1.15) - R) > 6:
            od.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(240, 240, 220, 140))
    return out


# ---------------------------------------------------------------- the dust bear
DB, DBD, DBL = (226, 214, 196, 255), (160, 146, 126, 255), (248, 242, 230, 255)


def dustbear():
    rnd = random.Random(4331)
    im = new(); d = ImageDraw.Draw(im)
    # the far legs, darker, behind
    legs_x = [62, 98, 134, 166]
    def leg(dd, x, y0, col, dark, far):
        foot = (x + (2 if far else -2), y0 + 26)
        top, bot = tubei([(x, y0), ((x + foot[0]) / 2.0, y0 + 13), foot], [15, 13, 10])
        lobe = poly(top, bot)
        dd.polygon(sc(lobe), fill=col, outline=dark)
        dd.ellipse(sc([(foot[0] - 5, foot[1] - 4), (foot[0] + 5, foot[1] + 4)]), fill=col, outline=dark)
        for k in range(2):                                                      # the folds of the leg
            yy = y0 + 8 + k * 7
            dd.arc(sc([(x - 6, yy - 2), (x + 6, yy + 2)]), 0, 180, fill=dark, width=max(1, int(0.8 * S)))
        for k in range(4):                                                      # the claws, hooked
            cx0 = foot[0] - 4.5 + k * 3
            dd.line(sc(spline([(cx0, foot[1] + 3), (cx0 + 1.5, foot[1] + 8), (cx0 + 4, foot[1] + 9)], 3)), fill=(60, 50, 40, 255), width=max(1, int(1.1 * S)))
    for x in legs_x:
        leg(d, x + 6, 128, (190, 176, 156, 255), (120, 108, 92, 255), True)
    # the body: a plump barrel, the head end narrowing to the snout at the right
    body = spline([(36, 118), (44, 92), (80, 74), (130, 72), (172, 82), (196, 100), (202, 118), (192, 134), (160, 146), (110, 150), (64, 146), (40, 136), (36, 118)], 10)
    d.polygon(sc(body), fill=DB)
    shade(im, mask_of(blob(116, 146, 80, 14)), DBD[:3] + (200,), 6)
    shade(im, mask_of(blob(110, 86, 64, 10)), DBL[:3] + (200,), 6)
    d = ImageDraw.Draw(im)
    # the creases between the segments
    for x in (66, 98, 132, 164):
        d.line(sc(spline([(x - 2, 78), (x + 4, 110), (x - 2, 146)], 6)), fill=DBD, width=int(1.4 * S))
        d.line(sc(spline([(x + 1, 80), (x + 7, 110), (x + 1, 144)], 6)), fill=DBL[:3] + (180,), width=max(1, int(0.8 * S)))
    # the fine wrinkles and the dust in them
    for _ in range(70):
        x, y = rnd.uniform(44, 196), rnd.uniform(80, 146)
        if not mask_of(body).getpixel((int(x * S), int(y * S))): continue
        d.line(sc([(x, y), (x + rnd.uniform(-2, 2), y + rnd.uniform(2, 4))]), fill=DBD[:3] + (120,), width=max(1, int(0.5 * S)))
    for _ in range(50):
        x, y = rnd.uniform(44, 196), rnd.uniform(78, 150)
        if not mask_of(body).getpixel((int(x * S), int(y * S))): continue
        d.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=(150, 140, 130, 180))
    # the near legs, over the body's underside
    for x in legs_x:
        leg(d, x, 132, DB, DBD, False)
    # the snout: a stubby tube with a round mouth at its end
    d.polygon(sc([(194, 108), (212, 110), (214, 122), (196, 126)]), fill=DB)
    d.ellipse(sc([(208, 108), (218, 124)]), fill=DBD)
    d.ellipse(sc([(211, 112), (216, 120)]), fill=(90, 70, 60, 255))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(186, 98), (191, 103)]), fill=(40, 30, 30, 255))                    # the eyespots
    od.ellipse(sc([(182, 100), (185, 103)]), fill=(70, 56, 50, 255))
    # a little dust kicked up round its feet
    g = new(); gd = ImageDraw.Draw(g)
    for _ in range(16):
        x, y = rnd.uniform(50, 180), rnd.uniform(168, 176); r = rnd.uniform(2, 5)
        gd.ellipse(sc([(x - r, y - r * 0.6), (x + r, y + r * 0.6)]), fill=(200, 196, 190, 90))
    out.alpha_composite(g.filter(ImageFilter.GaussianBlur(1.5 * S)))
    return out


def dustbear_top():
    # from above, head to the top (north): the barrel of the body, four pairs of stubby legs out at the sides
    rnd = random.Random(4332)
    im = new(); d = ImageDraw.Draw(im)
    for k in range(4):
        y = 72 + k * 30
        for s in (-1, 1):
            x0 = 112 + s * 40
            top, bot = tubei([(x0, y), (x0 + s * 14, y + 2), (x0 + s * 24, y + 4)], [16, 13, 10])
            d.polygon(sc(poly(top, bot)), fill=DB, outline=DBD)
            fx, fy = x0 + s * 26, y + 4
            for c in range(4):
                d.line(sc(spline([(fx, fy - 4.5 + c * 3), (fx + s * 5, fy - 4 + c * 3), (fx + s * 6, fy - 1.5 + c * 3)], 3)), fill=(60, 50, 40, 255), width=max(1, int(1.1 * S)))
    body = spline([(112, 26), (138, 40), (152, 80), (154, 130), (146, 170), (112, 192), (78, 170), (70, 130), (72, 80), (86, 40), (112, 26)], 10)
    d.polygon(sc(body), fill=DB)
    shade(im, mask_of(blob(130, 110, 16, 70)), DBD[:3] + (130,), 8)
    shade(im, mask_of(blob(100, 100, 14, 60)), DBL[:3] + (200,), 8)
    d = ImageDraw.Draw(im)
    for y in (64, 96, 128, 160):
        d.line(sc(spline([(76, y + 2), (112, y - 4), (150, y + 2)], 6)), fill=DBD, width=int(1.4 * S))
    for _ in range(60):
        x, y = rnd.uniform(74, 152), rnd.uniform(34, 188)
        if mask_of(body).getpixel((int(x * S), int(y * S))): d.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=(150, 140, 130, 180))
    d.polygon(sc([(104, 32), (120, 32), (118, 14), (106, 14)]), fill=DB)            # the snout
    d.ellipse(sc([(104, 8), (120, 18)]), fill=DBD)
    d.ellipse(sc([(108, 10), (116, 16)]), fill=(90, 70, 60, 255))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): od.ellipse(sc([(112 + s * 10 - 2.4, 38), (112 + s * 10 + 2.4, 43)]), fill=(40, 30, 30, 255))
    return out


b = beamray(); save_all('Fish_Pit_BeamRay', b, rot90(b))
t = dustbear(); save_all('Fish_Pit_DustBear', t, dustbear_top())
print('ok')
