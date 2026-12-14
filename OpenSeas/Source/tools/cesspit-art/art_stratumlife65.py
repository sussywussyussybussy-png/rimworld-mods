# The stratum's new life, LXV (PitStratumLifeLXV.cs): four night creatures for four drowned places that had only four by
# night. The egg cowrie of the egg orchard (a cowrie snail, its glossy dome of a shell cream and speckled pink, its
# mantle lobes wrapped up over it holding one of the orchard's pink jelly eggs on its back, two eyed tentacles), the
# night-cook gurnard of the drowned kitchen (a red gurnard with a big bony head, wide blue-edged pectoral wings, three
# free finger-rays it walks and tastes with, a white belly like an apron and a tall white first dorsal like a chef's
# toque), the bookmark pipefish of the drowned library (a long flat ribbon of a pipefish, silk red with a fine gold
# edge, a tube snout, its tail drawn out into a gold tassel like a bookmark ribbon's) and the bell-air goby of the field
# of bells (a little brass-gold goby with big eyes and two dorsal fins, that carries a bubble of the bells' trapped air
# in its mouth like a pearl).
#   python art_stratumlife65.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def bubble(d, x, y, r, col=(220, 240, 250, 230)):
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(200, 230, 245, 90), outline=col, width=lw(1))
    d.ellipse(sc([(x - r * 0.55, y - r * 0.6), (x - r * 0.1, y - r * 0.2)]), fill=(255, 255, 255, 230))


def jegg(d, x, y, r):
    d.ellipse(sc([(x - r * 1.15, y - r), (x + r * 1.15, y + r)]), fill=(246, 170, 190, 200), outline=(170, 90, 110, 255), width=lw(1))
    d.ellipse(sc([(x - r * 0.4, y - r * 0.3), (x + r * 0.3, y + r * 0.4)]), fill=(200, 80, 110, 200))   # the little thing inside
    d.ellipse(sc([(x - r * 0.8, y - r * 0.7), (x - r * 0.3, y - r * 0.3)]), fill=(255, 240, 246, 230))


# ---------------- the egg cowrie
SH, SHD, SHL = (238, 222, 196, 255), (176, 150, 116, 255), (255, 248, 232, 255)
SPK = (214, 120, 140, 255)
MAN, MAND = (120, 80, 70, 255), (70, 44, 40, 255)


def cowrie_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(50, 140), (80, 130), (150, 128), (186, 136), (190, 146), (150, 150), (70, 150), (50, 140)], 8)), fill=MAN, outline=OL)   # the foot
    for s in (-1, 1):   # the eyed tentacles at the front
        pts = spline([(176, 134), (188 + s * 2, 116), (196 + s * 6, 104)], 6)
        d.line(sc(pts), fill=OL, width=lw(3)); d.line(sc(pts), fill=MAN, width=lw(1.8))
        x, y = pts[-1]; d.ellipse(sc([(x - 2.2, y - 2.2), (x + 2.2, y + 2.2)]), fill=OL)
    dome = spline([(56, 136), (64, 104), (96, 84), (132, 82), (164, 96), (178, 120), (176, 136)], 10)
    body = dome + [(56, 136)]
    out = outlined(layer_poly(body, SH), 1.0)
    soft(out, body, [([(80, 84), (150, 106)], SHL[:3] + (220,)), ([(60, 120), (176, 140)], SHD[:3] + (160,))], 5)
    sp = new(); sd = ImageDraw.Draw(sp)
    for _ in range(70):
        x, y = rnd.uniform(60, 176), rnd.uniform(86, 136); r = rnd.uniform(0.8, 2.4)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=SPK)
    out.alpha_composite(clip_to(sp, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s, x0 in ((-1, 70), (1, 160)):   # the mantle lobes wrapped up over the shell, fringed
        lobe = spline([(x0, 136), (x0 + s * -6, 110), (x0 + s * -18, 92), (x0 + s * -30, 88)], 8)
        d.line(sc(lobe), fill=OL, width=lw(6)); d.line(sc(lobe), fill=MAN, width=lw(4))
        for k in range(1, len(lobe), 3):
            x, y = lobe[k]; d.line(sc([(x, y), (x + rnd.uniform(-3, 3), y - 4)]), fill=MAND, width=lw(1))
    jegg(d, 116, 74, 13)   # the egg it carries
    return im


def cowrie_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1):
        pts = spline([(cx + s * 8, 56), (cx + s * 14, 38), (cx + s * 20, 28)], 6)
        d.line(sc(pts), fill=OL, width=lw(3)); d.line(sc(pts), fill=MAN, width=lw(1.8))
    d.ellipse(sc([(cx - 40, 52), (cx + 40, 184)]), fill=MAN, outline=OL, width=lw(1.2))
    body = [(cx + math.cos(k * math.pi / 30) * 34, 118 + math.sin(k * math.pi / 30) * 58) for k in range(60)]
    out = outlined(layer_poly(body, SH), 1.0)
    soft(out, body, [([(cx - 26, 70), (cx + 4, 150)], SHL[:3] + (220,))], 6)
    sp = new(); sd = ImageDraw.Draw(sp)
    for _ in range(80):
        x, y = rnd.uniform(cx - 34, cx + 34), rnd.uniform(60, 176); r = rnd.uniform(0.8, 2.4)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=SPK)
    out.alpha_composite(clip_to(sp, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc([(cx, 64), (cx, 172)]), fill=SHD, width=lw(1.6))                           # the cowrie's slit underneath shows as a seam
    for s in (-1, 1): d.arc(sc([(cx - 40, 52), (cx + 40, 184)]), 100 if s > 0 else -80, 260 if s > 0 else 80, fill=MAND, width=lw(2))
    jegg(d, cx, 118, 15)
    return im


# ---------------- the night-cook gurnard
GR, GRD, GRL = (200, 70, 50, 255), (130, 36, 30, 255), (236, 130, 100, 255)
APRON = (246, 242, 234, 255)
WINGC, WINGE = (210, 90, 70, 255), (60, 140, 220, 255)


def gurnard_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(186 - t * 5.4, 116 + (t / 25) ** 1.6 * 10) for t in range(26)]
    top, bot, body = body_of(spine, [40, 42, 34, 26, 18, 12, 8], 0.12)
    tx, ty = spine[-1]
    tailfan(d, tx + 4, ty, 18, 26, GR, GRD, 8)
    # the far pectoral wing, spread up behind
    fan(d, 140, 124, 200, 300, 44, WINGC, GRD, 8)
    d.arc(sc([(96, 80), (184, 168)]), 200, 300, fill=WINGE, width=lw(2.4))
    out = outlined(layer_poly(body, GR), 1.0)
    ap = new(); ImageDraw.Draw(ap).polygon(sc([(186, 126), (60, 132), (60, 160), (190, 160)]), fill=APRON)     # the white belly, an apron
    out.alpha_composite(clip_to(ap, body))
    soft(out, body, [([(70, 92), (180, 112)], GRL[:3] + (160,))], 5)
    for k in range(6):   # bony plates over the big head
        pass
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = max(top + bot, key=lambda q: q[0])
    d.line(sc([(hx - 30, hy - 20), (hx - 26, hy + 14)]), fill=GRD, width=lw(1.6))          # the bony head's edge
    for k in range(3): d.line(sc([(hx - 4 - k * 8, hy - 18 + k * 2), (hx - 2 - k * 8, hy - 8 + k * 2)]), fill=GRD, width=lw(0.9))
    eye(d, hx - 16, hy - 10, 4.6, iris=(30, 20, 14, 255))
    d.line(sc([(hx, hy + 2), (hx - 8, hy + 4)]), fill=OL, width=lw(1.4))
    # the tall white first dorsal, a chef's toque, pleated
    toq = [(150, at(top, 150)[1] + 2), (152, at(top, 152)[1] - 26), (146, at(top, 146)[1] - 34), (132, at(top, 132)[1] - 36), (122, at(top, 122)[1] - 30), (124, at(top, 124)[1] + 2)]
    d.polygon(sc(spline(toq, 6)), fill=APRON, outline=OL)
    for k in range(4): d.line(sc([(128 + k * 6, at(top, 128 + k * 6)[1]), (127 + k * 6, at(top, 127 + k * 6)[1] - 30)]), fill=(200, 196, 190, 255), width=lw(0.8))
    sdo = [(116, at(top, 116)[1] + 2)] + [(112 - k * 5, at(top, 112 - k * 5)[1] - 8) for k in range(8)] + [(72, at(top, 72)[1] + 2)]
    d.polygon(sc(sdo), fill=GR, outline=OL)
    # the near pectoral wing, half open, blue-edged
    fan(d, 148, 132, 130, 200, 40, WINGC, GRD, 8)
    d.arc(sc([(108, 92), (188, 172)]), 130, 200, fill=WINGE, width=lw(2.4))
    for k in range(3):   # three free finger-rays it walks and tastes with
        pts = spline([(152 - k * 4, 146), (158 - k * 6, 160), (164 - k * 9, 170)], 6)
        d.line(sc(pts), fill=OL, width=lw(2.6)); d.line(sc(pts), fill=GRL, width=lw(1.4))
    return im


def gurnard_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1):
        fan(d, cx + s * 14, 86, 180 if s < 0 else -50, 230 if s < 0 else 0, 50, WINGC, GRD, 8)
        d.arc(sc([(cx + s * 14 - 50, 36), (cx + s * 14 + 50, 136)]), 180 if s < 0 else -50, 230 if s < 0 else 0, fill=WINGE, width=lw(2.4))
        for k in range(3):
            pts = spline([(cx + s * 12, 74 + k * 4), (cx + s * (22 + k * 4), 66 + k * 6), (cx + s * (28 + k * 6), 60 + k * 8)], 6)
            d.line(sc(pts), fill=OL, width=lw(2.6)); d.line(sc(pts), fill=GRL, width=lw(1.4))
    fan(d, cx, 176, 60, 120, 24, GR, GRD, 8)
    spine = [(cx, 42 + t * 5.4) for t in range(26)]
    tp, bt = nosed(spine, [26, 30, 24, 18, 12, 8, 5], 0.12)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, GR), 1.0)
    soft(out, body, [([(cx - 12, 50), (cx + 4, 150)], GRL[:3] + (150,))], 4)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - 6, 88), (cx + 6, 112)]), fill=APRON, outline=OL)                   # the toque seen from above
    for s in (-1, 1): eye(d, cx + s * 11, 56, 3.6, iris=(30, 20, 14, 255))
    return im


# ---------------- the bookmark pipefish
RB, RBD, RBL = (180, 30, 40, 255), (110, 14, 24, 255), (226, 80, 84, 255)
GOLD, GOLDD = (232, 190, 80, 255), (160, 120, 40, 255)


def pipe_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(196 - t * 6.4, 110 + math.sin(t / 25 * 2.6 * math.pi) * 10) for t in range(26)]
    top, bot, body = body_of(spine, [10, 12, 12, 11, 10, 8, 6], 0.08)
    out = outlined(layer_poly(body, RB), 1.0)
    rib = new(); rd = ImageDraw.Draw(rib)
    for i in range(1, len(spine)):   # the silk's sheen and the fine gold edges
        rd.line(sc([spine[i - 1], spine[i]]), fill=RBL[:3] + (130,), width=lw(2))
    out.alpha_composite(clip_to(rib, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc(top), fill=GOLD, width=lw(1)); d.line(sc(bot), fill=GOLD, width=lw(1))
    for i in range(2, len(spine) - 2, 2):   # the pipefish's rings, like a ribbon's weave
        x, y = spine[i]; tx, ty = at(top, x); bx, by = at(bot, x)
        d.line(sc([(tx, ty), (bx, by)]), fill=RBD, width=lw(0.8))
    hx, hy = spine[0]
    d.line(sc([(hx, hy - 1), (hx + 16, hy - 3)]), fill=OL, width=lw(4)); d.line(sc([(hx, hy - 1), (hx + 16, hy - 3)]), fill=RB, width=lw(2.4))   # the tube snout
    eye(d, hx - 4, hy - 3, 3, iris=(30, 14, 14, 255))
    # the tail drawn into a gold tassel
    tx, ty = spine[-1]
    d.line(sc([(tx, ty), (tx - 10, ty + 2)]), fill=OL, width=lw(3.2)); d.line(sc([(tx, ty), (tx - 10, ty + 2)]), fill=GOLD, width=lw(2))
    d.ellipse(sc([(tx - 14, ty - 2), (tx - 8, ty + 6)]), fill=GOLD, outline=OL)
    for k in range(7):
        d.line(sc([(tx - 12, ty + 4), (tx - 16 - k * 1.4, ty + 18 + rnd.uniform(-2, 2))]), fill=GOLDD if k % 2 else GOLD, width=lw(1))
    # a little dorsal fin, fanning
    fan(d, at(top, 120)[0], at(top, 120)[1], 200, 340, 9, RBL, RBD, 14)
    return im


def pipe_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx + math.sin(t / 25 * 2.2 * math.pi) * 10, 22 + t * 7) for t in range(26)]
    tp, bt = nosed(spine, [5, 6, 6, 5, 5, 4, 3], 0.08)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, RB), 1.0)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for i in range(2, len(spine) - 1, 2):
        x, y = spine[i]; d.line(sc([(x - 4, y), (x + 4, y)]), fill=GOLD, width=lw(0.8))
    x, y = spine[0]; d.line(sc([(x, y), (x, y - 12)]), fill=OL, width=lw(3)); d.line(sc([(x, y), (x, y - 12)]), fill=RB, width=lw(1.8))
    tx, ty = spine[-1]
    d.ellipse(sc([(tx - 4, ty), (tx + 4, ty + 8)]), fill=GOLD, outline=OL)
    for k in range(7): d.line(sc([(tx, ty + 6), (tx - 6 + k * 2, ty + 20)]), fill=GOLD, width=lw(1))
    return im


# ---------------- the bell-air goby
BG, BGD, BGL = (204, 160, 70, 255), (130, 96, 34, 255), (240, 210, 130, 255)


def goby_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(176 - t * 5.0, 118 + (t / 25) ** 2 * 4) for t in range(26)]
    top, bot, body = body_of(spine, [34, 38, 32, 26, 18, 12, 8], 0.2)
    tx, ty = spine[-1]
    fan(d, tx + 6, ty, 140, 220, 26, BG, BGD, 8)
    for x0, x1, h in ((136, 112, 16), (104, 66, 12)):   # the goby's two dorsals
        dor = [(x0, at(top, x0)[1] + 2), (x0 - 4, at(top, x0)[1] - h), (x1 + 4, at(top, x1)[1] - h * 0.7), (x1, at(top, x1)[1] + 2)]
        d.polygon(sc(dor), fill=BGL, outline=OL)
        for k in range(1, 4): d.line(sc([(x0 - (x0 - x1) * k / 4, at(top, x0 - (x0 - x1) * k / 4)[1]), (x0 - (x0 - x1) * k / 4 - 2, at(top, x0)[1] - h * 0.8)]), fill=BGD, width=lw(0.6))
    out = outlined(layer_poly(body, BG), 1.0)
    soft(out, body, [([(70, 92), (170, 112)], BGL[:3] + (180,)), ([(60, 128), (170, 146)], BGD[:3] + (130,))], 5)
    sp = new(); sd = ImageDraw.Draw(sp)
    for _ in range(40):   # flecks of gold, like the bells' brass
        x, y = rnd.uniform(64, 170), rnd.uniform(96, 136)
        sd.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=(255, 236, 160, 255))
    out.alpha_composite(clip_to(sp, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = max(top + bot, key=lambda q: q[0])
    eye(d, hx - 14, hy - 12, 6, iris=(20, 30, 40, 255))
    fan(d, 140, 128, 70, 150, 18, BGL, BGD, 10)
    bubble(d, hx + 8, hy + 2, 9)   # the bell's air, held in its mouth like a pearl
    d.arc(sc([(hx - 6, hy - 6), (hx + 4, hy + 8)]), 280, 80, fill=OL, width=lw(1.4))
    return im


def goby_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1): fan(d, cx + s * 12, 84, 180 if s < 0 else -40, 220 if s < 0 else 0, 22, BGL, BGD, 8)
    fan(d, cx, 166, 60, 120, 22, BG, BGD, 8)
    spine = [(cx, 46 + t * 4.8) for t in range(26)]
    tp, bt = nosed(spine, [26, 30, 26, 20, 14, 9, 6], 0.2)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, BG), 1.0)
    soft(out, body, [([(cx - 6, 50), (cx + 6, 150)], BGL[:3] + (150,))], 4)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): eye(d, cx + s * 9, 54, 5, iris=(20, 30, 40, 255))
    bubble(d, cx, 36, 9)
    return im


save_all('Fish_Pit_EggCowrie', cowrie_side(random.Random(6501)), cowrie_top(random.Random(6501)))
save_all('Fish_Pit_NightCookGurnard', gurnard_side(random.Random(6502)), gurnard_top(random.Random(6502)))
save_all('Fish_Pit_BookmarkPipefish', pipe_side(random.Random(6503)), pipe_top(random.Random(6503)))
save_all('Fish_Pit_BellAirGoby', goby_side(random.Random(6504)), goby_top(random.Random(6504)))
