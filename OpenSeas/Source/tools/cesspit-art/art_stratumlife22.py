# The stratum's new life, XXII (13 Dec): four new creatures of the cesspit, all by night.
#   Fish_Pit_VentShrimp      a vent shrimp of the brine vents: a pale pink-white shrimp with no stalked eyes, its
#                            carapace swollen round its gills, and on its back a wide pale-orange patch that sees heat;
#                            side on, and from above
#   Fish_Pit_BigfinSquid     a bigfin squid of the pressing dark: a small red mantle with two great round fins like ears
#                            at its end, and arms that go out straight and then bend down at the elbow, trailing far
#                            below in threads; side on, and from above
#   Fish_Pit_GiantAmphipod   a supergiant amphipod of the unbottom: a scavenging sandhopper as long as a forearm, pale
#                            and pink, curled, its plates like a pill-woodlouse's, a fringe of legs; side on, from above
#   Fish_Pit_SuckerOctopus   a glowing sucker octopus of the kraken's garden: a little red-violet jelly of an octopus
#                            with two ear-fins and a web between its arms, where every sucker is a blue-green light;
#                            side on, and from above
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife22.py "<mod>/Textures/OpenSeas"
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




VS, VSD, VSL, VPATCH = (226, 196, 190, 255), (180, 140, 136, 255), (246, 228, 222, 255), (236, 158, 96, 255)


def vshrimp_side():
    rnd = random.Random(4571)
    im = new(); d = ImageDraw.Draw(im)
    # the abdomen, tail first, curving down a little to the fan
    spine = [(36, 140), (52, 128), (72, 120), (94, 116), (116, 114)]
    for k in range(5):                                                                            # the swimmerets
        x = 58 + k * 13
        feeler(d, [(x, 126), (x - 3, 140), (x - 6, 146)], VSD, 1.4)
    d.polygon(sc([(38, 140), (16, 150), (22, 160), (30, 152), (40, 162), (46, 146)]), fill=VSD)      # the tail fan
    seg_body(d, spine, [10, 16, 22, 28, 32], [VS, VSL])
    # the carapace: swollen at the gills, the head blunt, no eyes on stalks
    cara = spline([(110, 96), (140, 84), (170, 84), (192, 94), (200, 108), (194, 124), (170, 134), (140, 136), (112, 130)], 10)
    for k in range(4):                                                                            # the walking legs
        x = 132 + k * 14
        feeler(d, [(x, 130), (x + 2, 148), (x - 2, 162)], VSD, 1.6)
    d.polygon(sc(cara), fill=VS)
    shade(im, mask_of(blob(150, 128, 40, 10)), (160, 110, 110, 255), 6)
    d = ImageDraw.Draw(im)
    # the eye on its back: a wide pale-orange patch over the carapace
    d.polygon(sc(spline([(126, 92), (150, 84), (176, 86), (184, 96), (160, 98), (134, 100)], 8)), fill=VPATCH)
    d.line(sc(spline([(134, 92), (158, 88), (176, 91)], 6)), fill=(252, 210, 160, 255), width=int(1.2 * S))
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    feeler(od, [(198, 108), (214, 100), (222, 88)], VSL, 1.0)
    feeler(od, [(198, 114), (218, 116), (222, 130)], VSL, 1.0)
    res = Image.new('RGBA', out.size, (0, 0, 0, 0))
    gl = new(); ImageDraw.Draw(gl).polygon(sc(spline([(126, 92), (150, 84), (176, 86), (184, 96), (160, 98), (134, 100)], 8)), fill=(255, 170, 90, 150))
    res.alpha_composite(gl.filter(ImageFilter.GaussianBlur(4 * S))); res.alpha_composite(out)
    return res


def vshrimp_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for s in (-1, 1):
        for k in range(4):
            y = 96 + k * 14
            feeler(d, [(cx + s * 22, y), (cx + s * 40, y + 6), (cx + s * 48, y + 16)], VSD, 1.6)
    spine = [(cx, 210), (cx, 196), (cx, 180), (cx, 162), (cx, 144)]
    d.polygon(sc([(cx, 204), (cx - 20, 222), (cx, 214), (cx + 20, 222)]), fill=VSD)
    seg_body(d, spine, [10, 18, 24, 30, 34], [VS, VSL])
    cara = blob(cx, 106, 30, 48)
    d.polygon(sc(cara), fill=VS)
    # the patch, two-lobed, over the front of the carapace
    for s in (-1, 1): d.polygon(sc(blob(cx + s * 11, 86, 12, 22)), fill=VPATCH)
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): feeler(od, [(cx + s * 6, 60), (cx + s * 16, 36), (cx + s * 26, 14)], VSL, 1.0)
    return out


SQ, SQD, SQL = (190, 84, 70, 220), (140, 54, 48, 230), (226, 140, 120, 230)


def bigfin_side():
    rnd = random.Random(4572)
    im = new(); d = ImageDraw.Draw(im)
    # the mantle, tail to the left, and its two great round fins, like ears
    d.polygon(sc(spline([(30, 68), (22, 44), (34, 30), (58, 36), (70, 60)], 8)), fill=SQD)        # the fin above
    d.polygon(sc(spline([(30, 74), (24, 96), (38, 110), (60, 104), (70, 80)], 8)), fill=SQ)         # the fin below, nearer
    mantle = spline([(30, 70), (60, 62), (100, 62), (122, 68), (100, 78), (60, 78), (30, 72)], 8)
    d.polygon(sc(mantle), fill=SQ)
    d.polygon(sc(blob(132, 70, 12, 10)), fill=SQ)                                                   # the head
    shade(im, mask_of(blob(70, 64, 40, 6)), (255, 200, 180, 255), 4)
    d = ImageDraw.Draw(im)
    # the arms: straight out, then bent down at the elbow, trailing in threads to the bottom of the frame
    for k in range(10):
        y0 = 64 + k * 1.6
        ex = 166 + k * 4 + rnd.uniform(-2, 2)
        ey = 64 + k * 1.8
        tail = [(140, y0), (ex, ey), (ex + rnd.uniform(-3, 3), ey + 40), (ex + rnd.uniform(-6, 6), ey + 100), (ex + rnd.uniform(-10, 10), 220)]
        d.line(sc(tail[:2]), fill=SQD, width=int(2.4 * S))
        d.line(sc(spline(tail[1:], 8)), fill=SQL, width=int(1.0 * S), joint='curve')
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    eye(od, 134, 68, 3.6, iris=(30, 20, 20, 255))
    return out


def bigfin_top():
    rnd = random.Random(4573)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    # head up: the arms go up, out at the elbow, and on up in threads; the fins at the bottom
    for s in (-1, 1): d.polygon(sc(blob(cx + s * 22, 200, 22, 18)), fill=SQD)
    d.polygon(sc(spline([(cx, 210), (cx + 12, 180), (cx + 12, 140), (cx + 8, 118), (cx - 8, 118), (cx - 12, 140), (cx - 12, 180)], 8)), fill=SQ)
    d.polygon(sc(blob(cx, 108, 12, 12)), fill=SQ)
    for k in range(10):
        s = -1 if k % 2 == 0 else 1
        ex = cx + s * (12 + (k // 2) * 9)
        ey = 74 - (k // 2) * 2
        d.line(sc([(cx + s * 4, 98), (ex, ey)]), fill=SQD, width=int(2.4 * S))
        d.line(sc(spline([(ex, ey), (ex + rnd.uniform(-3, 3), 40), (ex + rnd.uniform(-5, 5), 4)], 8)), fill=SQL, width=int(1.0 * S))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 9, 106, 3.0, iris=(30, 20, 20, 255))
    return out


AM, AMD, AML = (236, 214, 206, 255), (196, 162, 156, 255), (252, 238, 230, 255)


def amph_side():
    im = new(); d = ImageDraw.Draw(im)
    # curled like a C, back up: tail first, from low at the left, over the top, to the head at the right
    spine = spline([(34, 150), (44, 118), (70, 92), (104, 80), (140, 82), (170, 96), (188, 118)], 4)
    for k in range(12):                                                                           # the legs, a fringe under it
        i = 2 + k * (len(spine) - 4) // 12
        x, y = spine[i]
        feeler(d, [(x, y + 18), (x + 2, y + 36), (x + 8, y + 46)], AMD, 1.6)
    d.polygon(sc([(36, 150), (22, 160), (30, 166), (40, 162), (46, 168), (48, 152)]), fill=AMD)     # the uropods
    ws = [16] + [24 + 22 * math.sin(math.pi * i / (len(spine) - 1)) for i in range(1, len(spine) - 1)] + [30]
    top, bot = seg_body(d, spine, ws, [AM, AML])
    # the side plates, the coxae, down over the legs at the front
    for k in range(5):
        i = len(spine) - 2 - k * 2
        if i < 1: break
        x, y = bot[i]
        d.polygon(sc(blob(x, y + 4, 7, 9)), fill=AMD, outline=OL)
    d.polygon(sc(blob(190, 120, 14, 16)), fill=AM, outline=OL)                                     # the head
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(192, 108), (200, 118)]), fill=(30, 20, 20, 255))                              # a dark kidney of an eye
    feeler(od, [(200, 112), (214, 96), (220, 80)], AML, 1.2)
    feeler(od, [(202, 120), (218, 120), (222, 138)], AML, 1.0)
    return out


def amph_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for s in (-1, 1):
        for k in range(7):
            y = 70 + k * 18
            feeler(d, [(cx + s * 18, y), (cx + s * 34, y + 6), (cx + s * 40, y + 16)], AMD, 1.6)
    spine = [(cx, 214), (cx, 196), (cx, 176), (cx, 154), (cx, 132), (cx, 110), (cx, 88), (cx, 66), (cx, 46)]
    seg_body(d, spine, [10, 18, 24, 30, 34, 36, 36, 34, 30], [AM, AML])
    d.polygon(sc(blob(cx, 36, 16, 14)), fill=AM)
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        od.ellipse(sc([(cx + s * 9 - 3, 30), (cx + s * 9 + 3, 38)]), fill=(30, 20, 20, 255))
        feeler(od, [(cx + s * 6, 24), (cx + s * 16, 10), (cx + s * 24, 2)], AML, 1.2)
    return out


OC, OCD, OCL, LIT = (150, 60, 96, 220), (104, 36, 70, 230), (196, 110, 150, 230), (120, 255, 220, 255)


def sucker_side():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    # the bell of the body, the ear-fins, and the web between the arms hanging below like a skirt
    for s in (-1, 1): d.polygon(sc(blob(cx + s * 30, 52, 12, 7)), fill=OCD)
    d.polygon(sc(blob(cx, 60, 30, 30)), fill=OC)
    arms = []
    for k in range(5):
        x1 = cx - 56 + k * 28
        arm = spline([(cx - 20 + k * 10, 80), ((cx - 20 + k * 10 + x1) / 2, 130), (x1 + (k - 2) * 4, 196)], 10)
        arms.append(arm)
    web = [arms[0][0]] + arms[0][:7] + [(cx, 160)] + arms[-1][:7][::-1]
    d.polygon(sc(web), fill=(140, 54, 90, 170))
    for a in arms: d.line(sc(a), fill=OCL, width=int(5 * S), joint='curve')
    shade(im, mask_of(blob(cx - 10, 50, 18, 14)), (240, 190, 220, 255), 6)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    gl = new(); gd = ImageDraw.Draw(gl)
    for a in arms:
        for i in range(3, len(a), 2):
            x, y = a[i]
            gd.ellipse(sc([(x - 5, y - 5), (x + 5, y + 5)]), fill=(80, 255, 200, 150))
            od.ellipse(sc([(x - 1.8, y - 1.8), (x + 1.8, y + 1.8)]), fill=LIT, outline=(20, 60, 50, 255))
    for s in (-1, 1): eye(od, cx + s * 14, 72, 3.2, iris=(30, 10, 20, 255))
    res = Image.new('RGBA', out.size, (0, 0, 0, 0))
    res.alpha_composite(gl.filter(ImageFilter.GaussianBlur(3 * S))); res.alpha_composite(out)
    return res


def sucker_top():
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    arms = []
    for k in range(8):
        a = k * math.pi / 4 + math.pi / 8
        arms.append(spline([(cx + math.cos(a) * 20, cy + math.sin(a) * 20), (cx + math.cos(a + 0.15) * 60, cy + math.sin(a + 0.15) * 60), (cx + math.cos(a + 0.05) * 100, cy + math.sin(a + 0.05) * 100)], 10))
    web = []
    for k in range(8):
        a = k * math.pi / 4 + math.pi / 8
        web.append((cx + math.cos(a) * 70, cy + math.sin(a) * 70))
        web.append((cx + math.cos(a + math.pi / 8) * 50, cy + math.sin(a + math.pi / 8) * 50))
    d.polygon(sc(web), fill=(140, 54, 90, 170))
    for a in arms: d.line(sc(a), fill=OCL, width=int(5 * S), joint='curve')
    d.polygon(sc(blob(cx, cy, 26, 26)), fill=OC)
    for s in (-1, 1): d.polygon(sc(blob(cx + s * 30, cy + 6, 10, 6)), fill=OCD)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    gl = new(); gd = ImageDraw.Draw(gl)
    for a in arms:
        for i in range(4, len(a), 2):
            x, y = a[i]
            gd.ellipse(sc([(x - 5, y - 5), (x + 5, y + 5)]), fill=(80, 255, 200, 150))
            od.ellipse(sc([(x - 1.8, y - 1.8), (x + 1.8, y + 1.8)]), fill=LIT, outline=(20, 60, 50, 255))
    for s in (-1, 1): eye(od, cx + s * 10, cy - 12, 3.0, iris=(30, 10, 20, 255))
    res = Image.new('RGBA', out.size, (0, 0, 0, 0))
    res.alpha_composite(gl.filter(ImageFilter.GaussianBlur(3 * S))); res.alpha_composite(out)
    return res


save_all('Fish_Pit_VentShrimp', vshrimp_side(), vshrimp_top())
save_all('Fish_Pit_BigfinSquid', bigfin_side(), bigfin_top())
save_all('Fish_Pit_GiantAmphipod', amph_side(), amph_top())
save_all('Fish_Pit_SuckerOctopus', sucker_side(), sucker_top())
print('ok')
