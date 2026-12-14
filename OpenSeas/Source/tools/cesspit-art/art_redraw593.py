# Redraw 593 (14 Dec): four of the dullest fish in the roster drawn again.
#   WatchmanGrouper  was a dull grey grouper with a band. Now a night watchman: a great dark navy grouper, mottled, with
#                    thick lips, a pale band behind the eyes like the brim of a watchman's hat, a row of brass spots down
#                    the flank like a greatcoat's buttons, a lantern-yellow eye, and a booming throat pouch.
#   TarCroc          was a crocodile with legs. Now a sea crocodile as they really were, Metriorhynchus: no legs but
#                    four flippers, no back armour, a smooth glossy tar-black skin with tar dripping off it, a long
#                    narrow toothy snout, and a shark's tail fluke with the lower lobe the longer.
#   MillstoneRay     was a grey disc on a stick. Now a round stingray: a disc grooved from the middle out like a
#                    millstone, the dark eye of the stone in the centre, a raised rim, eyes and spiracles up front, the
#                    pelvic fins behind, and a real tail with two little dorsal fins and a sting.
#   Clingfish        was a red blob. Now a clingfish: a broad flat head with big lips, the body tapering to a little
#                    rounded tail, the dorsal and anal fins far back, red-brown spotted pale, and in the side view the
#                    pale sucking disc under its chest.
#   python art_redraw593.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def box_of(pts, pad=0):
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return [(min(xs) - pad, min(ys) - pad), (max(xs) + pad, max(ys) + pad)]


def mott(out, body, rnd, n, cols, rmin, rmax, box, blur=1.2):
    g = new(); gd = ImageDraw.Draw(g)
    for _ in range(n):
        x, y = rnd.uniform(box[0], box[2]), rnd.uniform(box[1], box[3])
        r = rnd.uniform(rmin, rmax)
        gd.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=rnd.choice(cols))
    out.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(blur * S)), body))


# ---------------- the watchman grouper
NV, NVD, NVL = (52, 62, 84, 255), (26, 30, 44, 255), (96, 110, 136, 255)
BRASS, BRASSL = (214, 170, 70, 255), (250, 226, 150, 255)
BRIM = (226, 222, 206, 255)


def grouper_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(186 - t * 7.0, 114 + 2 * math.sin(t / 6.0)) for t in range(22)]
    top, bot, body = body_of(spine, [58, 74, 72, 62, 46, 30, 22], 0.13)
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    # the rounded tail, the spiny then soft dorsal, the anal and pelvic fins
    tail = [(tx + 8, ty - 10)] + [(tx - 6 + math.cos(math.radians(a)) * 26, ty + math.sin(math.radians(a)) * 30) for a in range(110, 251, 10)] + [(tx + 8, ty + 10)]
    d.polygon(sc(tail), fill=NVD, outline=OL)
    for k in range(7): d.line(sc([(tx + 4, ty), (tx - 6 + math.cos(math.radians(120 + k * 20)) * 24, ty + math.sin(math.radians(120 + k * 20)) * 28)]), fill=NV, width=lw(0.8))
    sp = [(156, at(top, 156)[1] + 3)]
    for k, x in enumerate(range(150, 96, -6)):
        sp.append((x - 1, at(top, x)[1] - 16))
        sp.append((x - 3, at(top, x - 3)[1] - 9))
    sp += [(92, at(top, 92)[1] - 14), (76, at(top, 76)[1] - 20), (58, at(top, 58)[1] - 12), (50, at(top, 50)[1] + 2)]
    d.polygon(sc(sp), fill=NVD, outline=OL)
    for k in range(1, 18, 2): d.line(sc([(sp[k][0] + 1, at(top, sp[k][0] + 1)[1]), sp[k]]), fill=NVL, width=lw(1.0))
    d.polygon(sc([(84, at(bot, 84)[1] - 2), (72, at(bot, 72)[1] + 22), (56, at(bot, 56)[1] + 14), (52, at(bot, 52)[1] - 1)]), fill=NVD, outline=OL)
    d.polygon(sc([(140, at(bot, 140)[1] - 2), (126, at(bot, 126)[1] + 18), (118, at(bot, 118)[1] - 1)]), fill=NVD, outline=OL)
    out = outlined(layer_poly(body, NV), 1.0)
    soft(out, body, [(box_of(top, 6), NVD[:3] + (170,)), ([(60, 126), (186, 156)], NVL[:3] + (140,))], 6)
    mott(out, body, rnd, 110, [NVD[:3] + (120,), NVL[:3] + (90,), (70, 84, 110, 110)], 2, 6, (30, 70, 190, 160))
    # the brim band behind the eyes, over the top of the head
    g = new(); gd = ImageDraw.Draw(g)
    bx = hx - 42
    gd.polygon(sc([(bx + 2, at(top, bx + 2)[1] - 2), (bx + 10, at(top, bx + 10)[1] - 2), (bx + 6, hy + 2), (bx - 2, hy + 2)]), fill=BRIM)
    # the greatcoat's buttons: brass spots in a row down the flank, and the faint seam
    for k in range(6):
        x = 150 - k * 15
        y = at(top, x)[1] + (at(bot, x)[1] - at(top, x)[1]) * 0.56
        gd.ellipse(sc([(x - 3.4, y - 3.4), (x + 3.4, y + 3.4)]), fill=BRASS)
        gd.ellipse(sc([(x - 1.8, y - 2.4), (x - 0.2, y - 0.8)]), fill=BRASSL)
    gd.line(sc([(p[0], p[1] + (at(bot, p[0])[1] - p[1]) * 0.56 - 6) for p in top[3:16]]), fill=NVD[:3] + (160,), width=lw(1.2))
    out.alpha_composite(clip_to(g, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the booming throat, puffed pale; the gill cover; the thick lips; the lantern eye with its glow
    d.chord(sc([(hx - 46, hy + 6), (hx - 10, hy + 36)]), 0, 180, fill=(150, 156, 170, 255), outline=OL)
    for k in range(3): d.arc(sc([(hx - 42 + k * 4, hy + 10 + k * 3), (hx - 14 - k * 4, hy + 34 - k * 2)]), 20, 160, fill=(110, 116, 132, 255), width=lw(0.8))
    d.arc(sc([(hx - 58, hy - 30), (hx - 28, hy + 30)]), 280, 80, fill=NVD, width=lw(2.0))
    d.polygon(sc([(hx + 2, hy + 2), (hx - 18, hy + 10), (hx - 20, hy + 6), (hx - 2, hy - 2)]), fill=(120, 110, 120, 255), outline=OL)
    gl = new(); ImageDraw.Draw(gl).ellipse(sc([(hx - 34, hy - 26), (hx - 6, hy + 2)]), fill=(255, 220, 100, 110))
    im.alpha_composite(gl.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    eye(d, hx - 20, hy - 12, 6.2, iris=(240, 200, 50, 255))
    d.polygon(sc([(hx - 60, hy + 8), (hx - 84, hy + 24), (hx - 66, hy + 2)]), fill=NVD, outline=OL)   # the pectoral
    return im


def grouper_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 24 + t * 8.2) for t in range(22)]
    tx, ty = spine[-1]
    d.polygon(sc([(cx - 4, ty - 6)] + [(cx + math.cos(math.radians(a)) * 24, ty + math.sin(math.radians(a)) * 20) for a in range(20, 161, 10)] + [(cx + 4, ty - 6)]), fill=NVD, outline=OL)
    for s in (-1, 1): d.polygon(sc([(cx + s * 22, 70), (cx + s * 46, 92), (cx + s * 40, 100), (cx + s * 22, 90)]), fill=NVD, outline=OL)
    tp, bt = nosed(spine, [38, 46, 42, 34, 24, 14, 8], 0.14)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, NV), 1.0)
    mott(out, body, rnd, 80, [NVD[:3] + (120,), NVL[:3] + (90,)], 2, 5, (80, 20, 144, 200))
    g = new(); gd = ImageDraw.Draw(g)
    gd.rectangle(sc([(cx - 30, 56), (cx + 30, 64)]), fill=BRIM)
    gd.polygon(sc([(cx - 3, 70), (cx + 3, 70), (cx + 3, 150), (cx - 3, 150)]), fill=NVD)
    for k in range(5):
        for s in (-1, 1): gd.ellipse(sc([(cx + s * 14 - 2.6, 82 + k * 16 - 2.6), (cx + s * 14 + 2.6, 82 + k * 16 + 2.6)]), fill=BRASS)
    out.alpha_composite(clip_to(g, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): eye(d, cx + s * 13, 44, 4.2, iris=(240, 200, 50, 255))
    return im


# ---------------- the tar croc
TAR, TARD, TARL = (40, 36, 34, 255), (14, 12, 12, 255), (110, 100, 92, 255)
BELLY = (120, 104, 84, 255)


def drips(d, line, xs, rnd, down=1):
    for x in xs:
        px, py = at(line, x)
        L = rnd.uniform(6, 14)
        d.polygon(sc([(px - 2, py), (px + 2, py), (px + 0.8, py + down * L), (px - 0.8, py + down * L)]), fill=TARD)
        d.ellipse(sc([(px - 2.2, py + down * L - 2), (px + 2.2, py + down * L + 2)]), fill=TARD)


def croc_side():
    rnd = random.Random(5931)
    im = new(); d = ImageDraw.Draw(im)
    spine = [(204 - t * 8.4, 112 + 5 * math.sin(t / 4.0 + 0.6)) for t in range(23)]
    # the long body: a narrow snout, the head, a smooth torpedo trunk, a long tail ending in a fluke
    top, bot, body = body_of(spine, [8, 12, 26, 36, 38, 34, 24, 14, 8], 0.06)
    tx, ty = spine[-1]
    # the fluke: the lower lobe the longer, the spine bending down into it
    d.polygon(sc([(tx + 6, ty - 3), (tx - 18, ty - 22), (tx - 10, ty - 1), (tx - 26, ty + 34), (tx + 4, ty + 5)]), fill=TAR, outline=OL)
    # the far-side flippers, darker, then the body, then the near flippers
    for x, L, a in ((150, 30, 112), (96, 26, 118)):
        y = at(bot, x)[1]
        d.polygon(sc([(x + 4, y - 4), (x - L * 0.7, y + 10), (x - L * 1.0, y + 13), (x - 8, y - 2)]), fill=TARD, outline=OL)
    out = outlined(layer_poly(body, TAR), 1.0)
    soft(out, body, [(box_of(top, 4), TARD[:3] + (170,)), ([(40, 114), (200, 140)], BELLY[:3] + (190,)), ([(60, 90), (180, 104)], TARL[:3] + (120,))], 5)
    g = new(); gd = ImageDraw.Draw(g)   # the gloss of wet tar along the back
    gd.line(sc([(p[0], p[1] + 4) for p in top[4:18]]), fill=(200, 196, 190, 160), width=lw(1.6))
    for k in range(10):
        x = 170 - k * 13
        gd.ellipse(sc([(x - 3, at(top, x)[1] + 8), (x + 3, at(top, x)[1] + 10)]), fill=(180, 176, 170, 110))
    out.alpha_composite(clip_to(g, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for x, L in ((146, 34), (92, 28)):   # the near flippers, broad paddles swept back
        y = at(bot, x)[1] - 3
        fl = [(x + 8, y - 4), (x - L * 0.5, y + L * 0.3), (x - L * 1.15, y + L * 0.42), (x - L * 1.0, y + L * 0.22), (x - 10, y - 4)]
        d.polygon(sc(fl), fill=TAR, outline=OL)
        d.line(sc([(x, y), (x - L * 0.95, y + L * 0.32)]), fill=TARL, width=lw(1.0))
    tr = new(); td = ImageDraw.Draw(tr)   # tar running down its flanks in glossy streaks
    for x in (172, 150, 128, 110, 88, 70, 54):
        px, py = at(top, x)
        L = rnd.uniform(12, 24)
        td.polygon(sc([(px - 2.4, py), (px + 2.4, py), (px + 1.2, py + L), (px - 1.2, py + L)]), fill=TARD)
        td.ellipse(sc([(px - 2.2, py + L - 2.2), (px + 2.2, py + L + 2.2)]), fill=TARD)
        td.line(sc([(px - 0.8, py + 2), (px - 0.4, py + L - 3)]), fill=(150, 146, 140, 200), width=lw(0.7))
    im.alpha_composite(clip_to(tr, body))
    d = ImageDraw.Draw(im)
    # the jaws: the long thin snout with its rows of teeth, the eye, the nostril at the tip
    hx = spine[0][0]
    jy = spine[2][1]
    d.line(sc([(hx - 2, jy + 1), (hx - 46, jy + 3)]), fill=OL, width=lw(1.6))
    for k in range(14):
        x = hx - 4 - k * 3.2
        d.polygon(sc([(x, jy), (x - 1.2, jy + 3.4), (x - 2.4, jy)]), fill=(240, 232, 210, 255))
        d.polygon(sc([(x - 1, jy + 2.4), (x - 2.2, jy - 1), (x - 3.4, jy + 2.4)]), fill=(240, 232, 210, 255))
    d.ellipse(sc([(hx - 4, jy - 5), (hx - 1, jy - 3)]), fill=OL)
    ex, ey = hx - 56, at(top, hx - 56)[1] + 3
    eye(d, ex, ey, 4.2, iris=(230, 150, 30, 255))
    d.line(sc([(ex - 6, ey - 4), (ex + 5, ey - 5)]), fill=TARD, width=lw(1.6))
    return im


def croc_top():
    rnd = random.Random(5932)
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx + 4 * math.sin(t / 3.4), 6 + t * 9.6) for t in range(23)]
    tx, ty = spine[-1]
    d.polygon(sc([(tx - 3, ty - 6), (tx - 14, ty + 6), (tx, ty + 2), (tx + 18, ty + 10), (tx + 3, ty - 6)]), fill=TAR, outline=OL)   # the fluke seen from above, the lower lobe off to one side
    for s in (-1, 1):
        for y, L in ((70, 34), (124, 28)):
            x0 = at([(p[0], p[1]) for p in spine], y)[0]
            fl = [(x0 + s * 10, y - 6), (x0 + s * (10 + L), y + 12), (x0 + s * (6 + L), y + 20), (x0 + s * 10, y + 8)]
            d.polygon(sc(fl), fill=TAR, outline=OL)
    tp, bt = nosed(spine, [6, 10, 22, 30, 32, 28, 20, 12, 6], 0.04)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, TAR), 1.0)
    soft(out, body, [([(cx - 4, 20), (cx + 8, 180)], TARL[:3] + (110,))], 4)
    out.alpha_composite(clip_to(Image.new('RGBA', out.size, (0, 0, 0, 0)), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): eye(d, spine[5][0] + s * 8, spine[5][1], 3.4, iris=(230, 150, 30, 255))
    for k in range(10):   # the teeth showing along the snout's edges
        y = spine[0][1] + 4 + k * 3.6
        for s in (-1, 1): d.line(sc([(spine[1][0] + s * 3.4, y), (spine[1][0] + s * 5, y + 1.2)]), fill=(240, 232, 210, 255), width=lw(0.9))
    return im


# ---------------- the millstone ray
MS, MSD, MSL = (150, 146, 138, 255), (96, 92, 86, 255), (204, 200, 190, 255)


def millray():
    rnd = random.Random(5933)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 132, 112
    # the tail: back to the left, with its two little dorsal fins and the sting
    tail = [(cx - 50, cy - 5), (cx - 126, cy - 1.5), (cx - 126, cy + 1.5), (cx - 50, cy + 5)]
    d.polygon(sc(tail), fill=MSD, outline=OL)
    for x in (cx - 72, cx - 88):
        d.polygon(sc([(x + 6, cy - 3), (x - 6, cy - 10), (x - 4, cy - 2)]), fill=MS, outline=OL)
    d.polygon(sc([(cx - 100, cy + 2), (cx - 118, cy + 8), (cx - 104, cy + 3)]), fill=(220, 214, 200, 255), outline=OL)   # the sting
    # the pelvic fins behind the disc
    for s in (-1, 1):
        d.polygon(sc([(cx - 40, cy + s * 14), (cx - 62, cy + s * 22), (cx - 60, cy + s * 8)]), fill=MSD, outline=OL)
    disc = blob(cx, cy, 58, 56, 60)
    disc = [(x + (6 if x > cx + 40 else 0) * ((x - cx - 40) / 18.0 if x > cx + 40 else 0), y) for x, y in disc]   # a little snout
    out = outlined(layer_poly(disc, MS), 1.0)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(36):   # the grooves cut from the eye of the stone out, in the millstone's harps
        a = math.radians(k * 10)
        for j in range(3):
            b = a + math.radians(j * 3)
            gd.line(sc([(cx + math.cos(b) * 10, cy + math.sin(b) * 10), (cx + math.cos(a + 0.18) * 58, cy + math.sin(a + 0.18) * 56)]), fill=MSD[:3] + (150 - j * 40,), width=lw(1.1))
    for _ in range(160):
        x, y = rnd.uniform(cx - 56, cx + 56), rnd.uniform(cy - 54, cy + 54)
        gd.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=rnd.choice([MSL, (240, 236, 226, 255), MSD]))
    gd.ellipse(sc([(cx - 10, cy - 10), (cx + 10, cy + 10)]), fill=(46, 42, 40, 255))   # the eye of the stone
    gd.ellipse(sc([(cx - 14, cy - 14), (cx + 14, cy + 14)]), outline=MSL, width=lw(1.6))
    out.alpha_composite(clip_to(g, disc))
    soft(out, disc, [([(cx - 50, cy - 56), (cx + 30, cy - 10)], MSL[:3] + (80,)), ([(cx - 30, cy + 20), (cx + 50, cy + 60)], MSD[:3] + (80,))], 8)
    rim = new(); ImageDraw.Draw(rim).line(sc(disc + [disc[0]]), fill=MSL, width=lw(4))
    out.alpha_composite(clip_to(rim.filter(ImageFilter.GaussianBlur(1.2 * S)), disc))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):   # the eyes up on the front of the disc, the spiracles behind them
        eye(d, cx + 34, cy + s * 12, 3.8, iris=(180, 150, 60, 255))
        d.ellipse(sc([(cx + 22, cy + s * 13 - 2.5), (cx + 28, cy + s * 13 + 2.5)]), fill=MSD, outline=OL)
    return im


# ---------------- the clingfish
CF, CFD, CFL = (184, 70, 52, 255), (110, 36, 28, 255), (236, 150, 120, 255)


def cling_top():
    rnd = random.Random(5934)
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 36 + t * 7.4) for t in range(22)]
    tx, ty = spine[-1]
    d.polygon(sc([(cx - 4, ty - 6)] + [(cx + math.cos(math.radians(a)) * 14, ty + 2 + math.sin(math.radians(a)) * 14) for a in range(10, 171, 10)] + [(cx + 4, ty - 6)]), fill=CFD, outline=OL)
    for s in (-1, 1):   # the dorsal and anal fins far back, seen spread; the round pectorals
        d.polygon(sc([(cx + s * 8, 130), (cx + s * 18, 150), (cx + s * 12, 186), (cx + s * 5, 186)]), fill=CF, outline=OL)
        d.polygon(sc(blob(cx + s * 34, 80, 14, 11, 24)), fill=CF, outline=OL)
    tp, bt = nosed(spine, [64, 56, 40, 28, 20, 14, 10], 0.18)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, CF), 1.0)
    soft(out, body, [([(cx - 8, 30), (cx + 8, 190)], CFD[:3] + (130,)), ([(cx - 30, 40), (cx - 6, 90)], CFL[:3] + (110,))], 6)
    g = new(); gd = ImageDraw.Draw(g)
    for _ in range(70):
        x, y = rnd.uniform(cx - 32, cx + 32), rnd.uniform(36, 190)
        r = rnd.uniform(1, 2.6)
        gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([(250, 220, 190, 255), CFL]))
    for k in range(3):   # dark saddles over the back
        y = 100 + k * 26
        gd.ellipse(sc([(cx - 12 + k * 2, y - 5), (cx + 12 - k * 2, y + 5)]), fill=CFD[:3] + (160,))
    out.alpha_composite(clip_to(g, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.arc(sc([(cx - 26, 32), (cx + 26, 52)]), 200, 340, fill=(230, 140, 120, 255), width=lw(2.4))   # the broad lips
    for s in (-1, 1): eye(d, cx + s * 14, 50, 4.2, iris=(60, 140, 90, 255))
    return im


def cling_side():
    rnd = random.Random(5935)
    im = new(); d = ImageDraw.Draw(im)
    spine = [(186 - t * 7.4, 118 + t * 0.5) for t in range(22)]
    top, bot, body = body_of(spine, [34, 34, 28, 22, 16, 12, 9], 0.18)
    bot = [(x, min(y, 134)) for x, y in bot]   # the flat belly it sticks with
    body = poly(top, bot)
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    d.polygon(sc([(tx + 4, ty - 6)] + [(tx - 4 + math.cos(math.radians(a)) * 14, ty + math.sin(math.radians(a)) * 14) for a in range(100, 261, 10)] + [(tx + 4, ty + 6)]), fill=CFD, outline=OL)
    d.polygon(sc([(84, at(top, 84)[1] + 2), (70, at(top, 70)[1] - 10), (44, at(top, 44)[1] - 8), (40, at(top, 40)[1] + 1)]), fill=CF, outline=OL)
    out = outlined(layer_poly(body, CF), 1.0)
    soft(out, body, [(box_of(top, 2), CFD[:3] + (140,)), ([(60, 120), (190, 136)], CFL[:3] + (150,))], 4)
    g = new(); gd = ImageDraw.Draw(g)
    for _ in range(50):
        x, y = rnd.uniform(40, 186), rnd.uniform(96, 134)
        r = rnd.uniform(0.9, 2.2)
        gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([(250, 220, 190, 255), CFL]))
    out.alpha_composite(clip_to(g, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the sucking disc under the chest, pale and ringed, and the pectoral fin folded down to it
    d.ellipse(sc([(118, 128), (162, 142)]), fill=(240, 200, 180, 255), outline=OL)
    d.ellipse(sc([(126, 131), (154, 139)]), fill=(214, 160, 140, 255))
    for k in range(9):
        x = 122 + k * 4.4
        d.line(sc([(x, 130), (x + 1, 140)]), fill=(190, 130, 112, 255), width=lw(0.6))
    d.polygon(sc([(150, 120), (130, 128), (140, 134)]), fill=CF, outline=OL)
    # the broad lips, the eye high on the flat head
    d.polygon(sc([(hx + 2, hy + 2), (hx - 14, hy + 8), (hx - 14, hy + 4), (hx, hy - 2)]), fill=(230, 140, 120, 255), outline=OL)
    eye(d, hx - 18, at(top, hx - 18)[1] + 6, 4.4, iris=(60, 140, 90, 255))
    return im


save_all('Fish_Pit_WatchmanGrouper', outlined(grouper_side(random.Random(5930)), 0.6), outlined(grouper_top(random.Random(5939)), 0.6))
save_all('Fish_Pit_TarCroc', outlined(croc_side(), 0.6), outlined(croc_top(), 0.6))
mr = outlined(millray(), 0.6)
save_all('Fish_Pit_MillstoneRay', mr, mr.rotate(90))
save_all('Fish_Pit_Clingfish', outlined(cling_side(), 0.6), outlined(cling_top(), 0.6))
