# The stratum's new life, LXXIX (14 Dec): the pointer flashlight fish, the glitterball puffer, the darning snail and the
# gold starfish (PitStratumLifeLXXIX.cs).
#   PointerFlashlight  a small blunt black fish, its fins dark, a big eye with a bean of blue-white light under it, the
#                      beam thrown up and forward like a pointer's (the glow after the outline)
#   GlitterballPuffer  a porcupine puffer blown up round, every spine ending in a little square mirror scale, a grid of
#                      tiles over it in white and silver and pale blue, the small mouth and fins and tail, sparkles
#   DarningSnail       a moon snail whose shell is a darning mushroom: a smooth round dome on a wooden handle, strands
#                      of wool wound round it and trailing in every colour, the pale foot and feelers under it
#   GoldStarfish       a little five-armed starfish gold as foil, smooth, a bright highlight down each arm; from the side
#                      raised on its tube feet
#   python art_stratumlife79.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops
q = open(os.path.join(here, 'art_redraw595.py')).read()
exec(q[q.index('def box_of('):q.index('# ---------------- the fangtooth')])


def glow(points, col, r=2.4, core=1.0):
    g = new(); gd = ImageDraw.Draw(g)
    for x, y in points:
        gd.ellipse(sc([(x - r * 2.2, y - r * 2.2), (x + r * 2.2, y + r * 2.2)]), fill=col[:3] + (110,))
    g = g.filter(ImageFilter.GaussianBlur(2 * S))
    gd = ImageDraw.Draw(g)
    for x, y in points:
        gd.ellipse(sc([(x - core * 1.4, y - core * 1.4), (x + core * 1.4, y + core * 1.4)]), fill=col[:3] + (255,))
        gd.ellipse(sc([(x - core * 0.5, y - core * 0.5), (x + core * 0.5, y + core * 0.5)]), fill=(255, 255, 255, 255))
    return g


# ---------------- the pointer flashlight fish
BLK, BLKL, FINK = (40, 42, 52, 255), (84, 88, 104, 255), (54, 58, 72, 220)
LAMP = (190, 226, 255, 255)


def flash_side():
    im = new(); d = ImageDraw.Draw(im)
    spine = [(166 - t * 5.2, 112) for t in range(21)]
    top, bot, body = body_of(spine, [44, 52, 54, 50, 42, 32, 24, 16, 12], 0.18)
    tx, ty = spine[-1]
    tailfan(d, tx + 4, ty, 18, 24, FINK, BLKL, 9)
    fin(im, [at(top, 120), (98, at(top, 98)[1] - 16), at(top, 76)], FINK)
    fin(im, [at(bot, 110), (92, at(bot, 92)[1] + 14), at(bot, 74)], FINK)
    fin(im, [(132, 118), (110, 136), (118, 140), (138, 122)], FINK)
    out = outlined(layer_poly(body, BLK), 1.0)
    soft(out, body, [(box_of(top, 6), BLKL)], 5)
    im.alpha_composite(out); out = im
    d = ImageDraw.Draw(out)
    eye(d, 152, 104, 6.0, iris=(20, 22, 30, 255))
    # the lamp under the eye: a pale bean in a fold of black skin
    d.ellipse(sc([(144, 110), (162, 118)]), fill=(20, 22, 28, 255), outline=OL)
    d.ellipse(sc([(146, 111), (160, 117)]), fill=LAMP)
    d.line(sc([(spine[0][0] - 2, 116), (spine[0][0] + 4, 118)]), fill=OL, width=lw(1.0))
    # the beam, up and forward
    bm = new(); bd = ImageDraw.Draw(bm)
    bd.polygon(sc([(160, 112), (214, 60), (220, 82)]), fill=(190, 226, 255, 70))
    return out, bm.filter(ImageFilter.GaussianBlur(3 * S)), [(153, 114)]


def flash_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = [(cx, 46 + t * 6.2) for t in range(21)]
    top, bot, body = body_of(spine, [28, 34, 34, 30, 24, 18, 12, 9, 7], 0.18)
    tx, ty = spine[-1]
    d.polygon(sc([(tx - 2, ty - 2), (tx - 16, ty + 20), (tx, ty + 12), (tx + 16, ty + 20), (tx + 2, ty - 2)]), fill=FINK, outline=OL)
    for s in (-1, 1):
        fin(im, [(cx + s * 14, 76), (cx + s * 36, 92), (cx + s * 30, 100), (cx + s * 12, 88)], FINK)
    out = outlined(layer_poly(body, BLK), 1.0)
    soft(out, body, [([(cx - 6, 50), (cx + 6, 160)], BLKL)], 5)
    im.alpha_composite(out); out = im
    d = ImageDraw.Draw(out)
    pts = []
    for s in (-1, 1):
        eye(d, cx + s * 11, 56, 4.0, iris=(20, 22, 30, 255))
        d.ellipse(sc([(cx + s * 13 - 4, 62), (cx + s * 13 + 4, 72)]), fill=LAMP, outline=OL)
        pts.append((cx + s * 13, 67))
    bm = new(); bd = ImageDraw.Draw(bm)
    bd.polygon(sc([(cx - 10, 50), (cx - 40, 2), (cx + 40, 2), (cx + 10, 50)]), fill=(190, 226, 255, 60))
    return out, bm.filter(ImageFilter.GaussianBlur(3 * S)), pts


# ---------------- the glitterball puffer
TILES = [(236, 238, 244, 255), (200, 206, 218, 255), (170, 196, 226, 255), (250, 250, 252, 255), (150, 158, 176, 255)]


def ball(out, cx, cy, r, rnd):
    g = new(); gd = ImageDraw.Draw(g)
    for y in range(int(cy - r), int(cy + r) + 1, 5):
        for x in range(int(cx - r), int(cx + r) + 1, 5):
            if (x - cx) ** 2 + (y - cy) ** 2 > r * r: continue
            gd.rectangle(sc([(x + 0.4, y + 0.4), (x + 4.4, y + 4.4)]), fill=rnd.choice(TILES), outline=(110, 116, 132, 255))
    body = blob(cx, cy, r, r, 80)
    out.alpha_composite(clip_to(g, body))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(cx - r * 0.2, cy - r * 0.1), (cx + r * 1.3, cy + r * 1.3)]), fill=(40, 46, 70, 130))
    out.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(6 * S)), body))
    return body


def glitter_side():
    rnd = random.Random(5791)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy, r = 108, 112, 46
    tailfan(d, cx - r + 4, cy + 2, 12, 18, (210, 216, 230, 220), (130, 140, 160, 255), 7)
    fin(im, [(cx + 6, cy - r + 4), (cx - 6, cy - r - 10), (cx - 18, cy - r + 6)], (210, 216, 230, 200))
    body = blob(cx, cy, r, r, 80)
    out = outlined(layer_poly(body, (220, 224, 234, 255)), 1.0)
    ball(out, cx, cy, r, rnd)
    im.alpha_composite(out); out = im
    d = ImageDraw.Draw(out)
    fin(out, [(cx + 18, cy + 8), (cx + 4, cy + 24), (cx + 10, cy + 28), (cx + 26, cy + 14)], (210, 216, 230, 210))
    d = ImageDraw.Draw(out)
    eye(d, cx + 30, cy - 12, 5.0, iris=(40, 60, 90, 255))
    d.ellipse(sc([(cx + r - 6, cy - 2), (cx + r + 4, cy + 8)]), fill=(220, 140, 140, 255), outline=OL)   # the little beak-mouth
    d.line(sc([(cx + r - 2, cy + 3), (cx + r + 4, cy + 3)]), fill=OL, width=lw(0.8))
    pts = [(cx + rnd.uniform(-r * 0.7, r * 0.7), cy + rnd.uniform(-r * 0.7, r * 0.7)) for _ in range(7)]
    pts += [(cx + math.cos(a) * (r + 14), cy + math.sin(a) * (r + 14)) for a in (0.4, 2.2, 3.6, 4.9)]
    return out, pts


def glitter_top():
    rnd = random.Random(5792)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy, r = 112, 116, 48
    d.polygon(sc([(cx - 4, cy + r - 4), (cx - 16, cy + r + 18), (cx, cy + r + 10), (cx + 16, cy + r + 18), (cx + 4, cy + r - 4)]), fill=(210, 216, 230, 220), outline=OL)
    for s in (-1, 1):
        fin(im, [(cx + s * (r - 6), cy - 10), (cx + s * (r + 12), cy - 4), (cx + s * (r + 10), cy + 10), (cx + s * (r - 6), cy + 6)], (210, 216, 230, 210))
    body = blob(cx, cy, r, r, 80)
    out = outlined(layer_poly(body, (220, 224, 234, 255)), 1.0)
    ball(out, cx, cy, r, rnd)
    im.alpha_composite(out); out = im
    d = ImageDraw.Draw(out)
    for s in (-1, 1): eye(d, cx + s * 18, cy - r + 14, 4.0, iris=(40, 60, 90, 255))
    d.ellipse(sc([(cx - 5, cy - r - 4), (cx + 5, cy - r + 4)]), fill=(220, 140, 140, 255), outline=OL)
    pts = [(cx + rnd.uniform(-r * 0.7, r * 0.7), cy + rnd.uniform(-r * 0.7, r * 0.7)) for _ in range(8)]
    pts += [(cx + math.cos(a) * (r + 14), cy + math.sin(a) * (r + 14)) for a in (0.6, 1.9, 3.3, 4.4, 5.6)]
    return out, pts


# ---------------- the darning snail
WOOD, WOODD = (176, 126, 76, 255), (112, 74, 40, 255)
DOME, DOMED, DOMEL = (196, 150, 104, 255), (128, 90, 56, 255), (232, 200, 160, 255)
FOOT, FOOTD = (236, 200, 180, 255), (170, 130, 116, 255)
WOOLS = [(210, 70, 80, 255), (70, 120, 200, 255), (240, 200, 70, 255), (110, 180, 100, 255), (200, 120, 200, 255)]


def wool(d, pts, col, w=1.8):
    d.line(sc(pts), fill=OL, width=lw(w + 1.2), joint='curve'); d.line(sc(pts), fill=col, width=lw(w), joint='curve')
    for i in range(1, len(pts) - 1, 2):   # the twist of the yarn
        x, y = pts[i]
        d.line(sc([(x - w * 0.4, y - w * 0.4), (x + w * 0.4, y + w * 0.4)]), fill=(255, 255, 255, 110), width=lw(0.5))


def darner_side():
    rnd = random.Random(5793)
    im = new(); d = ImageDraw.Draw(im)
    # the foot, long and low, the head out front with its feelers
    foot = [(46, 150), (60, 140), (176, 138), (196, 144), (190, 154), (60, 158)]
    d.polygon(sc(spline(foot + [foot[0]], 6)), fill=FOOT, outline=OL)
    for k in range(10): d.line(sc([(66 + k * 12, 150), (70 + k * 12, 156)]), fill=FOOTD, width=lw(0.8))
    for s in (0, 1):
        d.line(sc(spline([(186, 142), (196 + s * 6, 124 - s * 4), (204 + s * 8, 112 - s * 6)], 6)), fill=FOOTD, width=lw(2.6))
        ex, ey = 204 + s * 8, 112 - s * 6
        d.ellipse(sc([(ex - 2, ey - 2), (ex + 2, ey + 2)]), fill=OL)
    # the handle of the mushroom, back and down to the left
    d.line(sc([(96, 132), (50, 148)]), fill=OL, width=lw(12)); d.line(sc([(96, 132), (50, 148)]), fill=WOOD, width=lw(9.4))
    d.ellipse(sc([(40, 140), (58, 156)]), fill=WOOD, outline=OL)
    d.line(sc([(92, 129), (54, 143)]), fill=(214, 170, 120, 255), width=lw(1.6))
    # the dome
    d.chord(sc([(78, 90), (178, 176)]), 180, 360, fill=DOME, outline=OL)
    d.rectangle(sc([(80, 130), (176, 138)]), fill=DOMED, outline=OL)
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(92, 96), (126, 118)]), fill=DOMEL)
    dome = [(128 + math.cos(t) * 50, 133 + math.sin(t) * 43) for t in [math.pi + k * math.pi / 40 for k in range(41)]]
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(5 * S)), dome))
    d = ImageDraw.Draw(im)
    # wool wound round the dome and trailing
    for k, col in enumerate(WOOLS):
        y0 = 110 + k * 4.5
        pts = [(128 + math.cos(t) * (48 - k * 1.2) * 1.0, y0 + math.sin(t) * 6) for t in [math.pi * 1.05 + j * 0.2 for j in range(10)]]
        wool(d, pts, col, 1.6)
    for col, end in zip(WOOLS[:3], ((50, 176), (84, 184), (150, 180))):
        st = (rnd.uniform(96, 160), 134)
        wool(d, spline([st, ((st[0] + end[0]) / 2 + rnd.uniform(-10, 10), 150), end], 8), col, 1.4)
    return im


def darner_top():
    rnd = random.Random(5794)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 104
    # foot out round it
    d.ellipse(sc([(cx - 40, cy - 50), (cx + 40, cy + 62)]), fill=FOOT, outline=OL)
    for s in (-1, 1):
        d.line(sc([(cx + s * 8, cy - 46), (cx + s * 16, cy - 72)]), fill=FOOTD, width=lw(2.6))
        d.ellipse(sc([(cx + s * 16 - 2, cy - 74), (cx + s * 16 + 2, cy - 70)]), fill=OL)
    # the handle sticking out behind
    d.line(sc([(cx, cy + 30), (cx + 4, cy + 84)]), fill=OL, width=lw(12)); d.line(sc([(cx, cy + 30), (cx + 4, cy + 84)]), fill=WOOD, width=lw(9.4))
    d.ellipse(sc([(cx - 5, cy + 78), (cx + 13, cy + 94)]), fill=WOOD, outline=OL)
    # the dome from above
    d.ellipse(sc([(cx - 36, cy - 36), (cx + 36, cy + 36)]), fill=DOME, outline=OL)
    d.ellipse(sc([(cx - 24, cy - 26), (cx + 4, cy - 4)]), fill=DOMEL)
    for k, col in enumerate(WOOLS):
        r = 33 - k * 5
        a0 = rnd.uniform(0, 6)
        pts = [(cx + math.cos(a0 + j * 0.3) * r, cy + math.sin(a0 + j * 0.3) * r) for j in range(14)]
        wool(d, pts, col, 1.5)
    for col in WOOLS[:3]:
        a = rnd.uniform(0, 6.28)
        st = (cx + math.cos(a) * 30, cy + math.sin(a) * 30)
        end = (cx + math.cos(a) * 66, cy + math.sin(a) * 66)
        wool(d, spline([st, ((st[0] + end[0]) / 2 + rnd.uniform(-10, 10), (st[1] + end[1]) / 2 + rnd.uniform(-10, 10)), end], 8), col, 1.3)
    return im


# ---------------- the gold starfish
SG, SGD, SGL = (232, 184, 60, 255), (160, 110, 30, 255), (255, 240, 170, 255)


def star_poly(cx, cy, R, r, ky=1.0, rot=-math.pi / 2, n=60):
    pts = []
    for k in range(n):
        a = rot + k * 2 * math.pi / n
        f = 0.5 + 0.5 * math.cos(5 * (a - rot))
        rr = r + (R - r) * f ** 1.6
        pts.append((cx + math.cos(a) * rr, cy + math.sin(a) * rr * ky))
    return pts


def gstar_top():
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    pts = star_poly(cx, cy, 72, 24)
    out = outlined(layer_poly(pts, SG), 1.0)
    # foil shading: each arm light on one side, dark on the other
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(5):
        a = -math.pi / 2 + k * 2 * math.pi / 5
        gd.polygon(sc([(cx, cy), (cx + math.cos(a) * 74, cy + math.sin(a) * 74), (cx + math.cos(a + 0.6) * 30, cy + math.sin(a + 0.6) * 30)]), fill=SGD[:3] + (120,))
        gd.polygon(sc([(cx, cy), (cx + math.cos(a) * 74, cy + math.sin(a) * 74), (cx + math.cos(a - 0.6) * 30, cy + math.sin(a - 0.6) * 30)]), fill=SGL[:3] + (120,))
    out.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(2 * S)), pts))
    d = ImageDraw.Draw(out)
    for k in range(5):
        a = -math.pi / 2 + k * 2 * math.pi / 5
        d.line(sc([(cx + math.cos(a) * 10, cy + math.sin(a) * 10), (cx + math.cos(a) * 62, cy + math.sin(a) * 62)]), fill=SGL, width=lw(1.6))
    d.ellipse(sc([(cx - 6, cy - 6), (cx + 6, cy + 6)]), fill=SGL, outline=SGD)
    return out, [(cx + math.cos(a) * 50, cy + math.sin(a) * 50) for a in [-math.pi / 2 + k * 2 * math.pi / 5 for k in range(5)]]


def gstar_side():
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 108
    # tube feet under it
    for k in range(12):
        x = 62 + k * 9
        d.line(sc([(x, cy + 8), (x + 2, cy + 24)]), fill=(240, 210, 150, 255), width=lw(1.6))
        d.ellipse(sc([(x, cy + 23), (x + 4, cy + 26)]), fill=(250, 230, 180, 255))
    pts = star_poly(cx, cy, 72, 24, 0.5, -math.pi / 2 + 0.2)
    out = outlined(layer_poly(pts, SG), 1.0)
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(cx - 50, cy - 26), (cx + 10, cy - 2)]), fill=SGL)
    out.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(4 * S)), pts))
    im.alpha_composite(out)
    return im, [(cx - 40, cy - 6), (cx + 30, cy - 4)]


fe, fb, fp = flash_side()
fn, fnb, fnp = flash_top()
e = outlined(fe, 0.6); e.alpha_composite(fb); e.alpha_composite(glow(fp, LAMP, 2.0, 1.0))
n = outlined(fn, 0.6); n.alpha_composite(fnb); n.alpha_composite(glow(fnp, LAMP, 2.0, 1.0))
save_all('Fish_Pit_PointerFlashlight', e, n)
ge, gp = glitter_side(); gn, gnp = glitter_top()
e = outlined(ge, 0.6); e.alpha_composite(glow(gp, (255, 250, 230), 1.4, 0.9))
n = outlined(gn, 0.6); n.alpha_composite(glow(gnp, (255, 250, 230), 1.4, 0.9))
save_all('Fish_Pit_GlitterballPuffer', e, n)
save_all('Fish_Pit_DarningSnail', outlined(darner_side(), 0.6), outlined(darner_top(), 0.6))
se, sp = gstar_side(); sn, snp = gstar_top()
e = outlined(se, 0.6); e.alpha_composite(glow(sp, (255, 240, 170), 1.2, 0.8))
n = outlined(sn, 0.6); n.alpha_composite(glow(snp, (255, 240, 170), 1.2, 0.8))
save_all('Fish_Pit_GoldStarfish', e, n)
