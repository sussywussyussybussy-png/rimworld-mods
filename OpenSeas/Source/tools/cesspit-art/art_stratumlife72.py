# The stratum's new life, LXXII (PitStratumLifeLXXII.cs): four night creatures for the seventh layer's natural places.
# The mirrorbelly of the mirror floor (a small brown-and-silver spookfish, its head a clear dome with two green tube
# eyes inside looking straight up, and along its belly a flat sole of silver mirror lit softly from inside), the rainbow
# runner of the prism caves (a slim fast jack, dark blue back, two bright blue stripes with a yellow one between, a
# deeply forked yellow tail), the belemnite of the fossil bed (a squid of the old seas: ten hooked arms, two little fins,
# and its body running back into a long heavy stone guard like a bullet) and the brittle star of the fallen stars (a
# black disc patterned grey like a star chart, five long thin banded arms raised like snakes, their tips glowing green).
#   python art_stratumlife72.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def glow(im, pts_cols, blur, clip=None):
    g = new(); gd = ImageDraw.Draw(g)
    for box, col in pts_cols: gd.ellipse(sc(box), fill=col)
    g = g.filter(ImageFilter.GaussianBlur(blur * S))
    im.alpha_composite(clip_to(g, clip) if clip else g)


def box_of(pts, pad=0):
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return [(min(xs) - pad, min(ys) - pad), (max(xs) + pad, max(ys) + pad)]


def stripes(out, body, lines, col, w):
    st = new(); sd = ImageDraw.Draw(st)
    for pts in lines: sd.line(sc(spline(pts, 8)), fill=col, width=lw(w))
    out.alpha_composite(clip_to(st, body))


# ---------------- the mirrorbelly
MB, MBD, MBL = (120, 84, 60, 255), (70, 46, 30, 255), (176, 140, 110, 255)
SIL, SILD, SILL = (200, 210, 222, 255), (130, 140, 156, 255), (250, 252, 255, 255)
TUBE, TUBEL = (90, 200, 140, 255), (190, 255, 210, 255)


def belly_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(170 - t * 5.0, 112 + t * 0.2) for t in range(23)]
    top, bot, body = body_of(spine, [40, 46, 42, 34, 24, 14, 9], 0.24)
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    fan(d, 92, at(top, 92)[1] + 2, 210, 260, 18, (150, 120, 96, 230), MBD, 7)
    tailfan(d, tx + 4, ty, 18, 26, (150, 120, 96, 230), MBD, 9)
    # the mirror sole along the belly, lit from inside, under the body's edge
    sole = [(x, at(bot, x)[1] - 3) for x in range(80, 160, 4)]
    soleb = [(x, y + 9 - abs(x - 120) * 0.04) for x, y in sole]
    glow(im, [([(80, 112), (164, 150)], (220, 240, 255, 130))], 7)
    d = ImageDraw.Draw(im)
    out = outlined(layer_poly(body, MB), 1.0)
    soft(out, body, [(box_of(top, 3), MBD[:3] + (140,)), (box_of(bot, 2), SIL[:3] + (180,))], 5)
    sc_ = new(); sd = ImageDraw.Draw(sc_)
    for x in range(60, 150, 8):
        for y in range(96, 130, 7): sd.arc(sc([(x - 4, y - 4), (x + 4, y + 4)]), 270, 90, fill=MBD[:3] + (120,), width=lw(0.7))
    out.alpha_composite(clip_to(sc_, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.polygon(sc(sole + soleb[::-1]), fill=SIL, outline=OL)
    for k in range(0, len(sole) - 1, 2): d.line(sc([sole[k], soleb[k]]), fill=SILD, width=lw(0.8))
    d.line(sc([(px, py + 2) for px, py in sole]), fill=SILL, width=lw(1.4))
    fan(d, hx - 40, hy + 8, 120, 175, 16, (190, 160, 130, 210), MBD, 7)
    # the clear dome of a head, and inside it the two tube eyes looking straight up
    dome = [(hx - 40, hy - 6), (hx - 36, hy - 30), (hx - 18, hy - 38), (hx - 2, hy - 26), (hx + 2, hy - 6)]
    g = new(); ImageDraw.Draw(g).polygon(sc(spline(dome, 6)), fill=(210, 240, 255, 90), outline=(230, 250, 255, 220))
    im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    for dx, col in ((-5, (60, 150, 100, 255)), (3, TUBE)):   # the far tube, then the near
        x0 = hx - 22 + dx
        d.rectangle(sc([(x0 - 2.6, hy - 28), (x0 + 2.6, hy - 12)]), fill=col, outline=OL)
        d.ellipse(sc([(x0 - 3.2, hy - 32), (x0 + 3.2, hy - 25)]), fill=TUBEL, outline=OL)
        d.ellipse(sc([(x0 - 1.6, hy - 30.2), (x0 + 1.6, hy - 26.8)]), fill=(20, 40, 30, 255))
        d.ellipse(sc([(x0 - 3.6, hy - 13), (x0 + 3.6, hy - 7)]), fill=(30, 60, 40, 255), outline=OL)   # the eyeball the tube sits on
    d.arc(sc([(hx - 36, hy - 36), (hx - 10, hy - 14)]), 200, 260, fill=(255, 255, 255, 220), width=lw(1.4))
    d.line(sc([(hx + 1, hy + 2), (hx - 8, hy + 4)]), fill=OL, width=lw(1.4))   # the small mouth
    return im


def belly_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 42 + t * 6.2) for t in range(23)]
    for s in (-1, 1): d.polygon(sc([(cx + s * 14, 78), (cx + s * 32, 96), (cx + s * 14, 94)]), fill=(190, 160, 130, 220), outline=OL)
    d.polygon(sc([(cx, 176), (cx - 18, 204), (cx, 194), (cx + 18, 204)]), fill=(150, 120, 96, 230), outline=OL)
    tp, bt = nosed(spine, [24, 30, 28, 22, 16, 10, 7], 0.22)
    body = poly(tp, bt)
    glow(im, [([(cx - 30, 70), (cx + 30, 160)], (220, 240, 255, 110))], 7)
    out = outlined(layer_poly(body, MB), 1.0)
    soft(out, body, [([(cx - 6, 40), (cx + 6, 180)], MBD[:3] + (150,)), ([(cx - 20, 90), (cx - 8, 170)], SIL[:3] + (160,)), ([(cx + 8, 90), (cx + 20, 170)], SIL[:3] + (160,))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    g = new(); ImageDraw.Draw(g).ellipse(sc([(cx - 13, 40), (cx + 13, 72)]), fill=(210, 240, 255, 100), outline=(230, 250, 255, 220))
    im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):   # the tube eyes, seen end-on from above: two green rings with dark pupils
        d.ellipse(sc([(cx + s * 5 - 4.5, 50), (cx + s * 5 + 4.5, 59)]), fill=TUBEL, outline=OL)
        d.ellipse(sc([(cx + s * 5 - 2.2, 52.3), (cx + s * 5 + 2.2, 56.7)]), fill=(20, 40, 30, 255))
    return im


# ---------------- the rainbow runner
RB, RBD = (34, 60, 120, 255), (18, 30, 70, 255)
RBL, RY, RW = (70, 170, 240, 255), (246, 210, 60, 255), (226, 236, 240, 255)


def runner_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(196 - t * 7.4, 114 + 2 * math.sin(t / 5.0)) for t in range(23)]
    top, bot, body = body_of(spine, [22, 30, 30, 28, 22, 14, 8], 0.16)
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    # the two dorsals (the first low and spiny, the second long and low), the anal fin, the deep fork of the tail
    fan(d, 150, at(top, 150)[1] + 2, 210, 250, 16, RBD, RBL, 6)
    d.polygon(sc([(130, at(top, 130)[1] + 1), (126, at(top, 126)[1] - 12)] + [(x, at(top, x)[1] - 6) for x in range(118, 56, -8)] + [(52, at(top, 52)[1] + 1)]), fill=RBD, outline=OL)
    d.polygon(sc([(110, at(bot, 110)[1] - 1), (104, at(bot, 104)[1] + 10)] + [(x, at(bot, x)[1] + 5) for x in range(96, 56, -8)] + [(52, at(bot, 52)[1] - 1)]), fill=(200, 210, 210, 255), outline=OL)
    d.polygon(sc([(tx + 6, ty - 4), (tx - 22, ty - 30), (tx - 14, ty - 28), (tx - 6, ty), (tx - 14, ty + 28), (tx - 22, ty + 30), (tx + 6, ty + 4)]), fill=RY, outline=OL)
    for k in range(5):
        d.line(sc([(tx + 4, ty), (tx - 20, ty - 26 + k * 2)]), fill=(200, 160, 30, 255), width=lw(0.7))
        d.line(sc([(tx + 4, ty), (tx - 20, ty + 26 - k * 2)]), fill=(200, 160, 30, 255), width=lw(0.7))
    out = outlined(layer_poly(body, RW), 1.0)
    # the back dark blue, then a bright blue stripe, a yellow, a bright blue, the belly white
    soft(out, body, [(box_of(top, 6), RB[:3] + (255,))], 3)
    mid = [(x, (at(top, x)[1] * 0.62 + at(bot, x)[1] * 0.38)) for x in range(int(tx + 2), int(hx - 18), 6)]
    stripes(out, body, [[(x, y - 4) for x, y in mid]], RBL, 2.6)
    stripes(out, body, [[(x, y) for x, y in mid]], RY, 2.8)
    stripes(out, body, [[(x, y + 4) for x, y in mid]], RBL, 2.6)
    # the rainbow the crystals put along its side
    rb = new(); rd = ImageDraw.Draw(rb)
    for k, col in enumerate(((255, 90, 90, 70), (255, 200, 80, 70), (120, 255, 140, 70), (100, 170, 255, 70), (200, 120, 255, 70))):
        rd.line(sc([(x, y + 7 + k * 1.6) for x, y in mid]), fill=col, width=lw(1.6))
    out.alpha_composite(clip_to(rb, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    fan(d, hx - 34, hy + 6, 130, 175, 16, (200, 220, 240, 200), RBD, 7)
    d.arc(sc([(hx - 30, hy - 14), (hx - 8, hy + 14)]), 300, 60, fill=RBD, width=lw(1.2))
    d.line(sc([(hx + 1, hy + 2), (hx - 10, hy + 3)]), fill=OL, width=lw(1.4))
    eye(d, hx - 15, hy - 3, 4.0, iris=(30, 30, 40, 255))
    return im


def runner_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 30 + t * 7.0) for t in range(23)]
    for s in (-1, 1): d.polygon(sc([(cx + s * 9, 66), (cx + s * 24, 86), (cx + s * 10, 84)]), fill=(200, 220, 240, 200), outline=OL)
    d.polygon(sc([(cx - 3, 184), (cx - 26, 218), (cx - 6, 206), (cx, 196), (cx + 6, 206), (cx + 26, 218), (cx + 3, 184)]), fill=RY, outline=OL)
    tp, bt = nosed(spine, [14, 20, 20, 18, 13, 8, 6], 0.18)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, RB), 1.0)
    stripes(out, body, [[(cx + s * 7, 40), (cx + s * 8, 110), (cx + s * 4, 180)] for s in (-1, 1)], RBL, 2.0)
    stripes(out, body, [[(cx + s * 9, 46), (cx + s * 10, 110), (cx + s * 5, 176)] for s in (-1, 1)], RY, 1.6)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc([(cx, 70), (cx, 176)]), fill=RBD, width=lw(2.0))
    for s in (-1, 1): eye(d, cx + s * 6, 46, 2.4, iris=(30, 30, 40, 255))
    return im


# ---------------- the belemnite
BL_, BLD_, BLL_ = (200, 120, 90, 255), (130, 64, 50, 255), (240, 180, 150, 255)
GU, GUD, GUL = (150, 140, 120, 255), (96, 88, 74, 255), (196, 188, 166, 255)


def hooked_arm(d, x, y, ang, L, w, col, dark):
    pts = []
    for k in range(7):
        t = k / 6.0
        a = ang + math.sin(t * 3.0) * 0.25
        pts.append((x + math.cos(a) * L * t, y + math.sin(a) * L * t))
    sp = spline(pts, 4)
    d.line(sc(sp), fill=OL, width=lw(w + 1.6), joint='curve'); d.line(sc(sp), fill=col, width=lw(w), joint='curve')
    for i in range(2, len(sp) - 1, 3):   # the little hooks along it
        px, py = sp[i]
        d.line(sc([(px, py + w * 0.4), (px + 1.2, py + w * 0.4 + 2), (px + 2.2, py + w * 0.4 + 1.4)]), fill=dark, width=lw(0.7))


def belemnite_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    # the arms in front, the far ones darker
    for k in range(5):
        hooked_arm(d, 150, 110 + k * 2, math.radians(-14 + k * 8), 44 - abs(k - 2) * 4, 3.4, BLD_ if k % 2 else BL_, (240, 230, 210, 255))
    spine = [(152 - t * 4.2, 112) for t in range(23)]
    top, bot, body = body_of(spine, [30, 34, 32, 28, 22, 16, 12], 0.1)
    tx, ty = spine[-1]
    # the two rounded fins near the back of the soft body
    for s in (-1, 1): d.ellipse(sc([(70, ty + s * 14 - 10), (100, ty + s * 14 + 10)]), fill=BL_, outline=OL)
    out = outlined(layer_poly(body, BL_), 1.0)
    soft(out, body, [(box_of(top, 3), BLD_[:3] + (140,)), (box_of(bot, 2), BLL_[:3] + (160,))], 5)
    dots = new(); dd = ImageDraw.Draw(dots)
    for _ in range(60):
        x, y = rnd.uniform(70, 150), rnd.uniform(96, 128)
        r = rnd.uniform(0.8, 1.8)
        dd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(150, 50, 40, 200))
    out.alpha_composite(clip_to(dots, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the stone guard running back out of the body like a bullet, grey and ringed with growth lines
    g = [(tx + 8, ty - 9), (30, ty - 5), (14, ty), (30, ty + 5), (tx + 8, ty + 9)]
    d.polygon(sc(spline(g, 6)), fill=GU, outline=OL)
    for x in range(int(tx), 30, -7): d.line(sc([(x, ty - 8 + (tx - x) * 0.07), (x, ty + 8 - (tx - x) * 0.07)]), fill=GUD, width=lw(0.8))
    d.line(sc([(tx + 4, ty - 5), (30, ty - 2.5)]), fill=GUL, width=lw(1.4))
    # the head: a big eye, and the mantle edge
    d.arc(sc([(132, 94), (160, 130)]), 300, 60, fill=BLD_, width=lw(1.4))
    eye(d, 142, 106, 6.0, iris=(40, 30, 20, 255))
    return im


def belemnite_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for k in range(5):
        a = math.radians(-90 + (k - 2) * 12)
        hooked_arm(d, cx + (k - 2) * 3, 66, a, 40 - abs(k - 2) * 3, 3.2, BL_ if k % 2 else BLD_, (240, 230, 210, 255))
    for s in (-1, 1): d.ellipse(sc([(cx + s * 16 - 10, 120), (cx + s * 16 + 10, 150)]), fill=BL_, outline=OL)
    spine = [(cx, 60 + t * 4.4) for t in range(22)]
    tp, bt = nosed(spine, [26, 30, 28, 24, 20, 16, 13], 0.08)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, BL_), 1.0)
    soft(out, body, [([(cx - 6, 60), (cx + 6, 160)], BLD_[:3] + (150,))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    g = [(cx - 7, 152), (cx - 4, 196), (cx, 212), (cx + 4, 196), (cx + 7, 152)]
    d.polygon(sc(spline(g, 6)), fill=GU, outline=OL)
    for y in range(158, 200, 7): d.line(sc([(cx - 5, y), (cx + 5, y)]), fill=GUD, width=lw(0.8))
    for s in (-1, 1): eye(d, cx + s * 12, 70, 4.0, iris=(40, 30, 20, 255))
    return im


# ---------------- the brittle star
BS, BSD, BSL = (40, 38, 46, 255), (16, 14, 20, 255), (130, 130, 146, 255)
TIP = (120, 255, 150, 255)


def snake_arm(d, pts, w, rnd):
    sp = spline(pts, 6)
    n = len(sp)
    for i in range(n - 1):   # tapering, banded
        t = i / (n - 1)
        ww = w * (1 - 0.75 * t)
        d.line(sc([sp[i], sp[i + 1]]), fill=OL, width=lw(ww + 1.6))
    for i in range(n - 1):
        t = i / (n - 1)
        ww = w * (1 - 0.75 * t)
        d.line(sc([sp[i], sp[i + 1]]), fill=BSL if (i // 3) % 2 else BS, width=lw(ww))
    return sp[-1]


def tip_glow(im, pts):
    glow(im, [([(x - 6, y - 6), (x + 6, y + 6)], (120, 255, 150, 150)) for x, y in pts], 3)
    d = ImageDraw.Draw(im)
    for x, y in pts: d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 2)]), fill=TIP, outline=OL)


def brittle_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 160
    tips = []
    # five arms: two along the floor and three raised, pointing up at the stars
    arms = [[(cx, cy), (cx - 34, cy + 10), (cx - 64, cy + 4), (cx - 86, cy + 14)],
            [(cx, cy), (cx + 34, cy + 10), (cx + 66, cy + 2), (cx + 90, cy + 12)],
            [(cx, cy), (cx - 22, cy - 30), (cx - 30, cy - 66), (cx - 50, cy - 92)],
            [(cx, cy), (cx + 4, cy - 40), (cx - 6, cy - 80), (cx + 8, cy - 116)],
            [(cx, cy), (cx + 26, cy - 28), (cx + 44, cy - 62), (cx + 70, cy - 80)]]
    for a in arms: tips.append(snake_arm(d, a, 6.4, rnd))
    d.ellipse(sc([(cx - 20, cy - 12), (cx + 20, cy + 12)]), fill=BS, outline=OL)
    for k in range(5):
        a = math.radians(k * 72 - 90)
        d.line(sc([(cx, cy), (cx + math.cos(a) * 14, cy + math.sin(a) * 8)]), fill=BSL, width=lw(1.0))
    d.ellipse(sc([(cx - 4, cy - 3), (cx + 4, cy + 3)]), fill=BSL)
    tip_glow(im, tips)
    return im


def brittle_top(rnd):
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    tips = []
    for k in range(5):
        a = math.radians(k * 72 - 90)
        pts = [(cx, cy)]
        for j in range(1, 6):
            r = j * 17
            b = a + math.sin(j * 1.3 + k) * 0.35
            pts.append((cx + math.cos(b) * r, cy + math.sin(b) * r))
        tips.append(snake_arm(d, pts, 7.0, rnd))
    d.ellipse(sc([(cx - 20, cy - 20), (cx + 20, cy + 20)]), fill=BS, outline=OL)
    for k in range(5):   # the grey star-chart pattern on the disc
        a = math.radians(k * 72 - 90)
        d.line(sc([(cx, cy), (cx + math.cos(a) * 16, cy + math.sin(a) * 16)]), fill=BSL, width=lw(1.2))
        a2 = a + math.radians(36)
        d.ellipse(sc([(cx + math.cos(a2) * 11 - 1.4, cy + math.sin(a2) * 11 - 1.4), (cx + math.cos(a2) * 11 + 1.4, cy + math.sin(a2) * 11 + 1.4)]), fill=BSL)
    d.ellipse(sc([(cx - 4, cy - 4), (cx + 4, cy + 4)]), fill=BSL)
    tip_glow(im, tips)
    return im


save_all('Fish_Pit_Mirrorbelly', belly_side(random.Random(7201)), belly_top(random.Random(7201)))
save_all('Fish_Pit_RainbowRunner', runner_side(random.Random(7202)), runner_top(random.Random(7202)))
save_all('Fish_Pit_Belemnite', belemnite_side(random.Random(7203)), belemnite_top(random.Random(7203)))
save_all('Fish_Pit_Brittlestar', brittle_side(random.Random(7204)), brittle_top(random.Random(7204)))
