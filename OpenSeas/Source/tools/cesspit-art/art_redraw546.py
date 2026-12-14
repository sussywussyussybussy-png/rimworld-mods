# Redraw 546 (14 Dec): two land animals drawn from scratch as sea creatures. The disco-ball dragonfly of the drowned
# rink becomes a flying fish tiled all over in little mirrors, with four long veined fins like a dragonfly's wings; the
# tiller spider monkey of the drowned canal lock becomes a monkey-faced handfish, black and scaled, a crest down its
# back, long arm-fins with webbed fingers (one holding a ladle) and a seahorse's gripping tail round the tiller.
#   python art_redraw546.py <OpenSeas Textures>
import sys, os, math, random, colorsys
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





def hue(h, a=255, s=0.75, v=1.0):
    r, g, b = colorsys.hsv_to_rgb(h % 1.0, s, v)
    return (int(r * 255), int(g * 255), int(b * 255), a)


def nosed(spine, ws, nose=0.14):
    # tubei's widths, with the head end rounded off instead of cut square
    n = len(spine); out = []
    for i in range(n):
        f = i / max(1, n - 1) * (len(ws) - 1); k = min(int(f), len(ws) - 2)
        w = ws[k] + (ws[k + 1] - ws[k]) * (f - k)
        t = i / max(1, n - 1)
        out.append(w * math.sqrt(max(0.0, 1.0 - (1.0 - min(1.0, t / nose)) ** 2)))
    return tube(spine, out)


def side_body(spine, ws):
    top, bot = nosed(spine, ws)
    return top, bot, poly(top, bot)


def top_fish(L, ws, col, cold, fins, rnd, eyes=None, eyecol=(40, 30, 20, 255)):
    """A fish from above, head at the top: a body along the middle with the widths ws, side fins as given."""
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = [(cx, 112 - L / 2 + t * L / 30) for t in range(31)]
    top, bot = nosed(spine, ws, 0.1)
    body = poly(top, bot)
    fl = new(); fd = ImageDraw.Draw(fl)
    for f in fins: fd.polygon(sc(f), fill=cold)
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=col)
    g = new(); ImageDraw.Draw(g).line(sc([(cx, 112 - L / 2), (cx, 112 + L / 2)]), fill=cold, width=int(6 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    if eyes:
        for (x, y, r) in eyes: eye(od, x, y, r, iris=eyecol)
    return out


def glowdot(im, x, y, r, col, blur):
    g = new(); ImageDraw.Draw(g).ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))



def fpoly(base, tip): return list(base) + list(tip)   # a fin: along its base, then back along its edge


def side_fish(spine, ws, col, back, belly, fins, finc, blur=5, nose=0.14):
    """A fish side view, head to the right: fins under the body, the body shaded dark on the back and pale below."""
    im = new()
    top, bot = nosed(spine, ws, nose)
    body = poly(top, bot)
    fl = new(); fd = ImageDraw.Draw(fl)
    for f in fins: fd.polygon(sc(f), fill=finc)
    im.alpha_composite(outlined(fl, 0.9))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=col)
    im.alpha_composite(outlined(b, 1.0))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.line(sc(top), fill=back, width=int(10 * S)); sd.line(sc(bot), fill=belly, width=int(10 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(blur * S)), body))
    return im, top, bot, body


def fin_rays(d, base, tip_pts, col):
    for (a, b) in zip(base, tip_pts):
        d.line(sc([a, b]), fill=col, width=max(1, int(0.5 * S)))




def mirror_tiles(im, body, rnd, x0, x1, y0, y1, step=3.2):
    m = new(); md = ImageDraw.Draw(m)
    y = y0
    while y < y1:
        x = x0 + (rnd.random() * step)
        while x < x1:
            v = rnd.choice([150, 180, 205, 225, 240, 255])
            tint = rnd.choice([(0, 0, 0), (0, 0, 20), (10, 0, 20), (0, 10, 10)])
            md.rectangle(sc([(x, y), (x + step - 0.6, y + step - 0.6)]), fill=(min(255, v + tint[0]), min(255, v + tint[1]), min(255, v + tint[2]), 255))
            x += step
        y += step
    im.alpha_composite(clip_to(m, body))
    gl = new(); gd = ImageDraw.Draw(gl)
    for k in range(10):                                                    # sparkles where the light catches a mirror
        x, y = rnd.uniform(x0, x1), rnd.uniform(y0, y1)
        gd.line(sc([(x - 3, y), (x + 3, y)]), fill=(255, 255, 255, 255), width=max(1, int(0.7 * S)))
        gd.line(sc([(x, y - 3), (x, y + 3)]), fill=(255, 255, 255, 255), width=max(1, int(0.7 * S)))
    im.alpha_composite(clip_to(gl, body))


def dwing(d, base, tip, w, col=(220, 236, 250, 150)):
    """A long veined wing-fin from base to tip, w wide."""
    bx, by = base; tx, ty = tip
    dx, dy = tx - bx, ty - by
    L = math.hypot(dx, dy); ux, uy = dx / L, dy / L; nx, ny = -uy, ux
    pts = []
    for i in range(13):
        t = i / 12.0
        ww = w * (math.sin(math.pi * min(1, t * 1.05)) ** 0.6) * (0.55 + 0.45 * t if t < 0.8 else 1)
        pts.append((bx + ux * L * t + nx * ww, by + uy * L * t + ny * ww))
    for i in range(12, -1, -1):
        t = i / 12.0
        ww = w * 0.55 * (math.sin(math.pi * min(1, t * 1.05)) ** 0.6)
        pts.append((bx + ux * L * t - nx * ww, by + uy * L * t - ny * ww))
    d.polygon(sc(pts), fill=col, outline=(60, 80, 110, 255))
    for k in range(1, 6):                                                  # the veins, and a net of cross-veins
        t = k / 6.0
        d.line(sc([(bx, by), (bx + ux * L * 0.96 + nx * w * (0.7 - k * 0.22), by + uy * L * 0.96 + ny * w * (0.7 - k * 0.22))]), fill=(90, 110, 140, 200), width=max(1, int(0.4 * S)))
    for k in range(1, 9):
        t = k / 9.0
        d.line(sc([(bx + ux * L * t + nx * w * 0.8, by + uy * L * t + ny * w * 0.8), (bx + ux * L * t - nx * w * 0.4, by + uy * L * t - ny * w * 0.4)]), fill=(120, 140, 170, 150), width=max(1, int(0.3 * S)))
    d.ellipse(sc([(bx + ux * L * 0.82 + nx * w * 0.35 - 2, by + uy * L * 0.82 + ny * w * 0.35 - 2), (bx + ux * L * 0.82 + nx * w * 0.35 + 2, by + uy * L * 0.82 + ny * w * 0.35 + 2)]), fill=(250, 250, 255, 255))   # the bright spot near the tip, a mirror


# ---------------- the disco-ball dragonfly, a mirror-scaled flying fish
def disco_side():
    rnd = random.Random(5461)
    spine = [(40 + t * 5.0, 118) for t in range(30)]
    ws = [10, 16, 22, 26, 26, 24, 20]
    wings = new(); wd = ImageDraw.Draw(wings)
    dwing(wd, (150, 112), (96, 40), 9)                                     # the far fore-wing, up and back
    dwing(wd, (120, 116), (60, 52), 8)                                     # the far hind-wing
    im = new(); im.alpha_composite(wings)
    fins = [[(48, 116), (14, 88), (10, 92), (28, 118), (6, 158), (12, 160), (48, 122)],        # the tail, its lower lobe longer, as a flying fish's
            fpoly([(70, 108), (90, 106)], [(86, 96), (74, 98)]),
            fpoly([(70, 128), (92, 128)], [(88, 138), (74, 136)])]
    body, top, bot, poly_ = None, None, None, None
    b, top, bot, body = side_fish(spine, ws, (200, 206, 216, 255), (120, 130, 150, 255), (240, 244, 250, 255), fins, (190, 200, 216, 230), nose=0.2)
    im.alpha_composite(b)
    mirror_tiles(im, body, rnd, 40, 190, 100, 140)
    d = ImageDraw.Draw(im)
    eye(d, 172, 112, 7, iris=(30, 80, 190, 255))                           # the great compound eye, blue
    d.ellipse(sc([(166, 106), (170, 110)]), fill=(200, 230, 255, 255))
    for k in range(6):
        a = k * math.pi / 3
        d.point(sc([(172 + math.cos(a) * 4, 112 + math.sin(a) * 4)]), fill=(120, 170, 240, 255))
    near = new(); nd = ImageDraw.Draw(near)
    dwing(nd, (150, 120), (110, 182), 9, (226, 240, 252, 170))             # the near wings, spread down and back
    dwing(nd, (124, 124), (74, 176), 8, (226, 240, 252, 170))
    im.alpha_composite(near)
    d = ImageDraw.Draw(im)
    d.line(sc([(188, 120), (194, 122)]), fill=OL, width=int(1.2 * S))
    return im


def disco_top():
    rnd = random.Random(5462)
    im = new()
    w = new(); wd = ImageDraw.Draw(w)
    for s in (-1, 1):                                                      # four long wings spread out flat, a dragonfly's
        dwing(wd, (112 + s * 6, 84), (112 + s * 92, 66), 11)
        dwing(wd, (112 + s * 6, 104), (112 + s * 84, 122), 10)
    im.alpha_composite(w)
    fins = [[(112, 170), (92, 204), (98, 206), (112, 186), (130, 214), (134, 210), (114, 170)]]
    b = top_fish(150, [12, 18, 18, 14, 9, 5], (210, 214, 224, 255), (190, 200, 216, 255), fins, rnd, eyes=None)
    im.alpha_composite(b)
    bd = new(); ImageDraw.Draw(bd).ellipse(sc([(100, 40), (124, 186)]), fill=(255, 255, 255, 255))
    body = [(112 + 12 * math.cos(t), 112 + 74 * math.sin(t)) for t in [i * 2 * math.pi / 60 for i in range(60)]]
    mirror_tiles(im, body, rnd, 98, 126, 40, 180, 3.0)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        d.ellipse(sc([(112 + s * 9 - 7, 40), (112 + s * 9 + 7, 54)]), fill=(30, 80, 190, 255), outline=OL)
        d.ellipse(sc([(112 + s * 9 - 3, 42), (112 + s * 9, 46)]), fill=(200, 230, 255, 255))
    return im


# ---------------- the tiller monkeyfish, a monkey-faced handfish
MK, MKL, MKD = (62, 56, 66, 255), (118, 108, 122, 255), (28, 24, 30, 255)
FACE = (214, 176, 150, 255)


def tiller_side():
    rnd = random.Random(5463)
    im = new()
    # the tiller bar, and the tail coiled round it
    d0 = ImageDraw.Draw(im)
    d0.line(sc([(10, 176), (150, 196)]), fill=OL, width=int(6 * S)); d0.line(sc([(10, 176), (150, 196)]), fill=(150, 100, 50, 255), width=int(4 * S))
    d0.ellipse(sc([(140, 188), (156, 204)]), fill=(210, 170, 60, 255), outline=OL)
    tail = spline([(70, 140), (52, 160), (44, 182), (54, 192), (62, 180), (50, 172), (40, 186), (48, 198)], 8)
    tl = new(); td = ImageDraw.Draw(tl)
    for i in range(len(tail) - 1):
        ww = max(1.6, 6 * (1 - i / len(tail)))
        td.line(sc([tail[i], tail[i + 1]]), fill=MK, width=int(ww * 2 * S))
    td.polygon(sc([(48, 198), (36, 206), (46, 210), (56, 204)]), fill=MKL)  # a little fan of a fin at its tip
    im.alpha_composite(outlined(tl, 0.9))
    d = ImageDraw.Draw(im)
    for i in range(2, len(tail) - 2, 3):                                   # the rings of a seahorse's tail
        x, y = tail[i]
        d.arc(sc([(x - 4, y - 4), (x + 4, y + 4)]), 200, 340, fill=MKL, width=max(1, int(0.8 * S)))
    # the far arm-fin, reaching to the cabin range with a ladle
    arm = new(); ad = ImageDraw.Draw(arm)
    ad.line(sc(spline([(140, 112), (168, 92), (184, 70)], 6)), fill=MKD, width=int(5 * S))
    ad.line(sc([(184, 70), (200, 40)]), fill=(170, 170, 176, 255), width=int(2 * S))          # the ladle's handle
    ad.ellipse(sc([(194, 28), (210, 42)]), fill=(180, 180, 190, 255))
    im.alpha_composite(outlined(arm, 0.9))
    d = ImageDraw.Draw(im)
    for k in range(4):                                                     # webbed fingers round the handle
        d.line(sc([(182, 74), (188 + k * 2, 66 - k)]), fill=MKL, width=max(1, int(1.2 * S)))
    # the body: a round pot-bellied handfish, black and scaled, a crest down its back
    spine = [(66 + t * 4.2, 128 - 4 * math.sin(math.pi * t / 29)) for t in range(30)]
    ws = [22, 38, 54, 60, 58, 50, 36]
    fins = [fpoly(spline([(78, 102), (120, 92), (160, 98)], 6), [(160, 80), (140, 70), (110, 72), (84, 88)])]   # the crest
    b, top, bot, body = side_fish(spine, ws, MK, MKD, MKL, fins, (70, 60, 72, 235), nose=0.35)
    im.alpha_composite(b)
    sc_ = new(); sd = ImageDraw.Draw(sc_)
    for k in range(90):
        x, y = rnd.uniform(70, 170), rnd.uniform(96, 156)
        sd.arc(sc([(x - 3, y - 2.4), (x + 3, y + 2.4)]), 20, 160, fill=(130, 120, 136, 220), width=max(1, int(0.6 * S)))
    im.alpha_composite(clip_to(sc_, body))
    d = ImageDraw.Draw(im)
    fin_rays(d, [(88 + k * 10, 96) for k in range(7)], [(88 + k * 10, 78) for k in range(7)], MKL)
    belly = new(); ImageDraw.Draw(belly).ellipse(sc([(90, 126), (160, 162)]), fill=(150, 126, 118, 255))
    im.alpha_composite(clip_to(belly.filter(ImageFilter.GaussianBlur(4 * S)), body))
    d = ImageDraw.Draw(im)
    # the near arm-fin, long and thin, with a webbed hand braced on the tiller
    d.line(sc(spline([(130, 136), (122, 160), (112, 182)], 6)), fill=OL, width=int(6.6 * S))
    d.line(sc(spline([(130, 136), (122, 160), (112, 182)], 6)), fill=MK, width=int(4.6 * S))
    d.polygon(sc([(104, 180), (122, 180), (124, 192), (102, 192)]), fill=MKL, outline=OL)
    for k in range(4): d.line(sc([(106 + k * 5, 182), (105 + k * 5, 192)]), fill=MKD, width=max(1, int(0.6 * S)))
    # the monkey's face on the front of it: pale, round, big eyes, gill slits behind
    d.ellipse(sc([(160, 98), (196, 136)]), fill=FACE, outline=OL)
    eye(d, 172, 112, 4.2, iris=(60, 40, 20, 255)); eye(d, 186, 112, 4.2, iris=(60, 40, 20, 255))
    d.ellipse(sc([(176, 120), (182, 124)]), fill=(150, 110, 90, 255))
    d.arc(sc([(170, 122), (188, 132)]), 20, 160, fill=OL, width=int(1.2 * S))
    for k in range(3): d.arc(sc([(148 + k * 4, 104), (160 + k * 4, 134)]), 120, 240, fill=(20, 18, 22, 255), width=int(1.2 * S))
    return im


def tiller_top():
    rnd = random.Random(5464)
    im = new()
    d = ImageDraw.Draw(im)
    tail = spline([(112, 160), (110, 186), (126, 200), (136, 190), (124, 182), (116, 196)], 8)
    tl = new(); td = ImageDraw.Draw(tl)
    for i in range(len(tail) - 1):
        ww = max(1.6, 6 * (1 - i / len(tail)))
        td.line(sc([tail[i], tail[i + 1]]), fill=MK, width=int(ww * 2 * S))
    im.alpha_composite(outlined(tl, 0.9))
    arms = new(); ad = ImageDraw.Draw(arms)
    for s in (-1, 1):                                                      # the arm-fins out to the sides, webbed hands
        ad.line(sc(spline([(112 + s * 18, 104), (112 + s * 46, 100), (112 + s * 64, 80)], 6)), fill=MK, width=int(5 * S))
        ad.polygon(sc([(112 + s * 58, 70), (112 + s * 74, 66), (112 + s * 74, 82), (112 + s * 60, 86)]), fill=MKL)
    im.alpha_composite(outlined(arms, 0.9))
    b = top_fish(110, [30, 40, 44, 38, 26, 14], MK, (70, 60, 72, 255), [], rnd, eyes=None)
    im.alpha_composite(b)
    d = ImageDraw.Draw(im)
    d.line(sc([(112, 68), (112, 160)]), fill=MKL, width=int(3 * S))         # the crest seen edge on
    for k in range(10): d.line(sc([(108, 72 + k * 9), (116, 72 + k * 9)]), fill=MKD, width=max(1, int(0.7 * S)))
    d.ellipse(sc([(96, 50), (128, 76)]), fill=FACE, outline=OL)
    eye(d, 104, 60, 3.4, iris=(60, 40, 20, 255)); eye(d, 120, 60, 3.4, iris=(60, 40, 20, 255))
    d.line(sc([(60, 62), (52, 40)]), fill=(170, 170, 176, 255), width=int(2 * S))     # the ladle, held out to one side
    d.ellipse(sc([(44, 30), (58, 42)]), fill=(180, 180, 190, 255), outline=OL)
    return im


save_all('Fish_Pit_DiscoBallJelly', disco_side(), disco_top())
save_all('Fish_Pit_TillerCuttle', tiller_side(), tiller_top())
print('ok')
