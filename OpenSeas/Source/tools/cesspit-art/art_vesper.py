# THE VESPER (PitVesper.cs): the twilight shelf's leviathan, a vampire squid the size of a barn: a black-red mantle with
# two fins like ears, blue eyes as big as plates, a cloak of webbing between eight arms lined with soft white spines and
# black at the tips, lights at the fin bases and the arm tips, and two long filaments; the lens of its eye (a sphere of
# clear blue on a slate stand), and its two dishes, vesper sashimi and braised cloak.
#   python art_vesper.py <OpenSeas Textures>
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



# ---- the Vesper
MAN, MANL, MAND = (74, 20, 30, 255), (132, 44, 56, 255), (34, 10, 16, 255)
WEB, WEBL = (42, 12, 20, 255), (96, 30, 42, 255)
SPN, TIPB, LITE = (236, 226, 220, 255), (14, 10, 12, 255), (110, 170, 255)


def light(im, x, y, r, a=230):
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(x - r * 3, y - r * 3), (x + r * 3, y + r * 3)]), fill=LITE + (110,))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(r * 1.3 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(200, 230, 255, a))


def big_eye(im, x, y, r):
    g = new(); ImageDraw.Draw(g).ellipse(sc([(x - r * 1.6, y - r * 1.6), (x + r * 1.6, y + r * 1.6)]), fill=LITE + (120,))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(r * 0.5 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(x - r - 1.2, y - r - 1.2), (x + r + 1.2, y + r + 1.2)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(70, 130, 220, 255))
    d.ellipse(sc([(x - r * 0.75, y - r * 0.75), (x + r * 0.75, y + r * 0.75)]), fill=(110, 175, 250, 255))
    d.ellipse(sc([(x - r * 0.42, y - r * 0.42), (x + r * 0.42, y + r * 0.42)]), fill=(10, 14, 30, 255))
    d.ellipse(sc([(x - r * 0.6, y - r * 0.7), (x - r * 0.1, y - r * 0.25)]), fill=(255, 255, 255, 235))


def vesper_side():
    im = new()
    rnd = random.Random(5381)
    hub = (136, 106)
    rim = [(150, 50), (184, 34), (212, 52), (222, 86), (224, 120), (214, 154), (190, 176), (154, 168)]   # the arm tips, round the cloak's rim
    # the filaments first, behind everything: one out ahead under the cloak, one trailing back under the mantle
    fl = new(); fd = ImageDraw.Draw(fl)
    for pts in ([hub, (170, 150), (196, 196), (222, 214)], [hub, (110, 150), (60, 170), (10, 160)]):
        sp = spline(pts, 10)
        fd.line(sc(sp), fill=OL, width=int(2.2 * S)); fd.line(sc(sp), fill=(200, 150, 160, 255), width=int(1.1 * S))
    im.alpha_composite(fl)
    # the cloak: webbing between the arms, scalloped between each pair of tips
    web = [hub]
    for k in range(len(rim)):
        web.append(rim[k])
        if k + 1 < len(rim):
            mx, my = (rim[k][0] + rim[k + 1][0]) / 2, (rim[k][1] + rim[k + 1][1]) / 2
            ix, iy = mx + (hub[0] - mx) * 0.16, my + (hub[1] - my) * 0.16
            web.append((ix, iy))
    cl = new(); cd = ImageDraw.Draw(cl)
    cd.polygon(sc(spline(web + [hub], 4)), fill=WEB)
    tone = new(); td = ImageDraw.Draw(tone)
    td.ellipse(sc([(146, 60), (206, 150)]), fill=WEBL[:3] + (150,))
    cl.alpha_composite(clip_to(tone.filter(ImageFilter.GaussianBlur(9 * S)), spline(web + [hub], 4)))
    cd = ImageDraw.Draw(cl)
    for (tx, ty) in rim:                                                                                    # the arms in the webbing, the spines along them
        arm = spline([hub, ((hub[0] + tx) / 2 + rnd.uniform(-3, 3), (hub[1] + ty) / 2 + rnd.uniform(-3, 3)), (tx, ty)], 8)
        cd.line(sc(arm), fill=MAND, width=int(4.4 * S))
        cd.line(sc(arm), fill=MAN, width=int(3 * S))
        for i in range(3, len(arm) - 2, 2):
            x0, y0 = arm[i - 1]; x1, y1 = arm[i + 1]
            a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
            x, y = arm[i]
            for s in (-1, 1): cd.line(sc([(x + nx * s * 1.4, y + ny * s * 1.4), (x + nx * s * 4.4 + math.cos(a) * 1.5, y + ny * s * 4.4 + math.sin(a) * 1.5)]), fill=SPN, width=int(0.8 * S))
        cd.line(sc(arm[-5:]), fill=TIPB, width=int(3.4 * S))
    im.alpha_composite(outlined(cl, 1.0))
    # the mantle, with its ear fins
    body = new(); bd = ImageDraw.Draw(body)
    for fy, s in ((70, -1), (142, 1)):
        fin = spline([(70, 104 + s * 20), (54, fy + s * 4), (34, fy + s * 10), (28, fy - s * 6), (48, 104 + s * 10)], 8)
        bd.polygon(sc(fin), fill=MAN)
    mantle = blob(88, 104, 56, 34, wob=lambda a: 1.0 - 0.18 * max(0.0, -math.cos(a)) ** 2)
    bd.polygon(sc(mantle), fill=MAN)
    bd.polygon(sc(blob(130, 104, 18, 24)), fill=MAN)                                                         # the head under the cloak
    hl = new(); hd = ImageDraw.Draw(hl)
    hd.ellipse(sc([(50, 78), (120, 98)]), fill=MANL[:3] + (200,))
    hd.ellipse(sc([(40, 116), (130, 140)]), fill=MAND[:3] + (220,))
    body.alpha_composite(clip_to(hl.filter(ImageFilter.GaussianBlur(6 * S)), mantle))
    mottle(body, mantle, rnd, 40, [(30, 8, 12, 150), (150, 60, 70, 90)], 1.5, 3.5, 0.8)
    im.alpha_composite(outlined(body, 1.0))
    for (x, y) in ((48, 88), (48, 120)): light(im, x, y, 2.2)                                               # the lights at the fin bases
    for (tx, ty) in rim[::2]: light(im, tx - 3, ty + 2, 1.4, 200)                                          # and at the arm tips
    big_eye(im, 124, 96, 12)
    return im


def vesper_top():
    im = new()
    rnd = random.Random(5382)
    cx, hub = 112, (112, 112)
    tips = [(cx + math.cos(math.radians(a)) * 92, 92 + math.sin(math.radians(a)) * 80) for a in range(-180, 1, 26)][:8]
    fl = new(); fd = ImageDraw.Draw(fl)
    for pts in ([hub, (80, 60), (40, 30), (6, 40)], [hub, (150, 70), (190, 20), (220, 12)]):
        sp = spline(pts, 10)
        fd.line(sc(sp), fill=OL, width=int(2.2 * S)); fd.line(sc(sp), fill=(200, 150, 160, 255), width=int(1.1 * S))
    im.alpha_composite(fl)
    web = [hub]
    for k in range(len(tips)):
        web.append(tips[k])
        if k + 1 < len(tips):
            mx, my = (tips[k][0] + tips[k + 1][0]) / 2, (tips[k][1] + tips[k + 1][1]) / 2
            web.append((mx + (hub[0] - mx) * 0.16, my + (hub[1] - my) * 0.16))
    cl = new(); cd = ImageDraw.Draw(cl)
    wp = spline(web + [hub], 4)
    cd.polygon(sc(wp), fill=WEB)
    tone = new(); ImageDraw.Draw(tone).ellipse(sc([(50, 30), (174, 110)]), fill=WEBL[:3] + (150,))
    cl.alpha_composite(clip_to(tone.filter(ImageFilter.GaussianBlur(10 * S)), wp))
    cd = ImageDraw.Draw(cl)
    for (tx, ty) in tips:
        arm = spline([hub, ((hub[0] + tx) / 2, (hub[1] + ty) / 2), (tx, ty)], 8)
        cd.line(sc(arm), fill=MAND, width=int(4.4 * S)); cd.line(sc(arm), fill=MAN, width=int(3 * S))
        for i in range(3, len(arm) - 2, 2):
            x0, y0 = arm[i - 1]; x1, y1 = arm[i + 1]
            a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
            x, y = arm[i]
            for s in (-1, 1): cd.line(sc([(x + nx * s * 1.4, y + ny * s * 1.4), (x + nx * s * 4.2, y + ny * s * 4.2)]), fill=SPN, width=int(0.8 * S))
        cd.line(sc(arm[-5:]), fill=TIPB, width=int(3.4 * S))
    im.alpha_composite(outlined(cl, 1.0))
    body = new(); bd = ImageDraw.Draw(body)
    for s in (-1, 1):
        fin = spline([(cx + s * 22, 166), (cx + s * 46, 172), (cx + s * 56, 190), (cx + s * 40, 198), (cx + s * 20, 184)], 8)
        bd.polygon(sc(fin), fill=MAN)
    mantle = blob(cx, 160, 30, 50, wob=lambda a: 1.0 - 0.15 * max(0.0, math.sin(a)) ** 2)
    bd.polygon(sc(mantle), fill=MAN)
    bd.polygon(sc(blob(cx, 118, 24, 14)), fill=MAN)
    hl = new(); ImageDraw.Draw(hl).ellipse(sc([(cx - 16, 124), (cx + 4, 190)]), fill=MANL[:3] + (200,))
    body.alpha_composite(clip_to(hl.filter(ImageFilter.GaussianBlur(6 * S)), mantle))
    mottle(body, mantle, rnd, 30, [(30, 8, 12, 150), (150, 60, 70, 90)], 1.5, 3.5, 0.8)
    im.alpha_composite(outlined(body, 1.0))
    for s in (-1, 1): light(im, cx + s * 22, 176, 2.2)
    for (tx, ty) in tips[::2]: light(im, tx, ty + 3, 1.4, 200)
    for s in (-1, 1): big_eye(im, cx + s * 20, 118, 8.5)
    return im


def lens():
    R = 128
    im = Image.new('RGBA', (R * S, R * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(22, 104), (106, 120)]), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2.5 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(30, 112), (98, 112), (88, 96), (40, 96)]), fill=(46, 48, 56, 255), outline=OL)           # a stand of black slate
    d.line(sc([(42, 98), (86, 98)]), fill=(90, 94, 104, 255), width=int(1 * S))
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(g).ellipse(sc([(14, 6), (114, 106)]), fill=(110, 170, 255, 100))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(8 * S)))
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0)); ld = ImageDraw.Draw(lay)
    cx, cy, r = 64, 56, 38
    ld.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=(60, 120, 210, 235))
    tone = Image.new('RGBA', im.size, (0, 0, 0, 0)); td = ImageDraw.Draw(tone)
    td.ellipse(sc([(cx - r * 0.6, cy - r * 0.2), (cx + r * 0.9, cy + r * 0.95)]), fill=(170, 215, 255, 200))
    td.ellipse(sc([(cx - r, cy - r), (cx + r * 0.1, cy - r * 0.1)]), fill=(30, 60, 140, 160))
    tone = tone.filter(ImageFilter.GaussianBlur(7 * S))
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=255)
    tone.putalpha(ImageChops.multiply(tone.split()[3], m)); lay.alpha_composite(tone)
    ld = ImageDraw.Draw(lay)
    ld.arc(sc([(cx - r * 0.7, cy - r * 0.7), (cx + r * 0.7, cy + r * 0.7)]), 200, 260, fill=(255, 255, 255, 220), width=int(2.4 * S))
    ld.ellipse(sc([(cx - r * 0.5, cy - r * 0.62), (cx - r * 0.24, cy - r * 0.38)]), fill=(255, 255, 255, 240))
    lay = outlined(lay, 1.1)
    im.alpha_composite(lay)
    return im.resize((R, R), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def vesper_sashimi():
    rnd = random.Random(5383)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(10, 30), (120, 120)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(8, 24), (120, 112)]), fill=(240, 238, 232, 255), outline=OL, width=int(1.3 * S))        # a white plate
    d.ellipse(sc([(16, 32), (112, 104)]), fill=(250, 250, 246, 255))
    piv = (40, 84)
    for k in range(9):                                                                                      # the slices in a fan
        a = math.radians(-78 + k * 12)
        tip = (piv[0] + math.cos(a) * 62, piv[1] + math.sin(a) * 44)
        l = (piv[0] + math.cos(a - 0.09) * 60, piv[1] + math.sin(a - 0.09) * 42)
        sl = new0 = dnew(); sd = ImageDraw.Draw(sl)
        poly_ = spline([piv, l, tip, (piv[0] + math.cos(a + 0.09) * 60, piv[1] + math.sin(a + 0.09) * 42), piv], 6)
        sd.polygon(sc(poly_), fill=(232, 150, 160, 255))
        edge = dnew(); ed_ = ImageDraw.Draw(edge)
        ed_.line(sc([l, tip]), fill=(70, 14, 24, 255), width=int(5 * S))
        edge = edge.filter(ImageFilter.GaussianBlur(1.6 * S))
        edge.putalpha(ImageChops.multiply(edge.split()[3], sl.split()[3])); sl.alpha_composite(edge)
        sd = ImageDraw.Draw(sl)
        for j in range(4):                                                                                  # the blue of its lights
            t = rnd.uniform(0.35, 0.9); x, y = piv[0] + math.cos(a) * 60 * t, piv[1] + math.sin(a) * 42 * t
            sd.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=(120, 180, 255, 255))
        sd.line(sc(poly_), fill=(120, 50, 60, 255), width=int(0.6 * S))
        im.alpha_composite(sl)
    d = ImageDraw.Draw(im)
    for k in range(5):
        x, y = 92 + rnd.uniform(-6, 6), 86 + rnd.uniform(-6, 6)
        d.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=(246, 246, 246, 255), outline=(180, 180, 180, 255))
    d.polygon(sc([(84, 92), (98, 86), (104, 96), (90, 102)]), fill=(250, 210, 70, 255), outline=OL)          # a wedge of yuzu
    d.line(sc([(88, 94), (100, 92)]), fill=(255, 240, 170, 255), width=int(0.8 * S))
    gl = dnew(); ImageDraw.Draw(gl).ellipse(sc([(30, 36), (100, 90)]), fill=(110, 170, 255, 50))
    im.alpha_composite(gl.filter(ImageFilter.GaussianBlur(6 * S)))
    dsave(im, 'SignatureVesper')


def braised_cloak():
    rnd = random.Random(5384)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 26), (122, 122)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(8, 20), (120, 116)]), fill=(40, 34, 40, 255), outline=OL, width=int(1.4 * S))           # a dark shallow bowl
    d.ellipse(sc([(16, 28), (112, 108)]), fill=(70, 22, 28, 255))                                            # the wine sauce
    gl = dnew(); ImageDraw.Draw(gl).ellipse(sc([(26, 34), (70, 64)]), fill=(170, 60, 60, 150))
    im.alpha_composite(gl.filter(ImageFilter.GaussianBlur(5 * S)))
    d = ImageDraw.Draw(im)
    for k in range(3):                                                                                      # folds of the cloak, soft as velvet
        cx, cy = 50 + k * 15, 60 + (k % 2) * 14
        fold = spline([(cx - 20, cy + 8), (cx - 10, cy - 10), (cx + 6, cy - 14), (cx + 22, cy), (cx + 16, cy + 16), (cx - 6, cy + 18), (cx - 20, cy + 8)], 6)
        d.polygon(sc(fold), fill=(140, 48, 60, 255), outline=OL)
        d.line(sc(fold[2:9]), fill=(214, 120, 130, 255), width=int(1.6 * S))
        d.line(sc(fold[9:16]), fill=(90, 26, 36, 255), width=int(1.6 * S))
        for j in range(6):                                                                                  # the soft spines along its edge
            t = 0.1 + j * 0.15; i = int(t * (len(fold) - 1)); x, y = fold[i]
            d.line(sc([(x, y), (x + rnd.uniform(-2, 2), y - 3)]), fill=(236, 220, 214, 255), width=int(0.9 * S))
    for k in range(14):                                                                                     # gloss on the sauce
        x, y = rnd.uniform(24, 104), rnd.uniform(36, 100)
        if ((x - 64) / 46) ** 2 + ((y - 68) / 38) ** 2 < 1:
            d.ellipse(sc([(x - 1.2, y - 0.8), (x + 1.2, y + 0.8)]), fill=(220, 140, 140, 200))
    d.polygon(sc([(78, 96), (100, 84), (104, 88), (82, 100)]), fill=(90, 120, 60, 255), outline=OL)           # a bay leaf
    d.line(sc([(80, 97), (102, 86)]), fill=(140, 170, 100, 255), width=int(0.6 * S))
    dsave(im, 'SignatureVesperCloak')


save_all('Fish_Pit_Vesper', vesper_side(), vesper_top())
lens().save(os.path.join(T, 'Cesspit', 'PitVesperLens.png'))
vesper_sashimi()
braised_cloak()
print('ok')
