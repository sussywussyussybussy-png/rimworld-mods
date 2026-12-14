# Redraw 597 (14 Dec): four more of the plainest pictures in the roster, two of them land animals made into sea beasts.
#   CataractJelly  the open eye's cataract slime mould: was a flat disc with dots. Now the slime mould as it is: one
#                  great milky cell spread out as a fan of branching veins, thick near the heart and fining out to a
#                  ragged front of little fans, a cloud of white film between them; from the side, a low glistening
#                  sheet with the veins standing up and pseudopods reaching forward.
#   BandageJelly   the cottage hospital's bandage webspinner: was a thin brown stick. Now a webspinner-fish: a slender
#                  pale body, the swollen silk-filled front feet held up, a small head with feelers; the hind end runs
#                  back into a fanned tail fin, a row of feathery gill frills along the abdomen, and from its front feet
#                  a ribbon of white silk winds off in a neat spiral like a dressing.
#   Bookworm       the drowned library's bookworm: was a plain cream worm. Now a bristle worm: a long pale segmented
#                  ribbon with a paddle of parapodia down each side, bristling, a frill of gills at the head like the
#                  edges of pages, and lines of ink words showing through every segment.
#   BasketShrimp   the sponge cathedral's basket shrimp: was a white tube. Now Venus's flower basket: a curved glassy
#                  horn of lattice, a grid of fine glass struts with spiral ridges, the sieve-plate lid on top and the
#                  tuft of glass fibres it stands on at the bottom, and inside it, seen through the lattice, the pair
#                  of little pink shrimp.
#   python art_redraw597.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw596.py')).read()
src = src.replace("os.path.join(here, 'art_redraw573.py')", repr(os.path.join(here, 'art_redraw573.py')))
exec(src[src.index("import sys"):src.index("# ---------------- the box jelly")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


# ---------------- the cataract slime mould
MILK, MILKD, VEIN, VEINL = (236, 232, 206, 255), (176, 170, 130, 255), (232, 214, 130, 255), (252, 244, 200, 255)


def mould_net(d, film, x, y, ang, L, w, depth, rnd, tips):
    ex, ey = x + math.cos(ang) * L, y + math.sin(ang) * L
    mx, my = (x + ex) / 2 + rnd.uniform(-L * 0.15, L * 0.15), (y + ey) / 2 + rnd.uniform(-L * 0.15, L * 0.15)
    pts = spline([(x, y), (mx, my), (ex, ey)], 6)
    film.line(sc(pts), fill=(240, 236, 214, 120), width=lw(w * 4.5), joint='curve')
    d.line(sc(pts), fill=MILKD, width=lw(w + 1.2), joint='curve')
    d.line(sc(pts), fill=VEIN, width=lw(w), joint='curve')
    if w > 2.2: d.line(sc(pts), fill=VEINL, width=lw(w * 0.35), joint='curve')
    if depth == 0:
        # the front: a little ragged fan
        for k in range(5):
            a = ang - 0.7 + k * 0.35
            fx, fy = ex + math.cos(a) * L * 0.5, ey + math.sin(a) * L * 0.5
            film.ellipse(sc([(fx - 3, fy - 3), (fx + 3, fy + 3)]), fill=(242, 238, 216, 150))
            d.line(sc([(ex, ey), (fx, fy)]), fill=VEIN, width=lw(0.8))
        tips.append((ex, ey))
        return
    n = 2 if rnd.random() < 0.75 else 3
    for k in range(n):
        a = ang + (k - (n - 1) / 2.0) * rnd.uniform(0.38, 0.6)
        mould_net(d, film, ex, ey, a, L * rnd.uniform(0.66, 0.8), w * 0.7, depth - 1, rnd, tips)


def mould_top():
    rnd = random.Random(5971)
    im = new()
    fl = new(); fd = ImageDraw.Draw(fl)
    d0 = new(); d = ImageDraw.Draw(d0)
    tips = []
    cx, cy = 112, 150
    for k in range(7):
        a = -math.pi / 2 + (k - 3) * 0.42 + rnd.uniform(-0.08, 0.08)
        mould_net(d, fd, cx, cy, a, rnd.uniform(26, 32), 5.2, 3, rnd, tips)
    # the heart of it: a milky pool where the veins gather
    fd.ellipse(sc([(cx - 18, cy - 12), (cx + 18, cy + 14)]), fill=(240, 236, 214, 200))
    im.alpha_composite(fl.filter(ImageFilter.GaussianBlur(3 * S)))
    im.alpha_composite(d0)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - 12, cy - 8), (cx + 12, cy + 9)]), fill=MILK, outline=MILKD)
    d.ellipse(sc([(cx - 7, cy - 5), (cx + 2, cy)]), fill=VEINL)
    return im


def mould_side():
    rnd = random.Random(5972)
    im = new()
    fl = new(); fd = ImageDraw.Draw(fl)
    # a low glistening sheet along the floor
    sheet = [(30, 140)] + [(30 + t * 6.2, 140 - 8 * math.sin(t / 30.0 * math.pi) - rnd.uniform(0, 3)) for t in range(31)] + [(216, 142), (30, 146)]
    fd.polygon(sc(sheet), fill=(236, 232, 210, 170))
    im.alpha_composite(fl.filter(ImageFilter.GaussianBlur(1.2 * S)))
    d = ImageDraw.Draw(im)
    d.line(sc([(30, 146), (216, 144)]), fill=MILKD, width=lw(1.6))
    # the veins standing up off it, branching forward (to the right)
    def vein(x, y, a, L, w, depth):
        ex, ey = x + math.cos(a) * L, y + math.sin(a) * L
        pts = spline([(x, y), ((x + ex) / 2, (y + ey) / 2 - 3), (ex, ey)], 6)
        d.line(sc(pts), fill=MILKD, width=lw(w + 1.2), joint='curve'); d.line(sc(pts), fill=VEIN, width=lw(w), joint='curve')
        if depth > 0:
            for s in (-1, 1): vein(ex, ey, a + s * 0.35, L * 0.75, w * 0.72, depth - 1)
    for x0 in (46, 74, 100):
        vein(x0, 140, -0.12, 30, 4.2, 3)
    # pseudopods reaching forward over the floor at the front, each with a fan at its tip
    for k, (y0, L) in enumerate(((134, 26), (140, 34), (144, 22))):
        pts = spline([(180, y0), (196, y0 - 4), (180 + L, y0 + 1)], 6)
        d.line(sc(pts), fill=MILKD, width=lw(4.4), joint='curve'); d.line(sc(pts), fill=MILK, width=lw(3.2), joint='curve')
        tx, ty = pts[-1]
        d.ellipse(sc([(tx - 3.6, ty - 2.6), (tx + 3.6, ty + 2.6)]), fill=MILK, outline=MILKD)
    # glints
    for _ in range(14):
        x, y = rnd.uniform(40, 200), rnd.uniform(128, 142)
        d.ellipse(sc([(x - 1, y - 0.6), (x + 1, y + 0.6)]), fill=(255, 255, 250, 255))
    return im


# ---------------- the bandage webspinner
WS, WSD, WSL = (228, 214, 196, 255), (150, 128, 108, 255), (248, 240, 228, 255)
SILK = (252, 252, 248, 255)
GILL = (232, 176, 170, 255)


def silk_ribbon(d, pts, w):
    for i in range(len(pts) - 1):
        d.line(sc([pts[i], pts[i + 1]]), fill=(170, 170, 176, 255), width=lw(w + 1.4))
    for i in range(len(pts) - 1):
        d.line(sc([pts[i], pts[i + 1]]), fill=SILK, width=lw(w))
    for i in range(0, len(pts) - 1, 3):   # the cross weave of a dressing
        (x, y), (x2, y2) = pts[i], pts[i + 1]
        a = math.atan2(y2 - y, x2 - x) + math.pi / 2
        d.line(sc([(x - math.cos(a) * w * 0.4, y - math.sin(a) * w * 0.4), (x + math.cos(a) * w * 0.4, y + math.sin(a) * w * 0.4)]), fill=(214, 214, 220, 255), width=lw(0.5))


def spinner_side():
    rnd = random.Random(5973)
    im = new(); d = ImageDraw.Draw(im)
    # the silk ribbon first, winding off forward and down in a loose spiral, like a dressing being rolled out
    rib = [(160 + math.cos(t) * (4 + t * 1.5), 132 + math.sin(t) * (3 + t * 1.1) + t * 1.2) for t in [k * 0.25 for k in range(40)]]
    silk_ribbon(d, rib[::-1], 2.6)
    # the tail fin, fanned, at the back (left)
    tailfan(d, 52, 112, 26, 24, (226, 206, 190, 230), (160, 130, 110, 255), 8)
    # the body: slender, the abdomen in rings, the thorax narrower
    spine = [(48 + t * 3.6, 112 - math.sin(t / 30.0 * math.pi) * 3) for t in range(31)]
    top, bot, body = body_of(spine, [7, 10, 12, 12, 11, 9, 8, 9, 8], 0.1)
    d.polygon(sc(body), fill=WS, outline=OL)
    soft(im, body, [([(48, 104), (150, 112)], WSL)], 3)
    d = ImageDraw.Draw(im)
    for i in range(2, 20, 2):
        d.line(sc([top[i], bot[i]]), fill=WSD, width=lw(0.8))
    # the gill frills along the abdomen, feathery
    for i in range(3, 19, 3):
        x, y = bot[i]
        for k in range(4):
            a = math.pi / 2 + (k - 1.5) * 0.25
            d.line(sc([(x, y), (x + math.cos(a) * 7, y + math.sin(a) * 7)]), fill=GILL, width=lw(1.3))
    # legs: two thin pairs, and the front pair with the swollen silk-filled feet held up
    for i in (20, 23):
        x, y = bot[i]
        d.line(sc([(x, y), (x - 4, y + 12), (x - 9, y + 16)]), fill=WSD, width=lw(1.4))
    hx, hy = top[27]
    fx, fy = spine[-1][0] + 8, spine[-1][1] + 10
    d.line(sc([bot[26], (fx - 4, fy - 2)]), fill=WSD, width=lw(2.0))
    d.ellipse(sc([(fx - 7, fy - 5), (fx + 5, fy + 5)]), fill=WSL, outline=OL)    # the swollen silk foot
    for k in range(3): d.arc(sc([(fx - 5, fy - 3 + k * 2), (fx + 3, fy + 1 + k * 2)]), 200, 340, fill=WSD, width=lw(0.5))
    # the head, small, with its eye and feelers
    hx, hy = spine[-1]
    d.ellipse(sc([(hx - 4, hy - 7), (hx + 10, hy + 6)]), fill=WS, outline=OL)
    eye(d, hx + 5, hy - 2, 2.2, (40, 30, 30, 255))
    for k in (-1, 1):
        d.line(sc(spline([(hx + 8, hy - 3), (hx + 22, hy - 12 + k * 4), (hx + 36, hy - 8 + k * 9)], 8)), fill=WSD, width=lw(0.9))
    return im


def spinner_top():
    rnd = random.Random(5974)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    rib = [(cx + 20 + math.cos(t) * (4 + t * 1.4), 58 + math.sin(t) * (4 + t * 1.4)) for t in [k * 0.25 for k in range(38)]]
    silk_ribbon(d, rib[::-1], 2.4)
    # tail fin at the bottom
    d.polygon(sc([(cx, 170), (cx - 16, 196), (cx, 188), (cx + 16, 196)]), fill=(226, 206, 190, 230), outline=OL)
    for k in range(5): d.line(sc([(cx, 172), (cx - 14 + k * 7, 194)]), fill=(160, 130, 110, 255), width=lw(0.6))
    spine = [(cx, 172 - t * 3.4) for t in range(31)]
    top, bot, body = body_of(spine, [7, 10, 12, 12, 11, 9, 8, 9, 8], 0.1)
    # gill frills out both sides along the abdomen
    for i in range(3, 19, 3):
        for side in (top, bot):
            x, y = side[i]
            sx = -1 if x < cx else 1
            for k in range(4):
                a = (0 if sx > 0 else math.pi) + (k - 1.5) * 0.22
                d.line(sc([(x, y), (x + math.cos(a) * 8, y + math.sin(a) * 8)]), fill=GILL, width=lw(1.3))
    d.polygon(sc(body), fill=WS, outline=OL)
    for i in range(2, 20, 2): d.line(sc([top[i], bot[i]]), fill=WSD, width=lw(0.8))
    # the swollen silk feet out in front, the legs
    for s in (-1, 1):
        x, y = cx + s * 5, 82
        d.line(sc([(x, y), (x + s * 10, y - 8)]), fill=WSD, width=lw(2))
        d.ellipse(sc([(x + s * 10 - 6, y - 14), (x + s * 10 + 6, y - 3)]), fill=WSL, outline=OL)
        for yy in (100, 110):
            d.line(sc([(cx + s * 5, yy), (cx + s * 16, yy + 6), (cx + s * 20, yy + 14)]), fill=WSD, width=lw(1.2))
    d.ellipse(sc([(cx - 6, 64), (cx + 6, 80)]), fill=WS, outline=OL)
    for s in (-1, 1):
        eye(d, cx + s * 4, 70, 1.8, (40, 30, 30, 255))
        d.line(sc(spline([(cx + s * 3, 64), (cx + s * 10, 48), (cx + s * 18, 36)], 8)), fill=WSD, width=lw(0.9))
    return im


# ---------------- the bookworm, a bristle worm
BW, BWD, BWL = (232, 214, 190, 255), (150, 120, 96, 255), (250, 240, 222, 255)
INK = (60, 50, 70, 255)
PARA = (226, 190, 160, 230)
BRIST = (220, 200, 150, 255)


def ink_lines(d, a, b, c, e, rnd):
    """two or three short lines of words across a segment from edge (a,b) to edge (c,e)"""
    for k in range(3):
        t = 0.28 + k * 0.22
        x0, y0 = a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t
        x1, y1 = c[0] + (e[0] - c[0]) * t, c[1] + (e[1] - c[1]) * t
        # broken into words
        n = rnd.randint(2, 3); s = 0.1
        for w in range(n):
            L = rnd.uniform(0.15, 0.3)
            if s + L > 0.9: break
            d.line(sc([(x0 + (x1 - x0) * s, y0 + (y1 - y0) * s), (x0 + (x1 - x0) * (s + L), y0 + (y1 - y0) * (s + L))]), fill=INK, width=lw(0.7))
            s += L + 0.08


def bookworm_top():
    rnd = random.Random(5975)
    im = new(); d = ImageDraw.Draw(im)
    # a long S down the picture, head at the top
    spine = spline([(112, 30), (140, 70), (98, 120), (128, 166), (110, 200)], 10)
    top, bot, body = body_of(spine, [10, 14, 15, 15, 14, 13, 12, 10, 7], 0.08)
    # the parapodia paddles down each side, every other point, with bristles
    for i in range(3, len(spine) - 2, 2):
        x, y = spine[i]
        x2, y2 = spine[i + 1]
        a = math.atan2(y2 - y, x2 - x)
        for side, pt in ((1, top[i]), (-1, bot[i])):
            px, py = pt
            na = a + side * -math.pi / 2
            ex, ey = px + math.cos(na) * 7, py + math.sin(na) * 7
            d.polygon(sc([(px + math.cos(a) * 3, py + math.sin(a) * 3), (ex, ey), (px - math.cos(a) * 3, py - math.sin(a) * 3)]), fill=PARA, outline=OL)
            for k in range(3):
                ba = na + (k - 1) * 0.3
                d.line(sc([(ex, ey), (ex + math.cos(ba) * 6, ey + math.sin(ba) * 6)]), fill=BRIST, width=lw(0.6))
    d.polygon(sc(body), fill=BW, outline=OL)
    soft(im, body, [([(100, 40), (130, 190)], BWL)], 4)
    d = ImageDraw.Draw(im)
    for i in range(4, len(spine) - 2, 2):
        d.line(sc([top[i], bot[i]]), fill=BWD, width=lw(0.8))
        if i + 2 < len(spine) - 1: ink_lines(d, top[i], bot[i], top[i + 2], bot[i + 2], rnd)
    # the head: a frill of gills round it like the edges of pages
    hx, hy = spine[0]
    for k in range(9):
        a = -math.pi / 2 + (k - 4) * 0.32
        x2, y2 = hx + math.cos(a) * 16, hy + math.sin(a) * 14 + 4
        d.polygon(sc([(hx + math.cos(a - 0.12) * 4, hy + math.sin(a - 0.12) * 4 + 4), (x2, y2), (hx + math.cos(a + 0.12) * 4, hy + math.sin(a + 0.12) * 4 + 4)]), fill=(250, 246, 236, 255), outline=OL)
        d.line(sc([(hx + math.cos(a) * 6, hy + math.sin(a) * 6 + 4), (x2, y2)]), fill=(200, 190, 170, 255), width=lw(0.5))
    for s in (-1, 1): eye(d, hx + s * 4, hy + 8, 1.6, INK)
    return im


def bookworm_side():
    rnd = random.Random(5976)
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(24, 120), (70, 104), (120, 128), (166, 110), (204, 100)], 10)
    top, bot, body = body_of(spine, [7, 10, 12, 13, 13, 12, 11, 10, 7], 0.08)
    for i in range(3, len(spine) - 2, 2):
        px, py = bot[i]
        for k in range(2):
            a = math.pi / 2 + (k - 0.5) * 0.5
            ex, ey = px + math.cos(a) * 7, py + math.sin(a) * 7
            d.polygon(sc([(px - 2.5, py), (ex, ey), (px + 2.5, py)]), fill=PARA, outline=OL)
            for j in range(3): d.line(sc([(ex, ey), (ex + math.cos(a + (j - 1) * 0.35) * 5, ey + math.sin(a + (j - 1) * 0.35) * 5)]), fill=BRIST, width=lw(0.6))
        px, py = top[i]
        d.line(sc([(px, py), (px - 1, py - 6)]), fill=BRIST, width=lw(0.6))
    d.polygon(sc(body), fill=BW, outline=OL)
    soft(im, body, [([(30, 96), (200, 116)], BWL)], 3)
    d = ImageDraw.Draw(im)
    for i in range(2, len(spine) - 3, 2):
        d.line(sc([top[i], bot[i]]), fill=BWD, width=lw(0.8))
        if i + 2 < len(spine) - 2: ink_lines(d, top[i], bot[i], top[i + 2], bot[i + 2], rnd)
    hx, hy = spine[-1]
    for k in range(7):
        a = -0.9 + k * 0.3
        x2, y2 = hx + math.cos(a) * 16, hy + math.sin(a) * 14
        d.polygon(sc([(hx + math.cos(a - 0.14) * 3, hy + math.sin(a - 0.14) * 3), (x2, y2), (hx + math.cos(a + 0.14) * 3, hy + math.sin(a + 0.14) * 3)]), fill=(250, 246, 236, 255), outline=OL)
    eye(d, hx - 2, hy - 3, 1.8, INK)
    return im


# ---------------- Venus's flower basket, the basket shrimp's
VG, VGD, VGL = (226, 236, 232, 150), (150, 170, 166, 255), (250, 254, 252, 255)
SHR, SHRD = (240, 150, 140, 255), (180, 90, 84, 255)


def shrimp(d, x, y, ang, s):
    ca, sa = math.cos(ang), math.sin(ang)
    def P(px, py): return (x + (px * ca - py * sa) * s, y + (px * sa + py * ca) * s)
    body = [P(-8, 0), P(-4, -3), P(4, -3.4), P(8, -1), P(8, 1.5), P(-4, 2.6)]
    d.polygon(sc(body), fill=SHR, outline=SHRD)
    d.polygon(sc([P(-8, 0), P(-12, -3), P(-12, 3)]), fill=SHR, outline=SHRD)
    for k in range(3): d.line(sc([P(-4 + k * 3, -3), P(-4 + k * 3, 2.4)]), fill=SHRD, width=lw(0.4))
    ex_, ey_ = P(6.8, -1.3)
    d.ellipse(sc([(ex_ - 0.9 * s, ey_ - 0.9 * s), (ex_ + 0.9 * s, ey_ + 0.9 * s)]), fill=(30, 20, 20, 255))
    for k in (-1, 1): d.line(sc([P(8, -1), P(16, -4 + k * 3)]), fill=SHRD, width=lw(0.4))


def basket_side():
    rnd = random.Random(5977)
    im = new()
    # a curved horn: centreline bending a little, wider at the top
    spine = spline([(112, 196), (108, 150), (112, 96), (122, 46)], 10)
    n = len(spine)
    left, right = [], []
    for i, (x, y) in enumerate(spine):
        t = i / float(n - 1)
        w = 9 + 13 * t
        left.append((x - w, y)); right.append((x + w, y))
    tube = left + right[::-1]
    # the two shrimp inside first, seen through the lattice
    sh = new(); sd = ImageDraw.Draw(sh)
    shrimp(sd, 112, 92, -1.2, 1.3)
    shrimp(sd, 116, 118, 1.9, 1.2)
    # the glass
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc(tube), fill=VG)
    im.alpha_composite(g)
    im.alpha_composite(sh)
    d = ImageDraw.Draw(im)
    # the lattice: rings and vertical struts, and the diagonals crossing, then spiral ridges
    for i in range(0, n, 2):
        d.line(sc([left[i], right[i]]), fill=VGD, width=lw(0.7))
    for k in range(7):
        t = k / 6.0
        pts = [(left[i][0] + (right[i][0] - left[i][0]) * t, left[i][1]) for i in range(n)]
        d.line(sc(pts), fill=VGD, width=lw(0.7))
    for k in range(-4, 8):
        pts = []
        for i in range(n):
            t = (k + i * 0.18) / 6.0
            if 0 <= t <= 1: pts.append((left[i][0] + (right[i][0] - left[i][0]) * t, left[i][1]))
        if len(pts) > 1: d.line(sc(pts), fill=(196, 214, 210, 255), width=lw(0.5))
    for k in range(5):   # the spiral ridges, standing out
        pts = []
        for i in range(n):
            t = ((i * 0.09 + k * 0.2) % 1.0)
            pts.append((left[i][0] + (right[i][0] - left[i][0]) * t, left[i][1]))
        for i in range(len(pts) - 1):
            if abs(pts[i + 1][0] - pts[i][0]) < 6: d.line(sc([pts[i], pts[i + 1]]), fill=VGL, width=lw(1.4))
    d.line(sc(left), fill=OL, width=lw(1.2)); d.line(sc(right), fill=OL, width=lw(1.2))
    # the sieve plate on top
    tx, ty = spine[-1]; w = 22
    d.ellipse(sc([(tx - w, ty - 5), (tx + w, ty + 5)]), fill=(236, 244, 240, 220), outline=OL)
    for k in range(-3, 4): d.line(sc([(tx + k * 5.5, ty - 4), (tx + k * 5.5, ty + 4)]), fill=VGD, width=lw(0.5))
    d.line(sc([(tx - w + 3, ty), (tx + w - 3, ty)]), fill=VGD, width=lw(0.5))
    # the tuft of glass fibres it stands on
    bx, by = spine[0]
    for k in range(18):
        a = math.pi / 2 + rnd.uniform(-0.9, 0.9)
        L = rnd.uniform(10, 22)
        d.line(sc([(bx + rnd.uniform(-6, 6), by), (bx + math.cos(a) * L * 1.4, by + math.sin(a) * L * 0.6)]), fill=(236, 240, 236, 255), width=lw(0.6))
    # glints
    for _ in range(10):
        i = rnd.randrange(n); t = rnd.uniform(0.15, 0.4)
        x, y = left[i][0] + (right[i][0] - left[i][0]) * t, left[i][1]
        d.ellipse(sc([(x - 0.8, y - 1.6), (x + 0.8, y + 1.6)]), fill=(255, 255, 255, 230))
    return im


def basket_top():
    rnd = random.Random(5978)
    im = new()
    cx, cy, R = 112, 112, 40
    # the tuft of fibres showing round it, below
    d = ImageDraw.Draw(im)
    for k in range(10):
        a = rnd.uniform(0, 2 * math.pi)
        d.line(sc([(cx + math.cos(a) * 30, cy + math.sin(a) * 30), (cx + math.cos(a) * rnd.uniform(44, 50), cy + math.sin(a) * rnd.uniform(44, 50))]), fill=(236, 240, 236, 160), width=lw(0.4))
    # looking down into the horn: rings of lattice going down, the shrimp at the bottom
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(cx - R, cy - R), (cx + R, cy + R)]), fill=VG)
    im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    shrimp(d, cx - 6, cy + 2, 0.4, 1.2); shrimp(d, cx + 8, cy - 4, 3.6, 1.1)
    for k in range(1, 5):
        r = R * (1 - k * 0.18)
        d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), outline=VGD, width=lw(0.6))
    # the sieve plate over it: a grid inside the rim
    plate = new(); pd = ImageDraw.Draw(plate)
    for k in range(-7, 8):
        x = cx + k * 5.4
        pd.line(sc([(x, cy - R), (x, cy + R)]), fill=(214, 228, 224, 255), width=lw(0.6))
        y = cy + k * 5.4
        pd.line(sc([(cx - R, y), (cx + R, y)]), fill=(214, 228, 224, 255), width=lw(0.6))
    m = new(); ImageDraw.Draw(m).ellipse(sc([(cx - R + 2, cy - R + 2), (cx + R - 2, cy + R - 2)]), fill=(255, 255, 255, 255))
    plate.putalpha(ImageChops.multiply(plate.split()[3], m.split()[3]))
    im.alpha_composite(plate)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - R, cy - R), (cx + R, cy + R)]), outline=OL, width=lw(1.4))
    d.ellipse(sc([(cx - R + 2, cy - R + 2), (cx + R - 2, cy + R - 2)]), outline=VGL, width=lw(1.6))
    for k in range(12):   # the ridges round the rim
        a = k * math.pi / 6
        d.line(sc([(cx + math.cos(a) * (R - 2), cy + math.sin(a) * (R - 2)), (cx + math.cos(a) * (R + 4), cy + math.sin(a) * (R + 4))]), fill=VGL, width=lw(1.4))
    return im


save_all('Fish_Pit_CataractJelly', outlined(mould_side(), 0.5), outlined(mould_top(), 0.5))
save_all('Fish_Pit_BandageJelly', outlined(spinner_side(), 0.6), outlined(spinner_top(), 0.6))
save_all('Fish_Pit_Bookworm', outlined(bookworm_side(), 0.6), outlined(bookworm_top(), 0.6))
save_all('Fish_Pit_BasketShrimp', outlined(basket_side(), 0.5), outlined(basket_top(), 0.5))
