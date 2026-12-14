# Round 605 of the perfect cesspit: the black maw (PitPlacesH.cs, the end of MawLayout).
#   SwallowedAnchor  from above: a black-rusted anchor hooked by one fluke into a swollen pink lip of gum, its chain
#                    trailing off rust-red to the edge, the last link bitten through
#   SlimeKnot        from above: three or four pink-grey eyeless hagfish tied in overhand knots in a whitish cloud of
#                    slime, long clear threads drawn out of it
#   Bezoar           from above, a little from the side: a great round hard ball, brown-grey, hairy-crusted and polished,
#                    with glints in it of swallowed gold, coins, a ring, a watch
#   128x128 each, drawn at 4x and brought down.
#   python art_maw605.py Textures/OpenSeas/Cesspit/Features
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_dark574.py')).read()
exec(src[src.index("import sys"):src.index("def chalkline(")])
from PIL import ImageChops

GUM, GUMD, GUML = (196, 104, 120, 255), (130, 56, 72, 255), (232, 160, 170, 255)
IRON, IRONL = (44, 40, 40, 255), (96, 76, 66, 255)
RUST = (150, 74, 40, 255)


def shadow(im, box, a=90, blur=4):
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([box[:2], box[2:]]), fill=(10, 8, 10, a))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(blur * S)))


def swallowed_anchor():
    rnd = random.Random(6051)
    im = new(); shadow(im, (14, 26, 114, 112))
    d = ImageDraw.Draw(im)
    rot = math.radians(-38)
    ox, oy = 62, 62

    def T(pts):   # local (x right, y down; ring at the top, crown at the bottom) -> the picture, turned
        return [(ox + x * math.cos(rot) - y * math.sin(rot), oy + x * math.sin(rot) + y * math.cos(rot)) for x, y in pts]
    # the chain from the ring, trailing off to the lower left, last link bitten through
    rx, ry = T([(0, -34)])[0]
    x, y = rx, ry
    for k in range(10):
        a = math.radians(200 + math.sin(k * 0.8) * 12)
        nx, ny = x + math.cos(a) * 5.4, y - math.sin(a) * 5.4 + 2.2
        if k % 2 == 0:
            box = [(min(x, nx) - 2.6, min(y, ny) - 2.6), (max(x, nx) + 2.6, max(y, ny) + 2.6)]
            d.ellipse(sc(box), outline=OL, width=lw(2.8)); d.ellipse(sc(box), outline=RUST, width=lw(1.6))
        else:
            d.line(sc([(x, y), (nx, ny)]), fill=OL, width=lw(3.4)); d.line(sc([(x, y), (nx, ny)]), fill=RUST, width=lw(2.0))
        x, y = nx, ny
    d.arc(sc([(x - 3, y - 3), (x + 3, y + 3)]), 30, 230, fill=RUST, width=lw(1.4))
    # the gum lip the crown is buried in, at the bottom of the anchor (upper right of the picture)
    gx, gy = T([(0, 30)])[0]
    lip = [(gx + math.cos(t) * 24 * (1 + 0.08 * math.sin(5 * t)), gy + math.sin(t) * 16 * (1 + 0.08 * math.cos(4 * t))) for t in [k * 2 * math.pi / 40 for k in range(40)]]
    d.polygon(sc(lip), fill=GUM, outline=OL)
    d.ellipse(sc([(gx - 15, gy - 7), (gx + 15, gy + 8)]), fill=GUMD)
    d.arc(sc([(gx - 20, gy - 12), (gx + 20, gy + 12)]), 200, 340, fill=GUML, width=lw(2))
    # the anchor: shank, ring, stock, the crown's arc of arms and two flukes
    def bar(a, b, w, col):
        d.line(sc(T([a, b])), fill=OL, width=lw(w + 2)); d.line(sc(T([a, b])), fill=col, width=lw(w))
    arm = [(math.sin(t) * 22, 22 - math.cos(t) * 12) for t in [-1.25 + k * 0.125 for k in range(21)]]
    d.line(sc(T(arm)), fill=OL, width=lw(8), joint='curve'); d.line(sc(T(arm)), fill=IRON, width=lw(6), joint='curve')
    for sgn in (-1, 1):
        ex, ey = arm[0] if sgn < 0 else arm[-1]
        fl = [(ex, ey - 2), (ex + sgn * 9, ey - 12), (ex + sgn * 7, ey + 4)]
        d.polygon(sc(T(fl)), fill=IRON, outline=OL)
    bar((0, -30), (0, 26), 6, IRON)
    bar((-20, -24), (20, -24), 5, (92, 64, 42, 255))          # the wooden stock
    for t in (-17, 17):
        cx2, cy2 = T([(t, -24)])[0]
        d.ellipse(sc([(cx2 - 2.4, cy2 - 2.4), (cx2 + 2.4, cy2 + 2.4)]), fill=IRON, outline=OL)
    rcx, rcy = T([(0, -36)])[0]
    d.ellipse(sc([(rcx - 5, rcy - 5), (rcx + 5, rcy + 5)]), outline=OL, width=lw(3.6)); d.ellipse(sc([(rcx - 5, rcy - 5), (rcx + 5, rcy + 5)]), outline=IRON, width=lw(2.2))
    # a highlight down the shank, and rust blooms
    d.line(sc(T([(-1.6, -26), (-1.6, 20)])), fill=IRONL, width=lw(1.2))
    for _ in range(18):
        lx, ly = rnd.uniform(-2.5, 2.5), rnd.uniform(-28, 24)
        px, py = T([(lx, ly)])[0]
        d.ellipse(sc([(px - 1.1, py - 1.1), (px + 1.1, py + 1.1)]), fill=RUST)
    # one fluke sunk in the gum: the gum swells up over it in a fold
    fx, fy = T([(22, 22)])[0]
    d.chord(sc([(fx - 11, fy - 9), (fx + 11, fy + 9)]), 200, 380, fill=GUM, outline=OL)
    d.arc(sc([(fx - 8, fy - 6), (fx + 8, fy + 6)]), 220, 330, fill=GUML, width=lw(1.4))
    return im


HAG, HAGD, HAGL = (196, 160, 164, 255), (120, 90, 96, 255), (232, 210, 210, 255)


def slime_knot():
    rnd = random.Random(6052)
    im = new()
    # the slime cloud: soft whitish, translucent
    cl = new(); cd = ImageDraw.Draw(cl)
    for _ in range(9):
        x, y, r = rnd.uniform(36, 92), rnd.uniform(40, 90), rnd.uniform(14, 24)
        cd.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=(230, 236, 230, 70))
    im.alpha_composite(cl.filter(ImageFilter.GaussianBlur(5 * S)))
    d = ImageDraw.Draw(im)
    # threads drawn out of it
    for _ in range(10):
        a = rnd.uniform(0, 2 * math.pi)
        x0, y0 = 64 + math.cos(a) * 18, 66 + math.sin(a) * 14
        x1, y1 = 64 + math.cos(a) * rnd.uniform(40, 58), 66 + math.sin(a) * rnd.uniform(34, 50)
        mx, my = (x0 + x1) / 2 + rnd.uniform(-6, 6), (y0 + y1) / 2 + rnd.uniform(-6, 6)
        d.line(sc([(x0, y0), (mx, my), (x1, y1)]), fill=(236, 244, 240, 150), width=lw(0.7), joint='curve')
    # the hagfish: each a tube along a path that crosses itself in an overhand knot
    def hag(cx, cy, ang, s, flip):
        ca, sa = math.cos(ang), math.sin(ang)
        pts = []
        for i in range(60):
            t = i / 59.0 * 2 * math.pi * 1.25 - 0.6
            # a loop (the knot) in the middle of a long body
            x = (t * 6.5 - 20) + 9 * math.sin(t) * (1 if 1.2 < t < 6.0 else 0.25)
            y = 7 * (1 - math.cos(t)) * (1 if 1.2 < t < 6.0 else 0.3) * flip
            pts.append((cx + (x * ca - y * sa) * s, cy + (x * sa + y * ca) * s))
        w = 5.4 * s
        d.line(sc(pts), fill=OL, width=lw(w + 1.6), joint='curve')
        d.line(sc(pts), fill=HAG, width=lw(w), joint='curve')
        d.line(sc([(px, py - w * 0.22) for px, py in pts]), fill=HAGL, width=lw(w * 0.3), joint='curve')
        # head: blunt, with barbels
        hx, hy = pts[-1]
        a2 = math.atan2(pts[-1][1] - pts[-3][1], pts[-1][0] - pts[-3][0])
        for k in (-0.6, -0.2, 0.2, 0.6):
            d.line(sc([(hx, hy), (hx + math.cos(a2 + k) * 4 * s, hy + math.sin(a2 + k) * 4 * s)]), fill=HAGD, width=lw(0.8))
        # the row of slime pores along its side
        for i in range(4, 56, 5):
            px, py = pts[i]
            d.ellipse(sc([(px - 0.6, py - 0.6), (px + 0.6, py + 0.6)]), fill=(250, 250, 246, 255))
    hag(58, 54, 0.3, 1.0, 1)
    hag(70, 80, -0.5, 0.95, -1)
    hag(48, 82, 2.6, 0.85, 1)
    # glistening slime highlights on top
    gl = new(); gd = ImageDraw.Draw(gl)
    for _ in range(18):
        x, y = rnd.uniform(34, 94), rnd.uniform(36, 96)
        gd.ellipse(sc([(x - 1.4, y - 0.8), (x + 1.4, y + 0.8)]), fill=(255, 255, 255, 150))
    im.alpha_composite(gl)
    return im


def bezoar():
    rnd = random.Random(6053)
    im = new(); shadow(im, (22, 70, 110, 112), 110)
    d = ImageDraw.Draw(im)
    cx, cy, r = 64, 62, 38
    body = [(cx + math.cos(t) * r * (1 + 0.04 * math.sin(6 * t)), cy + math.sin(t) * r * 0.94 * (1 + 0.04 * math.cos(5 * t))) for t in [k * 2 * math.pi / 60 for k in range(60)]]
    d.polygon(sc(body), fill=(118, 102, 84, 255), outline=OL)
    # shading: dark low right, light high left, kept inside
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(cx - 6, cy - 2), (cx + 46, cy + 46)]), fill=(50, 40, 34, 160))
    sd.ellipse(sc([(cx - 30, cy - 32), (cx + 6, cy - 4)]), fill=(200, 186, 160, 150))
    sh = sh.filter(ImageFilter.GaussianBlur(7 * S))
    m = new(); ImageDraw.Draw(m).polygon(sc(body), fill=(255, 255, 255, 255))
    sh.putalpha(ImageChops.multiply(sh.split()[3], m.split()[3]))
    im.alpha_composite(sh)
    d = ImageDraw.Draw(im)
    # the hairy crust: short strokes swirling round it
    for _ in range(260):
        a = rnd.uniform(0, 2 * math.pi); rr = math.sqrt(rnd.random()) * r * 0.92
        x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.94
        ta = a + math.pi / 2 + rnd.uniform(-0.4, 0.4)
        L = rnd.uniform(2, 4)
        d.line(sc([(x, y), (x + math.cos(ta) * L, y + math.sin(ta) * L)]), fill=rnd.choice([(84, 70, 58, 255), (150, 132, 108, 255), (70, 58, 48, 255)]), width=lw(0.6))
    # bits of fishbone and rope in the crust
    for _ in range(6):
        a = rnd.uniform(0, 2 * math.pi); rr = rnd.uniform(8, 30)
        x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr
        ta = rnd.uniform(0, math.pi)
        d.line(sc([(x - math.cos(ta) * 5, y - math.sin(ta) * 5), (x + math.cos(ta) * 5, y + math.sin(ta) * 5)]), fill=(226, 218, 196, 255), width=lw(1.0))
    # what it swallowed: coins, a ring, a watch, glinting
    for (x, y, kind) in ((48, 54, 'coin'), (78, 46, 'ring'), (72, 76, 'coin'), (54, 78, 'watch'), (86, 66, 'coin')):
        if kind == 'coin':
            d.ellipse(sc([(x - 4, y - 3), (x + 4, y + 3)]), fill=(232, 186, 70, 255), outline=OL)
            d.ellipse(sc([(x - 2.4, y - 1.8), (x + 2.4, y + 1.8)]), outline=(170, 120, 30, 255), width=lw(0.6))
        elif kind == 'ring':
            d.ellipse(sc([(x - 4, y - 3), (x + 4, y + 3)]), outline=OL, width=lw(2.4)); d.ellipse(sc([(x - 4, y - 3), (x + 4, y + 3)]), outline=(240, 200, 80, 255), width=lw(1.3))
            d.ellipse(sc([(x + 2, y - 5), (x + 6, y - 1)]), fill=(150, 230, 240, 255), outline=OL)
        else:
            d.ellipse(sc([(x - 5, y - 5), (x + 5, y + 5)]), fill=(210, 210, 214, 255), outline=OL)
            d.ellipse(sc([(x - 3.6, y - 3.6), (x + 3.6, y + 3.6)]), fill=(244, 240, 226, 255))
            d.line(sc([(x, y), (x, y - 3)]), fill=OL, width=lw(0.6)); d.line(sc([(x, y), (x + 2, y)]), fill=OL, width=lw(0.6))
        d.ellipse(sc([(x - 1.6, y - 2.4), (x - 0.4, y - 1.2)]), fill=(255, 255, 250, 255))
    # a polished highlight
    d.ellipse(sc([(cx - 26, cy - 28), (cx - 14, cy - 20)]), fill=(230, 220, 200, 160))
    return im


save(swallowed_anchor(), 'SwallowedAnchor')
save(slime_knot(), 'SlimeKnot')
save(bezoar(), 'Bezoar')
