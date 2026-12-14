# Redraw the barrelfish and the blacksmith (two of the flattest fish in the pit, by the boring ranking).
#   Fish_Pit_Barrelfish   the drowned brewery's stout perch, now a cask that swims: staves with their seams and grain,
#                         two iron hoops with rivets, a bung on its flank, a spiny dorsal, a big mouth, an amber eye
#   Fish_Pit_Blacksmith   the drowned smithy's slate-black damselfish, now with its scales drawn, hot-iron flakes glowing
#                         orange over the back half, a deep forked tail edged with ember, and an eye that glows
#   python art_redraw_barrelfish_blacksmith.py <OpenSeas Textures>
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





# ---- the barrelfish
WD, WDD, WDL, HOOP, HOOPL = (138, 90, 50, 255), (92, 58, 32, 255), (178, 126, 76, 255), (58, 58, 64, 255), (150, 154, 162, 255)


def barrel_side():
    im = new(); d = ImageDraw.Draw(im)
    body = spline([(44, 112), (62, 82), (100, 62), (150, 62), (184, 78), (206, 106), (200, 132), (166, 154), (112, 164), (66, 148), (44, 112)], 10)
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc(spline([(50, 112), (24, 82), (12, 90), (18, 112), (12, 134), (24, 142), (50, 114)], 6)), fill=WDD)   # the tail
    for k in range(5): fd.line(sc([(46, 112), (14 + k * 1.2, 88 + k * 12)]), fill=(70, 44, 24, 255), width=int(0.8 * S))
    dors = [(84, 70), (92, 40), (100, 64), (110, 36), (120, 62), (130, 38), (140, 62), (150, 42), (160, 66), (170, 54), (178, 76)]
    fd.polygon(sc(dors), fill=(110, 70, 40, 255))
    for k in range(1, len(dors) - 1, 2): fd.line(sc([(dors[k][0], dors[k][1]), (dors[k][0] + 2, dors[k][1] + 30)]), fill=OL, width=int(1.0 * S))
    fd.polygon(sc([(110, 160), (100, 184), (122, 178), (134, 160)]), fill=(110, 70, 40, 255))             # anal fin
    im.alpha_composite(outlined(fl, 1.0))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=WD)
    # the staves: seams bowing with the body, and the grain between them
    st = new(); sd = ImageDraw.Draw(st)
    rnd = random.Random(5301)
    for k, x in enumerate(range(58, 206, 13)):
        bow = (x - 125) * 0.18
        seam = spline([(x - bow, 50), (x + bow * 0.4, 112), (x - bow, 174)], 8)
        sd.line(sc(seam), fill=WDD, width=int(1.2 * S))
        for g in range(3):
            gx = x + 3 + g * 3.2
            pts = [(gx - bow + rnd.uniform(-0.6, 0.6), 50 + j * 12) for j in range(11)]
            pts = [(px + math.sin(j * 0.9 + k) * 0.8 + (bow * 1.4 * (1 - abs(py - 112) / 62)), py) for j, (px, py) in enumerate(pts)]
            sd.line(sc(pts), fill=(WDL if g == 1 else (112, 72, 40, 255))[:3] + (150,), width=int(0.5 * S))
    im.alpha_composite(clip_to(st, body))
    g = new(); gd = ImageDraw.Draw(g)                                                                     # dark above, pale below
    gd.rectangle(sc([(0, 40), (224, 84)]), fill=(52, 30, 16, 150))
    gd.rectangle(sc([(0, 138), (224, 180)]), fill=(214, 170, 120, 110))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(8 * S)), body))
    # the hoops
    hp = new(); hd = ImageDraw.Draw(hp)
    for x in (88, 156):
        bow = (x - 125) * 0.18
        band = spline([(x - bow, 48), (x + bow * 0.4, 112), (x - bow, 176)], 8)
        hd.line(sc(band), fill=HOOP, width=int(7 * S))
        hd.line(sc([(px - 2, py) for px, py in band]), fill=HOOPL, width=int(1.2 * S))
        for t in range(6, len(band) - 4, 4):
            px, py = band[t]
            hd.ellipse(sc([(px + 0.6, py - 1.2), (px + 3, py + 1.2)]), fill=(196, 200, 206, 255))
    im.alpha_composite(clip_to(hp, body))
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    od.arc(sc([(150, 78), (196, 152)]), 300, 70, fill=OL, width=int(1.2 * S))                          # the gill cover
    od.ellipse(sc([(114, 112), (128, 126)]), fill=(52, 32, 18, 255), outline=OL, width=int(0.8 * S))      # the bung
    od.ellipse(sc([(117, 115), (125, 123)]), fill=(160, 112, 66, 255))
    od.line(sc([(119, 117), (123, 121)]), fill=(92, 58, 32, 255), width=int(0.6 * S))
    od.polygon(sc(spline([(196, 114), (206, 108), (211, 114), (206, 121), (195, 122)], 5)), fill=(156, 100, 66, 255), outline=OL)  # the big lips
    od.line(sc([(184, 120), (209, 115)]), fill=OL, width=int(1.2 * S))
    od.polygon(sc([(150, 128), (134, 150), (128, 146), (140, 124)]), fill=(120, 78, 44, 255), outline=OL)   # pectoral
    eye(od, 186, 96, 6.5, iris=(196, 130, 30, 255))
    od.ellipse(sc([(184.5, 94.5), (187.5, 97.5)]), fill=OL)
    return out


def barrel_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    body = spline([(cx, 22), (cx + 26, 40), (cx + 36, 100), (cx + 30, 160), (cx, 182), (cx - 30, 160), (cx - 36, 100), (cx - 26, 40), (cx, 22)], 10)
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc(spline([(cx, 172), (cx - 26, 208), (cx, 200), (cx + 26, 208), (cx, 172)], 6)), fill=WDD)
    for s in (-1, 1): fd.polygon(sc(spline([(cx + s * 30, 66), (cx + s * 48, 76), (cx + s * 46, 88), (cx + s * 32, 84)], 5)), fill=(120, 78, 44, 255))
    im.alpha_composite(outlined(fl, 1.0))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=WD)
    st = new(); sd = ImageDraw.Draw(st)
    for x in range(cx - 30, cx + 31, 10):
        bow = (x - cx) * 0.25
        sd.line(sc(spline([(x - bow, 20), (x + bow * 0.4, 100), (x - bow, 184)], 8)), fill=WDD, width=int(1.2 * S))
    sd.line(sc([(cx, 30), (cx, 176)]), fill=(70, 42, 22, 255), width=int(3 * S))                          # the dorsal, from above
    for y in (62, 140):
        sd.line(sc([(cx - 40, y), (cx + 40, y)]), fill=HOOP, width=int(7 * S))
        sd.line(sc([(cx - 40, y - 2), (cx + 40, y - 2)]), fill=HOOPL, width=int(1.2 * S))
    im.alpha_composite(clip_to(st, body))
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 18, 34, 5, iris=(196, 130, 30, 255))
    return out


# ---- the blacksmith
SL, SLD, SLL, EMB = (62, 66, 76, 255), (34, 36, 42, 255), (110, 116, 130, 255), (240, 120, 36, 255)


def embers(im, body, rnd, x0, x1, y0, y1, n):
    e = new(); ed = ImageDraw.Draw(e)
    for k in range(n):
        x, y = rnd.uniform(x0, x1), rnd.uniform(y0, y1)
        r = rnd.uniform(1.0, 2.6)
        ed.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=EMB)
        if r > 1.8: ed.ellipse(sc([(x - r * 0.4, y - r * 0.3), (x + r * 0.4, y + r * 0.3)]), fill=(255, 220, 120, 255))
    for k in range(n // 4):                                                                                # hot cracks
        x, y = rnd.uniform(x0, x1), rnd.uniform(y0, y1)
        pts = [(x, y)]
        for j in range(3): pts.append((pts[-1][0] + rnd.uniform(-5, 5), pts[-1][1] + rnd.uniform(-4, 4)))
        ed.line(sc(pts), fill=(220, 90, 30, 255), width=int(0.8 * S))
    im.alpha_composite(clip_to(glow_of(e, (255, 120, 40), 2.4, 1.4), body))
    im.alpha_composite(clip_to(e, body))


def smith_side():
    im = new(); d = ImageDraw.Draw(im)
    body = spline([(40, 112), (62, 84), (100, 66), (150, 64), (184, 80), (206, 106), (198, 128), (170, 146), (120, 158), (70, 148), (40, 112)], 10)
    fl = new(); fd = ImageDraw.Draw(fl)
    tail = [(56, 96), (10, 54), (22, 62), (32, 112), (22, 162), (10, 170), (56, 128)]
    fd.polygon(sc(tail), fill=SLD)
    fd.polygon(sc(spline([(80, 78), (90, 50), (104, 56), (116, 44), (128, 54), (140, 44), (152, 56), (164, 52), (172, 70)], 6) + [(96, 70)]), fill=SLD)   # the spiny dorsal
    fd.polygon(sc(spline([(84, 76), (66, 52), (46, 70), (52, 92)], 6)), fill=SLD)                          # its soft rear lobe
    fd.polygon(sc(spline([(84, 148), (64, 170), (48, 156), (60, 134)], 6)), fill=SLD)                     # the anal lobe
    im.alpha_composite(outlined(fl, 1.0))
    ed = new(); edd = ImageDraw.Draw(ed)                                                                   # the ember edge of the tail
    edd.line(sc([(10, 54), (22, 62), (32, 112), (22, 162), (10, 170)]), fill=EMB, width=int(1.6 * S))
    im.alpha_composite(glow_of(ed, (255, 130, 50), 1.6, 1.2)); im.alpha_composite(ed)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=SL)
    sc_ = new(); sd = ImageDraw.Draw(sc_)                                                                 # the scales
    for row, y in enumerate(range(66, 160, 7)):
        for x in range(46 + (row % 2) * 4, 184, 8):
            sd.arc(sc([(x - 4, y - 4), (x + 4, y + 4)]), 270, 90, fill=SLL[:3] + (150,), width=int(0.7 * S))
    im.alpha_composite(clip_to(sc_, body))
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc(spline([(140, 60), (210, 100), (190, 150), (150, 160)], 6)), fill=(24, 26, 30, 200))     # the sooty head
    gd.rectangle(sc([(0, 136), (224, 170)]), fill=(140, 146, 156, 90))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(8 * S)), body))
    embers(im, body, random.Random(5302), 50, 120, 70, 150, 34)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.arc(sc([(150, 80), (192, 146)]), 300, 70, fill=OL, width=int(1.1 * S))
    od.polygon(sc([(144, 120), (126, 140), (122, 134), (136, 116)]), fill=SLD, outline=OL)
    od.line(sc([(198, 118), (208, 114)]), fill=OL, width=int(1.1 * S))
    gl = new(); gld = ImageDraw.Draw(gl)
    gld.ellipse(sc([(178, 88), (198, 108)]), fill=(255, 140, 50, 170))
    out.alpha_composite(gl.filter(ImageFilter.GaussianBlur(2.5 * S)))
    od = ImageDraw.Draw(out)
    eye(od, 188, 98, 6.5, iris=(240, 130, 40, 255))
    od.ellipse(sc([(186.5, 96.5), (189.5, 99.5)]), fill=OL)
    return out


def smith_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    body = spline([(cx, 24), (cx + 20, 40), (cx + 26, 96), (cx + 18, 150), (cx, 168), (cx - 18, 150), (cx - 26, 96), (cx - 20, 40), (cx, 24)], 10)
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc([(cx, 160), (cx - 30, 210), (cx - 20, 212), (cx, 182), (cx + 20, 212), (cx + 30, 210)]), fill=SLD)
    for s in (-1, 1): fd.polygon(sc([(cx + s * 22, 62), (cx + s * 46, 78), (cx + s * 40, 90), (cx + s * 24, 80)]), fill=SLD)
    im.alpha_composite(outlined(fl, 1.0))
    ed = new(); edd = ImageDraw.Draw(ed)
    edd.line(sc([(cx - 30, 210), (cx - 20, 212), (cx, 182), (cx + 20, 212), (cx + 30, 210)]), fill=EMB, width=int(1.6 * S))
    im.alpha_composite(glow_of(ed, (255, 130, 50), 1.6, 1.2)); im.alpha_composite(ed)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=SL)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc([(cx, 30), (cx, 164)]), fill=SLD, width=int(8 * S))
    gd.ellipse(sc([(cx - 22, 20), (cx + 22, 60)]), fill=(24, 26, 30, 200))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(4 * S)), body))
    embers(im, body, random.Random(5303), cx - 22, cx + 22, 96, 160, 26)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    gl = new(); gld = ImageDraw.Draw(gl)
    for s in (-1, 1): gld.ellipse(sc([(cx + s * 12 - 8, 32), (cx + s * 12 + 8, 48)]), fill=(255, 140, 50, 170))
    out.alpha_composite(gl.filter(ImageFilter.GaussianBlur(2.5 * S)))
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 12, 40, 5, iris=(240, 130, 40, 255))
    return out


save_all('Fish_Pit_Barrelfish', barrel_side(), barrel_top())
# (redrawn in art_redraw594.py) save_all('Fish_Pit_Blacksmith', smith_side(), smith_top())
print('ok')
