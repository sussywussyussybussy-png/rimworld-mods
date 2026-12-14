# Redraw 592: four creatures that were still plain. The gulper of the black maw (was a purple bag on a string: now a
# true gulper eel, a tiny head with a little eye at the very tip of its snout and a jaw hinged so far back the mouth is
# most of the animal, the lower jaw a great stretched pouch of black skin you can see through where it is thin, with
# what it last swallowed showing through, a diver's helmet; a whip of a body with red lights along it to its glowing
# tail tip), the phantom jelly of the pressing dark (was a red dome and ribbons: now a giant phantom jelly, a bell of
# dark blood red with a ruffled translucent rim and a glow of its gonads inside, and four great arms like theatre
# curtains, folded and swaying, many times longer than the bell, with a little brown brotula sheltering among them as
# the real one does), the asphalt sturgeon of the tar pits (was a black shark: now a sturgeon, a long shovel of a snout
# with four barbels hanging under it, five rows of pale bony scutes down its body like rivets, the shark-like tail of a
# sturgeon with the spine turned up into the top lobe, and coated all over in wet pitch, glossy, dripping strings of
# tar from the belly and the fins) and the wrecker angler of the drowned lighthouse (was a fat black blob: now long and
# ragged, a mottled black angler fringed with skin tatters like seaweed on a wreck, a jaw of long needle teeth, a
# length of a ship's rope knotted round it and barnacles on its back, and its lure an iron-bent rod holding up a
# little four-paned window lit warm yellow, like a cottage on a shore).
#   python art_redraw592.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def box_of(pts, pad=0):
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return [(min(xs) - pad, min(ys) - pad), (max(xs) + pad, max(ys) + pad)]


def glow(im, x, y, r, col, a=150, blur=3.0):
    g = new(); ImageDraw.Draw(g).ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col[:3] + (a,))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))


def ribbon(pts, w0, w1):
    """A ribbon along pts, width w0 at the start to w1 at the end: its outline."""
    L, R = [], []
    for i, (x, y) in enumerate(pts):
        t = i / float(len(pts) - 1)
        w = w0 + (w1 - w0) * t
        a = pts[min(i + 1, len(pts) - 1)]; b = pts[max(i - 1, 0)]
        dx, dy = a[0] - b[0], a[1] - b[1]; n = math.hypot(dx, dy) or 1
        nx, ny = -dy / n, dx / n
        L.append((x + nx * w, y + ny * w)); R.append((x - nx * w, y - ny * w))
    return L + R[::-1]


# ---------------- the gulper
GU, GUD, GUL = (44, 36, 54, 255), (20, 16, 26, 255), (96, 84, 110, 255)
POUCH = (70, 50, 80, 200)
RED = (255, 60, 80, 255)


def helmet(d, x, y, r):
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(150, 120, 70, 150), outline=(60, 44, 30, 200), width=lw(1.2))
    d.ellipse(sc([(x - r * 0.5, y - r * 0.45), (x + r * 0.5, y + r * 0.45)]), fill=(40, 50, 50, 170), outline=(90, 70, 40, 200), width=lw(1.0))
    for a in range(0, 360, 60):
        d.ellipse(sc([(x + math.cos(math.radians(a)) * r * 0.75 - 0.9, y + math.sin(math.radians(a)) * r * 0.75 - 0.9), (x + math.cos(math.radians(a)) * r * 0.75 + 0.9, y + math.sin(math.radians(a)) * r * 0.75 + 0.9)]), fill=(200, 170, 100, 170))


def gulper_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    # the whip of a body, from behind the jaw away to the left, waving, its red lights and glowing tip
    body = [(150, 96), (126, 98), (100, 108), (78, 124), (60, 132), (42, 128), (28, 140), (20, 160), (24, 176)]
    line = spline(body, 8)
    out = ribbon(line, 7, 1.2)
    d.polygon(sc(out), fill=GU, outline=OL)
    d.line(sc([(x, y - 3) for x, y in line[:len(line) // 2]]), fill=GUL, width=lw(1.0))
    for k in range(4, len(line) - 2, 4):
        x, y = line[k]
        glow(im, x, y + 1, 3, RED, 120, 1.2)
        d = ImageDraw.Draw(im)
        d.ellipse(sc([(x - 1, y), (x + 1, y + 2)]), fill=(255, 150, 160, 255))
    tx, ty = line[-1]
    glow(im, tx, ty, 9, (255, 90, 140, 255), 170, 3)
    d = ImageDraw.Draw(im)
    for k in range(6):
        a = math.radians(60 + k * 30)
        d.line(sc([(tx, ty), (tx + math.cos(a) * 5, ty + math.sin(a) * 5)]), fill=(255, 190, 210, 255), width=lw(0.8))
    d.ellipse(sc([(tx - 2.6, ty - 2.6), (tx + 2.6, ty + 2.6)]), fill=(255, 200, 220, 255), outline=OL)
    # the pouch: the lower jaw hanging open, a great bag of thin black skin from the hinge far back to the snout tip,
    # stretched thin enough at the bottom to see through, with what it swallowed showing
    hinge = (150, 98); tip = (206, 84)
    pouch = [hinge, (160, 132), (176, 158), (196, 164), (212, 150), (214, 120), tip]
    pp = spline(pouch, 8)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc(pp), fill=POUCH)
    im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    helmet(d, 190, 136, 12)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc(pp), fill=(30, 20, 40, 90))
    for k in range(9):   # the stretched skin's folds, running from the jaw down into the bag
        t = k / 8.0
        x0 = hinge[0] + (tip[0] - hinge[0]) * t
        y0 = hinge[1] + (tip[1] - hinge[1]) * t
        gd.line(sc(spline([(x0, y0), (x0 + 6, y0 + 30 + 18 * math.sin(math.pi * t)), (x0 + 10 * (t - 0.3), 150 + 10 * math.sin(math.pi * t))], 6)), fill=(20, 12, 30, 140), width=lw(1.0))
    im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    d.line(sc(pp), fill=OL, width=lw(1.6))
    d.line(sc(spline([(160, 134), (180, 158), (206, 158)], 6)), fill=(140, 120, 160, 160), width=lw(1.0))   # a lit edge
    # the upper jaw: a thin long blade from the hinge to the snout tip, the tiny head, the little eye at the very tip
    uj = [(148, 92), (178, 84), (206, 80), (210, 84), (180, 90), (150, 100)]
    d.polygon(sc(uj), fill=GU, outline=OL)
    d.line(sc([(152, 94), (206, 82)]), fill=GUL, width=lw(0.9))
    for k in range(10): d.line(sc([(156 + k * 5, 92 - k * 0.8), (157 + k * 5, 94 - k * 0.8)]), fill=(220, 210, 220, 255), width=lw(0.6))
    eye(d, 202, 80, 2.4, iris=(30, 20, 30, 255))
    return im


def gulper_top(rnd):
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    body = [(cx, 96), (cx + 4, 124), (cx - 6, 150), (cx + 6, 172), (cx - 2, 194), (cx + 6, 210)]
    line = spline(body, 8)
    d.polygon(sc(ribbon(line, 6, 1.2)), fill=GU, outline=OL)
    for k in range(3, len(line) - 2, 4):
        x, y = line[k]
        glow(im, x, y, 3, RED, 120, 1.2)
    d = ImageDraw.Draw(im)
    tx, ty = line[-1]
    glow(im, tx, ty, 8, (255, 90, 140, 255), 170, 3)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(tx - 2.4, ty - 2.4), (tx + 2.4, ty + 2.4)]), fill=(255, 200, 220, 255), outline=OL)
    # the mouth seen from above: the great pouch spread wide behind the narrow upper jaw
    pp = spline([(cx - 4, 98), (cx - 40, 76), (cx - 46, 46), (cx - 26, 26), (cx, 20), (cx + 26, 26), (cx + 46, 46), (cx + 40, 76), (cx + 4, 98)], 6)
    g = new(); ImageDraw.Draw(g).polygon(sc(pp), fill=POUCH)
    im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    helmet(d, cx + 6, 54, 11)
    for k in range(7):
        a = math.radians(200 + k * 20)
        d.line(sc([(cx, 92), (cx + math.cos(a) * 44, 60 + math.sin(a) * 36)]), fill=(20, 12, 30, 140), width=lw(1.0))
    d.line(sc(pp), fill=OL, width=lw(1.6))
    d.polygon(sc([(cx - 4, 98), (cx - 3, 24), (cx, 18), (cx + 3, 24), (cx + 4, 98)]), fill=GU, outline=OL)
    for s in (-1, 1): eye(d, cx + s * 2.6, 24, 1.8, iris=(30, 20, 30, 255))
    return im


# ---------------- the phantom jelly
PJ, PJD, PJL = (120, 20, 36, 235), (70, 8, 20, 255), (190, 60, 80, 255)
BROT, BROTD = (150, 110, 80, 255), (90, 62, 40, 255)


def curtain(im, pts, w, rnd):
    """One great arm: a wide ribbon, folded along its length like a hanging curtain."""
    line = spline(pts, 10)
    out = ribbon(line, w, w * 0.7)
    d = ImageDraw.Draw(im)
    d.polygon(sc(out), fill=PJ, outline=OL)
    g = new(); gd = ImageDraw.Draw(g)
    for j in range(-2, 3):   # the folds, pleated light and dark along it
        o = j * w * 0.38
        fold = []
        for i, (x, y) in enumerate(line):
            a = line[min(i + 1, len(line) - 1)]; b = line[max(i - 1, 0)]
            dx, dy = a[0] - b[0], a[1] - b[1]; n = math.hypot(dx, dy) or 1
            ox = o * (1 + 0.25 * math.sin(i * 0.5 + j))
            fold.append((x - dy / n * ox, y + dx / n * ox))
        gd.line(sc(fold), fill=(PJL if j % 2 else PJD)[:3] + (150,), width=lw(w * 0.24))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(0.8 * S)), out))
    d = ImageDraw.Draw(im)
    d.polygon(sc(out), outline=OL)


def brotula(d, x, y, s, ang=0.0):
    ca, sa = math.cos(ang), math.sin(ang)
    p = [(12, 0), (8, -4), (-6, -4), (-14, -1), (-16, 0), (-14, 1), (-6, 4), (8, 4)]
    pts = [(x + (px * ca - py * sa) * s, y + (px * sa + py * ca) * s) for px, py in p]
    d.polygon(sc(pts), fill=BROT, outline=OL)
    d.line(sc([(x + (-12 * ca) * s, y + (-12 * sa) * s - 3 * s), (x + 6 * ca * s, y + 6 * sa * s - 4 * s)]), fill=BROTD, width=lw(0.9))
    ex, ey = x + 8 * ca * s - sa * -1 * s, y + 8 * sa * s - 1.2 * s
    d.ellipse(sc([(ex - 1.1 * s, ey - 1.1 * s), (ex + 1.1 * s, ey + 1.1 * s)]), fill=(20, 20, 20, 255))


def jelly_side(rnd):
    """Bell at the right, swimming that way, the curtains trailing away left."""
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 172, 112
    # the four curtains, two behind and two in front of the brotula
    arms = []
    for k in range(4):
        y0 = cy - 22 + k * 15
        wav = rnd.uniform(0, 6)
        pts = [(cx - 20, y0)]
        for j in range(1, 7):
            x = cx - 20 - j * 26
            pts.append((x, y0 + (k - 1.5) * j * 4 + 10 * math.sin(j * 0.9 + wav)))
        arms.append(pts)
    for pts in arms[:2]: curtain(im, pts, 12, rnd)
    d = ImageDraw.Draw(im)
    brotula(d, 92, 118, 1.3, 0.1)
    for pts in arms[2:]: curtain(im, pts, 12, rnd)
    # the bell, seen from the side: a deep dome, its ruffled translucent rim at the back
    bell = spline([(cx - 22, cy - 42), (cx + 4, cy - 46), (cx + 30, cy - 30), (cx + 40, cy), (cx + 30, cy + 30), (cx + 4, cy + 46), (cx - 22, cy + 42)], 8)
    rim = [(cx - 22 - 6 * abs(math.sin(k * 0.9)), cy + 42 - k * (84 / 20.0)) for k in range(21)]
    out = layer_poly(bell + rim, PJ)
    soft(out, bell + rim, [([(cx - 10, cy - 30), (cx + 30, cy + 4)], PJL[:3] + (150,)), ([(cx - 20, cy + 10), (cx + 30, cy + 46)], PJD[:3] + (170,))], 6)
    sp = new(); sd = ImageDraw.Draw(sp)
    for k in range(5):   # the gonads glowing inside
        y = cy - 26 + k * 13
        sd.ellipse(sc([(cx - 4, y - 4), (cx + 14, y + 4)]), fill=(255, 120, 120, 110))
    for _ in range(160):
        x, y = rnd.uniform(cx - 22, cx + 40), rnd.uniform(cy - 46, cy + 46)
        sd.point([(x * S, y * S)], fill=(255, 170, 170, 130))
    out.alpha_composite(clip_to(sp.filter(ImageFilter.GaussianBlur(1.0 * S)), bell + rim))
    im.alpha_composite(outlined(out, 1.0))
    d = ImageDraw.Draw(im)
    g = new(); gd = ImageDraw.Draw(g)   # the ruffled translucent edge
    for k in range(20):
        y = cy - 40 + k * 4.2
        gd.ellipse(sc([(cx - 30, y - 2.6), (cx - 18, y + 2.6)]), fill=(220, 120, 140, 90))
    im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    for k in range(7):   # the radial canals
        a = math.radians(-70 + k * 23)
        d.arc(sc([(cx - 30, cy - 44), (cx + 40, cy + 44)]), math.degrees(a) - 2, math.degrees(a) + 2, fill=PJD, width=lw(1.4))
    return im


# ---------------- the asphalt sturgeon
TA, TAD, TAL = (34, 30, 30, 255), (12, 10, 10, 255), (110, 104, 100, 255)
SCUTE, SCUTED = (176, 164, 140, 255), (100, 90, 74, 255)


def tar_drip(d, x, y, L, w=2.2):
    """A string of pitch pulling away from the belly: wide where it leaves, thinning to a thread, a drop on the end."""
    pts = [(x - w * 1.6, y - 1), (x + w * 1.6, y - 1), (x + w * 0.5, y + L * 0.4), (x + 0.4, y + L), (x - 0.4, y + L), (x - w * 0.5, y + L * 0.4)]
    d.polygon(sc(pts), fill=TA, outline=OL)
    d.ellipse(sc([(x - w * 0.8, y + L - 0.4), (x + w * 0.8, y + L + w * 1.5)]), fill=TA, outline=OL)
    d.ellipse(sc([(x - w * 0.45, y + L + 0.2), (x - w * 0.05, y + L + w * 0.6)]), fill=(200, 196, 190, 220))


def sturgeon_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(196 - t * 7.4, 116 + 1.5 * math.sin(t / 5.0)) for t in range(22)]
    top, bot, body = body_of(spine, [20, 27, 28, 25, 20, 13, 7], 0.38)
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    # the sturgeon's tail: the spine turned up into a long top lobe, a short lower lobe
    d.polygon(sc([(tx + 10, ty - 5), (tx - 18, ty - 34), (tx - 24, ty - 32), (tx - 8, ty), (tx - 14, ty + 14), (tx + 10, ty + 6)]), fill=TA, outline=OL)
    for k in range(5): d.line(sc([(tx + 6 - k * 5, ty - 4 - k * 5.4), (tx + 4 - k * 5, ty - 1 - k * 5.4)]), fill=SCUTE, width=lw(1.4))
    # dorsal far back, pectorals, pelvics, anal
    d.polygon(sc([(68, at(top, 68)[1] + 2), (54, at(top, 54)[1] - 16), (44, at(top, 44)[1] + 1)]), fill=TA, outline=OL)
    d.polygon(sc([(66, at(bot, 66)[1] - 2), (56, at(bot, 56)[1] + 12), (48, at(bot, 48)[1] - 1)]), fill=TA, outline=OL)
    d.polygon(sc([(104, at(bot, 104)[1] - 2), (96, at(bot, 96)[1] + 10), (88, at(bot, 88)[1] - 1)]), fill=TA, outline=OL)
    out = outlined(layer_poly(body, TA), 1.0)
    soft(out, body, [(box_of(top, 3), TAD[:3] + (200,)), ([(80, 114), (200, 126)], TAL[:3] + (120,))], 4)
    gl = new(); gd = ImageDraw.Draw(gl)   # the wet gloss of pitch: long bright streaks
    for k in range(6):
        x0 = rnd.uniform(60, 180)
        y0 = at(top, x0)[1] + rnd.uniform(3, 7)
        gd.line(sc([(x0, y0), (x0 + rnd.uniform(14, 30), y0 + rnd.uniform(-1, 1))]), fill=(240, 236, 230, 170), width=lw(rnd.uniform(1.0, 2.0)))
    out.alpha_composite(clip_to(gl.filter(ImageFilter.GaussianBlur(0.6 * S)), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the five rows of bony scutes: along the back, two down each flank (one seen), and along the belly
    for frac, n, sz in ((0.08, 14, 3.2), (0.48, 17, 2.6), (0.9, 12, 2.4)):
        for k in range(n):
            x = 170 - k * (110.0 / n)
            yt, yb = at(top, x)[1], at(bot, x)[1]
            y = yt + (yb - yt) * frac
            if frac < 0.2: y -= 1
            pts = [(x + sz, y), (x, y - sz * 0.8), (x - sz, y), (x, y + sz * 0.8)]
            d.polygon(sc(pts), fill=SCUTE, outline=OL)
            d.line(sc([(x - sz * 0.6, y), (x + sz * 0.6, y)]), fill=SCUTED, width=lw(0.7))
    # the head: the long shovel snout, the four barbels hanging under it, the small mouth behind them, the eye
    d.polygon(sc([(170, at(top, 170)[1] + 1), (hx + 14, hy - 4), (hx + 16, hy + 1), (hx + 2, hy + 6), (172, at(bot, 172)[1] - 4)]), fill=TA, outline=OL)
    d.line(sc([(176, at(top, 176)[1] + 4), (hx + 12, hy - 2)]), fill=TAL, width=lw(1.0))
    for k in range(4):
        bx = hx - 10 + k * 3.6
        d.line(sc(spline([(bx, hy + 4), (bx - 1, hy + 10), (bx + 1, hy + 15)], 4)), fill=OL, width=lw(2.0))
        d.line(sc(spline([(bx, hy + 4), (bx - 1, hy + 10), (bx + 1, hy + 15)], 4)), fill=(150, 130, 120, 255), width=lw(1.0))
    d.arc(sc([(hx - 30, hy + 2), (hx - 16, hy + 12)]), 0, 180, fill=(120, 90, 90, 255), width=lw(1.6))
    d.arc(sc([(160, 96), (184, 136)]), 290, 70, fill=TAL, width=lw(1.4))   # the gill cover
    eye(d, hx - 26, hy - 6, 2.8, iris=(200, 160, 60, 255))
    # tar dripping in strings from the belly and the fins
    for x, L in ((142, 7), (113, 11), (58, 6)):
        tar_drip(d, x, at(bot, x)[1] - 1, L, 1.8)
    return im


def sturgeon_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx + 1.5 * math.sin(t / 5.0), 18 + t * 8.4) for t in range(22)]
    tx, ty = spine[-1]
    d.polygon(sc([(cx - 3, ty - 4), (cx - 20, ty + 16), (cx - 2, ty + 6), (cx + 12, ty + 14), (cx + 3, ty - 4)]), fill=TA, outline=OL)
    for s in (-1, 1):
        d.polygon(sc([(cx + s * 8, 60), (cx + s * 26, 80), (cx + s * 22, 86), (cx + s * 8, 74)]), fill=TA, outline=OL)
        d.polygon(sc([(cx + s * 7, 120), (cx + s * 16, 132), (cx + s * 7, 132)]), fill=TA, outline=OL)
    tp, bt = nosed(spine, [8, 12, 13, 12, 9, 6, 3], 0.4)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, TA), 1.0)
    soft(out, body, [([(cx - 4, 20), (cx + 4, 190)], TAL[:3] + (110,))], 4)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for k in range(16):   # the back row of scutes and the two flank rows
        y = 40 + k * 9
        for o, sz in ((0, 3.0), (-8, 2.2), (8, 2.2)):
            w = 1.0 if o == 0 else max(0.0, 1.0 - abs(y - 100) / 120.0)
            if w <= 0.2: continue
            x = cx + o * w
            d.polygon(sc([(x + sz, y), (x, y - sz), (x - sz, y), (x, y + sz)]), fill=SCUTE, outline=OL)
    for s in (-1, 1): eye(d, cx + s * 6, 34, 2.2, iris=(200, 160, 60, 255))
    return im


# ---------------- the wrecker angler
WA, WAD, WAL = (38, 38, 44, 255), (16, 16, 20, 255), (90, 92, 100, 255)
LAMP = (255, 214, 120, 255)
ROPE, ROPED = (170, 140, 90, 255), (100, 78, 44, 255)


def lantern_window(im, x, y, s=1.0):
    glow(im, x, y, 16 * s, LAMP, 150, 5)
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(x - 6 * s, y - 6 * s), (x + 6 * s, y + 6 * s)]), fill=(255, 226, 140, 255), outline=(70, 50, 30, 255), width=lw(1.4 * s))
    d.line(sc([(x, y - 6 * s), (x, y + 6 * s)]), fill=(70, 50, 30, 255), width=lw(1.2 * s))
    d.line(sc([(x - 6 * s, y), (x + 6 * s, y)]), fill=(70, 50, 30, 255), width=lw(1.2 * s))
    d.rectangle(sc([(x - 4.6 * s, y - 4.6 * s), (x - 1.4 * s, y - 1.4 * s)]), fill=(255, 250, 220, 255))


def tatters(d, pts, rnd, col):
    for x, y in pts:
        L = rnd.uniform(4, 9)
        a = rnd.uniform(-0.6, 0.6) + math.pi / 2
        d.polygon(sc([(x - 1.6, y), (x + math.cos(a) * L, y + math.sin(a) * L), (x + 1.6, y)]), fill=col, outline=OL)


def angler_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(194 - t * 7.6, 126 + 2 * math.sin(t / 4.0)) for t in range(22)]
    top, bot, body = body_of(spine, [22, 28, 26, 22, 16, 10, 6], 0.08)
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    fan(d, tx + 4, ty, 150, 210, 26, WAD, OL, 10)
    d.polygon(sc([(84, at(top, 84)[1] + 2), (66, at(top, 66)[1] - 18), (52, at(top, 52)[1] + 1)]), fill=WA, outline=OL)
    d.polygon(sc([(84, at(bot, 84)[1] - 2), (68, at(bot, 68)[1] + 16), (54, at(bot, 54)[1] - 1)]), fill=WA, outline=OL)
    # the skin tatters along the back and the belly, like weed on a wreck
    tatters(d, [(x, at(bot, x)[1] - 1) for x in range(70, 180, 9)], rnd, WA)
    out = outlined(layer_poly(body, WA), 1.0)
    soft(out, body, [(box_of(top, 3), WAD[:3] + (190,)), ([(90, 120), (196, 140)], WAL[:3] + (110,))], 5)
    sp = new(); sd = ImageDraw.Draw(sp)
    for _ in range(90):
        x, y = rnd.uniform(40, 200), rnd.uniform(90, 160)
        r = rnd.uniform(1.4, 3.6)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([WAD, WAL, (60, 62, 70, 255)])[:3] + (130,))
    out.alpha_composite(clip_to(sp, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # barnacles on its back
    for x in (110, 118, 126, 98):
        y = at(top, x)[1] + 3
        d.polygon(sc([(x - 3.4, y + 2), (x - 2, y - 3), (x + 2, y - 3), (x + 3.4, y + 2)]), fill=(206, 200, 186, 255), outline=OL)
        d.line(sc([(x - 1, y - 2.4), (x + 1, y - 2.4)]), fill=(90, 80, 70, 255), width=lw(1.0))
    # a length of a ship's rope knotted round its middle, the frayed end trailing
    for k in range(2):
        x0 = 132 + k * 6
        yt, yb = at(top, x0)[1], at(bot, x0)[1]
        d.line(sc([(x0, yt - 1), (x0 - 4, yb + 1)]), fill=OL, width=lw(4.6)); d.line(sc([(x0, yt - 1), (x0 - 4, yb + 1)]), fill=ROPE, width=lw(3.0))
        for j in range(7):
            yy = yt + (yb - yt) * j / 6.0
            d.line(sc([(x0 - 1.6 - 4 * j / 6.0, yy - 1), (x0 + 1.4 - 4 * j / 6.0, yy + 1)]), fill=ROPED, width=lw(0.8))
    rp = spline([(130, at(bot, 130)[1] + 1), (124, at(bot, 130)[1] + 14), (110, at(bot, 130)[1] + 22), (104, at(bot, 130)[1] + 30)], 6)
    d.line(sc(rp), fill=OL, width=lw(4.2)); d.line(sc(rp), fill=ROPE, width=lw(2.6))
    ex_, ey_ = rp[-1]
    for k in range(5): d.line(sc([(ex_, ey_), (ex_ - 4 + k * 2, ey_ + 5)]), fill=ROPE, width=lw(0.8))
    # the great jaw of needle teeth
    d.polygon(sc([(hx + 2, hy - 6), (hx - 30, hy + 4), (hx - 26, hy + 14), (hx + 2, hy + 10)]), fill=(70, 20, 26, 255), outline=OL)
    for k in range(8):
        x = hx - 26 + k * 3.8
        d.polygon(sc([(x - 0.9, hy - 4 + k * 1.1 - 4.5), (x, hy + 6), (x + 0.9, hy - 4 + k * 1.1 - 4.5)]), fill=(240, 236, 226, 255), outline=OL)
        d.polygon(sc([(x - 0.9, hy + 12), (x + 1, hy + 2), (x + 1.8, hy + 12)]), fill=(240, 236, 226, 255), outline=OL)
    eye(d, hx - 26, hy - 12, 3.4, iris=(210, 200, 150, 255))
    # the lure: an iron-bent rod off the head, and on its end the little four-paned window, lit
    rod = [(hx - 30, hy - 20), (hx - 34, hy - 52), (hx - 20, hy - 72), (hx - 4, hy - 70)]
    d.line(sc(spline(rod, 6)), fill=OL, width=lw(3.0)); d.line(sc(spline(rod, 6)), fill=(70, 66, 64, 255), width=lw(1.6))
    lantern_window(im, hx - 4, hy - 60, 1.0)
    return im


def angler_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx + 2 * math.sin(t / 4.0), 40 + t * 7.4) for t in range(22)]
    tx, ty = spine[-1]
    fan(d, tx, ty + 2, 60, 120, 22, WAD, OL, 10)
    for s in (-1, 1): d.polygon(sc([(cx + s * 16, 80), (cx + s * 34, 96), (cx + s * 16, 96)]), fill=WA, outline=OL)
    tp, bt = nosed(spine, [20, 24, 20, 16, 12, 8, 4], 0.08)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, WA), 1.0)
    soft(out, body, [([(cx - 6, 40), (cx + 6, 190)], WAD[:3] + (170,))], 5)
    sp = new(); sd = ImageDraw.Draw(sp)
    for _ in range(60):
        x, y = rnd.uniform(cx - 26, cx + 26), rnd.uniform(40, 200)
        r = rnd.uniform(1.4, 3.4)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([WAD, WAL])[:3] + (130,))
    out.alpha_composite(clip_to(sp, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc([(cx - 22, 112), (cx + 22, 108)]), fill=OL, width=lw(4.6)); d.line(sc([(cx - 22, 112), (cx + 22, 108)]), fill=ROPE, width=lw(3.0))
    d.arc(sc([(cx - 22, 34), (cx + 22, 54)]), 180, 360, fill=(240, 236, 226, 255), width=lw(1.6))
    for s in (-1, 1): eye(d, cx + s * 12, 56, 2.8, iris=(210, 200, 150, 255))
    d.line(sc([(cx, 52), (cx, 28)]), fill=OL, width=lw(3.0)); d.line(sc([(cx, 52), (cx, 28)]), fill=(70, 66, 64, 255), width=lw(1.6))
    lantern_window(im, cx, 22, 0.9)
    return im


j = jelly_side(random.Random(5921))
save_all('Fish_Pit_Gulper', outlined(gulper_side(random.Random(5922)), 0.6), outlined(gulper_top(random.Random(5923)), 0.6))
save_all('Fish_Pit_PhantomJelly', outlined(j, 0.6), outlined(j.rotate(90), 0.6))
save_all('Fish_Pit_AsphaltSturgeon', outlined(sturgeon_side(random.Random(5924)), 0.6), outlined(sturgeon_top(random.Random(5925)), 0.6))
save_all('Fish_Pit_WreckerAngler', outlined(angler_side(random.Random(5926)), 0.6), outlined(angler_top(random.Random(5927)), 0.6))
