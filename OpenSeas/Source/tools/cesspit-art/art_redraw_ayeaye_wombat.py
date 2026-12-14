# Redraws (14 Dec): two of the dullest drawings in the cesspit, done again.
#   Fish_Pit_Lighteater   the light-eater aye-aye of the glass garden: shaggy black-brown, a great bottlebrush tail, huge
#                         bat ears, enormous round orange eyes in a pale face, and its one long bony twig of a finger
#                         stretched out to tap a glowing flower; side on, and from above
#   Fish_Pit_BenchSnail   the park-bench wombat of the drowned park: broad and square and low, its green-brown fur in
#                         straight pale slats with dark gaps between like a park bench, little round ears, a broad bare
#                         nose, and a brass plaque on its rump; side on, and from above
#   python art_redraw_ayeaye_wombat.py "<mod>/Textures/OpenSeas"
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



# ---- the light-eater aye-aye
AF, AFD, AFL, FACE, EYE = (58, 48, 44, 255), (32, 26, 24, 255), (98, 84, 74, 255), (196, 180, 156, 255), (240, 150, 40, 255)
GLOW = (140, 220, 255, 255)


def shag(d, rnd, pts_fn, n, col, ln):
    for k in range(n):
        x, y, a = pts_fn(rnd)
        d.line(sc([(x, y), (x + math.cos(a) * ln, y + math.sin(a) * ln)]), fill=col, width=max(1, int(1.0 * S)))


def ayeaye_side():
    rnd = random.Random(7401)
    im = new(); d = ImageDraw.Draw(im)
    # the bottlebrush tail, up and back
    tail = spline([(70, 120), (44, 96), (30, 60), (40, 28)], 12)
    for k, (x, y) in enumerate(tail):
        r = 10 + 6 * math.sin(k / len(tail) * 3.1)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=AFD)
    for k in range(160):
        x, y = tail[rnd.randrange(len(tail))]
        a = rnd.uniform(0, 6.283); ln = rnd.uniform(8, 16)
        d.line(sc([(x, y), (x + math.cos(a) * ln, y + math.sin(a) * ln)]), fill=AFD if k % 3 else AF, width=int(1.4 * S))
    # the hind leg and the body, hunched
    d.polygon(sc(spline([(84, 130), (76, 164), (92, 172), (104, 140)], 6)), fill=AFD)
    body = spline([(70, 124), (82, 96), (120, 86), (150, 96), (164, 118), (154, 140), (118, 148), (84, 142), (70, 126)], 14)
    d.polygon(sc(body), fill=AF)
    shade(im, mask_of(blob(116, 94, 34, 8)), AFL, 6)
    d = ImageDraw.Draw(im)
    shag(d, rnd, lambda r: (r.uniform(76, 158), r.uniform(92, 144), r.uniform(1.6, 2.6)), 120, AFD, 6)
    shag(d, rnd, lambda r: (r.uniform(80, 150), r.uniform(84, 96), r.uniform(-2.8, -0.4)), 40, AFL, 7)      # guard hairs up
    # the arm reaching forward, and the long bony finger
    d.line(sc(spline([(150, 132), (172, 146), (194, 150)], 6)), fill=AFD, width=int(6 * S))
    d.line(sc(spline([(194, 150), (202, 146), (206, 136)], 6)), fill=(120, 100, 86, 255), width=int(1.6 * S))
    d.ellipse(sc([(203, 133), (209, 139)]), fill=(140, 118, 100, 255))
    d.polygon(sc(spline([(150, 140), (146, 170), (162, 174), (164, 146)], 6)), fill=AFD)
    # the head: pale face, huge ears
    d.polygon(sc(spline([(150, 84), (156, 40), (176, 30), (184, 50), (174, 86)], 10)), fill=AFD)                 # the far ear
    d.polygon(sc(spline([(160, 90), (174, 52), (196, 44), (202, 66), (184, 96)], 10)), fill=(70, 58, 54, 255))   # the near ear
    d.polygon(sc(spline([(176, 62), (190, 54), (196, 68), (184, 86)], 8)), fill=(120, 96, 92, 255))
    head = spline([(152, 104), (160, 86), (184, 80), (204, 92), (212, 110), (200, 124), (174, 126), (156, 118), (152, 106)], 12)
    d.polygon(sc(head), fill=FACE)
    d.polygon(sc(spline([(152, 104), (160, 86), (176, 84), (168, 104), (160, 120), (152, 106)], 8)), fill=AFL)
    # the flower it is tapping, glowing
    fl = new(); fd = ImageDraw.Draw(fl)
    for k in range(5):
        a = k * 1.2566
        fd.ellipse(sc([(208 + math.cos(a) * 5 - 3.5, 124 + math.sin(a) * 5 - 3.5), (208 + math.cos(a) * 5 + 3.5, 124 + math.sin(a) * 5 + 3.5)]), fill=GLOW)
    fd.line(sc([(210, 130), (216, 170)]), fill=(80, 140, 100, 255), width=int(1.4 * S))
    im.alpha_composite(glow_of(fl, GLOW, 6, 1.4))
    im.alpha_composite(fl)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(184, 92), (204, 112)]), fill=OL)                                                             # the huge eye
    od.ellipse(sc([(186, 94), (202, 110)]), fill=EYE)
    od.ellipse(sc([(191, 98), (199, 106)]), fill=(20, 12, 8, 255))
    od.ellipse(sc([(188, 96), (192, 100)]), fill=(255, 255, 255, 230))
    od.ellipse(sc([(208, 110), (214, 116)]), fill=(150, 110, 110, 255))                                          # the nose
    return out


def ayeaye_top():
    rnd = random.Random(7402)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    tail = spline([(cx, 150), (cx - 8, 180), (cx + 6, 206), (cx, 222)], 10)
    for k, (x, y) in enumerate(tail):
        r = 10 + 5 * math.sin(k / len(tail) * 3.1)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=AFD)
    for k in range(120):
        x, y = tail[rnd.randrange(len(tail))]
        a = rnd.uniform(0, 6.283); ln = rnd.uniform(6, 12)
        d.line(sc([(x, y), (x + math.cos(a) * ln, y + math.sin(a) * ln)]), fill=AFD, width=int(1.4 * S))
    for s in (-1, 1):                                                                                           # legs splayed
        d.line(sc([(cx + s * 14, 130), (cx + s * 32, 150)]), fill=AFD, width=int(7 * S))
        d.line(sc([(cx + s * 14, 90), (cx + s * 30, 76)]), fill=AFD, width=int(6 * S))
    d.line(sc(spline([(cx + 30, 76), (cx + 34, 54), (cx + 30, 30)], 6)), fill=(120, 100, 86, 255), width=int(1.6 * S))   # the finger, forward
    body = spline([(cx, 64), (cx + 22, 80), (cx + 26, 116), (cx + 18, 148), (cx, 156), (cx - 18, 148), (cx - 26, 116), (cx - 22, 80), (cx, 64)], 12)
    d.polygon(sc(body), fill=AF)
    d = ImageDraw.Draw(im)
    shag(d, rnd, lambda r: (cx + r.uniform(-20, 20), r.uniform(70, 150), r.uniform(1.2, 1.9) * (1 if r.random() < 0.5 else -1) + 3.14 * (r.random() < 0.5)), 100, AFD, 6)
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 8, 60), (cx + s * 40, 30), (cx + s * 44, 52), (cx + s * 16, 70)], 8)), fill=(70, 58, 54, 255))
    head = blob(cx, 54, 18, 16)
    d.polygon(sc(head), fill=FACE)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        x = cx + s * 9
        od.ellipse(sc([(x - 6, 40), (x + 6, 52)]), fill=EYE, outline=OL, width=int(0.8 * S))
        od.ellipse(sc([(x - 3, 43), (x + 3, 49)]), fill=(20, 12, 8, 255))
    return out


# ---- the park-bench wombat
WG, WGD, WSL, BRASS = (112, 104, 70, 255), (60, 54, 36, 255), (146, 136, 92, 255), (214, 172, 82, 255)


def wombat_side():
    rnd = random.Random(7403)
    im = new(); d = ImageDraw.Draw(im)
    for x in (66, 150):                                                                                        # the far legs
        d.rounded_rectangle(sc([(x, 140), (x + 18, 170)]), radius=5 * S, fill=WGD)
    body = spline([(40, 132), (44, 100), (70, 84), (140, 80), (180, 90), (196, 112), (194, 140), (170, 154), (80, 156), (48, 148), (40, 132)], 14)
    d.polygon(sc(body), fill=WGD)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(6):                                                                                         # the slats, pale, the gaps dark
        y = 84 + k * 12
        gd.rounded_rectangle(sc([(30, y), (210, y + 8.5)]), radius=2 * S, fill=WSL if k % 2 == 0 else WG)
        for j in range(40):                                                                                    # grain in the fur
            x = rnd.uniform(36, 200)
            gd.line(sc([(x, y + rnd.uniform(1.5, 7)), (x + rnd.uniform(6, 14), y + rnd.uniform(1.5, 7))]), fill=WGD[:3] + (90,), width=max(1, int(0.7 * S)))
    im.alpha_composite(clip_to(g, body))
    d = ImageDraw.Draw(im)
    for x in (80, 164):                                                                                        # the near legs, short and thick
        d.rounded_rectangle(sc([(x, 142), (x + 20, 174)]), radius=6 * S, fill=WG)
        for t in range(3): d.line(sc([(x + 4 + t * 6, 172), (x + 4 + t * 6, 178)]), fill=(220, 210, 190, 255), width=int(1.2 * S))
    # the head, broad, with the bare nose
    head = spline([(170, 96), (196, 90), (216, 104), (220, 124), (208, 140), (182, 140), (168, 122), (170, 98)], 12)
    d.polygon(sc(head), fill=WG)
    d.polygon(sc(blob(214, 122, 9, 10)), fill=(54, 46, 42, 255))
    for s in (0, 1): d.polygon(sc(blob(184 + s * 8, 90 - s * 2, 6, 7)), fill=WGD)
    # the brass plaque on the rump
    d.rounded_rectangle(sc([(50, 112), (66, 124)]), radius=1.5 * S, fill=BRASS, outline=(120, 90, 40, 255), width=int(0.8 * S))
    d.line(sc([(53, 118), (63, 118)]), fill=(120, 90, 40, 255), width=max(1, int(0.8 * S)))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    eye(od, 196, 110, 3.0, iris=(30, 22, 16, 255))
    return out


def wombat_top():
    rnd = random.Random(7404)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for s in (-1, 1):
        for y in (70, 160): d.rounded_rectangle(sc([(cx + s * 40 - 9, y - 10), (cx + s * 40 + 9, y + 10)]), radius=5 * S, fill=WGD)
    body = spline([(cx, 40), (cx + 34, 50), (cx + 44, 100), (cx + 42, 160), (cx + 30, 186), (cx - 30, 186), (cx - 42, 160), (cx - 44, 100), (cx - 34, 50), (cx, 40)], 14)
    d.polygon(sc(body), fill=WGD)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(7):
        x = cx - 42 + k * 12
        gd.rounded_rectangle(sc([(x, 30), (x + 8.5, 196)]), radius=2 * S, fill=WSL if k % 2 == 0 else WG)
    im.alpha_composite(clip_to(g, body))
    d = ImageDraw.Draw(im)
    head = blob(cx, 34, 24, 20)
    d.polygon(sc(head), fill=WG)
    d.polygon(sc(blob(cx, 16, 10, 7)), fill=(54, 46, 42, 255))
    for s in (-1, 1): d.polygon(sc(blob(cx + s * 18, 44, 6, 6)), fill=WGD)
    d.rounded_rectangle(sc([(cx - 9, 172), (cx + 9, 184)]), radius=1.5 * S, fill=BRASS, outline=(120, 90, 40, 255), width=int(0.8 * S))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 12, 28, 2.6, iris=(30, 22, 16, 255))
    return out


save_all('Fish_Pit_Lighteater', ayeaye_side(), ayeaye_top())
save_all('Fish_Pit_BenchSnail', wombat_side(), wombat_top())
print('ok')
