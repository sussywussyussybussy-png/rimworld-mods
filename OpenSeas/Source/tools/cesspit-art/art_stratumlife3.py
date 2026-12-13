# The stratum's new life, III (PitStratumLifeIII.cs): four more creatures of the ninth layer's places.
#   Fish_Pit_RinkSkate        a thornback skate, a flat diamond mottled the brown of the rink's maple, a row of pale
#                             hooked thorns down its back and tail like a laced boot's hooks, spiracles behind its eyes
#   Fish_Pit_ProvingPuffer    a round pufferfish with a golden-brown crust on top scored three times like a loaf, floury
#                             underneath, a little beak, and crumbs falling off it
#   Fish_Pit_EscapementCrab   a crab with a dark brass shell ringed with the ticks of a clock face, a boss in the middle
#                             like a wheel's arbor, and two anchor-shaped claws, one up and one down, rocking
#   Fish_Pit_ValveClam        a dark red clam half open, ribbed outside, the pale red mantle inside veined like a vessel
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife3.py "<mod>/Textures/OpenSeas"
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






# ---------------------------------------------------------------- the rink skate
MAPLE, MAPLED, MAPLEL = (172, 124, 78, 255), (112, 76, 44, 255), (214, 178, 128, 255)
THORN = (236, 224, 196, 255)


def thorns(d, pts, s=2.4):
    for x, y, a in pts:
        ca, sa = math.cos(a), math.sin(a)
        tip = (x + ca * s * 1.6, y + sa * s * 1.6)
        d.polygon(sc([(x - sa * s * 0.7, y + ca * s * 0.7), tip, (x + sa * s * 0.7, y - ca * s * 0.7)]), fill=THORN, outline=OL)


def skate_body(squash):
    # the diamond, head up, around (112, 100); squash < 1 flattens it toward the viewer for the side view
    def P(x, y): return (112 + (x - 112), 100 + (y - 100) * squash)
    return [P(*p) for p in smooth([(112, 26), (130, 50), (176, 92), (188, 108), (160, 130), (124, 150), (112, 154), (100, 150), (64, 130), (36, 108), (48, 92), (94, 50)], 7)], P


def skate(squash, rnd):
    im = new(); d = ImageDraw.Draw(im)
    body, P = skate_body(squash)
    tail = spline([P(112, 150), P(112, 180), P(114, 210)], 8)
    t1, t2 = tubei(tail, [10, 6, 2])
    d.polygon(sc(t1 + t2[::-1]), fill=MAPLE)
    for x in (96, 128):                                                    # the pelvic lobes at the back
        d.polygon(sc(smooth([P(x, 140), P(x + (x - 112) * 0.6, 158), P(112 + (x - 112) * 0.3, 160)], 4)), fill=MAPLED, outline=OL)
    d.polygon(sc(body), fill=MAPLE)
    mottle(im, body, rnd, 40, [MAPLED[:3] + (150,), MAPLEL[:3] + (130,)], 2, 6, 1.6)
    m = new(); md = ImageDraw.Draw(m)                                       # the pale eyespots on the wings
    for x in (70, 154):
        cx, cy = P(x, 104)
        md.ellipse(sc([(cx - 7, cy - 5 * squash), (cx + 7, cy + 5 * squash)]), fill=(236, 214, 170, 210))
        md.ellipse(sc([(cx - 3.5, cy - 2.5 * squash), (cx + 3.5, cy + 2.5 * squash)]), fill=MAPLED[:3] + (230,))
    im.alpha_composite(m)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.2 * S))
    d.polygon(sc(t1 + t2[::-1]), outline=OL, width=int(1.0 * S))
    # the thorns down the back and the tail, all hooked back
    row = [P(112, y) + (math.pi / 2,) for y in range(66, 146, 10)] + [P(112.5, y) + (math.pi / 2,) for y in range(156, 204, 9)]
    thorns(d, row, 2.4)
    thorns(d, [P(104, 82) + (math.pi * 0.62,), P(120, 82) + (math.pi * 0.38,)], 2.0)
    for s in (1, -1):
        ex, ey = P(112 + s * 11, 62)
        eye(d, ex, ey, 3.0, iris=(60, 40, 20, 255))
        sx, sy = P(112 + s * 12, 72)
        d.ellipse(sc([(sx - 2.6, sy - 1.6), (sx + 2.6, sy + 1.6)]), fill=(40, 26, 16, 255), outline=OL)   # spiracle
    return outlined(im, 1.1)


# ---------------------------------------------------------------- the proving puffer
CRUST, CRUSTD, CRUSTL = (194, 124, 54, 255), (128, 72, 30, 255), (232, 176, 96, 255)
FLOUR = (240, 228, 200, 255)


def puffer_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(smooth([(162, 112), (190, 92), (196, 112), (190, 132), (162, 116)], 4)), fill=CRUSTD, outline=OL)     # tail
    d.polygon(sc(smooth([(138, 66), (150, 50), (160, 62), (150, 74)], 3)), fill=CRUSTD, outline=OL)                   # dorsal
    body = blob(110, 112, 56, 50)
    d.polygon(sc(body), fill=FLOUR)
    shade(im, mask_of(blob(112, 86, 62, 36)), CRUST[:3] + (255,), 5)                                                 # the crust on top
    shade(im, mask_of(blob(112, 74, 50, 18)), CRUSTD[:3] + (170,), 6)
    shade(im, mask_of(blob(96, 76, 22, 8)), CRUSTL[:3] + (200,), 4)
    d = ImageDraw.Draw(im)
    for x0 in (80, 108, 136):                                                                                        # the three scores
        pts = curve((x0 - 8, 74), (x0 + 2, 64), (x0 + 14, 72), 12)
        d.line(sc(pts), fill=CRUSTD, width=int(3.2 * S), joint='curve')
        d.line(sc([(px, py + 1.2) for px, py in pts]), fill=(250, 226, 170, 255), width=int(1.4 * S), joint='curve')
    m = new(); md = ImageDraw.Draw(m)                                                                                # flour dust
    for _ in range(90):
        x, y = rnd.uniform(56, 166), rnd.uniform(108, 160); r = rnd.uniform(0.5, 1.3)
        md.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(255, 252, 240, 200))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body)))
    im.alpha_composite(m)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.2 * S))
    for x, y in ((70, 74), (60, 96), (64, 140), (100, 158), (140, 152), (160, 130), (156, 86)):                      # spines, laid flat
        d.line(sc([(x, y), (x + (x - 110) * 0.08, y + (y - 112) * 0.08)]), fill=CRUSTD, width=int(1.2 * S))
    d.polygon(sc(smooth([(98, 116), (112, 108), (116, 120), (104, 126)], 3)), fill=CRUSTL[:3] + (220,), outline=OL)  # pectoral
    d.ellipse(sc([(48, 112), (60, 124)]), fill=(214, 170, 110, 255), outline=OL)                                      # the beak
    d.line(sc([(49, 118), (58, 118)]), fill=(250, 248, 236, 255), width=int(1.2 * S))
    eye(d, 76, 100, 6.0, iris=(70, 40, 16, 255))
    for x, y in ((92, 176), (120, 184), (104, 196), (138, 172)):                                                     # crumbs
        r = rnd.uniform(2, 3.4)
        d.polygon(sc([(x - r, y), (x - r * 0.3, y - r), (x + r, y - r * 0.4), (x + r * 0.6, y + r * 0.8)]), fill=CRUST, outline=OL)
    return outlined(im, 1.1)


def puffer_top(rnd):
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(smooth([(112, 160), (92, 196), (112, 188), (132, 196)], 4)), fill=CRUSTD, outline=OL)
    for s in (1, -1): d.polygon(sc(smooth([(112 + s * 46, 108), (112 + s * 62, 96), (112 + s * 60, 116)], 3)), fill=CRUSTL[:3] + (220,), outline=OL)
    body = blob(112, 112, 50, 56)
    d.polygon(sc(body), fill=CRUST)
    shade(im, mask_of(blob(112, 112, 30, 40)), CRUSTD[:3] + (150,), 8)
    shade(im, mask_of(blob(100, 96, 14, 20)), CRUSTL[:3] + (200,), 5)
    d = ImageDraw.Draw(im)
    for y0 in (92, 116, 140):
        pts = curve((88, y0 + 6), (112, y0 - 6), (136, y0 + 6), 12)
        d.line(sc(pts), fill=CRUSTD, width=int(3.2 * S), joint='curve')
        d.line(sc([(px, py + 1.2) for px, py in pts]), fill=(250, 226, 170, 255), width=int(1.4 * S), joint='curve')
    d.polygon(sc(body), outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(106, 52), (118, 62)]), fill=(214, 170, 110, 255), outline=OL)
    for s in (1, -1): eye(d, 112 + s * 22, 72, 5.0, iris=(70, 40, 16, 255))
    return outlined(im, 1.1)


# ---------------------------------------------------------------- the escapement crab
BRASS, BRASSD, BRASSL = (176, 132, 58, 255), (104, 74, 30, 255), (236, 200, 120, 255)


def anchor_claw(d, base, ang, up):
    # an arm out to an anchor-shaped claw: a curved bar with a pallet hooked at each end
    ca, sa = math.cos(ang), math.sin(ang)
    elbow = (base[0] + ca * 22, base[1] + sa * 22)
    d.line(sc([base, elbow]), fill=OL, width=int(7 * S)); d.line(sc([base, elbow]), fill=BRASSD, width=int(5 * S))
    cx, cy = elbow[0] + ca * 12, elbow[1] + sa * 12
    nx, ny = -sa, ca
    tilt = 0.35 if up else -0.35
    p0 = (cx - nx * 16 + ca * 8 * tilt, cy - ny * 16 + sa * 8 * tilt)
    p1 = (cx + nx * 16 - ca * 8 * tilt, cy + ny * 16 - sa * 8 * tilt)
    arc = curve(p0, (cx + ca * 12, cy + sa * 12), p1, 16)
    d.line(sc([elbow, (cx, cy)]), fill=OL, width=int(7 * S)); d.line(sc([elbow, (cx, cy)]), fill=BRASS, width=int(5 * S))
    d.line(sc(arc), fill=OL, width=int(8 * S), joint='curve'); d.line(sc(arc), fill=BRASS, width=int(6 * S), joint='curve')
    d.line(sc(arc), fill=BRASSL[:3] + (160,), width=int(1.6 * S), joint='curve')
    for p, sgn in ((p0, 1), (p1, -1)):                                                                  # the pallets
        tip = (p[0] + ca * 10 + nx * 3 * sgn, p[1] + sa * 10 + ny * 3 * sgn)
        d.polygon(sc([(p[0] - nx * 3, p[1] - ny * 3), tip, (p[0] + nx * 3, p[1] + ny * 3)]), fill=BRASSL, outline=OL)
    d.ellipse(sc([(cx - 4, cy - 4), (cx + 4, cy + 4)]), fill=BRASSD, outline=OL)


def crab_top():
    im = new(); d = ImageDraw.Draw(im)
    for k in range(4):                                                                                  # legs
        for s in (1, -1):
            y = 110 + k * 16
            pts = [(112 + s * 40, y), (112 + s * 66, y - 6 + k * 4), (112 + s * 80, y + 14 + k * 4)]
            d.line(sc(pts), fill=OL, width=int(6.5 * S), joint='curve'); d.line(sc(pts), fill=BRASSD, width=int(4.5 * S), joint='curve')
    anchor_claw(d, (86, 92), math.radians(-120), True)
    anchor_claw(d, (138, 92), math.radians(-60), False)
    shell = smooth([(112, 74), (150, 82), (170, 110), (160, 146), (112, 164), (64, 146), (54, 110), (74, 82)], 8)
    d.polygon(sc(shell), fill=BRASS)
    shade(im, mask_of(blob(100, 100, 30, 22)), BRASSL[:3] + (170,), 7)
    shade(im, mask_of(blob(124, 150, 40, 12)), BRASSD[:3] + (200,), 6)
    d = ImageDraw.Draw(im)
    d.polygon(sc(shell), outline=OL, width=int(1.3 * S))
    for k in range(12):                                                                                 # the clock-face ticks
        a = 2 * math.pi * k / 12
        r0, r1 = (34, 41) if k % 3 else (30, 41)
        d.line(sc([(112 + math.cos(a) * r0 * 1.05, 118 + math.sin(a) * r0 * 0.88), (112 + math.cos(a) * r1 * 1.05, 118 + math.sin(a) * r1 * 0.88)]), fill=BRASSD, width=int(1.4 * S))
    d.ellipse(sc([(103, 109), (121, 127)]), fill=BRASSD, outline=OL)                                     # the arbor boss
    d.ellipse(sc([(108, 114), (116, 122)]), fill=BRASSL, outline=OL)
    for s in (1, -1):                                                                                   # eyes on stalks
        d.line(sc([(112 + s * 8, 78), (112 + s * 10, 66)]), fill=OL, width=int(3 * S))
        eye(d, 112 + s * 10, 64, 3.2, iris=(30, 20, 10, 255))
    return outlined(im, 1.1)


# ---------------------------------------------------------------- the valve clam
RED, REDD, REDL = (150, 34, 40, 255), (84, 14, 20, 255), (206, 92, 92, 255)
MANTLE = (232, 150, 150, 255)


def clam_side():
    im = new(); d = ImageDraw.Draw(im)
    # the foot out under it
    d.polygon(sc(smooth([(130, 150), (170, 160), (186, 150), (168, 140)], 4)), fill=(236, 186, 170, 255), outline=OL)
    lower = smooth([(40, 128), (70, 150), (120, 160), (166, 150), (190, 128), (150, 124), (100, 124)], 8)
    upper = smooth([(40, 124), (66, 84), (110, 64), (156, 70), (192, 108), (150, 112), (100, 116)], 8)
    gap = smooth([(48, 124), (100, 118), (150, 116), (186, 120), (150, 128), (100, 130)], 6)
    d.polygon(sc(lower), fill=RED, outline=OL)
    d.polygon(sc(gap), fill=MANTLE, outline=OL)                                                         # the mantle in the gap
    for k in range(6):
        x = 70 + k * 20
        d.line(sc(curve((x, 120), (x + 6, 124), (x + 12, 121), 6)), fill=REDL, width=int(1.2 * S))      # veins
    d.polygon(sc(upper), fill=RED)
    shade(im, mask_of(blob(110, 80, 50, 14)), REDL[:3] + (170,), 6)
    lay = new(); ld = ImageDraw.Draw(lay)
    for k in range(9):                                                                                  # ribs fanning from the hinge
        a = math.radians(-8 - k * 19)
        ld.line(sc([(44, 122), (44 + math.cos(a) * 170, 122 + math.sin(a) * 90)]), fill=REDD[:3] + (140,), width=int(1.4 * S))
    for k in range(3):                                                                                  # growth lines
        ld.arc(sc([(40 - k * 4, 70 + k * 10), (200 - k * 16, 170 - k * 8)]), 200, 350, fill=REDD, width=int(1.0 * S))
    lay.putalpha(ImageChops.multiply(lay.split()[3], mask_of(upper)))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    d.polygon(sc(upper), outline=OL, width=int(1.3 * S))
    return outlined(im, 1.1)


def clam_top():
    im = new(); d = ImageDraw.Draw(im)
    shell = smooth([(112, 40), (148, 56), (180, 96), (184, 140), (160, 176), (112, 188), (64, 176), (40, 140), (44, 96), (76, 56)], 8)
    d.polygon(sc(shell), fill=RED)
    shade(im, mask_of(blob(98, 96, 30, 40)), REDL[:3] + (170,), 8)
    d = ImageDraw.Draw(im)
    for k in range(11):
        a = math.radians(30 + k * 12)
        d.line(sc([(112, 44), (112 + math.cos(a) * 150, 44 + math.sin(a) * 150)]), fill=REDD[:3] + (140,), width=int(1.6 * S))
    im2 = new(); im2.alpha_composite(im); m = mask_of(shell)
    im = Image.composite(im2, new(), m)
    lay = new(); ld = ImageDraw.Draw(lay)
    for k in range(4):
        r = 40 + k * 28
        ld.arc(sc([(112 - r, 44 - r * 0.9), (112 + r, 44 + r * 1.1)]), 20, 160, fill=REDD, width=int(1.0 * S))
    lay.putalpha(ImageChops.multiply(lay.split()[3], m))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    d.polygon(sc(shell), outline=OL, width=int(1.3 * S))
    d.line(sc([(98, 186), (126, 186)]), fill=MANTLE, width=int(2.4 * S))                                # the lips, a crack of mantle
    d.ellipse(sc([(104, 36), (120, 48)]), fill=REDD, outline=OL)                                        # the hinge
    return outlined(im, 1.1)


r = random.Random(4100)
st = skate(1.0, random.Random(4101))
save_all('Fish_Pit_RinkSkate', st.rotate(-90), st, flip=False)
save_all('Fish_Pit_ProvingPuffer', puffer_side(random.Random(4102)), puffer_top(random.Random(4103)), flip=True)
ct = crab_top()
save_all('Fish_Pit_EscapementCrab', ct.rotate(-90), ct, flip=False)
save_all('Fish_Pit_ValveClam', clam_side(), clam_top(), flip=True)
print('ok')
