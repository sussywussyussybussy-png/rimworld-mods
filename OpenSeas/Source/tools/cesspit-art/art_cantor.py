# The Cantor (Design/PitLeviathans.md, the bone choir's leviathan, 14 Dec).
#   Fish_Pit_Cantor     a pale fish as long as the choir: ivory skin thin enough to see the ribs through, a great head with
#                       a throat that swells below it in pleats like an organ's bellows, a small eye with a violet iris,
#                       and down its back a row of hollow bone spines standing up like organ pipes, tallest at the head,
#                       each open at the top and cut with a mouth; a long tapering tail; side on, and from above
#   Cesspit/PitCantorPipe.png  its trophy: one of the pipes upright on a black plinth, ringed like a reed, humming
#   python art_cantor.py "<mod>/Textures/OpenSeas"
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


IV, IVD, IVL, RIB = (228, 220, 198, 255), (170, 158, 132, 255), (248, 244, 230, 255), (186, 172, 146, 255)
HUM = (190, 170, 255)


def pipe(d, x, y, h, w):
    # a bone pipe standing on the back at (x, y), h tall
    d.rectangle(sc([(x - w / 2, y - h), (x + w / 2, y)]), fill=IV, outline=OL, width=int(0.8 * S))
    d.line(sc([(x - w / 2 + 1, y - h + 1), (x - w / 2 + 1, y - 1)]), fill=IVL, width=int(0.9 * S))
    d.line(sc([(x + w / 2 - 1.2, y - h + 1), (x + w / 2 - 1.2, y - 1)]), fill=IVD, width=int(0.9 * S))
    for k in range(int(h / 6)):
        yy = y - 4 - k * 6
        d.line(sc([(x - w / 2, yy), (x + w / 2, yy)]), fill=IVD, width=int(0.5 * S))
    d.ellipse(sc([(x - w / 2, y - h - 1.6), (x + w / 2, y - h + 1.6)]), fill=(40, 34, 40, 255), outline=OL, width=int(0.6 * S))
    my = y - min(h * 0.3, 9)
    d.polygon(sc([(x - w / 2 + 0.6, my - 2), (x + w / 2 - 0.6, my - 2), (x + w / 2 - 0.6, my + 1), (x, my - 0.5), (x - w / 2 + 0.6, my + 1)]), fill=(40, 34, 40, 255))


def cantor_side():
    rnd = random.Random(1401)
    im = new()
    spine = [(14 + t * 1.9, 120 - 6 * math.sin(t / 100.0 * math.pi) + (0 if t < 70 else (t - 70) * 0.05)) for t in range(101)]
    ws = [2, 6, 14, 24, 34, 40, 46, 52, 56, 58, 54, 40, 16]
    top, bot = tubei(spine, ws)
    body = poly(top, bot)
    bm = mask_of(body)
    def back(x):
        for y in range(0, W * S, S):
            if bm.getpixel((int(x * S), y)) > 128: return y / float(S)
        return 112
    # the pipes go behind the body: drawn first on their own layer, rooted in the back
    pl = new(); pd = ImageDraw.Draw(pl)
    for k in range(10):
        x = 166 - k * 13
        pipe(pd, x, back(x) + 5, 42 - k * 3.0, 8.0 - k * 0.35)
    gl = glow_of(pl, HUM + (255,), 6, 0.6)
    im.alpha_composite(gl)
    im.alpha_composite(pl)
    lay = new(); d = ImageDraw.Draw(lay)
    d.polygon(sc(spline([(spine[0][0] + 2, spine[0][1]), (spine[0][0] - 10, spine[0][1] - 10), (spine[0][0] - 6, spine[0][1]), (spine[0][0] - 10, spine[0][1] + 10)], 5)), fill=IVD)
    d.polygon(sc(body), fill=IV)
    hx, hy = spine[-1]
    hx -= 4
    throat = spline([(hx - 50, hy + 14), (hx - 40, hy + 38), (hx - 20, hy + 44), (hx - 8, hy + 30), (hx - 4, hy + 16)], 8)
    d.polygon(sc(throat), fill=(236, 214, 206, 255))
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(12):                                                                                 # the ribs, through the skin
        i = 30 + k * 4
        if i >= len(spine) - 8: break
        x0, y0 = top[i]; x1, y1 = bot[i]
        gd.line(sc(spline([(x0 + 2, y0 + 4), ((x0 + x1) / 2 + 5, (y0 + y1) / 2), (x1 + 2, y1 - 3)], 6)), fill=RIB[:3] + (200,), width=int(1.6 * S))
    gd.line(sc(spline([top[i] for i in range(10, 95, 5)], 4)), fill=IVD[:3] + (150,), width=int(2.2 * S))   # the backbone
    gd.polygon(sc(spline([b for b in bot[20:96:5]] + [(hx - 20, hy), (spine[30][0], spine[30][1])], 4)), fill=IVL[:3] + (120,))
    lay.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1.2 * S)), body))
    t2 = new(); td = ImageDraw.Draw(t2)
    for k in range(7):                                                                                  # the bellows pleats
        x = hx - 46 + k * 6.5
        td.line(sc([(x, hy + 16), (x + 3, hy + 40 - abs(k - 3) * 2)]), fill=(200, 168, 160, 255), width=int(1.1 * S))
    lay.alpha_composite(clip_to(t2, throat))
    out = outlined(lay, 1.2)
    od = ImageDraw.Draw(out)
    od.line(sc(spline([(hx + 1, hy + 4), (hx - 14, hy + 9), (hx - 30, hy + 10)], 6)), fill=OL, width=int(1.4 * S))   # the mouth
    eye(od, hx - 18, hy - 8, 4.2, iris=(120, 90, 200, 255))
    im.alpha_composite(out)
    return im


def cantor_top():
    im = new()
    cx = 112
    spine = [(cx + math.sin(t * 0.05) * 3, 210 - t * 1.95) for t in range(101)]
    ws = [2, 6, 12, 18, 24, 28, 32, 36, 40, 42, 38, 28, 10]
    top, bot = tubei(spine, ws)
    body = poly(top, bot)
    lay = new(); d = ImageDraw.Draw(lay)
    tx, ty = spine[0]
    d.polygon(sc([(tx, ty - 4), (tx - 10, ty + 10), (tx, ty + 4), (tx + 10, ty + 10)]), fill=IVD)
    hx, hy = spine[-1]
    hy += 4
    for s in (-1, 1):
        d.polygon(sc(spline([(hx + s * 10, hy + 12), (hx + s * 30, hy + 28), (hx + s * 28, hy + 46), (hx + s * 14, hy + 50)], 6)), fill=(236, 214, 206, 255))
    d.polygon(sc(body), fill=IV)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(14):
        i = 26 + k * 4
        if i >= len(spine) - 8: break
        x0, y0 = top[i]; x1, y1 = bot[i]
        gd.line(sc(spline([(x0, y0), ((x0 + x1) / 2, (y0 + y1) / 2 + 4), (x1, y1)], 6)), fill=RIB[:3] + (190,), width=int(1.4 * S))
    lay.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1.0 * S)), body))
    out = outlined(lay, 1.2)
    od = ImageDraw.Draw(out)
    pl = new(); pd = ImageDraw.Draw(pl)
    for k in range(10):                                                                                 # the pipes, from above: open tops
        i = int((0.82 - k * 0.07) * 100)
        x, y = spine[i]
        r = 4.6 - k * 0.2
        pd.ellipse(sc([(x - r - 1, y - r - 1), (x + r + 1, y + r + 1)]), fill=OL)
        pd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=IVL)
        pd.ellipse(sc([(x - r * 0.55, y - r * 0.55), (x + r * 0.55, y + r * 0.55)]), fill=(40, 34, 40, 255))
    out.alpha_composite(glow_of(pl, HUM + (255,), 5, 0.5))
    out.alpha_composite(pl)
    for s in (-1, 1): eye(od, hx + s * 12, hy + 12, 3.6, iris=(120, 90, 200, 255))
    return out


def pipe_trophy():
    R = 128
    im = Image.new('RGBA', (R * S, R * S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(30, 100), (98, 114)]), radius=3 * S, fill=(40, 30, 26, 255), outline=OL, width=int(1.2 * S))
    d.line(sc([(34, 103), (94, 103)]), fill=(70, 56, 46, 255), width=int(1.2 * S))
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    gd.rectangle(sc([(55, 12), (73, 100)]), fill=IV, outline=OL, width=int(1.1 * S))
    gd.rectangle(sc([(57, 14), (61, 98)]), fill=IVL)
    gd.rectangle(sc([(68, 14), (71, 98)]), fill=IVD)
    for k in range(12):
        y = 20 + k * 6.8
        gd.line(sc([(55, y), (73, y + 0.6)]), fill=IVD, width=int(0.9 * S))
        gd.line(sc([(55, y - 1.1), (73, y - 0.5)]), fill=IVL, width=int(0.5 * S))
    gd.ellipse(sc([(55, 8), (73, 16)]), fill=(40, 34, 40, 255), outline=OL, width=int(1.0 * S))
    gd.polygon(sc([(57, 82), (71, 82), (71, 88), (64, 85), (57, 88)]), fill=(40, 34, 40, 255), outline=OL)
    im.alpha_composite(glow_of(g, HUM + (255,), 4, 0.5))
    im.alpha_composite(g)
    return im.resize((R, R), Image.LANCZOS)


save_all('Fish_Pit_Cantor', cantor_side(), cantor_top())
pipe_trophy().save(os.path.join(T, 'Cesspit', 'PitCantorPipe.png'))
print('ok')
