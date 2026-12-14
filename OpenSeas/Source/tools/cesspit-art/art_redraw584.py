# Redraw 584: four creatures that were land insects with a fish's tail fin bolted on are now sea creatures that keep
# what each was for. The cinder bombardier beetle of the lava gardens is a cinder pistol shrimp (black, blotched with
# glowing orange like coals, one great snapping claw: the pop is the snap); the brine fire ant of the brine lake is a
# brine fire amphipod (a red-brown, curled, side-flattened amphipod with a stinging tail spike, that locks legs with
# thousands of others into rafts); the page cockroach of the drowned library is a page sea slater (the sea cockroach:
# flat, oval, plated, the grey-brown of old paper and leather, long feelers, forked tail prongs); the sulphur fire
# beetle of the sulphur springs is a sulphur lantern squid (a brown squid with two round lamps on the shoulders of its
# mantle that shine sulphur yellow-green).
#   python art_redraw584.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def legline(d, pts, col, w):
    d.line(sc(pts), fill=OL, width=lw(w + 1.4), joint='curve'); d.line(sc(pts), fill=col, width=lw(w), joint='curve')


def coals(im, shape, rnd, n, box, col=(255, 130, 40, 255)):
    g = new(); gd = ImageDraw.Draw(g)
    (x0, y0), (x1, y1) = box
    for _ in range(n):
        x, y, r = rnd.uniform(x0, x1), rnd.uniform(y0, y1), rnd.uniform(2.5, 6)
        gd.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=col)
    hot = g.filter(ImageFilter.GaussianBlur(1.0 * S))
    halo = g.filter(ImageFilter.GaussianBlur(4 * S))
    im.alpha_composite(clip_to(halo, shape)); im.alpha_composite(clip_to(hot, shape))
    c = new(); cd = ImageDraw.Draw(c)
    random.seed(rnd.random())
    im.alpha_composite(clip_to(g.point(lambda v: v // 3), shape))


# ---------------- the cinder pistol shrimp
CP, CPD, CPL = (38, 34, 34, 255), (16, 14, 16, 255), (80, 70, 66, 255)
EMB = (255, 140, 50, 255)
CLAW, CLAWL = (150, 46, 28, 255), (214, 96, 50, 255)


def snapper(d, im, x, y, big, face=1):
    # the great snapping claw: a swollen palm, a short hammer finger over it
    L = 42 * big
    palm = spline([(x, y - 6 * big), (x + face * L * 0.5, y - 12 * big), (x + face * L, y - 8 * big), (x + face * L * 1.05, y + 4 * big),
                   (x + face * L * 0.6, y + 12 * big), (x, y + 8 * big), (x, y - 6 * big)], 6)
    d.polygon(sc(palm), fill=CLAW, outline=OL)
    d.ellipse(sc([(x + face * L * 0.2, y - 8 * big), (x + face * L * 0.8, y)]), fill=CLAWL)
    d.ellipse(sc([(x + face * L * 0.4 - 4, y - 4), (x + face * L * 0.4 + 4, y + 4)]), fill=EMB)
    d.polygon(sc([(x + face * L * 0.95, y - 8 * big), (x + face * L * 1.35, y - 10 * big), (x + face * L * 1.3, y - 2 * big), (x + face * L * 1.0, y - 1 * big)]), fill=CLAWL, outline=OL)  # hammer
    d.polygon(sc([(x + face * L * 1.0, y + 1 * big), (x + face * L * 1.32, y + 2 * big), (x + face * L * 1.2, y + 8 * big), (x + face * L * 0.95, y + 6 * big)]), fill=CLAW, outline=OL)  # fixed finger


def pistol_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    for k in range(5):   # far legs
        x = 118 - k * 9
        legline(d, [(x, 128), (x + 3, 142), (x + 1, 152)], CPD, 1.2)
    spine = [(40 + t * 9.0, 124 - math.sin(t / 10.0 * math.pi) * 10) for t in range(11)]
    ws = [10, 14, 18, 22, 24, 26, 28, 30, 30, 30, 28]
    tx, ty = spine[0]
    tailfan(d, tx + 2, ty, 14, 18, CPL, CPD, 7)
    top, bot = seg_body(d, spine, ws, [CP, CPL[:3] + (255,)], 0.9)
    cara = spline([(118, 112), (128, 102), (150, 100), (172, 106), (182, 116), (176, 132), (150, 138), (122, 136), (118, 112)], 8)
    out = outlined(layer_poly(cara, CP), 1.0)
    im.alpha_composite(out)
    shape = poly(top, bot)
    coals(im, cara, rnd, 9, ((120, 100), (180, 136)))
    coals(im, shape, rnd, 8, ((40, 100), (130, 140)))
    d = ImageDraw.Draw(im)
    for k in range(4):   # swimmerets under the tail
        x = 70 + k * 12
        d.line(sc([(x, at(bot, x)[1]), (x - 2, at(bot, x)[1] + 8)]), fill=CPL, width=lw(1.2))
    d.arc(sc([(170, 104), (190, 122)]), 200, 340, fill=CPD, width=lw(2))   # the hood over the eyes
    d.ellipse(sc([(176, 110), (182, 116)]), fill=(20, 20, 20, 255), outline=EMB)
    for a in (-0.25, -0.05):
        d.line(sc(spline([(182, 112), (200, 100 + a * 40), (218, 96 + a * 90)], 6)), fill=CPL, width=lw(0.8))
    for k in range(3):
        x = 124 + k * 12
        legline(d, [(x, 134), (x + 4, 148), (x + 2, 158)], CPL, 1.4)
    legline(d, [(160, 132), (170, 146), (180, 150)], CPL, 1.6)   # the little claw
    d.polygon(sc([(178, 147), (188, 146), (186, 152)]), fill=CPL, outline=OL)
    legline(d, [(158, 130), (166, 140)], CLAW, 3)
    snapper(d, im, 164, 142, 0.9)
    return im


def pistol_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1):
        for k in range(4):
            y = 82 + k * 9
            legline(d, [(cx + s * 12, y), (cx + s * 26, y + 4), (cx + s * 30, y + 12)], CPL, 1.3)
    fan(d, cx, 176, 50, 130, 20, CPL, CPD, 8)
    spine = [(cx, 176 - t * 9) for t in range(11)]
    top, bot = seg_body(d, spine, [10, 14, 18, 20, 22, 24, 26, 28, 30, 30, 28], [CP, CPL], 0.9)
    cara = spline([(cx, 40), (cx + 16, 50), (cx + 18, 80), (cx + 14, 96), (cx - 14, 96), (cx - 18, 80), (cx - 16, 50), (cx, 40)], 8)
    out = outlined(layer_poly(cara, CP), 1.0)
    im.alpha_composite(out)
    coals(im, cara, rnd, 7, ((cx - 16, 44), (cx + 16, 94)))
    coals(im, poly(top, bot), rnd, 6, ((cx - 14, 96), (cx + 14, 170)))
    d = ImageDraw.Draw(im)
    for s in (-1, 1): d.line(sc(spline([(cx + s * 3, 42), (cx + s * 12, 20), (cx + s * 20, 6)], 6)), fill=CPL, width=lw(0.8))
    # the snapper on the right, the small claw on the left
    big = spline([(cx + 14, 54), (cx + 34, 40), (cx + 40, 18), (cx + 30, 8), (cx + 18, 16), (cx + 12, 44)], 6)
    d.polygon(sc(big), fill=CLAW, outline=OL)
    d.ellipse(sc([(cx + 22, 20), (cx + 34, 38)]), fill=CLAWL)
    d.polygon(sc([(cx + 22, 12), (cx + 30, 0), (cx + 36, 4), (cx + 34, 14)]), fill=CLAWL, outline=OL)
    legline(d, [(cx - 12, 54), (cx - 20, 36), (cx - 18, 22)], CPL, 1.8)
    return im


# ---------------- the brine fire amphipod
AM, AMD, AML = (176, 70, 46, 255), (110, 36, 26, 255), (226, 120, 80, 255)


def amph_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    # a curled, side-flattened body: head at the right, curving down and under at the tail
    spine = []
    for t in range(14):
        a = math.radians(200 - t * 15)   # an arc
        spine.append((112 + math.cos(a) * 64, 128 - math.sin(a) * 44))
    ws = [10, 14, 18, 22, 26, 28, 30, 32, 32, 32, 30, 28, 26, 22]
    for k in range(7):   # legs from the plates, the far ones
        x, y = spine[4 + k]
        legline(d, [(x, y + 10), (x + 4, y + 26), (x + 8, y + 32)], AMD, 1.1)
    # the stinging tail spike and the uropods, at the curled end (spine[0])
    tx, ty = spine[0]
    d.polygon(sc([(tx - 2, ty - 4), (tx - 22, ty + 10), (tx - 2, ty + 4)]), fill=(240, 220, 120, 255), outline=OL)   # the sting
    for a in (0.5, 1.0):
        legline(d, [(tx, ty), (tx - 12 * math.cos(a), ty + 12 * math.sin(a))], AML, 1.6)
    top, bot = seg_body(d, spine, ws, [AM, AML], 0.9)
    sh = new(); shd = ImageDraw.Draw(sh)   # coxal plates down the side
    shape = poly(top, bot)
    for k in range(6):
        x, y = spine[5 + k]
        shd.ellipse(sc([(x - 6, y + 4), (x + 6, y + 16)]), fill=AMD[:3] + (130,))
    im.alpha_composite(clip_to(sh, shape))
    d = ImageDraw.Draw(im)
    hx, hy = spine[-1]
    d.ellipse(sc([(hx - 4, hy - 8), (hx + 4, hy - 1)]), fill=OL)
    d.ellipse(sc([(hx - 2.6, hy - 6.6), (hx + 1, hy - 3.6)]), fill=(255, 255, 255, 200))
    for a, L in ((-0.6, 46), (-0.2, 30)):   # two pairs of feelers
        d.line(sc(spline([(hx, hy - 4), (hx + L * 0.5 * math.cos(a), hy - 4 + L * 0.6 * math.sin(a)), (hx + L, hy + L * 0.4 * math.sin(a))], 6)), fill=AMD, width=lw(1))
    for k in range(5):   # near legs, the first two a pair of little grasping gnathopods
        x, y = spine[6 + k]
        legline(d, [(x, y + 12), (x + 6, y + 28), (x + 10, y + 36)], AML, 1.4)
    for k in range(2):
        x, y = spine[11 + k]
        legline(d, [(x, y + 8), (x + 12, y + 20), (x + 6, y + 26)], AML, 1.8)
    return im


def amph_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1):
        for k in range(7):
            y = 74 + k * 13
            legline(d, [(cx + s * 8, y), (cx + s * 22, y + 6), (cx + s * 28, y + 16)], AML, 1.2)
    spine = [(cx, 186 - t * 11) for t in range(13)]
    seg_body(d, spine, [6, 8, 10, 12, 14, 16, 16, 18, 18, 18, 16, 14, 12], [AM, AML], 0.9)
    d.polygon(sc([(cx - 3, 186), (cx, 206), (cx + 3, 186)]), fill=(240, 220, 120, 255), outline=OL)
    for s in (-1, 1):
        legline(d, [(cx, 184), (cx + s * 10, 198)], AML, 1.4)
        d.line(sc(spline([(cx + s * 3, 54), (cx + s * 16, 30), (cx + s * 24, 10)], 6)), fill=AMD, width=lw(1))
        d.line(sc(spline([(cx + s * 2, 54), (cx + s * 8, 38), (cx + s * 10, 26)], 6)), fill=AMD, width=lw(1))
        d.ellipse(sc([(cx + s * 5 - 3, 56), (cx + s * 5 + 3, 62)]), fill=OL)
    return im


# ---------------- the page sea slater
PS, PSD, PSL = (150, 132, 108, 255), (92, 78, 62, 255), (206, 192, 166, 255)


def slater_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1):
        for k in range(7):
            y = 70 + k * 15
            legline(d, [(cx + s * 26, y), (cx + s * 40, y + 4), (cx + s * 46, y + 14)], PSD, 1.4)
        legline(d, [(cx + s * 8, 176), (cx + s * 14, 200), (cx + s * 20, 214)], PSL, 2.0)   # the forked tail prongs
        legline(d, [(cx + s * 14, 200), (cx + s * 22, 206)], PSL, 1.4)
        d.line(sc(spline([(cx + s * 8, 44), (cx + s * 34, 24), (cx + s * 56, 22), (cx + s * 70, 34)], 8)), fill=OL, width=lw(2.6))   # long feelers
        d.line(sc(spline([(cx + s * 8, 44), (cx + s * 34, 24), (cx + s * 56, 22), (cx + s * 70, 34)], 8)), fill=PSD, width=lw(1.4))
    body = spline([(cx, 40), (cx + 24, 52), (cx + 30, 100), (cx + 26, 150), (cx + 12, 178), (cx, 182), (cx - 12, 178), (cx - 26, 150), (cx - 30, 100), (cx - 24, 52), (cx, 40)], 10)
    out = outlined(layer_poly(body, PS), 1.0)
    mottle(out, body, rnd, 50, [PSD[:3] + (120,), PSL[:3] + (120,)], 2, 5)
    pl = new(); pd = ImageDraw.Draw(pl)
    for k in range(9):   # the plates, each edged pale like a page's edge
        y = 60 + k * 13
        pd.line(sc([(cx - 32, y + 4), (cx, y), (cx + 32, y + 4)]), fill=PSD[:3] + (220,), width=lw(1.2))
        pd.line(sc([(cx - 32, y + 6), (cx, y + 2), (cx + 32, y + 6)]), fill=PSL[:3] + (160,), width=lw(0.8))
    soft(out, body, [([(cx - 10, 50), (cx + 10, 170)], PSL[:3] + (120,))], 5)
    out.alpha_composite(clip_to(pl, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): d.ellipse(sc([(cx + s * 16 - 4, 48), (cx + s * 16 + 4, 56)]), fill=(20, 18, 16, 255), outline=PSL)
    return im


def slater_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    for k in range(7):
        x = 64 + k * 15
        legline(d, [(x, 126), (x - 4, 140), (x - 2, 150)], PSD, 1.3)
    legline(d, [(46, 122), (24, 116), (10, 112)], PSL, 2.0)
    legline(d, [(46, 124), (26, 128), (12, 132)], PSL, 1.6)
    body = spline([(40, 124), (50, 112), (90, 104), (150, 102), (184, 110), (192, 124), (150, 130), (90, 132), (40, 124)], 10)
    out = outlined(layer_poly(body, PS), 1.0)
    mottle(out, body, rnd, 40, [PSD[:3] + (120,), PSL[:3] + (120,)], 2, 5)
    pl = new(); pd = ImageDraw.Draw(pl)
    for k in range(9):
        x = 60 + k * 14
        pd.line(sc([(x, 100), (x + 3, 132)]), fill=PSD[:3] + (220,), width=lw(1.2))
        pd.line(sc([(x + 2, 100), (x + 5, 132)]), fill=PSL[:3] + (150,), width=lw(0.8))
    soft(out, body, [([(60, 100), (190, 112)], PSL[:3] + (130,))], 4)
    out.alpha_composite(clip_to(pl, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(176, 108), (184, 116)]), fill=(20, 18, 16, 255), outline=PSL)
    d.line(sc(spline([(188, 116), (204, 104), (214, 106), (220, 120)], 8)), fill=OL, width=lw(2.6))
    d.line(sc(spline([(188, 116), (204, 104), (214, 106), (220, 120)], 8)), fill=PSD, width=lw(1.4))
    for k in range(7):
        x = 70 + k * 15
        legline(d, [(x, 130), (x + 4, 144), (x + 2, 154)], PSL, 1.5)
    return im


# ---------------- the sulphur lantern squid
SQ, SQD, SQL = (150, 96, 60, 255), (90, 54, 30, 255), (206, 152, 104, 255)
LAMP = (230, 240, 110, 255)


def lamp(im, d, x, y, r):
    glowdot(im, x, y, r * 2.8, LAMP[:3] + (130,), r * 1.4)
    d.ellipse(sc([(x - r - 0.8, y - r - 0.8), (x + r + 0.8, y + r + 0.8)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=LAMP)
    d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x + r * 0.1, y - r * 0.1)]), fill=(255, 255, 230, 255))


def squid_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    # mantle at the left (its tail end), head and arms at the right: a squid swims tail first, but faces the arms east
    for k in range(8):   # arms trailing to the right
        a = math.radians(-18 + k * 5)
        pts = spline([(150, 120 + k * 1.2 - 4), (176, 118 + math.sin(a) * 30), (204 + rnd.uniform(-4, 4), 116 + math.sin(a) * 50)], 6)
        legline(d, pts, SQL if k % 2 else SQ, 2.2 - k * 0.1)
    mantle = spline([(30, 120), (46, 108), (90, 100), (138, 102), (150, 112), (150, 130), (138, 138), (90, 140), (46, 132), (30, 120)], 10)
    for s in (-1, 1):   # the two fins at the tail end
        d.polygon(sc(spline([(36, 120), (50, 120 + s * 26), (74, 120 + s * 16), (80, 120 + s * 4)], 6)), fill=SQL, outline=OL)
    out = outlined(layer_poly(mantle, SQ), 1.0)
    ch = new(); chd = ImageDraw.Draw(ch)
    for _ in range(80):   # chromatophores
        x, y, r = rnd.uniform(36, 150), rnd.uniform(100, 140), rnd.uniform(0.8, 2.2)
        chd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=SQD[:3] + (200,))
    out.alpha_composite(clip_to(ch, mantle))
    soft(out, mantle, [([(50, 100), (150, 114)], SQL[:3] + (140,))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    head = spline([(140, 108), (156, 106), (166, 118), (156, 132), (140, 132)], 6)
    d.polygon(sc(head), fill=SQ, outline=OL)
    eye(d, 154, 116, 5, iris=(20, 20, 20, 255))
    lamp(im, d, 124, 108, 6.5)   # the two lamps on the mantle's shoulders, the far one peeking over
    lamp(im, d, 118, 113, 7.5)
    return im


def squid_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for k in range(8):
        a = math.radians(-60 + k * 17)
        pts = spline([(cx + math.sin(a) * 8, 54), (cx + math.sin(a) * 18, 34), (cx + math.sin(a) * 28 + rnd.uniform(-3, 3), 8)], 6)
        legline(d, pts, SQL if k % 2 else SQ, 2.2)
    for s in (-1, 1):
        d.polygon(sc(spline([(cx, 190), (cx + s * 30, 172), (cx + s * 22, 156), (cx + s * 6, 150)], 6)), fill=SQL, outline=OL)
    mantle = spline([(cx, 196), (cx + 18, 170), (cx + 22, 110), (cx + 20, 76), (cx, 70), (cx - 20, 76), (cx - 22, 110), (cx - 18, 170), (cx, 196)], 10)
    out = outlined(layer_poly(mantle, SQ), 1.0)
    ch = new(); chd = ImageDraw.Draw(ch)
    for _ in range(70):
        x, y, r = rnd.uniform(cx - 22, cx + 22), rnd.uniform(70, 196), rnd.uniform(0.8, 2.2)
        chd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=SQD[:3] + (200,))
    out.alpha_composite(clip_to(ch, mantle))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - 18, 50), (cx + 18, 76)]), fill=SQ, outline=OL)
    for s in (-1, 1):
        eye(d, cx + s * 14, 60, 4.5, iris=(20, 20, 20, 255))
        lamp(im, d, cx + s * 12, 90, 7)
    return im


save_all('Fish_Pit_CinderCrab', pistol_side(random.Random(5841)), pistol_top(random.Random(5841)))
save_all('Fish_Pit_BrineShrimp', amph_side(random.Random(5842)), amph_top(random.Random(5842)))
save_all('Fish_Pit_PageLouse', slater_side(random.Random(5843)), slater_top(random.Random(5843)))
save_all('Fish_Pit_SulphurBell', squid_side(random.Random(5844)), squid_top(random.Random(5844)))
