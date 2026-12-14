# Redraw 594 (14 Dec): four more of the dullest creatures in the roster, two of them land beasts made into sea beasts.
#   WaterwheelWhale  the watermill's arsinoitherium: was a rhino on pillar legs, nothing of the water about it. Now a
#                    sea arsinoitherium, a sirenian giant: a long heavy manatee body with paddle flippers in front and a
#                    dugong's fluke behind instead of hind legs, a low fringed fin down the back, nostrils up on top of
#                    the snout like a hippo's, and the two great hollow horns over its nose ribbed across like the paddles
#                    of a waterwheel, dark oak-brown with wet grain lines and green weed in the ribs.
#   EmberCuttle      the fire station's ember binturong: was a little black weasel with orange spots. Now a sea binturong:
#                    a long otter body in shaggy black fur, every tip glowing like a coal, webbed front paddles, the hind
#                    legs gone into its long prehensile tail and the tail ending in a little fluke curled under, a crest
#                    of lionfish rays down its back tipped with embers, the binturong's tufted ears and white whiskers.
#   Blacksmith       the smithy's blacksmith damselfish: its tail had come out as an empty orange bracket. Now a deep
#                    slate damselfish with a scale net, the back half freckled black like knocked-off scale, a deep forked
#                    tail with an ember edge, a long spiny dorsal and an ember-orange eye.
#   Spookfish        the twilight shelf's spookfish: was a brown cigar with a lamp. Now a spookfish as it is: slender and
#                    dark with silver flanks, long wing-like pectoral fins, a pair of tube eyes looking up and below them a
#                    second pair looking down, each with its blue mirror glinting.
#   python art_redraw594.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def box_of(pts, pad=0):
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return [(min(xs) - pad, min(ys) - pad), (max(xs) + pad, max(ys) + pad)]


def mott(out, body, rnd, n, cols, rmin, rmax, box, blur=1.2):
    g = new(); gd = ImageDraw.Draw(g)
    for _ in range(n):
        x, y = rnd.uniform(box[0], box[2]), rnd.uniform(box[1], box[3])
        r = rnd.uniform(rmin, rmax)
        gd.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=rnd.choice(cols))
    out.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(blur * S)), body))


# ---------------- the waterwheel arsinoitherium
OAK, OAKD, OAKL = (112, 78, 46, 255), (64, 42, 24, 255), (168, 124, 78, 255)
HORN, HORND, HORNL = (196, 172, 128, 255), (120, 96, 62, 255), (236, 220, 180, 255)
WEED = (70, 120, 60, 255)


def horn(d, base, tip, w0, rnd, slats=7, mouth=True):
    """A great hollow horn from base to tip, ribbed across like a wheel's paddles, the open end dark."""
    bx, by = base; tx, ty = tip
    L = math.hypot(tx - bx, ty - by); ux, uy = (tx - bx) / L, (ty - by) / L; nx, ny = -uy, ux
    pts = []
    for k in range(11):
        t = k / 10.0
        cx, cy = bx + (tx - bx) * t - nx * 6 * math.sin(t * math.pi), by + (ty - by) * t - ny * 6 * math.sin(t * math.pi)
        w = w0 * (1 - 0.55 * t)
        pts.append(((cx + nx * w, cy + ny * w), (cx - nx * w, cy - ny * w), (cx, cy), w))
    outline = [p[0] for p in pts] + [p[1] for p in pts][::-1]
    d.polygon(sc(outline), fill=HORN, outline=OL)
    d.line(sc([((p[0][0] + p[2][0]) / 2, (p[0][1] + p[2][1]) / 2) for p in pts[1:-1]]), fill=HORNL, width=lw(1.2))
    for k in range(1, slats + 1):
        i = int(k * 10 / (slats + 1))
        a, b = pts[i][0], pts[i][1]
        d.line(sc([a, b]), fill=HORND, width=lw(1.4))
        if rnd.random() < 0.4: d.ellipse(sc([(a[0] - 1.6, a[1] - 1.6), (a[0] + 1.6, a[1] + 1.6)]), fill=WEED)
    if mouth:
        a, b, c, w = pts[-1]
        d.ellipse(sc([(c[0] - w, c[1] - w * 0.8), (c[0] + w, c[1] + w * 0.8)]), fill=(40, 28, 18, 255), outline=OL)


def arsino_side():
    rnd = random.Random(5941)
    im = new(); d = ImageDraw.Draw(im)
    spine = [(192 - t * 7.6, 118 + 4 * math.sin(t / 5.0 + 0.4)) for t in range(21)]
    top, bot, body = body_of(spine, [24, 34, 46, 52, 50, 42, 30, 18, 10], 0.10)
    tx, ty = spine[-1]
    # the dugong's fluke, a crescent turned a little to show its face
    d.polygon(sc([(tx + 8, ty - 4), (tx - 10, ty - 24), (tx - 24, ty - 26), (tx - 12, ty), (tx - 24, ty + 22), (tx - 10, ty + 20), (tx + 8, ty + 4)]), fill=OAKD, outline=OL)
    # the far flipper
    fx, fy = 150, at(bot, 150)[1]
    d.polygon(sc([(fx + 6, fy - 6), (fx - 6, fy + 18), (fx - 18, fy + 20), (fx - 10, fy - 4)]), fill=OAKD, outline=OL)
    # the fringed fin down the back
    fr = []
    for x in range(150, 50, -4):
        px, py = at(top, x)
        fr.append((px, py + 2)); fr.append((px - 2, py - 6 - 2 * math.sin(x / 7.0)))
    d.polygon(sc(fr + [at(top, 50), at(top, 150)]), fill=OAKD, outline=OL)
    out = outlined(layer_poly(body, OAK), 1.0)
    soft(out, body, [(box_of(top, 6), OAKD[:3] + (160,)), ([(50, 126), (196, 160)], OAKL[:3] + (150,))], 6)
    mott(out, body, rnd, 50, [OAKD[:3] + (120,), OAKL[:3] + (90,)], 2, 6, (40, 80, 200, 150))
    g = new(); gd = ImageDraw.Draw(g)   # the wet grain lines along it, like oak
    for k in range(6):
        y0 = 96 + k * 9
        gd.line(sc(spline([(196, y0 + rnd.uniform(-2, 2)), (150, y0 + 4 + rnd.uniform(-3, 3)), (100, y0 + rnd.uniform(-3, 3)), (40, y0 + 6 + rnd.uniform(-3, 3))], 8)), fill=OAKD[:3] + (150,), width=lw(0.9))
    for k in range(5):   # water running off its flank
        x = 80 + k * 22
        gd.line(sc([(x, at(top, x)[1] + 10), (x - 2, at(top, x)[1] + 24)]), fill=(200, 220, 230, 120), width=lw(0.8))
    out.alpha_composite(clip_to(g, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the near flipper, a broad paddle with its three nail-stubs
    fx, fy = 146, at(bot, 146)[1] - 4
    fl = [(fx + 10, fy - 6), (fx + 4, fy + 22), (fx - 8, fy + 30), (fx - 20, fy + 26), (fx - 12, fy - 2)]
    d.polygon(sc(fl), fill=OAK, outline=OL)
    for k in range(3): d.ellipse(sc([(fx - 14 + k * 6, fy + 24 - k * 2), (fx - 10 + k * 6, fy + 28 - k * 2)]), fill=HORNL, outline=OL)
    # the head: the horns over the nose, a little pair behind, the hippo nostrils, the small eye, a fringe of barbels
    hx, hy = spine[0]
    horn(d, (hx - 26, hy - 18), (hx + 22, hy - 58), 12, rnd, slats=6)
    horn(d, (hx - 14, hy - 16), (hx + 30, hy - 50), 11, rnd, slats=6)
    horn(d, (hx - 44, hy - 22), (hx - 40, hy - 40), 5, rnd, slats=2, mouth=False)
    d.ellipse(sc([(hx - 6, hy - 18), (hx + 2, hy - 13)]), fill=OAKD, outline=OL)
    eye(d, hx - 34, hy - 6, 3.2, iris=(60, 40, 20, 255))
    for k in range(5):
        x = hx - 4 - k * 4
        d.line(sc([(x, hy + 14), (x - 2, hy + 22 + k % 2 * 3)]), fill=OAKD, width=lw(1.2))
    d.line(sc([(hx - 2, hy + 8), (hx - 22, hy + 10)]), fill=OL, width=lw(1.2))
    return im


def arsino_top():
    rnd = random.Random(5942)
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx + 3 * math.sin(t / 4.0), 34 + t * 7.4) for t in range(21)]
    tx, ty = spine[-1]
    d.polygon(sc([(tx - 6, ty - 6), (tx - 32, ty + 10), (tx - 26, ty + 18), (tx, ty + 10), (tx + 26, ty + 18), (tx + 32, ty + 10), (tx + 6, ty - 6)]), fill=OAKD, outline=OL)
    for s in (-1, 1):
        y = 70
        d.polygon(sc([(cx + s * 22, y - 6), (cx + s * 50, y + 14), (cx + s * 50, y + 24), (cx + s * 22, y + 12)]), fill=OAK, outline=OL)
    tp, bt = nosed(spine, [22, 32, 44, 50, 48, 40, 28, 16, 8], 0.10)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, OAK), 1.0)
    soft(out, body, [([(cx - 6, 30), (cx + 6, 170)], OAKD[:3] + (170,)), ([(cx - 40, 60), (cx - 20, 150)], OAKL[:3] + (90,))], 5)
    mott(out, body, rnd, 50, [OAKD[:3] + (120,), OAKL[:3] + (90,)], 2, 6, (60, 30, 160, 190))
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(-2, 3):
        gd.line(sc(spline([(cx + k * 9, 44), (cx + k * 11 + rnd.uniform(-2, 2), 100), (cx + k * 7, 170)], 8)), fill=OAKD[:3] + (140,), width=lw(0.9))
    out.alpha_composite(clip_to(g, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for x in range(int(cx - 2), int(cx + 3), 4): pass
    for y in range(64, 160, 5):   # the fringe down the back seen from above
        d.line(sc([(cx - 2, y), (cx + 2, y + 3)]), fill=OAKD, width=lw(1.4))
    for s in (-1, 1):
        horn(d, (cx + s * 7, 44), (cx + s * 12, 4), 8, rnd)
        eye(d, cx + s * 16, 48, 2.6, iris=(60, 40, 20, 255))
        d.ellipse(sc([(cx + s * 5 - 2.4, 30), (cx + s * 5 + 2.4, 35)]), fill=OAKD, outline=OL)
    return im


# ---------------- the ember binturong
FUR, FURD, FURL = (34, 30, 30, 255), (14, 12, 12, 255), (74, 66, 62, 255)
EMB, EMBL = (255, 130, 30, 255), (255, 220, 120, 255)


def furry(out, body, rnd, top, bot, n=420):
    """Shaggy fur: short strokes laid back along the body, a share of the tips glowing."""
    g = new(); gd = ImageDraw.Draw(g)
    glow = new(); gl = ImageDraw.Draw(glow)
    xs = [p[0] for p in top]; x0, x1 = min(xs), max(xs)
    for _ in range(n):
        x = rnd.uniform(x0, x1)
        yt, yb = at(top, x)[1], at(bot, x)[1]
        y = rnd.uniform(yt, yb)
        L = rnd.uniform(4, 8)
        col = rnd.choice([FURD, FURL, FUR])
        gd.line(sc([(x, y), (x - L, y + rnd.uniform(-1.5, 2.5))]), fill=col, width=lw(1.0))
        if rnd.random() < 0.09 and y < (yt + yb) / 2 + 4:
            gd.ellipse(sc([(x - L - 1, y - 1), (x - L + 1, y + 1)]), fill=EMB)
            gl.ellipse(sc([(x - L - 2.4, y - 2.4), (x - L + 2.4, y + 2.4)]), fill=(255, 120, 20, 90))
    out.alpha_composite(clip_to(g, body))
    return glow.filter(ImageFilter.GaussianBlur(2 * S))


def binturong_side():
    rnd = random.Random(5943)
    im = new(); d = ImageDraw.Draw(im)
    # the long body, then the long tail curling down and under, ending in a little fluke
    spine = [(178 - t * 7.0, 110 + 3 * math.sin(t / 3.0)) for t in range(14)]
    tail = spline([spine[-1], (70, 118), (46, 128), (28, 146), (30, 168), (48, 176), (62, 168)], 8)
    top, bot, body = body_of(spine, [20, 26, 32, 34, 32, 26, 20], 0.16)
    tt, tb = nosed(tail, [18, 14, 11, 9, 7, 5], 0.02)
    tailp = poly(tt, tb)
    ex, ey = tail[-1]
    d.polygon(sc([(ex - 4, ey - 2), (ex + 10, ey - 12), (ex + 6, ey), (ex + 12, ey + 10), (ex - 2, ey + 3)]), fill=FUR, outline=OL)   # the little fluke
    # the far paddle
    d.polygon(sc([(146, 124), (138, 140), (126, 144), (132, 124)]), fill=FURD, outline=OL)
    lay = new(); ImageDraw.Draw(lay).polygon(sc(body), fill=FUR); ImageDraw.Draw(lay).polygon(sc(tailp), fill=FUR)
    both = body + tailp
    m = Image.new('L', lay.size, 0); md = ImageDraw.Draw(m); md.polygon(sc(body), fill=255); md.polygon(sc(tailp), fill=255)
    out = outlined(lay, 1.0)
    def clipm(layer):
        layer.putalpha(ImageChops.multiply(layer.split()[3], m)); return layer
    g1 = furry(new(), body, rnd, top, bot)
    fur = new(); g2 = furry(fur, body, rnd, top, bot, 380)
    out.alpha_composite(fur)
    tf = new(); tfd = ImageDraw.Draw(tf)
    for i in range(1, len(tail) - 1, 1):
        x, y = tail[i]
        for _ in range(3):
            tfd.line(sc([(x + rnd.uniform(-4, 4), y + rnd.uniform(-5, 5)), (x + rnd.uniform(-8, 0), y + rnd.uniform(-2, 6))]), fill=rnd.choice([FURD, FURL]), width=lw(1.0))
    out.alpha_composite(clipm(tf))
    # the crest of lionfish rays down the back, ember-tipped
    cr = new(); cd = ImageDraw.Draw(cr)
    for k, x in enumerate(range(156, 84, -9)):
        px, py = at(top, x)
        L = 22 - abs(k - 3) * 2.0
        tip = (px - 6, py - L)
        cd.polygon(sc([(px + 2, py + 2), tip, (px - 4, py + 2)]), fill=(70, 40, 30, 200))
        cd.line(sc([(px, py + 2), tip]), fill=FURD, width=lw(1.4))
        cd.ellipse(sc([(tip[0] - 1.8, tip[1] - 1.8), (tip[0] + 1.8, tip[1] + 1.8)]), fill=EMB, outline=OL)
        g2 = Image.alpha_composite(g2, Image.new('RGBA', g2.size, (0, 0, 0, 0)))
        ImageDraw.Draw(g1).ellipse(sc([(tip[0] - 3, tip[1] - 3), (tip[0] + 3, tip[1] + 3)]), fill=(255, 120, 20, 90))
    im.alpha_composite(cr)
    im.alpha_composite(out)
    im.alpha_composite(g1.filter(ImageFilter.GaussianBlur(1.6 * S)))
    d = ImageDraw.Draw(im)
    # the near paddle, webbed, with the claws showing at the edge
    px, py = 140, at(bot, 140)[1] - 4
    d.polygon(sc([(px + 8, py - 4), (px + 2, py + 18), (px - 10, py + 24), (px - 16, py + 18), (px - 8, py - 2)]), fill=FUR, outline=OL)
    for k in range(4): d.line(sc([(px - 13 + k * 4, py + 21 - k), (px - 15 + k * 4, py + 25 - k)]), fill=(220, 210, 190, 255), width=lw(0.9))
    for k in range(3): d.line(sc([(px - 2, py + 2), (px - 12 + k * 5, py + 21 - k)]), fill=FURL, width=lw(0.6))
    # the head: the round binturong face, the tufted ears rimmed white, the red-brown eyes, the whiskers
    hx, hy = spine[0]
    hx -= 4
    d.ellipse(sc([(hx - 22, hy - 15), (hx + 6, hy + 11)]), fill=FUR, outline=OL)
    d.polygon(sc([(hx, hy - 6), (hx + 14, hy - 1), (hx + 14, hy + 5), (hx, hy + 9)]), fill=FUR, outline=OL)   # the muzzle
    for _ in range(40):
        x, y = hx - 18 + rnd.uniform(0, 20), hy - 12 + rnd.uniform(0, 20)
        d.line(sc([(x, y), (x - 4, y + rnd.uniform(-1, 2))]), fill=rnd.choice([FURD, FURL]), width=lw(0.9))
    for ex2 in (hx - 16, hx - 6):
        d.polygon(sc([(ex2 - 4, hy - 12), (ex2, hy - 26), (ex2 + 4, hy - 12)]), fill=FUR, outline=OL)
        d.line(sc([(ex2, hy - 26), (ex2 + 1, hy - 30)]), fill=FURL, width=lw(1.2))
        d.line(sc([(ex2 - 3, hy - 14), (ex2, hy - 24)]), fill=(220, 216, 206, 255), width=lw(0.8))
    eye(d, hx - 3, hy - 4, 3.0, iris=(170, 60, 30, 255))
    d.ellipse(sc([(hx + 11, hy - 2), (hx + 16, hy + 2)]), fill=FURD, outline=OL)
    for k in range(5):
        a = math.radians(-20 + k * 10)
        d.line(sc([(hx + 8, hy + 4), (hx + 8 + math.cos(a) * 18, hy + 4 + math.sin(a) * 10)]), fill=(236, 232, 222, 255), width=lw(0.6))
    return im


def binturong_top():
    rnd = random.Random(5944)
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 44 + t * 7.0) for t in range(14)]
    tail = spline([spine[-1], (cx + 4, 150), (cx + 14, 172), (cx + 30, 186), (cx + 46, 184), (cx + 50, 172)], 8)
    tp, bt = nosed(spine, [20, 26, 32, 34, 32, 26, 20], 0.16)
    body = poly(tp, bt)
    tt, tb = nosed(tail, [18, 14, 11, 9, 7, 5], 0.02)
    tailp = poly(tt, tb)
    ex, ey = tail[-1]
    d.polygon(sc([(ex - 2, ey + 4), (ex - 10, ey - 8), (ex, ey - 4), (ex + 10, ey - 8), (ex + 2, ey + 4)]), fill=FUR, outline=OL)
    for s in (-1, 1):
        d.polygon(sc([(cx + s * 14, 66), (cx + s * 34, 76), (cx + s * 36, 88), (cx + s * 14, 80)]), fill=FUR, outline=OL)
    lay = new(); ImageDraw.Draw(lay).polygon(sc(body), fill=FUR); ImageDraw.Draw(lay).polygon(sc(tailp), fill=FUR)
    out = outlined(lay, 1.0)
    g = new(); gd = ImageDraw.Draw(g); glow = new(); gl = ImageDraw.Draw(glow)
    for _ in range(520):
        y = rnd.uniform(40, 140); x = cx + rnd.uniform(-15, 15) * (1 - abs(y - 90) / 90.0)
        L = rnd.uniform(4, 7)
        gd.line(sc([(x, y), (x + rnd.uniform(-2, 2), y + L)]), fill=rnd.choice([FURD, FURL, FUR]), width=lw(1.0))
        if rnd.random() < 0.07:
            gd.ellipse(sc([(x - 1, y + L - 1), (x + 1, y + L + 1)]), fill=EMB)
            gl.ellipse(sc([(x - 2.4, y + L - 2.4), (x + 2.4, y + L + 2.4)]), fill=(255, 120, 20, 90))
    out.alpha_composite(clip_to(g, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for k, y in enumerate(range(58, 128, 10)):   # the crest of rays seen from above, a line of embers
        d.line(sc([(cx - 3, y), (cx + 3, y + 4)]), fill=FURD, width=lw(1.6))
        d.ellipse(sc([(cx + 1.4, y + 2.4), (cx + 4.4, y + 5.4)]), fill=EMB, outline=OL)
        gl.ellipse(sc([(cx, y + 1), (cx + 6, y + 7)]), fill=(255, 120, 20, 90))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(2 * S)))
    hx, hy = spine[0]
    for s in (-1, 1):
        d.polygon(sc([(cx + s * 8, hy + 6), (cx + s * 14, hy - 6), (cx + s * 16, hy + 8)]), fill=FUR, outline=OL)
        d.line(sc([(cx + s * 14, hy - 6), (cx + s * 15, hy - 10)]), fill=FURL, width=lw(1.2))
        eye(d, cx + s * 6, hy + 2, 2.4, iris=(170, 60, 30, 255))
        for k in range(4):
            a = math.radians(-90 + s * (50 + k * 12))
            d.line(sc([(cx + s * 3, hy - 6), (cx + s * 3 + math.cos(a) * 20 * s * s, hy - 6 + math.sin(a) * 14)]), fill=(236, 232, 222, 255), width=lw(0.6))
    d.ellipse(sc([(cx - 3, hy - 9), (cx + 3, hy - 5)]), fill=FURD, outline=OL)
    return im


# ---------------- the blacksmith damselfish
SL, SLD, SLL = (66, 72, 82, 255), (30, 34, 40, 255), (120, 128, 140, 255)


def smith_side():
    rnd = random.Random(5945)
    im = new(); d = ImageDraw.Draw(im)
    spine = [(178 - t * 6.4, 112) for t in range(20)]
    top, bot, body = body_of(spine, [30, 60, 76, 78, 70, 54, 34, 18, 14], 0.16)
    tx, ty = spine[-1]
    # the deep forked tail, ember-edged
    tl = [(tx + 6, ty - 8), (tx - 22, ty - 38), (tx - 30, ty - 36), (tx - 14, ty), (tx - 30, ty + 36), (tx - 22, ty + 38), (tx + 6, ty + 8)]
    d.polygon(sc(tl), fill=SLD, outline=OL)
    for k in range(9):
        t = k / 8.0
        d.line(sc([(tx + 2, ty), (tx - 24 + 10 * (1 - abs(2 * t - 1)), ty - 36 + 72 * t)]), fill=SL, width=lw(0.7))
    d.line(sc([(tx - 22, ty - 38), (tx - 30, ty - 36), (tx - 14, ty), (tx - 30, ty + 36), (tx - 22, ty + 38)]), fill=EMB, width=lw(1.4))
    # the long spiny dorsal and the anal fin
    dor = []
    for x in range(160, 64, -6):
        px, py = at(top, x)
        dor.append((px, py + 2)); dor.append((px - 3, py - 12 + (2 if x < 90 else 0) - (6 if x < 90 else 0)))
    d.polygon(sc(dor + [at(top, 64), at(top, 160)]), fill=SLD, outline=OL)
    for x in range(160, 92, -6):
        px, py = at(top, x); d.line(sc([(px, py + 2), (px - 3, py - 12)]), fill=SLL, width=lw(0.7))
    an = [at(bot, 110), (100, at(bot, 100)[1] + 18), (70, at(bot, 70)[1] + 14), at(bot, 66)]
    d.polygon(sc(an), fill=SLD, outline=OL)
    out = outlined(layer_poly(body, SL), 1.0)
    soft(out, body, [(box_of(top, 8), SLD[:3] + (150,)), ([(70, 112), (180, 150)], SLL[:3] + (130,))], 6)
    g = new(); gd = ImageDraw.Draw(g)   # the scale net
    for i in range(-14, 30):
        gd.line(sc([(40 + i * 7, 60), (40 + i * 7 + 60, 170)]), fill=SLD[:3] + (90,), width=lw(0.6))
        gd.line(sc([(40 + i * 7, 170), (40 + i * 7 + 60, 60)]), fill=SLD[:3] + (90,), width=lw(0.6))
    for _ in range(60):   # the back half freckled black, the scale knocked off hot iron, a few glowing
        x = rnd.uniform(60, 120); y = rnd.uniform(at(top, x)[1], at(bot, x)[1])
        r = rnd.uniform(1.2, 2.6)
        gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(10, 10, 12, 230) if rnd.random() < 0.85 else EMB)
    out.alpha_composite(clip_to(g, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = spine[0]
    px, py = 138, 120
    pf = new(); ImageDraw.Draw(pf).polygon(sc([(px, py - 6), (px - 22, py + 2), (px - 18, py + 10), (px, py + 4)]), fill=SLL[:3] + (120,), outline=OL)
    im.alpha_composite(pf); d = ImageDraw.Draw(im)
    for k in range(4): d.line(sc([(px, py), (px - 20, py + 2 + k * 2.4)]), fill=SLD, width=lw(0.5))   # the pectoral
    d.polygon(sc([(146, at(bot, 146)[1] - 2), (136, at(bot, 136)[1] + 18), (130, at(bot, 130)[1])]), fill=SLD, outline=OL)  # the pelvic
    d.arc(sc([(hx - 30, hy - 26), (hx + 2, hy + 22)]), 300, 60, fill=SLD, width=lw(1.4))   # the gill cover
    eye(d, hx - 12, hy - 8, 5.0, iris=(240, 120, 20, 255))
    d.line(sc([(hx - 2, hy + 4), (hx + 2, hy + 3)]), fill=OL, width=lw(1.4))
    return im


def smith_top():
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 26 + t * 7.4) for t in range(20)]
    tx, ty = spine[-1]
    d.polygon(sc([(tx - 3, ty - 6), (tx - 12, ty + 24), (tx, ty + 12), (tx + 12, ty + 24), (tx + 3, ty - 6)]), fill=SLD, outline=OL)
    d.line(sc([(tx - 12, ty + 24), (tx, ty + 12), (tx + 12, ty + 24)]), fill=EMB, width=lw(1.2))
    for s in (-1, 1):
        d.polygon(sc([(cx + s * 12, 60), (cx + s * 30, 74), (cx + s * 26, 80), (cx + s * 12, 70)]), fill=SLD, outline=OL)
    tp, bt = nosed(spine, [12, 24, 30, 30, 26, 20, 12, 7, 5], 0.16)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, SL), 1.0)
    soft(out, body, [([(cx - 4, 30), (cx + 4, 160)], SLD[:3] + (200,))], 3)
    rnd = random.Random(5946)
    g = new(); gd = ImageDraw.Draw(g)
    for _ in range(40):
        y = rnd.uniform(90, 150); x = cx + rnd.uniform(-10, 10)
        gd.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=(10, 10, 12, 230))
    out.alpha_composite(clip_to(g, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc([(cx, 50), (cx, 150)]), fill=SLD, width=lw(2.2))
    for s in (-1, 1): eye(d, cx + s * 9, 38, 3.4, iris=(240, 120, 20, 255))
    return im


# ---------------- the spookfish
SP, SPD, SPL = (60, 44, 40, 255), (28, 20, 20, 255), (196, 204, 214, 255)
MIR = (120, 200, 255, 255)


def spook_side():
    rnd = random.Random(5947)
    im = new(); d = ImageDraw.Draw(im)
    spine = [(196 - t * 8.0, 112 + 2 * math.sin(t / 3.0)) for t in range(21)]
    top, bot, body = body_of(spine, [14, 22, 26, 26, 24, 20, 16, 10, 6], 0.16)
    tx, ty = spine[-1]
    tailfan(d, tx + 4, ty, 14, 22, SPD, SP, 9)
    # the long wing pectoral, far one first
    d.polygon(sc([(150, 118), (60, 146), (54, 150), (66, 152), (146, 124)]), fill=(80, 60, 60, 150), outline=OL)
    d.polygon(sc([(70, at(top, 70)[1] + 2), (62, at(top, 62)[1] - 10), (54, at(top, 54)[1] + 2)]), fill=SPD, outline=OL)   # the dorsal, far back
    d.polygon(sc([(74, at(bot, 74)[1] - 2), (64, at(bot, 64)[1] + 10), (52, at(bot, 52)[1] - 2)]), fill=SPD, outline=OL)
    out = outlined(layer_poly(body, SP), 1.0)
    soft(out, body, [(box_of(top, 6), SPD[:3] + (190,)), ([(40, 108), (190, 124)], SPL[:3] + (190,))], 4)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(18):
        x = 186 - k * 8
        gd.ellipse(sc([(x - 1.2, at(bot, x)[1] - 5), (x + 1.2, at(bot, x)[1] - 3)]), fill=(150, 220, 255, 200))   # the little lights down the belly
    out.alpha_composite(clip_to(g, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    wf = new(); ImageDraw.Draw(wf).polygon(sc(spline([(150, 114), (110, 124), (70, 138), (52, 150), (66, 156), (104, 140), (146, 124)], 6)), fill=(150, 116, 110, 130), outline=OL)
    im.alpha_composite(wf); d = ImageDraw.Draw(im)
    for k in range(8): d.line(sc([(148, 118), (56 + k * 6, 151 - k * 2.0)]), fill=(196, 170, 160, 200), width=lw(0.5))
    hx, hy = spine[0]
    # the two pairs of eyes: a tube looking up, and below it the mirror eye looking down
    d.rectangle(sc([(hx - 20, hy - 22), (hx - 10, hy - 6)]), fill=SPL, outline=OL)
    d.ellipse(sc([(hx - 21, hy - 26), (hx - 9, hy - 18)]), fill=(20, 40, 60, 255), outline=OL)
    d.ellipse(sc([(hx - 18, hy - 25), (hx - 13, hy - 22)]), fill=(140, 220, 255, 255))
    d.ellipse(sc([(hx - 22, hy + 2), (hx - 8, hy + 12)]), fill=SPL, outline=OL)
    gw = new(); ImageDraw.Draw(gw).ellipse(sc([(hx - 26, hy - 2), (hx - 4, hy + 18)]), fill=(120, 200, 255, 150))
    im.alpha_composite(gw.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.chord(sc([(hx - 20, hy + 4), (hx - 10, hy + 12)]), 0, 180, fill=MIR, outline=OL)
    d.line(sc([(hx - 2, hy + 2), (hx + 4, hy + 1)]), fill=OL, width=lw(1.2))
    return im


def spook_top():
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 20 + t * 8.2) for t in range(21)]
    tx, ty = spine[-1]
    tailfan(d, cx, ty - 4, 10, 18, SPD, SP, 7, back=1) if False else d.polygon(sc([(tx - 3, ty - 6), (tx - 10, ty + 14), (tx, ty + 8), (tx + 10, ty + 14), (tx + 3, ty - 6)]), fill=SPD, outline=OL)
    for s in (-1, 1):
        d.polygon(sc([(cx + s * 8, 48), (cx + s * 40, 130), (cx + s * 40, 140), (cx + s * 6, 60)]), fill=(120, 90, 90, 170), outline=OL)
    tp, bt = nosed(spine, [10, 14, 16, 16, 14, 12, 9, 6, 4], 0.16)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, SP), 1.0)
    soft(out, body, [([(cx - 3, 20), (cx + 3, 180)], SPD[:3] + (200,))], 3)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        d.ellipse(sc([(cx + s * 4 - 4, 28), (cx + s * 4 + 4, 38)]), fill=(20, 40, 60, 255), outline=OL)
        d.ellipse(sc([(cx + s * 4 - 2, 30), (cx + s * 4 + 1, 33)]), fill=(140, 220, 255, 255))
        d.ellipse(sc([(cx + s * 10 - 3, 34), (cx + s * 10 + 3, 42)]), fill=MIR, outline=OL)
    return im


save_all('Fish_Pit_WaterwheelWhale', outlined(arsino_side(), 0.6), outlined(arsino_top(), 0.6))
save_all('Fish_Pit_EmberCuttle', outlined(binturong_side(), 0.6), outlined(binturong_top(), 0.6))
save_all('Fish_Pit_Blacksmith', outlined(smith_side(), 0.6), outlined(smith_top(), 0.6))
save_all('Fish_Pit_Spookfish', outlined(spook_side(), 0.6), outlined(spook_top(), 0.6))
