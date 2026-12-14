# Redraw: the coal eel (Fish_Pit_CoalEel) and the eclipse shark (Fish_Pit_EclipseShark). The coal eel, a water bear of the
# drowned railway station's coal bunkers, was a dark loaf on round wheels; the eclipse shark, a black sea lion of the
# drowned observatory, a flat black shape.
#   Fish_Pit_CoalEel        a coal-black tardigrade: a plump body in folded segments dusted with coal grit, eight stubby
#                           legs each with four little hooked claws, a tube of a snout with a round mouth, and ember spots
#                           glowing orange along it
#   Fish_Pit_EclipseShark   a sleek black sea lion with a wet blue sheen along its back, a small head, whiskers and an ear
#                           flap, big foreflippers, and round all of it a pale corona like the sun's round the moon in an
#                           eclipse
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_tardigradesealion.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
import numpy as np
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






# ---------------------------------------------------------------- the coal eel: a coal-black tardigrade with ember spots
COAL, COALD, COALL = (46, 44, 44, 255), (24, 22, 22, 255), (92, 88, 86, 255)
EMBER, EMBERH = (255, 120, 30), (255, 210, 120)


def ember_spots(im, spots, r):
    g = new(); gd = ImageDraw.Draw(g)
    for x, y in spots: gd.ellipse(sc([(x - r * 2.4, y - r * 2.4), (x + r * 2.4, y + r * 2.4)]), fill=EMBER + (150,))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    for x, y in spots:
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=EMBER + (255,), outline=OL)
        d.ellipse(sc([(x - r * 0.45, y - r * 0.55), (x + r * 0.2, y - r * 0.05)]), fill=EMBERH + (255,))


def leg(d, x, y, h, w, dark):
    col = COALD if dark else COAL
    d.polygon(sc(smooth([(x - w, y), (x - w * 0.9, y + h * 0.7), (x - w * 0.6, y + h), (x + w * 0.6, y + h), (x + w * 0.9, y + h * 0.7), (x + w, y)], 4)), fill=col, outline=OL)
    for k in range(4):                                    # the little hooked claws
        cx = x - w * 0.55 + k * w * 0.37
        d.arc(sc([(cx - 2.4, y + h - 1), (cx + 2.4, y + h + 5)]), 0, 180, fill=(200, 190, 170, 255), width=int(1.2 * S))


def tardi_side():
    rnd = random.Random(931)
    im = new(); d = ImageDraw.Draw(im)
    for x in (60, 98, 136, 172): leg(d, x + 8, 132, 26, 12, True)           # the far legs
    body = smooth([(40, 120), (44, 92), (70, 70), (110, 62), (150, 66), (186, 86), (196, 116), (186, 140), (150, 148), (100, 150), (60, 146)], 8)
    d.polygon(sc(body), fill=COAL)
    shade(im, mask_of(blob(116, 74, 70, 10)), COALL[:3] + (150,), 6)
    shade(im, mask_of(blob(116, 146, 80, 8)), COALD[:3] + (200,), 5)
    d = ImageDraw.Draw(im)
    for x in (76, 106, 136, 164):                         # the folds between its segments
        d.arc(sc([(x - 10, 62), (x + 10, 152)]), 260, 100, fill=COALD, width=int(1.6 * S))
        d.arc(sc([(x - 9, 64), (x + 11, 150)]), 280, 80, fill=COALL[:3] + (120,), width=int(0.8 * S))
    m = new(); md = ImageDraw.Draw(m)                     # the grit of coal dust on it, catching the light
    for _ in range(120):
        x, y = rnd.uniform(40, 196), rnd.uniform(60, 150); r = rnd.uniform(0.5, 1.2)
        md.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(150, 146, 140, 200))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body)))
    im.alpha_composite(m)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.2 * S))
    for x in (56, 94, 132, 170): leg(d, x, 136, 28, 13, False)               # the near legs
    # the head and the tube of a snout with its round mouth
    d.polygon(sc(smooth([(46, 96), (24, 104), (14, 118), (22, 132), (46, 134)], 5)), fill=COAL, outline=OL)
    d.ellipse(sc([(6, 112), (18, 126)]), fill=(70, 40, 36, 255), outline=OL)
    d.ellipse(sc([(9, 115), (15, 123)]), fill=(20, 14, 12, 255))
    d.ellipse(sc([(30, 104), (36, 110)]), fill=(20, 14, 12, 255), outline=COALL)         # the eye spot
    ember_spots(im, [(66, 104), (96, 96), (126, 96), (156, 100), (182, 112), (82, 126), (114, 124), (146, 126)], 3.4)
    return outlined(im, 1.3)


def tardi_top():
    rnd = random.Random(932)
    im = new(); d = ImageDraw.Draw(im)
    for y in (64, 104, 144, 182):
        for s in (1, -1):
            d.polygon(sc(smooth([(112 + s * 40, y - 9), (112 + s * 64, y - 6), (112 + s * 66, y + 6), (112 + s * 40, y + 9)], 4)), fill=COAL, outline=OL)
            for k in range(4): d.arc(sc([(112 + s * 64 - 3, y - 7 + k * 4), (112 + s * 64 + 5, y - 3 + k * 4)]), 270 if s > 0 else 90, 90 if s > 0 else 270, fill=(200, 190, 170, 255), width=int(1 * S))
    body = blob(112, 124, 48, 86)
    d.polygon(sc(body), fill=COAL)
    shade(im, mask_of(blob(104, 120, 18, 70)), COALL[:3] + (150,), 6)
    d = ImageDraw.Draw(im)
    for y in (70, 104, 138, 172): d.arc(sc([(68, y - 10), (156, y + 10)]), 200, 340, fill=COALD, width=int(1.6 * S))
    d.polygon(sc(body), outline=OL, width=int(1.2 * S))
    d.polygon(sc(smooth([(96, 44), (104, 22), (120, 22), (128, 44)], 4)), fill=COAL, outline=OL)
    d.ellipse(sc([(106, 14), (118, 26)]), fill=(70, 40, 36, 255), outline=OL)
    ember_spots(im, [(96, 76), (128, 80), (92, 118), (132, 114), (98, 158), (126, 160), (112, 98), (112, 140)], 3.4)
    return outlined(im, 1.3)


# ---------------------------------------------------------------- the eclipse shark: a black sea lion with a corona
SEAL, SEALD, SHEEN = (30, 30, 38, 255), (14, 14, 20, 255), (120, 130, 160, 255)
CORONA = (255, 236, 190)


def corona(im, blur, gain):
    # outline it first, then lay the pale glow behind, outside the outline, like the sun's corona round the moon
    o = outlined(im, 1.0)
    g = glow_of(o, CORONA, blur, gain)
    out = new(); out.alpha_composite(g); out.alpha_composite(o)
    return out


def lion_side():
    im = new(); d = ImageDraw.Draw(im)
    body = smooth([(30, 96), (44, 82), (66, 80), (84, 92), (116, 100), (160, 104), (196, 112), (214, 120), (196, 134), (150, 144), (104, 142), (70, 124), (50, 110), (30, 104)], 8)
    # the hind flippers, splayed at the tail, the far foreflipper
    d.polygon(sc(smooth([(190, 120), (214, 104), (222, 110), (206, 124)], 4)), fill=SEALD, outline=OL)
    d.polygon(sc(smooth([(196, 128), (222, 140), (214, 146), (192, 136)], 4)), fill=SEALD, outline=OL)
    d.polygon(sc(smooth([(96, 120), (88, 150), (108, 160), (114, 130)], 4)), fill=SEALD, outline=OL)
    d.polygon(sc(body), fill=SEAL)
    shade(im, mask_of(blob(120, 102, 80, 6)), SHEEN[:3] + (140,), 5)              # the wet sheen along its back
    shade(im, mask_of(blob(60, 86, 16, 4)), SHEEN[:3] + (150,), 3)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.2 * S))
    d.polygon(sc(smooth([(110, 122), (104, 158), (130, 168), (128, 132)], 4)), fill=SEAL, outline=OL)        # the near foreflipper
    d.line(sc([(112, 142), (124, 160)]), fill=SHEEN[:3] + (120,), width=int(1 * S))
    eye(d, 50, 90, 3.6, iris=(10, 10, 14, 255))
    d.line(sc([(30, 100), (40, 102)]), fill=OL, width=int(1 * S))
    for k in range(4): d.line(sc([(36, 98 + k * 2), (22 - k * 2, 94 + k * 4)]), fill=(200, 200, 210, 255), width=int(0.6 * S))      # whiskers
    d.polygon(sc([(60, 84), (64, 80), (66, 86)]), fill=SEALD, outline=OL)          # the little ear flap
    sil = body + [(214, 104), (222, 140), (130, 168), (88, 150)]
    return corona(im, 5, 1.3)


def lion_top():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(112, 22), (112, 60), (112, 120), (112, 180)], 10)
    top, bot = tubei(spine, [20, 30, 44, 18])
    body = top + bot[::-1]
    for s in (1, -1):
        d.polygon(sc(smooth([(112 + s * 18, 92), (112 + s * 56, 118), (112 + s * 48, 128), (112 + s * 16, 112)], 4)), fill=SEAL, outline=OL)
        d.polygon(sc(smooth([(112 + s * 4, 178), (112 + s * 26, 210), (112 + s * 14, 214), (112, 186)], 4)), fill=SEALD, outline=OL)
    d.polygon(sc(body), fill=SEAL)
    shade(im, mask_of(blob(108, 100, 6, 70)), SHEEN[:3] + (140,), 5)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.2 * S))
    for s in (1, -1): eye(d, 112 + s * 6, 30, 2.6, iris=(10, 10, 14, 255))
    return corona(im, 5, 1.3)


save_all('Fish_Pit_CoalEel', tardi_side(), tardi_top(), flip=True)
save_all('Fish_Pit_EclipseShark', lion_side(), lion_top(), flip=True)
print('ok')
