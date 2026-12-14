# The Zodiac Ray (14 Dec), the first of the summoned leviathans: the drowned planetarium.
#   FishAnimal/Fish_Pit_ZodiacRay_{east,north,south}.png  224x224, and Cesspit/Fish/Fish_Pit_ZodiacRay.png 128x128:
#       a manta from above, black as the dome, her horns curled forward, her back a star chart, pale spots joined in fine
#       lines, the constellations of a sky that never was, a faint glow on each, and across her wings and down her the
#       four great gold stars of her own picture, wingtip, wingtip, head and tail; a long whip tail
#   Cesspit/PitZodiacChart.png  128x128: her trophy, her back stretched on a round frame of driftwood, the chart on it
#   Cesspit/Features/LecturerNotes/LecturerNotes{A,B,C}.png  128x128: loose pages of the lecturer's notes, water-stained,
#       the ink run, lines of a careful hand, on one a little sketch of four stars joined in a kite
#   python art_zodiacray.py "<mod>/Textures/OpenSeas" "<staged Textures>/OpenSeas/Cesspit/Features"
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


RB, RS, RG = (22, 22, 34, 255), (60, 64, 90, 255), (255, 214, 110)


def stars_on(im, body, rnd, cx, cy, scale, big):
    # the chart: little stars joined in constellations, each with a faint glow; and her own four great stars
    m = mask_of(body)
    g = new(); gd = ImageDraw.Draw(g)
    glow = new(); gl = ImageDraw.Draw(glow)
    for c in range(9):
        x0, y0 = cx + rnd.uniform(-70, 70) * scale, cy + rnd.uniform(-50, 50) * scale
        pts = []
        for s in range(rnd.randint(3, 5)):
            x, y = x0 + rnd.uniform(-16, 16) * scale, y0 + rnd.uniform(-16, 16) * scale
            if m.getpixel((int(x * S), int(y * S))) == 0: continue
            pts.append((x, y))
        if len(pts) > 1: gd.line(sc(pts), fill=(120, 130, 170, 150), width=max(1, int(0.5 * S)))
        for x, y in pts:
            r = rnd.uniform(0.9, 1.6) * scale
            gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(226, 232, 255, 255))
            gl.ellipse(sc([(x - r * 3, y - r * 3), (x + r * 3, y + r * 3)]), fill=(170, 190, 255, 120))
    for k in range(60):                                                                      # the dust of small stars
        x, y = cx + rnd.uniform(-90, 90) * scale, cy + rnd.uniform(-70, 70) * scale
        if m.getpixel((int(x * S), int(y * S))) == 0: continue
        r = rnd.uniform(0.3, 0.6) * scale
        gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(190, 200, 240, 200))
    im.alpha_composite(clip_to(glow.filter(ImageFilter.GaussianBlur(2 * S)), body))
    im.alpha_composite(clip_to(g, body))
    if big:
        gd2 = ImageDraw.Draw(im)
        bigs = big
        gd2.line(sc([bigs[0], bigs[2], bigs[1], bigs[3], bigs[0]]), fill=RG + (110,), width=max(1, int(0.8 * S)))
        bl = new(); bd = ImageDraw.Draw(bl)
        for x, y in bigs: bd.ellipse(sc([(x - 7 * scale, y - 7 * scale), (x + 7 * scale, y + 7 * scale)]), fill=RG + (170,))
        im.alpha_composite(bl.filter(ImageFilter.GaussianBlur(3 * S)))
        gd2 = ImageDraw.Draw(im)
        for x, y in bigs:
            r = 3.2 * scale
            pts = []
            for k in range(8):                                                               # a four-pointed star
                a = k * math.pi / 4
                rr = r if k % 2 == 0 else r * 0.38
                pts.append((x + math.cos(a) * rr, y + math.sin(a) * rr))
            gd2.polygon(sc(pts), fill=(255, 240, 190, 255))


def ray_top():
    rnd = random.Random(5901)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    tail = spline([(cx, 150), (cx + 3, 180), (cx - 2, 204), (cx + 2, 222)], 10)
    d.line(sc(tail), fill=RB, width=int(3 * S))
    body = spline([(cx - 10, 44), (cx - 30, 52), (cx - 70, 74), (cx - 106, 104), (cx - 80, 114), (cx - 46, 126), (cx - 16, 150), (cx, 156),
                   (cx + 16, 150), (cx + 46, 126), (cx + 80, 114), (cx + 106, 104), (cx + 70, 74), (cx + 30, 52), (cx + 10, 44)], 16)
    d.polygon(sc(body), fill=RB)
    shade(im, mask_of(blob(cx, 96, 30, 40)), RS, 16)
    shade(im, mask_of(blob(cx - 60, 92, 30, 10)), RS, 10)
    shade(im, mask_of(blob(cx + 60, 92, 30, 10)), RS, 10)
    stars_on(im, body, rnd, cx, 96, 1.0, [(cx - 88, 104), (cx + 88, 104), (cx, 62), (cx, 142)])
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):                                                                        # the horns, curled forward
        horn = spline([(cx + s * 10, 48), (cx + s * 16, 30), (cx + s * 10, 20), (cx + s * 4, 24)], 8)
        od.line(sc(horn), fill=OL, width=int(5.2 * S)); od.line(sc(horn), fill=RB, width=int(3.4 * S))
        eye(od, cx + s * 16, 52, 2.6, iris=(120, 140, 220, 255))
    return out


def chart():
    rnd = random.Random(5902)
    W2 = 128
    im = new()
    d = ImageDraw.Draw(im)
    cx, cy, R = 112, 112, 96
    d.ellipse(sc([(cx - R, cy - R), (cx + R, cy + R)]), fill=(120, 90, 60, 255), outline=OL, width=int(1.5 * S))   # the driftwood frame
    for k in range(40):
        a = rnd.uniform(0, 6.28)
        d.arc(sc([(cx - R + 3, cy - R + 3), (cx + R - 3, cy + R - 3)]), math.degrees(a), math.degrees(a) + rnd.uniform(6, 20), fill=(150, 118, 84, 255), width=int(1.4 * S))
    hide = blob(cx, cy, R - 10, R - 10)
    d.polygon(sc(hide), fill=RB)
    shade(im, mask_of(blob(cx - 20, cy - 20, 40, 40)), RS, 20)
    stars_on(im, hide, rnd, cx, cy, 1.05, [(cx - 60, cy + 6), (cx + 60, cy + 6), (cx, cy - 46), (cx, cy + 56)])
    d = ImageDraw.Draw(im)
    for k in range(16):                                                                      # the lacing to the frame
        a = k * 6.283 / 16
        d.line(sc([(cx + math.cos(a) * (R - 12), cy + math.sin(a) * (R - 12)), (cx + math.cos(a) * (R - 2), cy + math.sin(a) * (R - 2))]), fill=(200, 180, 140, 255), width=max(1, int(0.8 * S)))
    return outlined(im, 0.8)


def page(seed, sketch):
    rnd = random.Random(seed)
    im = Image.new('RGBA', (128 * 4, 128 * 4), (0, 0, 0, 0))
    S4 = 4
    def s4(pts): return [(x * S4, y * S4) for x, y in pts]
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(lay)
    a = rnd.uniform(-0.6, 0.6); cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    w, h = 26, 34
    corners = [(-w, -h), (w, -h), (w, h), (-w, h)]
    pts = [(cx + x * math.cos(a) - y * math.sin(a), cy + x * math.sin(a) + y * math.cos(a)) for x, y in corners]
    pts[2] = (pts[2][0] - 3, pts[2][1] - 4)                                                  # a corner curled
    d.polygon(s4(pts), fill=(226, 218, 190, 255), outline=(90, 80, 64, 255))
    for k in range(3):                                                                       # water stains
        x, y = cx + rnd.uniform(-18, 18), cy + rnd.uniform(-24, 24); r = rnd.uniform(5, 10)
        d.ellipse(s4([(x - r, y - r), (x + r, y + r)]), outline=(176, 160, 120, 160), width=4)
    def P(u, v): return (cx + u * math.cos(a) - v * math.sin(a), cy + u * math.sin(a) + v * math.cos(a))
    ink = (60, 70, 110, 220)
    top = -h + 6
    for line in range(9):                                                                    # lines of a careful hand, run
        v = top + line * 6.2
        if sketch and 4 <= line <= 7: continue
        u = -w + 4
        while u < w - 5:
            L = rnd.uniform(3, 8)
            if u + L > w - 4: break
            d.line(s4([P(u, v), P(u + L, v + rnd.uniform(-0.3, 0.3))]), fill=ink, width=3)
            u += L + rnd.uniform(1.4, 2.6)
    if sketch:                                                                               # four stars in a kite
        k = [P(-12, 28 - 22), P(12, 28 - 22), P(0, 18 - 22 - 4), P(0, 38 - 22)]
        d.line(s4([k[0], k[2], k[1], k[3], k[0]]), fill=ink, width=3)
        for x, y in k: d.ellipse(s4([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=(40, 50, 90, 255))
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(1.2 * S4))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * 80 // 255))
    im.alpha_composite(ImageChops.offset(sh, 4, 6)); im.alpha_composite(lay)
    return im.resize((128, 128), Image.LANCZOS)


rt = ray_top()
save_all('Fish_Pit_ZodiacRay', rot90(rt), rt, flip=True)
c = chart()
fit(c, 2).resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cesspit', 'PitZodiacChart.png'))
FD = sys.argv[2]
os.makedirs(os.path.join(FD, 'LecturerNotes'), exist_ok=True)
for n, sd, sk in (('A', 5911, False), ('B', 5912, True), ('C', 5913, False)):
    page(sd, sk).save(os.path.join(FD, 'LecturerNotes', 'LecturerNotes' + n + '.png'))
print('ok')
