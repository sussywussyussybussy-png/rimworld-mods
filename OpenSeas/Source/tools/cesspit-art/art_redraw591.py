# Redraw 591: four creatures that were still plain. The cinder iguana of the lava gardens (a leviathan, and still
# drawn as a land lizard walking on four legs: now swimming, its legs folded back along its sides with the toes webbed
# into fins, its tail flattened into a tall finned paddle the way a newt's is, a frill of gills behind the jaw, black
# glass of a hide with the orange of the gardens' cracks glowing between its scales, the saw crest, and its old blunt
# face crusted white with salt), the sea elephant of the drowned menagerie (was a smooth brown sausage of a seal: now
# a great scarred old bull, mottled grey and brown, the pink callused shield of his chest, rolls of fat at the neck,
# his drooping trunk of a nose, bristling whiskers, barnacles, and his fore flippers clawed), the barreleye of the
# glowing curtain (was a grey cylinder with a dome: now dark bronze with big silvered scales, wide clear pectoral fins
# held out like wings, and under its clear dome the two green barrel eyes, the brain behind them and the two little
# nostrils in front that everyone takes for its eyes) and the dragonfish of the pressing dark (was a plain black stick:
# now a long scaleless black eel-like fish with a gloss on it, its jaw open on long glass fangs, the red light under
# its eye, a row of violet lights along its belly, its dorsal and anal fins set far back by the tail, and a long chin
# barbel ending in a glowing lure).
#   python art_redraw591.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def box_of(pts, pad=0):
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return [(min(xs) - pad, min(ys) - pad), (max(xs) + pad, max(ys) + pad)]


def glowdots(im, pts, col, r, blur=2.0):
    g = new(); gd = ImageDraw.Draw(g)
    for x, y in pts: gd.ellipse(sc([(x - r * 2.2, y - r * 2.2), (x + r * 2.2, y + r * 2.2)]), fill=col[:3] + (120,))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))
    d = ImageDraw.Draw(im)
    for x, y in pts: d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col, outline=OL)


# ---------------- the cinder iguana
IG, IGD, IGL = (40, 38, 44, 255), (18, 16, 20, 255), (92, 90, 100, 255)
LAVA, LAVAL = (255, 120, 40, 255), (255, 210, 120, 255)
SALT = (236, 232, 222, 255)


def webbed_foot(d, x, y, ang, L, col):
    """A leg folded back along the side, its long toes webbed into a fin."""
    ex, ey = x + math.cos(ang) * L, y + math.sin(ang) * L
    d.line(sc([(x, y), (ex, ey)]), fill=OL, width=lw(7.0)); d.line(sc([(x, y), (ex, ey)]), fill=col, width=lw(5.0))
    toes = []
    for k in range(5):
        a = ang + (k - 2) * 0.22
        toes.append((ex + math.cos(a) * 16, ey + math.sin(a) * 16))
    web = [(ex, ey)] + [((toes[k][0] + toes[k + 1][0]) / 2 - math.cos(ang) * 3, (toes[k][1] + toes[k + 1][1]) / 2 - math.sin(ang) * 3) if j else toes[k] for k in range(5) for j in (0, 1) if not (k == 4 and j)]
    d.polygon(sc(web), fill=(70, 66, 76, 235), outline=OL)
    for t in toes:
        d.line(sc([(ex, ey), t]), fill=IGD, width=lw(1.4))
        d.ellipse(sc([(t[0] - 1.4, t[1] - 1.4), (t[0] + 1.4, t[1] + 1.4)]), fill=(200, 190, 170, 255))


def iguana_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(196 - t * 7.4, 112 + 6 * math.sin(t / 4.0 + 0.6)) for t in range(25)]
    top, bot, body = body_of(spine, [22, 26, 24, 18, 12, 7, 3], 0.22)
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    # the tail's paddle: a tall fin above and below the flattened back half, wavy and rayed
    tail = [p for p in top if p[0] < 110]
    tb = [p for p in bot if p[0] < 110]
    up = [(x, y - 14 * min(1.0, (110 - x) / 30.0) - 3 * math.sin(x / 6.0)) for x, y in tail]
    dn = [(x, y + 11 * min(1.0, (110 - x) / 30.0) + 3 * math.sin(x / 6.0)) for x, y in tb]
    d.polygon(sc(tail + up[::-1]), fill=(80, 60, 60, 235), outline=OL)
    d.polygon(sc(tb + dn[::-1]), fill=(80, 60, 60, 235), outline=OL)
    for (x, y), (x2, y2) in list(zip(tail, up))[::3] + list(zip(tb, dn))[::3]:
        d.line(sc([(x, y), (x2, y2)]), fill=(150, 70, 40, 255), width=lw(0.8))
    # the far legs, folded back
    webbed_foot(d, 150, at(bot, 150)[1] - 6, math.radians(160), 26, IGD)
    webbed_foot(d, 104, at(bot, 104)[1] - 4, math.radians(170), 22, IGD)
    # the saw crest along the back, the long spines at the neck
    for x in range(176, 40, -6):
        y = at(top, x)[1]
        h = 13 if x > 120 else max(4, 13 * (x - 40) / 80.0)
        d.polygon(sc([(x - 3, y + 2), (x - 1, y - h), (x + 3, y + 2)]), fill=IGL, outline=OL)
    out = outlined(layer_poly(body, IG), 1.0)
    soft(out, body, [(box_of(top, 2), IGL[:3] + (90,)), (box_of(bot, 3), IGD[:3] + (160,))], 4)
    # the black-glass scales, and the cracks between them glowing orange
    sc_ = new(); sd = ImageDraw.Draw(sc_)
    for _ in range(170):
        x = rnd.uniform(tx, hx); yt, yb = at(top, x)[1], at(bot, x)[1]
        y = rnd.uniform(yt, yb); r = rnd.uniform(2.2, 4.2)
        sd.polygon(sc([(x - r, y), (x, y - r * 0.8), (x + r, y), (x, y + r * 0.8)]), fill=rnd.choice([IG, IGD, (56, 54, 62, 255)]), outline=(200, 80, 30, 200))
    for _ in range(26):
        x = rnd.uniform(tx + 30, hx - 30); y = rnd.uniform(at(top, x)[1] + 3, at(bot, x)[1] - 3)
        sd.line(sc([(x, y), (x + rnd.uniform(-8, 8), y + rnd.uniform(-5, 5))]), fill=LAVA, width=lw(1.0))
    out.alpha_composite(clip_to(sc_, body))
    gl = new(); ImageDraw.Draw(gl).ellipse(sc([(90, 112), (170, 140)]), fill=(255, 110, 40, 70))
    out.alpha_composite(clip_to(gl.filter(ImageFilter.GaussianBlur(8 * S)), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the near legs, folded back with webbed toes
    webbed_foot(d, 158, at(bot, 158)[1] - 4, math.radians(165), 30, IG)
    webbed_foot(d, 110, at(bot, 110)[1] - 2, math.radians(175), 26, IG)
    # the gill frill behind the jaw: three feathery red plumes
    for k in range(3):
        gx, gy = hx - 34 - k * 3, hy - 4 + k * 6
        pts = [(gx, gy), (gx - 12, gy - 6 + k * 3), (gx - 16, gy - 2 + k * 3)]
        d.line(sc(pts), fill=OL, width=lw(3.6)); d.line(sc(pts), fill=(220, 70, 60, 255), width=lw(2.2))
        for j in range(4): d.line(sc([(gx - 4 - j * 3, gy - 2 + k * 2), (gx - 6 - j * 3, gy - 6 + k * 2)]), fill=(250, 140, 120, 255), width=lw(0.8))
    # the blunt old face crusted white with salt, the sneezed salt drifting off it
    face = [(hx - 22, hy - 14), (hx - 6, hy - 12), (hx + 2, hy - 4), (hx, hy + 6), (hx - 18, hy + 6)]
    d.polygon(sc(spline(face + [face[0]], 4)), fill=SALT, outline=OL)
    for _ in range(14):
        x, y = rnd.uniform(hx - 20, hx - 2), rnd.uniform(hy - 12, hy + 4)
        d.ellipse(sc([(x - 1.6, y - 1.2), (x + 1.6, y + 1.2)]), fill=(190, 186, 176, 255))
    for k in range(5):
        x, y = hx + 6 + k * 3, hy - 12 - k * 4 + rnd.uniform(-2, 2)
        d.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=(250, 250, 246, 220))
    d.line(sc([(hx + 1, hy + 2), (hx - 18, hy + 4)]), fill=OL, width=lw(1.4))
    eye(d, hx - 14, hy - 5, 3.6, iris=(200, 50, 30, 255))
    return im


def iguana_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx + 8 * math.sin(t / 3.6), 22 + t * 8.0) for t in range(25)]
    # the legs splayed back, webbed, and the paddle of a tail seen edge-on with its fin
    for s in (-1, 1):
        webbed_foot(d, cx + s * 12, 64, math.radians(90 - s * 55), 26, IG)
        webbed_foot(d, cx + s * 10 + 2, 116, math.radians(90 - s * 40), 24, IG)
    tp, bt = nosed(spine, [16, 20, 19, 14, 9, 5, 2.4], 0.22)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, IG), 1.0)
    sc_ = new(); sd = ImageDraw.Draw(sc_)
    for _ in range(140):
        x, y, r = rnd.uniform(cx - 22, cx + 22), rnd.uniform(20, 210), rnd.uniform(2, 3.6)
        sd.polygon(sc([(x - r, y), (x, y - r * 0.8), (x + r, y), (x, y + r * 0.8)]), fill=rnd.choice([IG, IGD, (56, 54, 62, 255)]), outline=(200, 80, 30, 200))
    out.alpha_composite(clip_to(sc_, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc(spline([(spine[k][0], spine[k][1]) for k in range(3, 25, 3)], 6)), fill=IGL, width=lw(2.4))   # the crest, edge-on
    d.polygon(sc([(cx - 9, 22), (cx + 9, 22), (cx + 7, 36), (cx - 7, 36)]), fill=SALT, outline=OL)
    for s in (-1, 1): eye(d, cx + s * 9, 34, 2.4, iris=(200, 50, 30, 255))
    return im


# ---------------- the sea elephant
SE, SED, SEL = (132, 116, 100, 255), (78, 66, 56, 255), (186, 172, 154, 255)
SHIELD = (226, 160, 150, 255)


def seal_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(170 - t * 5.8, 120 + 4 * math.sin(t / 5.0)) for t in range(25)]
    top, bot, body = body_of(spine, [36, 44, 42, 36, 26, 16, 9], 0.16)
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    # the hind flippers, spread like a fish's tail, clawed
    for s in (-1, 1):
        pts = [(tx + 6, ty), (tx - 22, ty + s * 18), (tx - 26, ty + s * 10), (tx - 24, ty + s * 2), (tx + 4, ty + s * 2)]
        d.polygon(sc(pts), fill=SED, outline=OL)
        for k in range(4): d.line(sc([(tx + 2, ty + s * 2), (tx - 24 + k, ty + s * (4 + k * 4))]), fill=SE, width=lw(0.8))
    out = outlined(layer_poly(body, SE), 1.0)
    soft(out, body, [(box_of(top, 3), SED[:3] + (150,)), ([(40, 130), (170, 170)], SEL[:3] + (150,))], 6)
    mo = new(); md = ImageDraw.Draw(mo)
    for _ in range(40):   # the mottling
        x, y, r = rnd.uniform(tx, hx), rnd.uniform(90, 160), rnd.uniform(3, 8)
        md.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=rnd.choice([SED, SEL, (110, 100, 92, 255)])[:3] + (110,))
    for _ in range(9):   # old scars
        x, y = rnd.uniform(70, 160), rnd.uniform(96, 140)
        a = rnd.uniform(-0.6, 0.6)
        md.line(sc([(x, y), (x + math.cos(a) * 12, y + math.sin(a) * 12)]), fill=(210, 190, 176, 220), width=lw(1.2))
    # the pink callused shield over the chest and the rolls of fat at the neck
    md.ellipse(sc([(118, 126), (164, 170)]), fill=SHIELD[:3] + (200,))
    for k in range(4):
        x = 146 + k * 6
        md.arc(sc([(x - 10, 92), (x + 6, 160)]), 290, 70, fill=SED[:3] + (200,), width=lw(1.4))
    out.alpha_composite(clip_to(mo.filter(ImageFilter.GaussianBlur(0.6 * S)), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for _ in range(6):   # barnacles
        x = rnd.uniform(60, 140); y = at(top, x)[1] + rnd.uniform(3, 12)
        d.ellipse(sc([(x - 2.6, y - 2), (x + 2.6, y + 2)]), fill=(220, 214, 200, 255), outline=OL)
        d.ellipse(sc([(x - 1, y - 0.8), (x + 1, y + 0.8)]), fill=(120, 110, 100, 255))
    # the fore flipper, clawed
    fy = at(bot, 136)[1]
    fl = [(142, fy - 8), (150, fy + 12), (144, fy + 20), (130, fy + 18), (126, fy - 6)]
    d.polygon(sc(fl), fill=SED, outline=OL)
    for k in range(4): d.line(sc([(131 + k * 4, fy + 18), (132 + k * 4, fy + 22)]), fill=(40, 34, 30, 255), width=lw(1.4))
    # the head: the great drooping trunk of a nose, the whiskers, the big wet eye
    trunk = [(hx - 14, hy - 18), (hx + 6, hy - 16), (hx + 18, hy - 6), (hx + 20, hy + 14), (hx + 13, hy + 24), (hx + 5, hy + 18), (hx + 6, hy + 2), (hx - 8, hy - 4)]
    d.polygon(sc(spline(trunk + [trunk[0]], 4)), fill=SE, outline=OL)
    for k in range(3): d.arc(sc([(hx - 2, hy - 10 + k * 5), (hx + 14, hy - 2 + k * 5)]), 270, 60, fill=SED, width=lw(1.0))
    d.ellipse(sc([(hx + 10, hy + 17), (hx + 16, hy + 23)]), fill=(40, 30, 28, 255))
    for k in range(7):
        sx, sy = hx - 4 + k * 1.4, hy + 6 + k * 1.2
        d.line(sc([(sx, sy), (sx + 16 + k, sy + 4 - k * 1.6)]), fill=(240, 236, 226, 230), width=lw(0.7))
    d.line(sc([(hx - 4, hy + 10), (hx - 16, hy + 12)]), fill=OL, width=lw(1.3))
    eye(d, hx - 14, hy - 6, 4.6, iris=(30, 24, 20, 255))
    return im


def seal_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 28 + t * 7.0) for t in range(25)]
    ex, ey = spine[-1]
    for s in (-1, 1):
        d.polygon(sc([(cx + s * 3, ey - 6), (cx + s * 22, ey + 22), (cx + s * 12, ey + 26), (cx + s * 2, ey + 6)]), fill=SED, outline=OL)
        d.polygon(sc([(cx + s * 26, 70), (cx + s * 48, 92), (cx + s * 42, 100), (cx + s * 24, 86)]), fill=SED, outline=OL)
    tp, bt = nosed(spine, [26, 36, 36, 30, 22, 13, 6], 0.18)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, SE), 1.0)
    mo = new(); md = ImageDraw.Draw(mo)
    for _ in range(40):
        x, y, r = rnd.uniform(cx - 34, cx + 34), rnd.uniform(30, 196), rnd.uniform(3, 8)
        md.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=rnd.choice([SED, SEL])[:3] + (110,))
    for k in range(4): md.arc(sc([(cx - 22, 44 + k * 5), (cx + 22, 70 + k * 5)]), 200, 340, fill=SED[:3] + (200,), width=lw(1.2))
    out.alpha_composite(clip_to(mo, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 7, 30), (cx + 7, 30), (cx + 5, 18), (cx - 5, 18)]), fill=SE, outline=OL)   # the trunk, from above
    for s in (-1, 1):
        eye(d, cx + s * 11, 38, 3.0, iris=(30, 24, 20, 255))
        for k in range(4): d.line(sc([(cx + s * 6, 26 + k * 2), (cx + s * 20, 22 + k * 3)]), fill=(240, 236, 226, 230), width=lw(0.7))
    return im


# ---------------- the barreleye
BE, BED, BEL = (88, 70, 56, 255), (48, 36, 28, 255), (170, 150, 128, 255)
GREEN, GREENL = (60, 210, 110, 255), (190, 255, 200, 255)


def barreleye_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(176 - t * 5.2, 124) for t in range(25)]
    top, bot, body = body_of(spine, [26, 30, 30, 26, 19, 12, 8], 0.10)
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    # the big clear pectoral fins held out like wings, the far one behind
    fan(d, 136, hy + 10, 150, 250, 42, (200, 220, 230, 110), (140, 160, 170, 200), 9)
    tailfan(d, tx + 4, ty, 20, 24, (110, 90, 76, 220), BED, 9)
    d.polygon(sc([(84, at(top, 84)[1] + 2), (76, at(top, 76)[1] - 12), (64, at(top, 64)[1] + 2)]), fill=(110, 90, 76, 220), outline=OL)
    d.polygon(sc([(80, at(bot, 80)[1] - 2), (72, at(bot, 72)[1] + 10), (62, at(bot, 62)[1] - 2)]), fill=(110, 90, 76, 220), outline=OL)
    out = outlined(layer_poly(body, BE), 1.0)
    soft(out, body, [(box_of(top, 3), BED[:3] + (160,)), ([(60, 130), (170, 150)], BEL[:3] + (120,))], 5)
    # big silvered scales
    sc_ = new(); sd = ImageDraw.Draw(sc_)
    for x in range(int(tx), int(hx - 30), 9):
        for k, y in enumerate(range(96, 156, 8)):
            xx = x + (4 if k % 2 else 0)
            sd.arc(sc([(xx - 6, y - 5), (xx + 6, y + 5)]), 270, 90, fill=(200, 196, 190, 150), width=lw(1.0))
            sd.ellipse(sc([(xx + 1, y - 2), (xx + 3, y)]), fill=(230, 226, 220, 90))
    out.alpha_composite(clip_to(sc_, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    fan(d, 140, hy + 10, 160, 230, 38, (210, 230, 240, 130), (150, 170, 180, 220), 9)   # the near pectoral
    # the clear dome over the head
    dome = [(hx - 44, hy - 8), (hx - 40, hy - 36), (hx - 20, hy - 44), (hx - 2, hy - 30), (hx + 4, hy - 6)]
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc(spline(dome, 6)), fill=(190, 230, 255, 80), outline=(220, 245, 255, 230))
    im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    # inside: the brain behind, the two green barrel eyes looking up, the lens of each glowing
    d.ellipse(sc([(hx - 40, hy - 26), (hx - 28, hy - 14)]), fill=(220, 170, 160, 200), outline=(140, 90, 90, 255))
    for dx, col in ((-4, (40, 140, 80, 255)), (4, GREEN)):
        x0 = hx - 18 + dx
        d.rounded_rectangle(sc([(x0 - 3.4, hy - 34), (x0 + 3.4, hy - 12)]), radius=2 * S, fill=col, outline=OL)
        d.ellipse(sc([(x0 - 3.8, hy - 38), (x0 + 3.8, hy - 31)]), fill=GREENL, outline=OL)
    glowdots(im, [(hx - 22, hy - 35), (hx - 14, hy - 35)], (200, 255, 210, 255), 1.4, 2.0)
    d = ImageDraw.Draw(im)
    d.arc(sc([(hx - 40, hy - 42), (hx - 12, hy - 18)]), 200, 260, fill=(255, 255, 255, 230), width=lw(1.4))
    # the nostrils in front, the false eyes
    d.ellipse(sc([(hx - 8, hy - 8), (hx - 2, hy - 3)]), fill=(20, 16, 14, 255), outline=OL)
    d.ellipse(sc([(hx - 7, hy - 7.4), (hx - 5, hy - 5.6)]), fill=(255, 255, 255, 200))
    d.line(sc([(hx + 2, hy + 2), (hx - 8, hy + 4)]), fill=OL, width=lw(1.3))
    return im


def barreleye_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 36 + t * 6.0) for t in range(25)]
    for s in (-1, 1): fan(d, cx + s * 14, 90, -90 + s * 90 - 40, -90 + s * 90 + 40, 32, (200, 220, 230, 120), (140, 160, 170, 210), 9)
    d.polygon(sc([(cx - 3, 176), (cx - 20, 200), (cx, 192), (cx + 20, 200), (cx + 3, 176)]), fill=(110, 90, 76, 220), outline=OL)
    tp, bt = nosed(spine, [20, 26, 26, 22, 15, 10, 7], 0.10)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, BE), 1.0)
    soft(out, body, [([(cx - 6, 36), (cx + 6, 180)], BED[:3] + (150,))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    g = new(); ImageDraw.Draw(g).ellipse(sc([(cx - 16, 34), (cx + 16, 76)]), fill=(190, 230, 255, 90), outline=(220, 245, 255, 230))
    im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        d.ellipse(sc([(cx + s * 6 - 5, 48), (cx + s * 6 + 5, 58)]), fill=GREENL, outline=OL)
        d.ellipse(sc([(cx + s * 6 - 2.4, 50.6), (cx + s * 6 + 2.4, 55.4)]), fill=(20, 60, 40, 255))
    d.ellipse(sc([(cx - 4, 64), (cx + 4, 72)]), fill=(200, 160, 150, 140))
    return im


# ---------------- the dragonfish
DF, DFD, DFL = (24, 22, 30, 255), (8, 8, 12, 255), (80, 76, 96, 255)
VIOLET = (170, 120, 255, 255)


def dragon_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(196 - t * 7.6, 118 + 5 * math.sin(t / 3.2)) for t in range(25)]
    top, bot, body = body_of(spine, [14, 16, 15, 13, 11, 8, 5], 0.06)
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    # dorsal and anal fins set far back, opposite each other, by the tail; a small forked tail
    for x0, x1, sgn, line in ((54, 34, -1, top), (56, 34, 1, bot)):
        pts = [(x0, at(line, x0)[1])] + [(x, at(line, x)[1] + sgn * 12) for x in range(x0 - 3, x1, -4)] + [(x1, at(line, x1)[1])]
        d.polygon(sc(pts), fill=(40, 36, 50, 240), outline=OL)
    tailfan(d, tx + 4, ty, 12, 16, (40, 36, 50, 240), DFL, 7)
    out = outlined(layer_poly(body, DF), 1.0)
    soft(out, body, [(box_of(top, 2), DFL[:3] + (90,))], 3)
    gloss = new(); ImageDraw.Draw(gloss).line(sc([(x, at(top, x)[1] + 3) for x in range(int(tx + 10), int(hx - 12), 4)]), fill=(150, 150, 180, 140), width=lw(1.2))
    out.alpha_composite(clip_to(gloss, body))
    im.alpha_composite(out)
    # the row of violet lights along the belly, and a fainter row above
    glowdots(im, [(x, at(bot, x)[1] - 2.6) for x in range(int(hx - 24), int(tx + 16), -6)], VIOLET, 1.1, 1.6)
    glowdots(im, [(x, (at(top, x)[1] + at(bot, x)[1]) / 2 + 2) for x in range(int(hx - 30), int(tx + 30), -10)], (120, 100, 220, 255), 0.8, 1.2)
    d = ImageDraw.Draw(im)
    # the open jaw and its glass fangs
    jaw = [(hx - 26, hy + 1), (hx + 2, hy - 1), (hx - 2, hy + 12), (hx - 24, hy + 8)]
    d.polygon(sc(jaw), fill=(60, 20, 30, 255), outline=OL)
    for k in range(6):
        x = hx - 22 + k * 4
        L = 7 if k in (1, 4) else 3.4
        d.polygon(sc([(x - 0.9, hy), (x, hy + L), (x + 0.9, hy)]), fill=(230, 236, 250, 255), outline=OL)
        d.polygon(sc([(x + 1, hy + 9), (x + 2, hy + 9 - L * 0.8), (x + 3, hy + 9)]), fill=(230, 236, 250, 255))
    # the red light under the eye, the eye, the long chin barbel with its lure
    glowdots(im, [(hx - 20, hy + 0.5)], (255, 50, 40, 255), 2.4, 3.0)
    d = ImageDraw.Draw(im)
    eye(d, hx - 18, hy - 6, 3.2, iris=(30, 30, 40, 255))
    bar = spline([(hx - 18, hy + 10), (hx - 22, hy + 30), (hx - 10, hy + 50), (hx - 24, hy + 66)], 8)
    d.line(sc(bar), fill=OL, width=lw(1.8)); d.line(sc(bar), fill=(90, 86, 110, 255), width=lw(0.8))
    glowdots(im, [bar[-1]], (170, 230, 255, 255), 2.6, 4.0)
    return im


def dragon_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx + 4 * math.sin(t / 3.2), 20 + t * 8.0) for t in range(25)]
    tp, bt = nosed(spine, [9, 11, 10, 9, 7, 5, 3], 0.06)
    body = poly(tp, bt)
    ex, ey = spine[-1]
    d.polygon(sc([(ex - 2, ey - 4), (ex - 12, ey + 14), (ex, ey + 8), (ex + 12, ey + 14), (ex + 2, ey - 4)]), fill=(40, 36, 50, 240), outline=OL)
    out = outlined(layer_poly(body, DF), 1.0)
    gloss = new(); ImageDraw.Draw(gloss).line(sc([(p[0] - 2, p[1]) for p in spine[1:]]), fill=(150, 150, 180, 120), width=lw(1.2))
    out.alpha_composite(clip_to(gloss, body))
    im.alpha_composite(out)
    for s in (-1, 1): glowdots(im, [(spine[k][0] + s * 6, spine[k][1]) for k in range(3, 22, 2)], VIOLET, 0.9, 1.4)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        eye(d, cx + s * 5, 30, 2.2, iris=(30, 30, 40, 255))
    glowdots(im, [(cx - 6, 34), (cx + 6, 34)], (255, 50, 40, 255), 1.4, 2.0)
    d = ImageDraw.Draw(im)
    bar = spline([(cx, 22), (cx + 6, 12), (cx - 2, 6)], 6)
    d.line(sc(bar), fill=OL, width=lw(1.6))
    glowdots(im, [bar[-1]], (170, 230, 255, 255), 2.2, 3.0)
    return im


save_all('Fish_Pit_CinderIguana', iguana_side(random.Random(5911)), iguana_top(random.Random(5911)))
save_all('Fish_Pit_SeaElephant', seal_side(random.Random(5912)), seal_top(random.Random(5912)))
save_all('Fish_Pit_Barreleye', barreleye_side(random.Random(5913)), barreleye_top(random.Random(5913)))
save_all('Fish_Pit_Dragonfish', dragon_side(random.Random(5914)), dragon_top(random.Random(5914)))
