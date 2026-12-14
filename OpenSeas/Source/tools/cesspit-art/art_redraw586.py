# Redraw 586: four of the plainest creatures in the cesspit, each a flat black shape with an eye, given back what their
# descriptions say they are. The pitch lamprey of the tar pits (glossy black with a tar-sheen of violet and green, a
# round sucking disc held open at the front ringed with yellow teeth, its seven gill pores in a row, a long fin fold
# down the back, tar dripping off its belly), the caulking eel of the drowned boatyard (no longer a thread: a stout
# black eel shining with tar, a hank of pale oakum caught on its snout and trailing back along it, beads of tar along
# its back), the ink squid of the drowned library (black, with its pale eyes, and on its mantle lines of pale
# writing that is not any writing anyone knows, trailing a cloud of ink with the same marks in it) and the usher of
# the drowned cinema (velvet black with the splitfin's two fins on its back, its fins edged with a thin gold braid
# like an usherette's uniform, and under its eye the bean of green light throwing a long beam).
#   python art_redraw586.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def glowe(im, boxes, blur, clip=None):
    g = new(); gd = ImageDraw.Draw(g)
    for box, col in boxes: gd.ellipse(sc(box), fill=col)
    g = g.filter(ImageFilter.GaussianBlur(blur * S))
    im.alpha_composite(clip_to(g, clip) if clip else g)


def sheen(out, body, strokes, blur):
    # streaks of oily colour laid along the body, as on tar
    g = new(); gd = ImageDraw.Draw(g)
    for pts, col, w in strokes: gd.line(sc(pts), fill=col, width=lw(w))
    out.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(blur * S)), body))


def offset(line, dy):
    return [(x, y + dy) for x, y in line]


def wavy(x0, x1, y, amp, waves, n=40):
    return [(x1 - (x1 - x0) * t / (n - 1), y + math.sin(t / (n - 1) * math.pi * 2 * waves) * amp * (0.4 + 0.6 * t / (n - 1))) for t in range(n)]


TAR, TARD, TARL = (30, 28, 34, 255), (10, 10, 14, 255), (84, 80, 96, 255)
VIO, GRN = (150, 110, 210, 130), (90, 190, 150, 110)


# ---------------- the pitch lamprey
def lamprey_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = wavy(24, 196, 118, 14, 1.2)
    top, bot, body = body_of(spine, [34, 34, 32, 30, 26, 16, 4], 0.06)
    # the fin fold along the back and round the tail
    fold = [at(top, x) for x in range(130, 10, -6)]
    ff = [(x, y - 8 + abs(math.sin(x / 18)) * 2) for x, y in fold]
    tail = spine[-1]
    d.polygon(sc(fold + [tail] + ff[::-1]), fill=TARD, outline=OL)
    tx, ty = tail
    d.polygon(sc(spline([(tx + 16, at(top, tx + 16)[1] - 2), (tx - 6, ty - 12), (tx - 16, ty), (tx - 6, ty + 12), (tx + 16, at(bot, tx + 16)[1] + 2)], 8)), fill=TARD, outline=OL)   # the rounded tail fin
    for k in range(4):   # tar dripping off its belly
        x = 60 + k * 30 + rnd.uniform(-6, 6); y = at(bot, x)[1]
        L = rnd.uniform(8, 18)
        d.line(sc([(x, y - 2), (x, y + L)]), fill=TAR, width=lw(2.2))
        d.ellipse(sc([(x - 2.6, y + L - 2), (x + 2.6, y + L + 3.6)]), fill=TAR, outline=OL)
    out = outlined(layer_poly(body, TAR), 1.0)
    mottle(out, body, rnd, 30, [TARD[:3] + (140,), TARL[:3] + (60,)], 2, 5)
    sheen(out, body, [(offset(top[4:], 5), VIO, 3.2), (offset(top[6:-4], 9), GRN, 2.2), (offset(bot[4:], -5), (120, 90, 70, 90), 3)], 1.6)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = spine[0]
    for k in range(7):   # the seven gill pores
        x = hx - 30 - k * 6; y = at(spine, x)[1] + 2
        d.ellipse(sc([(x - 2.2, y - 2.2), (x + 2.2, y + 2.2)]), fill=(200, 170, 150, 255), outline=OL)
        d.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=TARD)
    eye(d, hx - 18, hy - 7, 3.4, iris=(200, 160, 40, 255))
    # the sucking disc, held open at the front
    d.ellipse(sc([(hx - 6, hy - 18), (hx + 12, hy + 18)]), fill=(150, 100, 96, 255), outline=OL, width=lw(1.2))
    for r, n in ((0.88, 14), (0.62, 10), (0.36, 6)):
        for k in range(n):
            a = 2 * math.pi * k / n
            x = hx + 3 + math.cos(a) * 8 * r; y = hy + math.sin(a) * 17 * r
            d.polygon(sc([(x - 1.2, y - 1.2), (x + 1.2, y - 1.2), (x + 0.2 * math.cos(a) - 0.2, y + 1.6)]), fill=(250, 220, 110, 255))
    d.ellipse(sc([(hx + 1, hy - 3), (hx + 5, hy + 3)]), fill=(40, 10, 14, 255))
    return im


def lamprey_top(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(112 + math.sin(t / 39 * math.pi * 2.2) * 16 * (t / 39), 24 + t * 4.9) for t in range(40)]
    top, bot = nosed(spine, [30, 30, 28, 26, 22, 16, 8], 0.06)
    body = poly(top, bot)
    tl = spine[-1]
    d.polygon(sc([(tl[0] - 8, tl[1] - 20), (tl[0], tl[1] + 8), (tl[0] + 8, tl[1] - 20)]), fill=TARD, outline=OL)
    out = outlined(layer_poly(body, TAR), 1.0)
    mottle(out, body, rnd, 30, [TARD[:3] + (140,), TARL[:3] + (60,)], 2, 5)
    sheen(out, body, [(offset(spine[3:], 0), VIO, 4), ([(x + 5, y) for x, y in spine[6:-6]], GRN, 2)], 1.6)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc(spine[14:]), fill=TARD, width=lw(2.4))   # the fin fold seen from above
    hx, hy = spine[0]
    for s in (-1, 1):
        for k in range(7):
            x, y = spine[5 + k]
            d.ellipse(sc([(x + s * 12 - 1.6, y - 1.6), (x + s * 12 + 1.6, y + 1.6)]), fill=(200, 170, 150, 255), outline=OL)
        eye(d, hx + s * 9, hy + 12, 3, iris=(200, 160, 40, 255))
    d.ellipse(sc([(hx - 13, hy - 6), (hx + 13, hy + 4)]), fill=(150, 100, 96, 255), outline=OL)
    for k in range(12):
        a = math.pi + math.pi * k / 11
        d.ellipse(sc([(hx + math.cos(a) * 10 - 1, hy + math.sin(a) * 3 - 1), (hx + math.cos(a) * 10 + 1, hy + math.sin(a) * 3 + 1)]), fill=(250, 220, 110, 255))
    return im


# ---------------- the caulking eel
OAK, OAKD = (226, 206, 160, 255), (170, 146, 100, 255)


def oakum(d, pts, rnd, n=9, spread=3.0):
    for k in range(n):
        o = rnd.uniform(-spread, spread)
        q = [(x + rnd.uniform(-1, 1), y + o + rnd.uniform(-1, 1)) for x, y in pts]
        d.line(sc(spline(q, 4)), fill=rnd.choice([OAK, OAKD, (240, 226, 190, 255)]), width=lw(0.7))


def caulk_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = wavy(16, 200, 116, 18, 1.5)
    top, bot, body = body_of(spine, [20, 24, 24, 22, 20, 14, 6], 0.08)
    fold = [at(top, x) for x in range(150, 14, -6)]
    d.polygon(sc(fold + [(x, y - 6) for x, y in fold[::-1]]), fill=TARD, outline=OL)
    fold = [at(bot, x) for x in range(110, 14, -6)]
    d.polygon(sc(fold + [(x, y + 5) for x, y in fold[::-1]]), fill=TARD, outline=OL)
    out = outlined(layer_poly(body, TAR), 1.0)
    sheen(out, body, [(offset(top[2:], 4), (180, 170, 200, 150), 2.4), (offset(top[4:-6], 7), VIO, 2), (offset(bot[3:], -4), (120, 100, 70, 90), 2)], 1.2)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for k in range(9):   # beads of tar along its back, shining
        x, y = at(top, 40 + k * 17)
        d.ellipse(sc([(x - 2.6, y - 4), (x + 2.6, y + 1)]), fill=TAR, outline=OL)
        d.ellipse(sc([(x - 1.2, y - 3.2), (x, y - 2)]), fill=(220, 220, 240, 255))
    hx, hy = spine[0]
    # the hank of oakum on its snout, trailing back along its side
    trail = [(hx + 4, hy - 2), (hx - 10, hy - 6), (hx - 40, at(spine, hx - 40)[1] - 2), (hx - 80, at(spine, hx - 80)[1] + 6), (hx - 110, at(spine, hx - 110)[1] + 12)]
    oakum(d, trail, rnd, 10, 2.2)
    d.ellipse(sc([(hx - 4, hy - 9), (hx + 10, hy + 3)]), fill=OAK, outline=OAKD)
    for k in range(8):
        a = rnd.uniform(-1.2, 1.2)
        d.line(sc([(hx + 4, hy - 3), (hx + 4 + math.cos(a) * 10, hy - 3 + math.sin(a) * 8)]), fill=OAK, width=lw(0.7))
    eye(d, hx - 12, hy - 4, 3.2, iris=(150, 120, 60, 255))
    d.line(sc([(hx + 2, hy + 4), (hx - 8, hy + 5)]), fill=OL, width=lw(1.0))
    return im


def caulk_top(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(112 + math.sin(t / 39 * math.pi * 3) * 20 * (0.3 + t / 39), 24 + t * 4.9) for t in range(40)]
    top, bot = nosed(spine, [18, 22, 22, 20, 16, 12, 5], 0.08)
    body = poly(top, bot)
    out = outlined(layer_poly(body, TAR), 1.0)
    sheen(out, body, [(spine[2:], (180, 170, 200, 150), 3), ([(x + 4, y) for x, y in spine[5:-5]], VIO, 2)], 1.2)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for k in range(8):
        x, y = spine[6 + k * 4]
        d.ellipse(sc([(x - 2.4, y - 2.4), (x + 2.4, y + 2.4)]), fill=TAR, outline=OL)
        d.ellipse(sc([(x - 1.2, y - 1.4), (x, y - 0.2)]), fill=(220, 220, 240, 255))
    hx, hy = spine[0]
    oakum(d, [(hx, hy - 2), (hx + 6, hy + 20), spine[12], (spine[20][0] + 6, spine[20][1])], rnd, 10, 2)
    d.ellipse(sc([(hx - 6, hy - 8), (hx + 6, hy + 2)]), fill=OAK, outline=OAKD)
    for s in (-1, 1): eye(d, hx + s * 7, hy + 8, 2.6, iris=(150, 120, 60, 255))
    return im


# ---------------- the ink squid
INK, INKD, INKL = (30, 30, 46, 255), (12, 12, 22, 255), (70, 70, 100, 255)
SCRIPT = (220, 214, 190, 210)


def glyphs(d, x0, y0, x1, y1, rnd, rows, size=3.2, col=SCRIPT, w=0.6):
    # lines of marks that are not any writing anyone knows
    for r in range(rows):
        y = y0 + (y1 - y0) * (r + 0.5) / rows
        x = x0
        while x < x1 - size:
            k = rnd.randint(0, 5)
            if k == 0: d.arc(sc([(x, y - size), (x + size * 1.4, y + size)]), 90, 300, fill=col, width=lw(w))
            elif k == 1: d.line(sc([(x, y + size), (x + size * 0.6, y - size), (x + size * 1.2, y + size)]), fill=col, width=lw(w))
            elif k == 2: d.line(sc([(x, y - size), (x, y + size)]), fill=col, width=lw(w)); d.line(sc([(x - 1, y), (x + size, y - size * 0.5)]), fill=col, width=lw(w))
            elif k == 3: d.ellipse(sc([(x, y - size * 0.5), (x + size, y + size * 0.5)]), outline=col, width=lw(w))
            elif k == 4: d.line(sc([(x, y), (x + size * 0.5, y - size), (x + size, y), (x + size * 1.4, y - size * 0.6)]), fill=col, width=lw(w))
            else: d.line(sc([(x, y - size * 0.8), (x + size, y + size * 0.8)]), fill=col, width=lw(w)); d.ellipse(sc([(x + size - 0.6, y - size - 0.6), (x + size + 0.6, y - size + 0.6)]), fill=col)
            x += size * 1.9 + rnd.uniform(0, 1.4)
            if rnd.random() < 0.12: x += size * 2


def ink_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    # a cloud of ink behind it with the same marks drifting in it
    cl = new(); cd = ImageDraw.Draw(cl)
    for _ in range(10):
        x, y, r = rnd.uniform(18, 32), rnd.uniform(100, 124), rnd.uniform(8, 14)
        cd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(20, 20, 40, 150))
    im.alpha_composite(cl.filter(ImageFilter.GaussianBlur(4 * S)))
    glyphs(ImageDraw.Draw(im), 8, 102, 30, 124, rnd, 3, 2.6, (200, 196, 230, 120))
    d = ImageDraw.Draw(im)
    # arms first, reaching ahead of it to the right; the ink it has just let go hangs behind
    for k in range(8):
        y0 = 112 + (k - 3.5) * 2.4
        pts = [(140, y0), (160, y0 + (k - 3.5) * 2), (176, y0 + (k - 3.5) * 3 + rnd.uniform(-3, 3)), (186, y0 + (k - 3.5) * 3.6 + rnd.uniform(-4, 4))]
        d.line(sc(spline(pts, 6)), fill=INK, width=lw(3.2 - k * 0.15))
    for s in (-1, 1):   # the two long feeding tentacles with their clubs
        pts = [(140, 112), (170, 112 + s * 6), (196, 112 + s * 14)]
        d.line(sc(spline(pts, 6)), fill=INK, width=lw(1.4))
        d.ellipse(sc([(192, 108 + s * 14), (204, 116 + s * 14)]), fill=INK, outline=OL)
    mantle = spline([(140, 96), (100, 92), (56, 98), (24, 112), (56, 126), (100, 132), (140, 128), (146, 112), (140, 96)], 8)
    for s in (-1, 1):   # the fins at the mantle's tip
        d.polygon(sc([(64, 112 + s * 10), (30, 112 + s * 30), (22, 112 + s * 4)]), fill=INKD, outline=OL)
    out = outlined(layer_poly(mantle, INK), 1.0)
    soft(out, mantle, [([(40, 92), (140, 108)], INKL[:3] + (150,)), ([(60, 98), (130, 104)], (120, 110, 170, 90))], 4)
    gl = new(); glyphs(ImageDraw.Draw(gl), 40, 100, 136, 126, rnd, 4, 2.8)
    out.alpha_composite(clip_to(gl, mantle))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(136, 100), (160, 124)]), fill=INK, outline=OL)   # the head
    glowe(im, [([(140, 102), (158, 118)], (230, 230, 255, 90))], 2.4)
    eye(ImageDraw.Draw(im), 148, 110, 5, iris=(210, 220, 240, 255))
    return im


def ink_top(rnd):
    cx = 112
    im = new()
    cl = new(); cd = ImageDraw.Draw(cl)
    for _ in range(10):
        x, y, r = cx + rnd.uniform(-12, 12), rnd.uniform(16, 26), rnd.uniform(8, 14)
        cd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(20, 20, 40, 150))
    im.alpha_composite(cl.filter(ImageFilter.GaussianBlur(4 * S)))
    d = ImageDraw.Draw(im)
    for k in range(8):
        x0 = cx + (k - 3.5) * 3
        pts = [(x0, 140), (x0 + (k - 3.5) * 2, 162), (x0 + (k - 3.5) * 3 + rnd.uniform(-3, 3), 180)]
        d.line(sc(spline(pts, 6)), fill=INK, width=lw(3))
    mantle = spline([(cx - 18, 140), (cx - 22, 96), (cx - 16, 56), (cx, 24), (cx + 16, 56), (cx + 22, 96), (cx + 18, 140), (cx - 18, 140)], 8)
    for s in (-1, 1): d.polygon(sc([(cx + s * 10, 62), (cx + s * 34, 30), (cx + s * 4, 24)]), fill=INKD, outline=OL)
    out = outlined(layer_poly(mantle, INK), 1.0)
    soft(out, mantle, [([(cx - 10, 30), (cx + 6, 140)], INKL[:3] + (150,))], 4)
    gl = new(); gd = ImageDraw.Draw(gl)
    for r in range(9):   # the writing runs across it, line under line
        glyphs(gd, cx - 22, 42 + r * 10, cx + 22, 50 + r * 10, rnd, 1, 2.6)
    out.alpha_composite(clip_to(gl, mantle))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - 14, 132), (cx + 14, 154)]), fill=INK, outline=OL)
    for s in (-1, 1): eye(d, cx + s * 11, 142, 4, iris=(210, 220, 240, 255))
    return im


# ---------------- the usher
VEL, VELD, VELL = (24, 22, 30, 255), (8, 8, 12, 255), (60, 56, 70, 255)
GOLD, BEAM = (226, 186, 90, 255), (150, 255, 170, 255)


def braid(d, pts):
    d.line(sc(pts), fill=GOLD, width=lw(1.2))


def usher_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    # the beam first, so the fish is drawn over its root
    bm = new(); bd = ImageDraw.Draw(bm)
    bd.polygon(sc([(170, 116), (222, 96), (222, 150)]), fill=BEAM[:3] + (90,))
    im.alpha_composite(bm.filter(ImageFilter.GaussianBlur(5 * S)))
    spine = [(178 - t * 5.0, 114) for t in range(26)]
    top, bot, body = body_of(spine, [44, 56, 56, 48, 34, 20, 12], 0.24)
    tx, ty = spine[-1]
    tailfan(d, tx + 4, ty, 24, 32, VELD, VELL, 9)
    braid(d, [(tx + 4 - 32, ty - 24), (tx + 4 - 32 * 0.72, ty), (tx + 4 - 32, ty + 24)])
    # the splitfin's two dorsals, and the anal
    for x0, x1, h in ((138, 116, 18), (106, 70, 22)):
        f = [(x0, at(top, x0)[1] + 2), ((x0 + x1) / 2 + 4, at(top, x0)[1] - h), (x1, at(top, x1)[1] + 2)]
        d.polygon(sc(f), fill=VELD, outline=OL)
        braid(d, f[:2] + [(x1 + 2, at(top, x1)[1] - h * 0.3)])
    an = [(106, at(bot, 106)[1] - 2), (90, at(bot, 90)[1] + 16), (70, at(bot, 70)[1] - 2)]
    d.polygon(sc(an), fill=VELD, outline=OL); braid(d, an[:2] + [(72, at(bot, 72)[1] + 2)])
    out = outlined(layer_poly(body, VEL), 1.0)
    soft(out, body, [([(70, 92), (180, 108)], VELL[:3] + (140,))], 5)
    for _ in range(80):   # the velvet: a nap of tiny pale points
        x, y = rnd.uniform(70, 176), rnd.uniform(90, 138)
        ImageDraw.Draw(out).point(sc([(x, y)]), fill=(90, 86, 110, 255))
    out.alpha_composite(clip_to(new(), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = max(top + bot, key=lambda q: q[0])
    d.arc(sc([(hx - 40, hy - 22), (hx - 20, hy + 20)]), 270, 90, fill=VELL, width=lw(1.2))
    fan(d, hx - 34, hy + 6, 110, 190, 20, VELD, VELL, 8)
    eye(d, hx - 16, hy - 9, 5, iris=(40, 60, 50, 255))
    # the light organ under the eye: a bean of green light, half rolled out of its black pocket
    d.chord(sc([(hx - 26, hy - 4), (hx - 4, hy + 8)]), 180, 360, fill=VELD, outline=OL)
    d.ellipse(sc([(hx - 24, hy - 1), (hx - 6, hy + 8)]), fill=BEAM, outline=(60, 160, 90, 255))
    glowe(im, [([(hx - 30, hy - 8), (hx + 2, hy + 14)], BEAM[:3] + (150,))], 3)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(hx - 20, hy + 0.5), (hx - 13, hy + 4)]), fill=(240, 255, 240, 255))
    return im


def usher_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    bm = new(); bd = ImageDraw.Draw(bm)
    for s in (-1, 1): bd.polygon(sc([(cx + s * 12, 46), (cx + s * 46, 0), (cx + s * 6, 0)]), fill=BEAM[:3] + (80,))
    im.alpha_composite(bm.filter(ImageFilter.GaussianBlur(5 * S)))
    for s in (-1, 1): fan(d, cx + s * 16, 76, 180 if s < 0 else -30, 210 if s < 0 else 0, 22, VELD, VELL, 8)
    tail = [(cx, 156), (cx - 22, 198), (cx, 188), (cx + 22, 198)]
    d.polygon(sc(tail), fill=VELD, outline=OL); braid(d, [(cx - 22, 198), (cx, 188), (cx + 22, 198)])
    spine = [(cx, 34 + t * 4.8) for t in range(26)]
    tp, bt = nosed(spine, [30, 40, 38, 30, 20, 12, 8], 0.24)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, VEL), 1.0)
    soft(out, body, [([(cx - 6, 40), (cx + 6, 150)], VELL[:3] + (140,))], 4)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for y0, y1 in ((70, 92), (100, 130)):
        d.line(sc([(cx, y0), (cx, y1)]), fill=VELD, width=lw(3)); d.line(sc([(cx + 1.4, y0), (cx + 1.4, y1)]), fill=GOLD, width=lw(0.8))
    for s in (-1, 1):
        eye(d, cx + s * 11, 50, 4, iris=(40, 60, 50, 255))
        d.ellipse(sc([(cx + s * 14 - 4, 40), (cx + s * 14 + 4, 50)]), fill=BEAM, outline=(60, 160, 90, 255))
    glowe(im, [([(cx - 24, 34), (cx + 24, 56)], BEAM[:3] + (110,))], 3)
    return im


save_all('Fish_Pit_PitchLamprey', lamprey_side(random.Random(5861)), lamprey_top(random.Random(5861)))
save_all('Fish_Pit_CaulkingEel', caulk_side(random.Random(5862)), caulk_top(random.Random(5862)))
save_all('Fish_Pit_InkSquid', ink_side(random.Random(5863)), ink_top(random.Random(5863)).transpose(Image.FLIP_TOP_BOTTOM))   # drawn arms down; turned so they lead
save_all('Fish_Pit_TorchUsher', usher_side(random.Random(5864)), usher_top(random.Random(5864)))
