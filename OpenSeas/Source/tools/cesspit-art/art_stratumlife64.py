# The stratum's new life, LXIV (PitStratumLifeLXIV.cs): four night creatures for four drowned places that had only four
# by night. The peel flounder of the drowned bakery (a flounder shaped and coloured like a baker's wooden peel, pale
# wood with oven char on it and a dusting of flour, its tail drawn out long like the peel's handle, both eyes on top),
# the wick-trimmer shrimp of the drowned lighthouse (a glass-clear shrimp with a lit wick burning inside its head and two
# claws shaped like wick scissors), the night-rounds cardinalfish of the drowned cottage hospital (a red cardinalfish
# with the great eye of a night fish, a white band over its head like a nurse's cap, and a little lamp glowing under its
# chin) and the cooper wrasse of the drowned brewery (a deep barrel of a wrasse, oak-brown in staves, two iron-grey
# hoops round it with rivets in them, a mallet of a mouth).
#   python art_stratumlife64.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def glow(im, pts, col, r, blur=4):
    g = new(); gd = ImageDraw.Draw(g)
    for (x, y) in pts: gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))


# ---------------- the peel flounder
PW, PWD, PWL = (214, 176, 120, 255), (150, 110, 64, 255), (238, 212, 164, 255)
CHAR = (70, 44, 26, 255)


def peel(rnd, top):
    im = new(); d = ImageDraw.Draw(im)
    # the flat oval body, head to the right, the tail drawn out long to the left like the peel's handle
    cx, cy = 132, 112
    outline = []
    for k in range(40):
        a = k / 40.0 * 2 * math.pi
        rx, ry = 52, 40 if top else 36
        outline.append((cx + math.cos(a) * rx * (1.06 if math.cos(a) > 0 else 1.0), cy + math.sin(a) * ry))
    fin = []
    for k in range(40):
        a = k / 40.0 * 2 * math.pi
        if abs(math.cos(a)) > 0.93: continue
        fin.append((cx + math.cos(a) * 60, cy + math.sin(a) * (49 if top else 45)))
    d.polygon(sc(fin), fill=PWL, outline=OL)
    for k in range(0, len(fin), 2): d.line(sc([(cx + (fin[k][0] - cx) * 0.8, cy + (fin[k][1] - cy) * 0.8), fin[k]]), fill=PWD, width=lw(0.6))
    # the handle: a long tail stalk ending in a little tail fin
    d.polygon(sc([(84, 104), (34, 106), (34, 118), (84, 120)]), fill=PW, outline=OL)
    d.line(sc([(84, 110), (36, 112)]), fill=PWD, width=lw(0.8))
    fan(d, 36, 112, 150, 210, 18, PWL, PWD, 8)
    body = outline
    out = outlined(layer_poly(body, PW), 1.0)
    gr = new(); gd = ImageDraw.Draw(gr)
    for k in range(9): gd.line(sc([(84, 82 + k * 7), (186, 80 + k * 7 + rnd.uniform(-1, 1))]), fill=PWD, width=lw(0.8))   # the wood grain
    for _ in range(6):   # oven char
        x, y = rnd.uniform(96, 170), rnd.uniform(88, 136); r = rnd.uniform(4, 9)
        gd.ellipse(sc([(x - r, y - r * 0.6), (x + r, y + r * 0.6)]), fill=CHAR[:3] + (150,))
    out.alpha_composite(clip_to(gr.filter(ImageFilter.GaussianBlur(0.8 * S)), body))
    fl = new(); fd = ImageDraw.Draw(fl)
    for _ in range(90):   # flour
        x, y = rnd.uniform(84, 186), rnd.uniform(76, 148)
        fd.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(252, 250, 244, 230))
    out.alpha_composite(clip_to(fl, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for (x, y) in [(170, 98), (176, 108)]: eye(d, x, y, 3.6, iris=(30, 20, 12, 255))   # both eyes on top
    d.arc(sc([(172, 116), (186, 126)]), 300, 60, fill=OL, width=lw(1.2))                      # the crooked mouth
    for _ in range(6):   # flour drifting off it
        x, y = rnd.uniform(70, 190), rnd.uniform(50, 70)
        d.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=(250, 248, 240, 200))
    return im


# ---------------- the wick-trimmer shrimp
GLS, GLSD = (220, 240, 246, 120), (90, 120, 140, 255)
FLAME, FLAMEL = (255, 170, 60, 255), (255, 236, 170, 255)
SCIS = (120, 124, 132, 255)


def scissor(d, base, ang, L):
    ca, sa = math.cos(ang), math.sin(ang); px, py = -sa, ca
    bx, by = base
    for s in (-1, 1):   # two blades crossed at a pivot, with finger loops at the back
        tip = (bx + ca * L + px * s * 2, by + sa * L + py * s * 2)
        back = (bx - ca * 4 - px * s * 5, by - sa * 4 - py * s * 5)
        d.polygon(sc([back, (bx + px * s * 2.4, by + py * s * 2.4), tip, (bx - px * s * 0.6, by - py * s * 0.6)]), fill=SCIS, outline=OL)
        d.ellipse(sc([(back[0] - 3, back[1] - 3), (back[0] + 3, back[1] + 3)]), outline=OL, width=lw(1.6))
    d.ellipse(sc([(bx - 1.4, by - 1.4), (bx + 1.4, by + 1.4)]), fill=(220, 200, 120, 255), outline=OL)


def trimmer_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    segs = []
    for k in range(7):   # the curled glassy abdomen, head to the right
        t = k / 6.0
        x = 150 - t * 90; y = 110 + math.sin(t * 2.4) * 18
        segs.append((x, y, 18 - t * 9))
    for s in (-1, 1):   # antennae
        pts = spline([(170, 98), (196, 70 + s * 8), (214, 56 + s * 14)], 8)
        d.line(sc(pts), fill=GLSD, width=lw(1))
    # walking legs
    for k in range(5):
        x = 150 - k * 10
        d.line(sc([(x, 122), (x - 4, 140), (x - 8, 146)]), fill=GLSD, width=lw(1.2))
    lay = new(); ld = ImageDraw.Draw(lay)
    for (x, y, r) in segs[::-1]:
        ld.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=GLS, outline=GLSD, width=lw(1))
    ld.polygon(sc([(140, 92), (182, 96), (190, 104), (182, 118), (140, 126)]), fill=GLS, outline=GLSD)   # the carapace
    ld.polygon(sc([(182, 96), (208, 92), (186, 104)]), fill=GLS, outline=GLSD)                           # the rostrum
    tx, ty, tr = segs[-1]
    ld.polygon(sc([(tx, ty), (tx - 22, ty - 12), (tx - 18, ty), (tx - 22, ty + 12)]), fill=GLS, outline=GLSD)
    im.alpha_composite(lay)
    # the lit wick inside its head
    glow(im, [(160, 106)], (255, 180, 80, 170), 16, 6)
    d = ImageDraw.Draw(im)
    d.line(sc([(160, 116), (160, 108)]), fill=(40, 30, 24, 255), width=lw(1.6))
    d.polygon(sc(spline([(156, 108), (160, 94), (164, 108), (160, 111), (156, 108)], 6)), fill=FLAME)
    d.polygon(sc(spline([(158, 107), (160, 99), (162, 107), (158, 107)], 4)), fill=FLAMEL)
    eye(d, 184, 100, 3.0, iris=(10, 10, 12, 255))
    scissor(d, (184, 114), 0.15, 34)
    scissor(d, (174, 122), 0.5, 30)
    return im


def trimmer_top(rnd):
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for s in (-1, 1):
        pts = spline([(cx + s * 4, 50), (cx + s * 20, 26), (cx + s * 34, 10)], 8)
        d.line(sc(pts), fill=GLSD, width=lw(1))
        for k in range(5): d.line(sc([(cx + s * 10, 76 + k * 9), (cx + s * 24, 80 + k * 9)]), fill=GLSD, width=lw(1.2))
    lay = new(); ld = ImageDraw.Draw(lay)
    for k in range(7):
        t = k / 6.0; y = 100 + t * 80; r = 16 - t * 8
        ld.ellipse(sc([(cx - r, y - r * 0.7), (cx + r, y + r * 0.7)]), fill=GLS, outline=GLSD, width=lw(1))
    ld.polygon(sc([(cx - 14, 104), (cx - 12, 64), (cx, 46), (cx + 12, 64), (cx + 14, 104)]), fill=GLS, outline=GLSD)
    ld.polygon(sc([(cx - 4, 180), (cx - 22, 206), (cx, 198), (cx + 22, 206), (cx + 4, 180)]), fill=GLS, outline=GLSD)
    im.alpha_composite(lay)
    glow(im, [(cx, 80)], (255, 180, 80, 170), 16, 6)
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(cx - 4, 84), (cx, 70), (cx + 4, 84), (cx, 87), (cx - 4, 84)], 6)), fill=FLAME)
    for s in (-1, 1):
        eye(d, cx + s * 8, 56, 2.6, iris=(10, 10, 12, 255))
        scissor(d, (cx + s * 10, 52), -math.pi / 2 - s * 0.25, 32)
    return im


# ---------------- the night-rounds cardinalfish
CR, CRD, CRL = (206, 54, 50, 255), (130, 26, 30, 255), (240, 120, 100, 255)
CAP = (246, 244, 238, 255)


def cardinal_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(172 - t * 5.0, 112) for t in range(26)]
    top, bot, body = body_of(spine, [52, 58, 56, 46, 34, 22, 14], 0.26)
    tx, ty = spine[-1]
    tailfan(d, tx + 6, ty, 22, 26, CR, CRD, 9)
    # two tall dorsals, as cardinalfish have
    d.polygon(sc([(146, at(top, 146)[1] + 2), (138, at(top, 138)[1] - 26), (126, at(top, 126)[1] - 22), (118, at(top, 118)[1] + 2)]), fill=CRL, outline=OL)
    d.polygon(sc([(108, at(top, 108)[1] + 2), (102, at(top, 102)[1] - 22), (86, at(top, 86)[1] - 14), (82, at(top, 82)[1] + 2)]), fill=CRL, outline=OL)
    d.polygon(sc([(110, at(bot, 110)[1] - 2), (104, at(bot, 104)[1] + 20), (88, at(bot, 88)[1] + 12), (84, at(bot, 84)[1] - 2)]), fill=CRL, outline=OL)
    out = outlined(layer_poly(body, CR), 1.0)
    hx, hy = max(top + bot, key=lambda q: q[0])
    soft(out, body, [([(80, 112), (176, 140)], CRL[:3] + (180,)), ([(60, 84), (170, 98)], CRD[:3] + (140,))], 5)
    cap = new(); ImageDraw.Draw(cap).polygon(sc([(hx - 26, 60), (hx - 14, 60), (hx - 14, 160), (hx - 26, 160)]), fill=CAP)   # the nurse's cap band
    out.alpha_composite(clip_to(cap, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc([(hx - 26, at(top, hx - 26)[1] + 2), (hx - 26, at(bot, hx - 26)[1] - 2)]), fill=(200, 196, 190, 255), width=lw(0.8))
    eye(d, hx - 8, hy - 6, 7.0, iris=(16, 10, 10, 255))                     # the great eye of a night fish
    d.line(sc(spline([(hx - 1, hy + 6), (hx - 8, hy + 12), (hx - 16, hy + 12)], 6)), fill=OL, width=lw(1.4))
    # the little lamp under its chin
    lx, ly = hx - 10, at(bot, hx - 10)[1] + 8
    d.line(sc([(lx, ly - 8), (lx, ly - 2)]), fill=OL, width=lw(0.8))
    glow(im, [(lx, ly + 2)], (255, 220, 140, 190), 10, 4)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(lx - 3.4, ly - 1.4), (lx + 3.4, ly + 5.4)]), fill=(255, 226, 150, 255), outline=OL)
    fan(d, 136, 118, 60, 150, 18, CRL, CRD, 8)
    return im


def cardinal_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1): fan(d, cx + s * 18, 90, 180 if s < 0 else -40, 220 if s < 0 else 0, 22, CRL, CRD, 8)
    d.polygon(sc([(cx - 3, 160), (cx - 22, 196), (cx, 186), (cx + 22, 196), (cx + 3, 160)]), fill=CR, outline=OL)
    spine = [(cx, 44 + t * 4.8) for t in range(26)]
    top, bot = nosed(spine, [40, 46, 42, 34, 24, 14, 8], 0.22)
    body = poly(top, bot)
    out = outlined(layer_poly(body, CR), 1.0)
    cap = new(); ImageDraw.Draw(cap).rectangle(sc([(cx - 40, 70), (cx + 40, 80)]), fill=CAP)
    out.alpha_composite(clip_to(cap, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc([(cx, 96), (cx, 150)]), fill=CRL, width=lw(2.4))
    for s in (-1, 1): eye(d, cx + s * 14, 56, 5.4, iris=(16, 10, 10, 255))
    glow(im, [(cx, 40)], (255, 220, 140, 170), 8, 4)
    return im


# ---------------- the cooper wrasse
OAK, OAKD, OAKL = (150, 100, 56, 255), (96, 60, 32, 255), (190, 140, 86, 255)
IRON, IROND = (96, 100, 108, 255), (54, 56, 62, 255)


def cooper_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(170 - t * 4.8, 112) for t in range(26)]
    top, bot, body = body_of(spine, [52, 64, 66, 60, 46, 26, 14], 0.28)
    tx, ty = spine[-1]
    fan(d, tx + 6, ty, 145, 215, 26, OAKL, OAKD, 7)
    dor = [(150, at(top, 150)[1] + 2)] + [(148 - k * 5, at(top, 148 - k * 5)[1] - 9 - (3 if k % 2 else 0)) for k in range(13)] + [(at(top, 84)[0], at(top, 84)[1] + 2)]
    d.polygon(sc(dor), fill=OAKL, outline=OL)
    out = outlined(layer_poly(body, OAK), 1.0)
    hx, hy = max(top + bot, key=lambda q: q[0])
    st = new(); sd = ImageDraw.Draw(st)
    for k in range(9):   # the staves, bowed
        y = 74 + k * 9
        sd.line(sc(spline([(46, y + (112 - y) * 0.2), (110, y), (176, y + (112 - y) * 0.2)], 8)), fill=OAKD, width=lw(1.1))
    out.alpha_composite(clip_to(st, body))
    soft(out, body, [([(70, 78), (160, 98)], OAKL[:3] + (160,))], 5)
    hp = new(); hd = ImageDraw.Draw(hp)
    for x in (128, 82):   # two iron hoops, riveted
        hd.polygon(sc([(x - 5, 40), (x + 5, 40), (x + 5, 190), (x - 5, 190)]), fill=IRON)
    out.alpha_composite(clip_to(hp, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for x in (128, 82):
        y0, y1 = at(top, x)[1], at(bot, x)[1]
        d.line(sc([(x - 5, y0 + 2), (x - 5, y1 - 2)]), fill=IROND, width=lw(0.8)); d.line(sc([(x + 5, y0 + 2), (x + 5, y1 - 2)]), fill=IROND, width=lw(0.8))
        for k in range(4):
            yy = y0 + (y1 - y0) * (k + 0.5) / 4
            d.ellipse(sc([(x - 1.4, yy - 1.4), (x + 1.4, yy + 1.4)]), fill=(170, 172, 178, 255), outline=OL)
    eye(d, hx - 14, hy - 10, 4.4, iris=(20, 14, 10, 255))
    # the mallet of a mouth: thick lips and two buck teeth
    d.rounded_rectangle(sc([(hx - 6, hy - 1), (hx + 6, hy + 9)]), radius=2 * S, fill=OAKL, outline=OL)
    for k in range(2): d.rectangle(sc([(hx + 1, hy + 1 + k * 4), (hx + 5, hy + 4 + k * 4)]), fill=(240, 236, 220, 255), outline=OL)
    fan(d, 140, 120, 60, 150, 20, OAKL, OAKD, 8)
    return im


def cooper_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1): fan(d, cx + s * 26, 90, 180 if s < 0 else -40, 220 if s < 0 else 0, 24, OAKL, OAKD, 8)
    fan(d, cx, 170, 60, 120, 28, OAKL, OAKD, 8)
    spine = [(cx, 44 + t * 5.0) for t in range(26)]
    top, bot = nosed(spine, [44, 54, 54, 46, 32, 18, 10], 0.24)
    body = poly(top, bot)
    out = outlined(layer_poly(body, OAK), 1.0)
    hp = new(); hd = ImageDraw.Draw(hp)
    for y in (84, 128): hd.rectangle(sc([(cx - 40, y - 5), (cx + 40, y + 5)]), fill=IRON)
    for k in range(5): hd.line(sc([(cx - 20 + k * 10, 50), (cx - 20 + k * 10, 170)]), fill=OAKD, width=lw(1))
    out.alpha_composite(clip_to(hp, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): eye(d, cx + s * 14, 58, 3.8, iris=(20, 14, 10, 255))
    return im


r = random.Random(5640)
save_all('Fish_Pit_PeelFlounder', peel(random.Random(5641), False), peel(random.Random(5641), True).rotate(90, resample=Image.BICUBIC))
save_all('Fish_Pit_WickTrimmer', trimmer_side(r), trimmer_top(r))
save_all('Fish_Pit_RoundsCardinal', cardinal_side(r), cardinal_top(r))
save_all('Fish_Pit_CooperWrasse', cooper_side(r), cooper_top(r))
print('ok')
