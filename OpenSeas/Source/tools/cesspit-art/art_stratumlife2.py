# The stratum's new life, II (PitStratumLifeII.cs): one creature more for each of four more places of the ninth layer.
#   Fish_Pit_BarberShrimp   the drowned barber's shop: a banded coral shrimp striped red and white like the pole, long white
#                           feelers swept back, big banded claws held out
#   Fish_Pit_SeaSquirt      the drowned chemist's shop: a cluster of sea squirts on a stone, clear as stoppered jars, two
#                           siphons each for stoppers, a glow of the carboys' colours inside
#   Fish_Pit_PaperNautilus  the drowned library: an argonaut riding in its paper-thin ribbed shell, knobs along the keel,
#                           lines of writing along the ribs, its arms out of the mouth of the shell
#   Fish_Pit_Drumfish       the drowned bandstand: a silver-grey croaker, humped back, spiny dorsal, scales in oblique
#                           rows, barbels on its chin
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife2.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
import numpy as np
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






# ---------------------------------------------------------------- the barber shrimp: a banded coral shrimp
RD, WH, WHD = (200, 40, 44, 255), (244, 240, 232, 255), (196, 190, 182, 255)


def banded_claw(d, base, tip, w):
    # a long claw arm in red and white bands, the pincer at the end
    n = 6
    for k in range(n):
        a = (base[0] + (tip[0] - base[0]) * k / n, base[1] + (tip[1] - base[1]) * k / n)
        b = (base[0] + (tip[0] - base[0]) * (k + 1) / n, base[1] + (tip[1] - base[1]) * (k + 1) / n)
        d.line(sc([a, b]), fill=OL, width=int((w + 1.4) * S))
        d.line(sc([a, b]), fill=RD if k % 2 == 0 else WH, width=int(w * S))
    ang = math.atan2(tip[1] - base[1], tip[0] - base[0])
    for s in (1, -1):
        p = (tip[0] + math.cos(ang + s * 0.35) * 9, tip[1] + math.sin(ang + s * 0.35) * 9)
        d.line(sc([tip, p]), fill=OL, width=int((w + 1.0) * S)); d.line(sc([tip, p]), fill=RD, width=int((w - 0.6) * S))


def barber_side():
    im = new(); d = ImageDraw.Draw(im)
    # the feelers, long and white, swept back over it
    for k, (dy, L) in enumerate(((-6, 1.0), (-2, 0.9), (2, 0.8))):
        feeler(d, spline([(52, 108 + dy), (30, 80 + dy * 2), (40, 40 + dy * 3), (84, 18 + dy * 2), (140, 16 + k * 6)], 8), WH, 1.0)
    # the walking legs, thin, banded
    for x in (78, 92, 106, 120):
        d.line(sc([(x, 120), (x - 4, 146)]), fill=OL, width=int(2.6 * S)); d.line(sc([(x, 120), (x - 4, 146)]), fill=WH, width=int(1.4 * S))
    # the abdomen: banded red and white, curling down at the tail
    spine = spline([(190, 140), (176, 120), (150, 108), (118, 106), (90, 108)], 3)
    seg_body(d, spine, [10, 16, 20, 24, 26, 28, 30, 30, 30, 30, 30, 30, 30][:len(spine)], [RD, WH])
    d.polygon(sc([(190, 140), (206, 156), (196, 160), (184, 150)]), fill=WH, outline=OL)          # the tail fan
    d.polygon(sc([(188, 142), (180, 162), (172, 156)]), fill=RD, outline=OL)
    # the carapace, red, a white stripe down the back
    cara = smooth([(96, 94), (70, 92), (52, 102), (50, 116), (70, 124), (100, 124)], 6)
    d.polygon(sc(cara), fill=RD, outline=OL)
    d.line(sc([(56, 100), (96, 95)]), fill=WH, width=int(2.4 * S))
    d.polygon(sc([(52, 102), (32, 100), (50, 108)]), fill=RD, outline=OL)                         # the rostrum
    eye(d, 56, 108, 3.2, iris=(20, 20, 20, 255))
    # the big banded claws held out in front
    banded_claw(d, (74, 122), (34, 150), 3.4)
    banded_claw(d, (84, 124), (50, 162), 3.4)
    return outlined(im, 1.2)


def barber_top():
    im = new(); d = ImageDraw.Draw(im)
    for s in (1, -1):
        for k in range(3):
            feeler(d, spline([(112 + s * 4, 70), (112 + s * (10 + k * 10), 40), (112 + s * (24 + k * 18), 10)], 8), WH, 1.0)
        banded_claw(d, (112 + s * 10, 86), (112 + s * 44, 54), 3.4)
        for y in (100, 112, 124, 136):
            d.line(sc([(112 + s * 10, y), (112 + s * 30, y + 6)]), fill=OL, width=int(2.6 * S)); d.line(sc([(112 + s * 10, y), (112 + s * 30, y + 6)]), fill=WH, width=int(1.4 * S))
    spine = spline([(112, 210), (112, 180), (112, 150), (112, 120)], 3)
    seg_body(d, spine, [12, 16, 20, 24, 26, 28, 28, 28, 28, 28][:len(spine)], [RD, WH])
    d.polygon(sc([(112, 206), (96, 222), (112, 216), (128, 222)]), fill=WH, outline=OL)
    cara = blob(112, 100, 16, 26)
    d.polygon(sc(cara), fill=RD, outline=OL)
    d.line(sc([(112, 76), (112, 124)]), fill=WH, width=int(2.4 * S))
    for s in (1, -1): eye(d, 112 + s * 9, 76, 3, iris=(20, 20, 20, 255))
    return outlined(im, 1.2)


# ---------------------------------------------------------------- the sea squirts: a cluster of clear stoppered jars
STONE, STONED = (104, 100, 96, 255), (70, 66, 62, 255)


def squirt(im, cx, base_y, h, w, inner, rnd):
    body = smooth([(cx - w * 0.42, base_y), (cx - w * 0.5, base_y - h * 0.45), (cx - w * 0.38, base_y - h * 0.9), (cx - w * 0.15, base_y - h),
                   (cx + w * 0.15, base_y - h), (cx + w * 0.38, base_y - h * 0.9), (cx + w * 0.5, base_y - h * 0.45), (cx + w * 0.42, base_y)], 6)
    lay = new(); d = ImageDraw.Draw(lay)
    d.polygon(sc(body), fill=(210, 230, 236, 120))
    gl = new(); gd = ImageDraw.Draw(gl)
    gd.ellipse(sc([(cx - w * 0.26, base_y - h * 0.7), (cx + w * 0.26, base_y - h * 0.2)]), fill=inner[:3] + (230,))
    lay.alpha_composite(gl.filter(ImageFilter.GaussianBlur(2.5 * S)))
    d = ImageDraw.Draw(lay)
    d.ellipse(sc([(cx - w * 0.12, base_y - h * 0.6), (cx + w * 0.12, base_y - h * 0.38)]), fill=inner[:3] + (255,))      # the gut, the colour in it
    d.line(sc([(cx - w * 0.3, base_y - h * 0.85), (cx - w * 0.36, base_y - h * 0.3)]), fill=(255, 255, 255, 170), width=int(1.4 * S))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    d.line(sc(body + [body[0]]), fill=OL, width=int(1.1 * S))
    # the two siphons, like stoppers
    for sx, tilt in ((-w * 0.2, -3), (w * 0.22, 3)):
        x = cx + sx
        d.polygon(sc([(x - 3.5, base_y - h + 2), (x - 3 + tilt, base_y - h - 9), (x + 3 + tilt, base_y - h - 9), (x + 3.5, base_y - h + 2)]), fill=(214, 226, 230, 230), outline=OL)
        d.ellipse(sc([(x - 3.6 + tilt, base_y - h - 11), (x + 3.6 + tilt, base_y - h - 7)]), fill=(60, 70, 80, 255), outline=OL)


def squirt_side():
    rnd = random.Random(812)
    im = new(); d = ImageDraw.Draw(im)
    stone = smooth([(34, 176), (50, 150), (100, 140), (160, 146), (196, 168), (190, 190), (40, 192)], 6)
    d.polygon(sc(stone), fill=STONE, outline=OL)
    shade(im, mask_of(blob(110, 150, 60, 6)), (150, 146, 140, 200), 4)
    for cx, by, h, w, col in ((70, 156, 50, 34, (90, 220, 120)), (116, 150, 70, 42, (230, 70, 80)), (160, 158, 46, 32, (80, 140, 240)), (94, 162, 34, 26, (230, 200, 80))):
        squirt(im, cx, by, h, w, col, rnd)
    return outlined(im, 1.2)


def squirt_top():
    rnd = random.Random(813)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(blob(112, 112, 84, 72, wob=lambda a: 1 + 0.08 * math.sin(a * 5))), fill=STONE, outline=OL)
    for cx, cy, r, col in ((84, 92, 26, (90, 220, 120)), (136, 100, 30, (230, 70, 80)), (100, 140, 24, (80, 140, 240)), (146, 146, 20, (230, 200, 80))):
        lay = new(); ld = ImageDraw.Draw(lay)
        ld.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=(210, 230, 236, 130))
        g = new(); ImageDraw.Draw(g).ellipse(sc([(cx - r * 0.55, cy - r * 0.55), (cx + r * 0.55, cy + r * 0.55)]), fill=col + (230,))
        lay.alpha_composite(g.filter(ImageFilter.GaussianBlur(2.5 * S)))
        im.alpha_composite(lay)
        d = ImageDraw.Draw(im)
        d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), outline=OL, width=int(1.1 * S))
        a0 = rnd.uniform(0, math.pi)
        for k, (f, rr) in enumerate(((0.45, 5.5), (0.5, 4))):          # two siphons, a big one and a small, not side by side
            a = a0 + k * 2.3
            x, y = cx + math.cos(a) * r * f, cy + math.sin(a) * r * f
            d.ellipse(sc([(x - rr, y - rr), (x + rr, y + rr)]), fill=(214, 226, 230, 255), outline=OL)
            d.line(sc([(x - rr * 0.55, y), (x + rr * 0.55, y)]), fill=(60, 70, 80, 255), width=int(1.4 * S))
    return outlined(im, 1.2)


# ---------------------------------------------------------------- the paper nautilus: an argonaut in its written shell
PAPER, PAPERD, INK = (240, 234, 218, 255), (196, 186, 164, 255), (90, 76, 70, 255)
OCTO, OCTOD = (196, 136, 120, 255), (150, 96, 84, 255)


def argo_side():
    rnd = random.Random(814)
    im = new(); d = ImageDraw.Draw(im)
    # the shell: a flattened coil, the aperture opening down to the left, ribbed, knobs along its keel
    C = (138, 108)
    ph = math.pi - 1.75 * math.pi

    def P(th, f=1.0):
        r = 17 * math.exp(0.28 * th) * f
        return (C[0] + r * math.cos(th + ph), C[1] + r * math.sin(th + ph))
    ths = [k * 1.75 * math.pi / 60 for k in range(61)]
    shell = [P(t) for t in ths] + [P(t, 0.42) for t in reversed(ths)]
    d.polygon(sc(shell), fill=PAPER, outline=OL)
    for k in range(4, 60, 4):                             # the ribs, and the lines written along them
        t = ths[k]
        a, b = P(t, 0.44), P(t, 0.98)
        d.line(sc([a, b]), fill=PAPERD, width=int(1.3 * S))
        t2 = ths[min(60, k + 2)]
        for f in (0.58, 0.72, 0.86):
            x0, y0 = P(t, f); x1, y1 = P(t2, f)
            d.line(sc([(x0 + (x1 - x0) * 0.2, y0 + (y1 - y0) * 0.2), (x0 + (x1 - x0) * 0.75, y0 + (y1 - y0) * 0.75)]), fill=INK, width=int(0.6 * S))
    for k in range(2, 61, 3):                             # the knobs along the keel
        x, y = P(ths[k], 1.02)
        rr = 1.4 + k / 60 * 1.6
        d.ellipse(sc([(x - rr, y - rr), (x + rr, y + rr)]), fill=PAPERD, outline=OL)
    d.ellipse(sc([(C[0] - 8, C[1] - 8), (C[0] + 8, C[1] + 8)]), fill=PAPERD, outline=OL)       # the tight first whorl
    # the octopus riding in the mouth of it, its arms out below, and two webbed arms laid back over the shell
    mx, my = P(ths[-1], 0.7)
    for k in range(5):
        feeler(d, spline([(mx, my + 8), (mx - 6 + k * 5, my + 30 + k * 3), (mx - 14 + k * 9, my + 56 + (k % 2) * 6), (mx - 24 + k * 13, my + 74)], 6), OCTO, 3.2 - k * 0.35)
    web = new(); wd = ImageDraw.Draw(web)
    wpts = [P(t, 1.0) for t in ths[40:]]
    wd.line(sc(wpts), fill=OCTO[:3] + (150,), width=int(7 * S))
    im.alpha_composite(web)
    d = ImageDraw.Draw(im)
    head = blob(mx + 2, my + 2, 18, 15)
    d.polygon(sc(head), fill=OCTO, outline=OL)
    shade(im, mask_of(head), OCTOD[:3] + (160,), 4)
    d = ImageDraw.Draw(im)
    eye(d, mx - 6, my - 1, 4.2, iris=(30, 24, 20, 255))
    return outlined(im, 1.2)


def argo_top():
    im = new(); d = ImageDraw.Draw(im)
    shell = blob(112, 124, 32, 80, wob=lambda a: 1 + 0.04 * math.sin(a * 14))
    d.polygon(sc(shell), fill=PAPER, outline=OL)
    for k in range(12):
        y = 52 + k * 12
        hw = 32 * math.sqrt(max(0, 1 - ((y - 124) / 80) ** 2))
        d.arc(sc([(112 - hw, y - 6), (112 + hw, y + 10)]), 200, 340, fill=PAPERD, width=int(1.2 * S))
        d.line(sc([(112 - hw * 0.5, y + 2), (112 - hw * 0.2, y + 2)]), fill=INK, width=int(0.6 * S))
        d.line(sc([(112 + hw * 0.1, y + 3), (112 + hw * 0.45, y + 3)]), fill=INK, width=int(0.6 * S))
    for y in range(50, 200, 7):                          # the two rows of knobs along the keel
        for sx in (-4, 4):
            d.ellipse(sc([(112 + sx - 2, y - 2), (112 + sx + 2, y + 2)]), fill=PAPERD, outline=OL)
    for s in (1, -1):
        for k in range(3):
            feeler(d, spline([(112 + s * 6, 40), (112 + s * (14 + k * 10), 24), (112 + s * (20 + k * 16), 6)], 6), OCTO, 2.8 - k * 0.5)
    head = blob(112, 42, 18, 14)
    d.polygon(sc(head), fill=OCTO, outline=OL)
    for s in (1, -1): eye(d, 112 + s * 9, 40, 3.4, iris=(30, 24, 20, 255))
    return outlined(im, 1.2)


# ---------------------------------------------------------------- the drumfish: a croaker
DR, DRD, DRL = (156, 160, 164, 255), (96, 100, 108, 255), (214, 216, 214, 255)


def drum_side():
    rnd = random.Random(815)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc([(176, 112), (210, 88), (204, 116), (212, 142), (176, 124)]), fill=DRD, outline=OL)                    # the square-ish tail
    d.polygon(sc(smooth([(84, 76), (100, 52), (130, 60), (140, 80)], 4)), fill=DRD, outline=OL)                             # the spiny first dorsal
    for k in range(6): d.line(sc([(90 + k * 8, 78), (98 + k * 6, 56 + k * 1.5)]), fill=OL, width=int(1 * S))
    d.polygon(sc(smooth([(140, 82), (150, 68), (176, 78), (178, 100)], 4)), fill=DRD, outline=OL)
    d.polygon(sc(smooth([(130, 140), (150, 158), (162, 140)], 4)), fill=DRD, outline=OL)
    body = smooth([(28, 118), (40, 96), (70, 78), (110, 72), (150, 86), (180, 112), (150, 136), (100, 146), (56, 142), (32, 132)], 8)
    d.polygon(sc(body), fill=DR)
    shade(im, mask_of(blob(100, 84, 70, 10)), DRD[:3] + (170,), 6)
    shade(im, mask_of(blob(90, 138, 70, 8)), DRL[:3] + (220,), 6)
    m = new(); md = ImageDraw.Draw(m)
    for j in range(5):                                     # the oblique dark lines along its sides, row on row of scales
        for k in range(16):
            x, y = 44 + k * 9 + j * 3, 88 + j * 10 - k * 0.8
            md.arc(sc([(x - 4, y - 3), (x + 4, y + 3)]), 200, 340, fill=DRD[:3] + (150,), width=int(0.8 * S))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body)))
    im.alpha_composite(m)
    d = ImageDraw.Draw(im)
    d.line(sc(spline([(46, 100), (100, 88), (150, 98), (178, 112)], 8)), fill=DRL, width=int(1.2 * S))          # the lateral line
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    d.polygon(sc(smooth([(70, 118), (86, 108), (96, 128)], 4)), fill=DRD, outline=OL)                                  # the pectoral
    d.arc(sc([(52, 92), (80, 140)]), 270, 80, fill=OL, width=int(1.1 * S))                                                 # the gill
    eye(d, 46, 104, 5.4, iris=(30, 34, 40, 255))
    d.line(sc([(28, 124), (42, 126)]), fill=OL, width=int(1.2 * S))
    for k in range(5):                                     # the chin barbels
        feeler(d, [(34 + k * 4, 134), (32 + k * 4, 140 + (k % 2) * 2)], DRL, 0.8)
    # the drumming: rings from its side
    for r in (10, 16, 22):
        d.arc(sc([(108 - r, 112 - r), (108 + r, 112 + r)]), 300, 360, fill=(255, 230, 170, 160), width=int(1.2 * S)) if False else None
    return outlined(im, 1.3)


def drum_top():
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc([(112, 176), (88, 214), (112, 204), (136, 214)]), fill=DRD, outline=OL)
    for s in (1, -1):
        d.polygon(sc(smooth([(112 + s * 20, 74), (112 + s * 44, 92), (112 + s * 24, 104)], 4)), fill=DRD, outline=OL)
    spine = spline([(112, 26), (112, 70), (112, 130), (112, 180)], 10)
    top, bot = tubei(spine, [30, 46, 34, 10])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=DR)
    shade(im, mask_of(blob(112, 100, 6, 70)), DRD[:3] + (180,), 6)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    for k in range(6): d.line(sc([(112, 66 + k * 6), (112, 70 + k * 6)]), fill=OL, width=int(2 * S))
    for s in (1, -1): eye(d, 112 + s * 12, 38, 4, iris=(30, 34, 40, 255))
    return outlined(im, 1.3)


save_all('Fish_Pit_BarberShrimp', barber_side(), barber_top(), flip=True)
save_all('Fish_Pit_SeaSquirt', squirt_side(), squirt_top(), flip=True)
save_all('Fish_Pit_PaperNautilus', argo_side(), argo_top(), flip=True)
save_all('Fish_Pit_Drumfish', drum_side(), drum_top(), flip=True)
print('ok')
