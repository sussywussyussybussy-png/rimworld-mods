# Redraw 554: four plain early creatures drawn again from their descriptions, with more of the sea in them. The kelp
# seal of the kelp forest (was a small spotted sausage: now a sleek gold-brown seal, big dark eyes and whiskers, its
# hind flippers fanned like a fish's tail and fringed like kelp fronds, a frond-fringed ridge down its back), the harp
# seal of the ice grotto (was a grey blob: now silver-grey with a bold black harp saddle and a black face, its white pup
# beside it), the leopard seal of the brinicle field (was a grey shape: now long and spotted with a reptile's head,
# jaws open on its teeth, long fore-flippers, a low crest of fin down its spine) and the archelon of the sunken city
# (was a flat brown disc: now a turtle as wide as a cart, its leathery shell ridged lengthwise, a hooked beak, and
# great wing-like fore-flippers).
#   python art_redraw554.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def sidebody(spine, ws, nose):
    top, bot = nosed(spine, ws, nose)
    if sum(p[1] for p in top) > sum(p[1] for p in bot): top, bot = bot, top
    return top, bot


def at(line, x): return min(line, key=lambda q: abs(q[0] - x))


def fan(fd, base, ang, L, spread, n, col, fringe=None, rnd=None):
    """A fanned flipper: from base, a spray of n points spread over `spread` radians about ang, webbed; fringe=frond tips."""
    bx, by = base
    tips = []
    for k in range(n):
        a = ang + (k - (n - 1) / 2) * spread / max(1, n - 1)
        r = L * (0.82 + 0.18 * math.cos((k - (n - 1) / 2) / max(1, (n - 1) / 2) * 1.2))
        tips.append((bx + math.cos(a) * r, by + math.sin(a) * r))
    edge = []
    for k in range(len(tips) - 1):
        edge.append(tips[k])
        mx, my = (tips[k][0] + tips[k + 1][0]) / 2, (tips[k][1] + tips[k + 1][1]) / 2
        edge.append((bx + (mx - bx) * 0.86, by + (my - by) * 0.86))
    edge.append(tips[-1])
    fd.polygon(sc([base] + edge), fill=col)
    if fringe:
        for (x, y) in tips:
            a = math.atan2(y - by, x - bx)
            fd.polygon(sc([(x + math.cos(a + 1.4) * 1.6, y + math.sin(a + 1.4) * 1.6), (x + math.cos(a) * 5, y + math.sin(a) * 5), (x + math.cos(a - 1.4) * 1.6, y + math.sin(a - 1.4) * 1.6)]), fill=fringe)
    return tips


def paddle(fd, base, ang, L, w, col):
    """A long flipper: a tapering paddle out from base."""
    ux, uy = math.cos(ang), math.sin(ang); nx, ny = -uy, ux
    bx, by = base
    pts = [(bx + nx * w, by + ny * w)]
    for k in range(1, 9):
        t = k / 8
        pts.append((bx + ux * L * t + nx * w * (1 - t * 0.85) * (1 + 0.3 * math.sin(t * 3)), by + uy * L * t + ny * w * (1 - t * 0.85) * (1 + 0.3 * math.sin(t * 3))))
    pts.append((bx + ux * L * 1.04, by + uy * L * 1.04))
    for k in range(8, 0, -1):
        t = k / 8
        pts.append((bx + ux * L * t - nx * w * (1 - t * 0.9), by + uy * L * t - ny * w * (1 - t * 0.9)))
    pts.append((bx - nx * w, by - ny * w))
    fd.polygon(sc(pts), fill=col)
    return pts


def shaded(im, body, top, bot, col, back, belly, blur=6):
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=col)
    im.alpha_composite(outlined(b, 1.0))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.line(sc(top), fill=back, width=int(12 * S)); sd.line(sc(bot), fill=belly, width=int(12 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(blur * S)), body))


def spots(im, body, rnd, n, box, col, rmin, rmax, ring=None):
    s = new(); d = ImageDraw.Draw(s)
    x0, y0, x1, y1 = box
    for _ in range(n):
        x, y = rnd.uniform(x0, x1), rnd.uniform(y0, y1)
        r = rnd.uniform(rmin, rmax)
        if ring: d.ellipse(sc([(x - r * 1.5, y - r * 1.2), (x + r * 1.5, y + r * 1.2)]), fill=ring)
        d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=col)
    im.alpha_composite(clip_to(s, body))


def seal_eye(d, x, y, r):
    d.ellipse(sc([(x - r - 0.7, y - r - 0.7), (x + r + 0.7, y + r + 0.7)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(26, 20, 18, 255))
    d.ellipse(sc([(x - r * 0.55, y - r * 0.6), (x - r * 0.05, y - r * 0.1)]), fill=(240, 244, 255, 255))


def whiskers(d, x, y, n, col, L=10):
    for k in range(n):
        a = -0.35 + k * 0.7 / max(1, n - 1)
        d.line(sc(spline([(x, y), (x + math.cos(a) * L * 0.6, y + math.sin(a) * L * 0.6 + 1), (x + math.cos(a) * L, y + math.sin(a) * L + 2.5)], 4)), fill=col, width=max(1, int(0.55 * S)))


def seal_side(rnd, col, back, belly, finc, ws, extra=None, crest=None, fringe=None):
    spine = [(200 - t * 5.6, 116 + math.sin(t / 29 * math.pi) * 3) for t in range(30)]
    top, bot = sidebody(spine, ws, 0.12)
    body = poly(top, bot)
    fl = new(); fd = ImageDraw.Draw(fl)
    tx, ty = spine[-1]
    fan(fd, (tx + 4, ty - 2), math.pi + 0.32, 30, 0.7, 5, finc, fringe)          # the hind flippers, fanned like a tail
    fan(fd, (tx + 4, ty + 2), math.pi - 0.32, 30, 0.7, 5, finc, fringe)
    f1 = at(bot, 150)
    paddle(fd, (f1[0], f1[1] - 6), math.pi * 0.66, 30, 6, finc)                     # the fore flipper
    if crest:                                                                      # a low crest of fin down its back
        pts = []
        for x in range(60, 160, 4):
            p = at(top, x)
            h = crest * math.sin((x - 60) / 100 * math.pi)
            pts.append((p[0], p[1] - h))
        fd.polygon(sc([(at(top, 60)[0], at(top, 60)[1] + 4)] + pts + [(at(top, 158)[0], at(top, 158)[1] + 4)]), fill=finc)
        if fringe:
            for (x, y) in pts[2:-2:2]:
                fd.polygon(sc([(x - 2, y + 1), (x - 1, y - 4), (x + 2, y + 1)]), fill=fringe)
    im = new()
    im.alpha_composite(outlined(fl, 0.9))
    shaded(im, body, top, bot, col, back, belly)
    if extra: extra(im, body, top, bot)
    return im, top, bot, body


def seal_top(rnd, col, back, finc, ws, L=176, extra=None, crest=None, fringe=None):
    cx = 112
    y0 = 112 - L / 2
    spine = [(cx, y0 + t * L / 30) for t in range(31)]
    top, bot = nosed(spine, ws, 0.1)
    body = poly(top, bot)
    fl = new(); fd = ImageDraw.Draw(fl)
    ye = y0 + L
    fan(fd, (cx - 3, ye - 4), math.pi / 2 + 0.38, 30, 0.7, 5, finc, fringe)
    fan(fd, (cx + 3, ye - 4), math.pi / 2 - 0.38, 30, 0.7, 5, finc, fringe)
    fy = y0 + L * 0.3
    wl = at([(p[0], p[1]) for p in top], 0)
    for s in (-1, 1):
        edge = min(top + bot, key=lambda q: abs(q[1] - fy) + (0 if (q[0] - cx) * s > 0 else 999))
        paddle(fd, (edge[0] - s * 6, edge[1]), (math.pi * 0.72 if s < 0 else math.pi * 0.28), 34, 6, finc)
    im = new()
    im.alpha_composite(outlined(fl, 0.9))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=col)
    im.alpha_composite(outlined(b, 1.0))
    g = new(); ImageDraw.Draw(g).line(sc([(cx, y0 + 10), (cx, ye - 6)]), fill=back, width=int(12 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(5 * S)), body))
    if crest:
        d = ImageDraw.Draw(im)
        d.polygon(sc([(cx - 2.4, y0 + L * 0.35), (cx, y0 + L * 0.3), (cx + 2.4, y0 + L * 0.35), (cx + 1.6, y0 + L * 0.85), (cx - 1.6, y0 + L * 0.85)]), fill=finc, outline=OL)
    if extra: extra(im, body, top, bot)
    return im, body


# ---------------------------------------------------------------- the kelp seal
KS, KSD, KSL, KSF = (178, 132, 64, 255), (120, 82, 36, 255), (222, 196, 140, 255), (96, 104, 44, 245)
FROND = (120, 140, 52, 255)


def kelp_side():
    rnd = random.Random(55401)
    def extra(im, body, top, bot):
        spots(im, body, rnd, 26, (30, 96, 186, 136), (120, 84, 40, 200), 1.6, 3.4)
        # kelp-frond markings, long wavy olive stripes along its flank
        s = new(); d = ImageDraw.Draw(s)
        for k in range(4):
            y = 104 + k * 7
            d.line(sc(spline([(40, y + 4), (80, y - 2), (120, y + 3), (160, y - 1)], 6)), fill=(110, 116, 48, 140), width=int(1.6 * S))
        im.alpha_composite(clip_to(s.filter(ImageFilter.GaussianBlur(0.8 * S)), body))
        d = ImageDraw.Draw(im)
        seal_eye(d, 186, 108, 4.4)
        d.ellipse(sc([(200, 114), (203, 117)]), fill=OL)                                # nostril
        d.line(sc(spline([(203, 122), (196, 125), (188, 124)], 4)), fill=OL, width=int(1.2 * S))
        whiskers(d, 198, 120, 4, (240, 236, 220, 255))
    im, top, bot, body = seal_side(rnd, KS, KSD, KSL, KSF, [26, 34, 32, 40, 48, 50, 46, 36, 24, 12], extra, crest=7, fringe=FROND)
    return im


def kelp_top():
    rnd = random.Random(55402)
    def extra(im, body, top, bot):
        spots(im, body, rnd, 24, (80, 40, 144, 190), (120, 84, 40, 200), 1.6, 3.2)
        d = ImageDraw.Draw(im)
        for ex in (102, 122):
            seal_eye(d, ex, 40, 4)
        d.ellipse(sc([(108, 28), (111, 31)]), fill=OL); d.ellipse(sc([(113, 28), (116, 31)]), fill=OL)
        for s in (-1, 1):
            for k in range(3):
                d.line(sc([(112 + s * 6, 34 + k * 2), (112 + s * 18, 30 + k * 4)]), fill=(240, 236, 220, 255), width=max(1, int(0.55 * S)))
    im, body = seal_top(rnd, KS, KSD, KSF, [28, 36, 44, 48, 44, 34, 20, 10], extra=extra, crest=True, fringe=FROND)
    return im


# ---------------------------------------------------------------- the harp seal and its pup
HS, HSD, HSL, HSF = (196, 204, 212, 255), (140, 150, 162, 255), (232, 236, 240, 255), (110, 118, 130, 245)
HARP = (28, 30, 36, 255)


def harp_saddle(im, body, side):
    s = new(); d = ImageDraw.Draw(s)
    if side:                                                                    # the harp: a black horseshoe along the back and down each flank
        d.line(sc(spline([(70, 132), (64, 110), (78, 96), (110, 94), (140, 98), (156, 108), (150, 128)], 8)), fill=HARP, width=int(7 * S))
    else:
        d.line(sc(spline([(96, 150), (92, 110), (100, 74), (112, 70), (124, 74), (132, 110), (128, 150)], 8)), fill=HARP, width=int(8 * S))
    im.alpha_composite(clip_to(s.filter(ImageFilter.GaussianBlur(1.2 * S)), body))


def pup(d, im, x, y, s, flip=False):
    """The white pup: a fluffy white roll with black eyes and nose."""
    p = new(); pd = ImageDraw.Draw(p)
    pts = [(x + math.cos(a) * s * (1.6 if math.cos(a) > 0 else 1.3) + (0.6 * math.sin(a * 9)), y + math.sin(a) * s * 0.85 + 0.6 * math.cos(a * 7)) for a in [k * math.pi / 40 for k in range(80)]]
    pd.polygon(sc(pts), fill=(250, 250, 246, 255))
    im.alpha_composite(outlined(p, 0.8))
    d = ImageDraw.Draw(im)
    hx = x + s * 1.2
    d.ellipse(sc([(hx - 1.6, y - 2.6), (hx + 0.6, y - 0.4)]), fill=(20, 20, 24, 255))
    d.ellipse(sc([(hx + 2.2, y - 0.6), (hx + 3.6, y + 0.8)]), fill=(20, 20, 24, 255))
    for k in range(4):
        d.arc(sc([(x - s + k * s * 0.5, y - s * 0.5), (x - s + k * s * 0.5 + 4, y + s * 0.4)]), 90, 270, fill=(214, 218, 222, 255), width=max(1, int(0.5 * S)))


def harp_side():
    rnd = random.Random(55403)
    def extra(im, body, top, bot):
        harp_saddle(im, body, True)
        s = new(); ImageDraw.Draw(s).ellipse(sc([(170, 92), (214, 134)]), fill=HARP)   # the black face
        im.alpha_composite(clip_to(s.filter(ImageFilter.GaussianBlur(3 * S)), body))
        d = ImageDraw.Draw(im)
        seal_eye(d, 186, 108, 4.4)
        d.ellipse(sc([(186.6, 106), (188, 107.4)]), fill=(240, 244, 255, 255))
        d.line(sc(spline([(203, 122), (196, 125), (188, 124)], 4)), fill=(80, 84, 92, 255), width=int(1.2 * S))
        whiskers(d, 198, 120, 4, (200, 204, 210, 255))
    im, top, bot, body = seal_side(rnd, HS, HSD, HSL, HSF, [26, 34, 32, 42, 50, 52, 48, 38, 24, 12], extra)
    d = ImageDraw.Draw(im)
    pup(d, im, 110, 160, 13)
    return im


def harp_top():
    rnd = random.Random(55404)
    def extra(im, body, top, bot):
        harp_saddle(im, body, False)
        s = new(); ImageDraw.Draw(s).ellipse(sc([(94, 20), (130, 54)]), fill=HARP)
        im.alpha_composite(clip_to(s.filter(ImageFilter.GaussianBlur(3 * S)), body))
        d = ImageDraw.Draw(im)
        for ex in (102, 122):
            seal_eye(d, ex, 40, 4)
    im, body = seal_top(rnd, HS, HSD, HSF, [28, 38, 46, 50, 46, 36, 22, 10], extra=extra)
    d = ImageDraw.Draw(im)
    pup(d, im, 168, 120, 12)
    return im


# ---------------------------------------------------------------- the leopard seal
LS, LSD, LSL, LSF = (150, 158, 166, 255), (90, 98, 108, 255), (206, 210, 214, 255), (96, 104, 116, 245)


def leopard_side():
    rnd = random.Random(55405)
    def extra(im, body, top, bot):
        spots(im, body, rnd, 40, (30, 92, 176, 140), (40, 44, 52, 230), 1.2, 2.6, ring=(120, 128, 138, 160))
        d = ImageDraw.Draw(im)
        # the reptile's head: a long flat skull, the jaws open on rows of teeth
        tip = max(p[0] for p in body)
        g0 = tip - 26
        d.polygon(sc([(g0, 120), (tip - 1, 117), (tip - 2, 121), (g0 + 3, 126)]), fill=(70, 30, 34, 255))          # the gape
        for k in range(6):
            x = g0 + 4 + k * 3.4
            d.polygon(sc([(x, 118.6 - k * 0.2), (x + 2.4, 118.4 - k * 0.2), (x + 1.1, 121.4 - k * 0.2)]), fill=(244, 240, 226, 255), outline=OL)
            d.polygon(sc([(x - 1, 124.6 - k * 0.5), (x + 1.4, 124.6 - k * 0.5), (x + 0.3, 121.8 - k * 0.5)]), fill=(244, 240, 226, 255), outline=OL)
        d.line(sc([(g0, 120), (tip - 1, 117)]), fill=OL, width=int(1 * S))
        seal_eye(d, 184, 106, 3.6)
        d.line(sc([(178, 103), (190, 102)]), fill=LSD, width=int(1.4 * S))      # a heavy reptile brow
    im, top, bot, body = seal_side(rnd, LS, LSD, LSL, LSF, [18, 30, 30, 34, 42, 46, 44, 36, 22, 10], extra, crest=6)
    return im


def leopard_top():
    rnd = random.Random(55406)
    def extra(im, body, top, bot):
        spots(im, body, rnd, 36, (84, 40, 140, 190), (40, 44, 52, 230), 1.2, 2.4, ring=(120, 128, 138, 160))
        d = ImageDraw.Draw(im)
        for ex in (104, 120):
            seal_eye(d, ex, 44, 3.4)
        d.line(sc([(112, 26), (112, 40)]), fill=LSD, width=int(1 * S))
    im, body = seal_top(rnd, LS, LSD, LSF, [22, 34, 40, 44, 40, 30, 18, 8], L=190, extra=extra, crest=True)
    return im


# ---------------------------------------------------------------- the archelon
AS, ASD, ASL = (96, 82, 62, 255), (58, 48, 36, 255), (150, 132, 100, 255)
SKIN, SKIND = (138, 126, 104, 255), (92, 84, 70, 255)


def archelon_side():
    rnd = random.Random(55407)
    im = new()
    fl = new(); fd = ImageDraw.Draw(fl)
    paddle(fd, (150, 120), math.pi * 0.92, 56, 9, SKIN)                    # the far fore-flipper, a great wing swept back
    paddle(fd, (64, 128), math.pi * 0.8, 26, 7, SKIN)                      # the hind flipper
    fd.polygon(sc([(40, 118), (22, 124), (40, 126)]), fill=SKIN)           # the short tail
    # the head on its neck, with the hooked beak
    fd.polygon(sc(spline([(160, 108), (182, 102), (200, 100), (212, 104), (216, 112), (210, 116), (196, 122), (176, 126), (160, 126)], 6)), fill=SKIN)
    im.alpha_composite(outlined(fl, 0.9))
    # the shell: a long low dome, leathery, ridged lengthwise, the ridges seen as long bumps along its top
    shell = [(36 + 128 * t, 126 - 46 * math.sin(math.pi * t) ** 0.8) for t in [k / 40 for k in range(41)]] + [(164, 128), (36, 128)]
    s = new(); ImageDraw.Draw(s).polygon(sc(shell), fill=AS)
    im.alpha_composite(outlined(s, 1.0))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.line(sc(shell[:41]), fill=ASL, width=int(10 * S))
    sd.line(sc([(36, 128), (164, 128)]), fill=ASD, width=int(12 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(5 * S)), shell))
    d = ImageDraw.Draw(im)
    for k, h in enumerate((0.92, 0.7, 0.45)):                               # the lengthwise ridges
        pts = [(40 + 120 * t, 126 - 46 * h * math.sin(math.pi * t) ** 0.8) for t in [j / 30 for j in range(31)]]
        d.line(sc(pts), fill=ASD, width=int(1.4 * S))
        for t in [j / 8 for j in range(1, 8)]:
            x, y = 40 + 120 * t, 126 - 46 * h * math.sin(math.pi * t) ** 0.8
            d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=(120, 104, 80, 255), outline=ASD)
    d.line(sc([(36, 128), (164, 128)]), fill=OL, width=int(1.2 * S))
    # the near fore-flipper, sweeping down and back
    nf = new(); paddle(ImageDraw.Draw(nf), (142, 126), math.pi * 0.8, 54, 9, SKIN)
    im.alpha_composite(outlined(nf, 0.9))
    d = ImageDraw.Draw(im)
    # the face: the hooked beak, the eye
    d.polygon(sc([(206, 106), (218, 108), (219, 116), (214, 120), (212, 114)]), fill=(70, 62, 50, 255), outline=OL)
    d.line(sc([(200, 114), (213, 115)]), fill=OL, width=int(1 * S))
    eye(d, 196, 106, 2.6, iris=(30, 26, 20, 255))
    for k in range(5):                                                      # wrinkles on the neck
        d.arc(sc([(164 + k * 4, 108), (172 + k * 4, 124)]), 260, 100, fill=SKIND, width=max(1, int(0.6 * S)))
    return im


def archelon_top():
    rnd = random.Random(55408)
    im = new()
    fl = new(); fd = ImageDraw.Draw(fl)
    for s in (-1, 1):
        paddle(fd, (112 + s * 32, 82), (math.pi * 0.86 if s < 0 else math.pi * 0.14), 66, 10, SKIN)   # the great fore-flippers, like wings
        paddle(fd, (112 + s * 28, 160), (math.pi * 0.7 if s < 0 else math.pi * 0.3), 28, 7, SKIN)
    fd.polygon(sc([(106, 176), (112, 200), (118, 176)]), fill=SKIN)
    fd.polygon(sc(spline([(102, 64), (100, 42), (106, 28), (112, 24), (118, 28), (124, 42), (122, 64)], 6)), fill=SKIN)   # the head
    im.alpha_composite(outlined(fl, 0.9))
    shell = blob(112, 116, 44, 62, 90)
    s = new(); ImageDraw.Draw(s).polygon(sc(shell), fill=AS)
    im.alpha_composite(outlined(s, 1.0))
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(80, 70), (144, 160)]), fill=ASL)
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(10 * S)), shell))
    d = ImageDraw.Draw(im)
    for x in (-30, -15, 0, 15, 30):                                         # the ridges, lengthwise, bumped
        h = 62 * math.sqrt(max(0, 1 - (x / 44) ** 2)) - 6
        d.line(sc(spline([(112 + x * 0.8, 116 - h), (112 + x, 116), (112 + x * 0.8, 116 + h)], 8)), fill=ASD, width=int(1.4 * S))
        for k in range(-3, 4):
            y = 116 + k * h / 3.6
            xx = 112 + x * (1 - 0.2 * abs(k) / 3.6)
            d.ellipse(sc([(xx - 1.8, y - 1.8), (xx + 1.8, y + 1.8)]), fill=(120, 104, 80, 255), outline=ASD)
    for k in range(18):                                                     # the scalloped rim
        a = k * math.pi * 2 / 18
        x, y = 112 + math.cos(a) * 42, 116 + math.sin(a) * 60
        d.arc(sc([(x - 4, y - 4), (x + 4, y + 4)]), 0, 360, fill=ASD, width=max(1, int(0.6 * S)))
    d.polygon(sc([(108, 26), (112, 18), (116, 26)]), fill=(70, 62, 50, 255), outline=OL)   # the beak's hook
    for ex in (104, 120):
        eye(d, ex, 38, 2.4, iris=(30, 26, 20, 255))
    return im


save_all('Fish_Pit_KelpSeal', kelp_side(), kelp_top())
save_all('Fish_Pit_HarpSeal', harp_side(), harp_top())
save_all('Fish_Pit_LeopardSeal', leopard_side(), leopard_top())
save_all('Fish_Pit_Archelon', archelon_side(), archelon_top())
print('ok')
