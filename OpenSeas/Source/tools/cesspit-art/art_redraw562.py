# Redraw 562: three creatures whose marinified drawings were still a fish body with a bird's head stuck on the front.
# The bone giant petrel of the leviathan's road (now a heavy petrel-fish: a deep bone-white body flecked grey, a massive
# hooked bill with the petrel's nostril tube on top, long stiff albatross wing-fins held out, pink webbed paddles
# under it and a forked tail), the wreck potoo of the wreck field (now a frogfish of a thing grown to look like a
# snapped spar: ash-grey wood grain, splintered fin edges, a gape as wide as its head with gill frills in it, and two
# huge cold blue eyes) and the pearl oystercatcher of the pearl beds (now a stocky black-backed fish with a pearly
# nacre belly, the oystercatcher's long chisel bill in orange-red with a pearl held in it, a red eye ring and black
# wing-fins with the white wing bar).
#   python art_redraw562.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def layer_poly(pts, col):
    l = new(); ImageDraw.Draw(l).polygon(sc(pts), fill=col); return l


def lw(w): return max(1, int(w * S))


def at(line, x): return min(line, key=lambda q: abs(q[0] - x))


def body_of(spine, ws, nose=0.12):
    top, bot = nosed(spine, ws, nose)
    if sum(p[1] for p in top) > sum(p[1] for p in bot): top, bot = bot, top
    return top, bot, poly(top, bot)


def shaded(body, top, bot, col, dark, light, blur=5):
    out = outlined(layer_poly(body, col), 1.0)
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.line(sc(top), fill=dark, width=int(11 * S)); sd.line(sc(bot), fill=light, width=int(11 * S))
    out.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(blur * S)), body))
    return out


def flecks(out, body, rnd, n, cols, box, rmin=0.8, rmax=2.0):
    l = new(); d = ImageDraw.Draw(l)
    x0, y0, x1, y1 = box
    for _ in range(n):
        x, y, r = rnd.uniform(x0, x1), rnd.uniform(y0, y1), rnd.uniform(rmin, rmax)
        d.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=rnd.choice(cols))
    out.alpha_composite(clip_to(l, body))


# ---------------- the bone giant petrel
BN, BND, BNL = (226, 222, 210, 255), (150, 146, 136, 255), (246, 244, 238, 255)
BILL, BILLD = (214, 196, 140, 255), (150, 128, 80, 255)
WEB = (206, 160, 150, 255)


def petrel_side(rnd):
    spine = [(170 - t * 4.8, 114 + 3 * math.sin(t / 25.0 * math.pi)) for t in range(26)]
    ws = [34, 46, 48, 44, 34, 22, 12, 7]
    top, bot, body = body_of(spine, ws, 0.14)
    tx, ty = spine[-1]
    im = new()
    back = new(); bd = ImageDraw.Draw(back)
    bd.polygon(sc([(tx + 6, ty - 4), (tx - 26, ty - 26), (tx - 30, ty - 22), (tx - 14, ty), (tx - 30, ty + 22), (tx - 26, ty + 26), (tx + 6, ty + 4)]), fill=BND)   # the forked tail
    bd.polygon(sc([(124, 96), (60, 70), (20, 64), (18, 70), (64, 84), (110, 104)]), fill=(120, 116, 108, 255))                    # the far wing-fin, long and stiff
    for (x, k) in ((112, 0), (96, 1)):                                                                                            # the webbed paddles, far one darker
        bd.line(sc([(x, 134), (x - 4 + k * 2, 150)]), fill=WEB if k else (170, 130, 122, 255), width=lw(3))
        bd.polygon(sc([(x - 4 + k * 2, 148), (x - 14 + k * 2, 158), (x + 8 + k * 2, 158)]), fill=WEB if k else (170, 130, 122, 255))
    im.alpha_composite(outlined(back, 0.9))
    d = ImageDraw.Draw(im)
    for k in range(5):
        d.line(sc([(tx + 2, ty), (tx - 28, ty - 24 + k * 12)]), fill=(120, 116, 106, 255), width=lw(0.8))
    out = shaded(body, top, bot, BN, BND, BNL)
    flecks(out, body, rnd, 120, [(150, 146, 138, 230), (120, 116, 110, 220), (180, 176, 168, 230)], (40, 80, 170, 140))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for k in range(3):                                                                                                            # gill slits behind the head
        d.line(sc(spline([(146 - k * 4, 102), (143 - k * 4, 112), (145 - k * 4, 122)], 6)), fill=BND, width=lw(1.0))
    # the massive hooked bill, with the nostril tube along the top
    nx, ny = spine[0]
    bill = [(nx - 8, ny - 9), (nx + 18, ny - 7), (nx + 30, ny - 4), (nx + 34, ny + 2), (nx + 30, ny + 6), (nx + 28, ny + 2), (nx + 16, ny + 4), (nx - 6, ny + 6)]
    d.polygon(sc(spline(bill, 4)), fill=BILL, outline=OL)
    d.line(sc([(nx - 6, ny), (nx + 26, ny + 1)]), fill=BILLD, width=lw(1.0))
    d.polygon(sc([(nx - 4, ny - 10), (nx + 14, ny - 9), (nx + 14, ny - 5), (nx - 4, ny - 5)]), fill=(200, 180, 120, 255), outline=OL)   # the tube
    d.ellipse(sc([(nx + 11, ny - 9), (nx + 15, ny - 6)]), fill=(40, 30, 20, 255))
    d.polygon(sc([(nx + 28, ny - 4), (nx + 34, ny + 2), (nx + 30, ny + 6)]), fill=(240, 220, 160, 255), outline=OL)              # the hook's pale tip
    eye(d, nx - 12, ny - 6, 3.4, iris=(40, 30, 20, 255))
    d.arc(sc([(nx - 17, ny - 12), (nx - 7, ny - 4)]), 200, 340, fill=BND, width=lw(1.2))                                        # the heavy brow
    # the near wing-fin: long, narrow and stiff, held out like an albatross's, rayed
    wing = [(136, 106), (80, 80), (30, 72), (24, 78), (36, 84), (84, 98), (126, 114)]
    d.polygon(sc(wing), fill=(196, 192, 180, 255), outline=OL)
    for k in range(7):
        t = k / 6.0
        tip = (30 + (80 - 30) * t * 0.8, 72 + (80 - 72) * t * 0.8 + 6)
        d.line(sc([(132, 108), tip]), fill=(150, 146, 136, 255), width=lw(0.7))
    d.line(sc([(80, 80), (30, 72), (24, 78)]), fill=(110, 106, 98, 255), width=lw(1.4))                                         # the dark leading edge
    return im


def petrel_top(rnd):
    cx = 112
    spine = [(cx, 46 + t * 5.0) for t in range(27)]
    ws = [30, 44, 46, 40, 30, 20, 11, 6]
    top, bot = nosed(spine, ws, 0.12)
    body = poly(top, bot)
    im = new()
    back = new(); bd = ImageDraw.Draw(back)
    for s in (-1, 1):
        bd.polygon(sc([(cx + s * 14, 84), (cx + s * 64, 92), (cx + s * 106, 98), (cx + s * 108, 104), (cx + s * 64, 106), (cx + s * 16, 108)]), fill=(196, 192, 180, 255))
    tl = spine[-1]
    bd.polygon(sc([(cx - 3, tl[1] - 4), (cx - 22, tl[1] + 24), (cx - 16, tl[1] + 26), (cx, tl[1] + 8), (cx + 16, tl[1] + 26), (cx + 22, tl[1] + 24), (cx + 3, tl[1] - 4)]), fill=BND)
    im.alpha_composite(outlined(back, 0.9))
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        for k in range(6):
            d.line(sc([(cx + s * 16, 96), (cx + s * (40 + k * 12), 104 - k * 1.2)]), fill=(150, 146, 136, 255), width=lw(0.7))
        d.line(sc([(cx + s * 14, 84), (cx + s * 64, 92), (cx + s * 106, 98)]), fill=(110, 106, 98, 255), width=lw(1.4))
    out = outlined(layer_poly(body, BN), 1.0)
    g = new(); ImageDraw.Draw(g).line(sc([(cx, 56), (cx, 176)]), fill=BND, width=int(9 * S))
    out.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(4 * S)), body))
    flecks(out, body, rnd, 90, [(150, 146, 138, 230), (120, 116, 110, 220)], (cx - 24, 50, cx + 24, 180))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(cx - 7, 50), (cx - 5, 30), (cx, 20), (cx + 5, 30), (cx + 7, 50)], 4)), fill=BILL, outline=OL)
    d.rectangle(sc([(cx - 2.4, 30), (cx + 2.4, 46)]), fill=(200, 180, 120, 255), outline=OL)
    d.ellipse(sc([(cx - 2, 22), (cx + 2, 27)]), fill=(240, 220, 160, 255))
    for s in (-1, 1): eye(d, cx + s * 13, 58, 3.0, iris=(40, 30, 20, 255))
    return im


# ---------------- the wreck potoo
WD, WDD, WDL = (150, 146, 140, 255), (90, 86, 84, 255), (196, 192, 184, 255)
ICE = (150, 220, 255)


def grain(out, body, rnd, box, n=26):
    l = new(); d = ImageDraw.Draw(l)
    x0, y0, x1, y1 = box
    for _ in range(n):
        y = rnd.uniform(y0, y1); xa = rnd.uniform(x0, x1 - 30); L = rnd.uniform(18, 50)
        pts = [(xa + t * L / 8, y + 1.4 * math.sin(t * 0.9 + y)) for t in range(9)]
        d.line(sc(pts), fill=rnd.choice([(110, 106, 100, 220), (176, 172, 164, 220)]), width=lw(0.8))
    for _ in range(3):                                                                                     # knots
        x, y = rnd.uniform(x0 + 10, x1 - 20), rnd.uniform(y0 + 6, y1 - 6)
        d.ellipse(sc([(x - 3, y - 2), (x + 3, y + 2)]), outline=(80, 76, 72, 255), width=lw(0.9))
        d.ellipse(sc([(x - 1, y - 0.6), (x + 1, y + 0.6)]), fill=(70, 66, 62, 255))
    out.alpha_composite(clip_to(l, body))


def splinters(pts, rnd, depth=4):
    """Fray a fin's edge: jag the points of its outer edge in and out like split wood."""
    out = []
    for i in range(len(pts) - 1):
        a, b = pts[i], pts[i + 1]
        out.append(a)
        for k in range(1, 3):
            t = k / 3.0
            x, y = a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t
            j = rnd.uniform(-depth, depth) if k == 1 else rnd.uniform(-depth * 0.4, depth * 0.4)
            nx, ny = -(b[1] - a[1]), (b[0] - a[0]); L = math.hypot(nx, ny) or 1
            out.append((x + nx / L * j, y + ny / L * j))
    out.append(pts[-1])
    return out


def potoo_side(rnd):
    spine = [(168 - t * 4.8, 112 - 4 * math.sin(t / 25.0 * math.pi)) for t in range(26)]
    ws = [50, 54, 46, 38, 28, 18, 10, 6]
    top, bot, body = body_of(spine, ws, 0.16)
    tx, ty = spine[-1]
    im = new()
    back = new(); bd = ImageDraw.Draw(back)
    tail = [(tx + 6, ty - 4), (tx - 22, ty - 30), (tx - 30, ty - 26), (tx - 14, ty), (tx - 30, ty + 24), (tx - 22, ty + 30), (tx + 6, ty + 4)]
    bd.polygon(sc(splinters(tail, rnd, 3)), fill=WDD)
    dor = [(at(top, 140)[0], at(top, 140)[1] + 3)] + [(140 - k * 14, at(top, 140 - k * 14)[1] - 10 - (6 if k % 2 else 0)) for k in range(6)] + [(at(top, 60)[0], at(top, 60)[1] + 3)]
    bd.polygon(sc(splinters(dor, rnd, 2.5)), fill=(120, 116, 110, 255))                                                     # the dorsal, like splinters
    im.alpha_composite(outlined(back, 0.9))
    out = shaded(body, top, bot, WD, WDD, WDL, 6)
    grain(out, body, rnd, (40, 84, 170, 140))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the gape: as wide as the head, open a little, with the pale gill frills showing in it
    nx, ny = spine[0]
    d.polygon(sc([(nx + 2, ny + 2), (nx - 30, ny + 6), (nx - 30, ny + 12), (nx + 2, ny + 12)]), fill=(60, 40, 44, 255), outline=OL)
    for k in range(6):
        x = nx - 26 + k * 4.6
        d.polygon(sc([(x, ny + 12), (x + 2.2, ny + 7), (x + 4.4, ny + 12)]), fill=(220, 170, 170, 255))
    d.line(sc([(nx + 2, ny + 2), (nx - 30, ny + 4)]), fill=OL, width=lw(1.2))
    # the huge cold blue eyes, glowing
    ex, ey = nx - 16, ny - 12
    glowdot(im, ex, ey, 11, ICE + (120,), 4)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(ex - 8, ey - 8), (ex + 8, ey + 8)]), fill=(40, 40, 46, 255), outline=OL)
    d.ellipse(sc([(ex - 6.4, ey - 6.4), (ex + 6.4, ey + 6.4)]), fill=ICE + (255,))
    d.ellipse(sc([(ex - 3, ey - 3), (ex + 3, ey + 3)]), fill=(14, 20, 30, 255))
    d.ellipse(sc([(ex - 4.4, ey - 5), (ex - 2, ey - 2.6)]), fill=(255, 255, 255, 255))
    d.arc(sc([(ex - 9, ey - 10), (ex + 9, ey + 4)]), 200, 340, fill=WDD, width=lw(2.4))                                    # the bark-like lid
    for k in range(3):                                                                                                     # gill slits
        d.line(sc(spline([(nx - 36 - k * 4, ny - 4), (nx - 39 - k * 4, ny + 8), (nx - 37 - k * 4, ny + 18)], 6)), fill=WDD, width=lw(1.0))
    # the small wing-fin, folded close, its edge splintered
    wing = [(124, 112), (98, 104), (80, 112), (92, 124), (118, 126)]
    d.polygon(sc(splinters(wing, rnd, 2.2)), fill=(130, 126, 120, 255), outline=OL)
    for k in range(4):
        d.line(sc([(120, 118), (86 + k * 3, 110 + k * 4)]), fill=WDD, width=lw(0.7))
    return im


def potoo_top(rnd):
    cx = 112
    spine = [(cx, 42 + t * 5.4) for t in range(27)]
    ws = [56, 58, 48, 36, 26, 16, 9, 5]
    top, bot = nosed(spine, ws, 0.14)
    body = poly(top, bot)
    im = new()
    back = new(); bd = ImageDraw.Draw(back)
    for s in (-1, 1):
        bd.polygon(sc(splinters([(cx + s * 22, 92), (cx + s * 52, 98), (cx + s * 56, 112), (cx + s * 24, 116)], rnd, 2.4)), fill=(130, 126, 120, 255))
    tl = spine[-1]
    bd.polygon(sc(splinters([(cx - 3, tl[1] - 4), (cx - 24, tl[1] + 26), (cx - 16, tl[1] + 28), (cx, tl[1] + 8), (cx + 16, tl[1] + 28), (cx + 24, tl[1] + 26), (cx + 3, tl[1] - 4)], rnd, 2.4)), fill=WDD)
    im.alpha_composite(outlined(back, 0.9))
    out = outlined(layer_poly(body, WD), 1.0)
    g = new(); ImageDraw.Draw(g).line(sc([(cx, 50), (cx, 180)]), fill=WDD, width=int(9 * S))
    out.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(4 * S)), body))
    l = new(); ld = ImageDraw.Draw(l)
    for _ in range(22):
        x = rnd.uniform(cx - 24, cx + 24); y0 = rnd.uniform(50, 170)
        ld.line(sc([(x, y0), (x + rnd.uniform(-1, 1), y0 + rnd.uniform(14, 34))]), fill=rnd.choice([(110, 106, 100, 220), (176, 172, 164, 220)]), width=lw(0.8))
    out.alpha_composite(clip_to(l, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.arc(sc([(cx - 22, 45), (cx + 22, 66)]), 205, 335, fill=OL, width=lw(1.4))                                            # the wide gape's line
    for s in (-1, 1):
        ex, ey = cx + s * 18, 54
        glowdot(im, ex, ey, 9, ICE + (110,), 3)
        d = ImageDraw.Draw(im)
        d.ellipse(sc([(ex - 7, ey - 7), (ex + 7, ey + 7)]), fill=(40, 40, 46, 255), outline=OL)
        d.ellipse(sc([(ex - 5.4, ey - 5.4), (ex + 5.4, ey + 5.4)]), fill=ICE + (255,))
        d.ellipse(sc([(ex - 2.4, ey - 2.4), (ex + 2.4, ey + 2.4)]), fill=(14, 20, 30, 255))
    return im


# ---------------- the pearl oystercatcher
OC, OCD = (30, 32, 38, 255), (12, 12, 16, 255)
NAC, NACL = (232, 228, 236, 255), (250, 250, 252, 255)
RED, REDD = (236, 92, 40, 255), (170, 56, 24, 255)


def nacre(out, body, box, rnd):
    l = new(); d = ImageDraw.Draw(l)
    x0, y0, x1, y1 = box
    for k in range(9):
        y = y0 + (y1 - y0) * k / 9.0
        col = [(210, 236, 240, 150), (240, 220, 240, 150), (236, 240, 214, 150)][k % 3]
        d.line(sc(spline([(x0, y + 3), ((x0 + x1) / 2, y - 1), (x1, y + 3)], 6)), fill=col, width=lw(2.2))
    out.alpha_composite(clip_to(l.filter(ImageFilter.GaussianBlur(1.6 * S)), body))


def oyster_side(rnd):
    spine = [(160 - t * 4.6, 116 + 2 * math.sin(t / 25.0 * math.pi)) for t in range(26)]
    ws = [30, 40, 42, 38, 30, 20, 11, 6]
    top, bot, body = body_of(spine, ws, 0.12)
    tx, ty = spine[-1]
    im = new()
    back = new(); bd = ImageDraw.Draw(back)
    bd.polygon(sc([(tx + 6, ty - 3), (tx - 22, ty - 22), (tx - 26, ty - 18), (tx - 12, ty), (tx - 26, ty + 18), (tx - 22, ty + 22), (tx + 6, ty + 3)]), fill=OC)
    d0 = at(top, 100)
    bd.polygon(sc([(d0[0] + 10, d0[1] + 3), (d0[0] - 2, d0[1] - 14), (d0[0] - 18, d0[1] - 10), (d0[0] - 20, d0[1] + 3)]), fill=OC)
    for (x, c) in ((104, (200, 120, 130, 255)), (92, (236, 150, 160, 255))):                                              # pink paddles
        bd.line(sc([(x, 134), (x - 2, 146)]), fill=c, width=lw(2.4))
        bd.polygon(sc([(x - 2, 144), (x - 10, 152), (x + 6, 152)]), fill=c)
    im.alpha_composite(outlined(back, 0.9))
    out = outlined(layer_poly(body, NAC), 1.0)
    # black above, a clean line along the flank, pearl below
    blk = new(); ImageDraw.Draw(blk).polygon(sc(top + [(p[0], p[1] + 16) for p in top[::-1]]), fill=OC)
    out.alpha_composite(clip_to(blk, body))
    nacre(out, body, (40, 118, 160, 140), rnd)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the long chisel bill, orange-red, a pearl held at its tip
    nx, ny = spine[0]
    d.polygon(sc([(nx - 6, ny - 6), (nx + 50, ny - 1), (nx + 54, ny + 1), (nx + 50, ny + 2.4), (nx - 6, ny + 4)]), fill=RED, outline=OL)
    d.line(sc([(nx - 4, ny - 0.6), (nx + 50, ny + 0.6)]), fill=REDD, width=lw(0.9))
    d.ellipse(sc([(nx + 44, ny + 1), (nx + 52, ny + 9)]), fill=NACL, outline=OL)
    d.ellipse(sc([(nx + 46, ny + 2.4), (nx + 48.4, ny + 4.6)]), fill=(255, 255, 255, 255))
    # the red-ringed eye
    ex, ey = nx - 12, ny - 7
    d.ellipse(sc([(ex - 4.6, ey - 4.6), (ex + 4.6, ey + 4.6)]), fill=RED, outline=OL)
    d.ellipse(sc([(ex - 2.8, ey - 2.8), (ex + 2.8, ey + 2.8)]), fill=(240, 60, 30, 255))
    d.ellipse(sc([(ex - 1.4, ey - 1.4), (ex + 1.4, ey + 1.4)]), fill=OCD)
    d.line(sc(spline([(nx - 24, ny - 8), (nx - 27, ny + 2), (nx - 25, ny + 10)], 6)), fill=(80, 82, 92, 255), width=lw(1.0))    # gill line
    # the near wing-fin, black, with the white bar across it
    wing = [(130, 110), (96, 98), (64, 102), (60, 108), (92, 116), (124, 122)]
    d.polygon(sc(wing), fill=OC, outline=OL)
    d.polygon(sc([(112, 106), (86, 104), (84, 110), (110, 114)]), fill=NACL)
    for k in range(5):
        d.line(sc([(126, 114), (66 + k * 6, 104 + k * 1.6)]), fill=(70, 72, 82, 255), width=lw(0.7))
    return im


def oyster_top(rnd):
    cx = 112
    spine = [(cx, 60 + t * 4.6) for t in range(27)]
    ws = [28, 38, 40, 34, 26, 16, 9, 5]
    top, bot = nosed(spine, ws, 0.12)
    body = poly(top, bot)
    im = new()
    back = new(); bd = ImageDraw.Draw(back)
    for s in (-1, 1):
        bd.polygon(sc([(cx + s * 14, 92), (cx + s * 50, 104), (cx + s * 56, 114), (cx + s * 16, 116)]), fill=OC)
    tl = spine[-1]
    bd.polygon(sc([(cx - 3, tl[1] - 4), (cx - 20, tl[1] + 22), (cx - 15, tl[1] + 24), (cx, tl[1] + 8), (cx + 15, tl[1] + 24), (cx + 20, tl[1] + 22), (cx + 3, tl[1] - 4)]), fill=OC)
    im.alpha_composite(outlined(back, 0.9))
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        d.polygon(sc([(cx + s * 24, 98), (cx + s * 40, 104), (cx + s * 40, 110), (cx + s * 24, 106)]), fill=NACL)
    out = outlined(layer_poly(body, OC), 1.0)
    g = new(); ImageDraw.Draw(g).line(sc([(cx, 66), (cx, 176)]), fill=(60, 62, 72, 255), width=int(6 * S))
    out.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 4, 64), (cx - 1.2, 10), (cx + 1.2, 10), (cx + 4, 64)]), fill=RED, outline=OL)
    d.ellipse(sc([(cx - 4, 8), (cx + 4, 16)]), fill=NACL, outline=OL)
    for s in (-1, 1):
        ex, ey = cx + s * 12, 72
        d.ellipse(sc([(ex - 3.6, ey - 3.6), (ex + 3.6, ey + 3.6)]), fill=RED, outline=OL)
        d.ellipse(sc([(ex - 1.4, ey - 1.4), (ex + 1.4, ey + 1.4)]), fill=OCD)
    return im


save_all('Fish_Pit_BoneScorpion', petrel_side(random.Random(5621)), petrel_top(random.Random(5621)))
save_all('Fish_Pit_WreckWraith', potoo_side(random.Random(5622)), potoo_top(random.Random(5622)))
save_all('Fish_Pit_PearlStar', oyster_side(random.Random(5623)), oyster_top(random.Random(5623)))
print('ok')
