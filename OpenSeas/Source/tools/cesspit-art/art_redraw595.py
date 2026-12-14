# Redraw 595 (14 Dec): four more of the dullest creatures in the roster, one of them a land bird made into a sea beast.
#   Fangtooth       the pressing dark's fangtooth: was a brown fish with a grid on its face. Now the fangtooth as it is,
#                   mostly head: a short deep body, a great head of ridged bony plates pitted with sensory pores, a tiny
#                   pale eye, the jaws hung open on a row of fangs and the two great lower fangs standing up outside
#                   the snout, chocolate black with a violet sheen, little clear fins.
#   FlashlightFish  the drowned theatre's flashlight fish: was a plain dark oval. Now the spotlight hand: a deep dark
#                   body edged in gilt scale lines, a fringe of red velvet along the dorsal and anal fins like a stage
#                   curtain, and under the eye the great bean of its lamp with a black shutter half drawn, a soft cone
#                   of light thrown forward out of it.
#   NightPorter     the lost property office's night porter triggerfish: was a navy fish with two yellow lines. Now a
#                   triggerfish in uniform: deep navy with gold frogging across its flanks, a red band round the head
#                   like a cap's, a row of brass buttons, the first dorsal spine cocked up like a cap's peak, a beak of
#                   teeth set in a scowl, and a lunate lyre tail tipped gold.
#   BrokerShark     the pawnshop's broker shark: was a skua sitting on the water. Now a skua shark: a shark's body,
#                   tail and dorsal, the skua's hooked black bill on the shark's snout and its cold eye, the forequarters
#                   mottled dark brown in a pattern of feathers, the pectorals grown long like wings with feathered
#                   rays and the skua's white flash, and three gold spots on its flank like a pawnbroker's sign.
#   python art_redraw595.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def box_of(pts, pad=0):
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return [(min(xs) - pad, min(ys) - pad), (max(xs) + pad, max(ys) + pad)]


def under(im, box, col, blur):
    g = new(); ImageDraw.Draw(g).ellipse(sc(box), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))


def fin(im, pts, col, rays=None, ray_col=None, n=6):
    """A translucent fin: drawn on its own layer so its alpha holds, with rays fanning from rays[0] to the points of rays[1]."""
    f = new(); fd = ImageDraw.Draw(f)
    fd.polygon(sc(pts), fill=col, outline=OL)
    if rays:
        o, ends = rays
        for k in range(n):
            t = k / float(n - 1)
            e = ends[0][0] + (ends[1][0] - ends[0][0]) * t, ends[0][1] + (ends[1][1] - ends[0][1]) * t
            fd.line(sc([o, e]), fill=ray_col, width=lw(0.6))
    im.alpha_composite(f)


# ---------------- the fangtooth
FT, FTD, FTL = (58, 40, 44, 255), (26, 16, 22, 255), (110, 80, 110, 255)
FANG = (240, 232, 214, 255)


def fang_side():
    rnd = random.Random(5951)
    im = new(); d = ImageDraw.Draw(im)
    spine = [(186 - t * 7.0, 112 + 6 * (t / 20.0)) for t in range(21)]
    top, bot, body = body_of(spine, [70, 96, 98, 90, 74, 56, 40, 26, 16], 0.12)
    tx, ty = spine[-1]
    tailfan(d, tx + 4, ty, 18, 26, (70, 50, 56, 220), FTL, 10)
    fin(im, [at(top, 96), (84, at(top, 84)[1] - 18), (66, at(top, 66)[1] - 12), at(top, 62)], (90, 64, 80, 170), ((92, at(top, 92)[1]), [(84, at(top, 84)[1] - 16), (64, at(top, 64)[1] - 10)]), FTL)
    fin(im, [at(bot, 92), (82, at(bot, 82)[1] + 14), (64, at(bot, 64)[1] + 10), at(bot, 60)], (90, 64, 80, 170), ((90, at(bot, 90)[1]), [(80, at(bot, 80)[1] + 12), (62, at(bot, 62)[1] + 8)]), FTL)
    out = outlined(layer_poly(body, FT), 1.0)
    soft(out, body, [(box_of(top, 10), FTD[:3] + (170,)), ([(110, 70), (180, 100)], FTL[:3] + (120,))], 6)
    g = new(); gd = ImageDraw.Draw(g)
    # the head's bony plates: ridges curving back over the skull and down the cheek, pitted with pores
    for k in range(5):
        gd.arc(sc([(118 + k * 4, 64 + k * 6), (196 - k * 2, 150 - k * 4)]), 200, 330, fill=FTD[:3] + (230,), width=lw(1.6))
        gd.arc(sc([(118 + k * 4, 64 + k * 6), (196 - k * 2, 150 - k * 4)]), 205, 320, fill=FTL[:3] + (160,), width=lw(0.6))
    for _ in range(46):
        x, y = rnd.uniform(126, 186), rnd.uniform(70, 140)
        r = rnd.uniform(1.0, 2.2)
        gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(14, 8, 12, 220))
        gd.ellipse(sc([(x - r * 0.4 - 0.6, y - r * 0.4 - 0.6), (x - r * 0.4 + 0.2, y - r * 0.4 + 0.2)]), fill=FTL[:3] + (200,))
    # tiny rough scales over the body
    for _ in range(160):
        x = rnd.uniform(56, 124); y = rnd.uniform(at(top, x)[1] + 2, at(bot, x)[1] - 2)
        gd.arc(sc([(x - 2, y - 1.6), (x + 2, y + 1.6)]), 200, 340, fill=FTD[:3] + (200,), width=lw(0.5))
    out.alpha_composite(clip_to(g, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = spine[0]
    # the open jaws: the mouth a dark wedge, the fangs
    mouth = [(hx + 6, hy - 4), (hx - 36, hy + 6), (hx - 40, hy + 14), (hx + 4, hy + 30)]
    d.polygon(sc(mouth), fill=(70, 14, 24, 255), outline=OL)
    d.polygon(sc([(hx + 4, hy + 26), (hx - 38, hy + 14), (hx - 30, hy + 34), (hx + 2, hy + 40)]), fill=FT, outline=OL)   # the lower jaw
    for k in range(6):   # upper fangs hanging
        x = hx + 2 - k * 7
        L = 10 + (6 if k in (1, 3) else 0)
        d.polygon(sc([(x - 2, hy - 2 + k * 1.6), (x + 2, hy - 2 + k * 1.6), (x, hy - 2 + k * 1.6 + L)]), fill=FANG, outline=OL)
    for k in range(5):   # lower fangs
        x = hx - 4 - k * 7
        d.polygon(sc([(x - 2, hy + 28 - k * 2.4), (x + 2, hy + 28 - k * 2.4), (x, hy + 18 - k * 2.4)]), fill=FANG, outline=OL)
    for x in (hx + 1, hx - 14):   # the two great lower fangs standing up outside the snout
        d.polygon(sc([(x - 3.4, hy + 30), (x + 2.6, hy + 30), (x + 1, hy - 18)]), fill=FANG, outline=OL)
        d.line(sc([(x - 1, hy + 26), (x + 0.4, hy - 10)]), fill=(255, 255, 250, 255), width=lw(0.6))
    eye(d, hx - 22, hy - 20, 3.2, iris=(200, 210, 220, 255))
    d.arc(sc([(hx - 60, hy - 34), (hx - 6, hy + 40)]), 330, 40, fill=FTD, width=lw(1.6))   # the gill cover
    fin(im, [(hx - 50, hy + 10), (hx - 72, hy + 20), (hx - 68, hy + 28), (hx - 50, hy + 18)], (110, 80, 100, 160), ((hx - 50, hy + 14), [(hx - 72, hy + 20), (hx - 68, hy + 28)]), FTL, 5)
    return im


def fang_top():
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 30 + t * 7.0) for t in range(21)]
    tx, ty = spine[-1]
    d.polygon(sc([(tx - 3, ty - 8), (tx - 14, ty + 16), (tx, ty + 8), (tx + 14, ty + 16), (tx + 3, ty - 8)]), fill=(70, 50, 56, 220), outline=OL)
    for s in (-1, 1):
        fin(im, [(cx + s * 16, 80), (cx + s * 34, 90), (cx + s * 30, 98), (cx + s * 14, 90)], (110, 80, 100, 160))
    tp, bt = nosed(spine, [34, 42, 40, 30, 22, 16, 11, 7, 5], 0.2)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, FT), 1.0)
    soft(out, body, [([(cx - 6, 30), (cx + 6, 170)], FTD[:3] + (200,))], 4)
    rnd = random.Random(5952)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(4):
        gd.arc(sc([(cx - 30 + k * 4, 26 + k * 3), (cx + 30 - k * 4, 100 - k * 3)]), 200, 340, fill=FTD[:3] + (230,), width=lw(1.4))
    for _ in range(30):
        x, y = cx + rnd.uniform(-24, 24), rnd.uniform(34, 80)
        gd.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=(14, 8, 12, 220))
    out.alpha_composite(clip_to(g, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        d.polygon(sc([(cx + s * 6 - 2, 30), (cx + s * 6 + 2, 30), (cx + s * 7, 12)]), fill=FANG, outline=OL)
        eye(d, cx + s * 18, 44, 2.6, iris=(200, 210, 220, 255))
    return im


# ---------------- the flashlight fish
FL, FLD, FLL = (34, 34, 56, 255), (14, 14, 26, 255), (80, 84, 120, 255)
GILT, VEL, VELL = (214, 176, 80, 255), (150, 20, 34, 255), (210, 60, 70, 255)
LAMP = (190, 250, 255, 255)


def flash_side():
    rnd = random.Random(5953)
    im = new(); d = ImageDraw.Draw(im)
    spine = [(176 - t * 6.6, 112) for t in range(21)]
    top, bot, body = body_of(spine, [40, 66, 76, 76, 70, 58, 42, 26, 14], 0.16)
    tx, ty = spine[-1]
    # the forked tail, velvet-edged
    tl = [(tx + 6, ty - 8), (tx - 20, ty - 34), (tx - 28, ty - 32), (tx - 12, ty), (tx - 28, ty + 32), (tx - 20, ty + 34), (tx + 6, ty + 8)]
    d.polygon(sc(tl), fill=FLD, outline=OL)
    d.line(sc([(tx - 20, ty - 34), (tx - 28, ty - 32), (tx - 12, ty), (tx - 28, ty + 32), (tx - 20, ty + 34)]), fill=VELL, width=lw(1.6))
    # the dorsal and anal fins: red velvet fringes hanging in folds like a curtain
    for edge, sgn in ((top, -1), (bot, 1)):
        pts = []
        for x in range(150, 60, -5):
            px, py = at(edge, x)
            pts.append((px, py + sgn * (16 + 3 * math.sin(x * 0.6))))
        poly_ = [at(edge, 152)] + pts + [at(edge, 58)]
        d.polygon(sc(poly_), fill=VEL, outline=OL)
        for x in range(146, 64, -10):
            px, py = at(edge, x)
            d.line(sc([(px, py), (px - 1, py + sgn * 14)]), fill=(100, 10, 22, 255), width=lw(1.2))
            d.line(sc([(px - 3, py), (px - 4, py + sgn * 13)]), fill=VELL, width=lw(0.6))
        d.line(sc(pts), fill=GILT, width=lw(1.0))
    out = outlined(layer_poly(body, FL), 1.0)
    soft(out, body, [(box_of(top, 8), FLD[:3] + (160,)), ([(80, 120), (170, 150)], FLL[:3] + (110,))], 6)
    g = new(); gd = ImageDraw.Draw(g)
    for i in range(-14, 24):   # the gilt scale net
        for j in range(0, 12):
            x, y = 40 + i * 7 + (j % 2) * 3.5, 64 + j * 7
            gd.arc(sc([(x - 4, y - 3), (x + 4, y + 3)]), 30, 150, fill=GILT[:3] + (110,), width=lw(0.6))
    out.alpha_composite(clip_to(g, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = spine[0]
    # the beam thrown forward out of the lamp, then the lamp: a bean under the eye, the black shutter half drawn
    d.ellipse(sc([(hx - 24, hy - 1), (hx - 2, hy + 13)]), fill=LAMP, outline=OL)
    d.chord(sc([(hx - 24, hy - 1), (hx - 2, hy + 13)]), 160, 340, fill=(10, 10, 16, 255), outline=OL)   # the shutter
    d.ellipse(sc([(hx - 12, hy + 6), (hx - 6, hy + 10)]), fill=(255, 255, 255, 255))
    eye(d, hx - 14, hy - 12, 5.4, iris=(160, 220, 230, 255))
    d.line(sc([(hx, hy - 2), (hx + 4, hy - 3)]), fill=OL, width=lw(1.4))
    d.arc(sc([(hx - 40, hy - 30), (hx - 8, hy + 26)]), 300, 60, fill=GILT, width=lw(1.2))   # the gill cover, gilt
    fin(im, [(124, 118), (100, 126), (104, 134), (124, 124)], (90, 90, 130, 150))
    return im


def flash_side_glow():
    hx, hy = 176, 112
    g = new()
    ImageDraw.Draw(g).polygon(sc([(hx - 12, hy + 6), (hx + 44, hy - 14), (hx + 44, hy + 30)]), fill=(200, 252, 255, 90))
    g = g.filter(ImageFilter.GaussianBlur(3 * S))
    under(g, [(hx - 28, hy - 6), (hx + 4, hy + 20)], (170, 250, 255, 110), 3)
    return g


def flash_top():
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 26 + t * 7.4) for t in range(21)]
    tx, ty = spine[-1]
    d.polygon(sc([(tx - 3, ty - 6), (tx - 14, ty + 22), (tx, ty + 10), (tx + 14, ty + 22), (tx + 3, ty - 6)]), fill=FLD, outline=OL)
    d.line(sc([(tx - 14, ty + 22), (tx, ty + 10), (tx + 14, ty + 22)]), fill=VELL, width=lw(1.4))
    for s in (-1, 1):
        fin(im, [(cx + s * 12, 60), (cx + s * 30, 72), (cx + s * 26, 78), (cx + s * 12, 70)], (90, 90, 130, 150))
    tp, bt = nosed(spine, [14, 22, 26, 26, 22, 18, 12, 8, 5], 0.16)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, FL), 1.0)
    soft(out, body, [([(cx - 4, 30), (cx + 4, 170)], FLD[:3] + (200,))], 3)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc([(cx, 56), (cx, 150)]), fill=VEL, width=lw(3.2))
    d.line(sc([(cx, 56), (cx, 150)]), fill=GILT, width=lw(0.8))
    for s in (-1, 1):
        d.ellipse(sc([(cx + s * 11 - 4, 32), (cx + s * 11 + 4, 44)]), fill=LAMP, outline=OL)
        eye(d, cx + s * 9, 50, 3.2, iris=(160, 220, 230, 255))
    return im


def flash_top_glow():
    cx = 112
    g = new()
    ImageDraw.Draw(g).polygon(sc([(cx - 10, 30), (cx - 26, 2), (cx + 26, 2), (cx + 10, 30)]), fill=(200, 252, 255, 90))
    g = g.filter(ImageFilter.GaussianBlur(3 * S))
    for s_ in (-1, 1): under(g, [(cx + s_ * 11 - 7, 28), (cx + s_ * 11 + 7, 48)], (170, 250, 255, 110), 2)
    return g


# ---------------- the night porter triggerfish
NP, NPD, NPL = (30, 40, 86, 255), (14, 18, 44, 255), (70, 90, 150, 255)
BRAID, BRASS, CAP = (232, 190, 70, 255), (250, 214, 110, 255), (190, 30, 40, 255)


def porter_side():
    rnd = random.Random(5955)
    im = new(); d = ImageDraw.Draw(im)
    spine = [(180 - t * 6.4, 114) for t in range(21)]
    top, bot, body = body_of(spine, [40, 70, 84, 86, 80, 64, 44, 26, 14], 0.22)
    tx, ty = spine[-1]
    # the lunate lyre tail, tips gold
    tl = [(tx + 6, ty - 8), (tx - 12, ty - 30), (tx - 30, ty - 40), (tx - 18, ty - 20), (tx - 14, ty), (tx - 18, ty + 20), (tx - 30, ty + 40), (tx - 12, ty + 30), (tx + 6, ty + 8)]
    d.polygon(sc(tl), fill=NPD, outline=OL)
    for p_ in ((tx - 30, ty - 40), (tx - 30, ty + 40)):
        d.ellipse(sc([(p_[0] - 3, p_[1] - 3), (p_[0] + 3, p_[1] + 3)]), fill=BRAID, outline=OL)
    # the soft dorsal and anal fins, mirror-image, behind
    for edge, sgn in ((top, -1), (bot, 1)):
        pts = [at(edge, 110), (100, at(edge, 100)[1] + sgn * 22), (70, at(edge, 70)[1] + sgn * 14), at(edge, 62)]
        fin(im, pts, NPL[:3] + (200,), ((106, at(edge, 106)[1]), [(98, at(edge, 98)[1] + sgn * 20), (68, at(edge, 68)[1] + sgn * 12)]), NPD, 7)
    # the cocked first dorsal spine: the cap's peak
    sx, sy = at(top, 140)
    d.polygon(sc([(sx + 4, sy + 2), (sx - 4, sy - 30), (sx - 10, sy - 28), (sx - 6, sy + 2)]), fill=NPD, outline=OL)
    d.line(sc([(sx - 4, sy - 30), (sx - 8, sy - 6)]), fill=BRAID, width=lw(0.8))
    out = outlined(layer_poly(body, NP), 1.0)
    soft(out, body, [(box_of(top, 8), NPD[:3] + (160,)), ([(80, 130), (180, 160)], NPL[:3] + (130,))], 6)
    g = new(); gd = ImageDraw.Draw(g)
    # the red cap band round the head
    gd.polygon(sc([(148, 50), (160, 50), (172, 180), (158, 180)]), fill=CAP)
    gd.line(sc([(148, 50), (158, 180)]), fill=BRAID, width=lw(1.0))
    gd.line(sc([(160, 50), (172, 180)]), fill=BRAID, width=lw(1.0))
    # the gold frogging: loops of braid across the flank, button to button
    for k in range(5):
        y = 96 + k * 9
        x0, x1 = 92, 140
        gd.line(sc([(x0, y), (x1, y)]), fill=BRAID, width=lw(1.4))
        gd.arc(sc([(x0 - 7, y - 4), (x0 + 1, y + 4)]), 90, 270, fill=BRAID, width=lw(1.2))
        gd.arc(sc([(x1 - 1, y - 4), (x1 + 7, y + 4)]), 270, 450, fill=BRAID, width=lw(1.2))
    # a scale net, faint
    for i in range(-14, 26):
        gd.line(sc([(40 + i * 8, 60), (40 + i * 8 + 50, 170)]), fill=NPD[:3] + (80,), width=lw(0.6))
    out.alpha_composite(clip_to(g, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for k in range(5):   # the brass buttons
        x, y = 116, 96 + k * 9
        d.ellipse(sc([(x - 2.6, y - 2.6), (x + 2.6, y + 2.6)]), fill=BRASS, outline=OL)
        d.ellipse(sc([(x - 1.2, y - 1.8), (x - 0.2, y - 0.8)]), fill=(255, 250, 220, 255))
    hx, hy = spine[0]
    # the beak and scowl
    d.polygon(sc([(hx + 2, hy - 4), (hx + 10, hy), (hx + 2, hy + 6)]), fill=(230, 220, 200, 255), outline=OL)
    for k in range(3): d.line(sc([(hx + 3 + k * 2, hy - 2), (hx + 3 + k * 2, hy + 4)]), fill=OL, width=lw(0.5))
    d.line(sc([(hx - 24, hy - 26), (hx - 10, hy - 22)]), fill=NPD, width=lw(2.0))   # the brow, scowling
    eye(d, hx - 18, hy - 18, 5.0, iris=(250, 200, 60, 255))
    fin(im, [(150, 122), (134, 126), (136, 136), (150, 128)], NPL[:3] + (180,))
    return im


def porter_top():
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 26 + t * 7.4) for t in range(21)]
    tx, ty = spine[-1]
    d.polygon(sc([(tx - 3, ty - 6), (tx - 18, ty + 22), (tx, ty + 12), (tx + 18, ty + 22), (tx + 3, ty - 6)]), fill=NPD, outline=OL)
    for s in (-1, 1):
        d.ellipse(sc([(cx + s * 18 - 3, ty + 19), (cx + s * 18 + 3, ty + 25)]), fill=BRAID, outline=OL)
        fin(im, [(cx + s * 12, 60), (cx + s * 28, 70), (cx + s * 24, 78), (cx + s * 12, 70)], NPL[:3] + (180,))
    tp, bt = nosed(spine, [12, 20, 24, 24, 22, 16, 11, 7, 5], 0.2)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, NP), 1.0)
    soft(out, body, [([(cx - 4, 30), (cx + 4, 170)], NPD[:3] + (200,))], 3)
    g = new(); gd = ImageDraw.Draw(g)
    gd.rectangle(sc([(cx - 40, 46), (cx + 40, 54)]), fill=CAP)
    for k in range(5):
        y = 76 + k * 12
        gd.line(sc([(cx - 20, y), (cx + 20, y)]), fill=BRAID, width=lw(1.4))
    out.alpha_composite(clip_to(g, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for k in range(5):
        d.ellipse(sc([(cx - 2.4, 76 + k * 12 - 2.4), (cx + 2.4, 76 + k * 12 + 2.4)]), fill=BRASS, outline=OL)
    d.polygon(sc([(cx - 5, 64), (cx + 5, 64), (cx, 40)]), fill=NPD, outline=OL)   # the cocked spine
    for s in (-1, 1): eye(d, cx + s * 11, 40, 3.2, iris=(250, 200, 60, 255))
    return im


# ---------------- the broker shark (skua shark)
BR, BRD, BRL = (104, 80, 60, 255), (56, 40, 30, 255), (160, 132, 104, 255)
BELLY, BILL, GOLD = (210, 196, 176, 255), (24, 22, 24, 255), (236, 196, 70, 255)


def feathers(out, body, rnd, box, n=180):
    g = new(); gd = ImageDraw.Draw(g)
    for _ in range(n):
        x, y = rnd.uniform(box[0][0], box[1][0]), rnd.uniform(box[0][1], box[1][1])
        w = rnd.uniform(3, 5)
        gd.chord(sc([(x - w, y - w * 0.8), (x + w, y + w * 0.8)]), 0, 180, fill=rnd.choice([BRD, (80, 60, 44, 255), BR]), outline=BRD[:3] + (200,))
        gd.arc(sc([(x - w * 0.8, y - w * 0.6), (x + w * 0.8, y + w * 0.6)]), 20, 160, fill=BRL[:3] + (160,), width=lw(0.5))
    out.alpha_composite(clip_to(g, body))


def skua_side():
    rnd = random.Random(5957)
    im = new(); d = ImageDraw.Draw(im)
    spine = [(186 - t * 8.0, 114 + 3 * math.sin(t / 4.0)) for t in range(21)]
    top, bot, body = body_of(spine, [26, 40, 44, 42, 36, 28, 20, 13, 8], 0.2)
    tx, ty = spine[-1]
    # the shark's heterocercal tail, the upper lobe long
    d.polygon(sc([(tx + 6, ty - 4), (tx - 10, ty - 44), (tx - 18, ty - 46), (tx - 10, ty - 10), (tx - 16, ty + 22), (tx - 8, ty + 22), (tx + 6, ty + 5)]), fill=BRD, outline=OL)
    # the far wing-pectoral first
    d.polygon(sc([(132, 120), (92, 150), (80, 158), (96, 156), (128, 132)]), fill=BRD, outline=OL)
    out = outlined(layer_poly(body, BR), 1.0)
    soft(out, body, [([(40, 116), (190, 140)], BELLY[:3] + (230,)), (box_of(top, 6), BRD[:3] + (170,))], 4)
    feathers(out, body, rnd, [(118, 80), (176, 116)])
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(3):   # the pawnbroker's three gold balls
        x, y = 92 + (k % 2) * 8, 104 + k * 6 - (k == 2) * 12
        gd.ellipse(sc([(x - 3.6, y - 3.6), (x + 3.6, y + 3.6)]), fill=GOLD, outline=OL)
        gd.ellipse(sc([(x - 2, y - 2.4), (x - 0.6, y - 1)]), fill=(255, 246, 200, 255))
    for k in range(5):   # gill slits
        x = 140 - k * 4
        gd.line(sc([(x, at(top, x)[1] + 12), (x - 2, at(bot, x)[1] - 10)]), fill=BRD[:3] + (220,), width=lw(1.0))
    out.alpha_composite(clip_to(g, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the dorsal
    d.polygon(sc([at(top, 118), (104, at(top, 104)[1] - 26), (96, at(top, 96)[1] - 26), (92, at(top, 92)[1] + 2)]), fill=BRD, outline=OL)
    d.polygon(sc([at(top, 58), (52, at(top, 52)[1] - 8), at(top, 48)]), fill=BRD, outline=OL)
    # the near wing-pectoral: long, feathered rays, the skua's white flash near its tip
    wing = [(136, 124), (112, 140), (84, 168), (70, 180), (86, 178), (104, 166), (130, 140)]
    d.polygon(sc(wing), fill=BR, outline=OL)
    for k in range(8):
        t = k / 7.0
        e = (70 + 34 * t, 180 - 14 * t)
        d.line(sc([(134, 128), e]), fill=BRD, width=lw(0.8))
    d.polygon(sc([(94, 162), (84, 170), (90, 172), (100, 164)]), fill=(246, 242, 232, 255), outline=OL)
    hx, hy = spine[0]
    # the skua's hooked bill on the shark's snout
    d.polygon(sc([(hx - 6, hy - 4), (hx + 12, hy - 2), (hx + 18, hy + 2), (hx + 14, hy + 8), (hx + 12, hy + 3), (hx - 6, hy + 4)]), fill=BILL, outline=OL)
    d.line(sc([(hx - 4, hy + 1), (hx + 12, hy + 2)]), fill=(80, 76, 80, 255), width=lw(0.6))
    d.line(sc([(hx - 10, hy + 8), (hx - 30, hy + 10)]), fill=OL, width=lw(1.2))   # the shark's mouth line under it
    d.ellipse(sc([(hx - 20, hy - 12), (hx - 10, hy - 2)]), fill=(240, 236, 226, 255), outline=OL)   # the white eye-ring
    eye(d, hx - 15, hy - 7, 3.4, iris=(30, 30, 34, 255))
    d.line(sc([(hx - 22, hy - 13), (hx - 9, hy - 11)]), fill=BRD, width=lw(1.6))   # the cold brow
    return im


def skua_top():
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx + 2 * math.sin(t / 4.0), 22 + t * 8.0) for t in range(21)]
    tx, ty = spine[-1]
    d.polygon(sc([(tx - 3, ty - 6), (tx - 6, ty + 26), (tx, ty + 18), (tx + 14, ty + 30), (tx + 3, ty - 6)]), fill=BRD, outline=OL)
    rnd = random.Random(5958)
    for s in (-1, 1):   # the wing-pectorals spread
        wing = [(cx + s * 10, 58), (cx + s * 50, 92), (cx + s * 70, 110), (cx + s * 62, 114), (cx + s * 40, 102), (cx + s * 10, 76)]
        d.polygon(sc(wing), fill=BR, outline=OL)
        for k in range(7):
            t = k / 6.0
            d.line(sc([(cx + s * 12, 64), (cx + s * (70 - 30 * t), 110 - 8 * t)]), fill=BRD, width=lw(0.8))
        d.polygon(sc([(cx + s * 54, 100), (cx + s * 64, 108), (cx + s * 58, 110), (cx + s * 50, 104)]), fill=(246, 242, 232, 255), outline=OL)
    tp, bt = nosed(spine, [12, 18, 20, 19, 16, 12, 9, 6, 4], 0.22)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, BR), 1.0)
    soft(out, body, [([(cx - 4, 30), (cx + 4, 180)], BRD[:3] + (200,))], 3)
    feathers(out, body, rnd, [(cx - 20, 30), (cx + 20, 80)], 80)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 3, 80), (cx + 3, 80), (cx + 2, 110), (cx - 2, 110)]), fill=BRD, outline=OL)   # the dorsal, from above
    d.polygon(sc([(cx - 4, 24), (cx + 4, 24), (cx + 2, 10), (cx, 6), (cx - 2, 10)]), fill=BILL, outline=OL)   # the bill
    for s in (-1, 1):
        d.ellipse(sc([(cx + s * 8 - 3, 28), (cx + s * 8 + 3, 34)]), fill=(240, 236, 226, 255), outline=OL)
        eye(d, cx + s * 8, 31, 1.8, iris=(30, 30, 34, 255))
    return im


save_all('Fish_Pit_Fangtooth', outlined(fang_side(), 0.6), outlined(fang_top(), 0.6))
fe, fn = outlined(flash_side(), 0.6), outlined(flash_top(), 0.6)
fe.alpha_composite(flash_side_glow()); fn.alpha_composite(flash_top_glow())   # the light after the outline, or it goes dark
save_all('Fish_Pit_FlashlightFish', fe, fn)
save_all('Fish_Pit_NightPorter', outlined(porter_side(), 0.6), outlined(porter_top(), 0.6))
save_all('Fish_Pit_BrokerShark', outlined(skua_side(), 0.6), outlined(skua_top(), 0.6))
