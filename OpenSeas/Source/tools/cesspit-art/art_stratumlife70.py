# (The sponges' creature is a glass lizardfish since redraw 589, drawn by art_redraw589.py; tripod_* are no longer used.)
# The stratum's new life, LXX (PitStratumLifeLXX.cs): four night creatures for the fifth layer's natural places.
# The snipe eel of the dark (a ribbon of a bronze eel, thin as a bootlace and as long as a rope, its bird's-beak jaws
# curving apart at the tips, a thread for a tail), the ribbonfish of the curtain (a long silver ribbon of a fish,
# deep at the head and running down to a thread, with a crimson fin the whole length of its back, a crest of long red
# rays streaming off its head and its tail fin turned straight up), the methane ice worm of the brine lake (a fat pink bristle worm the length of a hand, in rings,
# with a paddle foot on every ring fringed in golden bristles, that lives in burrows in the methane ice) and the
# tripodfish of the sponges (a dark lizardfish that stands on three long stilts of fin ray, with its long pectoral
# rays held forward over its head like feelers).
#   python art_stratumlife70.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def glow(im, pts_cols, blur, clip=None):
    g = new(); gd = ImageDraw.Draw(g)
    for box, col in pts_cols: gd.ellipse(sc(box), fill=col)
    g = g.filter(ImageFilter.GaussianBlur(blur * S))
    im.alpha_composite(clip_to(g, clip) if clip else g)


def oval(cx, cy, rx, ry, a=0.0, n=28):
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + math.cos(t) * rx * ca - math.sin(t) * ry * sa, cy + math.cos(t) * rx * sa + math.sin(t) * ry * ca)
            for t in [k * 2 * math.pi / n for k in range(n)]]


def box_of(pts, pad=0):
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return [(min(xs) - pad, min(ys) - pad), (max(xs) + pad, max(ys) + pad)]


# ---------------- the snipe eel
SE, SED, SEL = (150, 104, 60, 255), (86, 56, 30, 255), (206, 164, 110, 255)


def snipe_body(spine, w0):
    ws = [w0 * 0.7, w0, w0, w0 * 0.92, w0 * 0.75, w0 * 0.5, w0 * 0.25, 1.0]
    top, bot = nosed(spine, ws, 0.04)
    if sum(p[1] for p in top) > sum(p[1] for p in bot): top, bot = bot, top
    return top, bot, poly(top, bot)


def beak(d, hx, hy, ang, L, s=1.0):
    # the two long jaws, curving apart at the tips like a snipe's bill crossed with a pair of tongs
    ca, sa = math.cos(ang), math.sin(ang)
    P = lambda u, v: (hx + u * ca - v * sa, hy + u * sa + v * ca)
    for side in (-1, 1):
        pts = [P(-2, side * 2.2 * s)] + [P(L * t, side * (1.4 * s + (t ** 3) * 9 * s)) for t in [k / 10.0 for k in range(1, 11)]]
        d.line(sc(pts), fill=OL, width=lw(3.4 * s))
        d.line(sc(pts), fill=SED, width=lw(1.8 * s))


def snipe_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    # a long lazy S across the water, head to the right
    spine = [(170 - t * 6.4, 92 + math.sin(t / 40.0 * 2 * math.pi * 1.25) * 30 + t * 0.9) for t in range(41)]
    top, bot, body = snipe_body(spine, 7.0)
    # the fins that run the whole length, above and below
    t2, b2 = nosed(spine, [9, 12, 12, 11, 9, 6, 3, 1], 0.04)
    if sum(p[1] for p in t2) > sum(p[1] for p in b2): t2, b2 = b2, t2
    fin = poly(t2[3:], b2[3:])
    d.polygon(sc(fin), fill=SEL[:3] + (120,))
    out = outlined(layer_poly(body, SE), 0.9)
    soft(out, body, [([(20, 60), (200, 120)], SEL[:3] + (120,))], 4)
    st = new(); sd = ImageDraw.Draw(st)
    for i in range(2, 38, 2):   # the row of pale pores along the flank
        x, y = spine[i]; sd.ellipse(sc([(x - 0.9, y - 0.9), (x + 0.9, y + 0.9)]), fill=(232, 210, 170, 255))
    out.alpha_composite(clip_to(st, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the thread of a tail, trailing off
    tx, ty = spine[-1]
    d.line(sc(spline([(tx, ty), (tx - 14, ty + 6), (tx - 26, ty + 2), (tx - 34, ty + 8)], 6)), fill=SED, width=lw(1.0))
    hx, hy = spine[0]
    a = math.atan2(spine[0][1] - spine[2][1], spine[0][0] - spine[2][0])
    beak(d, hx, hy, a, 44)
    ex, ey = spine[1][0] - 1, spine[1][1] - 3.5
    eye(d, ex, ey, 4.0, iris=(30, 24, 16, 255))
    return im


def snipe_top(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(112 + math.sin(t / 40.0 * 2 * math.pi * 1.25) * 24, 30 + t * 4.6) for t in range(41)]
    top, bot, body = snipe_body(spine, 6.0)
    out = outlined(layer_poly(body, SE), 0.9)
    soft(out, body, [([(80, 20), (140, 220)], SEL[:3] + (90,))], 4)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc(spine[3:38]), fill=SED, width=lw(1.2))
    tx, ty = spine[-1]
    d.line(sc(spline([(tx, ty), (tx + 5, ty + 12), (tx - 3, ty + 22)], 6)), fill=SED, width=lw(1.0))
    hx, hy = spine[0]
    a = math.atan2(spine[0][1] - spine[2][1], spine[0][0] - spine[2][0])
    beak(d, hx, hy, a, 34, 0.8)
    for s in (-1, 1): eye(d, spine[1][0] + s * 4, spine[1][1] + 1, 2.8, iris=(30, 24, 16, 255))
    return im


# ---------------- the ribbonfish
RB, RBD, RBL = (206, 214, 226, 255), (130, 140, 160, 255), (250, 252, 255, 255)
RED, REDD = (222, 40, 56, 235), (140, 16, 30, 255)


def ribbon_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    # a long silver ribbon, deep at the head and running down to a thread, in a slow dancing wave
    spine = [(196 - t * 6.6, 110 + math.sin(t / 26.0 * math.pi * 1.6 + 0.4) * 16 * (t / 26.0)) for t in range(27)]
    top, bot, body = body_of(spine, [22, 26, 22, 16, 11, 7, 4, 1.5], 0.12)
    # the crimson dorsal fin the whole length of the back, rayed, with the tall crest over the head
    fin = [top[1]] + [(top[k][0], top[k][1] - 9 - 3 * math.sin(k * 0.35)) for k in range(1, len(top) - 2)] + [top[-3]]
    d.polygon(sc(spline(fin, 4) + top[1:-2][::-1]), fill=RED, outline=REDD)
    for k in range(2, len(top) - 3, 2):
        d.line(sc([top[k], (top[k][0], top[k][1] - 8 - 3 * math.sin(k * 0.35))]), fill=REDD, width=lw(0.7))
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    # the fan of a tail, turned straight up
    d.polygon(sc([(tx + 2, ty), (tx - 6, ty - 30), (tx - 2, ty - 32), (tx + 6, ty - 4)]), fill=RED, outline=REDD)
    for k in range(4): d.line(sc([(tx + 2, ty - 1), (tx - 5 + k * 2.4, ty - 30)]), fill=REDD, width=lw(0.6))
    out = outlined(layer_poly(body, RB), 1.0)
    soft(out, body, [(box_of(top, 3), RBL[:3] + (190,)), (box_of(bot, 3), RBD[:3] + (120,))], 4)
    sp = new(); spd = ImageDraw.Draw(sp)
    for _ in range(26):   # a few dark spots on the silver, as the young have
        k = rnd.randint(3, 16); x, y = spine[k]; y += rnd.uniform(-4, 4); r = rnd.uniform(1.6, 3.2)
        spd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(90, 96, 120, 200))
    out.alpha_composite(clip_to(sp, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the crest of long red rays streaming back off the head
    for k in range(6):
        L = 30 - k * 3
        d.line(sc(spline([(hx - 10 - k * 2, hy - 14), (hx - 16 - k * 4, hy - 26 - k), (hx - 22 - k * 6 - L * 0.5, hy - 30 - k * 2)], 6)), fill=REDD, width=lw(1.8))
        d.line(sc(spline([(hx - 10 - k * 2, hy - 14), (hx - 16 - k * 4, hy - 26 - k), (hx - 22 - k * 6 - L * 0.5, hy - 30 - k * 2)], 6)), fill=RED, width=lw(1.0))
    fan(d, hx - 34, hy + 8, 110, 170, 14, RED, REDD, 6)
    eye(d, hx - 12, hy - 3, 6.2, iris=(30, 36, 60, 255))
    d.arc(sc([(hx - 10, hy + 2), (hx + 2, hy + 12)]), 300, 60, fill=OL, width=lw(1.2))
    return im


def ribbon_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx + math.sin(t / 26.0 * math.pi * 1.6) * 12 * (t / 26.0), 20 + t * 7.0) for t in range(27)]
    tp, bt = nosed(spine, [10, 12, 10, 8, 6, 4, 2, 1], 0.12)
    body = poly(tp, bt)
    for s in (-1, 1): fan(d, cx + s * 6, 52, 0 if s > 0 else 150, 30 if s > 0 else 180, 14, RED, REDD, 6)
    out = outlined(layer_poly(body, RB), 1.0)
    soft(out, body, [([(cx - 10, 20), (cx + 2, 200)], RBL[:3] + (180,))], 4)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc(spine[2:-2]), fill=RED, width=lw(2.4))   # the red fin down the back, seen from above
    for k in range(6):
        d.line(sc([(cx, 28 + k * 2), (cx + (k % 2 * 2 - 1) * (4 + k), 46 + k * 5)]), fill=RED, width=lw(1.2))
    for s in (-1, 1): eye(d, cx + s * 7, 30, 3.6, iris=(30, 36, 60, 255))
    tx, ty = spine[-1]
    d.polygon(sc([(tx, ty), (tx - 8, ty + 10), (tx + 8, ty + 10)]), fill=RED, outline=REDD)
    return im


# ---------------- the methane ice worm
IW, IWD, IWL = (244, 150, 160, 255), (190, 90, 106, 255), (255, 204, 206, 255)
BR = (236, 196, 110, 220)


def iceworm(spine, ws, rnd, top_view):
    im = new(); d = ImageDraw.Draw(im)
    top, bot = nosed(spine, ws, 0.1)
    if sum(p[1] for p in top) > sum(p[1] for p in bot): top, bot = bot, top
    body = poly(top, bot)
    # the paddle feet down both sides, each with a fan of golden bristles
    for i in range(3, len(spine) - 1, 2):
        for edge, sgn in ((top, -1), (bot, 1)):
            if not top_view and sgn < 0 and i % 4: continue
            x, y = edge[i]
            nx, ny = x - spine[i][0], y - spine[i][1]
            L = math.hypot(nx, ny) or 1; nx, ny = nx / L, ny / L
            px, py = x + nx * 6, y + ny * 6
            d.polygon(sc([(x - ny * 2.4, y + nx * 2.4), (px, py), (x + ny * 2.4, y - nx * 2.4)]), fill=IWD, outline=OL)
            for k in range(-2, 3):
                a = math.atan2(ny, nx) + k * 0.22
                d.line(sc([(px, py), (px + math.cos(a) * 9, py + math.sin(a) * 9)]), fill=BR, width=lw(0.6))
    out = outlined(layer_poly(body, IW), 1.0)
    rg = new(); rd = ImageDraw.Draw(rg)
    for i in range(2, len(spine) - 1):   # the rings
        rd.line(sc([top[i], bot[i]]), fill=IWD[:3] + (170,), width=lw(1.0))
    out.alpha_composite(clip_to(rg, body))
    soft(out, body, [(box_of(top, 2), IWL[:3] + (150,))], 4)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = spine[0]
    a = math.atan2(spine[0][1] - spine[1][1], spine[0][0] - spine[1][0])
    for s in (-1, 1):   # the little palps and feelers on the head
        b = a + s * 0.5
        d.line(sc([(hx, hy), (hx + math.cos(b) * 12, hy + math.sin(b) * 12)]), fill=OL, width=lw(2.2))
        d.line(sc([(hx, hy), (hx + math.cos(b) * 11.4, hy + math.sin(b) * 11.4)]), fill=IWL, width=lw(1.2))
        if top_view or s < 0:
            ex, ey = hx - math.cos(a) * 3 + math.cos(a + s * 1.57) * 3, hy - math.sin(a) * 3 + math.sin(a + s * 1.57) * 3
            d.ellipse(sc([(ex - 1, ey - 1), (ex + 1, ey + 1)]), fill=(30, 10, 16, 255))
    return im


def iceworm_side(rnd):
    spine = [(186 - t * 6.4, 112 + math.sin(t / 22.0 * math.pi * 1.6) * 14) for t in range(23)]
    return iceworm(spine, [14, 18, 18, 16, 13, 9], rnd, False)


def iceworm_top(rnd):
    spine = [(112 + math.sin(t / 22.0 * math.pi * 1.4) * 14, 30 + t * 7.4) for t in range(23)]
    return iceworm(spine, [12, 16, 16, 14, 11, 8], rnd, True)


# ---------------- the tripodfish
TP, TPD, TPL = (70, 62, 66, 255), (36, 32, 36, 255), (120, 110, 112, 255)
STILT = (230, 226, 214, 255)


def tripod_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(176 - t * 5.8, 118 + t * 0.2) for t in range(25)]
    top, bot, body = body_of(spine, [22, 26, 24, 20, 15, 10, 7], 0.16)
    # the three stilts: two pelvic rays and the long lower ray of the tail, standing on the sponge floor
    foot = 196
    for x0, x1 in ((128, 132), (124, 120)):
        y0 = at(bot, x0)[1]
        d.line(sc([(x0, y0), (x1, foot)]), fill=OL, width=lw(3.2)); d.line(sc([(x0, y0), (x1, foot)]), fill=STILT, width=lw(1.8))
        d.polygon(sc([(x0 - 6, y0 - 1), (x0 + 6, y0 - 1), (x0 + (x1 - x0) * 0.25, y0 + 18)]), fill=TPD[:3] + (200,), outline=OL)
    tx, ty = spine[-1]
    d.polygon(sc([(tx + 6, ty - 4), (tx - 16, ty - 16), (tx - 10, ty), (tx + 6, ty + 4)]), fill=TPD, outline=OL)
    d.line(sc(spline([(tx + 4, ty + 3), (tx - 10, ty + 30), (tx - 16, ty + 60), (tx - 18, foot)], 8)), fill=OL, width=lw(3.4))
    d.line(sc(spline([(tx + 4, ty + 3), (tx - 10, ty + 30), (tx - 16, ty + 60), (tx - 18, foot)], 8)), fill=STILT, width=lw(2.0))
    # dorsal fin
    d.polygon(sc([(126, at(top, 126)[1] + 2), (118, at(top, 118)[1] - 18), (104, at(top, 104)[1] - 14), (100, at(top, 100)[1] + 2)]), fill=TPD, outline=OL)
    out = outlined(layer_poly(body, TP), 1.0)
    soft(out, body, [([(40, 100), (190, 114)], TPL[:3] + (140,)), ([(40, 124), (190, 140)], TPD[:3] + (140,))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = max(top + bot, key=lambda q: q[0])
    # the long pectoral rays, swept up and forward over the head like feelers
    for k, (dx, dy) in enumerate(((60, -64), (70, -50), (54, -76))):
        pts = spline([(hx - 34, hy - 2), (hx - 18 + dx * 0.3, hy - 14 + dy * 0.5), (hx - 34 + dx, hy + dy)], 8)
        d.line(sc(pts), fill=OL, width=lw(2.2)); d.line(sc(pts), fill=STILT, width=lw(1.1))
    d.polygon(sc([(hx - 40, hy - 2), (hx - 28, hy - 12), (hx - 24, hy + 2)]), fill=TPD, outline=OL)
    d.line(sc([(hx - 6, hy + 4), (hx - 26, hy + 6)]), fill=OL, width=lw(1.3))   # the long mouth
    d.ellipse(sc([(hx - 18, hy - 8), (hx - 12, hy - 2)]), fill=(20, 20, 26, 255))   # the tiny eye
    d.ellipse(sc([(hx - 17, hy - 7), (hx - 15.5, hy - 5.5)]), fill=(200, 200, 210, 255))
    return im


def tripod_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 44 + t * 6.2) for t in range(25)]
    # the long pectoral rays held forward, out past the head on both sides
    for s in (-1, 1):
        for dx in (22, 34, 46):
            pts = spline([(cx + s * 10, 72), (cx + s * dx * 0.6, 40), (cx + s * dx, 6)], 8)
            d.line(sc(pts), fill=OL, width=lw(2.2)); d.line(sc(pts), fill=STILT, width=lw(1.1))
        d.line(sc([(cx + s * 8, 104), (cx + s * 22, 118)]), fill=OL, width=lw(3.2))   # the pelvic stilts, splayed
        d.line(sc([(cx + s * 8, 104), (cx + s * 22, 118)]), fill=STILT, width=lw(1.8))
    d.line(sc([(cx, 190), (cx, 218)]), fill=OL, width=lw(3.4)); d.line(sc([(cx, 190), (cx, 218)]), fill=STILT, width=lw(2.0))
    d.polygon(sc([(cx, 188), (cx - 12, 204), (cx, 200), (cx + 12, 204)]), fill=TPD, outline=OL)
    tp, bt = nosed(spine, [20, 24, 22, 18, 13, 9, 6], 0.16)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, TP), 1.0)
    soft(out, body, [([(cx - 16, 40), (cx + 4, 190)], TPL[:3] + (120,))], 6)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        d.ellipse(sc([(cx + s * 7 - 2, 56), (cx + s * 7 + 2, 60)]), fill=(20, 20, 26, 255))
    return im


save_all('Fish_Pit_SnipeEel', snipe_side(random.Random(7001)), snipe_top(random.Random(7001)))
save_all('Fish_Pit_Ribbonfish', ribbon_side(random.Random(7002)), ribbon_top(random.Random(7002)))
save_all('Fish_Pit_IceWorm', iceworm_side(random.Random(7003)), iceworm_top(random.Random(7003)))
# the tripodfish was a second one (the hollow moon's): it is a glass lizardfish since redraw 589 (art_redraw589.py)
