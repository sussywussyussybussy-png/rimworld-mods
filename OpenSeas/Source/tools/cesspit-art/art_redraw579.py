# Redraw 579: three drowned-place creatures that were small plain land animals, drawn tiny in the corner of the frame.
#  - The thermometer tarsier of the drowned cottage hospital: was a little brown tarsier. Now a tarsier frogfish built
#    like a thermometer: a round silvery-pink bulb of a body, a tarsier's enormous amber eyes and little fin-flap ears on
#    top of it, two long frogfish "hands" of pectoral fins with disc-tipped fingers gripping, and a long thin glassy tail
#    marked off in degrees like a thermometer's stem, the red mercury line running up it, ending in a small tuft fin.
#  - The chaff quelea of the drowned watermill: was a little straw bird. Now a quelea halfbeak: a slim straw-coloured
#    fish streaked brown on the back, the quelea's black face mask and its red bill become a halfbeak's long red lower
#    jaw, its wings two straw pectoral fins, a forked tail, and a few flakes of chaff drifting off it.
#  - The cream skylark of the drowned dairy: was a little buff bird. Now a skylark gurnard, a sea robin: a cream-buff
#    body streaked brown, a buttercup throat, a crest of dorsal spines like the lark's crest, the gurnard's great wing
#    pectorals spread out like a lark's wings with brown-barred rays, the three walking feelers under its chin, a squared
#    tail fin.
#   python art_redraw579.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

# ---------------- the thermometer tarsier frogfish
TB, TBD, TBL = (222, 170, 160, 255), (160, 106, 96, 255), (248, 214, 204, 255)
GLASS, GLASSD = (214, 228, 236, 255), (140, 160, 176, 255)
MERC = (210, 40, 40, 255)
AMBER = (214, 140, 30, 255)


def big_eye(d, x, y, r):
    d.ellipse(sc([(x - r - 1, y - r - 1), (x + r + 1, y + r + 1)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=AMBER)
    d.ellipse(sc([(x - r * 0.8, y - r * 0.8), (x + r * 0.8, y + r * 0.8)]), fill=(236, 176, 60, 255))
    d.ellipse(sc([(x - r * 0.48, y - r * 0.48), (x + r * 0.48, y + r * 0.48)]), fill=(14, 10, 8, 255))
    d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x - r * 0.1, y - r * 0.2)]), fill=(255, 255, 255, 240))


def finger_fin(d, base, ang, L, n, col, dark):
    """A frogfish's pectoral 'hand': a short arm, then fingers with disc tips."""
    bx, by = base
    ex, ey = bx + math.cos(math.radians(ang)) * L * 0.55, by + math.sin(math.radians(ang)) * L * 0.55
    d.line(sc([(bx, by), (ex, ey)]), fill=OL, width=lw(7.4))
    d.line(sc([(bx, by), (ex, ey)]), fill=col, width=lw(5.6))
    web = [(ex, ey)]
    tips = []
    for k in range(n):
        a = math.radians(ang + (k - (n - 1) / 2) * 16)
        tx, ty = ex + math.cos(a) * L * 0.45, ey + math.sin(a) * L * 0.45
        tips.append((tx, ty))
    d.polygon(sc([(ex, ey)] + tips), fill=col[:3] + (210,), outline=OL)
    for (tx, ty) in tips:
        d.line(sc([(ex, ey), (tx, ty)]), fill=dark, width=lw(1.0))
        d.ellipse(sc([(tx - 2.2, ty - 2.2), (tx + 2.2, ty + 2.2)]), fill=TBL, outline=OL, width=lw(0.8))


def stem(d, pts, w):
    """The thermometer stem: glass, degree marks, the red line up the middle."""
    d.line(sc(pts), fill=OL, width=lw(w + 2), joint='curve')
    d.line(sc(pts), fill=GLASS, width=lw(w), joint='curve')
    d.line(sc(pts), fill=MERC, width=lw(w * 0.32), joint='curve')
    for i in range(2, len(pts) - 2, 2):
        (x0, y0), (x1, y1) = pts[i - 1], pts[i + 1]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        L = w * (0.5 if i % 6 else 0.75)
        x, y = pts[i]
        d.line(sc([(x - nx * w * 0.5, y - ny * w * 0.5), (x - nx * (w * 0.5 - L), y - ny * (w * 0.5 - L))]), fill=GLASSD, width=lw(0.6))
    d.line(sc([(p[0], p[1] - w * 0.3) for p in pts]), fill=(250, 252, 255, 180), width=lw(0.8))


def tarsier_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    cx, cy, R = 150, 118, 40
    # the stem first, curling back and down behind the bulb, with a little tuft fin at its end
    pts = spline([(cx - R + 6, cy + 10), (cx - R - 30, cy + 18), (cx - R - 70, cy + 12), (cx - R - 96, cy - 6), (cx - R - 104, cy - 28)], 10)
    stem(d, pts, 7.0)
    tx, ty = pts[-1]
    fan(d, tx, ty, 220, 320, 14, TB, TBD, 7)
    finger_fin(d, (cx - 14, cy + 30), 120, 40, 5, TB, TBD)                       # the far hand
    # the bulb, round, glassy pink, with a sheen
    bulb = [(cx + R * math.cos(math.radians(a)), cy + R * 0.92 * math.sin(math.radians(a))) for a in range(0, 360, 6)]
    out = outlined(layer_poly(bulb, TB), 1.2)
    soft(out, bulb, [([(cx - 30, cy - 30), (cx + 6, cy)], TBL[:3] + (230,)), ([(cx - 10, cy + 12), (cx + 40, cy + 40)], TBD[:3] + (160,)),
                     ([(cx - 26, cy + 4), (cx + 26, cy + 30)], MERC[:3] + (90,))], 6)
    for _ in range(40):                                                        # a frogfish's warty skin
        x, y = rnd.uniform(cx - R, cx + R), rnd.uniform(cy - R, cy + R)
        if (x - cx) ** 2 + ((y - cy) / 0.92) ** 2 > (R - 3) ** 2: continue
        r = rnd.uniform(0.8, 1.8)
        ImageDraw.Draw(out).ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=TBD[:3] + (140,))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the little fin-flap ears and a dorsal 'lure' spine
    for s, x in ((-1, cx - 6), (1, cx + 14)):
        d.polygon(sc([(x - 6, cy - R + 8), (x + s * 2, cy - R - 12), (x + 7, cy - R + 6)]), fill=TB, outline=OL)
        d.line(sc([(x, cy - R + 4), (x + s * 1.5, cy - R - 8)]), fill=TBD, width=lw(0.8))
    # the enormous eyes, side by side as a tarsier's, the near one bigger
    big_eye(d, cx + 18, cy - 12, 13)
    big_eye(d, cx - 4, cy - 14, 11)
    # the wide frogfish mouth
    d.line(sc(spline([(cx + 20, cy + 12), (cx + 32, cy + 10), (cx + 38, cy + 4)], 6)), fill=OL, width=lw(1.6))
    d.ellipse(sc([(cx + 34, cy - 2), (cx + 37, cy + 1)]), fill=OL)
    # gill opening, small, behind the near hand
    d.line(sc(spline([(cx - 4, cy + 14), (cx - 8, cy + 22), (cx - 4, cy + 30)], 6)), fill=TBD, width=lw(1.0))
    finger_fin(d, (cx + 4, cy + 32), 70, 44, 5, TB, TBD)                        # the near hand, gripping the floor
    return im


def tarsier_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    pts = spline([(cx, 120), (cx + 6, 150), (cx - 4, 180), (cx + 2, 206)], 10)
    stem(d, pts, 7.0)
    fan(d, pts[-1][0], pts[-1][1], 60, 120, 12, TB, TBD, 7)
    for s in (-1, 1): finger_fin(d, (cx + s * 30, 96), 90 - s * 70, 46, 5, TB, TBD)
    R = 40
    bulb = [(cx + R * math.cos(math.radians(a)), 86 + R * math.sin(math.radians(a))) for a in range(0, 360, 6)]
    out = outlined(layer_poly(bulb, TB), 1.2)
    soft(out, bulb, [([(cx - 30, 54), (cx, 84)], TBL[:3] + (220,)), ([(cx + 6, 90), (cx + 40, 126)], TBD[:3] + (150,))], 6)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        d.polygon(sc([(cx + s * 22, 56), (cx + s * 34, 40), (cx + s * 36, 58)]), fill=TB, outline=OL)
        big_eye(d, cx + s * 15, 70, 12)
    d.line(sc(spline([(cx - 18, 52), (cx, 48), (cx + 18, 52)], 6)), fill=OL, width=lw(1.6))
    return im


# ---------------- the chaff quelea halfbeak
QS, QSD, QSL = (226, 196, 130, 255), (150, 112, 60, 255), (246, 230, 186, 255)
QRED = (214, 44, 36, 255)
QBLK = (26, 22, 20, 255)


def chaff(d, rnd, box, n):
    for _ in range(n):
        x, y = rnd.uniform(box[0], box[2]), rnd.uniform(box[1], box[3])
        a = rnd.uniform(0, math.pi); L = rnd.uniform(3, 6)
        d.polygon(sc([(x, y), (x + math.cos(a) * L, y + math.sin(a) * L), (x + math.cos(a + 0.4) * L * 0.6, y + math.sin(a + 0.4) * L * 0.6)]), fill=(236, 214, 150, 255), outline=OL)


def quelea_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(176 - t * 5.4, 112 + math.sin(t / 25 * math.pi) * 3) for t in range(26)]
    top, bot, body = body_of(spine, [22, 30, 32, 30, 26, 20, 13, 7], 0.16)
    tx, ty = spine[-1]
    tailfan(d, tx + 6, ty, 22, 28, QS, QSD, 9)
    wing(d, (140, 116), (126, 118), (80, 70), QSD, QS)                          # the far pectoral, raised
    # the long red lower jaw of a halfbeak, under the short upper one
    hx, hy = max(top + bot, key=lambda q: q[0])
    d.polygon(sc([(hx - 6, hy + 2), (hx + 40, hy + 6), (hx + 42, hy + 9), (hx - 6, hy + 8)]), fill=QRED, outline=OL)
    d.line(sc([(hx - 2, hy + 5), (hx + 36, hy + 7)]), fill=(250, 140, 120, 255), width=lw(0.7))
    out = outlined(layer_poly(body, QS), 1.0)
    soft(out, body, [([(60, 112), (180, 130)], QSL[:3] + (230,)), ([(60, 92), (170, 106)], QSD[:3] + (150,))], 4)
    st = new(); sd = ImageDraw.Draw(st)                                         # the streaks of the back
    for k in range(16):
        x = 62 + k * 6.6
        sd.line(sc([(x, 96 + (k % 2) * 2), (x - 6, 100 + (k % 2) * 2)]), fill=QSD, width=lw(1.4))
    out.alpha_composite(clip_to(st, body))
    mask = new(); ImageDraw.Draw(mask).polygon(sc(spline([(hx + 2, hy - 2), (hx - 10, hy - 10), (hx - 26, hy - 8), (hx - 30, hy + 4), (hx - 22, hy + 12), (hx - 4, hy + 10)], 10)), fill=QBLK)
    out.alpha_composite(clip_to(mask, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(hx - 4, hy - 2), (hx + 8, hy + 1), (hx - 4, hy + 4)]), fill=QRED, outline=OL)        # the short upper jaw
    d.ellipse(sc([(hx - 20, hy - 6), (hx - 12, hy + 2)]), fill=(230, 60, 40, 255), outline=OL)          # the red eye-ring
    eye(d, hx - 16, hy - 2, 2.8, iris=(10, 10, 12, 255))
    for k in range(3): d.line(sc(spline([(hx - 30 - k * 4, hy - 2), (hx - 32 - k * 4, hy + 6), (hx - 30 - k * 4, hy + 14)], 6)), fill=QSD, width=lw(1.0))
    d.polygon(sc([(96, 98), (88, 84), (74, 86), (72, 98)]), fill=QS, outline=OL)                         # the dorsal
    for k in range(3): d.line(sc([(90 - k * 6, 97), (86 - k * 5, 88)]), fill=QSD, width=lw(0.7))
    fan(d, 120, 124, 70, 120, 12, QS, QSD, 6)                                                           # pelvic
    wing(d, (150, 118), (134, 124), (90, 160), QS, QSD)                                                # the near pectoral, swept
    chaff(d, rnd, (40, 70, 110, 100), 5)
    return im


def quelea_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1):
        pts = [(cx + s * 7, 80), (cx + s * 70, 116), (cx + s * 64, 124), (cx + s * 9, 100)]
        d.polygon(sc(spline(pts + [pts[0]], 10)), fill=QS, outline=OL)
        for k in range(7): d.line(sc([(cx + s * 8, 88), (cx + s * (24 + k * 7), 102 + k * 1.6)]), fill=QSD, width=lw(0.6))
    d.polygon(sc([(cx - 3, 168), (cx - 20, 206), (cx, 192), (cx + 20, 206), (cx + 3, 168)]), fill=QS, outline=OL)
    spine = [(cx, 50 + t * 4.8) for t in range(26)]
    top, bot = nosed(spine, [14, 20, 20, 17, 12, 7, 4], 0.18)
    body = poly(top, bot)
    d.polygon(sc([(cx - 2, 52), (cx, 10), (cx + 2, 52)]), fill=QRED, outline=OL)       # the long lower jaw
    out = outlined(layer_poly(body, QS), 1.0)
    soft(out, body, [([(cx - 12, 44), (cx + 12, 70)], QBLK[:3] + (255,))], 3)
    b = new(); bd = ImageDraw.Draw(b)
    for k in range(10): bd.line(sc([(cx - 6, 76 + k * 8), (cx, 80 + k * 8), (cx + 6, 76 + k * 8)]), fill=QSD, width=lw(1.2))
    out.alpha_composite(clip_to(b, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): eye(d, cx + s * 7, 58, 2.4, iris=(10, 10, 12, 255))
    chaff(d, rnd, (60, 150, 160, 200), 5)
    return im


# ---------------- the cream skylark gurnard
CR, CRD, CRL = (226, 206, 168, 255), (140, 110, 72, 255), (246, 236, 212, 255)
BUTTER = (246, 210, 70, 255)
WINGC = (196, 172, 128, 235)


def lark_wing(d, base, a0, a1, r, rnd):
    """A gurnard's great pectoral, spread like a lark's wing, with brown-barred rays and a blue edge."""
    x, y = base
    pts = [(x, y)] + [(x + r * math.cos(math.radians(a)), y + r * math.sin(math.radians(a))) for a in range(int(a0), int(a1) + 1, 3)]
    d.polygon(sc(pts), fill=WINGC, outline=OL)
    d.line(sc(pts[1:]), fill=(100, 140, 200, 255), width=lw(1.6))
    a = a0 + 4
    while a < a1:
        ex, ey = x + r * 0.96 * math.cos(math.radians(a)), y + r * 0.96 * math.sin(math.radians(a))
        d.line(sc([(x, y), (ex, ey)]), fill=CRD, width=lw(0.8))
        for t in (0.35, 0.55, 0.75):
            bx, by = x + (ex - x) * t, y + (ey - y) * t
            d.ellipse(sc([(bx - 1.2, by - 1.2), (bx + 1.2, by + 1.2)]), fill=CRD)
        a += 9


def lark_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(180 - t * 5.0, 118 + (t / 25) ** 2 * 4) for t in range(26)]
    top, bot, body = body_of(spine, [40, 42, 38, 32, 24, 16, 10, 6], 0.1)
    tx, ty = spine[-1]
    d.polygon(sc([(tx + 6, ty - 4), (tx - 22, ty - 18), (tx - 24, ty + 20), (tx + 6, ty + 5)]), fill=CR, outline=OL)    # a squared tail fin
    for k in range(7): d.line(sc([(tx + 4, ty), (tx - 22, ty - 16 + k * 6)]), fill=CRD, width=lw(0.7))
    lark_wing(d, (150, 128), 120, 250, 64, rnd)                                     # the far wing, raised behind
    out = outlined(layer_poly(body, CR), 1.0)
    hx, hy = max(top + bot, key=lambda q: q[0])
    soft(out, body, [([(70, 120), (190, 146)], CRL[:3] + (230,)), ([(150, 116), (194, 146)], BUTTER[:3] + (240,)),
                     ([(60, 96), (180, 108)], CRD[:3] + (120,))], 4)
    st = new(); sd = ImageDraw.Draw(st)
    for k in range(40):                                                            # the lark's streaks
        x, y = rnd.uniform(60, 176), rnd.uniform(96, 124)
        sd.line(sc([(x, y), (x - 3, y + 2.4)]), fill=CRD, width=lw(1.1))
    out.alpha_composite(clip_to(st, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the bony gurnard head: a sloping armoured brow, the eye high, the mouth low
    d.line(sc(spline([(hx - 30, hy - 18), (hx - 14, hy - 16), (hx, hy - 4)], 6)), fill=CRD, width=lw(1.4))
    eye(d, hx - 16, hy - 10, 3.8, iris=(20, 16, 12, 255))
    d.line(sc([(hx - 2, hy + 6), (hx - 10, hy + 8)]), fill=OL, width=lw(1.2))
    for k in range(3): d.line(sc(spline([(hx - 34 - k * 4, hy - 8), (hx - 36 - k * 4, hy + 4), (hx - 34 - k * 4, hy + 16)], 6)), fill=CRD, width=lw(1.0))
    # the crest: a little fan of dorsal spines up off the head, then the long soft dorsal
    for k in range(5):
        bx = hx - 38 - k * 5
        by = at(top, bx)[1]
        d.line(sc([(bx, by + 2), (bx - 6 + k, by - 16 + k * 1.6)]), fill=OL, width=lw(2.4))
        d.line(sc([(bx, by + 2), (bx - 6 + k, by - 16 + k * 1.6)]), fill=CRD, width=lw(1.2))
    dl, db = [], []
    for i in range(10, 23):
        x, y = at(top, spine[i][0])
        db.append((x, y + 2)); dl.append((x - 2, y - 7))
    d.polygon(sc(db + dl[::-1]), fill=CR, outline=OL)
    # the three walking feelers under the chin
    for k in range(3):
        bx = hx - 30 - k * 5
        d.line(sc(spline([(bx, hy + 16), (bx + 4, hy + 26), (bx + 10, hy + 32 + k * 2)], 6)), fill=OL, width=lw(2.4))
        d.line(sc(spline([(bx, hy + 16), (bx + 4, hy + 26), (bx + 10, hy + 32 + k * 2)], 6)), fill=(220, 120, 110, 255), width=lw(1.2))
    lark_wing(d, (148, 132), 20, 150, 58, rnd)                                      # the near wing, spread down and back
    return im


def lark_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1):
        a0, a1 = (110, 200) if s < 0 else (-20, 70)
        lark_wing(d, (cx + s * 12, 92), a0, a1, 70, rnd)
    d.polygon(sc([(cx - 4, 160), (cx - 18, 196), (cx + 18, 196), (cx + 4, 160)]), fill=CR, outline=OL)
    spine = [(cx, 40 + t * 5.0) for t in range(26)]
    top, bot = nosed(spine, [30, 36, 34, 28, 20, 12, 6], 0.12)
    body = poly(top, bot)
    out = outlined(layer_poly(body, CR), 1.0)
    st = new(); sd = ImageDraw.Draw(st)
    for k in range(50):
        x, y = rnd.uniform(cx - 16, cx + 16), rnd.uniform(60, 160)
        sd.line(sc([(x, y), (x + 1, y + 4)]), fill=CRD, width=lw(1.1))
    out.alpha_composite(clip_to(st, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for k in range(5): d.line(sc([(cx, 62 + k * 4), (cx + (k - 2) * 2, 54 + k * 4)]), fill=CRD, width=lw(1.6))   # the crest
    for s in (-1, 1): eye(d, cx + s * 10, 50, 3.2, iris=(20, 16, 12, 255))
    return im


save_all('Fish_Pit_ThermometerSnail', tarsier_side(random.Random(5791)), tarsier_top(random.Random(5791)))
save_all('Fish_Pit_ChaffJelly', quelea_side(random.Random(5792)), quelea_top(random.Random(5792)))
save_all('Fish_Pit_CreamJelly', lark_side(random.Random(5793)), lark_top(random.Random(5793)))
print('ok')
