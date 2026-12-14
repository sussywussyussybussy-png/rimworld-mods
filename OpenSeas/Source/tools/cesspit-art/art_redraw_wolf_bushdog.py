# Redraw the speed skate shark (a long lean black wolf with yellow eyes and yellow-tipped ears, the drowned rink's night
# hunter) and the egg warden (a low stocky red-brown bush dog of the egg orchard): both were blobs on blob legs. Now
# proper dogs, in stride, with jointed legs, fur, and faces.
#   python art_redraw_wolf_bushdog.py <OpenSeas Textures>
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


def leg(d, pts, w, col):
    d.line(sc(pts), fill=OL, width=int((w + 1.6) * S), joint='curve')
    d.line(sc(pts), fill=col, width=int(w * S), joint='curve')
    x, y = pts[-1]
    d.ellipse(sc([(x - w * 0.75 - 0.8, y - w * 0.45 - 0.8), (x + w * 0.9 + 0.8, y + w * 0.45 + 0.8)]), fill=OL)
    d.ellipse(sc([(x - w * 0.75, y - w * 0.45), (x + w * 0.9, y + w * 0.45)]), fill=col)


# ---- the black wolf
WC, WCD, WCL, WLEG = (40, 42, 48, 255), (18, 18, 22, 255), (84, 88, 100, 255), (28, 28, 34, 255)
YEL = (250, 206, 40, 255)


def fur(lay, edge, rnd, n, col, dx, dy, spread, body):
    fu = new(); fd = ImageDraw.Draw(fu)
    for _ in range(n):
        x, y = edge[rnd.randrange(len(edge))]
        y += rnd.uniform(0, spread)
        fd.line(sc([(x, y), (x + dx + rnd.uniform(-1, 1), y + dy + rnd.uniform(-1, 1))]), fill=col, width=int(0.6 * S))
    lay.alpha_composite(clip_to(fu, body))


def wolf_side():
    im = new(); rnd = random.Random(5370)
    d = ImageDraw.Draw(im)
    far = (14, 14, 18, 255)
    leg(d, [(84, 116), (70, 132), (58, 146), (46, 156)], 6, far)            # far hind, pushed back
    leg(d, [(152, 112), (166, 128), (178, 140), (190, 150)], 5.5, far)       # far fore, reaching
    tsp = spline([(66, 106), (44, 104), (22, 98), (4, 92)], 10)              # the tail, streaming out behind
    tt, tb = tubei(tsp, [12, 18, 16, 6])
    tail = poly(tt, tb)
    bsp = spline([(60, 108), (86, 100), (120, 100), (150, 98), (166, 92)], 10)
    bt, bb = tubei(bsp, [16, 26, 22, 30, 22])                                # deep chest, tucked waist
    body = poly(bt, bb)
    neck = spline([(156, 100), (168, 86), (184, 82), (186, 96), (170, 110)], 8)
    head = blob(186, 86, 13, 11)
    snout = [(192, 78), (218, 88), (218, 94), (194, 98)]
    ears = [[(178, 76), (182, 54), (190, 74)], [(184, 76), (192, 56), (196, 76)]]
    lay = new(); ld = ImageDraw.Draw(lay)
    ld.polygon(sc(ears[0]), fill=WCD)
    ld.polygon(sc(tail), fill=WC)
    ld.polygon(sc(body), fill=WC)
    ld.polygon(sc(neck), fill=WC)
    ld.polygon(sc(head), fill=WC)
    ld.polygon(sc(snout), fill=WC)
    ld.polygon(sc(ears[1]), fill=WC)
    leg(ld, [(92, 114), (80, 130), (74, 146), (60, 158)], 7, WLEG)           # near hind, the push
    leg(ld, [(146, 114), (154, 132), (162, 148), (176, 156)], 6.5, WLEG)     # near fore, the glide
    sh = new(); shd = ImageDraw.Draw(sh)
    shd.line(sc(bt), fill=WCD[:3] + (230,), width=int(6 * S))
    lay.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(2.4 * S)), body + tail))
    lt = new(); ltd = ImageDraw.Draw(lt)
    ltd.line(sc([(x, y + 6) for x, y in bsp[8:-6]]), fill=WCL[:3] + (180,), width=int(6 * S))
    lay.alpha_composite(clip_to(lt.filter(ImageFilter.GaussianBlur(3 * S)), body))
    st = new(); std = ImageDraw.Draw(st)                                     # the racing stripe down the flank, yellow
    std.line(sc(spline([(70, 108), (110, 106), (150, 104), (170, 96)], 8)), fill=YEL, width=int(2.2 * S))
    lay.alpha_composite(clip_to(st, body + neck))
    tp = new(); ImageDraw.Draw(tp).ellipse(sc([(-6, 82), (14, 102)]), fill=YEL)
    lay.alpha_composite(clip_to(tp.filter(ImageFilter.GaussianBlur(1.5 * S)), tail))
    fur(lay, bt, rnd, 150, (80, 84, 96, 140), -4, 1.2, 10, body)
    fur(lay, tt, rnd, 90, (70, 74, 86, 140), -4, 0.5, 12, tail)
    fur(lay, bb, rnd, 50, (12, 12, 16, 200), -3, -2, 1, body)
    im.alpha_composite(lay)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    for e in ears: od.polygon(sc([(e[1][0] - 2.4, e[1][1] + 6), e[1], (e[1][0] + 2.4, e[1][1] + 6)]), fill=YEL)   # yellow tips
    od.ellipse(sc([(214, 85), (220, 91)]), fill=(8, 8, 10, 255))
    od.line(sc([(216, 95), (200, 97)]), fill=(8, 8, 10, 255), width=int(0.8 * S))
    od.polygon(sc([(188, 82), (198, 80), (196, 86), (189, 86)]), fill=YEL)                                    # the eye, yellow, narrowed
    od.ellipse(sc([(192, 82), (195, 85)]), fill=(10, 10, 10, 255))
    for x, y in ((60, 159), (176, 157)):
        for k in range(3): od.line(sc([(x + k * 2 - 1, y), (x + k * 2, y + 2.4)]), fill=(200, 200, 200, 255), width=int(0.5 * S))
    return out


def wolf_top():
    im = new(); cx = 112; rnd = random.Random(5371)
    lay = new(); ld = ImageDraw.Draw(lay)
    leg(ld, [(cx - 12, 70), (cx - 24, 58), (cx - 30, 44)], 6, WLEG)          # fore legs: one reaching, one back
    leg(ld, [(cx + 12, 74), (cx + 22, 84), (cx + 28, 96)], 6, WLEG)
    leg(ld, [(cx - 12, 136), (cx - 24, 150), (cx - 30, 166)], 6.5, WLEG)     # hind legs: one pushing out to the side, skating
    leg(ld, [(cx + 12, 134), (cx + 26, 128), (cx + 40, 132)], 6.5, WLEG)
    tsp = spline([(cx, 150), (cx - 4, 176), (cx + 4, 200), (cx + 12, 220)], 10)
    tt, tb = tubei(tsp, [12, 18, 14, 6]); tail = poly(tt, tb)
    body = spline([(cx, 52), (cx + 13, 66), (cx + 15, 86), (cx + 11, 114), (cx + 13, 140), (cx + 6, 154), (cx - 6, 154), (cx - 13, 140), (cx - 11, 114), (cx - 15, 86), (cx - 13, 66), (cx, 52)], 10)
    head = blob(cx, 46, 12, 13)
    snout = [(cx - 6, 36), (cx - 3, 12), (cx + 3, 12), (cx + 6, 36)]
    ears = [[(cx - 12, 44), (cx - 16, 28), (cx - 5, 38)], [(cx + 12, 44), (cx + 16, 28), (cx + 5, 38)]]
    ld.polygon(sc(tail), fill=WC)
    ld.polygon(sc(body), fill=WC)
    ld.polygon(sc(head), fill=WC)
    ld.polygon(sc(snout), fill=WC)
    for e in ears: ld.polygon(sc(e), fill=WCD)
    sh = new(); ImageDraw.Draw(sh).line(sc([(cx, 52), (cx, 154)]), fill=WCD[:3] + (230,), width=int(8 * S))
    lay.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(3 * S)), body + tail))
    st = new(); std = ImageDraw.Draw(st)
    for s in (-1, 1): std.line(sc([(cx + s * 11, 70), (cx + s * 10, 146)]), fill=YEL, width=int(2 * S))
    lay.alpha_composite(clip_to(st, body))
    tp = new(); ImageDraw.Draw(tp).ellipse(sc([(cx + 2, 208), (cx + 22, 228)]), fill=YEL)
    lay.alpha_composite(clip_to(tp.filter(ImageFilter.GaussianBlur(1.5 * S)), tail))
    fu = new(); fd = ImageDraw.Draw(fu)
    for _ in range(170):
        x, y = cx + rnd.uniform(-13, 13), rnd.uniform(56, 216)
        fd.line(sc([(x, y), (x + rnd.uniform(-1, 1), y + 4)]), fill=(84, 88, 100, 120), width=int(0.6 * S))
    lay.alpha_composite(clip_to(fu, body + tail))
    im.alpha_composite(lay)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    for e in ears: od.polygon(sc([e[1], ((e[1][0] * 2 + e[0][0]) / 3, (e[1][1] * 2 + e[0][1]) / 3), ((e[1][0] * 2 + e[2][0]) / 3, (e[1][1] * 2 + e[2][1]) / 3)]), fill=YEL)
    for s in (-1, 1): od.polygon(sc([(cx + s * 4, 36), (cx + s * 9, 34), (cx + s * 8, 39)]), fill=YEL)
    od.ellipse(sc([(cx - 2.6, 9), (cx + 2.6, 14)]), fill=(8, 8, 10, 255))
    return out


# ---- the bush dog
BD_HEAD, BD_BODY, BD_DARK, BD_LEG = (190, 112, 56, 255), (138, 76, 40, 255), (70, 40, 24, 255), (56, 34, 22, 255)


def bushdog_side():
    im = new(); rnd = random.Random(5372)
    d = ImageDraw.Draw(im)
    far = (40, 24, 16, 255)
    leg(d, [(72, 132), (66, 144), (68, 154)], 7, far)
    leg(d, [(150, 132), (158, 144), (160, 154)], 7, far)
    tsp = spline([(52, 116), (38, 120), (26, 126)], 8)                       # a short tail, held low
    tt, tb = tubei(tsp, [14, 14, 8]); tail = poly(tt, tb)
    bsp = spline([(48, 118), (80, 108), (120, 106), (156, 108), (170, 112)], 10)
    bt, bb = tubei(bsp, [24, 36, 38, 36, 28])                                # long, low, stocky
    body = poly(bt, bb)
    head = blob(180, 108, 16, 14)
    snout = [(188, 100), (208, 108), (208, 116), (188, 122)]
    ears = [blob(172, 94, 5, 4.5), blob(184, 94, 5, 4.5)]                    # small round ears
    lay = new(); ld = ImageDraw.Draw(lay)
    ld.polygon(sc(ears[0]), fill=BD_DARK)
    ld.polygon(sc(tail), fill=BD_DARK)
    ld.polygon(sc(body), fill=BD_BODY)
    ld.polygon(sc(head), fill=BD_HEAD)
    ld.polygon(sc(snout), fill=BD_HEAD)
    ld.polygon(sc(ears[1]), fill=BD_HEAD)
    leg(ld, [(84, 132), (80, 146), (84, 156)], 8, BD_LEG)
    leg(ld, [(158, 128), (154, 144), (160, 156)], 8, BD_LEG)
    gr = new(); gd = ImageDraw.Draw(gr)                                      # tawny at the shoulders, darker to the rump and belly
    gd.rectangle(sc([(120, 80), (220, 140)]), fill=BD_HEAD[:3] + (230,))
    gd.rectangle(sc([(0, 80), (80, 150)]), fill=BD_DARK[:3] + (200,))
    lay.alpha_composite(clip_to(gr.filter(ImageFilter.GaussianBlur(14 * S)), body))
    bl = new(); ImageDraw.Draw(bl).line(sc([(x, y - 2) for x, y in bb]), fill=BD_DARK[:3] + (220,), width=int(6 * S))
    lay.alpha_composite(clip_to(bl.filter(ImageFilter.GaussianBlur(2.5 * S)), body))
    lt = new(); ImageDraw.Draw(lt).line(sc([(x, y + 4) for x, y in bt[6:-6]]), fill=(226, 160, 96, 160), width=int(5 * S))
    lay.alpha_composite(clip_to(lt.filter(ImageFilter.GaussianBlur(3 * S)), body))
    fur(lay, bt, rnd, 140, (96, 52, 28, 130), -4, 1.0, 12, body)
    im.alpha_composite(lay)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    for e in ears: od.polygon(sc(blob(e[0][0] - 5 + 5, sum(y for x, y in e) / len(e), 2.6, 2.4)), fill=(90, 54, 34, 255))
    od.ellipse(sc([(204, 108), (210, 114)]), fill=(14, 8, 6, 255))
    od.line(sc([(207, 117), (194, 119)]), fill=(40, 20, 12, 255), width=int(0.8 * S))
    od.ellipse(sc([(186, 101), (193, 107)]), fill=(14, 8, 6, 255))
    od.ellipse(sc([(187.5, 102), (189.6, 104)]), fill=(255, 255, 255, 220))
    od.arc(sc([(170, 96), (184, 106)]), 200, 330, fill=(110, 60, 30, 255), width=int(0.8 * S))
    for x, y in ((86, 157), (162, 157)):
        for k in range(3): od.line(sc([(x + k * 2 - 2, y), (x + k * 2 - 1, y + 2.4)]), fill=(220, 210, 190, 255), width=int(0.5 * S))
    return out


def bushdog_top():
    im = new(); cx = 112; rnd = random.Random(5373)
    lay = new(); ld = ImageDraw.Draw(lay)
    for s in (-1, 1):
        leg(ld, [(cx + s * 18, 72), (cx + s * 28, 78), (cx + s * 30, 70)], 8, BD_LEG)
        leg(ld, [(cx + s * 18, 140), (cx + s * 30, 146), (cx + s * 32, 156)], 8, BD_LEG)
    tsp = spline([(cx, 160), (cx + 4, 178), (cx + 2, 190)], 8)
    tt, tb = tubei(tsp, [14, 12, 6]); tail = poly(tt, tb)
    body = spline([(cx, 52), (cx + 18, 66), (cx + 21, 100), (cx + 20, 140), (cx + 12, 162), (cx - 12, 162), (cx - 20, 140), (cx - 21, 100), (cx - 18, 66), (cx, 52)], 10)
    head = blob(cx, 46, 15, 15)
    snout = [(cx - 7, 36), (cx - 4, 20), (cx + 4, 20), (cx + 7, 36)]
    ld.polygon(sc(tail), fill=BD_DARK)
    ld.polygon(sc(body), fill=BD_BODY)
    ld.polygon(sc(head), fill=BD_HEAD)
    ld.polygon(sc(snout), fill=BD_HEAD)
    for s in (-1, 1): ld.polygon(sc(blob(cx + s * 13, 38, 5, 4.5)), fill=BD_HEAD)
    gr = new(); gd = ImageDraw.Draw(gr)
    gd.rectangle(sc([(60, 40), (170, 96)]), fill=BD_HEAD[:3] + (230,))
    gd.rectangle(sc([(60, 140), (170, 200)]), fill=BD_DARK[:3] + (200,))
    lay.alpha_composite(clip_to(gr.filter(ImageFilter.GaussianBlur(14 * S)), body))
    fu = new(); fd = ImageDraw.Draw(fu)
    for _ in range(170):
        x, y = cx + rnd.uniform(-19, 19), rnd.uniform(56, 186)
        fd.line(sc([(x, y), (x + rnd.uniform(-1, 1), y + 4)]), fill=(96, 52, 28, 120), width=int(0.6 * S))
    lay.alpha_composite(clip_to(fu, body + tail))
    im.alpha_composite(lay)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        od.polygon(sc(blob(cx + s * 13, 38, 2.6, 2.3)), fill=(90, 54, 34, 255))
        od.ellipse(sc([(cx + s * 7 - 2.2, 30), (cx + s * 7 + 2.2, 34.4)]), fill=(14, 8, 6, 255))
    od.ellipse(sc([(cx - 2.6, 17), (cx + 2.6, 22)]), fill=(14, 8, 6, 255))
    return out


save_all('Fish_Pit_SpeedSkateShark', wolf_side(), wolf_top())
save_all('Fish_Pit_EggWarden', bushdog_side(), bushdog_top())
print('ok')
