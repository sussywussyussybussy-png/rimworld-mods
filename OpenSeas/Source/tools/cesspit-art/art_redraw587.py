# Redraw 587: four more of the plainest creatures, given back what their descriptions say they are. The matinee
# flashlight fish of the drowned cinema (a deep velvet-black fish, its fins trimmed red and gold like the cinema's
# curtains, under each eye the great bean of blue-white light, a black shutter-lid half over it, and the beam thrown
# ahead like a projector's), the seep mussel of the tar pits (a long mussel, brown periostracum ringed with growth
# lines, gaping a little on its orange mantle and gills, white mats of oil-eating bacteria on it, its byssus threads
# holding to a lump of tar), the hush ray of the pressing dark (near black and velvet, its leading edges combed into a
# soft fringe like an owl's silent feathers, faint rings of moved water round it) and the coal tardigrade of the
# railway station (a real water bear now and not an armadillo: a plump, creased, half-see-through charcoal barrel on
# four pairs of stubby legs with hooked claws, a round sucking snout with stylets, ember spots glowing in its sides).
#   python art_redraw587.py <OpenSeas Textures>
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


def oval(cx, cy, rx, ry, a=0.0, n=32):
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + math.cos(t) * rx * ca - math.sin(t) * ry * sa, cy + math.cos(t) * rx * sa + math.sin(t) * ry * ca)
            for t in [k * 2 * math.pi / n for k in range(n)]]


def beam(im, x, y, ang, L, w0, w1, col):
    # a cone of light from (x,y) along ang, blurred
    g = new(); gd = ImageDraw.Draw(g)
    ca, sa = math.cos(ang), math.sin(ang)
    pts = [(x - sa * w0, y + ca * w0), (x + ca * L - sa * w1, y + sa * L + ca * w1), (x + ca * L + sa * w1, y + sa * L - ca * w1), (x + sa * w0, y - ca * w0)]
    gd.polygon(sc(pts), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(5 * S)))


# ---------------- the matinee flashlight fish
VB, VBD, VBL = (34, 32, 44, 255), (16, 14, 22, 255), (70, 68, 92, 255)
CUR, GOLD = (150, 24, 40, 255), (226, 180, 70, 255)
LITE, LITEC = (220, 246, 255, 255), (130, 220, 255, 255)


def trim(d, pts, w=1.6):
    d.line(sc(pts), fill=CUR, width=lw(w * 1.6))
    d.line(sc(pts), fill=GOLD, width=lw(w * 0.6))


def matinee_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(170 - t * 4.8, 112 + math.sin(t / 25 * 2.0) * 2) for t in range(26)]
    top, bot, body = body_of(spine, [44, 56, 56, 48, 34, 18, 10], 0.2)
    tx, ty = spine[-1]
    tailfan(d, tx + 4, ty, 26, 30, VBD, VBL, 9)
    trim(d, [(tx - 22, ty - 26), (tx - 30, ty), (tx - 22, ty + 26)])
    # the two dorsals, spiny then soft, and the anal fin
    d1 = [(144, at(top, 144)[1] + 2), (138, at(top, 138)[1] - 16), (126, at(top, 126)[1] - 20), (112, at(top, 112)[1] - 12), (106, at(top, 106)[1] + 2)]
    d2 = [(98, at(top, 98)[1] + 2), (90, at(top, 90)[1] - 18), (70, at(top, 70)[1] - 14), (64, at(top, 64)[1] + 2)]
    an = [(100, at(bot, 100)[1] - 2), (92, at(bot, 92)[1] + 16), (72, at(bot, 72)[1] + 12), (66, at(bot, 66)[1] - 2)]
    for f in (d1, d2, an):
        d.polygon(sc(f), fill=VBD, outline=OL); trim(d, f[1:-1])
    out = outlined(layer_poly(body, VB), 1.0)
    soft(out, body, [([(60, 70), (170, 100)], VBL[:3] + (120,)), ([(60, 124), (170, 150)], VBD[:3] + (160,))], 6)
    v = new(); vd = ImageDraw.Draw(v)   # the velvet: a nap of tiny pale scales
    for _ in range(160):
        x, y = rnd.uniform(48, 168), rnd.uniform(64, 156)
        vd.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(140, 140, 190, 70))
    out.alpha_composite(clip_to(v, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for k in range(14):   # the lateral line, pale dots
        x = 150 - k * 7; y = at(top, x)[1] + 16 + k * 0.4
        d.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=(170, 200, 230, 200))
    hx, hy = max(top + bot, key=lambda q: q[0])
    fan(d, hx - 34, hy + 8, 110, 200, 20, VBD, VBL, 8)
    trim(d, [(hx - 50, hy + 22), (hx - 40, hy + 30)], 1.2)
    ex, ey = hx - 16, hy - 10
    eye(d, ex, ey, 6.4, iris=(40, 60, 90, 255))
    # the light organ: a bean under the eye, glowing, with its black shutter half drawn up
    beam(im, ex + 2, ey + 13, -0.05, 120, 4, 26, LITEC[:3] + (60,))
    glowe(im, [([(ex - 14, ey + 4), (ex + 10, ey + 22)], LITEC[:3] + (200,))], 4)
    d = ImageDraw.Draw(im)
    bean = oval(ex - 2, ey + 13, 9, 5, 0.12, 24)
    d.polygon(sc(bean), fill=LITE, outline=(80, 170, 220, 255))
    lid = [p for p in bean if p[1] > ey + 13]
    d.polygon(sc(lid), fill=VBD, outline=OL)
    d.line(sc([(hx - 2, hy + 4), (hx - 10, hy + 6)]), fill=OL, width=lw(1.2))
    return im


def matinee_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1):
        fan(d, cx + s * 18, 82, 180 if s < 0 else -40, 220 if s < 0 else 0, 22, VBD, VBL, 8)
        beam(im, cx + s * 16, 52, -math.pi / 2 + s * 0.08, 60, 4, 20, LITEC[:3] + (55,))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(cx, 172), (cx - 22, 206), (cx, 196), (cx + 22, 206)]), fill=VBD, outline=OL)
    trim(d, [(cx - 22, 206), (cx, 196), (cx + 22, 206)])
    spine = [(cx, 36 + t * 5.4) for t in range(26)]
    tp, bt = nosed(spine, [26, 30, 28, 22, 14, 8, 6], 0.2)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, VB), 1.0)
    soft(out, body, [([(cx - 6, 40), (cx + 6, 170)], VBL[:3] + (90,))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc([(cx, 74), (cx, 166)]), fill=CUR, width=lw(2.0))
    d.line(sc([(cx, 74), (cx, 166)]), fill=GOLD, width=lw(0.7))
    for s in (-1, 1):
        glowe(im, [([(cx + s * 16 - 8, 52), (cx + s * 16 + 8, 70)], LITEC[:3] + (200,))], 4)
        d = ImageDraw.Draw(im)
        d.polygon(sc(oval(cx + s * 16, 60, 4, 7, 0, 20)), fill=LITE, outline=(80, 170, 220, 255))
        eye(d, cx + s * 13, 48, 4.4, iris=(40, 60, 90, 255))
    return im


# ---------------- the seep mussel
PER, PERD, PERL = (112, 80, 44, 255), (66, 44, 24, 255), (168, 130, 80, 255)
NAC = (200, 210, 220, 255)
MAN, MAND = (240, 140, 70, 255), (190, 90, 40, 255)
BAC = (246, 244, 236, 200)
TAR, TARL = (18, 16, 20, 255), (70, 60, 90, 255)


def growth(d, cx, cy, rx, ry, a, n, col, start=200, end=340):
    for k in range(1, n + 1):
        f = k / (n + 1)
        bx = [(cx - rx * f * 1.0, cy - ry * f), (cx + rx * f * 1.0, cy + ry * f)]
        pts = [p for p in oval(cx - rx * (1 - f) * 0.7 * math.cos(a), cy - rx * (1 - f) * 0.7 * math.sin(a), rx * f, ry * f, a, 40)]
        d.line(sc(pts + pts[:1]), fill=col, width=lw(0.7))


def mats(out, body, rnd, n, box):
    g = new(); gd = ImageDraw.Draw(g)
    for _ in range(n):
        x, y = rnd.uniform(box[0], box[2]), rnd.uniform(box[1], box[3]); r = rnd.uniform(3, 8)
        blob = [(x + math.cos(t) * r * rnd.uniform(0.6, 1.2), y + math.sin(t) * r * rnd.uniform(0.5, 1.0)) for t in [k * 0.8 for k in range(8)]]
        gd.polygon(sc(blob), fill=BAC)
    out.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(0.8 * S)), body))


def mussel_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    # the tar it holds to, and the byssus threads
    tar = spline([(40, 196), (60, 176), (96, 170), (130, 178), (150, 196), (40, 196)], 6)
    d.polygon(sc(tar), fill=TAR, outline=OL)
    d.arc(sc([(64, 174), (110, 190)]), 200, 300, fill=TARL, width=lw(1.4))
    for k in range(9):
        x0 = 92 + k * 2.4; x1 = 60 + k * 9 + rnd.uniform(-3, 3)
        d.line(sc(spline([(x0, 140), (x0 - 4 + k, 158), (x1, 178)], 6)), fill=(210, 190, 120, 255), width=lw(0.8))
    # the shell: long, the beak at the left, gaping a little along the belly
    a = -0.12
    shell = oval(116, 112, 84, 30, a, 48)
    shell = [(x - (12 if x < 60 else 0) * 0, y) for x, y in shell]
    # gape: orange mantle edge showing along the lower edge
    out = outlined(layer_poly(shell, PER), 1.0)
    soft(out, shell, [([(50, 80), (200, 108)], PERL[:3] + (150,)), ([(50, 120), (200, 150)], PERD[:3] + (170,))], 6)
    g = ImageDraw.Draw(out)
    growth(g, 116, 112, 84, 30, a, 7, PERD[:3] + (200,))
    mats(out, shell, rnd, 9, (60, 84, 190, 130))
    # tar smeared over the beak end
    t = new(); td = ImageDraw.Draw(t)
    td.ellipse(sc([(24, 96), (70, 136)]), fill=TAR[:3] + (230,))
    td.ellipse(sc([(150, 82), (168, 92)]), fill=TAR[:3] + (200,))
    out.alpha_composite(clip_to(t.filter(ImageFilter.GaussianBlur(2 * S)), shell))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.arc(sc([(34, 100), (60, 120)]), 120, 300, fill=TARL, width=lw(1.0))
    # the gape along the belly: a dark slit, the frilled orange mantle edge and the gills just showing
    lowp = [p for p in shell if p[1] > 112 + (p[0] - 116) * math.tan(a) + 18 and 60 < p[0] < 182]
    lowp.sort(key=lambda p: p[0])
    d.line(sc(lowp), fill=OL, width=lw(4.6))
    d.line(sc([(x, y - 1) for x, y in lowp]), fill=MAND, width=lw(3.0))
    for k in range(0, len(lowp), 1):
        x, y = lowp[k]
        d.ellipse(sc([(x - 2.6, y - 3.6), (x + 2.6, y + 0.6)]), fill=MAN)
    # the clear water it makes, a shimmer over it
    for k in range(3):
        d.arc(sc([(60 - k * 10, 50 - k * 8), (180 + k * 10, 110 + k * 4)]), 200, 340, fill=(190, 230, 255, 70 - k * 18), width=lw(1.2))
    return im


def mussel_top(rnd):
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    shp = lambda f: spline([(cx, 24 + 6 * (1 - f)), (cx + 20 * f, 40), (cx + 34 * f, 110), (cx + 28 * f, 176), (cx, 200 - 4 * (1 - f)),
                             (cx - 28 * f, 176), (cx - 34 * f, 110), (cx - 20 * f, 40), (cx, 24 + 6 * (1 - f))], 8)
    v = shp(1.0)
    out = outlined(layer_poly(v, PER), 1.0)
    soft(out, v, [([(cx - 30, 30), (cx - 6, 200)], PERL[:3] + (140,)), ([(cx + 8, 30), (cx + 34, 200)], PERD[:3] + (150,))], 6)
    gd = ImageDraw.Draw(out)
    for f in (0.3, 0.45, 0.6, 0.72, 0.84, 0.93):   # growth lines out from the beak
        p = [(cx + (x - cx), 24 + (y - 24) * f) for x, y in shp(f)]
        gd.line(sc(p), fill=PERD[:3] + (170,), width=lw(0.7))
    mats(out, v, rnd, 9, (cx - 30, 60, cx + 30, 190))
    t = new(); td = ImageDraw.Draw(t)
    td.ellipse(sc([(cx - 26, 10), (cx + 26, 58)]), fill=TAR[:3] + (230,))
    out.alpha_composite(clip_to(t.filter(ImageFilter.GaussianBlur(2 * S)), v))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc([(cx, 30), (cx, 196)]), fill=(40, 26, 14, 255), width=lw(1.6))
    for k in range(5):
        y = 170 + k * 6; d.line(sc([(cx, y), (cx + rnd.uniform(-20, 20), y + 18)]), fill=(210, 190, 120, 255), width=lw(0.8))
    return im


# ---------------- the hush ray
HR, HRD, HRL = (36, 34, 50, 255), (18, 16, 28, 255), (72, 68, 96, 255)
FR = (90, 86, 118, 255)


def ray_body(cx, cy, W, L):
    # head up (toward -y): rounded snout, wide wings, pointed behind
    return spline([(cx, cy - L * 0.48), (cx + W * 0.22, cy - L * 0.4), (cx + W * 0.5, cy - L * 0.06), (cx + W * 0.44, cy + L * 0.06),
                   (cx + W * 0.16, cy + L * 0.3), (cx, cy + L * 0.36), (cx - W * 0.16, cy + L * 0.3), (cx - W * 0.44, cy + L * 0.06),
                   (cx - W * 0.5, cy - L * 0.06), (cx - W * 0.22, cy - L * 0.4), (cx, cy - L * 0.48)], 8)


def hush(rnd, cx=112, cy=104):
    im = new(); d = ImageDraw.Draw(im)
    W, L = 196, 150
    # rings of moved water, faint
    for k in range(3):
        r = 1.0 + k * 0.1
        d.line(sc([(cx + (x - cx) * r, cy + (y - cy) * r) for x, y in ray_body(cx, cy, W, L)]), fill=(150, 160, 210, 50 - k * 14), width=lw(1.0))
    # tail: long and thin, two little dorsals
    tail = spline([(cx, cy + L * 0.32), (cx + 2, cy + 70), (cx - 3, cy + 100), (cx, cy + 118)], 8)
    d.line(sc(tail), fill=OL, width=lw(4.0)); d.line(sc(tail), fill=HRD, width=lw(2.6))
    for y in (cy + 66, cy + 80):
        d.polygon(sc([(cx - 1, y), (cx + 6, y + 4), (cx, y + 9)]), fill=HRD, outline=OL)
    body = ray_body(cx, cy, W, L)
    # the soft fringe of the leading edges, combed like an owl's flight feathers
    for i in range(len(body)):
        x, y = body[i]
        if y > cy + L * 0.08: continue
        nx, ny = x - cx, y - cy; n_ = math.hypot(nx, ny) or 1
        for j in range(3):
            ox = x + nx / n_ * (6 + j * 2) + rnd.uniform(-1, 1); oy = y + ny / n_ * (5 + j * 2)
            d.line(sc([(x, y), (ox, oy)]), fill=FR[:3] + (220 - j * 60,), width=lw(1.0))
    out = outlined(layer_poly(body, HR), 1.0)
    soft(out, body, [([(cx - W * 0.3, cy - L * 0.3), (cx + W * 0.3, cy + L * 0.05)], HRL[:3] + (90,)), ([(cx - W * 0.5, cy - 10), (cx - W * 0.2, cy + 20)], HRD[:3] + (180,)), ([(cx + W * 0.2, cy - 10), (cx + W * 0.5, cy + 20)], HRD[:3] + (180,))], 8)
    v = new(); vd = ImageDraw.Draw(v)   # velvet, and faint pale rosettes like hush-marks
    for _ in range(220):
        x, y = cx + rnd.uniform(-W * 0.5, W * 0.5), cy + rnd.uniform(-L * 0.5, L * 0.4)
        vd.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=(150, 150, 200, 55))
    for _ in range(7):
        x, y = cx + rnd.uniform(-W * 0.34, W * 0.34), cy + rnd.uniform(-L * 0.2, L * 0.18); r = rnd.uniform(5, 9)
        vd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(120, 120, 170, 40))
        vd.ellipse(sc([(x - r * 0.4, y - r * 0.4), (x + r * 0.4, y + r * 0.4)]), fill=(150, 150, 200, 60))
    out.alpha_composite(clip_to(v, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc([(cx, cy - L * 0.3), (cx, cy + L * 0.3)]), fill=HRL[:3] + (120,), width=lw(1.0))
    for s in (-1, 1):
        eye(d, cx + s * 11, cy - L * 0.26, 4.2, iris=(110, 110, 150, 255))
        d.ellipse(sc([(cx + s * 13 - 2.4, cy - L * 0.18 - 1.6), (cx + s * 13 + 2.4, cy - L * 0.18 + 1.6)]), fill=HRD, outline=OL)   # spiracles
    return im


def hush_side(rnd):
    return hush(rnd).rotate(-90, resample=Image.BICUBIC)


def hush_top(rnd):
    return hush(rnd)


# ---------------- the coal tardigrade
CT, CTD, CTL = (52, 50, 56, 235), (24, 22, 28, 255), (110, 106, 118, 220)
EMB, EMBL = (250, 130, 40, 255), (255, 210, 130, 255)
CLAW = (226, 214, 190, 255)


def foot(d, x, y, ang, rnd):
    # a stubby leg: a soft cone, four hooked claws
    ca, sa = math.cos(ang), math.sin(ang)
    P = lambda u, v: (x + u * ca - v * sa, y + u * sa + v * ca)
    lg = [P(0, -9), P(18, -7), P(22, 0), P(18, 7), P(0, 9)]
    d.polygon(sc(spline(lg + lg[:1], 5)), fill=CT, outline=OL)
    d.line(sc([P(8, -7), P(8, 7)]), fill=CTD, width=lw(0.8))
    for k in (-4.5, -1.5, 1.5, 4.5):
        bx, by = P(22, k)
        hk = spline([(bx, by), P(27, k * 1.4), P(29, k * 1.6 + (2 if k > 0 else -2)), P(27, k * 1.8 + (4 if k > 0 else -4))], 4)
        d.line(sc(hk), fill=OL, width=lw(2.2)); d.line(sc(hk), fill=CLAW, width=lw(1.2))


def tard_body(im, cx, cy, L, H, rnd, top_view):
    # a barrel in five soft segments, a lighter see-through rim, creases between
    body = spline([(cx + L * 0.5, cy), (cx + L * 0.42, cy - H * 0.46), (cx + L * 0.1, cy - H * 0.56), (cx - L * 0.26, cy - H * 0.52),
                   (cx - L * 0.48, cy - H * 0.3), (cx - L * 0.5, cy + H * 0.06), (cx - L * 0.4, cy + H * 0.4), (cx - L * 0.1, cy + H * 0.5),
                   (cx + L * 0.26, cy + H * 0.46), (cx + L * 0.46, cy + H * 0.28), (cx + L * 0.5, cy)], 8)
    out = layer_poly(body, CT)
    soft(out, body, [([(cx - L * 0.5, cy - H * 0.6), (cx + L * 0.5, cy - H * 0.1)], CTL[:3] + (120,)), ([(cx - L * 0.5, cy + H * 0.2), (cx + L * 0.5, cy + H * 0.6)], CTD[:3] + (170,))], 6)
    # the gut and the coal dust it ate, seen through the cuticle
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(cx - L * 0.36, cy - H * 0.16), (cx + L * 0.36, cy + H * 0.2)]), fill=(10, 8, 12, 190))
    out.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(5 * S)), body))
    dd = ImageDraw.Draw(out)
    for _ in range(90):
        x, y = cx + rnd.uniform(-L * 0.46, L * 0.46), cy + rnd.uniform(-H * 0.5, H * 0.5)
        dd.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=(150, 150, 160, 90))
    for k in range(1, 5):   # segment creases
        x = cx - L * 0.5 + k * L * 0.2
        dd.arc(sc([(x - 10, cy - H * 0.56), (x + 10, cy + H * 0.54)]), 100, 260, fill=CTD[:3] + (200,), width=lw(1.0))
    # ember spots glowing down each side
    em = new(); ed = ImageDraw.Draw(em)
    rows = (-0.3, 0.3) if top_view else (-0.18, 0.12)
    for ry in rows:
        for k in range(5):
            x = cx - L * 0.38 + k * L * 0.19; y = cy + H * ry + rnd.uniform(-2, 2)
            ed.ellipse(sc([(x - 4, y - 4), (x + 4, y + 4)]), fill=EMB)
            ed.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=EMBL)
    out.alpha_composite(clip_to(em.filter(ImageFilter.GaussianBlur(1.6 * S)), body))
    out.alpha_composite(clip_to(em.filter(ImageFilter.GaussianBlur(0.4 * S)), body))
    out = outlined(out, 1.0)
    im.alpha_composite(glow_of(em, EMB[:3] + (255,), 6, 0.35))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc(body), fill=CTL[:3] + (140,), width=lw(1.0))
    return body


def tard_head(d, hx, hy, ang, rnd):
    ca, sa = math.cos(ang), math.sin(ang)
    P = lambda u, v: (hx + 1.6 * (u * ca - v * sa), hy + 1.6 * (u * sa + v * ca))
    snout = [P(0, -10), P(12, -7), P(16, 0), P(12, 7), P(0, 10)]
    d.polygon(sc(spline(snout + snout[:1], 5)), fill=CT, outline=OL)
    mx, my = P(16, 0)
    d.ellipse(sc([(mx - 4, my - 4), (mx + 4, my + 4)]), fill=(80, 40, 40, 255), outline=OL)
    d.ellipse(sc([(mx - 1.6, my - 1.6), (mx + 1.6, my + 1.6)]), fill=OL)
    for k in (-1, 1):   # the stylets, pale, and the eyespots
        a0, b0 = P(4, k * 3); a1, b1 = P(13, k * 1.2)
        d.line(sc([(a0, b0), (a1, b1)]), fill=CLAW, width=lw(0.8))
        ex, ey = P(2, k * 6)
        d.ellipse(sc([(ex - 1.6, ey - 1.6), (ex + 1.6, ey + 1.6)]), fill=OL)


def tard_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    cx, cy, L, H = 106, 104, 150, 92
    for k in range(4):   # far legs
        foot(d, cx - 54 + k * 34 + 8, cy + 30, math.radians(100), rnd)
    tard_body(im, cx, cy, L, H, rnd, False)
    d = ImageDraw.Draw(im)
    for k in range(4):   # near legs
        foot(d, cx - 58 + k * 34, cy + 36, math.radians(88 if k < 3 else 70), rnd)
    tard_head(d, cx + L * 0.46, cy + 4, 0.15, rnd)
    for _ in range(4):
        x, y = rnd.uniform(160, 210), rnd.uniform(40, 80); r = rnd.uniform(1.5, 3)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=(200, 230, 255, 160), width=lw(0.7))
    return im


def tard_top(rnd):
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 120
    for s in (-1, 1):
        for k in range(4):
            foot(d, cx + s * 30, cy - 50 + k * 34, math.radians(0 if s > 0 else 180) + s * math.radians(-10 + k * 8), rnd)
    lay = new()
    tard_body(lay, cx, cy, 150, 76, rnd, True)
    lay = lay.rotate(90, resample=Image.BICUBIC, center=(cx * S, cy * S))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    tard_head(d, cx, cy - 74, -math.pi / 2, rnd)
    return im


save_all('Fish_Pit_MatineeFlashlightfish', matinee_side(random.Random(5871)), matinee_top(random.Random(5871)))
save_all('Fish_Pit_SeepMussel', mussel_side(random.Random(5872)), mussel_top(random.Random(5872)))
save_all('Fish_Pit_HushRay', hush_side(random.Random(5873)), hush_top(random.Random(5873)))
save_all('Fish_Pit_CoalEel', tard_side(random.Random(5874)), tard_top(random.Random(5874)))
