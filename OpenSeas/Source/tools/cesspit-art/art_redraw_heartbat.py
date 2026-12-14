# Redraw (14 Dec): two more of the plainest creatures of the cesspit drawn again, properly.
#   Fish_Pit_HeartUrchin   the heart urchin of the beating heart: a sea potato, side on a low dome higher at the back,
#                          furred all over with short rose-brown spines combed back like a cat's fur, the four petals
#                          of pores pricked into its back, a fringe of longer digging spines under its rim, the notch
#                          of the mouth at the front, and a warm red pulse showing through where the fur is thin; from
#                          above, heart-shaped, the petals and the combed fur
#   Fish_Pit_HopperCuttle  the hopper cuttle of the drowned watermill: a flying fox hanging head down from a beam,
#                          wrapped in its leathery wings, broad at the top and narrow at the bottom like a hopper, the
#                          clawed thumbs at the wrists, a golden ruff round its neck, and its fox face turned up and
#                          out with big dark eyes and pointed ears; side on, and from the front
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_heartbat.py "<mod>/Textures/OpenSeas"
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



HU, HUD, HUL, HUP = (176, 112, 100, 255), (120, 72, 64, 255), (236, 196, 184, 255), (230, 70, 60, 255)


def fur(od, rnd, body, n, cols, back_angle, length, w=0.6):
    # short spines combed one way, all over the body
    m = mask_of(body)
    for k in range(n):
        x, y = rnd.uniform(0, W), rnd.uniform(0, W)
        if m.getpixel((int(x * S), int(y * S))) == 0: continue
        a = back_angle + rnd.uniform(-0.3, 0.3)
        L = length * rnd.uniform(0.6, 1.0)
        od.line(sc([(x, y), (x + math.cos(a) * L, y + math.sin(a) * L)]), fill=rnd.choice(cols), width=max(1, int(w * S)))


def heart_shape(cx, cy, R, sy=1.0):
    pts = []
    for i in range(72):
        t = i * 6.283 / 72
        x = 16 * math.sin(t) ** 3
        y = -(13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t))
        pts.append((cx + x * R / 16, cy + y * R / 16 * sy))
    return pts


def petals(od, cx, cy, L, sy=1.0):
    for a in (-2.5, -0.7, 0.7, 2.5):                                                       # four petals of pores, two rows each
        ln = L * (0.75 if abs(a) > 2 else 1.0)
        for side in (-1, 1):
            for j in range(9):
                t = (j + 1) / 10.0
                w = math.sin(math.pi * t) * ln * 0.16
                bx, by = cx + math.sin(a) * ln * t, cy - math.cos(a) * ln * t * sy
                nx, ny = math.cos(a) * w * side, math.sin(a) * w * side * sy
                od.ellipse(sc([(bx + nx - 1.3, by + ny - 1.3), (bx + nx + 1.3, by + ny + 1.3)]), fill=HUL)
        od.line(sc([(cx, cy), (cx + math.sin(a) * ln, cy - math.cos(a) * ln * sy)]), fill=HUD, width=max(1, int(0.8 * S)))


def urchin_side():
    rnd = random.Random(5501)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 130
    for k in range(34):                                                                    # the digging spines under the rim
        x = 34 + k * 4.6
        d.line(sc([(x, cy + 14), (x - 6, cy + 26 + rnd.uniform(-3, 3))]), fill=HUD, width=max(1, int(1.1 * S)))
    body = spline([(22, 136), (30, 112), (60, 86), (110, 72), (160, 78), (196, 98), (206, 124), (198, 140), (150, 146), (80, 146), (22, 138)], 16)
    d.polygon(sc(body), fill=HU)
    shade(im, mask_of(blob(130, 100, 40, 18)), HUP, 16)                                     # the pulse through the thin fur
    shade(im, mask_of(blob(80, 88, 46, 12)), (220, 170, 156, 255), 10)
    od = ImageDraw.Draw(im)
    fur(od, rnd, body, 2600, [(150, 92, 82, 255), (196, 136, 122, 255), (130, 80, 72, 255), (214, 160, 146, 255)], math.pi + 0.15, 4.5)
    for k, (x, y) in enumerate([(86, 82), (104, 76), (122, 74), (140, 76), (158, 80)]):     # the petals, seen edge on as rows of pores
        for j in range(4): od.ellipse(sc([(x - 1.5 + j * 2.2, y + 1 + j * 0.4), (x + 0.5 + j * 2.2, y + 3 + j * 0.4)]), fill=HUL)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    od.polygon(sc([(204, 116), (212, 124), (204, 130)]), fill=(80, 40, 36, 255))           # the notch of the mouth at the front
    return out


def urchin_top():
    rnd = random.Random(5502)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy, R = 112, 116, 88
    body = heart_shape(cx, cy, R, 1.05)
    d.polygon(sc(body), fill=HU)
    shade(im, mask_of(blob(cx, cy - 6, 30, 30)), HUP, 22)
    shade(im, mask_of(blob(cx - 30, cy - 40, 30, 22)), (226, 176, 160, 255), 14)
    od = ImageDraw.Draw(im)
    m = mask_of(body)
    for k in range(4200):                                                                  # fur combed back from the front notch
        x, y = rnd.uniform(0, W), rnd.uniform(0, W)
        if m.getpixel((int(x * S), int(y * S))) == 0: continue
        a = math.atan2(y - (cy - 60), x - cx) + rnd.uniform(-0.25, 0.25)
        L = rnd.uniform(2.5, 4.5)
        od.line(sc([(x, y), (x + math.cos(a) * L, y + math.sin(a) * L)]), fill=rnd.choice(((150, 92, 82, 255), (196, 136, 122, 255), (130, 80, 72, 255), (214, 160, 146, 255))), width=max(1, int(0.6 * S)))
    petals(od, cx, cy + 4, 46)
    od.line(sc([(cx, cy - 26), (cx, cy - 8)]), fill=HUD, width=int(2.4 * S))              # the groove down the front
    return outlined(im, 1.1)


# ---- the flying fox
BW, BWD, BWL, RUFF, FACE = (70, 50, 40, 255), (44, 30, 24, 255), (104, 76, 60, 255), (220, 160, 60, 255), (110, 74, 50, 255)


def beam(d, y, x0, x1):
    d.polygon(sc([(x0, y - 9), (x1, y - 9), (x1, y + 3), (x0, y + 3)]), fill=(120, 90, 60, 255))
    for x in range(int(x0) + 6, int(x1), 14): d.line(sc([(x, y - 7), (x + 10, y - 6)]), fill=(96, 70, 46, 255), width=int(0.8 * S))


def bat_side():
    rnd = random.Random(5503)
    im = new(); d = ImageDraw.Draw(im)
    beam(d, 22, 20, 204)
    for x in (104, 118):                                                                   # the feet gripping the beam
        d.line(sc([(x, 34), (x, 24)]), fill=BWD, width=int(2.4 * S))
        for k in (-1, 0, 1): d.line(sc([(x, 24), (x + k * 3, 18)]), fill=(30, 22, 18, 255), width=int(1.0 * S))
    wrap = spline([(96, 34), (134, 34), (150, 70), (146, 120), (132, 160), (118, 176), (104, 176), (92, 156), (82, 110), (84, 64), (96, 34)], 16)
    d.polygon(sc(wrap), fill=BW)
    out = new(); out.alpha_composite(im)
    od = ImageDraw.Draw(im)
    for k, (x0, y0, x1, y1) in enumerate([(100, 38, 92, 150), (116, 36, 112, 168), (130, 40, 136, 140)]):   # the finger bones under the wing
        od.line(sc(spline([(x0, y0), ((x0 + x1) / 2 + 4, (y0 + y1) / 2), (x1, y1)], 8)), fill=BWL, width=int(1.4 * S))
    shade(im, mask_of(blob(100, 80, 14, 50)), BWL, 10)
    od = ImageDraw.Draw(im)
    od.polygon(sc(spline([(96, 156), (130, 156), (136, 172), (118, 186), (98, 180), (92, 168)], 10)), fill=RUFF)      # the golden ruff
    for k in range(40):
        a = rnd.uniform(0, 6.28); r = rnd.uniform(4, 18)
        x, y = 114 + math.cos(a) * r, 170 + math.sin(a) * r * 0.6
        od.line(sc([(x, y), (x + rnd.uniform(-3, 3), y + 3)]), fill=(240, 196, 100, 255), width=max(1, int(0.6 * S)))
    head = spline([(100, 176), (128, 176), (136, 190), (130, 204), (118, 214), (108, 212), (98, 198)], 10)
    od.polygon(sc(head), fill=FACE)
    od.polygon(sc([(120, 206), (140, 212), (126, 216)]), fill=FACE)                       # the snout, turned up and out
    for x0 in (102, 118):                                                                  # the ears, pointing down (it hangs head down)
        od.polygon(sc([(x0, 202), (x0 + 4, 220), (x0 + 9, 204)]), fill=BWD)
    for y in (60, 64):                                                                     # the thumb claw at the wrist
        pass
    od.polygon(sc([(146, 66), (156, 60), (150, 72)]), fill=(30, 22, 18, 255))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    eye(od, 128, 196, 4.2, iris=(20, 14, 10, 255))
    od.ellipse(sc([(137, 210), (140, 213)]), fill=(20, 14, 10, 255))
    return out.rotate(0)


def bat_front():
    rnd = random.Random(5504)
    im = new(); d = ImageDraw.Draw(im)
    beam(d, 22, 10, 214)
    for x in (96, 128):
        d.line(sc([(x, 34), (x, 24)]), fill=BWD, width=int(2.4 * S))
        for k in (-1, 0, 1): d.line(sc([(x, 24), (x + k * 3, 18)]), fill=(30, 22, 18, 255), width=int(1.0 * S))
    wrap = spline([(84, 34), (140, 34), (172, 70), (170, 120), (150, 160), (126, 178), (98, 178), (74, 160), (54, 120), (52, 70), (84, 34)], 16)
    d.polygon(sc(wrap), fill=BW)
    od = ImageDraw.Draw(im)
    for x0, x1 in ((90, 70), (112, 112), (134, 154)):                                       # the folds where the wings cross
        od.line(sc(spline([(x0, 38), ((x0 + x1) / 2, 100), (x1, 150)], 8)), fill=BWL if x0 != 112 else BWD, width=int(1.6 * S))
    for s in (-1, 1):
        od.polygon(sc([(112 + s * 58, 64), (112 + s * 70, 56), (112 + s * 64, 72)]), fill=(30, 22, 18, 255))      # the thumb claws
    shade(im, mask_of(blob(84, 80, 16, 40)), BWL, 10)
    od = ImageDraw.Draw(im)
    od.polygon(sc(blob(112, 168, 30, 16)), fill=RUFF)
    for k in range(60):
        a = rnd.uniform(0, 6.28); r = rnd.uniform(4, 28)
        x, y = 112 + math.cos(a) * r, 168 + math.sin(a) * r * 0.5
        od.line(sc([(x, y), (x + rnd.uniform(-3, 3), y + 3)]), fill=(240, 196, 100, 255), width=max(1, int(0.6 * S)))
    od.polygon(sc(blob(112, 192, 18, 20)), fill=FACE)
    for s in (-1, 1): od.polygon(sc([(112 + s * 6, 204), (112 + s * 16, 222), (112 + s * 18, 200)]), fill=BWD)    # ears, pointing down
    od.polygon(sc([(104, 186), (120, 186), (112, 172)]), fill=(90, 60, 40, 255))           # the muzzle, pointing up
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, 112 + s * 8, 196, 3.8, iris=(20, 14, 10, 255))
    od.ellipse(sc([(109, 172), (115, 176)]), fill=(20, 14, 10, 255))
    return out


save_all('Fish_Pit_HeartUrchin', urchin_side(), urchin_top())
save_all('Fish_Pit_HopperCuttle', bat_side(), bat_front())
print('ok')
