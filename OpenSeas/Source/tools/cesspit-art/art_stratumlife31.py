# The stratum's new life, XXXI (14 Dec): four new creatures of the cesspit, all by day.
#   Fish_Pit_Croaker     a croaker of the drowned telephone exchange: a deep-bellied silver-bronze drum fish, its back
#                        arched, wavy dark lines slanting down its sides, little barbels under its chin; side on, and
#                        from above
#   Fish_Pit_ConeSnail   a cone snail of the drowned chemist's: a cone of a shell patterned like cloth, white with brown
#                        tents, its siphon up like a snorkel and its fine harpoon proboscis out; side on, and from above
#   Fish_Pit_SeaHare     a sea hare of the drowned printworks: a soft sea slug, brown going purple, two rolled ears on
#                        its head like a hare's, wing flaps folded over its back, and a cloud of purple ink behind it;
#                        side on, and from above
#   Fish_Pit_Firefish    a firefish of the drowned fire station: a slim little dart goby, its head lemon-white, its
#                        body going to flame orange and red at the tail, one long spine stood up on its back like a pole;
#                        side on, and from above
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



def clip_to(layer, body):
    layer.putalpha(ImageChops.multiply(layer.split()[3], mask_of(body)))
    return layer


# ---- the croaker
CK, CKD, CKB = (176, 170, 150, 255), (96, 88, 70, 255), (226, 222, 206, 255)


def croaker_side():
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(46, 114), (20, 96), (16, 114), (20, 132), (46, 118)], 8)), fill=(150, 140, 116, 255))       # the square tail
    d.polygon(sc(spline([(84, 82), (100, 62), (140, 64), (150, 80)], 8)), fill=(150, 140, 116, 255))                     # the long dorsal
    d.polygon(sc(spline([(100, 146), (112, 164), (124, 148)], 6)), fill=(200, 170, 120, 255))
    body = spline([(44, 116), (70, 92), (110, 74), (160, 76), (196, 94), (208, 118), (196, 136), (160, 150), (110, 154), (70, 142), (44, 120)], 14)
    d.polygon(sc(body), fill=CK)
    shade(im, mask_of(blob(120, 140, 70, 14)), CKB, 10)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(10):                                                                     # the wavy lines slanting down
        x0 = 70 + k * 13
        pts = [(x0 + t * 0.5 + math.sin(t * 0.25) * 2, 76 + t) for t in range(0, 60, 4)]
        gd.line(sc(pts), fill=CKD, width=int(1.2 * S))
    im.alpha_composite(clip_to(g, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.polygon(sc(spline([(150, 120), (130, 108), (124, 124)], 6)), fill=(200, 170, 120, 255), outline=OL)
    eye(od, 186, 104, 5, iris=(40, 30, 20, 255))
    od.line(sc([(206, 122), (198, 126)]), fill=OL, width=int(1.0 * S))
    for k in range(5): od.line(sc([(190 + k * 3, 136), (188 + k * 3, 144)]), fill=(200, 190, 160, 255), width=max(1, int(0.6 * S)))    # barbels
    return out


def croaker_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 178), (cx - 18, 212), (cx + 18, 212), (cx, 178)], 6)), fill=(150, 140, 116, 255))
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 14, 82), (cx + s * 40, 104), (cx + s * 14, 104)], 6)), fill=(200, 170, 120, 255))
    body = spline([(cx, 20), (cx + 16, 34), (cx + 24, 80), (cx + 18, 140), (cx + 6, 180), (cx - 6, 180), (cx - 18, 140), (cx - 24, 80), (cx - 16, 34), (cx, 20)], 12)
    d.polygon(sc(body), fill=CK)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.line(sc([(cx, 50), (cx, 170)]), fill=CKD, width=int(2 * S))
    for s in (-1, 1): eye(od, cx + s * 12, 40, 4, iris=(40, 30, 20, 255))
    return out


# ---- the cone snail
CW, CBR, CSF = (240, 232, 214, 255), (120, 70, 40, 255), (200, 140, 120, 255)


def tents(im, body, rnd, n, z=1.0):
    g = new(); gd = ImageDraw.Draw(g)
    m = mask_of(body)
    for k in range(n):
        x, y = rnd.uniform(0, W), rnd.uniform(0, W)
        if m.getpixel((int(x * S), int(y * S))) == 0: continue
        r = rnd.uniform(2.5, 5) * z
        gd.polygon(sc([(x, y - r), (x + r, y + r * 0.7), (x - r, y + r * 0.7)]), fill=CBR)
    im.alpha_composite(g)


def cone_side():
    rnd = random.Random(5601)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(40, 142), (100, 136), (180, 138), (200, 146), (60, 152), (40, 146)], 8)), fill=CSF)   # the foot
    shell = spline([(46, 136), (80, 124), (130, 108), (176, 96), (196, 100), (200, 120), (196, 142), (120, 146), (52, 144), (46, 138)], 14)
    d.polygon(sc(shell), fill=CW)
    tents(im, shell, rnd, 520, 0.6)
    shade(im, mask_of(blob(130, 110, 60, 8)), (255, 250, 240, 255), 8)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(196, 104), (210, 98), (212, 112), (198, 140)]), fill=(220, 210, 190, 255))   # the low spire, end on
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.line(sc(spline([(52, 136), (40, 110), (36, 90)], 6)), fill=CSF, width=int(3 * S))                     # the siphon, up like a snorkel
    od.line(sc(spline([(46, 146), (26, 152), (10, 146)], 6)), fill=(230, 170, 170, 255), width=int(1.4 * S))  # the harpoon proboscis
    od.polygon(sc([(10, 146), (4, 143), (8, 149)]), fill=(250, 250, 250, 255), outline=OL)
    for k in range(2): od.line(sc([(60 + k * 6, 146), (64 + k * 6, 132)]), fill=OL, width=int(0.8 * S))
    od.ellipse(sc([(66, 128), (70, 132)]), fill=OL)
    return out


def cone_top():
    rnd = random.Random(5602)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(blob(cx, 120, 28, 86)), fill=CSF)
    shell = [(cx, 30), (cx + 32, 190), (cx + 26, 200), (cx - 26, 200), (cx - 32, 190)]
    shell = [(cx - 30, 194), (cx - 34, 180), (cx - 6, 34), (cx, 28), (cx + 6, 34), (cx + 34, 180), (cx + 30, 194)]
    d.polygon(sc(shell), fill=CW)
    tents(im, shell, rnd, 700, 0.6)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for r in (6, 12, 18, 24): od.arc(sc([(cx - r, 196 - r * 0.5), (cx + r, 196 + r * 0.5)]), 180, 360, fill=CBR, width=max(1, int(0.8 * S)))
    od.line(sc([(cx, 26), (cx, 12)]), fill=CSF, width=int(3 * S))
    return out


# ---- the sea hare
SH, SHD, SHP, INK = (150, 110, 96, 255), (100, 70, 64, 255), (130, 80, 140, 255), (110, 50, 140, 150)


def hare_side():
    rnd = random.Random(5603)
    im = new(); d = ImageDraw.Draw(im)
    ink = new(); idr = ImageDraw.Draw(ink)
    for k in range(8): idr.ellipse(sc([(20 + k * 6 - 14, 96 + rnd.uniform(-14, 14) - 14), (20 + k * 6 + 14, 110 + rnd.uniform(-14, 14) + 14)]), fill=INK)
    ink = ink.filter(ImageFilter.GaussianBlur(4 * S))
    body = spline([(40, 126), (70, 104), (120, 88), (160, 92), (190, 108), (202, 126), (186, 138), (120, 142), (60, 140), (40, 128)], 14)
    d.polygon(sc(body), fill=SH)
    mottle(im, body, rnd, 300, [(180, 140, 120, 220), (110, 80, 70, 220), (160, 120, 160, 200)], 1.0, 2.2, 0.6)
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(80, 110), (110, 78), (150, 82), (160, 104)], 8)), fill=SHP)           # the wing flaps folded up over the back
    d.line(sc(spline([(84, 108), (112, 84), (150, 86)], 6)), fill=(170, 120, 180, 255), width=int(1.2 * S))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for x0 in (186, 194):                                                                    # the rolled ears, like a hare's
        od.polygon(sc([(x0 - 3, 108), (x0 + 2, 80), (x0 + 6, 82), (x0 + 4, 108)]), fill=SH, outline=OL)
        od.line(sc([(x0 + 1, 104), (x0 + 3, 86)]), fill=SHD, width=int(0.8 * S))
    od.polygon(sc([(200, 124), (214, 130), (200, 132)]), fill=SH, outline=OL)                 # the front tentacle
    eye(od, 184, 116, 2.2, iris=(20, 20, 20, 255))
    ink.alpha_composite(out)
    return ink


def hare_top():
    rnd = random.Random(5604)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    ink = new(); idr = ImageDraw.Draw(ink)
    for k in range(8): idr.ellipse(sc([(cx - 30 + rnd.uniform(-10, 10), 176 + k * 5 - 10), (cx + 30 + rnd.uniform(-10, 10), 196 + k * 5)]), fill=INK)
    ink = ink.filter(ImageFilter.GaussianBlur(4 * S))
    body = spline([(cx, 30), (cx + 22, 60), (cx + 34, 110), (cx + 26, 160), (cx, 182), (cx - 26, 160), (cx - 34, 110), (cx - 22, 60), (cx, 30)], 12)
    d.polygon(sc(body), fill=SH)
    mottle(im, body, rnd, 300, [(180, 140, 120, 220), (110, 80, 70, 220)], 1.0, 2.2, 0.6)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): d.polygon(sc(spline([(cx, 70), (cx + s * 30, 96), (cx + s * 30, 140), (cx, 160)], 10)), fill=SHP)   # the flaps over the back
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.line(sc([(cx, 74), (cx, 156)]), fill=(70, 40, 80, 255), width=int(1.4 * S))
    for s in (-1, 1):
        od.polygon(sc([(cx + s * 8, 46), (cx + s * 14, 18), (cx + s * 18, 22), (cx + s * 12, 48)]), fill=SH, outline=OL)
        eye(od, cx + s * 8, 54, 2, iris=(20, 20, 20, 255))
    ink.alpha_composite(out)
    return ink


# ---- the firefish
FW, FO, FR = (246, 236, 180, 255), (240, 140, 50, 255), (200, 40, 40, 255)


def fire_body(im, body, x_head, x_tail, vertical=False):
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(60):
        t = k / 59.0
        if t < 0.45: col = tuple(int(FW[i] + (FO[i] - FW[i]) * t / 0.45) for i in range(3)) + (255,)
        else: col = tuple(int(FO[i] + (FR[i] - FO[i]) * (t - 0.45) / 0.55) for i in range(3)) + (255,)
        a0 = x_head + (x_tail - x_head) * t; a1 = x_head + (x_tail - x_head) * (t + 1 / 59.0)
        if vertical: gd.rectangle([0, min(a0, a1) * S, W * S, max(a0, a1) * S + S], fill=col)
        else: gd.rectangle([min(a0, a1) * S, 0, max(a0, a1) * S + S, W * S], fill=col)
    im.alpha_composite(clip_to(g, body))


def fire_side():
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(40, 116), (14, 104), (12, 128), (40, 120)], 6)), fill=FR)
    d.polygon(sc(spline([(70, 108), (90, 90), (140, 96), (150, 108)], 8)), fill=(230, 100, 60, 220))     # the soft dorsal behind
    d.polygon(sc(spline([(70, 124), (90, 140), (140, 134), (150, 124)], 8)), fill=(230, 100, 60, 220))
    body = spline([(38, 118), (70, 108), (130, 104), (180, 106), (204, 114), (206, 120), (184, 128), (130, 132), (70, 130), (38, 120)], 14)
    d.polygon(sc(body), fill=FW)
    fire_body(im, body, 206, 38)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.polygon(sc([(156, 107), (165, 40), (168, 41), (164, 107)]), fill=(250, 236, 190, 255), outline=OL)   # the long spine stood up, like a pole
    for k in range(4): od.line(sc([(166 - k * 4, 104), (170 - k * 4, 86 + k * 2)]), fill=(250, 220, 170, 255), width=max(1, int(0.8 * S)))
    eye(od, 192, 114, 4, iris=(30, 40, 90, 255))
    od.line(sc([(204, 118), (198, 121)]), fill=OL, width=int(0.8 * S))
    return out


def fire_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 180), (cx - 14, 214), (cx + 14, 214), (cx, 180)], 6)), fill=FR)
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 7, 60), (cx + s * 24, 76), (cx + s * 7, 76)], 6)), fill=(240, 180, 120, 230))
    body = spline([(cx, 18), (cx + 8, 30), (cx + 10, 80), (cx + 7, 140), (cx + 3, 182), (cx - 3, 182), (cx - 7, 140), (cx - 10, 80), (cx - 8, 30), (cx, 18)], 12)
    d.polygon(sc(body), fill=FW)
    fire_body(im, body, 18, 182, vertical=True)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(cx - 3, 46), (cx + 3, 52)]), fill=(250, 240, 200, 255), outline=OL)            # the spine, seen end on
    for s in (-1, 1): eye(od, cx + s * 6, 30, 3, iris=(30, 40, 90, 255))
    return out


save_all('Fish_Pit_Croaker', croaker_side(), croaker_top())
save_all('Fish_Pit_ConeSnail', cone_side(), cone_top(), flip=True)
save_all('Fish_Pit_SeaHare', hare_side(), hare_top())
save_all('Fish_Pit_Firefish', fire_side(), fire_top())
