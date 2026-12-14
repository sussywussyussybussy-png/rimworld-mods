# Redraw: the rockfish and the shard pike, the sponge cathedral's and the glass forest's plainest fish (an orange
# oval with spots, and a pale stick with bars).
#   Fish_Pit_Rockfish    a big-headed old rockfish: the head crowned with spines and ridges, a great eye, the lower jaw
#                        jutting, a long spiny dorsal with the membrane notched between the spines and a soft dorsal
#                        behind it, fan pectorals, red and orange with white blotches, dark saddles over the back and
#                        the scales drawn as rings, like a tree's, on the flank
#   Fish_Pit_ShardPike   a pike made of broken glass: the flank tiled with angular facets in ice blues and whites,
#                        the cracks between them white, the dorsal and anal set far back as clear shards, a duck-bill
#                        snout with a row of glass teeth, and a hard glint running down it
#   python art_redraw_rockfish_shardpike.py <OpenSeas Textures>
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




# ---- the rockfish
RR, RO, RD, RW, RS = (206, 62, 40, 255), (232, 120, 56, 255), (120, 28, 26, 255), (246, 220, 196, 255), (150, 40, 32, 255)
FINC = (220, 90, 50, 230)


def rock_side():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(204, 118), (176, 112), (140, 110), (100, 112), (64, 114), (44, 114)], 10)
    n = len(spine)
    ws = [0] * n
    for i in range(n):
        t = i / (n - 1)
        ws[i] = 10 + 72 * min(1.0, t / 0.2) ** 0.5 * math.sin(math.pi * min(1.0, 0.32 + t * 0.8)) ** 0.8 * (1 - t) ** 0.45
    top, bot = tube(spine, ws)
    body = poly(top, bot)

    def edge(x, up):
        pts = [q for q in top + bot if (q[1] < 113) == up]
        best = min(pts, key=lambda q: abs(q[0] - x))
        return best[1]
    # the fins, under the body
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc(spline([(46, 114), (18, 88), (12, 100), (14, 114), (12, 128), (18, 140), (46, 116)], 8)), fill=FINC)   # the tail, square
    # the spiny dorsal: spines with the membrane notched between them
    sp = []
    for k in range(12):
        x = 170 - k * 7.4
        y0 = edge(x, True) + 3
        h = 22 + 8 * math.sin(math.pi * min(1.0, (k + 1) / 7.0)) - k * 0.6
        sp.append((x, y0, x - 3, y0 - h))
    memb = [(sp[0][0] + 2, sp[0][1])]
    for i, (x, y0, tx, ty) in enumerate(sp):
        memb.append((tx, ty))
        if i < len(sp) - 1:
            nx_ = sp[i + 1]
            memb.append(((tx + nx_[2]) / 2 + 1, (ty + nx_[3]) / 2 + 8))
    memb.append((sp[-1][0] - 2, sp[-1][1]))
    fd.polygon(sc(memb), fill=FINC)
    # the soft dorsal behind, rounded
    sx0 = sp[-1][0] - 2
    fd.polygon(sc(spline([(sx0, edge(sx0, True) + 3), (sx0 - 6, edge(sx0, True) - 20), (sx0 - 26, edge(sx0 - 26, True) - 16), (52, edge(52, True) + 3)], 8)), fill=FINC)
    # the anal, three spines and a soft fin
    fd.polygon(sc(spline([(110, edge(110, False) - 3), (104, edge(104, False) + 18), (84, edge(84, False) + 16), (70, edge(70, False) - 3)], 8)), fill=FINC)
    # the pelvic
    fd.polygon(sc(spline([(162, edge(162, False) - 3), (150, edge(150, False) + 22), (138, edge(138, False) + 10), (142, edge(142, False) - 3)], 6)), fill=FINC)
    ray = ImageDraw.Draw(fl)
    for (x, y0, tx, ty) in sp:
        ray.line(sc([(x, y0), (tx, ty)]), fill=(250, 230, 210, 255), width=int(1.0 * S))
    for k in range(7):
        x = sx0 - 2 - k * 4
        ray.line(sc([(x, edge(x, True) + 2), (x - 4, edge(x, True) - 14)]), fill=(255, 200, 170, 200), width=int(0.6 * S))
    for k in range(6):
        x = 104 - k * 6
        ray.line(sc([(x, edge(x, False) - 2), (x - 3, edge(x, False) + 14)]), fill=(255, 200, 170, 200), width=int(0.6 * S))
    for k in range(7):                                                                                     # the tail rays
        y = 92 + k * 7.5
        ray.line(sc([(44, 114 + (y - 114) * 0.15), (16, y)]), fill=(255, 200, 170, 200), width=int(0.6 * S))
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=RR)
    # the colours: orange below, dark saddles over the back, white blotches, the belly pale
    rnd = random.Random(5222)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc([(x, y + 12) for x, y in bot] + [(x, y + 40) for x, y in bot[::-1]]), fill=RO)
    gd.polygon(sc([(x, y + 4) for x, y in bot] + [(x, y + 40) for x, y in bot[::-1]]), fill=(244, 190, 150, 255))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(6 * S)), body))
    s = new(); sd = ImageDraw.Draw(s)
    for x0 in (160, 128, 96, 66):
        sd.polygon(sc([(x0 - 8, 60), (x0 + 8, 60), (x0 + 4, 112), (x0 - 10, 112)]), fill=RD)
    im.alpha_composite(clip_to(s.filter(ImageFilter.GaussianBlur(3 * S)), body))
    mottle(im, body, rnd, 26, [RW[:3] + (200,), (250, 236, 220, 160)], 2.0, 4.6, blur=0.8)
    # the scales, as rings
    sc_ = new(); cd = ImageDraw.Draw(sc_)
    for row in range(7):
        for col in range(14):
            x = 60 + col * 8.6 + (row % 2) * 4.3
            y = 86 + row * 7.0
            cd.arc(sc([(x - 5, y - 4), (x + 3, y + 4)]), 290, 70, fill=(110, 26, 20, 150), width=int(0.6 * S))
            cd.arc(sc([(x - 3, y - 2.4), (x + 1, y + 2.4)]), 290, 70, fill=(110, 26, 20, 90), width=int(0.4 * S))
    im.alpha_composite(clip_to(sc_, body))
    # the lateral line
    ll = new(); lld = ImageDraw.Draw(ll)
    lld.line(sc([(x, y - ws[i] * 0.18) for i, (x, y) in enumerate(spine) if 0.05 < i / (n - 1) < 0.92]), fill=(250, 210, 180, 200), width=int(0.9 * S))
    im.alpha_composite(clip_to(ll, body))
    # the head: the gill cover, darker, its spines; the ridges over the eye
    hd = new(); hdd = ImageDraw.Draw(hd)
    hdd.polygon(sc(spline([(172, 70), (160, 96), (158, 130), (172, 150), (210, 150), (210, 70)], 8)), fill=(176, 42, 32, 140))
    im.alpha_composite(clip_to(hd.filter(ImageFilter.GaussianBlur(2 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.line(sc(spline([(170, 78), (162, 100), (162, 126), (172, 144)], 8)), fill=OL, width=int(1.1 * S))      # the gill cover
    for (x, y, dx, dy) in ((162, 100, -9, -3), (161, 112, -10, 0), (162, 124, -9, 3), (168, 136, -7, 6)):      # its spines
        od.polygon(sc([(x, y - 1.6), (x + dx, y + dy), (x, y + 1.6)]), fill=RW, outline=OL)
    for (x, y) in ((182, 82), (190, 84), (198, 90)):                                                         # the crown spines
        od.polygon(sc([(x - 3, y + 2), (x + 1, y - 7), (x + 3, y + 2)]), fill=RW, outline=OL)
    od.line(sc(spline([(176, 92), (186, 86), (198, 92)], 6)), fill=(250, 210, 180, 255), width=int(1.0 * S))
    # the mouth, the lower jaw jutting
    od.polygon(sc([(198, 118), (214, 116), (212, 124), (196, 124)]), fill=(230, 140, 110, 255), outline=OL)
    od.line(sc([(196, 120), (213, 119)]), fill=OL, width=int(0.9 * S))
    # the pectoral, a big fan
    pf = spline([(166, 122), (140, 106), (126, 116), (128, 134), (146, 142), (166, 130)], 8)
    od.polygon(sc(pf), fill=(236, 104, 60, 240), outline=OL)
    for k in range(6):
        a = math.radians(-160 + k * 22)
        od.line(sc([(164, 126), (164 + math.cos(a) * 34, 126 + math.sin(a) * 18)]), fill=(255, 196, 160, 220), width=int(0.6 * S))
    eye(od, 186, 102, 9.0, iris=(30, 16, 12, 255))
    return out


def rock_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx - 6, 176), (cx - 22, 204), (cx - 18, 216), (cx, 212), (cx + 18, 216), (cx + 22, 204), (cx + 6, 176)], 6)), fill=FINC)
    for k in range(5): d.line(sc([(cx, 180), (cx - 16 + k * 8, 212)]), fill=(255, 200, 170, 200), width=int(0.6 * S))
    for s in (-1, 1):                                                                                      # the fan pectorals
        d.polygon(sc(spline([(cx + s * 22, 64), (cx + s * 56, 76), (cx + s * 58, 96), (cx + s * 22, 100)], 8)), fill=FINC)
    body = spline([(cx, 18), (cx + 26, 34), (cx + 34, 76), (cx + 22, 140), (cx, 184), (cx - 22, 140), (cx - 34, 76), (cx - 26, 34), (cx, 18)], 10)
    d.polygon(sc(body), fill=RR)
    s = new(); sd = ImageDraw.Draw(s)
    sd.line(sc([(cx, 30), (cx, 176)]), fill=RD, width=int(10 * S))                                         # the dark back
    for y in (70, 104, 136):
        sd.ellipse(sc([(cx - 20, y - 6), (cx + 20, y + 6)]), fill=RD)
    im.alpha_composite(clip_to(s.filter(ImageFilter.GaussianBlur(3 * S)), body))
    mottle(im, body, random.Random(5223), 16, [RW[:3] + (190,)], 2.0, 4.0, blur=0.8)
    fl = new(); fd = ImageDraw.Draw(fl)                                                                    # the spines of the dorsal, seen from above
    for k in range(12):
        y = 52 + k * 7
        fd.line(sc([(cx, y), (cx, y + 4)]), fill=RW, width=int(2.0 * S))
    im.alpha_composite(fl)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        od.polygon(sc([(cx + s * 12, 30), (cx + s * 18, 22), (cx + s * 16, 34)]), fill=RW, outline=OL)   # crown spines
        eye(od, cx + s * 20, 40, 6.0, iris=(30, 16, 12, 255))
    return out


# ---- the shard pike
IC = [(206, 232, 246, 255), (168, 210, 236, 255), (232, 246, 252, 255), (136, 186, 220, 255), (190, 222, 240, 255)]
ICD, CRACK = (70, 120, 160, 255), (250, 254, 255, 255)


def facets(body, rnd, x0, x1, y0, y1, step=11):
    """Tile the body with angular facets: a jittered triangle grid, each triangle its own ice colour, white cracks."""
    lay = new(); ld = ImageDraw.Draw(lay)
    pts = {}
    cols = int((x1 - x0) / step) + 2; rows = int((y1 - y0) / (step * 0.8)) + 2
    for r in range(rows):
        for c in range(cols):
            pts[(r, c)] = (x0 + c * step + (r % 2) * step / 2 + rnd.uniform(-3, 3), y0 + r * step * 0.8 + rnd.uniform(-2, 2))
    tris = []
    for r in range(rows - 1):
        for c in range(cols - 1):
            a, b = pts[(r, c)], pts[(r, c + 1)]
            if r % 2 == 0: e, f = pts[(r + 1, c)], pts[(r + 1, c + 1)]
            else: e, f = pts[(r + 1, c)], pts[(r + 1, c + 1)]
            tris.append([a, b, e]); tris.append([b, f, e])
    for t in tris:
        cy = sum(p[1] for p in t) / 3
        base = rnd.choice(IC)
        k = (cy - y0) / max(1, (y1 - y0))
        col = lerpc(base, ICD, max(0.0, 0.5 - k) * 0.9) if k < 0.5 else base
        ld.polygon(sc(t), fill=col)
    cl = new(); cd = ImageDraw.Draw(cl)
    for t in tris:
        if rnd.random() < 0.55:
            cd.line(sc([t[0], t[1]]), fill=CRACK, width=int(0.6 * S))
        if rnd.random() < 0.3:
            cd.line(sc([t[1], t[2]]), fill=CRACK, width=int(0.5 * S))
    lay.alpha_composite(cl)
    return clip_to(lay, body)


def pike_side():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(188, 112), (150, 112), (110, 113), (70, 114), (36, 113)], 10)
    n = len(spine)
    ws = [0] * n
    for i in range(n):
        t = i / (n - 1)
        ws[i] = 10 + 22 * math.sin(math.pi * min(1.0, 0.12 + t * 0.9)) ** 0.45 * (1 - t) ** 0.3
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    sh = new(); shd = ImageDraw.Draw(sh)                                                                 # fins as clear shards
    shd.polygon(sc([(38, 112), (12, 88), (20, 104), (6, 100), (22, 112), (6, 126), (20, 122), (12, 138), (38, 114)]), fill=(200, 228, 244, 170))
    shd.polygon(sc([(74, 102), (66, 80), (58, 86), (50, 78), (46, 104)]), fill=(200, 228, 244, 170))      # the dorsal, far back
    shd.polygon(sc([(76, 124), (66, 144), (56, 136), (48, 146), (46, 122)]), fill=(200, 228, 244, 170))   # the anal under it
    shd.polygon(sc([(118, 124), (108, 138), (100, 132), (106, 124)]), fill=(200, 228, 244, 170))          # the pelvic
    for poly_ in ([(38, 112), (12, 88)], [(38, 113), (6, 100)], [(38, 113), (6, 126)], [(38, 114), (12, 138)], [(70, 102), (58, 86)], [(70, 124), (56, 136)]):
        shd.line(sc(poly_), fill=(255, 255, 255, 220), width=int(0.6 * S))
    im.alpha_composite(outlined(sh, 0.8))
    d = ImageDraw.Draw(im)
    # the duck-bill snout
    snout = [(184, 104), (222, 108), (224, 112), (222, 115), (184, 122)]
    d.polygon(sc(snout), fill=IC[1])
    d.polygon(sc(body), fill=IC[0])
    rnd = random.Random(5225)
    ys = [p[1] for p in body]
    im.alpha_composite(facets(body, rnd, 30, 196, min(ys) - 4, max(ys) + 4, step=10))
    # the back darker, the belly bright, the glint
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc([(x, y - ws[i] * 0.42) for i, (x, y) in enumerate(spine)]), fill=ICD[:3] + (170,), width=int(5 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(2.2 * S)), body))
    gl = new(); gld = ImageDraw.Draw(gl)
    gld.line(sc([(x, y - ws[i] * 0.16) for i, (x, y) in enumerate(spine) if 0.08 < i / (n - 1) < 0.85]), fill=(255, 255, 255, 230), width=int(1.4 * S))
    for x0 in (80, 120, 160):
        gld.polygon(sc([(x0, 96), (x0 + 4, 96), (x0 - 4, 130), (x0 - 8, 130)]), fill=(255, 255, 255, 90))
    im.alpha_composite(clip_to(gl.filter(ImageFilter.GaussianBlur(0.5 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.line(sc([(186, 113), (222, 112)]), fill=OL, width=int(0.9 * S))                                     # the mouth
    for x in range(190, 220, 4):                                                                          # glass teeth
        od.polygon(sc([(x, 112), (x + 1.4, 114.6), (x + 2.8, 112)]), fill=(250, 254, 255, 255))
    od.line(sc([(176, 100), (172, 112), (176, 124)]), fill=OL, width=int(1.0 * S))                         # the gill cover
    od.polygon(sc([(170, 118), (154, 126), (150, 122), (162, 116)]), fill=(200, 228, 244, 220), outline=OL)  # the pectoral, a shard
    eye(od, 182, 108, 4.6, iris=(20, 40, 60, 255))
    return out


def pike_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    sh = new(); shd = ImageDraw.Draw(sh)
    shd.polygon(sc([(cx, 186), (cx - 16, 212), (cx - 6, 206), (cx - 10, 220), (cx, 200), (cx + 10, 220), (cx + 6, 206), (cx + 16, 212)]), fill=(200, 228, 244, 180))
    for s in (-1, 1):
        shd.polygon(sc([(cx + s * 8, 52), (cx + s * 24, 64), (cx + s * 20, 58), (cx + s * 8, 64)]), fill=(200, 228, 244, 200))
        shd.polygon(sc([(cx + s * 7, 118), (cx + s * 18, 130), (cx + s * 7, 128)]), fill=(200, 228, 244, 200))
    im.alpha_composite(outlined(sh, 0.8))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 5, 40), (cx - 3, 6), (cx + 3, 6), (cx + 5, 40)]), fill=IC[1])                    # the duck bill
    body = spline([(cx, 36), (cx + 10, 50), (cx + 12, 110), (cx + 7, 168), (cx, 190), (cx - 7, 168), (cx - 12, 110), (cx - 10, 50), (cx, 36)], 10)
    d.polygon(sc(body), fill=IC[0])
    im.alpha_composite(facets(body, random.Random(5226), cx - 16, cx + 16, 30, 196, step=8))
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc([(cx, 46), (cx, 186)]), fill=ICD[:3] + (190,), width=int(6 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1.6 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.line(sc([(cx, 10), (cx, 38)]), fill=(255, 255, 255, 220), width=int(0.8 * S))
    for s in (-1, 1): eye(od, cx + s * 8, 46, 3.2, iris=(20, 40, 60, 255))
    return out


save_all('Fish_Pit_Rockfish', rock_side(), rock_top())
save_all('Fish_Pit_ShardPike', pike_side(), pike_top())
print('ok')
