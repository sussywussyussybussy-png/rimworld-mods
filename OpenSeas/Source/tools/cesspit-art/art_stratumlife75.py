# The stratum's new life, LXXV (PitStratumLifeLXXV.cs): four night creatures for the strata. The sunbather of the
# upside-down sea (an ocean sunfish lying flat on its side: a round silver disc as wide as a cartwheel, tall dorsal and
# anal fins, the scalloped clavus for a tail, a small beak mouth and one big eye; drawn the same from both sides and
# turned for the top view, since it lies on its side), the salt doctor of the salt cathedral (a little doctor fish,
# Garra: slim, white as rock salt with a rose stripe from eye to tail and a sucker disc of a mouth under the snout), the
# dreamfish of the wishing floor (a salema: oval, silver, gold stripes from nose to tail, a yellow eye) and the glass
# pleco of the upturned aquarium (an armoured suckermouth catfish: rows of brown bony plates, a pale bulldog face, a
# round sucker mouth with barbels, a tall sail of a dorsal fin and spined pectorals).
#   python art_stratumlife75.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def box_of(pts, pad=0):
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return [(min(xs) - pad, min(ys) - pad), (max(xs) + pad, max(ys) + pad)]


# ---------------- the sunbather
MO, MOD, MOL = (176, 186, 196, 255), (110, 118, 132, 255), (226, 232, 238, 255)


def sunbather(rnd):
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 118, 112
    # the tall dorsal fin up and the anal fin down, swept back
    for s in (-1, 1):
        fin = [(cx - 8, cy + s * 40), (cx - 30, cy + s * 96), (cx - 12, cy + s * 100), (cx + 14, cy + s * 42)]
        d.polygon(sc(fin), fill=MOD, outline=OL)
        d.line(sc([(cx - 2, cy + s * 44), (cx - 20, cy + s * 96)]), fill=MO, width=lw(2))
    # the clavus: the scalloped frill that is all it has of a tail
    for k in range(9):
        a = math.radians(130 + k * 12.5)
        x, y = cx + math.cos(a) * 52, cy + math.sin(a) * 50
        d.polygon(sc(blob(x + math.cos(a) * 6, y + math.sin(a) * 6, 9, 9, 16)), fill=MOD, outline=OL)
    body = blob(cx, cy, 58, 52, 60)
    out = outlined(layer_poly(body, MO), 1.0)
    soft(out, body, [([(cx - 50, cy - 50), (cx + 40, cy - 8)], MOL[:3] + (170,)), ([(cx - 40, cy + 16), (cx + 50, cy + 56)], MOD[:3] + (150,))], 8)
    sp = new(); sd = ImageDraw.Draw(sp)
    for _ in range(90):   # the rough skin, mottled pale
        x, y = rnd.uniform(cx - 56, cx + 56), rnd.uniform(cy - 50, cy + 50)
        r = rnd.uniform(1.5, 4)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([MOL, MOD])[:3] + (70,))
    for k in range(4):   # the faint bands across it
        x = cx + 30 - k * 22
        sd.line(sc([(x, cy - 50), (x - 6, cy + 50)]), fill=MOD[:3] + (60,), width=lw(5))
    out.alpha_composite(clip_to(sp.filter(ImageFilter.GaussianBlur(0.8 * S)), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the face: the gill slit, the small round beak mouth, the one big eye rolled up
    d.arc(sc([(cx + 14, cy - 8), (cx + 30, cy + 18)]), 280, 80, fill=MOD, width=lw(1.6))
    d.ellipse(sc([(cx + 52, cy + 2), (cx + 62, cy + 12)]), fill=MOD, outline=OL)
    d.line(sc([(cx + 54, cy + 7), (cx + 61, cy + 7)]), fill=(240, 236, 220, 255), width=lw(1.4))
    eye(d, cx + 38, cy - 12, 7.5, iris=(50, 60, 80, 255))
    d.arc(sc([(cx + 28, cy - 24), (cx + 48, cy - 2)]), 200, 340, fill=MOD, width=lw(1.2))
    # the little pectoral fin behind the gill
    d.polygon(sc([(cx + 12, cy + 8), (cx - 2, cy + 2), (cx + 2, cy + 16)]), fill=MOD, outline=OL)
    return im


# ---------------- the salt doctor
SD, SDD, SDL = (236, 232, 226, 255), (170, 162, 156, 255), (255, 254, 250, 255)
ROSE = (226, 130, 140, 255)


def doctor_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(184 - t * 6.6, 116 + 1.2 * math.sin(t / 4.0)) for t in range(22)]
    top, bot, body = body_of(spine, [22, 30, 30, 26, 20, 13, 8], 0.12)
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    tailfan(d, tx + 6, ty, 20, 26, SDD, SD, 9)
    d.polygon(sc([(130, at(top, 130)[1] + 2), (118, at(top, 118)[1] - 18), (98, at(top, 98)[1] - 4), (96, at(top, 96)[1] + 1)]), fill=SDD, outline=OL)
    d.polygon(sc([(80, at(bot, 80)[1] - 2), (70, at(bot, 70)[1] + 12), (58, at(bot, 58)[1] - 1)]), fill=SDD, outline=OL)
    d.polygon(sc([(120, at(bot, 120)[1] - 2), (108, at(bot, 108)[1] + 12), (98, at(bot, 98)[1] - 1)]), fill=SDD, outline=OL)
    out = outlined(layer_poly(body, SD), 1.0)
    soft(out, body, [(box_of(top, 2), SDD[:3] + (120,)), ([(60, 116), (180, 140)], SDL[:3] + (160,))], 4)
    st = new(); sd = ImageDraw.Draw(st)
    sd.line(sc([(p[0], p[1] + (at(bot, p[0])[1] - p[1]) * 0.42) for p in top[3:-2]]), fill=ROSE, width=lw(4.2))   # the rose stripe eye to tail
    for y in range(90, 140, 4):
        for x in range(50, 176, 5):
            sd.arc(sc([(x - 2.5 + (y % 8) / 2, y - 2.5), (x + 2.5 + (y % 8) / 2, y + 2.5)]), 200, 340, fill=SDD[:3] + (110,), width=lw(0.6))
    out.alpha_composite(clip_to(st, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    eye(d, hx - 12, hy - 5, 4, iris=(170, 60, 70, 255))
    # the sucker disc of a mouth under the snout, and two little barbels
    d.ellipse(sc([(hx - 12, hy + 6), (hx - 1, hy + 13)]), fill=(236, 190, 190, 255), outline=OL)
    d.ellipse(sc([(hx - 9, hy + 8), (hx - 4, hy + 11)]), fill=(150, 90, 96, 255))
    for k in (0, 1):
        d.line(sc([(hx - 2 - k * 4, hy + 6), (hx + 2 - k * 6, hy + 14)]), fill=OL, width=lw(1.0))
    d.polygon(sc([(hx - 26, hy + 4), (hx - 40, hy + 14), (hx - 30, hy + 2)]), fill=SDD, outline=OL)
    return im


def doctor_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx + 2 * math.sin(t / 4.0), 34 + t * 7.0) for t in range(22)]
    tx, ty = spine[-1]
    d.polygon(sc([(cx - 3, ty - 4), (cx - 16, ty + 20), (cx, ty + 10), (cx + 16, ty + 20), (cx + 3, ty - 4)]), fill=SDD, outline=OL)
    for s in (-1, 1): d.polygon(sc([(cx + s * 9, 66), (cx + s * 26, 82), (cx + s * 9, 82)]), fill=SDD, outline=OL)
    tp, bt = nosed(spine, [12, 16, 15, 12, 9, 6, 3], 0.14)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, SD), 1.0)
    st = new(); sd = ImageDraw.Draw(st)
    for s in (-1, 1): sd.line(sc([(p[0] + s * 9, p[1]) for p in spine[3:-3]]), fill=ROSE, width=lw(2.8))
    out.alpha_composite(clip_to(st, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): eye(d, cx + s * 9, 46, 3.0, iris=(170, 60, 70, 255))
    return im


# ---------------- the dreamfish
DF, DFD, DFL = (196, 204, 212, 255), (120, 130, 144, 255), (240, 244, 248, 255)
GOLD = (236, 196, 60, 255)


def dream_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(184 - t * 6.6, 114) for t in range(22)]
    top, bot, body = body_of(spine, [48, 66, 68, 58, 42, 24, 12], 0.14)
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    tailfan(d, tx + 8, ty, 28, 30, DFD, DF, 11)
    sp = [(150, at(top, 150)[1] + 2)]
    for k, x in enumerate(range(146, 70, -7)):
        sp.append((x - 2, at(top, x)[1] - (18 - abs(k - 4) * 1.2)))
        sp.append((x - 4, at(top, x - 4)[1] - (11 - abs(k - 4) * 0.8)))
    sp.append((68, at(top, 68)[1] + 1))
    d.polygon(sc(sp), fill=DFD, outline=OL)
    d.polygon(sc([(110, at(bot, 110)[1] - 1), (94, at(bot, 94)[1] + 16), (72, at(bot, 72)[1] - 1)]), fill=DFD, outline=OL)
    out = outlined(layer_poly(body, DF), 1.0)
    soft(out, body, [(box_of(top, 3), DFD[:3] + (130,)), ([(70, 118), (180, 150)], DFL[:3] + (180,))], 6)
    st = new(); sd = ImageDraw.Draw(st)
    for k in range(7):   # the gold stripes from nose to tail, following the body's curve
        f = (k + 0.7) / 7.6
        line = [(p[0], p[1] + (at(bot, p[0])[1] - p[1]) * f) for p in top[2:-1]]
        sd.line(sc(line), fill=GOLD, width=lw(2.4))
    for y in range(76, 156, 5):
        for x in range(40, 180, 6):
            sd.arc(sc([(x - 3 + (y % 10) / 2, y - 3), (x + 3 + (y % 10) / 2, y + 3)]), 200, 340, fill=DFD[:3] + (90,), width=lw(0.6))
    out.alpha_composite(clip_to(st, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.arc(sc([(hx - 40, hy - 26), (hx - 14, hy + 24)]), 280, 80, fill=DFD, width=lw(1.6))   # the gill cover
    eye(d, hx - 14, hy - 6, 6, iris=(236, 200, 40, 255))
    d.line(sc([(hx - 1, hy + 4), (hx - 10, hy + 6)]), fill=OL, width=lw(1.4))
    d.polygon(sc([(hx - 44, hy + 4), (hx - 62, hy + 16), (hx - 48, hy)]), fill=DFD, outline=OL)
    # the faint glow of the vision, round it
    g = new(); ImageDraw.Draw(g).ellipse(sc([(hx - 30, hy - 22), (hx + 2, hy + 10)]), fill=(255, 230, 140, 50))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(4 * S)))
    return im


def dream_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 30 + t * 7.2) for t in range(22)]
    tx, ty = spine[-1]
    d.polygon(sc([(cx - 3, ty - 4), (cx - 22, ty + 22), (cx, ty + 12), (cx + 22, ty + 22), (cx + 3, ty - 4)]), fill=DFD, outline=OL)
    for s in (-1, 1): d.polygon(sc([(cx + s * 16, 72), (cx + s * 36, 90), (cx + s * 16, 90)]), fill=DFD, outline=OL)
    tp, bt = nosed(spine, [16, 22, 22, 18, 13, 8, 3], 0.16)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, DF), 1.0)
    st = new(); sd = ImageDraw.Draw(st)
    for s in (-1, 1):
        for k in (6, 13):
            sd.line(sc([(p[0] + s * k, p[1]) for p in spine[2:-3]]), fill=GOLD, width=lw(2.0))
    sd.line(sc(spine[2:-3]), fill=DFD, width=lw(3))
    out.alpha_composite(clip_to(st, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): eye(d, cx + s * 12, 48, 3.8, iris=(236, 200, 40, 255))
    return im


# ---------------- the glass pleco
PL, PLD, PLL = (128, 96, 62, 255), (70, 50, 30, 255), (190, 160, 110, 255)
FACE = (200, 180, 150, 255)


def pleco_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(184 - t * 6.6, 120 + t * 0.4) for t in range(22)]
    top, bot, body = body_of(spine, [40, 46, 40, 30, 22, 14, 10], 0.16)
    # flatten the belly: the bottom line held straight
    bot = [(x, min(y, 146)) for x, y in bot]
    body = poly(top, bot)
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    tailfan(d, tx + 6, ty, 24, 26, PLD, PL, 9)
    # the sail: a tall dorsal fin with spotted membrane and a stout first spine
    sail = [(140, at(top, 140)[1] + 2), (136, at(top, 136)[1] - 44), (116, at(top, 116)[1] - 46), (92, at(top, 92)[1] - 30), (84, at(top, 84)[1] + 1)]
    d.polygon(sc(sail), fill=PL, outline=OL)
    sl = new(); sld = ImageDraw.Draw(sl)
    for k in range(7): sld.line(sc([(138 - k * 8, at(top, 138 - k * 8)[1]), (134 - k * 8, at(top, 134 - k * 8)[1] - 44 + k * 3)]), fill=PLD, width=lw(1.0))
    for _ in range(30):
        x, y = rnd.uniform(88, 138), rnd.uniform(at(top, 120)[1] - 44, at(top, 120)[1])
        sld.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=PLL)
    im.alpha_composite(clip_to(sl, sail))
    d = ImageDraw.Draw(im)
    d.line(sc([(140, at(top, 140)[1] + 2), (136, at(top, 136)[1] - 44)]), fill=PLD, width=lw(2.4))
    d.polygon(sc([(70, at(top, 70)[1] + 1), (64, at(top, 64)[1] - 10), (58, at(top, 58)[1] + 1)]), fill=PL, outline=OL)   # the little adipose fin
    out = outlined(layer_poly(body, PL), 1.0)
    soft(out, body, [(box_of(top, 2), PLD[:3] + (130,)), ([(60, 126), (180, 142)], PLL[:3] + (140,))], 4)
    # the rows of bony plates down the flank
    pl = new(); pd = ImageDraw.Draw(pl)
    for row in range(4):
        for x in range(46, 166, 9):
            yt, yb = at(top, x)[1], at(bot, x)[1]
            y0 = yt + (yb - yt) * row / 4.0; y1 = yt + (yb - yt) * (row + 1) / 4.0
            pd.polygon(sc([(x, y0), (x + 8, y0 + 1), (x + 7, y1), (x - 1, y1 - 1)]), outline=PLD, fill=None)
            pd.line(sc([(x + 1, y0 + 1.5), (x + 6, y0 + 2)]), fill=PLL[:3] + (180,), width=lw(0.8))
    for _ in range(50):
        x, y = rnd.uniform(46, 170), rnd.uniform(90, 140)
        pd.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=PLL[:3] + (200,))
    out.alpha_composite(clip_to(pl, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the pale bulldog face, the eye high, the spined pectoral, the sucker mouth under with its barbels
    face = [(hx - 30, at(top, hx - 30)[1] + 2), (hx - 2, hy - 6), (hx + 2, hy + 8), (hx - 12, 146), (hx - 34, 146)]
    d.polygon(sc(face), fill=FACE, outline=OL)
    for _ in range(14):
        x, y = rnd.uniform(hx - 28, hx - 4), rnd.uniform(hy - 10, 142)
        d.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=PLD)
    eye(d, hx - 18, at(top, hx - 18)[1] + 6, 4.2, iris=(60, 50, 40, 255))
    d.ellipse(sc([(hx - 20, 142), (hx - 2, 152)]), fill=(220, 190, 170, 255), outline=OL)
    d.ellipse(sc([(hx - 15, 145), (hx - 7, 149)]), fill=(110, 70, 60, 255))
    d.line(sc([(hx - 3, 146), (hx + 6, 152)]), fill=OL, width=lw(1.2))
    d.polygon(sc([(hx - 40, 136), (hx - 70, 156), (hx - 66, 160), (hx - 38, 142)]), fill=PL, outline=OL)
    d.line(sc([(hx - 40, 136), (hx - 70, 156)]), fill=PLD, width=lw(2.2))
    return im


def pleco_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 32 + t * 7.0) for t in range(22)]
    tx, ty = spine[-1]
    d.polygon(sc([(cx - 3, ty - 4), (cx - 18, ty + 20), (cx, ty + 12), (cx + 18, ty + 20), (cx + 3, ty - 4)]), fill=PLD, outline=OL)
    # the spined pectorals spread wide, and the pelvics
    for s in (-1, 1):
        d.polygon(sc([(cx + s * 16, 66), (cx + s * 46, 96), (cx + s * 40, 102), (cx + s * 14, 82)]), fill=PL, outline=OL)
        d.line(sc([(cx + s * 16, 66), (cx + s * 46, 96)]), fill=PLD, width=lw(2.4))
        d.polygon(sc([(cx + s * 12, 112), (cx + s * 30, 132), (cx + s * 10, 128)]), fill=PL, outline=OL)
    tp, bt = nosed(spine, [28, 30, 24, 17, 12, 8, 5], 0.1)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, PL), 1.0)
    pl = new(); pd = ImageDraw.Draw(pl)
    for y in range(70, 186, 8):
        for s in (-1, 1):
            pd.line(sc([(cx + s * 2, y), (cx + s * 28, y + 3)]), fill=PLD, width=lw(0.9))
    for _ in range(60):
        x, y = rnd.uniform(cx - 28, cx + 28), rnd.uniform(36, 180)
        pd.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=PLL[:3] + (220,))
    pd.polygon(sc([(cx - 2, 74), (cx + 2, 74), (cx + 2, 124), (cx - 2, 124)]), fill=PLD)   # the sail seen edge-on
    out.alpha_composite(clip_to(pl, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): eye(d, cx + s * 14, 54, 3.6, iris=(60, 50, 40, 255))
    return im


sun = outlined(sunbather(random.Random(7501)), 0.6)
save_all('Fish_Pit_Sunbather', sun, sun.rotate(90))
save_all('Fish_Pit_SaltDoctor', outlined(doctor_side(random.Random(7503)), 0.6), outlined(doctor_top(random.Random(7504)), 0.6))
save_all('Fish_Pit_Dreamfish', outlined(dream_side(random.Random(7505)), 0.6), outlined(dream_top(random.Random(7506)), 0.6))
save_all('Fish_Pit_GlassPleco', outlined(pleco_side(random.Random(7507)), 0.6), outlined(pleco_top(random.Random(7508)), 0.6))
