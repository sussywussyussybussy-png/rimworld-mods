# The Lash Viper (PitLashViper.cs), the open eye's leviathan.
#   Fish_Pit_LashViper   an eyelash viper as long as a barge: yellow freckled with black, a pale belly, a broad flat
#                        head with a heat pit, crests of stiff lash-scales standing over each eye, the mouth a little
#                        open on its fangs; from the side its body in long S-curves with the head raised, from above in
#                        loops with the head up
#   Cesspit/PitViperHead.png   the trophy: its head mounted on a block of dark wood, crests up, fangs folded back
#   Cesspit/PitViperVenom.png  a dose of its venom in a stoppered glass vial, pale yellow
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_lashviper.py "<mod>/Textures/OpenSeas"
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


def save_all(name, east, north):
    e, n = fit(east), fit(north)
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


VY, VY2, VYL, VB = (226, 186, 50, 255), (176, 132, 30, 255), (250, 230, 150, 255), (34, 26, 18, 255)


def freckle(im, pts, rnd, n):
    m = new(); md = ImageDraw.Draw(m)
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys)); r = rnd.uniform(0.6, 1.6)
        md.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=VB[:3] + (rnd.randint(150, 230),))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(pts)))
    im.alpha_composite(m)


def scales(im, spine, widths, rnd):
    # a net of fine scale lines along the body
    m = new(); md = ImageDraw.Draw(m)
    for i in range(0, len(spine) - 1, 2):
        x, y = spine[i]; w = widths[i] / 2
        x1, y1 = spine[i + 1]
        a = math.atan2(y1 - y, x1 - x); nx, ny = -math.sin(a), math.cos(a)
        for k in (-0.6, -0.2, 0.2, 0.6):
            cx, cy = x + nx * w * k, y + ny * w * k
            md.arc(sc([(cx - 2, cy - 1.6), (cx + 2, cy + 1.6)]), math.degrees(a) + 90, math.degrees(a) + 270, fill=VY2[:3] + (120,), width=int(0.5 * S))
    return m


def body(im, spine, ws, rnd, belly=True):
    t, b = tubei(spine, ws)
    pts = t + b[::-1]
    d = ImageDraw.Draw(im)
    d.polygon(sc(pts), fill=VY)
    n = len(spine)
    wl = [ws[min(len(ws) - 1, int(i / max(1, n - 1) * (len(ws) - 1)))] for i in range(n)]
    sm = scales(im, spine, wl, rnd)
    sm.putalpha(ImageChops.multiply(sm.split()[3], mask_of(pts)))
    im.alpha_composite(sm)
    if belly:
        shade(im, mask_of(b + [(p[0], p[1] - 3) for p in b[::-1]]), VYL[:3] + (200,), 1.5)
    shade(im, mask_of(t + [(p[0], p[1] + 4) for p in t[::-1]]), VY2[:3] + (160,), 2)
    freckle(im, pts, rnd, int(len(spine) * 1.6))
    d = ImageDraw.Draw(im)
    d.polygon(sc(pts), outline=OL, width=int(1.0 * S))
    return t, b


def crest(d, x, y, ang, size, n=5):
    # a crest of stiff pointed lash-scales standing up over the eye, fanned
    for k in range(n):
        a = ang - 0.7 + k * 1.4 / (n - 1)
        L = size * (0.7 + 0.3 * math.sin(k / (n - 1) * math.pi))
        sp = size * 0.16
        bx, by = x + math.cos(ang + 1.57) * (k - (n - 1) / 2) * sp, y + math.sin(ang + 1.57) * (k - (n - 1) / 2) * sp
        tip = (bx + math.cos(a) * L, by + math.sin(a) * L)
        hw = max(1.1, size * 0.09)
        d.polygon(sc([(bx - math.cos(a + 1.57) * hw, by - math.sin(a + 1.57) * hw), tip, (bx + math.cos(a + 1.57) * hw, by + math.sin(a + 1.57) * hw)]), fill=(236, 196, 60, 255), outline=OL)


def snake_eye(d, x, y, r):
    d.ellipse(sc([(x - r - 0.8, y - r - 0.8), (x + r + 0.8, y + r + 0.8)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(240, 200, 60, 255))
    d.ellipse(sc([(x - r * 0.22, y - r * 0.85), (x + r * 0.22, y + r * 0.85)]), fill=(10, 8, 4, 255))
    d.ellipse(sc([(x - r * 0.6, y - r * 0.7), (x - r * 0.2, y - r * 0.3)]), fill=(255, 255, 240, 220))


def viper_side():
    rnd = random.Random(91)
    im = new()
    # long S-curves along the floor, then up into the raised neck and the head at the right
    spine = spline([(8, 160), (34, 172), (66, 164), (94, 142), (124, 152), (150, 168), (170, 152), (174, 120), (170, 96), (176, 80)], 12)
    ws = [3, 10, 17, 22, 25, 26, 26, 24, 21, 18]
    body(im, spine, ws, rnd)
    d = ImageDraw.Draw(im)
    # the head: broad, flat, the snout pointing right, the mouth a little open on the fangs
    hx, hy = 196, 74
    head = spline([(168, 72), (178, 58), (200, 56), (220, 62), (230, 70), (224, 78), (204, 84), (182, 90), (168, 84), (168, 72)], 6)
    d.polygon(sc(head), fill=VY)
    shade(im, mask_of(head), VYL[:3] + (150,), 2)
    freckle(im, head, rnd, 14)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(196, 80), (228, 74), (218, 92), (194, 90)]), fill=VYL, outline=OL)
    d.polygon(sc([(198, 80), (226, 75), (208, 84)]), fill=(170, 50, 60, 255))
    for fx in (216, 221):
        d.polygon(sc([(fx, 75), (fx + 2.2, 74.6), (fx + 1.2, 85)]), fill=(250, 248, 236, 255), outline=OL)
    d.polygon(sc(head), outline=OL, width=int(1.0 * S))
    shade(im, mask_of(spline([(180, 66), (200, 68), (216, 74), (214, 77), (198, 73), (180, 71), (180, 66)], 6)), VY2[:3] + (200,), 1)     # the dark stripe back from the eye
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(214, 66), (218, 70)]), fill=(40, 28, 14, 255))          # the heat pit
    d.ellipse(sc([(224, 64), (226.5, 66.5)]), fill=(40, 28, 14, 255))      # nostril
    snake_eye(d, 204, 65, 4.4)
    crest(d, 203, 60, -1.57 - 0.25, 16, 6)
    return outlined(im, 1.2)


def viper_top():
    rnd = random.Random(92)
    im = new()
    # from above: the body in loops, head at the top
    spine = spline([(150, 214), (178, 198), (180, 170), (150, 156), (100, 162), (60, 146), (58, 116), (92, 102), (142, 108), (170, 88), (162, 60), (130, 50), (114, 42), (112, 30)], 10)
    ws = [3, 10, 16, 21, 24, 26, 26, 26, 25, 23, 21, 19, 18, 17]
    body(im, spine, ws, rnd, belly=False)
    d = ImageDraw.Draw(im)
    head = spline([(112, 2), (124, 6), (134, 22), (130, 36), (112, 40), (94, 36), (90, 22), (100, 6), (112, 2)], 6)
    d.polygon(sc(head), fill=VY)
    shade(im, mask_of(blob(112, 22, 10, 12)), VYL[:3] + (120,), 3)
    freckle(im, head, rnd, 12)
    d = ImageDraw.Draw(im)
    d.polygon(sc(head), outline=OL, width=int(1.0 * S))
    for s in (1, -1):
        snake_eye(d, 112 + s * 14, 20, 3.6)
        crest(d, 112 + s * 15, 17, -1.57 + s * 0.9, 14, 6)
    return outlined(im, 1.2)


def trophy():
    rnd = random.Random(93)
    im = new(); d = ImageDraw.Draw(im)
    # the block of dark wood
    d.polygon(sc([(46, 150), (178, 150), (188, 196), (36, 196)]), fill=(70, 44, 30, 255), outline=OL)
    d.polygon(sc([(46, 150), (178, 150), (174, 160), (50, 160)]), fill=(104, 70, 46, 255), outline=OL)
    for k in range(6):
        y = 168 + k * 4.5
        d.line(sc([(44 + rnd.uniform(0, 10), y), (180 - rnd.uniform(0, 10), y + rnd.uniform(-1, 1))]), fill=(50, 30, 20, 200), width=int(0.7 * S))
    # the head on it from the side, mouth open: wide at the jaw, tapering to a blunt snout, flat on top
    head = spline([(30, 132), (40, 96), (78, 74), (130, 70), (176, 80), (206, 96), (210, 108), (190, 114), (150, 120), (110, 148), (60, 152), (30, 132)], 8)
    d.polygon(sc(head), fill=VY)
    shade(im, mask_of(blob(110, 86, 60, 12)), VYL[:3] + (170,), 6)
    shade(im, mask_of(blob(90, 148, 60, 8)), VY2[:3] + (190,), 4)
    sm = new(); smd = ImageDraw.Draw(sm)
    for y in range(76, 150, 6):
        for x in range(36 + (y // 6 % 2) * 3, 206, 6):
            smd.arc(sc([(x - 3, y - 2.4), (x + 3, y + 2.4)]), 200, 340, fill=VY2[:3] + (110,), width=int(0.6 * S))
    sm.putalpha(ImageChops.multiply(sm.split()[3], mask_of(head)))
    im.alpha_composite(sm)
    freckle(im, head, rnd, 50)
    d = ImageDraw.Draw(im)
    # the open mouth: pink, the lower jaw dropped, the fangs folded back along the roof
    d.polygon(sc(spline([(206, 108), (150, 122), (108, 140), (122, 160), (176, 140), (210, 116)], 6)), fill=VYL, outline=OL)
    d.polygon(sc(spline([(204, 110), (150, 124), (114, 140), (150, 134), (200, 118)], 6)), fill=(196, 80, 96, 255))
    for fx in (186, 172):
        d.polygon(sc([(fx, 113), (fx + 3, 112), (fx - 10, 122)]), fill=(250, 248, 236, 255), outline=OL)
    d.polygon(sc(head), outline=OL, width=int(1.2 * S))
    shade(im, mask_of(spline([(92, 92), (130, 94), (170, 102), (168, 108), (128, 102), (92, 100), (92, 92)], 6)), VY2[:3] + (200,), 2)     # the dark stripe back from the eye
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(176, 94), (183, 100)]), fill=(40, 28, 14, 255))     # the heat pit
    d.ellipse(sc([(198, 92), (202, 96)]), fill=(40, 28, 14, 255))      # nostril
    snake_eye(d, 150, 90, 8)
    crest(d, 148, 80, -1.57 - 0.3, 34, 7)
    out = outlined(im, 1.4)
    bb = out.getbbox(); x0, y0, x1, y1 = bb
    side = max(x1 - x0, y1 - y0) + 8 * S
    sq = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    sq.alpha_composite(out.crop(bb), ((side - (x1 - x0)) // 2, (side - (y1 - y0)) // 2))
    sq.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cesspit', 'PitViperHead.png'))


def vial():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    # a little stoppered glass vial, pale yellow venom in it, a paper label tied on
    glass = [(50, 40), (78, 40), (80, 52), (86, 100), (80, 112), (48, 112), (42, 100), (48, 52)]
    d.polygon(sc(glass), fill=(200, 220, 228, 110), outline=OL)
    d.polygon(sc([(49, 60), (79, 60), (84, 100), (79, 110), (49, 110), (44, 100)]), fill=(236, 206, 80, 245))
    d.polygon(sc(glass), outline=OL, width=int(1.0 * S))
    d.rectangle(sc([(52, 26), (76, 42)]), fill=(150, 100, 60, 255), outline=OL)
    d.line(sc([(52, 60), (78, 60)]), fill=(255, 240, 180, 255), width=int(1.2 * S))
    d.line(sc([(52, 66), (50, 104)]), fill=(255, 255, 255, 170), width=int(2 * S))
    d.polygon(sc([(56, 76), (74, 74), (76, 90), (58, 92)]), fill=(240, 230, 210, 255), outline=OL)
    d.line(sc([(60, 81), (71, 80)]), fill=(120, 40, 30, 255), width=int(0.8 * S))
    d.line(sc([(60, 86), (68, 85)]), fill=(120, 40, 30, 255), width=int(0.8 * S))
    d.line(sc([(56, 76), (54, 44)]), fill=(160, 120, 80, 255), width=int(0.7 * S))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(sh).ellipse(sc([(40, 108), (90, 118)]), fill=(0, 0, 0, 90))
    sh = sh.filter(ImageFilter.GaussianBlur(2 * S))
    sh.alpha_composite(im)
    sh.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cesspit', 'PitViperVenom.png'))


save_all('Fish_Pit_LashViper', viper_side(), viper_top())
trophy()
vial()
print('ok')
