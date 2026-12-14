# The stratum's new life, LXVII (PitStratumLifeLXVII.cs): four night creatures for the second layer's four natural
# places, which had only four by night. The wedding shrimp of the glass forest (a pair of pale pink shrimps seen through
# the white lattice of the glass sponge they live in for life), the watchman grouper of the sunken city (a big dark
# grouper with a pale band behind its eyes like a hat brim, heavy lips, a rounded tail), the blubber squat lobster of
# the whale fall (a pale blind squat lobster, tail tucked under, with spiny white claws twice its length, holding a
# strip of blubber) and the hoarfrost anemone of the brinicle field (a white anemone on a brinicle's tip with a crown
# of tentacles furred with frost).
#   python art_stratumlife67.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def frost(im, body, area, rnd, n, smin=1.6, smax=3.6):
    r = new(); rd = ImageDraw.Draw(r)
    (x0, y0), (x1, y1) = area
    for _ in range(n):   # little six-rayed frost stars
        x, y = rnd.uniform(x0, x1), rnd.uniform(y0, y1); s = rnd.uniform(smin, smax)
        for k in range(3):
            a = k * math.pi / 3
            rd.line(sc([(x - math.cos(a) * s, y - math.sin(a) * s), (x + math.cos(a) * s, y + math.sin(a) * s)]), fill=(250, 254, 255, 255), width=lw(0.7))
    im.alpha_composite(clip_to(r, body) if body else r)


# ---------------- the wedding shrimp
SP, SPD, SPL = (236, 230, 216, 255), (176, 168, 150, 255), (252, 250, 244, 255)
SH, SHD, SHL = (240, 150, 150, 230), (190, 90, 96, 240), (255, 200, 196, 230)


def shrimp(d, x, y, face, L, rnd):
    # a little curled pink shrimp, see-through, head toward face (+1 right, -1 left)
    sp = [(x - face * L * (0.5 - t / 9.0) , y + math.sin(t / 9.0 * math.pi) * -L * 0.18 + (t / 9.0) ** 2 * L * 0.2) for t in range(10)]
    if face < 0: sp = sp[::-1]
    sp = sorted(sp, key=lambda q: -face * q[0])   # tail first
    ws = [L * 0.12, L * 0.16, L * 0.2, L * 0.22, L * 0.24, L * 0.26, L * 0.27, L * 0.28, L * 0.27, L * 0.2]
    tx, ty = sp[0]
    d.polygon(sc([(tx, ty), (tx - face * L * 0.16, ty - L * 0.1), (tx - face * L * 0.18, ty + L * 0.1)]), fill=SHL, outline=OL)
    seg_body(d, sp, ws, [SH, SHL], 0.8)
    hx, hy = sp[-1]
    d.ellipse(sc([(hx + face * 2 - 2.2, hy - 4.2), (hx + face * 2 + 2.2, hy - 0.2)]), fill=OL)   # an eye on its stalk
    for k in range(4):   # legs
        lx = hx - face * (4 + k * 4)
        d.line(sc([(lx, hy + L * 0.1), (lx + face * 2, hy + L * 0.22)]), fill=SHD, width=lw(0.7))
    for a in (-0.35, -0.15):   # long antennae
        pts = [(hx + face * 2, hy - 2), (hx + face * L * 0.5, hy - 2 + math.sin(a) * L * 0.5), (hx + face * L * 0.9, hy + math.sin(a) * L * 0.2)]
        d.line(sc(spline(pts, 6)), fill=SHD, width=lw(0.6))
    d.ellipse(sc([(hx - face * 8 - 3, hy - 1), (hx - face * 8 + 3, hy + 5)]), fill=(200, 220, 150, 230))   # eggs/gut, the only colour in it


def lattice(im, outline, box, step, ang=0.8):
    # the glass sponge's white lattice: two crossing sets of diagonal ribs, clipped to its shape
    l = new(); ld = ImageDraw.Draw(l)
    (x0, y0), (x1, y1) = box
    w = x1 - x0 + (y1 - y0)
    for k in range(-int(w / step), int(w / step) + 1):
        bx = x0 + k * step
        ld.line(sc([(bx, y0), (bx + (y1 - y0) * ang, y1)]), fill=SP, width=lw(1.4))
        ld.line(sc([(bx, y1), (bx + (y1 - y0) * ang, y0)]), fill=SP, width=lw(1.4))
    for k in range(int((x1 - x0) / (step * 1.4)) + 1):   # rings round it
        ld.line(sc([(x0 + k * step * 1.4, y0), (x0 + k * step * 1.4, y1)]), fill=SPL, width=lw(1.0))
    im.alpha_composite(clip_to(l, outline))


def wed_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    vase = spline([(30, 118), (36, 98), (80, 88), (150, 84), (196, 80), (204, 96), (204, 140), (196, 156), (150, 152), (80, 148), (36, 138), (30, 118)], 8)
    d.polygon(sc(vase), fill=(210, 220, 226, 90))   # the inside of the sponge, dim
    sh = new(); sd = ImageDraw.Draw(sh)
    shrimp(sd, 92, 116, 1, 46, rnd)
    shrimp(sd, 148, 122, -1, 50, rnd)
    im.alpha_composite(clip_to(sh, vase))
    lattice(im, vase, ((20, 70), (210, 160)), 12)
    d = ImageDraw.Draw(im)
    d.line(sc(vase), fill=OL, width=lw(1.4))
    d.ellipse(sc([(192, 78), (214, 158)]), fill=SPL, outline=OL, width=lw(1.2))   # the sieve-plate lid over the top
    for k in range(5):
        d.line(sc([(196 + k * 3.5, 84), (196 + k * 3.5, 152)]), fill=SPD, width=lw(0.6))
    for k in range(9):   # the glassy root tuft at the foot
        a = math.radians(150 + k * 7)
        d.line(sc([(32, 118), (32 + math.cos(a) * 24, 118 + math.sin(a) * 24 + rnd.uniform(-3, 3))]), fill=SPL, width=lw(0.8))
    return im


def wed_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    vase = spline([(cx, 30), (cx + 26, 40), (cx + 32, 110), (cx + 26, 182), (cx, 192), (cx - 26, 182), (cx - 32, 110), (cx - 26, 40), (cx, 30)], 8)
    d.polygon(sc(vase), fill=(210, 220, 226, 90))
    sh = new(); sd = ImageDraw.Draw(sh)
    shrimp(sd, cx - 4, 84, 1, 40, rnd)
    shrimp(sd, cx + 4, 140, -1, 42, rnd)
    sh = sh.rotate(-90, resample=Image.BICUBIC, center=(cx * S, 112 * S))
    im.alpha_composite(clip_to(sh, vase))
    lattice(im, vase, ((cx - 40, 20), (cx + 40, 200)), 10, 0.6)
    d = ImageDraw.Draw(im)
    d.line(sc(vase), fill=OL, width=lw(1.4))
    return im


# ---------------- the watchman grouper
GR, GRD, GRL = (70, 66, 64, 255), (36, 34, 36, 255), (120, 114, 104, 255)
BAND = (226, 214, 180, 255)


def grouper_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(184 - t * 6.0, 116 + (t / 25) ** 2 * 2) for t in range(26)]
    top, bot, body = body_of(spine, [54, 66, 64, 56, 44, 30, 20], 0.2)
    tx, ty = spine[-1]
    # a broad rounded tail
    d.pieslice(sc([(tx - 30, ty - 26), (tx + 20, ty + 26)]), 110, 250, fill=GRD, outline=OL)
    for k in range(7): d.line(sc([(tx + 4, ty), (tx - 24 * math.cos(math.radians(70 - k * 23)) - 2, ty - 24 * math.sin(math.radians(70 - k * 23)))]), fill=GR, width=lw(0.7))
    dor = [(150, at(top, 150)[1] + 3)] + [(146 - k * 8, at(top, 146 - k * 8)[1] - (12 if k < 5 else 16)) for k in range(12)] + [(52, at(top, 52)[1] + 3)]
    d.polygon(sc(dor), fill=GRD, outline=OL)
    for k in range(5):   # the spiny front of the dorsal
        x = 146 - k * 8
        d.line(sc([(x, at(top, x)[1]), (x - 1, at(top, x)[1] - 14)]), fill=GRL, width=lw(0.8))
    an = [(92, at(bot, 92)[1] - 2), (82, at(bot, 82)[1] + 14), (62, at(bot, 62)[1] + 12), (58, at(bot, 58)[1] - 2)]
    d.polygon(sc(an), fill=GRD, outline=OL)
    out = outlined(layer_poly(body, GR), 1.0)
    mottle(out, body, rnd, 60, [GRD[:3] + (150,), GRL[:3] + (110,)], 2.5, 6)
    hx, hy = max(top + bot, key=lambda q: q[0])
    bd = new(); bdd = ImageDraw.Draw(bd)   # the pale band behind the eyes, like the brim of a hat
    bdd.polygon(sc([(hx - 34, 60), (hx - 26, 60), (hx - 34, 132), (hx - 44, 132)]), fill=BAND[:3] + (230,))
    out.alpha_composite(clip_to(bd.filter(ImageFilter.GaussianBlur(0.8 * S)), body))
    soft(out, body, [([(60, 120), (180, 150)], GRL[:3] + (90,))], 6)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the heavy lips and wide mouth
    d.chord(sc([(hx - 18, hy - 6), (hx + 4, hy + 12)]), 300, 90, fill=GRL, outline=OL)   # the heavy underslung lips
    d.line(sc([(hx + 2, hy + 3), (hx - 14, hy + 5)]), fill=OL, width=lw(1.4))
    eye(d, hx - 20, hy - 14, 4.4, iris=(30, 24, 20, 255))
    d.arc(sc([(hx - 50, hy - 20), (hx - 26, hy + 24)]), 270, 90, fill=GRD, width=lw(1.4))   # the gill cover
    fan(d, hx - 44, hy + 12, 120, 200, 24, GR, GRD, 8)
    # a faint lit throat as it booms
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(hx - 30, hy + 4), (hx - 6, hy + 24)]), fill=(240, 220, 160, 70))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), body))
    return im


def grouper_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1): fan(d, cx + s * 22, 76, 180 if s < 0 else -40, 220 if s < 0 else 0, 30, GR, GRD, 8)
    d.pieslice(sc([(cx - 26, 136), (cx + 26, 192)]), 20, 160, fill=GRD, outline=OL)
    spine = [(cx, 30 + t * 5.4) for t in range(26)]
    tp, bt = nosed(spine, [40, 46, 42, 34, 24, 16, 12], 0.2)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, GR), 1.0)
    mottle(out, body, rnd, 50, [GRD[:3] + (150,), GRL[:3] + (110,)], 2.5, 6)
    bd = new(); ImageDraw.Draw(bd).rectangle(sc([(cx - 40, 58), (cx + 40, 66)]), fill=BAND[:3] + (230,))
    out.alpha_composite(clip_to(bd, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc([(cx, 74), (cx, 150)]), fill=GRD, width=lw(2.4))
    for s in (-1, 1): eye(d, cx + s * 14, 46, 4, iris=(30, 24, 20, 255))
    d.arc(sc([(cx - 18, 24), (cx + 18, 40)]), 180, 360, fill=GRL, width=lw(2.2))
    return im


# ---------------- the blubber squat lobster
LB, LBD, LBL = (230, 220, 206, 255), (170, 156, 140, 255), (250, 246, 238, 255)
BLUB, BLUBD = (246, 210, 150, 255), (210, 160, 100, 255)


def claw(d, base, tip, w, rnd):
    # a long thin spiny white claw arm in three joints, the pincer at the end
    (x0, y0), (x1, y1) = base, tip
    j1 = (x0 + (x1 - x0) * 0.4, y0 + (y1 - y0) * 0.4 - 6)
    j2 = (x0 + (x1 - x0) * 0.75, y0 + (y1 - y0) * 0.75 - 4)
    for a, b, ww in ((base, j1, w), (j1, j2, w * 0.95), (j2, tip, w * 1.2)):
        d.line(sc([a, b]), fill=OL, width=lw(ww + 1.6)); d.line(sc([a, b]), fill=LB, width=lw(ww))
        for k in range(1, 4):   # spines along the upper edge
            t = k / 4.0
            sx, sy = a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t
            d.line(sc([(sx, sy - ww / 2), (sx - 2, sy - ww / 2 - 3)]), fill=LBD, width=lw(0.7))
    ang = math.atan2(y1 - y0, x1 - x0)
    px, py = -math.sin(ang), math.cos(ang)
    palm = [(x1 + px * w, y1 + py * w), (x1 + math.cos(ang) * 12 + px * w * 1.1, y1 + math.sin(ang) * 12 + py * w * 1.1),
            (x1 + math.cos(ang) * 12 - px * w * 1.1, y1 + math.sin(ang) * 12 - py * w * 1.1), (x1 - px * w, y1 - py * w)]
    d.polygon(sc(palm), fill=LB, outline=OL)
    bx, by = x1 + math.cos(ang) * 12, y1 + math.sin(ang) * 12
    for s in (-1, 1):   # the two fingers, curved in at the tips
        mx, my = bx + math.cos(ang) * 8 + px * s * w * 0.9, by + math.sin(ang) * 8 + py * s * w * 0.9
        fx, fy = bx + math.cos(ang) * 16 + px * s * w * 0.15, by + math.sin(ang) * 16 + py * s * w * 0.15
        pts = spline([(bx + px * s * w * 0.6, by + py * s * w * 0.6), (mx, my), (fx, fy)], 5)
        d.line(sc(pts), fill=OL, width=lw(4.2)); d.line(sc(pts), fill=LBL, width=lw(2.6))


def lobster_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    for k in range(4):   # walking legs, the far ones
        x = 110 - k * 12
        d.line(sc([(x, 128), (x - 6, 146), (x - 4, 160)]), fill=LBD, width=lw(1.6))
    # the tail, tucked under, in plates
    tail = [(70, 132), (60, 140), (56, 150), (62, 158), (78, 160), (96, 152)]
    seg_body(d, tail, [20, 18, 16, 13, 10, 8], [LB, LBL], 0.9)
    cara = spline([(64, 124), (70, 104), (100, 96), (134, 100), (146, 112), (142, 130), (110, 136), (74, 136), (64, 124)], 8)
    out = outlined(layer_poly(cara, LB), 1.0)
    soft(out, cara, [([(76, 98), (140, 112)], LBL[:3] + (180,)), ([(70, 124), (140, 140)], LBD[:3] + (110,))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for k in range(8):   # the spines along the carapace top
        x = 78 + k * 8
        y = min([p for p in cara if abs(p[0] - x) < 4] or [(x, 100)], key=lambda q: q[1])[1]
        d.line(sc([(x, y), (x + 2, y - 5)]), fill=LBD, width=lw(1))
    d.arc(sc([(88, 98), (128, 140)]), 200, 340, fill=LBD, width=lw(1.2))   # the cervical groove
    d.line(sc([(146, 110), (162, 104)]), fill=LBD, width=lw(1.4))   # the rostrum
    for a in (0.1, 0.25):   # long pale antennae, no eyes to speak of
        d.line(sc(spline([(146, 112), (176, 100 - a * 40), (204, 96 - a * 80)], 6)), fill=LBD, width=lw(0.8))
    d.ellipse(sc([(140, 106), (145, 111)]), fill=(200, 190, 180, 255), outline=LBD)   # a blind, milky eye
    for k in range(3):   # near walking legs
        x = 116 - k * 14
        d.line(sc([(x, 130), (x + 4, 150), (x + 2, 164)]), fill=OL, width=lw(2.8)); d.line(sc([(x, 130), (x + 4, 150), (x + 2, 164)]), fill=LB, width=lw(1.6))
    claw(d, (140, 124), (180, 142), 5.5, rnd)
    claw(d, (136, 118), (184, 112), 6, rnd)
    # the strip of blubber held in the near claw
    strip = [(210, 100), (222, 96), (226, 104), (222, 122), (212, 124), (210, 114)]
    d.polygon(sc(strip), fill=BLUB, outline=OL)
    d.line(sc([(214, 104), (216, 120)]), fill=BLUBD, width=lw(1))
    d.line(sc([(222, 100), (222, 118)]), fill=(240, 140, 120, 255), width=lw(1.2))   # the skin edge
    return im


def lobster_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1):
        for k in range(4):
            y = 104 + k * 12
            d.line(sc([(cx + s * 16, y), (cx + s * 34, y + 4), (cx + s * 42, y + 14)]), fill=OL, width=lw(2.8)); d.line(sc([(cx + s * 16, y), (cx + s * 34, y + 4), (cx + s * 42, y + 14)]), fill=LB, width=lw(1.6))
        claw(d, (cx + s * 14, 96), (cx + s * 30, 40), 5.5, rnd)
    cara = spline([(cx, 72), (cx + 20, 82), (cx + 22, 120), (cx + 14, 148), (cx, 152), (cx - 14, 148), (cx - 22, 120), (cx - 20, 82), (cx, 72)], 8)
    out = outlined(layer_poly(cara, LB), 1.0)
    soft(out, cara, [([(cx - 10, 80), (cx + 10, 140)], LBL[:3] + (180,))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for k in range(5):
        y = 86 + k * 11
        for s in (-1, 1): d.line(sc([(cx + s * 8, y), (cx + s * 10, y - 4)]), fill=LBD, width=lw(1))
    d.line(sc([(cx, 72), (cx, 58)]), fill=LBD, width=lw(1.4))
    for s in (-1, 1): d.line(sc(spline([(cx + s * 3, 72), (cx + s * 14, 40), (cx + s * 22, 14)], 6)), fill=LBD, width=lw(0.8))
    strip = [(cx + 24, 8), (cx + 38, 4), (cx + 42, 14), (cx + 32, 20)]
    d.polygon(sc(strip), fill=BLUB, outline=OL)
    return im


# ---------------- the hoarfrost anemone
AN, AND, ANL = (238, 240, 244, 255), (176, 186, 200, 255), (255, 255, 255, 255)
ICE, ICED = (200, 226, 240, 200), (140, 180, 206, 230)


def tentacle(d, x, y, ang, ln, w, rnd):
    pts = []
    for k in range(6):
        t = k / 5.0
        a = ang + math.sin(t * 2.4 + rnd.uniform(0, 1)) * 0.25 * t
        pts.append((x + math.cos(a) * ln * t, y + math.sin(a) * ln * t))
    pts = spline(pts, 4)
    d.line(sc(pts), fill=OL, width=lw(w + 1.4), joint='curve')
    d.line(sc(pts), fill=AN, width=lw(w), joint='curve')
    ex, ey = pts[-1]
    d.ellipse(sc([(ex - w * 0.6, ey - w * 0.6), (ex + w * 0.6, ey + w * 0.6)]), fill=ANL, outline=OL, width=lw(0.6))
    return pts


def fuzz(d, pts, rnd):
    # frost fur along a tentacle: little white spikes
    for i in range(2, len(pts), 2):
        x, y = pts[i]
        for _ in range(2):
            a = rnd.uniform(0, 2 * math.pi); r = rnd.uniform(1.6, 3.2)
            d.line(sc([(x, y), (x + math.cos(a) * r, y + math.sin(a) * r)]), fill=(255, 255, 255, 230), width=lw(0.6))


def anemone_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    # the brinicle's tip it grows on, coming down from above and out at the left: a clear icy taper
    ice = spline([(70, 172), (84, 160), (112, 164), (140, 160), (172, 168), (178, 176), (64, 178), (70, 172)], 6)
    d.polygon(sc(ice), fill=ICE, outline=ICED)
    for k in range(5): d.line(sc([(80 + k * 22, 176), (86 + k * 22, 164)]), fill=(240, 250, 255, 200), width=lw(0.8))
    col = spline([(84, 160), (90, 132), (112, 120), (136, 120), (156, 132), (160, 160), (140, 168), (100, 168), (84, 160)], 8)
    out = outlined(layer_poly(col, AN), 1.0)
    soft(out, col, [([(96, 120), (150, 140)], ANL[:3] + (200,)), ([(84, 150), (160, 172)], AND[:3] + (140,))], 5)
    st = new(); sd = ImageDraw.Draw(st)
    for k in range(7): sd.line(sc([(92 + k * 10, 126), (90 + k * 10, 168)]), fill=AND[:3] + (120,), width=lw(0.8))
    out.alpha_composite(clip_to(st, col))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    tents = []
    for k in range(17):   # the crown, fanned up and out, the back row first
        t = k / 16.0
        ang = math.radians(-160 + t * 140) + rnd.uniform(-0.06, 0.06)
        x = 100 + t * 46
        tents.append(tentacle(d, x, 124, ang, 40 + math.sin(t * math.pi) * 26 + rnd.uniform(-4, 4), 3.0, rnd))
    for p in tents: fuzz(d, p, rnd)
    d.ellipse(sc([(108, 116), (148, 128)]), fill=(250, 220, 226, 255), outline=OL)   # the oral disc, faintly pink
    d.ellipse(sc([(124, 119), (132, 124)]), fill=(200, 140, 150, 255))
    frost(im, col, ((86, 120), (160, 168)), rnd, 22)
    g = new(); gd = ImageDraw.Draw(g)   # a cold shine round the crown
    gd.ellipse(sc([(70, 40), (180, 140)]), fill=(210, 240, 255, 40))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(10 * S)))
    return im


def anemone_top(rnd):
    cx, cy = 112, 112
    im = new(); d = ImageDraw.Draw(im)
    tents = []
    for ring, (n, ln, w) in enumerate(((22, 74, 3.2), (16, 52, 3.0), (10, 30, 2.6))):
        for k in range(n):
            a = 2 * math.pi * (k + ring * 0.5) / n + rnd.uniform(-0.05, 0.05)
            tents.append(tentacle(d, cx + math.cos(a) * 12, cy + math.sin(a) * 12, a, ln + rnd.uniform(-5, 5), w, rnd))
    for p in tents: fuzz(d, p, rnd)
    d.ellipse(sc([(cx - 16, cy - 16), (cx + 16, cy + 16)]), fill=(250, 220, 226, 255), outline=OL)
    for k in range(8):
        a = k * math.pi / 4
        d.line(sc([(cx, cy), (cx + math.cos(a) * 14, cy + math.sin(a) * 14)]), fill=(220, 180, 190, 255), width=lw(0.7))
    d.ellipse(sc([(cx - 4, cy - 3), (cx + 4, cy + 3)]), fill=(200, 140, 150, 255))
    return im


save_all('Fish_Pit_WeddingShrimp', wed_side(random.Random(6701)), wed_top(random.Random(6701)))
# redrawn in art_redraw593.py: save_all('Fish_Pit_WatchmanGrouper', grouper_side(random.Random(6702)), grouper_top(random.Random(6702)))
save_all('Fish_Pit_BlubberSquatLobster', lobster_side(random.Random(6703)), lobster_top(random.Random(6703)))
save_all('Fish_Pit_HoarfrostAnemone', anemone_side(random.Random(6704)), anemone_top(random.Random(6704)))
