# The stratum's new life, L (PitStratumLifeL.cs): the candling goby of the egg orchard (a pale pink sand goby, orange
# spotted, eyes on top, carrying a glowing jelly egg in its mouth), the halfbeak of the upside-down sea (long, silver
# and blue, its lower jaw a long red-tipped beak), the lattice flounder of the drowned kitchen (a flatfish crusted
# gold and brown in a criss-cross like a pie's lattice, both eyes on one side), and the salt puffer of the salt
# cathedral (round, rose and white, its skin crusted with little cubes of salt).
#   python art_stratumlife50.py <OpenSeas Textures>
import sys, os, math, random, colorsys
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





def hue(h, a=255, s=0.75, v=1.0):
    r, g, b = colorsys.hsv_to_rgb(h % 1.0, s, v)
    return (int(r * 255), int(g * 255), int(b * 255), a)


def nosed(spine, ws, nose=0.14):
    # tubei's widths, with the head end rounded off instead of cut square
    n = len(spine); out = []
    for i in range(n):
        f = i / max(1, n - 1) * (len(ws) - 1); k = min(int(f), len(ws) - 2)
        w = ws[k] + (ws[k + 1] - ws[k]) * (f - k)
        t = i / max(1, n - 1)
        out.append(w * math.sqrt(max(0.0, 1.0 - (1.0 - min(1.0, t / nose)) ** 2)))
    return tube(spine, out)


def side_body(spine, ws):
    top, bot = nosed(spine, ws)
    return top, bot, poly(top, bot)


def top_fish(L, ws, col, cold, fins, rnd, eyes=None, eyecol=(40, 30, 20, 255)):
    """A fish from above, head at the top: a body along the middle with the widths ws, side fins as given."""
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = [(cx, 112 - L / 2 + t * L / 30) for t in range(31)]
    top, bot = nosed(spine, ws, 0.1)
    body = poly(top, bot)
    fl = new(); fd = ImageDraw.Draw(fl)
    for f in fins: fd.polygon(sc(f), fill=cold)
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=col)
    g = new(); ImageDraw.Draw(g).line(sc([(cx, 112 - L / 2), (cx, 112 + L / 2)]), fill=cold, width=int(6 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    if eyes:
        for (x, y, r) in eyes: eye(od, x, y, r, iris=eyecol)
    return out


def glowdot(im, x, y, r, col, blur):
    g = new(); ImageDraw.Draw(g).ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))



def fpoly(base, tip): return list(base) + list(tip)   # a fin: along its base, then back along its edge


def side_fish(spine, ws, col, back, belly, fins, finc, blur=5, nose=0.14):
    """A fish side view, head to the right: fins under the body, the body shaded dark on the back and pale below."""
    im = new()
    top, bot = nosed(spine, ws, nose)
    body = poly(top, bot)
    fl = new(); fd = ImageDraw.Draw(fl)
    for f in fins: fd.polygon(sc(f), fill=finc)
    im.alpha_composite(outlined(fl, 0.9))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=col)
    im.alpha_composite(outlined(b, 1.0))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.line(sc(top), fill=back, width=int(10 * S)); sd.line(sc(bot), fill=belly, width=int(10 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(blur * S)), body))
    return im, top, bot, body


def fin_rays(d, base, tip_pts, col):
    for (a, b) in zip(base, tip_pts):
        d.line(sc([a, b]), fill=col, width=max(1, int(0.5 * S)))




# ---------------- the candling goby
GO, GOL, GOD = (232, 190, 180, 255), (250, 230, 222, 255), (170, 120, 110, 255)


def goby_side():
    rnd = random.Random(5001)
    spine = [(34 + t * 5.4, 116) for t in range(30)]
    ws = [12, 18, 24, 30, 34, 34, 30]
    fins = [[(110, 104), (116, 80), (124, 78), (134, 84), (138, 102)],                                         # the first dorsal, a sail
            fpoly(spline([(52, 108), (74, 104), (98, 104)], 6), [(98, 88), (80, 86), (56, 96)]),                 # the second dorsal
            blob(28, 116, 13, 15),                                                                              # the round tail
            fpoly([(56, 124), (100, 126)], [(98, 138), (74, 140), (58, 134)]),                                  # the anal
            blob(156, 134, 9, 6)]                                                                               # the pelvic sucker, a cup
    im, top, bot, body = side_fish(spine, ws, GO, GOD, GOL, fins, (240, 200, 190, 225), nose=0.3)
    sp = new(); spd = ImageDraw.Draw(sp)
    for k in range(34):                                                    # orange spots
        x, y = rnd.uniform(40, 180), rnd.uniform(100, 130)
        r = rnd.uniform(1.4, 2.8)
        spd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([(240, 130, 60, 230), (220, 100, 50, 220), (250, 170, 90, 220)]))
    im.alpha_composite(clip_to(sp, body))
    d = ImageDraw.Draw(im)
    fin_rays(d, [(114 + k * 5, 102) for k in range(5)], [(117 + k * 4, 82) for k in range(5)], GOD)
    for k in range(4):                                                     # orange bars on the sail
        d.line(sc([(113 + k * 6, 98 - k), (118 + k * 5, 86)]), fill=(240, 140, 70, 200), width=max(1, int(0.8 * S)))
    d.polygon(sc([(168, 120), (148, 112), (148, 132)]), fill=(240, 210, 200, 220), outline=OL)   # the pectoral, a fan
    fin_rays(d, [(166, 120)] * 4, [(150, 114 + k * 5) for k in range(4)], GOD)
    eye(d, 180, 102, 4.6, iris=(40, 30, 30, 255))                          # the eye high on the head
    d.line(sc([(194, 118), (200, 120)]), fill=OL, width=int(1.2 * S))
    # the egg it carries, a ball of jelly with a little curled thing inside, glowing
    glowdot(im, 210, 120, 10, (255, 200, 210, 160), 4)
    eg = new(); egd = ImageDraw.Draw(eg)
    egd.ellipse(sc([(202, 112), (218, 128)]), fill=(255, 220, 226, 170))
    im.alpha_composite(outlined(eg, 0.6))
    d = ImageDraw.Draw(im)
    d.arc(sc([(206, 116), (214, 124)]), 30, 300, fill=(200, 90, 110, 255), width=int(1.4 * S))
    d.ellipse(sc([(205, 114), (209, 118)]), fill=(255, 255, 255, 220))
    return im


def goby_top(rnd):
    L = 140
    fins = [blob(112, 112 + L / 2 + 4, 12, 9),
            [(102, 74), (72, 92), (78, 104), (102, 90)], [(122, 74), (152, 92), (146, 104), (122, 90)]]
    im = top_fish(L, [16, 22, 20, 16, 12, 7], GO, (240, 200, 190, 255), fins, rnd, eyes=[(106, 50, 4.0), (118, 50, 4.0)], eyecol=(40, 30, 30, 255))
    d = ImageDraw.Draw(im)
    for k in range(20):
        x, y = rnd.uniform(102, 122), rnd.uniform(60, 170)
        r = rnd.uniform(1.2, 2.2)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(240, 130, 60, 230))
    glowdot(im, 112, 34, 9, (255, 200, 210, 160), 4)
    d.ellipse(sc([(105, 27), (119, 41)]), fill=(255, 220, 226, 200), outline=OL)
    d.arc(sc([(108, 30), (116, 38)]), 30, 300, fill=(200, 90, 110, 255), width=int(1.2 * S))
    return im


# ---------------- the halfbeak
HB, HBL, HBD = (170, 196, 214, 255), (236, 244, 250, 255), (40, 80, 130, 255)


def halfbeak_side():
    rnd = random.Random(5002)
    spine = [(30 + t * 5.0, 112) for t in range(30)]
    ws = [10, 14, 18, 20, 20, 18, 14]
    fins = [fpoly([(48, 106), (70, 106)], [(66, 90), (52, 92)]),                                              # the dorsal, set far back
            fpoly([(48, 118), (72, 118)], [(68, 132), (52, 130)]),                                             # the anal, under it
            [(36, 110), (8, 84), (4, 88), (22, 112), (2, 146), (8, 150), (36, 116)],                          # the tail, its lower lobe longer
            [(108, 118), (96, 128), (92, 124), (102, 116)]]                                                   # the pelvic
    im, top, bot, body = side_fish(spine, ws, HB, HBD, HBL, fins, (150, 180, 210, 225), nose=0.12)
    st = new(); ImageDraw.Draw(st).polygon(sc([(36, 110), (110, 109), (176, 110), (176, 114), (110, 114), (36, 114)]), fill=(210, 230, 245, 255))
    im.alpha_composite(clip_to(st.filter(ImageFilter.GaussianBlur(0.8 * S)), body))      # the silver stripe
    sh = new(); shd = ImageDraw.Draw(sh)
    for k in range(80):
        x, y = rnd.uniform(40, 170), rnd.uniform(104, 122)
        shd.arc(sc([(x - 2, y - 1.6), (x + 2, y + 1.6)]), 200, 340, fill=(250, 252, 255, 110), width=max(1, int(0.5 * S)))
    im.alpha_composite(clip_to(sh, body))
    d = ImageDraw.Draw(im)
    # the beak: the lower jaw drawn out long and thin, red at the tip, and the short upper jaw over its root
    d.polygon(sc([(170, 113), (222, 114), (224, 116), (170, 118)]), fill=(60, 70, 90, 255), outline=OL)
    d.polygon(sc([(208, 114), (222, 114), (224, 116), (208, 117)]), fill=(230, 60, 50, 255))
    d.polygon(sc([(168, 108), (182, 111), (168, 113)]), fill=(80, 100, 130, 255), outline=OL)
    d.polygon(sc([(150, 114), (132, 104), (134, 120)]), fill=(190, 214, 234, 220), outline=OL)   # the pectoral, high and long
    eye(d, 160, 108, 3.6, iris=(30, 40, 60, 255))
    return im


def halfbeak_top(rnd):
    L = 170
    fins = [[(108, 112 + L / 2 - 4), (92, 112 + L / 2 + 16), (112, 112 + L / 2 + 8), (132, 112 + L / 2 + 18), (116, 112 + L / 2 - 4)],
            [(106, 66), (86, 84), (104, 80)], [(118, 66), (138, 84), (120, 80)]]
    im = top_fish(L, [6, 12, 14, 13, 10, 6], HB, (150, 180, 210, 255), fins, rnd, eyes=[(107, 40, 2.8), (117, 40, 2.8)], eyecol=(30, 40, 60, 255))
    d = ImageDraw.Draw(im)
    d.line(sc([(112, 40), (112, 186)]), fill=HBD, width=int(2.4 * S))        # the dark back
    d.polygon(sc([(110, 30), (114, 30), (113, 2), (111, 2)]), fill=(60, 70, 90, 255), outline=OL)   # the beak
    d.polygon(sc([(110.6, 12), (113.4, 12), (113, 2), (111, 2)]), fill=(230, 60, 50, 255))
    return im


# ---------------- the lattice flounder
FL, FLL, FLD = (196, 150, 84, 255), (236, 196, 120, 255), (120, 80, 40, 255)


def flounder_view(rnd):
    """The flounder from above, head to the right: an oval with a fringe of fin all round, a pie's lattice on it."""
    im = new()
    cx, cy = 112, 112
    body = [(cx + math.cos(t) * 74 * (1 + 0.1 * math.cos(t)), cy + math.sin(t) * 46) for t in [i * 2 * math.pi / 80 for i in range(80)]]
    fringe = [(cx + math.cos(t) * 86 * (1 + 0.08 * math.cos(t)), cy + math.sin(t) * 58) for t in [i * 2 * math.pi / 80 for i in range(80)]]
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc(fringe), fill=(176, 130, 70, 230))
    fd.polygon(sc([(cx - 74, cy), (cx - 100, cy - 22), (cx - 104, cy), (cx - 100, cy + 22)]), fill=(176, 130, 70, 230))   # the tail
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    for i in range(80):                                                    # the fin rays of the fringe
        a = i * 2 * math.pi / 80
        if abs(math.cos(a)) > 0.93 and math.cos(a) > 0: continue
        d.line(sc([body[i], fringe[i]]), fill=FLD, width=max(1, int(0.5 * S)))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=FL)
    im.alpha_composite(outlined(b, 1.0))
    # the lattice: crossed strips of a darker, crustier gold, with shadow
    lat = new(); ld = ImageDraw.Draw(lat)
    for k in range(-6, 7):
        o = k * 24
        for sgn in (1, -1):
            p0 = (cx + o - 60, cy - sgn * 60); p1 = (cx + o + 60, cy + sgn * 60)
            ld.line(sc([p0, p1]), fill=(120, 76, 36, 170), width=int(10 * S))
            ld.line(sc([p0, p1]), fill=FLL, width=int(7.4 * S))
            ld.line(sc([p0, p1]), fill=(250, 220, 150, 255), width=int(1.6 * S))
    im.alpha_composite(clip_to(lat, body))
    sh = new(); ImageDraw.Draw(sh).polygon(sc(body), outline=(90, 56, 26, 255), width=int(8 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(4 * S)), body))
    bake = new(); bd = ImageDraw.Draw(bake)
    for k in range(40):                                                    # browned spots, like a crust out of the oven
        x, y = rnd.uniform(cx - 60, cx + 60), rnd.uniform(cy - 36, cy + 36)
        r = rnd.uniform(2, 5)
        bd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(140, 86, 40, 90))
    im.alpha_composite(clip_to(bake.filter(ImageFilter.GaussianBlur(1.2 * S)), body))
    d = ImageDraw.Draw(im)
    eye(d, cx + 50, cy - 14, 4.2, iris=(40, 30, 20, 255))                  # both eyes on the one side, one over the other
    eye(d, cx + 56, cy - 2, 4.0, iris=(40, 30, 20, 255))
    d.arc(sc([(cx + 62, cy + 4), (cx + 74, cy + 16)]), 270, 30, fill=OL, width=int(1.3 * S))   # the crooked mouth
    d.polygon(sc([(cx + 34, cy + 6), (cx + 18, cy + 18), (cx + 30, cy + 20)]), fill=(210, 168, 100, 230), outline=OL)   # the pectoral
    return im


# ---------------- the salt puffer
SP, SPL, SPD = (232, 190, 196, 255), (252, 240, 242, 255), (170, 120, 130, 255)


def salt_crust(im, body, rnd, cx, cy, rx, ry, n):
    c = new(); cd = ImageDraw.Draw(c)
    for k in range(n):
        a = rnd.uniform(0, 2 * math.pi); r = math.sqrt(rnd.random())
        x, y = cx + math.cos(a) * rx * r, cy + math.sin(a) * ry * r
        s = rnd.uniform(1.6, 3.6); t = rnd.uniform(0, math.pi / 2)
        pts = rot_sq(x, y, s, t)
        cd.polygon(sc(pts), fill=rnd.choice([(255, 255, 255, 235), (246, 236, 240, 230), (240, 214, 220, 230)]), outline=(170, 140, 150, 255))
        cd.line(sc([pts[0], pts[1]]), fill=(255, 255, 255, 255), width=max(1, int(0.5 * S)))
    im.alpha_composite(clip_to(c, body))


def rot_sq(x, y, s, t):
    return [(x + math.cos(t + k * math.pi / 2) * s, y + math.sin(t + k * math.pi / 2) * s) for k in range(4)]


def puffer_side():
    rnd = random.Random(5004)
    cx, cy = 116, 112
    body = blob(cx, cy, 62, 54)
    im = new()
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc([(58, 104), (30, 86), (24, 112), (30, 138), (58, 120)]), fill=(220, 170, 176, 230))   # the tail
    fd.polygon(sc([(84, 64), (74, 44), (96, 50), (104, 62)]), fill=(220, 170, 176, 230))                # the little dorsal
    fd.polygon(sc([(84, 160), (74, 180), (96, 174), (104, 162)]), fill=(220, 170, 176, 230))            # the anal
    im.alpha_composite(outlined(fl, 0.9))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=SP)
    im.alpha_composite(outlined(b, 1.0))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(cx - 70, cy - 70), (cx + 70, cy - 10)]), fill=(200, 140, 150, 140))
    sd.ellipse(sc([(cx - 50, cy + 10), (cx + 50, cy + 60)]), fill=SPL)
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(10 * S)), body))
    salt_crust(im, body, rnd, cx, cy, 58, 50, 110)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(150, 116), (132, 104), (130, 128)]), fill=(240, 200, 206, 220), outline=OL)   # the pectoral, a fan
    eye(d, 156, 92, 7, iris=(40, 30, 40, 255))
    d.ellipse(sc([(150, 82), (162, 88)]), outline=(255, 255, 255, 255), width=int(1 * S))
    # the beak: two white plates of teeth, with grains of salt between
    d.chord(sc([(168, 108), (186, 128)]), 270, 90, fill=(250, 248, 236, 255), outline=OL, width=int(1 * S))
    d.line(sc([(176, 118), (186, 118)]), fill=OL, width=int(1 * S))
    return im


def puffer_top(rnd):
    cx, cy = 112, 116
    body = blob(cx, cy, 54, 60)
    im = new()
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc([(104, 172), (92, 200), (132, 200), (120, 172)]), fill=(220, 170, 176, 230))
    fd.polygon(sc([(64, 104), (44, 92), (46, 120), (64, 120)]), fill=(220, 170, 176, 230))
    fd.polygon(sc([(160, 104), (180, 92), (178, 120), (160, 120)]), fill=(220, 170, 176, 230))
    im.alpha_composite(outlined(fl, 0.9))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=SP)
    im.alpha_composite(outlined(b, 1.0))
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(cx - 30, cy - 40), (cx + 30, cy + 40)]), fill=SPD)
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(12 * S)), body))
    salt_crust(im, body, rnd, cx, cy, 50, 56, 110)
    d = ImageDraw.Draw(im)
    eye(d, cx - 22, cy - 42, 5.4, iris=(40, 30, 40, 255)); eye(d, cx + 22, cy - 42, 5.4, iris=(40, 30, 40, 255))
    d.chord(sc([(cx - 9, cy - 64), (cx + 9, cy - 52)]), 180, 360, fill=(250, 248, 236, 255), outline=OL, width=int(1 * S))
    return im


r = random.Random(5000)
save_all('Fish_Pit_CandlingGoby', goby_side(), goby_top(r))
save_all('Fish_Pit_Halfbeak', halfbeak_side(), halfbeak_top(r))
fv = flounder_view(r)
save_all('Fish_Pit_LatticeFlounder', fv, rot90(fv))
save_all('Fish_Pit_SaltPuffer', puffer_side(), puffer_top(r))
print('ok')
