# Redraws (14 Dec): two more of the dullest drawings in the cesspit, done again.
#   Fish_Pit_GutterEel    the gutter coypu of the drowned bowling alley: a great wet brown water rat as big as a dog,
#                         its fur in dark wet spikes, a blunt pale muzzle bristling with white whiskers, bright orange
#                         front teeth, big webbed hind feet and a long round scaly tail; side on, and from above
#   Fish_Pit_SandDollar   the sand dollar of the bone choir: a flat round urchin furred velvet purple-brown, a five-
#                         petalled flower of pores on its back, five keyhole slots through it, a rim of fine spines;
#                         tilted on edge, and from above
#   python art_redraw_coypu_sanddollar.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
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



# the side view is drawn a little bigger than the canvas and brought in: KX scales it, OX moves it
KX, OX = 1.0, 0.0


def sc(pts): return [((x * KX + OX) * S, (y * KX + (1 - KX) * 112) * S) for x, y in pts]


# ---- the gutter coypu
CB, CD, CL, CM = (118, 84, 54, 255), (78, 54, 34, 255), (168, 132, 96, 255), (214, 204, 186, 255)
TEETH, TAIL, FOOT = (246, 140, 28, 255), (76, 68, 64, 255), (120, 96, 96, 255)


def fur(im, body, rnd, n, col, length, angle, spread=0.5):
    g = new(); gd = ImageDraw.Draw(g)
    xs = [p[0] for p in body]; ys = [p[1] for p in body]
    for k in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        a = angle + rnd.uniform(-spread, spread); L = length * rnd.uniform(0.6, 1.3)
        gd.line(sc([(x, y), (x + math.cos(a) * L, y + math.sin(a) * L)]), fill=col, width=int(rnd.uniform(0.8, 1.6) * S))
    im.alpha_composite(clip_to(g, body))


def coypu_side():
    global KX, OX
    KX, OX = 0.88, 4.0
    im = new(); d = ImageDraw.Draw(im)
    rnd = random.Random(7101)
    # the tail, long and round and scaly, behind everything
    tail = spline([(70, 130), (48, 138), (28, 150), (12, 164), (4, 172)], 10)
    top, bot = tube(tail, [12 - 10 * i / (len(tail) - 1) for i in range(len(tail))])
    tp = poly(top, bot)
    d.polygon(sc(tp), fill=TAIL)
    g = new(); gd = ImageDraw.Draw(g)
    for i in range(2, len(tail) - 1, 2):
        x, y = tail[i]; gd.line(sc([(x - 1, y - 7), (x + 2, y + 7)]), fill=(52, 46, 42, 255), width=int(0.8 * S))
    im.alpha_composite(clip_to(g, tp))
    d = ImageDraw.Draw(im)
    # the far legs
    d.polygon(sc(spline([(92, 142), (86, 164), (96, 170), (104, 150)], 6)), fill=CD)
    d.polygon(sc(spline([(162, 144), (160, 162), (170, 166), (172, 148)], 6)), fill=CD)
    body = spline([(62, 128), (72, 96), (104, 78), (148, 76), (178, 86), (196, 100), (206, 122), (196, 142), (160, 152), (112, 154), (76, 148), (62, 130)], 12)
    d.polygon(sc(body), fill=CB)
    head = spline([(178, 90), (196, 78), (218, 84), (232, 100), (236, 114), (226, 124), (204, 126), (184, 120)], 10)
    d.polygon(sc(head), fill=CB)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc(spline([(70, 140), (110, 150), (170, 146), (196, 132), (150, 128), (90, 132)], 8)), fill=CL)      # the paler belly
    gd.polygon(sc(spline([(64, 118), (84, 86), (130, 74), (180, 82), (150, 92), (100, 100)], 8)), fill=CD)             # the darker back
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(4 * S)), body))
    fur(im, body, rnd, 220, (60, 40, 24, 200), 6, math.pi * 0.55)                                                    # wet spikes, combed down and back
    fur(im, body, rnd, 80, (176, 140, 100, 160), 4, math.pi * 0.6)
    fur(im, head, rnd, 60, (60, 40, 24, 200), 4, math.pi * 0.7)
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(216, 104), (230, 100), (238, 110), (232, 120), (216, 120)], 8)), fill=CM)                    # the pale muzzle
    d.ellipse(sc([(234, 100), (242, 108)]), fill=(40, 30, 30, 255))                                                    # the nose
    # the near legs: a small front paw, a big webbed hind foot
    d.polygon(sc(spline([(178, 138), (182, 160), (192, 164), (190, 140)], 6)), fill=CB)
    hf = spline([(96, 140), (90, 162), (78, 170), (112, 172), (112, 150)], 6)
    d.polygon(sc(hf), fill=CB)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    web = [(70, 168), (80, 176), (92, 172), (104, 177), (116, 172)]
    od.polygon(sc(web + [(112, 166), (78, 166)]), fill=FOOT, outline=OL)                                              # the webbed toes
    for x in (80, 92, 104): od.line(sc([(x, 168), (x - 2, 176)]), fill=OL, width=int(0.8 * S))
    od.polygon(sc([(184, 162), (196, 162), (196, 166), (184, 166)]), fill=FOOT, outline=OL)
    # the teeth
    od.polygon(sc([(221, 120), (233, 120), (232, 138), (222, 138)]), fill=OL)
    od.polygon(sc([(222.3, 121), (231.7, 121), (230.8, 136.8), (223.2, 136.8)]), fill=TEETH)
    od.line(sc([(227, 121), (227, 136.8)]), fill=(150, 80, 20, 255), width=int(0.8 * S))
    # the ear, the eye, the whiskers
    od.ellipse(sc([(186, 78), (198, 90)]), fill=OL); od.ellipse(sc([(187.5, 79.5), (196.5, 88.5)]), fill=(150, 110, 90, 255))
    eye(od, 210, 94, 3.6, iris=(20, 14, 10, 255))
    for k in range(6):
        a = -0.5 + k * 0.2
        od.line(sc([(232, 114), (232 + math.cos(a) * 22, 114 + math.sin(a) * 12)]), fill=(240, 240, 236, 255), width=int(0.7 * S))
    # a sheen of wet on the back
    od.line(sc(spline([(96, 86), (130, 78), (160, 80)], 8)), fill=(230, 220, 200, 140), width=int(1.4 * S))
    KX, OX = 1.0, 0.0
    return out


def coypu_top():
    im = new(); d = ImageDraw.Draw(im)
    rnd = random.Random(7102)
    cx = 112
    tail = spline([(cx, 170), (cx + 6, 190), (cx - 2, 206), (cx + 4, 220)], 8)
    top, bot = tube(tail, [11 - 9 * i / (len(tail) - 1) for i in range(len(tail))])
    d.polygon(sc(poly(top, bot)), fill=TAIL)
    for s in (-1, 1):
        d.polygon(sc([(cx + s * 26, 150), (cx + s * 46, 168), (cx + s * 40, 180), (cx + s * 22, 166)]), fill=FOOT)     # the big webbed hind feet
        d.polygon(sc(spline([(cx + s * 22, 70), (cx + s * 36, 78), (cx + s * 32, 88), (cx + s * 20, 84)], 6)), fill=CB)
    body = spline([(cx, 46), (cx + 26, 60), (cx + 36, 100), (cx + 32, 150), (cx + 14, 174), (cx - 14, 174), (cx - 32, 150), (cx - 36, 100), (cx - 26, 60), (cx, 46)], 12)
    d.polygon(sc(body), fill=CB)
    head = spline([(cx, 14), (cx + 14, 24), (cx + 22, 48), (cx + 16, 66), (cx - 16, 66), (cx - 22, 48), (cx - 14, 24), (cx, 14)], 10)
    d.polygon(sc(head), fill=CB)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc([(cx - 10, 50), (cx + 10, 50), (cx + 14, 170), (cx - 14, 170)]), fill=CD)
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(5 * S)), body))
    fur(im, body, rnd, 220, (60, 40, 24, 200), 6, math.pi * 0.5, 0.35)
    fur(im, head, rnd, 40, (60, 40, 24, 200), 4, math.pi * 0.5, 0.35)
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(cx - 8, 16), (cx + 8, 16), (cx + 10, 28), (cx - 10, 28)], 6)), fill=CM)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.rectangle(sc([(cx - 3.5, 8), (cx + 3.5, 14)]), fill=OL); od.rectangle(sc([(cx - 2.6, 8.8), (cx + 2.6, 13.4)]), fill=TEETH)
    for s in (-1, 1):
        od.ellipse(sc([(cx + s * 20 - 5, 50), (cx + s * 20 + 5, 60)]), fill=OL)
        od.ellipse(sc([(cx + s * 20 - 3.6, 51.4), (cx + s * 20 + 3.6, 58.6)]), fill=(150, 110, 90, 255))
        eye(od, cx + s * 13, 36, 3.0, iris=(20, 14, 10, 255))
        for k in range(4):
            a = (0.2 + k * 0.22) * (1 if s > 0 else -1)
            od.line(sc([(cx + s * 8, 22), (cx + s * 8 + s * math.cos(abs(a)) * 20, 22 - math.sin(abs(a)) * 10 + k * 4)]), fill=(240, 240, 236, 255), width=int(0.7 * S))
    return out


# ---- the sand dollar
SD, SDD, SDL, PET = (124, 84, 112, 255), (88, 56, 80, 255), (168, 128, 152, 255), (232, 206, 222, 255)


def dollar_face(cx, cy, rx, ry, rnd, rim_spines=True):
    im = new(); d = ImageDraw.Draw(im)
    disc = blob(cx, cy, rx, ry)
    d.polygon(sc(disc), fill=SD)
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(cx - rx * 0.9, cy - ry * 0.95), (cx + rx * 0.5, cy + ry * 0.3)]), fill=SDL)                        # the light on the velvet
    gd.ellipse(sc([(cx - rx * 0.2, cy + ry * 0.2), (cx + rx, cy + ry)]), fill=SDD)
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(9 * S)), disc))
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(int(rx * ry * 0.5)):                                                                                # the velvet, speckled
        x, y = cx + rnd.uniform(-rx, rx), cy + rnd.uniform(-ry, ry)
        gd.point(sc([(x, y)]), fill=(rnd.randint(150, 200), rnd.randint(110, 150), rnd.randint(140, 180), 255))
    im.alpha_composite(clip_to(g, disc))
    d = ImageDraw.Draw(im)
    sy = ry / rx
    # the flower: five petals of paired pore rows
    for i in range(5):
        a = -math.pi / 2 + i * 2 * math.pi / 5
        for side in (-1, 1):
            pts = []
            for j in range(12):
                t = j / 11
                r = rx * (0.12 + 0.46 * t)
                w = math.sin(t * math.pi) * rx * 0.1 * side
                x = cx + math.cos(a) * r - math.sin(a) * w
                y = cy + (math.sin(a) * r + math.cos(a) * w) * sy
                pts.append((x, y))
            d.line(sc(pts), fill=PET, width=int(1.6 * S))
            for (x, y) in pts[1:-1:2]: d.ellipse(sc([(x - 0.7, y - 0.7 * sy), (x + 0.7, y + 0.7 * sy)]), fill=(110, 70, 100, 255))
    d.ellipse(sc([(cx - rx * 0.05, cy - ry * 0.05), (cx + rx * 0.05, cy + ry * 0.05)]), fill=PET)
    # the five keyhole slots
    for i in range(5):
        a = -math.pi / 2 + (i + 0.5) * 2 * math.pi / 5
        r0, r1 = rx * 0.55, rx * 0.8
        p0 = (cx + math.cos(a) * r0, cy + math.sin(a) * r0 * sy); p1 = (cx + math.cos(a) * r1, cy + math.sin(a) * r1 * sy)
        d.line(sc([p0, p1]), fill=OL, width=int(4.2 * S))
        d.line(sc([p0, p1]), fill=(30, 40, 46, 255), width=int(2.8 * S))
    out = outlined(im, 1.0)
    if rim_spines:
        od = ImageDraw.Draw(out)
        for k in range(160):                                                                                           # the fine rim of spines
            t = k / 160 * 2 * math.pi
            x0, y0 = cx + math.cos(t) * rx, cy + math.sin(t) * ry
            x1, y1 = cx + math.cos(t) * (rx + 2.4), cy + math.sin(t) * (ry + 2.4 * sy)
            od.line(sc([(x0, y0), (x1, y1)]), fill=(150, 108, 140, 255), width=int(0.6 * S))
    return out


def dollar_side():
    rnd = random.Random(7201)
    im = new()
    # tilted on edge: an ellipse seen at a slant, its edge showing below, a little sand along the bottom
    d = ImageDraw.Draw(im)
    d.polygon(sc(blob(112, 122, 94, 52)), fill=SDD)
    d.polygon(sc(blob(112, 122, 94, 52)), outline=OL)
    im.alpha_composite(dollar_face(112, 112, 94, 52, rnd))
    d = ImageDraw.Draw(im)
    for k in range(30):
        x, y = rnd.uniform(40, 184), rnd.uniform(160, 172)
        r = rnd.uniform(0.8, 1.8)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(222, 206, 170, 255), outline=(150, 130, 100, 255))
    return im


def dollar_top():
    rnd = random.Random(7202)
    return dollar_face(112, 112, 90, 90, rnd)


save_all('Fish_Pit_GutterEel', coypu_side(), coypu_top())
save_all('Fish_Pit_SandDollar', dollar_side(), dollar_top())
print('ok')
