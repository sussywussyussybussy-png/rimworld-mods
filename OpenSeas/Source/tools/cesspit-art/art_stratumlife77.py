# The stratum's new life, LXXVII (14 Dec): the starchart cuttle, the swaddle ray, the letter pilot and the toffee urchin
# (PitStratumLifeLXXVII.cs).
#   StarchartCuttle  a cuttlefish dark as slate, its fin skirt rippling, white stars and faint constellation lines across
#                    its mantle, the W-pupil eye, a bunch of arms forward
#   SwaddleRay       from above facing east: a little soft ray, pale blue, a satin rim, white star spots like a print
#                    (north is the same turned)
#   LetterPilot      a pilot fish banded black and silver, forked tail, an envelope with a red seal in its mouth
#   ToffeeUrchin     a round urchin glossy red as a toffee apple, short blunt spines, one long one like the stick
#   python art_stratumlife77.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def box_of(pts, pad=0):
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return [(min(xs) - pad, min(ys) - pad), (max(xs) + pad, max(ys) + pad)]


def stars(out, body, rnd, box, n, lines=True):
    g = new(); gd = ImageDraw.Draw(g)
    pts = []
    for _ in range(n):
        x, y = rnd.uniform(box[0][0], box[1][0]), rnd.uniform(box[0][1], box[1][1])
        pts.append((x, y))
    if lines:
        for k in range(0, len(pts) - 1, 3):
            gd.line(sc([pts[k], pts[k + 1]]), fill=(150, 180, 240, 110), width=lw(0.5))
            if k + 2 < len(pts): gd.line(sc([pts[k + 1], pts[k + 2]]), fill=(150, 180, 240, 110), width=lw(0.5))
    for x, y in pts:
        r = rnd.choice([0.8, 1.0, 1.4, 2.0])
        gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(240, 246, 255, 255))
        if r > 1.3:
            gd.line(sc([(x - r * 2, y), (x + r * 2, y)]), fill=(240, 246, 255, 200), width=lw(0.4))
            gd.line(sc([(x, y - r * 2), (x, y + r * 2)]), fill=(240, 246, 255, 200), width=lw(0.4))
    out.alpha_composite(clip_to(g, body))


# ---------------- the starchart cuttle
CT, CTD, CTL = (34, 38, 56, 255), (16, 18, 30, 255), (70, 80, 110, 255)


def cuttle_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(160 - t * 5.6, 112) for t in range(21)]
    top, bot, body = body_of(spine, [34, 46, 50, 50, 48, 44, 38, 28, 14], 0.3)
    # the arms forward, a bunch, and the two tentacles longer
    hx, hy = spine[0]
    for k in range(6):
        y0 = hy - 10 + k * 4
        pts = spline([(hx - 4, y0), (hx + 18, y0 + (k - 2.5) * 1.6), (hx + 34 + (k % 2) * 4, y0 + (k - 2.5) * 3)], 8)
        d.line(sc(pts), fill=OL, width=lw(4.6)); d.line(sc(pts), fill=CTL if k % 2 else CT, width=lw(3.0))
    for s in (-1, 1):
        pts = spline([(hx, hy + s * 2), (hx + 26, hy + s * 6), (hx + 50, hy + s * 12)], 8)
        d.line(sc(pts), fill=OL, width=lw(2.6)); d.line(sc(pts), fill=CTL, width=lw(1.4))
        d.ellipse(sc([(hx + 46, hy + s * 12 - 3), (hx + 54, hy + s * 12 + 3)]), fill=CTL, outline=OL)
    # the fin skirt along the top and bottom of the mantle, rippling
    for edge, sgn in ((top, -1), (bot, 1)):
        pts = []
        for x in range(152, 50, -3):
            px, py = at(edge, x)
            pts.append((px, py + sgn * (5 + 2.4 * math.sin(x * 0.35))))
        sk = new(); ImageDraw.Draw(sk).polygon(sc([at(edge, 154)] + pts + [at(edge, 48)]), fill=(80, 96, 140, 190), outline=OL)
        im.alpha_composite(sk)
    out = outlined(layer_poly(body, CT), 1.0)
    soft(out, body, [(box_of(top, 6), CTD[:3] + (180,)), ([(50, 118), (160, 140)], CTL[:3] + (120,))], 5)
    stars(out, body, rnd, [(56, 90), (150, 132)], 26)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the W-pupil eye, big, behind the arms
    ex, ey = hx - 10, hy - 6
    d.ellipse(sc([(ex - 7, ey - 6), (ex + 7, ey + 6)]), fill=(200, 210, 230, 255), outline=OL)
    d.line(sc([(ex - 5, ey - 1), (ex - 2.5, ey + 2), (ex, ey - 1), (ex + 2.5, ey + 2), (ex + 5, ey - 1)]), fill=OL, width=lw(1.6))
    return im


def cuttle_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 54 + t * 6.0) for t in range(21)]
    hy = spine[0][1]
    for k in range(6):
        x0 = cx - 10 + k * 4
        pts = spline([(x0, hy + 4), (x0 + (k - 2.5) * 1.6, hy - 16), (x0 + (k - 2.5) * 3, hy - 34)], 8)
        d.line(sc(pts), fill=OL, width=lw(4.6)); d.line(sc(pts), fill=CTL if k % 2 else CT, width=lw(3.0))
    tp, bt = nosed(spine, [24, 30, 32, 32, 30, 28, 24, 18, 10], 0.3)
    skirt = poly([(x - 8 if x < cx else x + 8, y) for x, y in tp], [(x - 8 if x < cx else x + 8, y) for x, y in bt])
    tp2, bt2 = nosed(spine, [30, 38, 40, 40, 38, 36, 32, 24, 14], 0.3)
    sk = new(); ImageDraw.Draw(sk).polygon(sc(poly(tp2, bt2)), fill=(80, 96, 140, 190), outline=OL)
    im.alpha_composite(sk)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, CT), 1.0)
    soft(out, body, [([(cx - 4, 60), (cx + 4, 170)], CTD[:3] + (180,))], 4)
    stars(out, body, rnd, [(cx - 26, 60), (cx + 26, 170)], 30)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        d.ellipse(sc([(cx + s * 22 - 5, hy + 2), (cx + s * 22 + 5, hy + 12)]), fill=(200, 210, 230, 255), outline=OL)
        d.line(sc([(cx + s * 22 - 3, hy + 6), (cx + s * 22, hy + 8), (cx + s * 22 + 3, hy + 6)]), fill=OL, width=lw(1.2))
    return im


# ---------------- the swaddle ray
SR, SRD, SRL = (164, 196, 234, 255), (110, 140, 190, 255), (244, 248, 255, 255)


def ray_top(rnd):
    """From above, facing east."""
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 106, 112
    # the tail, a thin ribbon trailing behind
    tl = spline([(cx - 30, cy), (cx - 60, cy + 6), (cx - 84, cy - 4), (cx - 98, cy + 4)], 10)
    d.line(sc(tl), fill=OL, width=lw(3.4)); d.line(sc(tl), fill=SRL, width=lw(2.0))
    # the disc: soft rounded wings, a little pointed snout
    # the disc: a soft diamond, the nose rounded, the wingtips rounded and swept back a little, the back edge curved in
    disc = spline([(cx + 40, cy), (cx + 30, cy - 22), (cx + 6, cy - 50), (cx - 8, cy - 64), (cx - 20, cy - 56), (cx - 32, cy - 26),
                   (cx - 38, cy), (cx - 32, cy + 26), (cx - 20, cy + 56), (cx - 8, cy + 64), (cx + 6, cy + 50), (cx + 30, cy + 22), (cx + 40, cy)], 6)
    rim = new(); ImageDraw.Draw(rim).polygon(sc(disc), fill=SRL)
    out = outlined(rim, 1.0)
    inner = [(cx + (x - cx) * 0.9, cy + (y - cy) * 0.9) for x, y in disc]
    g = new(); ImageDraw.Draw(g).polygon(sc(inner), fill=SR)
    out.alpha_composite(g)
    soft(out, disc, [([(cx - 30, cy - 10), (cx + 30, cy + 10)], SRD[:3] + (120,))], 8)
    # the white star print
    g = new(); gd = ImageDraw.Draw(g)
    for _ in range(26):
        x, y = cx + rnd.uniform(-38, 34), cy + rnd.uniform(-46, 46)
        r = rnd.uniform(1.4, 2.6)
        pts = [(x + math.cos(a) * (r if k % 2 == 0 else r * 0.45), y + math.sin(a) * (r if k % 2 == 0 else r * 0.45)) for k, a in enumerate([j * math.pi / 5 - math.pi / 2 for j in range(10)])]
        gd.polygon(sc(pts), fill=(255, 255, 255, 230))
    out.alpha_composite(clip_to(g, inner))
    # the satin rim's sheen
    rs = new(); ImageDraw.Draw(rs).line(sc(disc[len(disc) // 2:len(disc) * 3 // 4]), fill=(255, 255, 255, 200), width=lw(1.0))
    out.alpha_composite(rs)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        d.ellipse(sc([(cx + 22 - 3, cy + s * 9 - 3), (cx + 22 + 3, cy + s * 9 + 3)]), fill=(30, 40, 70, 255), outline=OL)
        d.ellipse(sc([(cx + 21, cy + s * 9 - 2), (cx + 22.4, cy + s * 9 - 0.6)]), fill=(255, 255, 255, 255))
    return im


# ---------------- the letter pilot
PL, PLD, PLL = (190, 196, 206, 255), (20, 22, 28, 255), (236, 240, 246, 255)
ENV, SEAL = (244, 236, 214, 255), (190, 30, 30, 255)


def pilot_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(178 - t * 7.4, 112 + 2 * math.sin(t / 5.0)) for t in range(21)]
    top, bot, body = body_of(spine, [20, 30, 34, 34, 30, 24, 16, 10, 6], 0.18)
    tx, ty = spine[-1]
    d.polygon(sc([(tx + 4, ty - 4), (tx - 16, ty - 26), (tx - 22, ty - 24), (tx - 10, ty), (tx - 22, ty + 24), (tx - 16, ty + 26), (tx + 4, ty + 4)]), fill=PLD, outline=OL)
    for x0, x1, h in ((122, 88, 10), (70, 52, 8)):
        d.polygon(sc([at(top, x0), ((x0 + x1) / 2, at(top, (x0 + x1) / 2)[1] - h), at(top, x1)]), fill=PLD, outline=OL)
    d.polygon(sc([at(bot, 76), (64, at(bot, 64)[1] + 8), at(bot, 54)]), fill=PLD, outline=OL)
    out = outlined(layer_poly(body, PL), 1.0)
    soft(out, body, [(box_of(top, 4), (110, 120, 136, 160)), ([(40, 114), (180, 130)], PLL[:3] + (180,))], 4)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(6):   # the mail-van bands
        x = 160 - k * 20
        gd.polygon(sc([(x, 60), (x + 8, 60), (x + 4, 170), (x - 4, 170)]), fill=PLD[:3] + (235,))
    out.alpha_composite(clip_to(g, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = spine[0]
    eye(d, hx - 12, hy - 4, 3.6, iris=(60, 70, 90, 255))
    fin_ = new(); ImageDraw.Draw(fin_).polygon(sc([(140, 116), (122, 122), (126, 130), (140, 120)]), fill=(150, 160, 176, 180), outline=OL)
    im.alpha_composite(fin_)
    d = ImageDraw.Draw(im)
    # the letter in its mouth, held by one corner
    env = [(hx - 2, hy + 2), (hx + 30, hy - 4), (hx + 34, hy + 18), (hx + 2, hy + 24)]
    d.polygon(sc(env), fill=ENV, outline=OL)
    d.line(sc([(hx - 2, hy + 2), (hx + 17, hy + 14), (hx + 30, hy - 4)]), fill=(190, 176, 150, 255), width=lw(1.0))
    d.ellipse(sc([(hx + 13, hy + 10), (hx + 21, hy + 18)]), fill=SEAL, outline=OL)
    d.line(sc([(hx + 8, hy + 20), (hx + 26, hy + 16)]), fill=(80, 70, 90, 255), width=lw(0.6))
    return im


def pilot_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 40 + t * 7.4) for t in range(21)]
    tx, ty = spine[-1]
    d.polygon(sc([(tx - 3, ty - 6), (tx - 14, ty + 20), (tx, ty + 10), (tx + 14, ty + 20), (tx + 3, ty - 6)]), fill=PLD, outline=OL)
    for s in (-1, 1):
        d.polygon(sc([(cx + s * 8, 70), (cx + s * 22, 80), (cx + s * 20, 86), (cx + s * 8, 78)]), fill=(150, 160, 176, 255), outline=OL)
    tp, bt = nosed(spine, [8, 12, 14, 14, 12, 10, 7, 5, 3], 0.18)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, PL), 1.0)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(6):
        y = 54 + k * 20
        gd.rectangle(sc([(cx - 20, y), (cx + 20, y + 7)]), fill=PLD[:3] + (235,))
    out.alpha_composite(clip_to(g, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): eye(d, cx + s * 6, 48, 2.2, iris=(60, 70, 90, 255))
    d.polygon(sc([(cx - 14, 14), (cx + 14, 14), (cx + 12, 40), (cx - 12, 40)]), fill=ENV, outline=OL)
    d.line(sc([(cx - 14, 14), (cx, 26), (cx + 14, 14)]), fill=(190, 176, 150, 255), width=lw(1.0))
    d.ellipse(sc([(cx - 4, 22), (cx + 4, 30)]), fill=SEAL, outline=OL)
    return im


# ---------------- the toffee urchin
TU, TUD, TUL = (196, 30, 30, 255), (110, 10, 14, 255), (255, 170, 150, 255)


def urchin(rnd):
    im = new(); d = ImageDraw.Draw(im)
    cx, cy, r = 112, 118, 46
    # the stick: one long blunt spine, wooden-looking at the end
    d.line(sc([(cx + 10, cy - 30), (cx + 34, cy - 86)]), fill=OL, width=lw(6.4))
    d.line(sc([(cx + 10, cy - 30), (cx + 34, cy - 86)]), fill=(200, 160, 110, 255), width=lw(4.4))
    # short blunt spines round the edge
    for k in range(40):
        a = k * 2 * math.pi / 40 + rnd.uniform(-0.04, 0.04)
        x0, y0 = cx + math.cos(a) * (r - 2), cy + math.sin(a) * (r - 2)
        x1, y1 = cx + math.cos(a) * (r + 8), cy + math.sin(a) * (r + 8)
        d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=lw(3.4))
        d.line(sc([(x0, y0), (x1, y1)]), fill=TUD, width=lw(2.0))
        d.ellipse(sc([(x1 - 1.6, y1 - 1.6), (x1 + 1.6, y1 + 1.6)]), fill=TU, outline=OL)
    ball = blob(cx, cy, r, r, 40)
    out = outlined(layer_poly(ball, TU), 1.0)
    soft(out, ball, [([(cx - 10, cy + 10), (cx + 50, cy + 50)], TUD[:3] + (200,)), ([(cx - 36, cy - 36), (cx - 6, cy - 10)], TUL[:3] + (220,))], 8)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(10):   # the rows of tubercles, the urchin's ambulacra, under the toffee
        a = k * math.pi / 5
        for j in range(1, 6):
            rr = r * j / 6.0
            x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr
            gd.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=TUD[:3] + (160,))
    gd.ellipse(sc([(cx - 30, cy - 34), (cx - 14, cy - 20)]), fill=(255, 240, 230, 230))   # the glossy highlight
    gd.ellipse(sc([(cx - 10, cy - 30), (cx - 4, cy - 25)]), fill=(255, 240, 230, 200))
    out.alpha_composite(clip_to(g, ball))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):   # little tube feet peeping
        d.ellipse(sc([(cx + s * 30 - 2, cy + 40 - 2), (cx + s * 30 + 2, cy + 40 + 2)]), fill=(250, 200, 190, 255), outline=OL)
    return im


save_all('Fish_Pit_StarchartCuttle', outlined(cuttle_side(random.Random(7701)), 0.6), outlined(cuttle_top(random.Random(7702)), 0.6))
r_ = outlined(ray_top(random.Random(7703)), 0.6)
save_all('Fish_Pit_SwaddleRay', r_, r_.rotate(90))
save_all('Fish_Pit_LetterPilot', outlined(pilot_side(random.Random(7705)), 0.6), outlined(pilot_top(random.Random(7706)), 0.6))
u_ = outlined(urchin(random.Random(7707)), 0.6)
save_all('Fish_Pit_ToffeeUrchin', u_, u_)
