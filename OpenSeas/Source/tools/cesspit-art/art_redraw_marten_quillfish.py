# Redraw: the peregrine pine marten (Fish_Pit_PeregrineShark) and the quillfish, the drowned pigeon loft's and the
# drowned library's plainest (a small brown shape on stubs, and a grey needle).
#   Fish_Pit_PeregrineShark  a pine marten in mid-bound: the back arched, long and low, chestnut with the legs going
#                            dark to the paws, a creamy-orange bib from chin to chest, round pale-rimmed ears, a pointed
#                            face and a long bushy tail held out behind; fur drawn in strokes along the back
#   Fish_Pit_Quillfish       a slim ink-blue fish with a beak cut like a pen nib (the slit, the breather hole, the
#                            point dipped black), a long dorsal that is a quill feather laid back along it with its
#                            shaft and barbs, and the flank written over in faint pale copperplate
#   python art_redraw_marten_quillfish.py <OpenSeas Textures>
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


# ---- the pine marten
MC, MCD, MCL, MLEG, MBIB = (132, 70, 32, 255), (84, 42, 20, 255), (176, 104, 52, 255), (52, 30, 16, 255), (244, 200, 126, 255)


def leg(d, pts, w, col):
    d.line(sc(pts), fill=OL, width=int((w + 1.6) * S), joint='curve')
    d.line(sc(pts), fill=col, width=int(w * S), joint='curve')
    x, y = pts[-1]
    d.ellipse(sc([(x - w * 0.75 - 0.8, y - w * 0.45 - 0.8), (x + w * 0.9 + 0.8, y + w * 0.45 + 0.8)]), fill=OL)
    d.ellipse(sc([(x - w * 0.75, y - w * 0.45), (x + w * 0.9, y + w * 0.45)]), fill=col)


def marten_side():
    im = new()
    d = ImageDraw.Draw(im)
    # the far legs, darker, behind
    far = (34, 20, 12, 255)
    leg(d, [(86, 124), (74, 136), (82, 150)], 6.5, far)
    leg(d, [(150, 124), (160, 138), (166, 150)], 6, far)
    # the tail, long and bushy, held out behind and a little up
    tsp = spline([(80, 122), (56, 124), (34, 118), (12, 104)], 10)
    tt, tb = tubei(tsp, [16, 22, 22, 10])
    tail = poly(tt, tb)
    # the body, arched in the bound
    bsp = spline([(64, 122), (92, 108), (124, 102), (152, 110), (166, 112)], 10)
    bt, bb = tubei(bsp, [14, 28, 30, 26, 20])
    body = poly(bt, bb)
    # the head
    head = blob(178, 106, 14, 12.5)
    snout = [(184, 98), (206, 108), (207, 112), (186, 119)]
    ears = [blob(170, 92, 5.5, 6.5), blob(181, 91, 5, 6)]
    lay = new(); ld = ImageDraw.Draw(lay)
    for e in ears: ld.polygon(sc(e), fill=MCD)
    ld.polygon(sc(tail), fill=MCD)
    ld.polygon(sc(body), fill=MC)
    ld.polygon(sc(head), fill=MC)
    ld.polygon(sc(snout), fill=MC)
    # the near legs
    leg(ld, [(96, 126), (84, 140), (94, 152)], 7.5, MLEG)
    leg(ld, [(154, 120), (150, 136), (156, 152)], 7, MLEG)
    rnd = random.Random(5260)
    allb = body + tail
    # the back darker, the flank lit, the tail dark at the tip
    sh = new(); shd = ImageDraw.Draw(sh)
    shd.line(sc(bt), fill=MCD[:3] + (210,), width=int(5 * S))
    shd.line(sc([(x, y + 4) for x, y in bb]), fill=MCD[:3] + (150,), width=int(4 * S))
    lay.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(2.4 * S)), body))
    lt = new(); ltd = ImageDraw.Draw(lt)
    ltd.line(sc([(x, y + 2) for x, y in bsp[5:-6]]), fill=MCL[:3] + (200,), width=int(6 * S))
    lay.alpha_composite(clip_to(lt.filter(ImageFilter.GaussianBlur(2.6 * S)), body))
    tp = new(); tpd = ImageDraw.Draw(tp)
    tpd.ellipse(sc([(2, 92), (28, 116)]), fill=(40, 22, 12, 230))
    lay.alpha_composite(clip_to(tp.filter(ImageFilter.GaussianBlur(3 * S)), tail))
    # the bib, chin to chest
    bib = new(); bd = ImageDraw.Draw(bib)
    bd.polygon(sc(spline([(200, 113), (188, 120), (172, 127), (152, 128), (146, 120), (160, 114), (176, 112), (190, 110), (200, 111)], 6)), fill=MBIB)
    bib = bib.filter(ImageFilter.GaussianBlur(0.8 * S))
    lay.alpha_composite(clip_to(bib, body + head + snout))
    # fur: short strokes along the back and the tail
    fu = new(); fd = ImageDraw.Draw(fu)
    for _ in range(120):
        i = rnd.randrange(len(bt)); x, y = bt[i]
        y += rnd.uniform(1, 12)
        a = rnd.uniform(-0.3, 0.3) + math.pi
        fd.line(sc([(x, y), (x + math.cos(a) * 4, y + math.sin(a) * 1.6)]), fill=(70, 34, 16, 120), width=int(0.6 * S))
    for _ in range(90):
        i = rnd.randrange(len(tt)); x, y = tt[i]
        y += rnd.uniform(1, 14)
        fd.line(sc([(x, y), (x - 4, y + rnd.uniform(-1.5, 1.5))]), fill=(60, 30, 14, 130), width=int(0.6 * S))
    for _ in range(40):
        i = rnd.randrange(len(tb)); x, y = tb[i]
        fd.line(sc([(x, y - 1), (x - 3, y + 2)]), fill=(90, 46, 22, 200), width=int(0.6 * S))
    lay.alpha_composite(clip_to(fu, allb))
    im.alpha_composite(lay)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    for e, c in ((blob(170, 92, 3.2, 4.2), (226, 190, 140, 255)), (blob(181, 91, 2.8, 3.8), (226, 190, 140, 255))):
        od.polygon(sc(e), fill=c)
    od.ellipse(sc([(202.5, 107.5), (208.5, 112.5)]), fill=(20, 12, 10, 255))                                 # the nose
    od.line(sc([(206, 113), (194, 116)]), fill=(40, 20, 12, 255), width=int(0.7 * S))                        # the mouth
    od.ellipse(sc([(186, 100), (194, 107)]), fill=(14, 8, 6, 255))                                            # the eye, a bead
    od.ellipse(sc([(187.5, 101), (190, 103.4)]), fill=(255, 255, 255, 220))
    for x, y in ((98, 153), (158, 153)):                                                                      # claws
        for k in range(3): od.line(sc([(x + k * 2 - 2, y), (x + k * 2 - 1, y + 2.4)]), fill=(220, 210, 190, 255), width=int(0.5 * S))
    for k in range(3):                                                                                        # whiskers
        od.line(sc([(200, 111 + k), (214, 106 + k * 4)]), fill=(230, 220, 200, 180), width=int(0.4 * S))
    return out


def marten_top():
    im = new()
    cx = 112
    lay = new(); ld = ImageDraw.Draw(lay)
    for s in (-1, 1):                                                                                         # the legs, splayed
        leg(ld, [(cx + s * 14, 66), (cx + s * 26, 74), (cx + s * 30, 66)], 7, MLEG)
        leg(ld, [(cx + s * 14, 128), (cx + s * 28, 136), (cx + s * 30, 148)], 7.5, MLEG)
    tsp = spline([(cx, 146), (cx + 6, 172), (cx + 2, 196), (cx - 6, 218)], 10)
    tt, tb = tubei(tsp, [16, 22, 20, 8])
    tail = poly(tt, tb)
    body = spline([(cx, 46), (cx + 13, 62), (cx + 15, 96), (cx + 14, 130), (cx + 8, 150), (cx - 8, 150), (cx - 14, 130), (cx - 15, 96), (cx - 13, 62), (cx, 46)], 10)
    head = blob(cx, 40, 12, 14)
    snout = [(cx - 6, 30), (cx, 12), (cx + 6, 30)]
    for s in (-1, 1): ld.polygon(sc(blob(cx + s * 11, 32, 5.5, 5)), fill=MCD)
    ld.polygon(sc(tail), fill=MCD)
    ld.polygon(sc(body), fill=MC)
    ld.polygon(sc(head), fill=MC)
    ld.polygon(sc(snout), fill=MC)
    sh = new(); shd = ImageDraw.Draw(sh)
    shd.line(sc([(cx, 50), (cx, 150)]), fill=MCD[:3] + (220,), width=int(8 * S))
    ld = None
    lay.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(3 * S)), body))
    tp = new(); tpd = ImageDraw.Draw(tp)
    tpd.ellipse(sc([(cx - 16, 196), (cx + 10, 224)]), fill=(40, 22, 12, 230))
    lay.alpha_composite(clip_to(tp.filter(ImageFilter.GaussianBlur(3 * S)), tail))
    rnd = random.Random(5261)
    fu = new(); fd = ImageDraw.Draw(fu)
    for _ in range(160):
        x, y = cx + rnd.uniform(-14, 14), rnd.uniform(50, 216)
        fd.line(sc([(x, y), (x + rnd.uniform(-1, 1), y + 4)]), fill=(64, 32, 14, 120), width=int(0.6 * S))
    lay.alpha_composite(clip_to(fu, body + tail))
    im.alpha_composite(lay)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        od.polygon(sc(blob(cx + s * 11, 32, 3, 2.8)), fill=(226, 190, 140, 255))
        od.ellipse(sc([(cx + s * 6 - 2.2, 26), (cx + s * 6 + 2.2, 30.4)]), fill=(14, 8, 6, 255))
        for k in range(2): od.line(sc([(cx + s * 3, 18 + k * 3), (cx + s * 14, 14 + k * 5)]), fill=(230, 220, 200, 180), width=int(0.4 * S))
    od.ellipse(sc([(cx - 2.4, 10), (cx + 2.4, 14.6)]), fill=(20, 12, 10, 255))
    return out


# ---- the quillfish
QB, QBD, QBL = (40, 52, 92, 255), (20, 24, 48, 255), (86, 108, 160, 255)
NIB, NIBD = (196, 168, 96, 255), (120, 96, 48, 255)
FE, FED = (236, 232, 220, 255), (176, 168, 150, 255)


def feather(d, base, tip, half, rnd, a_bias=0.0):
    # a quill feather from base to tip: the shaft, a vane on each side made of barbs, ragged
    bx, by = base; tx, ty = tip
    L = math.hypot(tx - bx, ty - by); ang = math.atan2(ty - by, tx - bx)
    nx, ny = -math.sin(ang), math.cos(ang)
    for side in (-1, 1):
        for k in range(46):
            t = 0.12 + 0.86 * k / 45
            w = half * math.sin(math.pi * min(1.0, t * 1.05)) ** 0.6 * (0.6 if side > 0 else 1.0)
            px, py = bx + (tx - bx) * t, by + (ty - by) * t
            back = 0.35 + rnd.uniform(-0.05, 0.08)
            ex = px + nx * side * w - math.cos(ang) * w * back
            ey = py + ny * side * w - math.sin(ang) * w * back
            col = FE if (k // 3) % 5 else FED
            d.line(sc([(px, py), (ex, ey)]), fill=col, width=int(0.9 * S))
    d.line(sc([(bx, by), (tx, ty)]), fill=(250, 246, 236, 255), width=int(1.3 * S))


def quill_side():
    im = new()
    spine = spline([(176, 112), (140, 111), (100, 112), (60, 113), (30, 114)], 10)
    n = len(spine)
    ws = []
    for i in range(n):
        t = i / (n - 1)
        ws.append(5 + 15 * math.sin(math.pi * min(1.0, 0.1 + t * 0.95)) ** 0.5 * (1 - t) ** 0.25)
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    # the quill, laid back along the dorsal, behind the body
    fl = new(); fd = ImageDraw.Draw(fl)
    feather(fd, (138, 104), (28, 95), 10, random.Random(5262))
    fd.line(sc([(150, 105), (138, 104)]), fill=(250, 246, 236, 255), width=int(1.6 * S))                     # the bare calamus going in
    im.alpha_composite(outlined(fl, 0.7))
    # tail and fins
    fins = new(); fnd = ImageDraw.Draw(fins)
    fnd.polygon(sc([(34, 113), (10, 98), (16, 112), (10, 128), (34, 115)]), fill=QBL[:3] + (220,))
    fnd.polygon(sc([(80, 120), (64, 132), (54, 126), (60, 119)]), fill=QBL[:3] + (200,))
    fnd.polygon(sc([(128, 118), (116, 128), (112, 120)]), fill=QBL[:3] + (200,))
    im.alpha_composite(outlined(fins, 0.8))
    d = ImageDraw.Draw(im)
    # the nib: a long tapering beak, two-tone, a slit, a breather hole, the point black
    nib = [(172, 104), (214, 110.5), (219, 112), (214, 113.5), (172, 120)]
    d.polygon(sc(nib), fill=NIB)
    d.polygon(sc(body), fill=QB)
    sh = new(); shd = ImageDraw.Draw(sh)
    shd.line(sc([(x, y - ws[i] * 0.4) for i, (x, y) in enumerate(spine)]), fill=QBD[:3] + (220,), width=int(4 * S))
    shd.line(sc([(x, y + ws[i] * 0.3) for i, (x, y) in enumerate(spine)]), fill=QBL[:3] + (170,), width=int(3 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(1.6 * S)), body))
    # copperplate on the flank: loops in a pale ink, line on line
    rnd = random.Random(5263)
    sc_ = new(); sd = ImageDraw.Draw(sc_)
    for row, yb in enumerate((108, 115)):
        x = 48 + row * 6
        while x < 164:
            pts = []
            for k in range(rnd.randint(2, 4)):
                h = rnd.uniform(2.5, 5)
                for u in range(10):
                    a = u / 9 * 2 * math.pi
                    pts.append((x + k * 3.2 + math.sin(a) * 1.6 + u * 0.3, yb - (1 - math.cos(a)) * h / 2))
            sd.line(sc(pts), fill=(190, 210, 245, 150), width=int(0.45 * S))
            x += rnd.uniform(14, 22)
    im.alpha_composite(clip_to(sc_, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.polygon(sc([(205, 109.4), (219, 112), (205, 114.6)]), fill=(16, 14, 18, 255))                          # dipped black
    od.line(sc([(188, 112), (217, 112)]), fill=NIBD, width=int(0.7 * S))                                       # the slit
    od.ellipse(sc([(185, 110), (189, 114)]), fill=QBD)                                                         # the breather hole
    od.line(sc([(176, 106), (180, 112), (176, 118)]), fill=NIBD, width=int(0.6 * S))
    od.line(sc([(170, 103), (166, 112), (170, 121)]), fill=OL, width=int(0.9 * S))                             # the gill cover
    eye(od, 168, 109, 3.2, iris=(10, 14, 30, 255))
    for k in range(3):                                                                                       # a drop of ink fallen from the point
        od.ellipse(sc([(222 + k * 0.2 - (1.2 - k * 0.3), 117 + k * 6 - (1.2 - k * 0.3)), (222 + k * 0.2 + (1.2 - k * 0.3), 117 + k * 6 + (1.2 - k * 0.3))]), fill=(16, 14, 30, 220 - k * 60))
    return out


def quill_top():
    im = new()
    cx = 112
    fl = new(); fd = ImageDraw.Draw(fl)
    feather(fd, (cx + 1, 82), (cx + 10, 206), 10, random.Random(5264))
    im.alpha_composite(outlined(fl, 0.7))
    fins = new(); fnd = ImageDraw.Draw(fins)
    fnd.polygon(sc([(cx, 186), (cx - 14, 214), (cx, 206), (cx + 14, 214)]), fill=QBL[:3] + (220,))
    for s in (-1, 1): fnd.polygon(sc([(cx + s * 5, 66), (cx + s * 18, 78), (cx + s * 6, 76)]), fill=QBL[:3] + (210,))
    im.alpha_composite(outlined(fins, 0.8))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 4, 48), (cx, 8), (cx + 4, 48)]), fill=NIB)
    body = spline([(cx, 44), (cx + 7, 60), (cx + 7.5, 110), (cx + 4, 170), (cx, 190), (cx - 4, 170), (cx - 7.5, 110), (cx - 7, 60), (cx, 44)], 10)
    d.polygon(sc(body), fill=QB)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc([(cx, 50), (cx, 186)]), fill=QBD[:3] + (220,), width=int(5 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1.4 * S)), body))
    # the quill lies over the back
    fl2 = new(); fd2 = ImageDraw.Draw(fl2)
    feather(fd2, (cx, 84), (cx + 8, 186), 8, random.Random(5265))
    im.alpha_composite(outlined(fl2, 0.6))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.polygon(sc([(cx - 1.6, 20), (cx, 8), (cx + 1.6, 20)]), fill=(16, 14, 18, 255))
    od.line(sc([(cx, 12), (cx, 34)]), fill=NIBD, width=int(0.6 * S))
    od.ellipse(sc([(cx - 1.8, 36), (cx + 1.8, 39.6)]), fill=QBD)
    for s in (-1, 1): eye(od, cx + s * 6, 54, 2.6, iris=(10, 14, 30, 255))
    return out


save_all('Fish_Pit_PeregrineShark', marten_side(), marten_top())
save_all('Fish_Pit_Quillfish', quill_side(), quill_top())
print('ok')
