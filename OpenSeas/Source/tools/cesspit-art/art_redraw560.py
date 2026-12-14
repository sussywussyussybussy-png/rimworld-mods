# Redraw 560: three creatures that were still drawn as land animals, marinified. The cobble crab of the drowned city
# (was a plain grey guineafowl on two legs: now a round crab whose domed shell is set like worn paving, slate stones
# with white between, with the guineafowl's bony casque on its brow, blue gill-wattles under its eyes, little claws,
# swimming paddles for its last legs and a fan of tail fin behind), the rain pitohui of the drowned sky (was a plain grey
# songbird: now a fish-bird, a rain-grey fish with a black hood and a short songbird's bill, broad black wing fins with
# rays, a forked tail, and the poison of its feathers become a jelly's stinging threads trailing pale blue under its
# wings) and the gargoyle ray of the drowned city (was a stick-thin lizard with a long tail: now a carved stone ray, a
# broad diamond of wing with the ribs of a flying lizard showing through it, a horned lizard's head out in front, cracks
# and lichen on its back, and a whip of a tail ending in a stone fin).
#   python art_redraw560.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def ell(cx, cy, rx, ry, n=80, a0=0.0, a1=2 * math.pi):
    return [(cx + math.cos(a0 + (a1 - a0) * i / n) * rx, cy + math.sin(a0 + (a1 - a0) * i / n) * ry) for i in range(n + 1)]


def layer_poly(pts, col):
    l = new(); ImageDraw.Draw(l).polygon(sc(pts), fill=col); return l


def lw(w): return max(1, int(w * S))


def at(line, x): return min(line, key=lambda q: abs(q[0] - x))


# ---------------- the cobble crab
SL, SLD, SLL, MORT = (104, 110, 120, 255), (66, 70, 80, 255), (150, 156, 164, 255), (222, 224, 220, 255)
CAS, CASD = (206, 176, 120, 255), (150, 120, 76, 255)
WAT = (76, 140, 210, 255)


def cobbles(shape, rnd, x0, x1, y0, y1, w=13, h=9):
    """Paving: rows of rounded stones in slate shades, offset row by row, on white mortar, clipped to the shape."""
    l = new(); d = ImageDraw.Draw(l)
    d.rectangle(sc([(x0, y0), (x1, y1)]), fill=MORT)
    row = 0
    y = y0
    while y < y1:
        x = x0 - (w / 2 if row % 2 else 0) - rnd.uniform(0, 3)
        while x < x1:
            ww = w * rnd.uniform(0.8, 1.2)
            c = rnd.choice(((96, 102, 112), (110, 116, 126), (88, 92, 102), (120, 124, 132), (102, 106, 118)))
            sx, sy = x + ww / 2 + rnd.uniform(-1, 1), y + h / 2 + rnd.uniform(-0.8, 0.8)
            rx, ry = ww / 2 - 1.1, h / 2 - 1.0
            ph = rnd.uniform(0, 6.28); ww2 = rnd.uniform(0.06, 0.16)
            st = [(sx + math.cos(a) * rx * (1 + ww2 * math.sin(3 * a + ph)), sy + math.sin(a) * ry * (1 + ww2 * math.cos(2 * a + ph))) for a in [i * 6.2832 / 28 for i in range(28)]]
            d.polygon(sc(st), fill=c + (255,))
            d.arc(sc([(sx - rx * 0.7, sy - ry * 0.8), (sx + rx * 0.7, sy + ry * 0.5)]), 200, 320, fill=(150, 156, 166, 255), width=lw(0.8))
            if rnd.random() < 0.35:
                fx, fy = sx + rnd.uniform(-rx * 0.5, rx * 0.5), sy + rnd.uniform(-ry * 0.4, ry * 0.4)
                d.ellipse(sc([(fx - 0.9, fy - 0.9), (fx + 0.9, fy + 0.9)]), fill=MORT)
            x += ww
        y += h; row += 1
    return clip_to(l, shape)


def crab_leg(d, base, knee, foot, col, w=3.2, paddle=False):
    d.line(sc([base, knee]), fill=OL, width=lw(w + 1.6)); d.line(sc([knee, foot]), fill=OL, width=lw(w + 1.2))
    d.line(sc([base, knee]), fill=col, width=lw(w)); d.line(sc([knee, foot]), fill=col, width=lw(w - 0.6))
    if paddle:
        ang = math.atan2(foot[1] - knee[1], foot[0] - knee[0])
        px, py = foot[0] + math.cos(ang) * 4, foot[1] + math.sin(ang) * 4
        pts = ell(px, py, 6.5, 3.6, 30)
        ca, sa = math.cos(ang), math.sin(ang)
        pts = [(px + (x - px) * ca - (y - py) * sa, py + (x - px) * sa + (y - py) * ca) for (x, y) in pts]
        d.polygon(sc(pts), fill=col, outline=OL)
        d.line(sc([(px - ca * 5, py - sa * 5), (px + ca * 5, py + sa * 5)]), fill=SLL, width=lw(0.8))
    else:
        d.ellipse(sc([(foot[0] - 1.4, foot[1] - 1.4), (foot[0] + 1.4, foot[1] + 1.4)]), fill=SLL)


def tail_fan(d, root, tips, col, ray, dots=None):
    d.polygon(sc([root] + tips + [root]), fill=col, outline=OL)
    for t in tips[1:-1:2]: d.line(sc([root, t]), fill=ray, width=lw(0.9))
    if dots:
        for (x, y) in dots: d.ellipse(sc([(x - 1.1, y - 1.1), (x + 1.1, y + 1.1)]), fill=MORT)


def claw(d, x, y, s, col, flip=1):
    # a little pincer: a fat hand and two fingers
    hand = ell(x, y, 6 * s, 4.2 * s, 30)
    d.polygon(sc(hand), fill=col, outline=OL)
    d.polygon(sc([(x + 4 * s * flip, y - 3 * s), (x + 12 * s * flip, y - 4.5 * s), (x + 5 * s * flip, y - 0.5 * s)]), fill=col, outline=OL)
    d.polygon(sc([(x + 4 * s * flip, y + 1 * s), (x + 11 * s * flip, y + 2.5 * s), (x + 4 * s * flip, y + 3.5 * s)]), fill=SLD, outline=OL)


def cobble_side(rnd):
    cx, cy = 108, 116
    dome = ell(cx, cy, 52, 38, 80, math.pi, 2 * math.pi) + ell(cx, cy, 52, 9, 40, 0, math.pi)
    im = new()
    back = new(); bd = ImageDraw.Draw(back)
    # the far legs, darker, and the tail fan behind
    LEGS = (((cx - 40, cy + 4), (cx - 62, cy + 2), (cx - 76, cy + 16)), ((cx - 22, cy + 6), (cx - 42, cy + 18), (cx - 50, cy + 40)),
            ((cx - 2, cy + 8), (cx - 6, cy + 26), (cx - 14, cy + 44)), ((cx + 18, cy + 8), (cx + 34, cy + 22), (cx + 42, cy + 42)))
    for k, (b0, k0, f0) in enumerate(LEGS):
        o = 9
        crab_leg(bd, (b0[0] + o, b0[1] - 4), (k0[0] + o, k0[1] - 5), (f0[0] + o, f0[1] - 6), SLD, 3.4, paddle=(k == 0))
    tail_fan(bd, (cx - 46, cy - 6), [(cx - 70, cy - 30), (cx - 80, cy - 20), (cx - 84, cy - 6), (cx - 80, cy + 8), (cx - 70, cy + 18)],
             (120, 128, 140, 235), SLD, dots=[(cx - 72, cy - 16), (cx - 76, cy - 4), (cx - 70, cy + 6)])
    # a low dorsal frill along the back of the shell
    bd.polygon(sc(spline([(cx - 40, cy - 22), (cx - 32, cy - 38), (cx - 14, cy - 42), (cx, cy - 38)], 10) + [(cx - 4, cy - 30), (cx - 30, cy - 18)]), fill=(120, 128, 140, 230), outline=OL)
    im.alpha_composite(back)
    # the shell
    sh = layer_poly(dome, SL)
    im.alpha_composite(outlined(sh, 1.0))
    im.alpha_composite(cobbles(dome, rnd, cx - 54, cx + 54, cy - 40, cy + 10))
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(cx - 30, cy - 46), (cx + 30, cy - 18)]), fill=(255, 255, 255, 70))
    gd.rectangle(sc([(cx - 56, cy - 2), (cx + 56, cy + 12)]), fill=(20, 24, 30, 110))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(6 * S)), dome))
    d = ImageDraw.Draw(im)
    d.line(sc(ell(cx, cy, 52, 9, 40, 0, math.pi)), fill=OL, width=lw(1.0))
    # the near legs, the last a swimming paddle
    for k, (b0, k0, f0) in enumerate(LEGS):
        crab_leg(d, b0, k0, f0, SL, 4.2, paddle=(k == 0))
        d.ellipse(sc([(k0[0] - 2.2, k0[1] - 2.2), (k0[0] + 2.2, k0[1] + 2.2)]), fill=SLL, outline=OL)
    # the claws in front
    crab_leg(d, (cx + 40, cy + 2), (cx + 54, cy + 14), (cx + 60, cy + 10), SL, 4.4)
    claw(d, cx + 64, cy + 8, 1.6, SL)
    # the bony casque on its brow
    cas = ell(cx + 36, cy - 34, 9, 11, 40, math.pi * 0.9, math.pi * 2.1)
    d.polygon(sc(cas), fill=CAS, outline=OL)
    d.arc(sc([(cx + 30, cy - 42), (cx + 40, cy - 30)]), 200, 300, fill=(240, 220, 170, 255), width=lw(1.2))
    # the eyes on short stalks, and the blue gill-wattles under them
    for (ex, ey, r) in ((cx + 48, cy - 22, 4.4), (cx + 55, cy - 18, 4.0)):
        d.line(sc([(ex - 3, ey + 7), (ex, ey)]), fill=OL, width=lw(2.8)); d.line(sc([(ex - 3, ey + 7), (ex, ey)]), fill=SL, width=lw(1.8))
        eye(d, ex, ey, r, iris=(150, 40, 30, 255))
    for (wx, wy) in ((cx + 46, cy - 2), (cx + 52, cy + 1)):
        fr = [(wx, wy)] + [(wx + 3 * math.sin(i * 1.3), wy + 2 + i * 1.6) for i in range(6)] + [(wx - 4, wy + 8)]
        d.polygon(sc(fr), fill=WAT, outline=OL)
        d.line(sc([(wx - 1, wy + 2), (wx - 1, wy + 7)]), fill=(150, 196, 240, 255), width=lw(0.8))
    # the beak-like mouthparts
    d.polygon(sc([(cx + 50, cy - 4), (cx + 60, cy - 2), (cx + 50, cy + 2)]), fill=CAS, outline=OL)
    return im


def cobble_top(rnd):
    cx, cy = 112, 112
    shell = ell(cx, cy, 46, 42, 90)
    im = new()
    back = new(); bd = ImageDraw.Draw(back)
    tail_fan(bd, (cx, cy + 34), [(cx - 22, cy + 68), (cx - 12, cy + 76), (cx, cy + 78), (cx + 12, cy + 76), (cx + 22, cy + 68)],
             (120, 128, 140, 235), SLD, dots=[(cx - 10, cy + 66), (cx, cy + 70), (cx + 10, cy + 66)])
    for s in (-1, 1):
        for k in range(4):
            by = cy - 14 + k * 14
            paddle = (k == 3)
            crab_leg(bd, (cx + s * 36, by), (cx + s * 58, by + 2 + k * 3), (cx + s * 70, by + 14 + k * 6), SL, 3.2, paddle)
    im.alpha_composite(back)
    im.alpha_composite(outlined(layer_poly(shell, SL), 1.0))
    im.alpha_composite(cobbles(shell, rnd, cx - 48, cx + 48, cy - 44, cy + 44, 12, 9))
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(cx - 50, cy - 46), (cx + 50, cy + 46)]), outline=(20, 24, 30, 140), width=int(10 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(5 * S)), shell))
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        crab_leg(d, (cx + s * 26, cy - 30), (cx + s * 40, cy - 46), (cx + s * 34, cy - 56), SL, 4.2)
        claw(d, cx + s * 30, cy - 62, 1.5, SL, flip=s)
        ex = cx + s * 12
        d.line(sc([(ex, cy - 38), (ex + s * 2, cy - 48)]), fill=OL, width=lw(2.6))
        eye(d, ex + s * 2, cy - 49, 3.0, iris=(150, 40, 30, 255))
        d.polygon(sc([(cx + s * 18, cy - 38), (cx + s * 26, cy - 40), (cx + s * 22, cy - 32)]), fill=WAT, outline=OL)
    cas = ell(cx, cy - 32, 7, 11, 40)
    d.polygon(sc(cas), fill=CAS, outline=OL)
    d.line(sc([(cx, cy - 40), (cx, cy - 24)]), fill=CASD, width=lw(1.2))
    return im


# ---------------- the rain pitohui
RN, RND, RNL, HOOD = (146, 156, 170, 255), (96, 104, 118, 255), (204, 212, 222, 255), (26, 28, 34, 255)
STING = (150, 205, 255)


def threads(im, roots, rnd, length, droop, col):
    g = new(); gd = ImageDraw.Draw(g)
    l = new(); ld = ImageDraw.Draw(l)
    for (x, y) in roots:
        L = length * rnd.uniform(0.75, 1.15)
        ph = rnd.uniform(0, 6.28)
        pts = [(x - t * L / 20.0, y + droop * (t / 20.0) ** 1.4 + 3.2 * math.sin(ph + t * 0.38)) for t in range(21)]
        gd.line(sc(pts), fill=col + (150,), width=lw(3.4))
        ld.line(sc(pts), fill=col + (255,), width=lw(1.0))
        for t in range(4, 21, 4):
            px, py = pts[t]
            ld.ellipse(sc([(px - 0.9, py - 0.9), (px + 0.9, py + 0.9)]), fill=(235, 245, 255, 255))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(2.2 * S)))
    im.alpha_composite(l)


def pitohui_side(rnd):
    spine = [(178 - t * 4.6, 108 + 2 * math.sin(t / 25.0 * math.pi)) for t in range(26)]
    ws = [22, 30, 30, 26, 20, 13, 8, 5]
    top, bot = nosed(spine, ws, 0.1)
    if sum(p[1] for p in top) > sum(p[1] for p in bot): top, bot = bot, top
    body = poly(top, bot)
    tx, ty = spine[-1]
    im = new()
    # the stinging threads first, trailing back under it
    roots = [(132 - k * 7, at(bot, 132 - k * 7)[1] - 2) for k in range(6)]
    threads(im, roots, rnd, 74, 26, STING)
    back = new(); bd = ImageDraw.Draw(back)
    # the forked tail
    cau = [(tx + 6, ty - 3), (tx - 22, ty - 24), (tx - 26, ty - 22), (tx - 12, ty), (tx - 26, ty + 22), (tx - 22, ty + 24), (tx + 6, ty + 3)]
    bd.polygon(sc(cau), fill=HOOD)
    # the far wing fin, raised
    bd.polygon(sc([(140, 98), (104, 52), (96, 56), (112, 100)]), fill=(40, 42, 50, 255))
    # the dorsal
    d0 = at(top, 108)
    bd.polygon(sc([(d0[0] + 6, d0[1] + 2), (d0[0] - 6, d0[1] - 12), (d0[0] - 16, d0[1] - 9), (d0[0] - 14, d0[1] + 2)]), fill=(60, 64, 74, 255))
    im.alpha_composite(outlined(back, 0.9))
    for k in range(5):
        bx = tx - 6
        ImageDraw.Draw(im).line(sc([(tx + 2, ty), (tx - 24, ty - 22 + k * 11)]), fill=(70, 74, 86, 255), width=lw(0.8))
    b = layer_poly(body, RN)
    out = outlined(b, 1.0)
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.line(sc(top), fill=RND, width=int(11 * S)); sd.line(sc(bot), fill=RNL, width=int(11 * S))
    out.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(5 * S)), body))
    # scales, faint
    sl = new(); sld = ImageDraw.Draw(sl)
    for x in range(64, 150, 6):
        for y in range(80, 136, 5):
            o = 3 if (x // 6) % 2 else 0
            sld.arc(sc([(x - 3, y + o - 3), (x + 3, y + o + 3)]), 270, 90, fill=(118, 128, 142, 200), width=lw(0.6))
    out.alpha_composite(clip_to(sl, body))
    # the black hood over the head
    hood = new(); ImageDraw.Draw(hood).polygon(sc([(146, 70), (200, 70), (200, 112), (174, 116), (156, 108), (148, 94)]), fill=HOOD)
    out.alpha_composite(clip_to(hood, body))
    # the pale blue sheen
    gl = new(); ImageDraw.Draw(gl).line(sc(spline([(70, 100), (110, 96), (150, 100)], 8)), fill=STING + (140,), width=int(5 * S))
    out.alpha_composite(clip_to(gl.filter(ImageFilter.GaussianBlur(3 * S)), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the short songbird's bill
    nose = spine[0]
    d.polygon(sc([(nose[0] - 6, nose[1] - 4), (nose[0] + 12, nose[1] + 1), (nose[0] - 6, nose[1] + 4)]), fill=HOOD, outline=OL)
    d.line(sc([(nose[0] - 5, nose[1] + 0.6), (nose[0] + 8, nose[1] + 1)]), fill=(70, 72, 80, 255), width=lw(0.7))
    # the red eye
    eye(d, 166, 102, 3.6, iris=(190, 30, 30, 255))
    # gill line
    d.line(sc(spline([(152, 96), (149, 106), (151, 116)], 6)), fill=(60, 62, 70, 255), width=lw(1.0))
    # the near wing fin, black, rayed, swept up and back
    wing = [(150, 108), (126, 60), (112, 52), (104, 58), (116, 92), (128, 112)]
    d.polygon(sc(wing), fill=(34, 36, 44, 255), outline=OL)
    for k in range(5):
        tip = spline([(126, 60), (112, 52), (104, 58), (116, 92)], 5)[k * 3 if k * 3 < 16 else 15]
        d.line(sc([(146, 108), tip]), fill=(84, 88, 104, 255), width=lw(0.8))
    d.line(sc([(126, 60), (112, 52), (104, 58)]), fill=STING + (255,), width=lw(1.0))
    return im


def pitohui_top(rnd):
    cx = 112
    spine = [(cx, 40 + t * 5.2) for t in range(27)]
    ws = [26, 30, 26, 20, 14, 9, 6, 4]
    top, bot = nosed(spine, ws, 0.1)
    body = poly(top, bot)
    im = new()
    for s in (-1, 1):
        roots = [(cx + s * (10 + k * 3), 96 + k * 4) for k in range(5)]
        g = new(); gd = ImageDraw.Draw(g); l = new(); ld = ImageDraw.Draw(l)
        for (x, y) in roots:
            L = rnd.uniform(56, 80); ph = rnd.uniform(0, 6.28)
            pts = [(x + s * (6 * (t / 20.0)) + 3.0 * math.sin(ph + t * 0.38), y + t * L / 20.0) for t in range(21)]
            gd.line(sc(pts), fill=STING + (150,), width=lw(3.4)); ld.line(sc(pts), fill=STING + (255,), width=lw(1.0))
        im.alpha_composite(g.filter(ImageFilter.GaussianBlur(2.2 * S))); im.alpha_composite(l)
    back = new(); bd = ImageDraw.Draw(back)
    for s in (-1, 1):
        bd.polygon(sc([(cx + s * 10, 74), (cx + s * 62, 60), (cx + s * 72, 70), (cx + s * 56, 92), (cx + s * 12, 104)]), fill=(34, 36, 44, 255))
    tl = spine[-1]
    bd.polygon(sc([(cx - 3, tl[1] - 4), (cx - 20, tl[1] + 22), (cx - 15, tl[1] + 24), (cx, tl[1] + 8), (cx + 15, tl[1] + 24), (cx + 20, tl[1] + 22), (cx + 3, tl[1] - 4)]), fill=HOOD)
    im.alpha_composite(outlined(back, 0.9))
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        for k in range(5):
            d.line(sc([(cx + s * 12, 86), (cx + s * (60 + k * 2), 62 + k * 7)]), fill=(84, 88, 104, 255), width=lw(0.8))
        d.line(sc([(cx + s * 62, 60), (cx + s * 72, 70)]), fill=STING + (255,), width=lw(1.0))
    b = layer_poly(body, RN)
    out = outlined(b, 1.0)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc([(cx, 50), (cx, 170)]), fill=RND, width=int(8 * S))
    gd.rectangle(sc([(cx - 30, 20), (cx + 30, 62)]), fill=HOOD)
    out.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(2 * S)), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 4, 42), (cx, 26), (cx + 4, 42)]), fill=HOOD, outline=OL)
    for s in (-1, 1): eye(d, cx + s * 10, 50, 3.0, iris=(190, 30, 30, 255))
    return im


# ---------------- the gargoyle ray
ST, STD, STL = (138, 140, 134, 255), (92, 94, 90, 255), (182, 184, 176, 255)
LICH = ((176, 180, 92), (202, 150, 70), (150, 170, 110))


def gargoyle_top(rnd):
    cx = 112
    # the disc: a broad diamond of wing, the leading edges bowed forward, the trailing edges hollowed
    right = spline([(cx + 10, 58), (cx + 46, 70), (cx + 84, 104), (cx + 90, 112), (cx + 62, 122), (cx + 30, 136), (cx + 12, 150)], 14)
    left = [(2 * cx - x, y) for (x, y) in right]
    disc = right + list(reversed(left))
    im = new()
    # the whip of a tail with its stone fin, under the disc
    tail = spline([(cx, 140), (cx + 2, 170), (cx - 3, 196), (cx + 2, 220)], 14)
    t = new(); td = ImageDraw.Draw(t)
    td.line(sc(tail), fill=ST, width=lw(5)); td.line(sc(tail[-8:]), fill=ST, width=lw(3))
    td.polygon(sc([(cx - 1, 192), (cx - 12, 202), (cx - 10, 214), (cx, 210)]), fill=STD)
    td.polygon(sc([(cx + 2, 192), (cx + 12, 200), (cx + 11, 212), (cx + 2, 210)]), fill=STD)
    for k in range(5): td.ellipse(sc([(cx - 1.4, 156 + k * 6), (cx + 1.4, 159 + k * 6)]), fill=STL)
    im.alpha_composite(outlined(t, 0.9))
    # the pelvic lobes
    pl = new()
    for s in (-1, 1): ImageDraw.Draw(pl).polygon(sc([(cx + s * 8, 136), (cx + s * 24, 140), (cx + s * 18, 154), (cx + s * 6, 150)]), fill=STD)
    im.alpha_composite(outlined(pl, 0.9))
    out = outlined(layer_poly(disc, ST), 1.0)
    # stone shading: lighter along the middle, dark rim
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc(disc), outline=STD, width=int(8 * S))
    gd.line(sc([(cx, 60), (cx, 146)]), fill=STL, width=int(16 * S))
    out.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(5 * S)), disc))
    # the flying lizard's ribs showing through the wings, raised and lighter, with dark grooves between
    rb = new(); rd = ImageDraw.Draw(rb)
    for s in (-1, 1):
        for k in range(5):
            a = -0.55 + k * 0.28
            ex, ey = cx + s * math.cos(a) * 86, 100 + math.sin(a) * 40
            rd.line(sc([(cx + s * 12, 92 + k * 6), (ex, ey)]), fill=(160, 162, 154, 255), width=lw(2.2))
            rd.line(sc([(cx + s * 12, 95 + k * 6), (ex, ey + 2.6)]), fill=STD, width=lw(0.9))
    out.alpha_composite(clip_to(rb, disc))
    # cracks, as in old carved stone
    cr = new(); cd = ImageDraw.Draw(cr)
    for _ in range(6):
        x, y = rnd.uniform(cx - 60, cx + 60), rnd.uniform(80, 128)
        pts = [(x, y)]
        for i in range(4):
            x += rnd.uniform(-7, 7); y += rnd.uniform(3, 7); pts.append((x, y))
        cd.line(sc(pts), fill=(54, 56, 54, 255), width=lw(0.9))
    # lichen
    for _ in range(26):
        x, y = rnd.uniform(cx - 70, cx + 70), rnd.uniform(70, 140)
        r = rnd.uniform(1.4, 3.6)
        cd.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=rnd.choice(LICH) + (230,))
    out.alpha_composite(clip_to(cr, disc))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the horned lizard's head out in front of the disc
    head = spline([(cx - 12, 70), (cx - 13, 52), (cx - 8, 38), (cx, 32), (cx + 8, 38), (cx + 13, 52), (cx + 12, 70)], 12)
    d.polygon(sc(head), fill=ST, outline=OL)
    d.line(sc([(cx, 36), (cx, 66)]), fill=STL, width=lw(2))
    for s in (-1, 1):
        d.polygon(sc([(cx + s * 7, 48), (cx + s * 16, 36), (cx + s * 18, 34), (cx + s * 11, 50)]), fill=STL, outline=OL)    # the little horns
        eye(d, cx + s * 9, 52, 2.6, iris=(210, 150, 40, 255))
        d.ellipse(sc([(cx + s * 9 - 1.8, 59), (cx + s * 9 + 1.8, 63)]), fill=OL)    # the spiracles behind the eyes
        d.ellipse(sc([(cx + s * 3 - 0.8, 36), (cx + s * 3 + 0.8, 38)]), fill=OL)    # nostrils
    return im


def gargoyle_side(rnd):
    # a banking ray, seen from above and to the side: the top view turned to face right and foreshortened
    top = gargoyle_top(rnd)
    turned = top.rotate(-90, resample=Image.BICUBIC, expand=False)
    w, h = turned.size
    squat = turned.resize((w, int(h * 0.62)), Image.LANCZOS)
    out = new()
    out.alpha_composite(squat, (0, int(h * 0.19)))
    # a shadow of the near wing's underside showing at its edge
    return out


save_all('Fish_Pit_CobbleCrab', cobble_side(random.Random(5601)), cobble_top(random.Random(5601)))
save_all('Fish_Pit_RainJelly', pitohui_side(random.Random(5602)), pitohui_top(random.Random(5602)))
save_all('Fish_Pit_GargoyleRay', gargoyle_side(random.Random(5603)), gargoyle_top(random.Random(5603)))
print('ok')
