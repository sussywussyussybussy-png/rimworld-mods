# The stratum's new life, XVI (13 Dec): four new creatures of the cesspit.
#   Fish_Pit_Velella      a by-the-wind sailor from above: a deep blue oval float ringed with growth lines, the clear
#                         stiff sail set diagonally across it, and a fringe of short blue tentacles round the edge
#   Fish_Pit_MurmurSprat  a sprat of the drowned sky: a small slim silver fish, blue-green on the back, that wheels with
#                         ten thousand others like starlings at dusk; side on
#   Fish_Pit_Clingfish    a clingfish from above: flat and tadpole-shaped, the broad head, red-brown with pale spots, the
#                         sucking disc showing at the sides, two blue eyespots behind the head
#   Fish_Pit_EiderDuck    a drake eider: white back and breast, black belly and cap, the soft green nape, the long wedge
#                         of a bill; side on
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife16.py "<mod>/Textures/OpenSeas"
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




def velella():
    rnd = random.Random(4431)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    for k in range(70):                                                         # the tentacle fringe
        t = 2 * math.pi * k / 70
        x0, y0 = cx + math.cos(t) * 60, cy + math.sin(t) * 42
        L = rnd.uniform(6, 12)
        d.line(sc([(x0, y0), (x0 + math.cos(t) * L, y0 + math.sin(t) * L)]), fill=(90, 150, 230, 255), width=int(2.4 * S))
    d.polygon(sc(blob(cx, cy, 62, 44)), fill=(30, 70, 170, 255))
    for k in range(6):                                                          # the growth rings of the float
        d.polygon(sc(blob(cx, cy, 56 - k * 9, 39 - k * 6.4)), outline=(110, 170, 240, 255))
    shade(im, mask_of(blob(cx - 18, cy - 12, 26, 14)), (200, 230, 255, 140), 6)
    sail = new(); sd = ImageDraw.Draw(sail)                                     # the clear sail, diagonal
    sd.polygon(sc([(cx - 44, cy + 26), (cx + 46, cy - 28), (cx - 10, cy - 46)]), fill=(220, 240, 255, 120), outline=(240, 250, 255, 255))
    sd.line(sc([(cx - 44, cy + 26), (cx + 46, cy - 28)]), fill=(255, 255, 255, 255), width=int(1.6 * S))
    for k in range(1, 6): sd.line(sc([(cx - 44 + k * 15, cy + 26 - k * 9), (cx - 10 + (k - 3) * 2, cy - 46 + k * 2)]), fill=(240, 250, 255, 140), width=max(1, int(0.6 * S)))
    im.alpha_composite(sail)
    return outlined(im)


def sprat():
    rnd = random.Random(4432)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc([(40, 112), (12, 92), (20, 112), (12, 132), (40, 116)]), fill=(150, 170, 180, 255))
    body = spline([(206, 112), (188, 98), (150, 90), (100, 92), (60, 102), (38, 112), (60, 120), (100, 128), (150, 128), (188, 122), (206, 112)], 10)
    d.polygon(sc(body), fill=(214, 222, 228, 255))
    m = mask_of(spline([(206, 110), (188, 96), (150, 88), (100, 90), (60, 100), (38, 110), (100, 106), (190, 106)], 6)); g = Image.new('RGBA', im.size, (60, 130, 140, 255)); g.putalpha(ImageChops.multiply(m, mask_of(body))); im.alpha_composite(g)
    shade(im, mask_of(blob(120, 112, 70, 3)), (255, 255, 255, 220), 2)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(120, 92), (110, 76), (100, 92)]), fill=(150, 170, 180, 255))
    for k in range(10): d.arc(sc([(80 + k * 10, 100), (90 + k * 10, 120)]), 300, 60, fill=(170, 186, 196, 255), width=max(1, int(0.6 * S)))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 188, 108, 5, iris=(30, 30, 40, 255))
    return out


def clingfish():
    rnd = random.Random(4433)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = spline([(cx, 30), (cx, 70), (cx, 120), (cx + 4, 170), (cx + 10, 200)], 10)
    top, bot = tubei(spine, [60, 84, 66, 34, 14])
    for s in (-1, 1): d.polygon(sc(blob(cx + s * 32, 92, 14, 22)), fill=(200, 120, 100, 255))     # the disc showing at the sides
    d.polygon(sc(blob(cx + 12, 206, 12, 14)), fill=(190, 90, 70, 255))
    d.polygon(sc(poly(top, bot)), fill=(170, 70, 50, 255))
    d.polygon(sc(blob(cx, 40, 30, 20)), fill=(170, 70, 50, 255))
    mottle(im, poly(top, bot), rnd, 40, [(240, 220, 200, 220), (120, 40, 30, 180)], 1.5, 3.5, 0.4)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): d.ellipse(sc([(cx + s * 16 - 6, 110), (cx + s * 16 + 6, 122)]), fill=(60, 120, 220, 255), outline=(250, 250, 255, 255), width=int(1.2 * S))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 18, 44, 4.5, iris=(40, 120, 60, 255))
    return out


def eider():
    rnd = random.Random(4434)
    im = new(); d = ImageDraw.Draw(im)
    body = spline([(36, 120), (60, 98), (110, 90), (150, 92), (172, 104), (168, 132), (140, 146), (90, 148), (50, 140), (36, 120)], 10)
    d.polygon(sc(body), fill=(250, 250, 246, 255))
    m = mask_of(spline([(36, 124), (60, 132), (100, 136), (150, 134), (172, 124), (168, 150), (40, 150)], 6)); g = Image.new('RGBA', im.size, (24, 24, 26, 255)); g.putalpha(ImageChops.multiply(m, mask_of(body))); im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(40, 116), (14, 108), (20, 126), (44, 130)]), fill=(24, 24, 26, 255))                 # the black tail
    d.polygon(sc(spline([(60, 104), (90, 100), (110, 112), (80, 118), (60, 112)], 5)), fill=(24, 24, 26, 255))   # the black flight feathers
    d.polygon(sc(spline([(148, 100), (156, 72), (172, 58), (194, 58), (204, 72), (196, 90), (174, 100), (160, 110)], 8)), fill=(250, 250, 246, 255))   # the head and neck
    d.polygon(sc(spline([(160, 64), (176, 52), (196, 56), (190, 66), (172, 70)], 5)), fill=(24, 24, 26, 255))      # the black cap
    d.polygon(sc(spline([(156, 76), (164, 68), (172, 74), (166, 90), (158, 90)], 5)), fill=(170, 210, 150, 255))   # the green nape
    d.polygon(sc(spline([(118, 100), (150, 96), (160, 112), (140, 112)], 5)), fill=(246, 220, 200, 255))          # the rosy breast
    d.polygon(sc([(200, 62), (224, 76), (220, 82), (198, 80)]), fill=(150, 170, 120, 255))                   # the long wedge bill
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 192, 68, 2.4, iris=(40, 30, 20, 255))
    return out


k = velella(); save_all('Fish_Pit_Velella', rot90(rot90(rot90(k))), k)
e = sprat(); save_all('Fish_Pit_MurmurSprat', e, rot90(e))
# redrawn in art_redraw593.py: k = clingfish(); save_all('Fish_Pit_Clingfish', rot90(rot90(rot90(k))), k)
e = eider(); save_all('Fish_Pit_EiderDuck', e, rot90(e))
print('ok')
