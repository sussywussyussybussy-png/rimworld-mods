# The stratum's new life, LXXIV (PitStratumLifeLXXIV.cs): four night creatures for the strata. The kitefin of the drowned
# sky (a stout chocolate-brown shark with thick lips and big green eyes, a faint glow on its belly, broad pectorals held
# out like a kite's wings and a thread trailing from its tail tied with little bows like a kite's tail), the velvet
# whalefish of the beating heart (red velvet whalefish: a soft blunt whale-shaped fish, red as a heart and velvet to
# the touch, a huge mouth, a tiny eye, its dorsal and anal fins far back facing each other), the armorhead of the drowned
# hall (a pelagic armorhead: a deep grey-bronze fish whose head is cased in rough bony plates like an old diving helmet,
# riveted, its eye looking out of a round faceplate, a tall spiny dorsal) and the glassfish of the glass garden (a
# little fish you can see through, spine and ribs and a silver gut, a glass bead in its mouth catching the light).
#   python art_stratumlife74.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def box_of(pts, pad=0):
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return [(min(xs) - pad, min(ys) - pad), (max(xs) + pad, max(ys) + pad)]


def bows(d, pts, col):
    """A kite's tail: a thread with little bows tied on it."""
    d.line(sc(spline(pts, 8)), fill=OL, width=lw(1.8))
    d.line(sc(spline(pts, 8)), fill=(220, 210, 190, 255), width=lw(0.8))
    line = spline(pts, 8)
    for k in range(4, len(line) - 1, 7):
        x, y = line[k]
        d.polygon(sc([(x, y), (x - 4, y - 3.4), (x - 4, y + 3.4)]), fill=col, outline=OL)
        d.polygon(sc([(x, y), (x + 4, y - 3.4), (x + 4, y + 3.4)]), fill=col, outline=OL)


# ---------------- the kitefin
KF, KFD, KFL = (96, 70, 56, 255), (50, 36, 30, 255), (150, 118, 96, 255)
GLOW = (130, 200, 230, 255)


def kitefin_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(186 - t * 6.4, 118 + 2 * math.sin(t / 5.0)) for t in range(22)]
    top, bot, body = body_of(spine, [26, 32, 30, 26, 20, 13, 7], 0.2)
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    # the kite's tail, trailing back from the tail fin
    bows(d, [(tx - 10, ty + 2), (tx - 24, ty + 18), (tx - 20, ty + 40), (tx - 34, ty + 62), (tx - 30, ty + 84)], (220, 70, 60, 255))
    # the tail: an upper lobe and a small lower one, notched at the tip
    d.polygon(sc([(tx + 8, ty - 5), (tx - 20, ty - 22), (tx - 26, ty - 18), (tx - 14, ty - 2), (tx - 16, ty + 8), (tx + 8, ty + 5)]), fill=KF, outline=OL)
    # the far pectoral, held out like a kite's wing
    d.polygon(sc([(150, 132), (124, 168), (112, 166), (132, 134)]), fill=KFD, outline=OL)
    # two small dorsals well back
    for x0, h in ((112, 14), (78, 11)):
        d.polygon(sc([(x0 + 10, at(top, x0 + 10)[1] + 2), (x0 - 2, at(top, x0)[1] - h), (x0 - 8, at(top, x0 - 8)[1] + 1)]), fill=KF, outline=OL)
    out = outlined(layer_poly(body, KF), 1.0)
    soft(out, body, [(box_of(top, 3), KFD[:3] + (180,)), ([(100, 120), (196, 142)], KFL[:3] + (120,))], 5)
    sp = new(); sd = ImageDraw.Draw(sp)
    for _ in range(40):   # the faint lights in its belly
        x = rnd.uniform(70, 176); y = at(bot, x)[1] - rnd.uniform(1, 7)
        sd.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=GLOW[:3] + (150,))
    out.alpha_composite(clip_to(sp.filter(ImageFilter.GaussianBlur(0.6 * S)), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the near pectoral, broad, out like a wing
    d.polygon(sc([(156, 134), (128, 176), (114, 174), (138, 136)]), fill=KF, outline=OL)
    d.line(sc([(150, 138), (124, 172)]), fill=KFD, width=lw(1.0))
    # thick fleshy lips, gill slits, the big green eye
    d.chord(sc([(hx - 18, hy - 2), (hx + 2, hy + 12)]), 0, 180, fill=(170, 110, 100, 255), outline=OL)
    d.line(sc([(hx - 18, hy + 4), (hx - 1, hy + 4)]), fill=OL, width=lw(1.2))
    for k in range(5): d.line(sc([(150 - k * 4, 112), (148 - k * 4, 128)]), fill=KFD, width=lw(1.2))
    eye(d, hx - 22, hy - 8, 6.0, iris=(70, 190, 110, 255))
    return im


def kitefin_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx + 2 * math.sin(t / 4.0), 30 + t * 6.6) for t in range(22)]
    tx, ty = spine[-1]
    bows(d, [(tx, ty + 6), (tx + 14, ty + 16), (tx + 6, ty + 30)], (220, 70, 60, 255))
    for s in (-1, 1):   # the pectorals out flat like a kite's wings
        d.polygon(sc([(cx + s * 12, 70), (cx + s * 56, 108), (cx + s * 50, 116), (cx + s * 12, 96)]), fill=KF, outline=OL)
        d.line(sc([(cx + s * 14, 76), (cx + s * 50, 110)]), fill=KFD, width=lw(1.0))
    d.polygon(sc([(cx - 3, ty - 4), (cx - 14, ty + 14), (cx, ty + 8), (cx + 8, ty + 12), (cx + 3, ty - 4)]), fill=KF, outline=OL)
    tp, bt = nosed(spine, [16, 22, 20, 16, 11, 7, 4], 0.22)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, KF), 1.0)
    soft(out, body, [([(cx - 6, 30), (cx + 6, 170)], KFD[:3] + (170,))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for y in (110, 140): d.polygon(sc([(cx - 3, y), (cx, y - 8), (cx + 3, y)]), fill=KFD, outline=OL)
    for s in (-1, 1): eye(d, cx + s * 13, 46, 3.6, iris=(70, 190, 110, 255))
    return im


# ---------------- the velvet whalefish
VW, VWD, VWL = (196, 40, 52, 255), (120, 16, 30, 255), (240, 110, 120, 255)


def velvet(out, body, rnd, n=500):
    sp = new(); sd = ImageDraw.Draw(sp)
    xs = [p[0] for p in body]; ys = [p[1] for p in body]
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        sd.point([(x * S + k, y * S) for k in range(2)], fill=rnd.choice([VWL, VWD, (210, 70, 80, 255)])[:3] + (140,))
    out.alpha_composite(clip_to(sp, body))


def whalefish_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(188 - t * 6.8, 118 + 2 * math.sin(t / 6.0)) for t in range(22)]
    top, bot, body = body_of(spine, [30, 36, 34, 30, 24, 16, 9], 0.12)
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    # the rounded tail, and the dorsal and anal fins far back, facing each other
    fan(d, tx + 4, ty, 150, 210, 26, VW, OL, 10)
    d.polygon(sc([(84, at(top, 84)[1] + 2), (66, at(top, 66)[1] - 18), (52, at(top, 52)[1] + 1)]), fill=VW, outline=OL)
    d.polygon(sc([(84, at(bot, 84)[1] - 2), (66, at(bot, 66)[1] + 18), (52, at(bot, 52)[1] - 1)]), fill=VW, outline=OL)
    out = outlined(layer_poly(body, VW), 1.0)
    soft(out, body, [(box_of(top, 4), VWD[:3] + (160,)), ([(110, 104), (190, 124)], VWL[:3] + (130,))], 6)
    velvet(out, body, rnd)
    # a heart-shaped blush on its flank, beating
    hp = new(); hd = ImageDraw.Draw(hp)
    cx, cy = 122, 124
    hd.ellipse(sc([(cx - 12, cy - 10), (cx, cy + 2)]), fill=(150, 10, 30, 150)); hd.ellipse(sc([(cx - 2, cy - 10), (cx + 10, cy + 2)]), fill=(150, 10, 30, 150))
    hd.polygon(sc([(cx - 12, cy - 3), (cx + 10, cy - 3), (cx - 1, cy + 12)]), fill=(150, 10, 30, 150))
    out.alpha_composite(clip_to(hp.filter(ImageFilter.GaussianBlur(2 * S)), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the huge mouth, back past the eye, and the lateral line of hollow pores
    d.polygon(sc([(hx + 1, hy - 2), (hx - 40, hy + 6), (hx - 36, hy + 12), (hx + 0, hy + 6)]), fill=(70, 10, 20, 255), outline=OL)
    for k in range(9):
        x = 160 - k * 10
        y = at(top, x)[1] + (at(bot, x)[1] - at(top, x)[1]) * 0.4
        d.ellipse(sc([(x - 1.8, y - 1.4), (x + 1.8, y + 1.4)]), fill=VWD, outline=(90, 10, 20, 255))
    eye(d, hx - 18, hy - 10, 2.0, iris=(20, 10, 10, 255))
    d.polygon(sc([(150, 132), (136, 146), (132, 140)]), fill=VW, outline=OL)
    return im


def whalefish_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx + 2 * math.sin(t / 4.0), 30 + t * 7.0) for t in range(22)]
    tx, ty = spine[-1]
    fan(d, tx, ty + 2, 60, 120, 22, VW, OL, 10)
    for s in (-1, 1): d.polygon(sc([(cx + s * 16, 72), (cx + s * 30, 86), (cx + s * 16, 84)]), fill=VW, outline=OL)
    tp, bt = nosed(spine, [20, 26, 24, 20, 15, 10, 5], 0.12)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, VW), 1.0)
    soft(out, body, [([(cx - 6, 30), (cx + 6, 180)], VWD[:3] + (150,))], 6)
    velvet(out, body, rnd, 400)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.arc(sc([(cx - 18, 26), (cx + 18, 44)]), 200, 340, fill=(70, 10, 20, 255), width=lw(2.4))   # the wide mouth
    for s in (-1, 1): eye(d, cx + s * 13, 48, 1.8, iris=(20, 10, 10, 255))
    return im


# ---------------- the armorhead
AH, AHD, AHL = (150, 150, 140, 255), (84, 84, 80, 255), (206, 204, 194, 255)
BRZ, BRZD = (176, 132, 70, 255), (110, 76, 36, 255)


def armorhead_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(178 - t * 5.8, 120) for t in range(22)]
    top, bot, body = body_of(spine, [36, 44, 42, 34, 24, 14, 8], 0.14)
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    d.polygon(sc([(tx + 8, ty - 5), (tx - 18, ty - 24), (tx - 10, ty), (tx - 18, ty + 24), (tx + 8, ty + 5)]), fill=AH, outline=OL)
    # the tall spiny dorsal, then the soft one; the anal fin
    sp = [(150, at(top, 150)[1] + 2)]
    for k, x in enumerate(range(146, 92, -6)):
        sp.append((x - 2, at(top, x)[1] - (26 - abs(k - 3) * 2.2)))
        sp.append((x - 4, at(top, x - 4)[1] - (16 - abs(k - 3) * 1.4)))
    sp.append((92, at(top, 92)[1] + 1))
    d.polygon(sc(sp), fill=BRZ, outline=OL)
    for k in range(1, len(sp) - 1, 2): d.line(sc([(sp[k][0] + 2, at(top, sp[k][0] + 2)[1]), sp[k]]), fill=BRZD, width=lw(1.0))
    d.polygon(sc([(90, at(top, 90)[1] + 1), (78, at(top, 78)[1] - 14), (62, at(top, 62)[1] + 1)]), fill=BRZ, outline=OL)
    d.polygon(sc([(100, at(bot, 100)[1] - 1), (86, at(bot, 86)[1] + 16), (66, at(bot, 66)[1] - 1)]), fill=BRZ, outline=OL)
    out = outlined(layer_poly(body, AH), 1.0)
    soft(out, body, [(box_of(top, 3), AHD[:3] + (150,)), ([(90, 120), (180, 150)], AHL[:3] + (130,))], 5)
    sc_ = new(); sd = ImageDraw.Draw(sc_)
    for y in range(80, 170, 6):   # rows of small rough scales
        for x in range(40, 150, 6):
            sd.arc(sc([(x - 3 + (y % 12) / 2, y - 3), (x + 3 + (y % 12) / 2, y + 3)]), 200, 340, fill=AHD[:3] + (120,), width=lw(0.8))
    out.alpha_composite(clip_to(sc_, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the helmet: bony plates over the whole head, riveted, with the eye in a round faceplate
    helm = [(150, at(top, 150)[1] - 1), (hx - 6, hy - 22), (hx + 2, hy - 2), (hx - 2, hy + 14), (152, at(bot, 152)[1] - 4)]
    d.polygon(sc(helm), fill=BRZ, outline=OL)
    hp = new(); hd = ImageDraw.Draw(hp)
    for k in range(40):
        x, y = rnd.uniform(146, hx), rnd.uniform(hy - 26, hy + 16)
        r = rnd.uniform(1.4, 2.6)
        hd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([BRZD, (210, 170, 100, 255)])[:3] + (150,))
    im.alpha_composite(clip_to(hp, helm))
    d = ImageDraw.Draw(im)
    d.polygon(sc(helm), outline=OL)
    d.line(sc([(152, at(top, 152)[1]), (154, at(bot, 154)[1] - 4)]), fill=BRZD, width=lw(2.4))   # the collar where the helmet sits
    for k in range(6):
        y = at(top, 153)[1] + 4 + k * ((at(bot, 153)[1] - at(top, 153)[1] - 8) / 5.0)
        d.ellipse(sc([(151, y - 1.4), (154, y + 1.4)]), fill=(230, 200, 130, 255), outline=OL)
    ex, ey = hx - 18, hy - 8
    d.ellipse(sc([(ex - 9, ey - 9), (ex + 9, ey + 9)]), fill=BRZD, outline=OL, width=lw(1.2))
    for a in range(0, 360, 45):
        rx, ry = ex + math.cos(math.radians(a)) * 7.4, ey + math.sin(math.radians(a)) * 7.4
        d.ellipse(sc([(rx - 0.9, ry - 0.9), (rx + 0.9, ry + 0.9)]), fill=(230, 200, 130, 255))
    eye(d, ex, ey, 5.4, iris=(200, 170, 60, 255))
    d.line(sc([(hx - 2, hy + 4), (hx - 12, hy + 6)]), fill=OL, width=lw(1.4))   # the little mouth under the helmet
    d.polygon(sc([(142, 138), (124, 150), (122, 144)]), fill=BRZ, outline=OL)
    return im


def armorhead_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 34 + t * 6.4) for t in range(22)]
    tx, ty = spine[-1]
    d.polygon(sc([(cx - 3, ty - 4), (cx - 18, ty + 18), (cx, ty + 8), (cx + 18, ty + 18), (cx + 3, ty - 4)]), fill=AH, outline=OL)
    for s in (-1, 1): d.polygon(sc([(cx + s * 9, 76), (cx + s * 26, 92), (cx + s * 9, 90)]), fill=BRZ, outline=OL)
    tp, bt = nosed(spine, [9, 12, 12, 10, 8, 6, 3], 0.18)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, AH), 1.0)
    soft(out, body, [([(cx - 4, 34), (cx + 4, 170)], AHD[:3] + (150,))], 4)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 2, 70), (cx + 2, 70), (cx + 2, 140), (cx - 2, 140)]), fill=BRZ, outline=OL)   # the dorsal seen edge-on
    d.polygon(sc([(cx - 11, 66), (cx - 9, 40), (cx, 30), (cx + 9, 40), (cx + 11, 66)]), fill=BRZ, outline=OL)   # the helmet
    for y in (46, 56, 64):
        for s in (-1, 1): d.ellipse(sc([(cx + s * 8 - 1, y - 1), (cx + s * 8 + 1, y + 1)]), fill=(230, 200, 130, 255))
    for s in (-1, 1):
        d.ellipse(sc([(cx + s * 9 - 4, 46), (cx + s * 9 + 4, 54)]), fill=BRZD, outline=OL)
        eye(d, cx + s * 9, 50, 2.6, iris=(200, 170, 60, 255))
    return im


# ---------------- the glassfish
GF = (200, 230, 240, 90)
GFE = (150, 200, 220, 255)


def glass_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(180 - t * 6.0, 118 + 1.5 * math.sin(t / 5.0)) for t in range(22)]
    top, bot, body = body_of(spine, [26, 34, 32, 26, 18, 10, 6], 0.18)
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    fin = (170, 210, 236, 110)
    d.polygon(sc([(tx + 6, ty - 4), (tx - 20, ty - 26), (tx - 12, ty), (tx - 20, ty + 26), (tx + 6, ty + 4)]), fill=fin, outline=OL)
    d.polygon(sc([(140, at(top, 140)[1] + 2), (124, at(top, 124)[1] - 22), (100, at(top, 100)[1] - 20), (74, at(top, 74)[1] + 1)]), fill=fin, outline=OL)
    d.polygon(sc([(130, at(bot, 130)[1] - 2), (110, at(bot, 110)[1] + 18), (80, at(bot, 80)[1] - 1)]), fill=fin, outline=OL)
    # see-through: the body only a faint tint, its edges lit, and the skeleton inside
    g = new(); ImageDraw.Draw(g).polygon(sc(body), fill=GF)
    im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    for line in (top, bot):
        for k in range(len(line) - 1): d.line(sc([line[k], line[k + 1]]), fill=OL, width=lw(1.6))
    for line in (top,):
        d.line(sc(line[2:-2]), fill=(240, 250, 255, 200), width=lw(1.2))
    # the spine and ribs
    sx = [p[0] for p in spine]
    d.line(sc(spine[2:]), fill=(240, 236, 220, 255), width=lw(1.6))
    for k in range(3, len(spine) - 2):
        x, y = spine[k]
        h1 = (y - at(top, x)[1]) * 0.75; h2 = (at(bot, x)[1] - y) * 0.75
        d.line(sc([(x, y), (x - 3, y - h1)]), fill=(236, 230, 214, 230), width=lw(0.8))
        d.line(sc([(x, y), (x - 3, y + h2)]), fill=(236, 230, 214, 230), width=lw(0.8))
    # the silver gut sac and the gold line along the back
    d.polygon(sc(blob(146, 128, 14, 9, 40)), fill=(210, 220, 230, 255), outline=(120, 140, 160, 255))
    d.ellipse(sc([(138, 123), (148, 128)]), fill=(255, 255, 255, 220))
    d.line(sc([(p[0], p[1] + 2) for p in top[3:-6]]), fill=(230, 200, 110, 200), width=lw(1.0))
    # the head: a little skull showing, the eye, and the glass bead in its mouth
    d.arc(sc([(hx - 30, hy - 18), (hx - 4, hy + 14)]), 270, 90, fill=(230, 226, 210, 255), width=lw(1.2))
    eye(d, hx - 14, hy - 6, 4.4, iris=(40, 90, 130, 255))
    bx, by = hx + 2, hy + 4
    d.ellipse(sc([(bx - 5, by - 5), (bx + 5, by + 5)]), fill=(140, 220, 200, 230), outline=OL)
    d.ellipse(sc([(bx - 3, by - 3.4), (bx - 0.6, by - 1)]), fill=(255, 255, 255, 240))
    gl = new(); ImageDraw.Draw(gl).ellipse(sc([(bx - 12, by - 12), (bx + 12, by + 12)]), fill=(140, 240, 210, 90))
    im.alpha_composite(gl.filter(ImageFilter.GaussianBlur(3 * S)))
    return im


def glass_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx + 2 * math.sin(t / 4.0), 34 + t * 6.4) for t in range(22)]
    tx, ty = spine[-1]
    fin = (170, 210, 236, 110)
    d.polygon(sc([(cx - 3, ty - 4), (cx - 18, ty + 20), (cx, ty + 10), (cx + 18, ty + 20), (cx + 3, ty - 4)]), fill=fin, outline=OL)
    for s in (-1, 1): d.polygon(sc([(cx + s * 9, 70), (cx + s * 24, 84), (cx + s * 9, 84)]), fill=fin, outline=OL)
    tp, bt = nosed(spine, [9, 12, 11, 9, 7, 5, 3], 0.2)
    body = poly(tp, bt)
    g = new(); ImageDraw.Draw(g).polygon(sc(body), fill=GF)
    im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL)
    d.line(sc(spine[2:]), fill=(240, 236, 220, 255), width=lw(1.6))
    d.polygon(sc(blob(cx, 70, 6, 10, 30)), fill=(210, 220, 230, 255), outline=(120, 140, 160, 255))
    for s in (-1, 1): eye(d, cx + s * 7, 44, 2.8, iris=(40, 90, 130, 255))
    d.ellipse(sc([(cx - 4, 26), (cx + 4, 34)]), fill=(140, 220, 200, 230), outline=OL)
    return im


save_all('Fish_Pit_Kitefin', outlined(kitefin_side(random.Random(7401)), 0.6), outlined(kitefin_top(random.Random(7402)), 0.6))
save_all('Fish_Pit_VelvetWhalefish', outlined(whalefish_side(random.Random(7403)), 0.6), outlined(whalefish_top(random.Random(7404)), 0.6))
save_all('Fish_Pit_Armorhead', outlined(armorhead_side(random.Random(7405)), 0.6), outlined(armorhead_top(random.Random(7406)), 0.6))
save_all('Fish_Pit_Glassfish', outlined(glass_side(random.Random(7407)), 0.6), outlined(glass_top(random.Random(7408)), 0.6))
