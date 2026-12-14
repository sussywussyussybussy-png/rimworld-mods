# THE CLEARBLOOD (PitClearblood.cs): the brinicle field's leviathan, a crocodile icefish the size of a whale: long
# flat crocodile jaws, a body as white and clear as frosted glass with its bones showing through (the backbone, the
# ribs, the gill arches, the slow pale heart), a tall dark spiny first dorsal, a long low second dorsal and anal fin,
# great fan pectorals, silver eyes; its jaw (a crocodile's jaw of clear bone on two iron trestles, frost on its teeth),
# and its two dishes, clearblood sashimi and salt-baked clearblood.
#   python art_clearblood.py <OpenSeas Textures>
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


def lerpc(a, b, t): return tuple(int(a[k] + (b[k] - a[k]) * t) for k in range(3)) + (255,)



# ---- the Vesper
MAN, MANL, MAND = (74, 20, 30, 255), (132, 44, 56, 255), (34, 10, 16, 255)
WEB, WEBL = (42, 12, 20, 255), (96, 30, 42, 255)
SPN, TIPB, LITE = (236, 226, 220, 255), (14, 10, 12, 255), (110, 170, 255)


GL, GLL, GLD = (222, 234, 242, 225), (248, 252, 255, 240), (168, 190, 206, 230)
BONE = (128, 156, 184, 220)
FINC = (228, 238, 246, 195)
DARKFIN = (84, 92, 104, 235)


def bones(d, spine, top, bot, n0, n1, step):
    d.line(sc(spine[n0:n1]), fill=BONE, width=int(1.6 * S))                                                # the backbone
    for i in range(n0, n1, step):                                                                          # vertebrae and ribs
        x, y = spine[i]
        d.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=BONE)
        tx, ty = top[i]; bx, by = bot[i]
        d.line(sc([(x, y), (x + (tx - x) * 0.75 - 1.5, y + (ty - y) * 0.75)]), fill=BONE[:3] + (130,), width=int(0.7 * S))
        d.line(sc([(x, y), (x + (bx - x) * 0.8 - 2, y + (by - y) * 0.8)]), fill=BONE[:3] + (150,), width=int(0.8 * S))


def clear_side():
    im = new()
    spine = spline([(14, 116), (40, 114), (72, 110), (104, 108), (136, 108), (160, 110), (186, 112), (214, 114)], 10)
    ws = [11, 22, 36, 41, 37, 28, 15, 6]
    top, bot = tubei(spine, ws)
    body = poly(top, bot)
    n = len(spine)
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc([(16, 112), (2, 96), (6, 116), (2, 136), (16, 120)]), fill=FINC)                         # the tail, cut square
    for k in range(5): fd.line(sc([(15, 114 + (k - 2) * 1.5), (4, 98 + k * 9)]), fill=BONE, width=int(0.5 * S))
    d1, d2 = int(n * 0.52), int(n * 0.64)                                                                   # the tall dark first dorsal
    fd.polygon(sc([top[d1], (top[d1][0] + 4, top[d1][1] - 26), (top[d1 + 4][0] + 6, top[d1 + 4][1] - 22), top[d2]]), fill=DARKFIN)
    for k in range(5):
        i = d1 + k * (d2 - d1) // 5
        fd.line(sc([top[i], (top[i][0] + 4, top[i][1] - 25 + k * 2)]), fill=(40, 44, 52, 255), width=int(0.9 * S))
    a0, a1 = int(n * 0.14), int(n * 0.48)                                                                   # the long low second dorsal and anal
    hgt = lambda i: 1.5 + 5.5 * math.sin(math.pi * (i - a0) / float(a1 - a0)) ** 0.7
    fd.polygon(sc(top[a0:a1] + [(top[i][0] - 3, top[i][1] - hgt(i)) for i in range(a1 - 1, a0 - 1, -1)]), fill=FINC)
    fd.polygon(sc(bot[a0:a1] + [(bot[i][0] - 3, bot[i][1] + hgt(i)) for i in range(a1 - 1, a0 - 1, -1)]), fill=FINC)
    for i in range(a0 + 2, a1 - 1, 3):
        fd.line(sc([top[i], (top[i][0] - 3, top[i][1] - hgt(i))]), fill=BONE, width=int(0.5 * S))
        fd.line(sc([bot[i], (bot[i][0] - 3, bot[i][1] + hgt(i))]), fill=BONE, width=int(0.5 * S))
    im.alpha_composite(outlined(fl, 0.7))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=GL)
    tone = new(); td = ImageDraw.Draw(tone)                                                                 # frost on the back, clear below
    td.line(sc([(p[0], p[1] + 2) for p in top]), fill=GLL, width=int(6 * S))
    td.line(sc([(p[0], p[1] - 3) for p in bot]), fill=GLD[:3] + (150,), width=int(5 * S))
    im.alpha_composite(clip_to(tone.filter(ImageFilter.GaussianBlur(2.2 * S)), body))
    bl = new(); bd = ImageDraw.Draw(bl)
    bones(bd, spine, top, bot, 4, int(n * 0.62), 4)
    for k in range(4):                                                                                      # the gill arches
        x = 150 - k * 3.2
        bd.arc(sc([(x - 6, 100), (x + 6, 122)]), 100, 260, fill=BONE, width=int(1.0 * S))
    hb = new(); hd = ImageDraw.Draw(hb)                                                                     # the slow pale heart
    hd.ellipse(sc([(132, 114), (146, 124)]), fill=(236, 220, 226, 200))
    bl.alpha_composite(hb.filter(ImageFilter.GaussianBlur(1.2 * S)))
    im.alpha_composite(clip_to(bl, body))
    # the long flat crocodile jaws: the upper a flat blade out to the snout, the lower under it, the mouth's line
    jaw = spline([(156, 104), (184, 104), (206, 106), (222, 110), (220, 114), (200, 114), (176, 114), (156, 116)], 6)
    low = spline([(156, 116), (180, 117), (204, 117), (218, 116), (214, 121), (190, 123), (166, 124), (152, 122)], 6)
    d = ImageDraw.Draw(im)
    d.polygon(sc(low), fill=GL); d.polygon(sc(jaw), fill=GL)
    jt = new(); jd = ImageDraw.Draw(jt)
    jd.line(sc(jaw[:len(jaw) // 2]), fill=GLL, width=int(2 * S))
    im.alpha_composite(clip_to(jt.filter(ImageFilter.GaussianBlur(1 * S)), jaw))
    fl2 = new(); f2 = ImageDraw.Draw(fl2)                                                                   # the great fan pectoral
    fan = [(148, 116)] + [(148 - 24 * math.cos(math.radians(a)), 116 + 22 * math.sin(math.radians(a))) for a in range(-10, 75, 8)]
    f2.polygon(sc(fan), fill=FINC)
    for p_ in fan[1::2]: f2.line(sc([(148, 116), p_]), fill=BONE, width=int(0.6 * S))
    out = outlined(im, 1.0)
    out.alpha_composite(outlined(fl2, 0.6))
    od = ImageDraw.Draw(out)
    od.line(sc([(160, 115.5), (217, 115.5)]), fill=(70, 84, 98, 255), width=int(0.9 * S))                   # the mouth's line
    for k in range(10):
        x = 166 + k * 5
        od.line(sc([(x, 115), (x + 0.5, 117.2)]), fill=(250, 252, 255, 255), width=max(1, int(0.5 * S)))
    eye(od, 168, 106, 3.4, iris=(30, 40, 52, 255))
    od.ellipse(sc([(165.6, 103.6), (170.4, 108.4)]), outline=(200, 210, 220, 255), width=int(0.6 * S))
    fr = new(); frd = ImageDraw.Draw(fr)                                                                    # frost crystals on its back
    rnd = random.Random(5401)
    for k in range(22):
        i = rnd.randrange(int(n * 0.1), int(n * 0.9)); x, y = top[i]; y += rnd.uniform(1, 5)
        frd.line(sc([(x - 1.2, y), (x + 1.2, y)]), fill=(255, 255, 255, 230), width=max(1, int(0.4 * S)))
        frd.line(sc([(x, y - 1.2), (x, y + 1.2)]), fill=(255, 255, 255, 230), width=max(1, int(0.4 * S)))
    out.alpha_composite(fr)
    return out


def clear_top():
    im = new()
    cx = 112
    spine = spline([(cx, 8), (cx, 40), (cx, 70), (cx + 1, 110), (cx - 1, 150), (cx, 186), (cx, 206)], 10)
    top, bot = tubei(spine, [10, 26, 36, 38, 28, 16, 8])
    body = poly(top, bot)
    n = len(spine)
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc([(cx - 4, 204), (cx - 14, 220), (cx + 14, 220), (cx + 4, 204)]), fill=FINC)               # the tail
    for s in (-1, 1):                                                                                       # the great fan pectorals
        fan = [(cx + s * 16, 76)] + [(cx + s * (16 + 34 * math.cos(math.radians(a))), 76 + 30 * math.sin(math.radians(a))) for a in range(-30, 70, 10)]
        fd.polygon(sc(fan), fill=FINC)
        for p_ in fan[1::2]: fd.line(sc([fan[0], p_]), fill=BONE, width=int(0.6 * S))
    fd.polygon(sc([(cx - 3, 92), (cx, 74), (cx + 3, 92), (cx + 2, 110), (cx - 2, 110)]), fill=DARKFIN)      # the dark dorsal, edge on
    im.alpha_composite(outlined(fl, 0.7))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=GL)
    tone = new(); td = ImageDraw.Draw(tone)
    for side in (top, bot): td.line(sc(side), fill=GLD[:3] + (170,), width=int(4 * S))
    td.line(sc(spine), fill=GLL, width=int(8 * S))
    im.alpha_composite(clip_to(tone.filter(ImageFilter.GaussianBlur(2.4 * S)), body))
    bl = new(); bd = ImageDraw.Draw(bl)
    bd.line(sc(spine[int(n * 0.28):int(n * 0.96)]), fill=BONE, width=int(1.8 * S))
    for i in range(int(n * 0.3), int(n * 0.8), 4):
        x, y = spine[i]
        bd.line(sc([(x - (x - top[i][0]) * 0.8, y + 3), (x, y), (x - (x - bot[i][0]) * 0.8, y + 3)]), fill=BONE[:3] + (140,), width=int(0.8 * S))
    im.alpha_composite(clip_to(bl, body))
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(cx - 14, 52), (cx - 10, 26), (cx - 6, 6), (cx, 0), (cx + 6, 6), (cx + 10, 26), (cx + 14, 52)], 6)), fill=GL)   # the flat snout
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.line(sc([(cx, 4), (cx, 40)]), fill=GLD, width=int(1.0 * S))
    for s in (-1, 1): eye(od, cx + s * 11, 50, 3.0, iris=(30, 40, 52, 255))
    return out


def jaw_trophy():
    R = 128
    im = Image.new('RGBA', (R * S, R * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(8, 96), (120, 116)]), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2.5 * S)))
    d = ImageDraw.Draw(im)
    for x in (30, 92):                                                                                      # the iron trestles
        d.polygon(sc([(x - 10, 110), (x - 2, 72), (x + 2, 72), (x + 10, 110)]), fill=(60, 60, 66, 255), outline=OL)
        d.polygon(sc([(x - 5, 110), (x, 82), (x + 5, 110)]), fill=(0, 0, 0, 0))
        d.line(sc([(x - 7, 74), (x + 7, 74)]), fill=OL, width=int(2.4 * S))
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0)); ld = ImageDraw.Draw(lay)
    jaw = spline([(8, 66), (40, 70), (80, 70), (118, 64), (122, 70), (90, 80), (50, 82), (12, 78), (8, 66)], 8)
    ld.polygon(sc(jaw), fill=(214, 230, 242, 190))
    tone = Image.new('RGBA', im.size, (0, 0, 0, 0)); td = ImageDraw.Draw(tone)
    td.line(sc([(12, 70), (60, 73), (116, 67)]), fill=(255, 255, 255, 230), width=int(2.4 * S))
    td.line(sc([(20, 78), (70, 79), (112, 72)]), fill=(150, 180, 204, 200), width=int(2.4 * S))
    tone = tone.filter(ImageFilter.GaussianBlur(1.2 * S))
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).polygon(sc(jaw), fill=255)
    tone.putalpha(ImageChops.multiply(tone.split()[3], m)); lay.alpha_composite(tone)
    ld = ImageDraw.Draw(lay)
    for k in range(16):                                                                                     # the teeth, and frost on them
        x = 14 + k * 6.6; y = 67.5 + abs(k - 8) * -0.25 + (0 if k < 15 else -2)
        ld.polygon(sc([(x - 1.4, y + 1), (x, y - 5), (x + 1.4, y + 1)]), fill=(240, 248, 255, 240))
        if k % 3 == 0:
            ld.line(sc([(x - 2, y - 6), (x + 2, y - 8)]), fill=(255, 255, 255, 230), width=max(1, int(0.4 * S)))
            ld.line(sc([(x, y - 9), (x, y - 5)]), fill=(255, 255, 255, 230), width=max(1, int(0.4 * S)))
    lay = outlined(lay, 1.0)
    im.alpha_composite(lay)
    return im.resize((R, R), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def clear_sashimi():
    rnd = random.Random(5402)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(10, 30), (120, 120)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(8, 24), (120, 112)]), fill=(240, 242, 246, 255), outline=OL, width=int(1.3 * S))        # a white plate
    d.ellipse(sc([(16, 32), (112, 104)]), fill=(250, 251, 252, 255))
    for r in (40, 30, 20):                                                                                  # its blue pattern, showing through
        d.ellipse(sc([(64 - r, 68 - r * 0.8), (64 + r, 68 + r * 0.8)]), outline=(90, 120, 190, 255), width=int(1.2 * S))
    for k in range(12):
        a = k * math.pi / 6
        d.ellipse(sc([(64 + math.cos(a) * 35 - 2, 68 + math.sin(a) * 28 - 2), (64 + math.cos(a) * 35 + 2, 68 + math.sin(a) * 28 + 2)]), fill=(90, 120, 190, 255))
    for ring, (rr, cnt) in enumerate([(30, 11), (16, 7)]):                                                  # clear slices in circles, overlapping
        for k in range(cnt):
            a = k * 2 * math.pi / cnt + ring * 0.3
            x, y = 64 + math.cos(a) * rr, 68 + math.sin(a) * rr * 0.8
            sl = dnew(); sd = ImageDraw.Draw(sl)
            pts = blob(x, y, 11, 7, 40)
            pts = [(x + (px - x) * math.cos(a) - (py - y) * math.sin(a) * 0.9, y + (px - x) * math.sin(a) * 0.8 + (py - y) * math.cos(a)) for px, py in pts]
            sd.polygon(sc(pts), fill=(226, 234, 242, 175), outline=(150, 170, 190, 255))
            sd.line(sc(pts[5:16]), fill=(255, 255, 255, 255), width=int(1.4 * S))
            im.alpha_composite(sl)
    d = ImageDraw.Draw(im)
    for k in range(18):                                                                                     # grains of brine salt
        x, y = 64 + rnd.uniform(-34, 34), 68 + rnd.uniform(-26, 26)
        d.rectangle(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=(255, 255, 255, 255), outline=(170, 180, 190, 255))
    dsave(im, 'SignatureClearblood')


def salt_baked():
    rnd = random.Random(5403)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).rectangle(sc([(10, 34), (122, 118)]), fill=(20, 16, 14, 100)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2.5 * S)))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(8, 28), (120, 112)]), radius=8 * S, fill=(150, 108, 70, 255), outline=OL, width=int(1.4 * S))   # a board
    for k in range(5): d.line(sc([(14, 38 + k * 16), (114, 40 + k * 16)]), fill=(126, 88, 56, 255), width=int(0.8 * S))
    crust = spline([(18, 70), (24, 46), (60, 38), (102, 44), (112, 70), (104, 96), (60, 104), (24, 96), (18, 70)], 8)
    d.polygon(sc(crust), fill=(236, 232, 222, 255), outline=OL)                                             # the salt crust
    for k in range(60):
        x, y = rnd.uniform(22, 108), rnd.uniform(42, 100)
        d.point((x * S, y * S), fill=(200, 196, 186, 255))
    opening = spline([(40, 68), (50, 52), (76, 50), (94, 62), (88, 82), (60, 88), (42, 80), (40, 68)], 8)
    d.polygon(sc(opening), fill=(250, 250, 246, 255), outline=(150, 140, 126, 255))                        # cracked open: the flesh, white
    for k in range(9):                                                                                      # great soft flakes
        x, y = 48 + (k % 3) * 14 + rnd.uniform(-2, 2), 58 + (k // 3) * 9 + rnd.uniform(-2, 2)
        d.arc(sc([(x - 7, y - 4), (x + 7, y + 4)]), 200, 340, fill=(214, 212, 204, 255), width=int(0.8 * S))
    for k in range(7):                                                                                      # broken pieces of crust
        x, y = rnd.uniform(26, 104), rnd.choice([rnd.uniform(40, 48), rnd.uniform(94, 102)])
        d.polygon(sc([(x, y), (x + 6, y + 1), (x + 4, y + 5), (x - 1, y + 4)]), fill=(232, 228, 218, 255), outline=OL)
    st = dnew(); ImageDraw.Draw(st).ellipse(sc([(50, 34), (90, 64)]), fill=(255, 255, 255, 90))
    im.alpha_composite(st.filter(ImageFilter.GaussianBlur(5 * S)))                                          # the steam
    dsave(im, 'SignatureClearbloodSalt')


save_all('Fish_Pit_Clearblood', clear_side(), clear_top())
jaw_trophy().save(os.path.join(T, 'Cesspit', 'PitClearbloodJaw.png'))
clear_sashimi()
salt_baked()
