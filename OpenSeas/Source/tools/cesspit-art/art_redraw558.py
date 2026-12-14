# Redraw 558: three of the plainest big creatures left, drawn again from their descriptions. The reef prowler of the
# reef (was a plain grey shark: now a whitetip that sleeps in caves, with a broad blunt flat head, heavy-lidded cat's
# eyes, the first dorsal and the top of the tail and the pectorals tipped bright white, gill slits, and the old bite
# scars of its hunting), the helicoprion of the kelp cathedral (was an olive shark with a burst at its chin: now a
# long-snouted, big-eyed ratfish-like shark, mottled olive, with the spiral saw of its teeth curled up out of its lower
# jaw as big as its head, every tooth showing) and the mourning whale of the whale fall (was a grey torpedo: now a round-
# headed slate whale with a white throat and belly, grooves down its throat, a blowhole, a small hooked dorsal, broad
# flukes, and the pale streaks running back from its eyes like tears).
#   python art_redraw558.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def sidebody(spine, ws, nose):
    top, bot = nosed(spine, ws, nose)
    if sum(p[1] for p in top) > sum(p[1] for p in bot): top, bot = bot, top
    return top, bot


def at(line, x): return min(line, key=lambda q: abs(q[0] - x))


def body_layer(body, col, back, belly, top, bot, blur=5, wb=12):
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=col)
    out = outlined(b, 1.0)
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.line(sc(top), fill=back, width=int(wb * S)); sd.line(sc(bot), fill=belly, width=int(wb * S))
    out.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(blur * S)), body))
    return out


def tipped(d, fin, tipfrac, col, tip):
    """A fin polygon with its outer part painted a second colour: the fin, then the tip clipped to it."""
    d.polygon(sc(fin), fill=col)


def fin_with_tip(im, fin, col, tipcol, tip_center, tip_r):
    f = new(); ImageDraw.Draw(f).polygon(sc(fin), fill=col)
    t = new(); ImageDraw.Draw(t).ellipse(sc([(tip_center[0] - tip_r, tip_center[1] - tip_r), (tip_center[0] + tip_r, tip_center[1] + tip_r)]), fill=tipcol)
    f.alpha_composite(clip_to(t, fin))
    return f


# ---------------- the reef prowler: a whitetip reef shark
RP, RPD, RPL, WT = (128, 136, 146, 255), (84, 92, 104, 255), (222, 226, 228, 255), (250, 252, 250, 255)


def prowler_side(rnd):
    spine = [(204 - t * 6.0, 112 + 3 * math.sin(t / 29.0 * math.pi * 1.2)) for t in range(30)]
    ws = [30, 36, 34, 29, 22, 14, 8, 5]
    top, bot = sidebody(spine, ws, 0.06)
    body = poly(top, bot)
    tx, ty = spine[-1]
    fins = new()
    d1b, d1a = at(top, 134), at(top, 108)
    dorsal = [(d1b[0], d1b[1] + 1)] + spline([(d1b[0] - 2, d1b[1] - 4), (d1b[0] - 10, d1b[1] - 22), (d1a[0] - 2, d1a[1] - 30)], 8) + spline([(d1a[0] - 2, d1a[1] - 30), (d1a[0] - 4, d1a[1] - 14), (d1a[0] - 8, d1a[1] - 2)], 6) + [(d1a[0] + 2, d1a[1] + 1)]
    cau = [(tx + 8, ty - 2), (tx - 14, ty - 34), (tx - 20, ty - 36), (tx - 8, ty - 4), (tx - 16, ty + 18), (tx - 10, ty + 20), (tx + 8, ty + 4)]
    pec_b = at(bot, 156)
    pec = [(pec_b[0] + 6, pec_b[1] - 2), (pec_b[0] - 22, pec_b[1] + 22), (pec_b[0] - 28, pec_b[1] + 22), (pec_b[0] - 8, pec_b[1] - 2)]
    pel_b = at(bot, 86)
    pel = [(pel_b[0] + 4, pel_b[1] - 2), (pel_b[0] - 10, pel_b[1] + 10), (pel_b[0] - 12, pel_b[1] - 1)]
    d2b = at(top, 64)
    d2 = [(d2b[0] + 4, d2b[1] + 1), (d2b[0] - 4, d2b[1] - 10), (d2b[0] - 10, d2b[1] - 9), (d2b[0] - 8, d2b[1] + 1)]
    an_b = at(bot, 62)
    anal = [(an_b[0] + 4, an_b[1] - 1), (an_b[0] - 4, an_b[1] + 9), (an_b[0] - 9, an_b[1] + 8), (an_b[0] - 8, an_b[1] - 1)]
    im = new()
    back = new()
    for (fin, c, r) in ((dorsal, (d1a[0] - 2, d1a[1] - 32), 9), (cau, (tx - 18, ty - 36), 10), (pec, (pec_b[0] - 26, pec_b[1] + 22), 9)):
        back.alpha_composite(fin_with_tip(back, fin, RPD, WT, c, r))
    bd = ImageDraw.Draw(back)
    for f in (pel, d2, anal): bd.polygon(sc(f), fill=RPD)
    im.alpha_composite(outlined(back, 0.9))
    im.alpha_composite(body_layer(body, RP, RPD, RPL, top, bot))
    d = ImageDraw.Draw(im)
    # the counter-shaded belly line
    d.line(sc(spline([at(bot, 196), (170, at(bot, 170)[1] - 7), (120, at(bot, 120)[1] - 6), (70, at(bot, 70)[1] - 4), (30, at(bot, 30)[1] - 2)], 10)), fill=(196, 202, 206, 255), width=max(1, int(1 * S)))
    # gill slits
    for k in range(5):
        x = 170 - k * 4.4
        a, b = at(top, x), at(bot, x)
        d.line(sc([(x + 1, a[1] + (b[1] - a[1]) * 0.32), (x - 1, a[1] + (b[1] - a[1]) * 0.72)]), fill=RPD, width=max(1, int(1 * S)))
    # the broad blunt head: a mouth line low and back, a nostril flap
    d.line(sc(spline([(204, 118), (196, 122), (184, 122)], 6)), fill=OL, width=max(1, int(1.2 * S)))
    d.ellipse(sc([(198, 112), (201, 114)]), fill=OL)
    # the heavy-lidded cat's eye: pale ring, slit pupil, a lid drawn half over it
    ex, ey = 186, 108
    d.ellipse(sc([(ex - 4.5, ey - 3.2), (ex + 4.5, ey + 3.2)]), fill=(214, 210, 170, 255), outline=OL, width=max(1, int(0.8 * S)))
    d.ellipse(sc([(ex - 0.8, ey - 2.8), (ex + 0.8, ey + 2.8)]), fill=OL)
    d.chord(sc([(ex - 5, ey - 4.5), (ex + 5, ey + 2.4)]), 180, 360, fill=RP, outline=OL)
    # old bite scars down the flank
    for (x, y, L) in ((134, 104, 12), (104, 110, 9)):
        d.line(sc([(x, y), (x - L, y + 3)]), fill=(196, 200, 204, 255), width=max(1, int(1 * S)))
        d.line(sc([(x - 2, y + 3), (x - L + 2, y + 6)]), fill=(196, 200, 204, 255), width=max(1, int(0.8 * S)))
    return im


def prowler_top(rnd):
    cx = 112
    spine = [(cx, 22 + t * 6.0) for t in range(31)]
    ws = [40, 36, 30, 24, 17, 11, 7, 4]
    top, bot = nosed(spine, ws, 0.06)
    body = poly(top, bot)
    back = new()
    for s in (-1, 1):
        pec = [(cx + s * 12, 62), (cx + s * 50, 96), (cx + s * 52, 102), (cx + s * 14, 84)]
        back.alpha_composite(fin_with_tip(back, pec, RPD, WT, (cx + s * 50, 99), 9))
        ImageDraw.Draw(back).polygon(sc([(cx + s * 6, 132), (cx + s * 16, 146), (cx + s * 5, 146)]), fill=RPD)
    cau = [(cx, 196), (cx - 18, 216), (cx - 14, 220), (cx, 206), (cx + 10, 214), (cx + 12, 210), (cx + 2, 196)]
    back.alpha_composite(fin_with_tip(back, cau, RPD, WT, (cx - 17, 219), 8))
    im = new(); im.alpha_composite(outlined(back, 0.9))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=RP)
    im.alpha_composite(outlined(b, 1.0))
    g = new(); ImageDraw.Draw(g).line(sc([(cx, 30), (cx, 196)]), fill=RPD, width=int(9 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(4 * S)), body))
    d = ImageDraw.Draw(im)
    dors = [(cx - 2, 78), (cx, 98), (cx + 2, 78)]                       # the first dorsal seen from above, white-tipped
    d.polygon(sc([(cx - 3, 76), (cx, 104), (cx + 3, 76)]), fill=RPD, outline=OL)
    d.polygon(sc([(cx - 2, 96), (cx, 104), (cx + 2, 96)]), fill=WT)
    for s in (-1, 1):
        d.ellipse(sc([(cx + s * 17 - 2.5, 34), (cx + s * 17 + 2.5, 39)]), fill=(214, 210, 170, 255), outline=OL)
    return im


# ---------------- the helicoprion
HE, HED, HEL = (126, 132, 94, 255), (80, 86, 58, 255), (198, 196, 164, 255)
TOOTH, TOOTHD = (244, 238, 216, 255), (176, 166, 138, 255)


def whorl(d, cx, cy, r0, turns, k0, col, dcol):
    """The spiral of teeth: an Archimedean spiral of r from r0, teeth standing outwards along it, bigger outside."""
    pts = []
    n = int(turns * 40)
    for i in range(n + 1):
        a = i / 40.0 * 2 * math.pi
        r = r0 * (0.18 + 0.82 * i / n)
        pts.append((cx + math.cos(a + k0) * r, cy + math.sin(a + k0) * r))
    d.line(sc(pts), fill=dcol, width=max(1, int(2.6 * S)))
    for i in range(4, n + 1, 3):
        a = i / 40.0 * 2 * math.pi + k0
        r = r0 * (0.18 + 0.82 * i / n)
        h = 1.6 + 4.2 * i / n
        bx, by = cx + math.cos(a) * r, cy + math.sin(a) * r
        ux, uy = math.cos(a), math.sin(a); vx, vy = -uy, ux
        w = 1.0 + 1.6 * i / n
        d.polygon(sc([(bx - vx * w, by - vy * w), (bx + ux * h + vx * w * 0.6, by + uy * h + vy * w * 0.6), (bx + vx * w, by + vy * w)]), fill=col, outline=OL)


def helico_side(rnd):
    spine = [(196 - t * 5.8, 106 + 2 * math.sin(t / 29.0 * math.pi)) for t in range(30)]
    ws = [16, 30, 34, 30, 22, 13, 7, 4]
    top, bot = sidebody(spine, ws, 0.1)
    body = poly(top, bot)
    tx, ty = spine[-1]
    back = new(); bd = ImageDraw.Draw(back)
    d1 = at(top, 136)
    bd.polygon(sc([(d1[0] + 4, d1[1] + 1), (d1[0] - 4, d1[1] - 26), (d1[0] - 8, d1[1] - 28), (d1[0] - 18, d1[1] + 1)]), fill=HED)       # one tall dorsal, a spine on its front
    bd.line(sc([(d1[0] + 3, d1[1]), (d1[0] - 5, d1[1] - 30)]), fill=TOOTH, width=max(1, int(1.4 * S)))
    bd.polygon(sc([(tx + 10, ty - 1), (tx - 12, ty - 22), (tx - 16, ty - 20), (tx - 6, ty), (tx - 12, ty + 16), (tx - 6, ty + 16), (tx + 10, ty + 3)]), fill=HED)
    pb = at(bot, 152)
    bd.polygon(sc([(pb[0] + 6, pb[1] - 2), (pb[0] - 20, pb[1] + 20), (pb[0] - 26, pb[1] + 18), (pb[0] - 8, pb[1] - 2)]), fill=HED)
    pv = at(bot, 84)
    bd.polygon(sc([(pv[0] + 4, pv[1] - 1), (pv[0] - 8, pv[1] + 10), (pv[0] - 12, pv[1] - 1)]), fill=HED)
    im = new(); im.alpha_composite(outlined(back, 0.9))
    im.alpha_composite(body_layer(body, HE, HED, HEL, top, bot))
    # mottling: darker olive blotches over the back
    mo = new(); md = ImageDraw.Draw(mo)
    for _ in range(26):
        x = rnd.uniform(40, 180); a = at(top, x)
        y = a[1] + rnd.uniform(2, 12); r = rnd.uniform(2, 4.5)
        md.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=(84, 92, 60, 150))
    im.alpha_composite(clip_to(mo.filter(ImageFilter.GaussianBlur(0.8 * S)), body))
    d = ImageDraw.Draw(im)
    for k in range(5):                                                    # gill slits
        x = 162 - k * 4
        a, b = at(top, x), at(bot, x)
        d.line(sc([(x + 1, a[1] + (b[1] - a[1]) * 0.3), (x - 1, a[1] + (b[1] - a[1]) * 0.75)]), fill=HED, width=max(1, int(1 * S)))
    # a long pointed snout over the jaw
    d.polygon(sc([(194, 102), (214, 104), (196, 110)]), fill=HE, outline=OL)
    # the big eye, green-gold
    eye(d, 180, 100, 5.2, iris=(150, 170, 60, 255))
    # the whorl, curled up out of the lower jaw: the jaw line, the whorl under it, its teeth outwards
    d.line(sc(spline([(196, 110), (186, 114), (172, 114)], 6)), fill=OL, width=max(1, int(1.2 * S)))
    w = new(); wd = ImageDraw.Draw(w)
    wcx, wcy = 184, 122
    wd.ellipse(sc([(wcx - 15, wcy - 15), (wcx + 15, wcy + 15)]), fill=(150, 128, 120, 255))       # the gum it sits in
    whorl(wd, wcx, wcy, 14, 2.4, -math.pi / 2, TOOTH, TOOTHD)
    im.alpha_composite(outlined(w, 0.8))
    return im


def helico_top(rnd):
    cx = 112
    spine = [(cx, 20 + t * 6.0) for t in range(31)]
    ws = [10, 26, 30, 26, 18, 11, 6, 3]
    top, bot = nosed(spine, ws, 0.1)
    body = poly(top, bot)
    back = new(); bd = ImageDraw.Draw(back)
    for s in (-1, 1):
        bd.polygon(sc([(cx + s * 10, 62), (cx + s * 44, 92), (cx + s * 44, 98), (cx + s * 12, 84)]), fill=HED)
        bd.polygon(sc([(cx + s * 6, 136), (cx + s * 15, 148), (cx + s * 5, 148)]), fill=HED)
    bd.polygon(sc([(cx, 194), (cx - 16, 214), (cx - 12, 218), (cx, 204), (cx + 9, 212), (cx + 11, 208), (cx + 2, 194)]), fill=HED)
    im = new(); im.alpha_composite(outlined(back, 0.9))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=HE)
    im.alpha_composite(outlined(b, 1.0))
    mo = new(); md = ImageDraw.Draw(mo)
    md.line(sc([(cx, 30), (cx, 196)]), fill=HED, width=int(8 * S))
    for _ in range(24):
        x, y = cx + rnd.uniform(-12, 12), rnd.uniform(40, 186); r = rnd.uniform(2, 4)
        md.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(84, 92, 60, 160))
    im.alpha_composite(clip_to(mo.filter(ImageFilter.GaussianBlur(1.2 * S)), body))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 2, 72), (cx, 98), (cx + 2, 72)]), fill=HED, outline=OL)
    for s in (-1, 1): eye(d, cx + s * 11, 34, 3.4, iris=(150, 170, 60, 255))
    # the whorl showing under the chin, edge-on, a row of teeth at the front
    d.ellipse(sc([(cx - 4, 18), (cx + 4, 38)]), fill=(150, 128, 120, 255), outline=OL)
    for k in range(6):
        y = 20 + k * 3
        d.polygon(sc([(cx - 3, y), (cx, y - 3.5), (cx + 3, y)]), fill=TOOTH, outline=OL)
    return im


# ---------------- the mourning whale
MW, MWD, MWL, MWW = (88, 98, 112, 255), (54, 62, 74, 255), (128, 140, 154, 255), (232, 236, 236, 255)


def whale_side(rnd):
    spine = [(206 - t * 6.0, 108 + max(0.0, t - 18) ** 1.5 * 0.4) for t in range(30)]
    ws = [40, 48, 48, 42, 32, 20, 11, 7]
    top, bot = sidebody(spine, ws, 0.12)
    body = poly(top, bot)
    tx, ty = spine[-1]
    back = new(); bd = ImageDraw.Draw(back)
    ang = math.atan2(ty - spine[-3][1], tx - spine[-3][0])
    for s in (-1, 1):                                                     # the flukes, broad, swept back
        a = ang + s * 1.15
        bd.polygon(sc([(tx + 6, ty), (tx + math.cos(a) * 26 + math.cos(ang) * 6, ty + math.sin(a) * 26 + math.sin(ang) * 6), (tx + math.cos(a) * 24 + math.cos(ang) * 14, ty + math.sin(a) * 24 + math.sin(ang) * 14), (tx + math.cos(ang) * 6, ty + math.sin(ang) * 6)]), fill=MWD)
    pb = at(bot, 160)
    bd.polygon(sc([(pb[0] + 8, pb[1] - 3), (pb[0] - 12, pb[1] + 22), (pb[0] - 20, pb[1] + 22), (pb[0] - 8, pb[1] - 3)]), fill=MWD)       # the flipper
    db = at(top, 92)
    bd.polygon(sc([(db[0] + 10, db[1] + 1), (db[0] - 4, db[1] - 12), (db[0] - 10, db[1] - 12), (db[0] - 6, db[1] + 1)]), fill=MWD)         # the small hooked dorsal
    im = new(); im.alpha_composite(outlined(back, 0.9))
    im.alpha_composite(body_layer(body, MW, MWD, MWL, top, bot, blur=6, wb=14))
    # the white throat and belly, its edge waved
    wl = new(); wd = ImageDraw.Draw(wl)
    edge = [(210, at(bot, 204)[1] - 9)]
    for x in range(200, 80, -8): edge.append((x, at(bot, x)[1] - 9 - 3 * math.sin(x / 9.0)))
    wd.polygon(sc(edge + [(80, 160), (214, 160)]), fill=MWW)
    im.alpha_composite(clip_to(wl.filter(ImageFilter.GaussianBlur(0.8 * S)), body))
    gr = new(); grd = ImageDraw.Draw(gr)
    for k in range(5):                                                    # the grooves down its throat
        y0 = at(bot, 190)[1] - 6 + k * 1.4
        grd.line(sc(spline([(204, y0 - 2), (178, y0 + 1 + k * 0.3), (150, y0 + k * 0.4)], 6)), fill=(176, 184, 190, 255), width=max(1, int(0.8 * S)))
    im.alpha_composite(clip_to(gr, body))
    d = ImageDraw.Draw(im)
    # the mouth, a long curve, and the round melon over it
    d.line(sc(spline([(208, 112), (198, 116), (182, 114), (172, 110)], 8)), fill=OL, width=max(1, int(1.2 * S)))
    # the eye, and the pale tear streaks running back from it
    ex, ey = 174, 104
    for k, (dy, L) in enumerate(((0, 50), (3, 36), (-2, 28))):
        pts = spline([(ex - 2, ey + 1 + dy * 0.3), (ex - L * 0.4, ey + 3 + dy), (ex - L, ey + 7 + dy * 1.6)], 8)
        d.line(sc(pts), fill=(196, 208, 220, 220), width=max(1, int((2.2 - k * 0.5) * S)))
    d.ellipse(sc([(ex - 3, ey - 2.4), (ex + 3, ey + 2.4)]), fill=(20, 20, 26, 255), outline=OL)
    d.ellipse(sc([(ex - 1, ey - 1.6), (ex + 0.6, ey - 0.2)]), fill=(200, 210, 220, 255))
    # the blowhole
    bh = at(top, 176)
    d.arc(sc([(bh[0] - 4, bh[1] - 1), (bh[0] + 4, bh[1] + 4)]), 200, 340, fill=OL, width=max(1, int(1.2 * S)))
    # scratches from the bones it lies on
    for _ in range(8):
        x = rnd.uniform(80, 160); a = at(top, x); y = a[1] + rnd.uniform(5, 14)
        d.line(sc([(x, y), (x - rnd.uniform(6, 12), y + rnd.uniform(-2, 2))]), fill=MWL, width=max(1, int(0.8 * S)))
    return im


def whale_top(rnd):
    cx = 112
    spine = [(cx, 18 + t * 6.2) for t in range(31)]
    ws = [40, 50, 48, 40, 30, 18, 10, 6]
    top, bot = nosed(spine, ws, 0.1)
    body = poly(top, bot)
    back = new(); bd = ImageDraw.Draw(back)
    for s in (-1, 1):
        bd.polygon(sc([(cx + s * 18, 58), (cx + s * 52, 86), (cx + s * 50, 92), (cx + s * 16, 80)]), fill=MWD)
        bd.polygon(sc([(cx + s * 2, 198), (cx + s * 34, 214), (cx + s * 30, 220), (cx + s * 2, 210)]), fill=MWD)
    im = new(); im.alpha_composite(outlined(back, 0.9))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=MW)
    im.alpha_composite(outlined(b, 1.0))
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc([(cx, 24), (cx, 200)]), fill=MWD, width=int(12 * S))
    for s in (-1, 1): gd.line(sc(spline([(cx + s * 22, 60), (cx + s * 22, 120), (cx + s * 12, 180)], 8)), fill=MWL, width=int(6 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(5 * S)), body))
    d = ImageDraw.Draw(im)
    for s in (-1, 1):                                                     # the eyes at its sides, and the tears running back from them
        ex = cx + s * 22
        d.line(sc(spline([(ex, 44), (ex + s * 1, 62), (ex - s * 2, 84)], 8)), fill=(196, 208, 220, 230), width=max(1, int(2 * S)))
        d.line(sc(spline([(ex - s * 3, 46), (ex - s * 4, 60), (ex - s * 6, 72)], 8)), fill=(196, 208, 220, 200), width=max(1, int(1.4 * S)))
        d.ellipse(sc([(ex - 2.6, 40), (ex + 2.6, 46)]), fill=(20, 20, 26, 255), outline=OL)
    for s in (-1, 1): d.ellipse(sc([(cx + s * 2.2 - 1.2, 54), (cx + s * 2.2 + 1.2, 59)]), fill=OL)    # the blowhole
    d.polygon(sc([(cx - 2, 120), (cx, 136), (cx + 2, 120)]), fill=MWD, outline=OL)                     # the dorsal, from above
    return im


save_all('Fish_Pit_ReefProwler', prowler_side(random.Random(5581)), prowler_top(random.Random(5581)))
save_all('Fish_Pit_Helicoprion', helico_side(random.Random(5582)), helico_top(random.Random(5582)))
save_all('Fish_Pit_MourningWhale', whale_side(random.Random(5583)), whale_top(random.Random(5583)))
print('ok')
