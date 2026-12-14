# Redraw: two of the plainest creatures of the pit, given their character.
#   Fish_Pit_Fangtooth  the pressing dark: was a dark blob with a red mouth. Now mostly head: a great bony head sculpted
#                       with pale ridges and pits (its mucus canals), a small eye, the mouth agape with its fangs - the
#                       two great ones of the lower jaw so long they go up past the snout - and a short, rough-scaled
#                       body, dark brown going to violet, low fins, a small tail
#   Fish_Pit_Gulper     the black maw, at night: was a thin line with a black triangle. Now the gulper as it is: a
#                       tiny eye at the tip of the snout, the long thin jaws and the vast pouch of a mouth hanging
#                       from them, loose black skin creased and stretched, a slender body running back into a whip
#                       of a tail, red lights along it and the pink lure at its tip, glowing
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_fanggulper.py "<mod>/Textures/OpenSeas"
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






def soft_glow(out, pts_r, col, blur, a=38):
    # a faint glow laid over the finished drawing: never above alpha a, so it stays out of the fill boxes
    g = new(); gd = ImageDraw.Draw(g)
    for x, y, r in pts_r: gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col + (255,))
    g = g.filter(ImageFilter.GaussianBlur(blur * S))
    al = g.split()[3].point(lambda v: min(a, v))
    g.putalpha(al)
    out.alpha_composite(g)


def fang(d, base, tip, w, col=(232, 222, 196, 255)):
    bx, by = base; tx, ty = tip
    a = math.atan2(ty - by, tx - bx); nx, ny = -math.sin(a), math.cos(a)
    mid = ((bx + tx) / 2 + nx * w * 0.6, (by + ty) / 2 + ny * w * 0.6)
    pts = curve((bx - nx * w, by - ny * w), (mid[0] - nx * w * 0.5, mid[1] - ny * w * 0.5), tip, 10) + curve(tip, (mid[0] + nx * w * 0.5, mid[1] + ny * w * 0.5), (bx + nx * w, by + ny * w), 10)
    d.polygon(sc(pts), fill=col)
    d.line(sc(pts + [pts[0]]), fill=OL, width=int(0.7 * S), joint='curve')
    d.line(sc(curve((bx - nx * w * 0.3, by - ny * w * 0.3), mid, tip, 8)), fill=(255, 250, 236, 200), width=int(0.6 * S))


# ---------------------------------------------------------------- the fangtooth
FT_BODY = (58, 42, 46, 255)
FT_HEAD = (74, 58, 56, 255)


def fang_side():
    rnd = random.Random(4151)
    im = new(); d = ImageDraw.Draw(im)
    # the tail and its fin first, under the body
    tail = spline([(166, 96), (190, 82), (200, 84), (196, 98), (200, 112), (190, 114), (166, 104)], 8)
    d.polygon(sc(tail), fill=(48, 36, 44, 255))
    for k in range(6):
        t = k / 5.0
        d.line(sc([(170, 100), (196, 84 + t * 28)]), fill=(34, 26, 32, 200), width=int(0.6 * S))
    # dorsal and anal fins, low
    d.polygon(sc(spline([(112, 62), (130, 54), (152, 62), (160, 76), (140, 72)], 8)), fill=(50, 38, 46, 255))
    d.polygon(sc(spline([(128, 126), (146, 132), (160, 122), (164, 110), (144, 118)], 8)), fill=(50, 38, 46, 255))
    # the body: the head nearly as deep as it is long, the rest falling away to the tail
    top = spline([(40, 98), (46, 80), (62, 64), (88, 56), (116, 60), (142, 72), (160, 86), (170, 96)], 10)
    bot = spline([(170, 102), (156, 112), (132, 124), (106, 134), (84, 138), (64, 132), (48, 124)], 10)
    body = top + bot
    d.polygon(sc(body), fill=FT_BODY)
    # the head's bony plates, lighter, and the gill cover's edge
    head = spline([(40, 98), (46, 80), (62, 64), (88, 56), (104, 58), (108, 80), (102, 104), (98, 128), (84, 138), (64, 132), (48, 124), (40, 104)], 10)
    hm = mask_of(head)
    lay = new(); ImageDraw.Draw(lay).polygon(sc(head), fill=FT_HEAD)
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    d.line(sc(spline([(104, 58), (110, 82), (104, 106), (98, 130)], 10)), fill=OL, width=int(1.2 * S), joint='curve')
    d.line(sc(spline([(100, 62), (104, 84), (99, 106), (93, 128)], 10)), fill=(110, 92, 86, 200), width=int(0.8 * S), joint='curve')
    # the sculpting: ridges and canals over the skull, pits along them
    for path in ([(50, 84), (62, 72), (80, 66), (96, 68)], [(56, 96), (70, 86), (86, 82), (98, 88)], [(70, 74), (74, 92), (70, 106)],
                 [(84, 64), (88, 80), (90, 96), (86, 112)], [(60, 126), (74, 124), (88, 120), (96, 112)]):
        pts = spline(path, 10)
        d.line(sc(pts), fill=(36, 26, 28, 255), width=int(1.6 * S), joint='curve')
        d.line(sc([(x - 0.4, y - 0.5) for x, y in pts]), fill=(140, 122, 110, 230), width=int(0.8 * S), joint='curve')
        for i in range(6, len(pts) - 4, 14):
            x, y = pts[i]
            d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=(30, 22, 24, 255))
            d.ellipse(sc([(x - 1.2, y - 1.2), (x + 0.1, y + 0.1)]), fill=(150, 132, 120, 170))
    # the mouth: agape, the lower jaw dropped, the lips pale
    mouth = spline([(36, 98), (56, 101), (78, 105), (92, 112), (78, 119), (58, 124), (40, 128)], 8)
    d.polygon(sc(mouth), fill=(92, 22, 32, 255))
    d.polygon(sc(spline([(46, 104), (64, 107), (84, 112), (64, 119), (48, 122)], 6)), fill=(40, 8, 16, 255))
    d.line(sc(spline([(36, 98), (56, 101), (78, 105), (92, 112)], 8)), fill=(150, 120, 112, 255), width=int(1.4 * S), joint='curve')
    d.line(sc(spline([(92, 112), (78, 119), (58, 124), (40, 128)], 8)), fill=(150, 120, 112, 255), width=int(1.4 * S), joint='curve')
    # rough little scales over the body behind the head
    bmask = mask_of(body)
    for _ in range(420):
        x, y = rnd.uniform(104, 170), rnd.uniform(58, 136)
        if not bmask.getpixel((int(x * S), int(y * S))) or hm.getpixel((int(x * S), int(y * S))): continue
        c = lerp_c((40, 28, 36), (96, 72, 82), rnd.random())
        d.arc(sc([(x - 1.6, y - 1.2), (x + 1.6, y + 1.2)]), 200, 340, fill=c + (220,), width=int(0.5 * S))
    # violet sheen along the back, darker belly
    shade(im, mask_of(spline([(90, 56), (130, 62), (162, 86), (150, 80), (120, 70), (92, 66)], 8)), (120, 80, 130, 90), 3)
    shade(im, mask_of(spline([(70, 136), (110, 132), (160, 110), (150, 124), (110, 140), (72, 142)], 8)), (20, 12, 16, 150), 3)
    d = ImageDraw.Draw(im)
    # pectoral fin, small, behind the gill cover
    d.polygon(sc(spline([(108, 100), (124, 94), (130, 104), (118, 110)], 8)), fill=(66, 50, 60, 230))
    for k in range(4): d.line(sc([(110, 102), (126 + k, 96 + k * 3.5)]), fill=(40, 30, 38, 200), width=int(0.5 * S))
    # the fangs: the upper ones down, the lower ones up, the two great lower ones past the snout
    for bx, ty, w in ((42, 116, 1.9), (53, 118, 2.0), (68, 117, 1.6), (82, 115, 1.2)):
        fang(d, (bx, 99 + (bx - 36) * 0.12), (bx + 1.5, ty), w)
    fang(d, (46, 126), (40, 76), 3.0)
    fang(d, (60, 123), (56, 82), 2.8)
    fang(d, (74, 120), (73, 106), 1.6)
    # the eye, small, high on the head
    eye(d, 72, 80, 3.2, iris=(30, 34, 52, 255))
    d.arc(sc([(68.2, 76.2), (75.8, 83.8)]), 180, 330, fill=(90, 120, 170, 200), width=int(0.6 * S))
    return outlined(im)


def lerp_c(a, b, t):
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3))


def fang_top():
    rnd = random.Random(4152)
    im = new(); d = ImageDraw.Draw(im)
    # head up: a broad blunt skull, the body narrowing behind it to a small tail
    d.polygon(sc(spline([(112, 168), (98, 190), (104, 198), (112, 188), (120, 198), (126, 190), (112, 168)], 8)), fill=(48, 36, 44, 255))
    outline = spline([(112, 42), (132, 46), (146, 62), (148, 86), (140, 112), (128, 140), (118, 164), (112, 172), (106, 164), (96, 140), (84, 112), (76, 86), (78, 62), (92, 46), (112, 42)], 10)
    d.polygon(sc(outline), fill=FT_BODY)
    head = spline([(112, 42), (132, 46), (146, 62), (148, 86), (142, 104), (112, 110), (82, 104), (76, 86), (78, 62), (92, 46), (112, 42)], 10)
    d.polygon(sc(head), fill=FT_HEAD)
    d.line(sc(spline([(80, 102), (112, 112), (144, 102)], 10)), fill=OL, width=int(1.2 * S))
    d.line(sc(spline([(82, 106), (112, 116), (142, 106)], 10)), fill=(110, 92, 86, 200), width=int(0.8 * S))
    for path in ([(96, 52), (100, 70), (98, 90)], [(128, 52), (124, 70), (126, 90)], [(112, 50), (112, 74), (112, 98)], [(86, 70), (100, 76), (112, 78), (124, 76), (138, 70)]):
        pts = spline(path, 10)
        d.line(sc(pts), fill=(36, 26, 28, 255), width=int(1.6 * S), joint='curve')
        d.line(sc([(x - 0.4, y - 0.5) for x, y in pts]), fill=(140, 122, 110, 230), width=int(0.8 * S), joint='curve')
        for i in range(6, len(pts) - 4, 14):
            x, y = pts[i]
            d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=(30, 22, 24, 255))
    for _ in range(260):
        x, y = rnd.uniform(90, 134), rnd.uniform(112, 166)
        if abs(x - 112) > (166 - y) * 0.5 + 2: continue
        c = lerp_c((40, 28, 36), (96, 72, 82), rnd.random())
        d.arc(sc([(x - 1.6, y - 1.2), (x + 1.6, y + 1.2)]), 200, 340, fill=c + (220,), width=int(0.5 * S))
    shade(im, mask_of(spline([(106, 112), (118, 112), (116, 166), (108, 166)], 6)), (120, 80, 130, 90), 3)
    d = ImageDraw.Draw(im)
    # pectorals spread
    for s in (-1, 1):
        d.polygon(sc([(112 + s * 30, 108), (112 + s * 46, 116), (112 + s * 40, 126), (112 + s * 28, 118)]), fill=(66, 50, 60, 230))
    # the fangs, out past the snout
    for x, L, w in ((98, 12, 2.2), (106, 18, 2.4), (118, 18, 2.4), (126, 12, 2.2), (90, 6, 1.4), (134, 6, 1.4)):
        fang(d, (x, 48), (x + (x - 112) * 0.1, 48 - L), w)
    eye(d, 82, 72, 3.0, iris=(30, 34, 52, 255))
    eye(d, 142, 72, 3.0, iris=(30, 34, 52, 255))
    return outlined(im)


# ---------------------------------------------------------------- the gulper
GU_SKIN = (34, 28, 40, 255)


def gulp_side():
    rnd = random.Random(4153)
    im = new(); d = ImageDraw.Draw(im)
    # the whip of a tail, curling away
    spine = spline([(96, 92), (120, 96), (144, 104), (164, 100), (182, 110), (198, 126), (206, 142), (200, 152)], 12)
    ws = []
    for i in range(len(spine)):
        t = i / (len(spine) - 1.0)
        ws.append(max(1.2, 13 * (1 - t) ** 1.4))
    top, bot = tube(spine, ws)
    d.polygon(sc(top + bot[::-1]), fill=GU_SKIN)
    # a fringe of fin along the back and belly, thin
    for i in range(4, len(spine) - 6, 2):
        x, y = top[i]; x2, y2 = bot[i]
        d.line(sc([(x, y), (x + 1, y - 2.2)]), fill=(70, 50, 74, 200), width=int(0.6 * S))
        d.line(sc([(x2, y2), (x2 + 1, y2 + 2.2)]), fill=(70, 50, 74, 200), width=int(0.6 * S))
    # the pouch of a mouth: long thin jaws from the snout to the hinge, and the loose skin slung below them
    upper = spline([(26, 78), (50, 80), (76, 86), (98, 90)], 10)
    pouch = spline([(30, 82), (34, 106), (46, 134), (66, 152), (86, 150), (98, 130), (100, 102)], 12)
    d.polygon(sc(upper + pouch[::-1]), fill=(48, 34, 54, 255))
    # the inside of the mouth, darker, seen through the gape
    d.polygon(sc(spline([(32, 84), (56, 88), (84, 96), (96, 104), (90, 124), (72, 140), (54, 136), (40, 116), (34, 96)], 10)), fill=(22, 14, 26, 255))
    # the skin creased and stretched: folds running from the jaw down into the pouch
    for k in range(7):
        t = k / 6.0
        x0 = 36 + t * 56
        pts = spline([(x0, 86 + t * 6), (x0 + 6 - t * 4, 112 + 6 * math.sin(k)), (x0 + 10 - t * 12, 140 - abs(t - 0.5) * 24)], 8)
        d.line(sc(pts), fill=(92, 66, 98, 150), width=int(0.8 * S), joint='curve')
    d.line(sc(pouch), fill=(110, 80, 120, 200), width=int(1.0 * S), joint='curve')
    # the jaws themselves, bony and thin
    d.line(sc(upper), fill=OL, width=int(3.0 * S), joint='curve')
    d.line(sc(upper), fill=(80, 66, 84, 255), width=int(1.6 * S), joint='curve')
    lower = spline([(30, 82), (52, 90), (78, 98), (100, 102)], 10)
    d.line(sc(lower), fill=OL, width=int(2.6 * S), joint='curve')
    d.line(sc(lower), fill=(74, 60, 80, 255), width=int(1.2 * S), joint='curve')
    # tiny teeth along the jaws
    for i in range(2, len(upper) - 2, 3):
        x, y = upper[i]; d.line(sc([(x, y + 1.0), (x + 0.4, y + 2.6)]), fill=(210, 200, 190, 230), width=int(0.5 * S))
    # the head behind the jaws: a little bulge, the gill pore, the pectoral fin a scrap
    d.ellipse(sc([(88, 84), (108, 100)]), fill=GU_SKIN)
    d.ellipse(sc([(102, 94), (106, 98)]), fill=(14, 10, 16, 255))
    d.polygon(sc([(106, 94), (114, 90), (114, 98)]), fill=(70, 50, 74, 230))
    # the tiny eye, right at the tip of the snout
    eye(d, 30, 76, 1.8, iris=(20, 20, 30, 255))
    # the lateral line, and the red lights along the body
    line = [((top[i][0] + bot[i][0]) / 2, (top[i][1] + bot[i][1]) / 2) for i in range(len(spine))]
    d.line(sc(line[:-8]), fill=(66, 50, 70, 200), width=int(0.5 * S), joint='curve')
    reds = []
    for i in range(3, len(line) - 10, 5):
        x, y = line[i]
        d.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=(214, 40, 52, 255))
        d.ellipse(sc([(x - 0.5, y - 0.7), (x + 0.1, y - 0.1)]), fill=(255, 190, 190, 255))
        reds.append((x, y, 3))
    # the lure at the tail's tip: a pink bulb and its tassel
    tx, ty = spine[-1]
    for a in (-0.6, 0, 0.6):
        d.line(sc([(tx, ty), (tx + math.cos(a + 1.9) * 5, ty + math.sin(a + 1.9) * 5)]), fill=(240, 120, 160, 220), width=int(0.6 * S))
    d.ellipse(sc([(tx - 3.2, ty - 3.2), (tx + 3.2, ty + 3.2)]), fill=(246, 110, 150, 255))
    d.ellipse(sc([(tx - 1.6, ty - 2.2), (tx + 0.4, ty - 0.4)]), fill=(255, 220, 230, 255))
    # sheen on the pouch
    shade(im, mask_of(spline([(40, 100), (60, 118), (74, 140), (60, 130), (44, 112)], 8)), (130, 100, 150, 70), 3)
    out = outlined(im)
    soft_glow(out, reds, (255, 50, 60), 2.0, a=34)
    soft_glow(out, [(tx, ty, 7)], (255, 110, 160), 4.0, a=38)
    return out


def gulp_top():
    rnd = random.Random(4154)
    im = new(); d = ImageDraw.Draw(im)
    # head up: the gape seen from above, a broad triangle of jaw with the pouch bulging either side, and the whip
    spine = spline([(112, 92), (108, 116), (118, 140), (106, 164), (114, 186), (122, 200)], 12)
    ws = [max(1.2, 12 * (1 - i / (len(spine) - 1.0)) ** 1.3) for i in range(len(spine))]
    top, bot = tube(spine, ws)
    d.polygon(sc(top + bot[::-1]), fill=GU_SKIN)
    pouch = spline([(112, 30), (132, 44), (148, 66), (144, 86), (124, 96), (112, 98), (100, 96), (80, 86), (76, 66), (92, 44), (112, 30)], 10)
    d.polygon(sc(pouch), fill=(48, 34, 54, 255))
    for k in range(5):
        t = (k + 1) / 6.0
        d.line(sc(spline([(112, 34), (112 + (t - 0.5) * 50, 62), (112 + (t - 0.5) * 44, 92)], 8)), fill=(92, 66, 98, 150), width=int(0.8 * S), joint='curve')
    for s in (-1, 1):
        jaw = spline([(112, 30), (112 + s * 20, 54), (112 + s * 26, 82), (112 + s * 12, 96)], 10)
        d.line(sc(jaw), fill=OL, width=int(3.0 * S), joint='curve')
        d.line(sc(jaw), fill=(80, 66, 84, 255), width=int(1.6 * S), joint='curve')
        eye(d, 112 + s * 3.2, 34, 1.6, iris=(20, 20, 30, 255))
        d.polygon(sc([(112 + s * 8, 100), (112 + s * 15, 104), (112 + s * 9, 108)]), fill=(70, 50, 74, 230))
    shade(im, mask_of(spline([(92, 50), (104, 70), (98, 86), (84, 74)], 8)), (130, 100, 150, 70), 3)
    d = ImageDraw.Draw(im)
    reds = []
    for i in range(4, len(spine) - 10, 5):
        x, y = spine[i]
        d.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=(214, 40, 52, 255))
        reds.append((x, y, 3))
    tx, ty = spine[-1]
    d.ellipse(sc([(tx - 3.2, ty - 3.2), (tx + 3.2, ty + 3.2)]), fill=(246, 110, 150, 255))
    d.ellipse(sc([(tx - 1.6, ty - 2.2), (tx + 0.4, ty - 0.4)]), fill=(255, 220, 230, 255))
    out = outlined(im)
    soft_glow(out, reds, (255, 50, 60), 2.0, a=34)
    soft_glow(out, [(tx, ty, 7)], (255, 110, 160), 4.0, a=38)
    return out


# save_all('Fish_Pit_Fangtooth', fang_side(), fang_top(), flip=True)   # redrawn in art_redraw595.py
# redrawn in art_redraw592.py: save_all('Fish_Pit_Gulper', gulp_side(), gulp_top(), flip=True)
print('gulper ok')
