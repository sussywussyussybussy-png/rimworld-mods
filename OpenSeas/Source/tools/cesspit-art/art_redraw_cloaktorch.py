# Redraw: two more of the plainest creatures of the pit.
#   Fish_Pit_CloakSquid   the cloak bat of the drowned sky's chains (a bat since a redesign): was a small red blot with two
#                         flags for wings. Now a big blood-red bat, furred, with great ears, a leaf of a nose, little
#                         fangs, and broad dark wings, the finger bones showing through the membrane, raised in the side
#                         view and spread wide from above
#   Fish_Pit_TorchUsher   the drowned cinema's usher: was a plain black fish. Now a splitfin flashlight fish, deep and
#                         black with a white-edged fin, the great torch under each eye lit white-blue with its black
#                         shutter half drawn, a faint beam thrown ahead of it along the rows
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_cloaktorch.py "<mod>/Textures/OpenSeas"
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






def body_poly(top, bot): return top + bot[::-1]


def soft_glow(out, pts_r, col, blur, a=38):
    g = new(); gd = ImageDraw.Draw(g)
    for x, y, r in pts_r: gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col + (255,))
    g = g.filter(ImageFilter.GaussianBlur(blur * S))
    g.putalpha(g.split()[3].point(lambda v: min(a, v)))
    out.alpha_composite(g)


# ---------------------------------------------------------------- the cloak bat
RED, REDD, REDL = (150, 30, 34, 255), (96, 16, 22, 255), (196, 70, 66, 255)
MEM, MEML, BONE = (70, 22, 30, 255), (110, 40, 48, 255), (40, 12, 16, 255)


def wing(d, shoulder, fingers, wrist, tail_pt):
    # the membrane from the shoulder out along the arm to the finger tips and back to the body
    pts = [shoulder, wrist, fingers[0]]
    for a, b in zip(fingers, fingers[1:] + [tail_pt]):      # scallops: each edge between the tips pulled in toward the wrist
        mx, my = (a[0] + b[0]) / 2, (a[1] + b[1]) / 2
        pts += [(mx + (wrist[0] - mx) * 0.16, my + (wrist[1] - my) * 0.16), b]
    d.polygon(sc(pts), fill=MEM)
    # scallops between the fingers, a lighter vein
    for f in fingers:
        d.line(sc([wrist, f]), fill=OL, width=int(2.0 * S)); d.line(sc([wrist, f]), fill=BONE, width=int(1.1 * S))
        mx, my = (wrist[0] + f[0]) / 2, (wrist[1] + f[1]) / 2
        d.line(sc([(mx, my), ((mx + shoulder[0]) / 2, (my + shoulder[1]) / 2 + 4)]), fill=MEML, width=max(1, int(0.6 * S)))
    d.line(sc([shoulder, wrist]), fill=OL, width=int(3.4 * S)); d.line(sc([shoulder, wrist]), fill=REDD, width=int(2.2 * S))
    d.polygon(sc([(wrist[0] - 1, wrist[1]), (wrist[0] - 4, wrist[1] - 5), (wrist[0] + 1, wrist[1] - 2)]), fill=(220, 210, 190, 255))     # the thumb claw


def bat_body(d, im, cx, cy, rnd, top_view):
    body = blob(cx, cy, 10, 16) if top_view else blob(cx, cy, 15, 10)
    d.polygon(sc(body), fill=RED)
    mottle(im, body, rnd, 50, [(196, 70, 66, 140), (96, 16, 22, 140)], 1.0, 2.6, 0.6)
    d = ImageDraw.Draw(im)
    hx, hy = (cx, cy - 18) if top_view else (cx - 16, cy - 4)
    head = blob(hx, hy, 8, 7)
    d.polygon(sc(head), fill=RED)
    for s in (-1, 1):
        if top_view:
            ear = [(hx + s * 3, hy - 4), (hx + s * 9, hy - 16), (hx + s * 8, hy - 3)]
        else:
            ear = [(hx + 2 + s * 2, hy - 5), (hx + 6 + s * 4, hy - 18), (hx + 8 + s * 2, hy - 4)]
        d.polygon(sc(ear), fill=RED)
        d.polygon(sc([((ear[0][0] + ear[2][0]) / 2, (ear[0][1] + ear[2][1]) / 2), (ear[1][0] * 0.8 + ear[0][0] * 0.2, ear[1][1] * 0.8 + ear[0][1] * 0.2), (ear[2][0], ear[2][1])]), fill=(214, 120, 120, 255))
    if top_view:
        for s in (-1, 1): eye(d, hx + s * 3.6, hy + 1, 1.8, iris=(20, 10, 10, 255))
        d.polygon(sc([(hx - 2, hy + 4), (hx, hy + 1), (hx + 2, hy + 4), (hx, hy + 7)]), fill=REDL)
    else:
        eye(d, hx - 1, hy - 1, 2.0, iris=(20, 10, 10, 255))
        d.polygon(sc([(hx - 8, hy - 2), (hx - 6, hy - 6), (hx - 4, hy - 1)]), fill=REDL)            # the leaf of a nose
        d.line(sc([(hx - 7, hy + 3), (hx - 1, hy + 4)]), fill=OL, width=int(0.8 * S))
        for x in (hx - 6, hx - 3):
            d.polygon(sc([(x, hy + 3.2), (x + 1, hy + 3.2), (x + 0.5, hy + 5.6)]), fill=(240, 236, 220, 255))


def bat_side():
    rnd = random.Random(4191)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 100, 124
    # far wing up behind, near wing raised high
    k = 0.78
    def W(pts): return [(cx + x * k, cy + y * k) for x, y in pts]
    wing(d, W([(2, -6)])[0], W([(60, -66), (76, -40), (82, -14), (70, 6)]), W([(30, -52)])[0], W([(22, 8)])[0])
    wing(d, W([(-2, -4)])[0], W([(30, -82), (52, -70), (64, -48), (56, -22)]), W([(12, -60)])[0], W([(14, 6)])[0])
    bat_body(d, im, cx, cy, rnd, False)
    d = ImageDraw.Draw(im)
    for s in (0, 5):                                     # the feet, tucked
        d.line(sc([(cx + 10 + s, cy + 8), (cx + 14 + s, cy + 16)]), fill=OL, width=int(2.2 * S))
        d.line(sc([(cx + 10 + s, cy + 8), (cx + 14 + s, cy + 16)]), fill=REDD, width=int(1.2 * S))
    return outlined(im)


def bat_top():
    rnd = random.Random(4192)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    for s in (-1, 1):
        fingers = [(cx + s * 98, cy - 34), (cx + s * 96, cy - 6), (cx + s * 82, cy + 22), (cx + s * 56, cy + 34)]
        wing(d, (cx + s * 6, cy - 10), fingers, (cx + s * 50, cy - 30), (cx + s * 6, cy + 18))
    bat_body(d, im, cx, cy, rnd, True)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 6, cy + 14), (cx, cy + 26), (cx + 6, cy + 14)]), fill=MEM)
    return outlined(im)


# ---------------------------------------------------------------- the torch usher
UB = (24, 24, 30, 255)


def torch_side():
    rnd = random.Random(4193)
    im = new(); d = ImageDraw.Draw(im)
    top = spline([(40, 104), (52, 84), (80, 72), (116, 72), (148, 86), (170, 100)], 10)
    bot = spline([(40, 108), (54, 126), (84, 136), (118, 134), (150, 118), (170, 106)], 10)
    # fins: a split dorsal, white-edged, an anal fin, the forked tail
    d.polygon(sc(spline([(84, 74), (94, 58), (104, 72)], 6)), fill=(40, 40, 50, 255))
    d.polygon(sc(spline([(112, 72), (126, 54), (146, 66), (148, 84)], 8)), fill=(40, 40, 50, 255))
    d.line(sc(spline([(112, 72), (126, 54), (146, 66), (148, 84)], 8)[:-6]), fill=(230, 236, 240, 255), width=int(1.0 * S), joint='curve')
    d.polygon(sc(spline([(120, 132), (134, 148), (150, 132), (148, 118)], 8)), fill=(40, 40, 50, 255))
    d.polygon(sc(spline([(166, 102), (192, 80), (200, 86), (186, 104), (200, 122), (192, 128), (166, 106)], 8)), fill=(40, 40, 50, 255))
    body = body_poly(top, bot)
    d.polygon(sc(body), fill=UB)
    # a faint sheen of scales, a pale lateral line
    for _ in range(200):
        x, y = rnd.uniform(60, 168), rnd.uniform(76, 132)
        if not mask_of(body).getpixel((int(x * S), int(y * S))): continue
        d.arc(sc([(x - 1.6, y - 1.3), (x + 1.6, y + 1.3)]), 100, 260, fill=(60, 62, 76, 200), width=max(1, int(0.4 * S)))
    d.line(sc(spline([(64, 90), (110, 86), (160, 100)], 10)), fill=(90, 96, 116, 220), width=int(0.6 * S))
    # the head: a blunt snout, a big eye, and under it the torch, its shutter half drawn
    eye(d, 56, 92, 5.0, iris=(20, 24, 34, 255))
    torch = blob(58, 104, 7.5, 4.2)
    d.polygon(sc(torch), fill=(210, 240, 255, 255))
    d.ellipse(sc([(53, 101.5), (60, 104)]), fill=(255, 255, 255, 255))
    d.chord(sc([(50.5, 99.8), (65.5, 108.2)]), 0, 180, fill=(14, 14, 18, 255))         # the shutter, drawn up over half of it
    d.line(sc([(50.5, 104), (65.5, 104)]), fill=(60, 64, 80, 255), width=int(0.6 * S))
    d.line(sc([(40, 106), (48, 106.5)]), fill=OL, width=int(1.0 * S))
    out = outlined(im)
    # the beam thrown ahead along the rows
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc([(52, 102), (4, 88), (4, 126), (52, 106)]), fill=(190, 230, 255, 255))
    g = g.filter(ImageFilter.GaussianBlur(4 * S))
    g.putalpha(g.split()[3].point(lambda v: min(30, v)))
    g.alpha_composite(out)
    soft_glow(g, [(58, 104, 6)], (190, 230, 255), 3.0, a=38)
    return g


def torch_top():
    rnd = random.Random(4194)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(112, 160), (96, 188), (106, 190), (112, 180), (118, 190), (128, 188), (112, 160)], 8)), fill=(40, 40, 50, 255))
    out_ = spline([(112, 44), (126, 54), (132, 84), (128, 120), (120, 150), (112, 164), (104, 150), (96, 120), (92, 84), (98, 54), (112, 44)], 10)
    d.polygon(sc(out_), fill=UB)
    d.line(sc(spline([(112, 70), (112, 110), (112, 150)], 8)), fill=(230, 236, 240, 255), width=int(1.0 * S))
    for s in (-1, 1):
        eye(d, 112 + s * 11, 60, 4.2, iris=(20, 24, 34, 255))
        d.ellipse(sc([(112 + s * 14 - 3, 66), (112 + s * 14 + 3, 74)]), fill=(210, 240, 255, 255))
        d.chord(sc([(112 + s * 14 - 3, 66), (112 + s * 14 + 3, 74)]), 180, 360, fill=(14, 14, 18, 255))
        d.polygon(sc([(112 + s * 18, 84), (112 + s * 32, 92), (112 + s * 20, 98)]), fill=(40, 40, 50, 230))
    out = outlined(im)
    soft_glow(out, [(98, 70, 6), (126, 70, 6)], (190, 230, 255), 3.0, a=38)
    return out


save_all('Fish_Pit_CloakSquid', bat_side(), bat_top(), flip=True)
save_all('Fish_Pit_TorchUsher', torch_side(), torch_top(), flip=True)
print('ok')
