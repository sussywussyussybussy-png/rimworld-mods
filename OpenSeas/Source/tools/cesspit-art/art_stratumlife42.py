# Stratum life XLII (PitStratumLifeXLII.cs): a fifth creature by day for the sunken city, the whale fall, the brinicle
# field and the twilight shelf.
#   Fish_Pit_MudlarkCrab       a little cobble-grey crab, short-legged and square, one claw held up with a coin in it
#   Fish_Pit_CarrionAmphipod   a swarm: a loose cloud of pale curled amphipods, each a little segmented crescent
#   Fish_Pit_SalmonShark       a stout porbeagle-shaped shark, dark slate above and white blotched below, a conical
#                              snout, a black eye, a crescent tail with keels at the root, warm pink at the gills
#   Fish_Pit_Spookfish         a little dark fish with two pairs of eyes, a tube pair looking up and a mirror pair
#                              looking down that glints blue-silver
#   python art_stratumlife42.py <OpenSeas Textures>
#   python art_stratumlife41.py <OpenSeas Textures>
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




# ---- the mudlark crab
MG, MGD, MGL = (140, 138, 132, 255), (96, 94, 90, 255), (186, 184, 176, 255)


def mud_top():
    rnd = random.Random(4201)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 120
    for s in (-1, 1):
        for k in range(4):                                                                                    # short legs
            a = math.radians(-30 + k * 26)
            x0, y0 = cx + s * 30, cy - 6 + k * 10
            x1, y1 = x0 + s * math.cos(a) * 22, y0 + math.sin(a) * 16
            x2, y2 = x1 + s * math.cos(a + 0.9) * 18, y1 + math.sin(a + 0.9) * 16 + 4
            for w, c in ((6.0, OL), (4.0, MG)): d.line(sc([(x0, y0), (x1, y1), (x2, y2)]), fill=c, width=int(w * S), joint='curve')
    # the claws: the left down, the right held up with a coin
    for w, c in ((7.0, OL), (5.0, MG)): d.line(sc([(cx - 18, cy - 26), (cx - 34, cy - 46)]), fill=c, width=int(w * S))
    d.ellipse(sc([(cx - 46, cy - 60), (cx - 26, cy - 42)]), fill=MG, outline=OL)
    for w, c in ((7.0, OL), (5.0, MG)): d.line(sc([(cx + 18, cy - 26), (cx + 30, cy - 60)]), fill=c, width=int(w * S))
    d.ellipse(sc([(cx + 20, cy - 78), (cx + 42, cy - 56)]), fill=MG, outline=OL)
    shell = spline([(cx - 34, cy - 30), (cx, cy - 38), (cx + 34, cy - 30), (cx + 38, cy + 6), (cx + 26, cy + 30), (cx, cy + 34), (cx - 26, cy + 30), (cx - 38, cy + 6), (cx - 34, cy - 30)], 10)
    d.polygon(sc(shell), fill=MG)
    mottle(im, shell, rnd, 30, [MGD[:3] + (200,), MGL[:3] + (200,), (120, 112, 100, 180)], 2.5, 5.5, blur=0.6)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for k in range(4):                                                                                        # the cobble plates
        od.arc(sc([(cx - 30 + k * 4, cy - 26 + k * 10), (cx + 30 - k * 4, cy + 10 + k * 8)]), 200, 340, fill=MGD, width=int(0.9 * S))
    od.ellipse(sc([(cx + 22, cy - 92), (cx + 44, cy - 70)]), fill=(214, 176, 70, 255), outline=OL)            # the coin
    od.ellipse(sc([(cx + 26, cy - 88), (cx + 40, cy - 74)]), outline=(170, 130, 40, 255), width=int(1.0 * S))
    od.line(sc([(cx + 28, cy - 86), (cx + 32, cy - 82)]), fill=(255, 240, 170, 255), width=int(1.0 * S))
    for s in (-1, 1):
        od.line(sc([(cx + s * 8, cy - 36), (cx + s * 10, cy - 46)]), fill=OL, width=int(2 * S))
        od.ellipse(sc([(cx + s * 10 - 3.4, cy - 50), (cx + s * 10 + 3.4, cy - 43)]), fill=OL)
        od.ellipse(sc([(cx + s * 10 - 1.4, cy - 49), (cx + s * 10 + 0.4, cy - 47)]), fill=(255, 255, 255, 255))
    return out


# ---- the carrion amphipod swarm
AP, APD = (236, 226, 206, 255), (176, 160, 136, 255)


def amphipod(d, x, y, a, L):
    pts = [(x + math.cos(a + t * 2.0) * L, y + math.sin(a + t * 2.0) * L) for t in [i / 7 for i in range(8)]]
    for w, c in ((L * 0.62 + 1.4, OL), (L * 0.62, AP)):
        d.line(sc(pts), fill=c, width=max(1, int(w * S)), joint='curve')
    for i in range(1, 7, 2):
        d.point(sc([pts[i]])[0], fill=APD)
    d.ellipse(sc([(pts[-1][0] - 0.8, pts[-1][1] - 0.8), (pts[-1][0] + 0.8, pts[-1][1] + 0.8)]), fill=OL)


def swarm_top():
    rnd = random.Random(4202)
    im = new()
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(30, 50), (194, 176)]), fill=(210, 200, 180, 90))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(10 * S)))
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(150):
        a = rnd.uniform(0, 2 * math.pi); rr = rnd.uniform(0, 1) ** 0.6
        x, y = 112 + math.cos(a) * rr * 80, 113 + math.sin(a) * rr * 58
        amphipod(d, x, y, rnd.uniform(0, 6.28), rnd.uniform(3.5, 6.5))
    im.alpha_composite(lay)
    return im


# ---- the salmon shark
SS, SSD, SW, SB = (70, 82, 98, 255), (44, 52, 64, 255), (236, 234, 228, 255), (60, 62, 70, 255)


def shark_side():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(212, 116), (180, 112), (140, 112), (100, 114), (62, 116), (40, 116)], 10)
    n = len(spine)
    ws = [6 + 62 * min(1.0, (i / (n - 1)) / 0.3) ** 0.5 * (1 - i / (n - 1)) ** 0.7 for i in range(n)]
    bot, top = tube(spine, ws)
    body = poly(top, bot)
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc([(44, 116), (14, 72), (24, 70), (52, 108)]), fill=SSD)                                     # the crescent tail
    fd.polygon(sc([(44, 116), (16, 156), (26, 156), (52, 122)]), fill=SSD)
    fd.polygon(sc([(134, 86), (120, 52), (110, 54), (106, 90)]), fill=SS)                                     # the first dorsal
    fd.polygon(sc([(66, 104), (60, 94), (56, 96), (56, 106)]), fill=SS)
    fd.polygon(sc([(68, 126), (62, 136), (56, 134), (56, 124)]), fill=SS)
    im.alpha_composite(outlined(fl, 1.0))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=SW)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc(top + [(x, y + 4) for x, y in spine[::-1]]), fill=SS)
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(2.4 * S)), body))
    mottle(im, [(x, y + 10) for x, y in spine[8:n - 8]] + [(x, y) for x, y in bot[8:n - 8][::-1]], random.Random(4203), 22, [SB[:3] + (170,)], 2.0, 4.5, blur=0.8)
    k = new(); kd = ImageDraw.Draw(k)                                                                        # warm at the gills
    for x in (170, 164, 158, 152, 146):
        kd.line(sc([(x, 102), (x - 3, 126)]), fill=(214, 120, 120, 200), width=int(1.4 * S))
    im.alpha_composite(clip_to(k.filter(ImageFilter.GaussianBlur(0.6 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for x in (170, 164, 158, 152, 146): od.line(sc([(x, 102), (x - 3, 126)]), fill=OL, width=int(0.8 * S))
    od.polygon(sc([(140, 128), (112, 160), (104, 156), (124, 124)]), fill=SS, outline=OL)                    # the pectoral
    od.polygon(sc([(56, 110), (46, 112), (56, 118)]), fill=SSD, outline=OL)                                  # the keel
    od.line(sc([(196, 126), (210, 122)]), fill=OL, width=int(1.2 * S))
    od.ellipse(sc([(186, 104), (196, 114)]), fill=OL)
    od.ellipse(sc([(188, 105), (191, 108)]), fill=(200, 210, 220, 255))
    return out


def shark_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc([(cx, 186), (cx - 34, 214), (cx - 26, 218), (cx, 200), (cx + 26, 218), (cx + 34, 214)]), fill=SSD)
    for s in (-1, 1): d.polygon(sc([(cx + s * 22, 80), (cx + s * 62, 120), (cx + s * 56, 126), (cx + s * 18, 104)]), fill=SS)
    body = spline([(cx, 14), (cx + 18, 34), (cx + 28, 80), (cx + 20, 140), (cx + 6, 188), (cx - 6, 188), (cx - 20, 140), (cx - 28, 80), (cx - 18, 34), (cx, 14)], 10)
    d.polygon(sc(body), fill=SS)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc([(cx, 30), (cx, 180)]), fill=SSD, width=int(14 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(4 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.polygon(sc([(cx - 3, 70), (cx, 60), (cx + 3, 70), (cx + 2, 92), (cx - 2, 92)]), fill=SSD, outline=OL)
    for s in (-1, 1): od.ellipse(sc([(cx + s * 14 - 3, 40), (cx + s * 14 + 3, 46)]), fill=OL)
    return out


# ---- the spookfish
SPK, SPKD, MIRR = (70, 50, 46, 255), (40, 28, 26, 255), (170, 200, 230, 255)


def spook_side():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(190, 110), (160, 110), (120, 112), (80, 114), (48, 114)], 10)
    n = len(spine)
    ws = [10 + 44 * min(1.0, (i / (n - 1)) / 0.25) ** 0.5 * (1 - i / (n - 1)) ** 0.6 for i in range(n)]
    bot, top = tube(spine, ws)
    body = poly(top, bot)
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc(spline([(50, 114), (24, 94), (20, 114), (24, 134), (50, 116)], 6)), fill=(110, 80, 70, 220))
    fd.polygon(sc(spline([(110, 92), (96, 76), (80, 84), (78, 98)], 6)), fill=(110, 80, 70, 220))
    fd.polygon(sc(spline([(104, 132), (92, 146), (78, 140), (76, 128)], 6)), fill=(110, 80, 70, 220))
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=SPK)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc(top + [(x, y) for x, y in spine[::-1]]), fill=SPKD)
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), body))
    mottle(im, body, random.Random(4204), 30, [(150, 160, 170, 120)], 1.0, 2.0, blur=0.4)                 # silvery flecks
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    # the tube eyes, looking up
    od.rounded_rectangle(sc([(162, 74), (178, 104)]), radius=6 * S, fill=(60, 44, 40, 255), outline=OL, width=int(1 * S))
    od.ellipse(sc([(163, 70), (177, 82)]), fill=(30, 40, 40, 255), outline=OL)
    od.ellipse(sc([(166, 72), (172, 77)]), fill=(120, 200, 180, 255))
    # the mirror eye, looking down, glinting
    gl = new(); gld = ImageDraw.Draw(gl)
    gld.ellipse(sc([(156, 118), (182, 138)]), fill=(160, 200, 255, 140))
    out.alpha_composite(gl.filter(ImageFilter.GaussianBlur(3 * S)))
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(162, 120), (178, 134)]), fill=MIRR, outline=OL)
    od.arc(sc([(164, 122), (176, 132)]), 30, 150, fill=(240, 250, 255, 255), width=int(1.2 * S))
    od.line(sc([(188, 116), (194, 114)]), fill=OL, width=int(1.0 * S))
    return out


def spook_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 168), (cx - 22, 200), (cx, 192), (cx + 22, 200), (cx, 168)], 6)), fill=(110, 80, 70, 220))
    body = spline([(cx, 24), (cx + 16, 44), (cx + 18, 90), (cx + 10, 150), (cx, 172), (cx - 10, 150), (cx - 18, 90), (cx - 16, 44), (cx, 24)], 10)
    d.polygon(sc(body), fill=SPK)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc([(cx, 40), (cx, 166)]), fill=SPKD, width=int(10 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        od.ellipse(sc([(cx + s * 9 - 6, 40), (cx + s * 9 + 6, 52)]), fill=(30, 40, 40, 255), outline=OL)
        od.ellipse(sc([(cx + s * 9 - 2.5, 43), (cx + s * 9 + 2.5, 48)]), fill=(120, 200, 180, 255))
    return out


save_all('Fish_Pit_MudlarkCrab', mud_top().rotate(-90, resample=Image.BICUBIC), mud_top())
sw = swarm_top()
save_all('Fish_Pit_CarrionAmphipod', sw.rotate(-90, resample=Image.BICUBIC), sw)
save_all('Fish_Pit_SalmonShark', shark_side(), shark_top())
# (redrawn in art_redraw594.py) save_all('Fish_Pit_Spookfish', spook_side(), spook_top())
print('ok')
