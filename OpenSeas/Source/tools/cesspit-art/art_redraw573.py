# Redraw 573: three creatures still drawn as plain shapes or plain land animals. The moth sea butterfly of the lost
# property office (was two grey pebbles: now a furry little snail-body with two broad moth wings for a foot, dusty
# brown with a pale band and an eyespot on each, feathered rhinophores like a moth's antennae and a tiny fan of a tail
# fin), the marble fairy tern of the drowned hall (a white tern-fish veined grey like marble, its wings two long rayed
# flying-fish pectoral fins, a forked fish's tail, little black webbed feet become black pelvic fins, gill slits behind
# the big black eye and the black bill) and the choir tuatara of the bone choir (an ivory tuatara whose soft crest is a
# sail of a fin joining its spines, its legs four fleshy lobe fins like a coelacanth's, a finned tail, gill slits, and
# its third eye on top of its head).
#   python art_redraw573.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')).read()
exec(src[src.index("import sys"):src.index("BLK, WHT, GRY =")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

# ---------------- the moth sea butterfly
MO, MOD, MOL = (150, 128, 104, 255), (92, 76, 62, 255), (206, 192, 166, 255)
MBODY = (120, 104, 90, 255)


def moth_wing(d, base, tip, back, low, col, dark, light, rnd):
    """A moth's wing from base: out to tip, back along the trailing edge to back, home by low."""
    pts = spline([base, ((base[0] + tip[0]) / 2 - 6, (base[1] + tip[1]) / 2 - 4), tip, ((tip[0] + back[0]) / 2 + 4, (tip[1] + back[1]) / 2 + 2), back, low, base], 10)
    l = new(); ImageDraw.Draw(l).polygon(sc(pts), fill=col)
    dl = new(); dd = ImageDraw.Draw(dl)
    mx, my = (base[0] * 0.3 + tip[0] * 0.35 + back[0] * 0.35), (base[1] * 0.3 + tip[1] * 0.35 + back[1] * 0.35)
    dd.line(sc(spline([((base[0] + tip[0]) / 2, (base[1] + tip[1]) / 2), (mx, my), ((back[0] + low[0]) / 2, (back[1] + low[1]) / 2)], 8)), fill=light, width=lw(4))   # the pale band
    dd.ellipse(sc([(mx - 7, my - 6), (mx + 7, my + 6)]), fill=dark)                                               # the eyespot
    dd.ellipse(sc([(mx - 4, my - 3.5), (mx + 4, my + 3.5)]), fill=(214, 150, 70, 255))
    dd.ellipse(sc([(mx - 1.6, my - 1.6), (mx + 1.6, my + 1.6)]), fill=(30, 24, 20, 255))
    for _ in range(60):                                                                                         # the dust
        x, y = rnd.uniform(min(base[0], tip[0], back[0]) - 4, max(base[0], tip[0], back[0]) + 4), rnd.uniform(min(base[1], tip[1], back[1]) - 4, max(base[1], tip[1], back[1]) + 4)
        dd.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=rnd.choice([dark, light, (176, 156, 128, 255)]))
    dd.line(sc(spline([tip, ((tip[0] + back[0]) / 2 + 4, (tip[1] + back[1]) / 2 + 2), back], 8)), fill=dark, width=lw(2.5))  # the dark fringe
    l.alpha_composite(clip_to(dl, pts))
    for k in range(5):                                                                                         # the veins
        t = (k + 0.5) / 5
        ex = tip[0] + (back[0] - tip[0]) * t; ey = tip[1] + (back[1] - tip[1]) * t
        ImageDraw.Draw(l).line(sc([base, (ex, ey)]), fill=dark, width=lw(0.5))
    return outlined(l, 0.9)


def feathered(d, a, b, c, col):
    pts = spline([a, b, c], 10)
    d.line(sc(pts), fill=OL, width=lw(1.6)); d.line(sc(pts), fill=col, width=lw(0.8))
    for i in range(1, len(pts) - 1):
        x, y = pts[i]; px, py = pts[i - 1]
        nx, ny = -(y - py), (x - px); n = math.hypot(nx, ny) or 1
        L = 4 * (1 - i / len(pts)) + 1.2
        for s in (-1, 1): d.line(sc([(x, y), (x + s * nx / n * L, y + s * ny / n * L)]), fill=col, width=lw(0.5))


def moth_side(rnd):
    im = new()
    # the far wing, raised up and back, darker
    im.alpha_composite(moth_wing(None, (116, 112), (86, 34), (54, 72), (92, 112), MOD, (60, 50, 42, 255), (150, 136, 112, 255), rnd))
    d = ImageDraw.Draw(im)
    # the tiny tail fin
    tailfan(d, 72, 128, 9, 16, MOD, MOL, 7)
    spine = [(146 - t * 2.9, 126 + math.sin(t / 25 * math.pi) * 2) for t in range(26)]
    top, bot, body = body_of(spine, [18, 22, 20, 16, 12, 8], 0.2)
    out = outlined(layer_poly(body, MBODY), 1.0)
    fur = new(); fd = ImageDraw.Draw(fur)
    for _ in range(140):                                                                                       # furry
        x, y = rnd.uniform(70, 150), rnd.uniform(112, 142)
        fd.line(sc([(x, y), (x + rnd.uniform(-1.5, 1.5), y + rnd.uniform(-2.5, -1))]), fill=rnd.choice([MOL, MOD, MO]), width=lw(0.7))
    out.alpha_composite(clip_to(fur, body))
    soft(out, body, [([(70, 130), (150, 146)], (230, 220, 200, 110))])
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for k in range(3): d.line(sc(spline([(132 - k * 4, 120), (130 - k * 4, 126), (132 - k * 4, 132)], 6)), fill=MOD, width=lw(0.9))   # gills
    eye(d, 140, 122, 2.8, iris=(30, 24, 20, 255))
    feathered(d, (142, 116), (150, 92), (166, 80), MOL)
    feathered(d, (138, 116), (140, 92), (152, 76), MOD)
    # the near wing, broad, down and forward a little
    im.alpha_composite(moth_wing(None, (110, 120), (72, 50), (40, 96), (88, 128), MO, MOD, MOL, rnd))
    return im


def moth_top(rnd):
    im = new()
    cx, cy = 112, 120
    for s in (-1, 1):
        im.alpha_composite(moth_wing(None, (cx + s * 8, cy - 14), (cx + s * 84, cy - 46), (cx + s * 76, cy + 14), (cx + s * 10, cy + 10), MO, MOD, MOL, rnd))
        im.alpha_composite(moth_wing(None, (cx + s * 8, cy + 6), (cx + s * 62, cy + 30), (cx + s * 36, cy + 58), (cx + s * 6, cy + 24), MO, MOD, MOL, rnd))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 2, cy + 34), (cx - 12, cy + 52), (cx, cy + 46), (cx + 12, cy + 52), (cx + 2, cy + 34)]), fill=MOD, outline=OL)
    body = blob(cx, cy, 11, 38)
    out = outlined(layer_poly(body, MBODY), 1.0)
    fur = new(); fd = ImageDraw.Draw(fur)
    for _ in range(120):
        x, y = rnd.uniform(cx - 12, cx + 12), rnd.uniform(cy - 40, cy + 40)
        fd.line(sc([(x, y), (x + rnd.uniform(-1.5, 1.5), y + rnd.uniform(-2.5, -1))]), fill=rnd.choice([MOL, MOD, MO]), width=lw(0.7))
    out.alpha_composite(clip_to(fur, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        feathered(d, (cx + s * 4, cy - 36), (cx + s * 12, cy - 56), (cx + s * 28, cy - 70), MOL)
        eye(d, cx + s * 7, cy - 30, 2.2, iris=(30, 24, 20, 255))
    return im


# ---------------- the marble fairy tern
TW, TWD, TWL = (238, 238, 234, 255), (176, 178, 182, 255), (255, 255, 252, 255)
VEIN = (140, 144, 152, 255)
TBLK = (26, 26, 30, 255)


def veins(im, body, rnd, box, n=7):
    v = new(); vd = ImageDraw.Draw(v)
    for _ in range(n):
        x, y = rnd.uniform(box[0], box[2]), rnd.uniform(box[1], box[3])
        pts = [(x, y)]
        for _ in range(7):
            x += rnd.uniform(4, 9); y += rnd.uniform(-4, 4); pts.append((x, y))
        vd.line(sc(spline(pts, 6)), fill=VEIN, width=lw(rnd.uniform(0.5, 1.1)))
    im.alpha_composite(clip_to(v, body))


def wing(d, a, b, tip, col, ray):
    """A long narrow rayed pectoral, a flying fish's wing: from the base a..b out to tip, the leading edge dark."""
    lead = spline([a, ((a[0] + tip[0]) / 2 + 2, (a[1] + tip[1]) / 2 - 5), tip], 10)
    trail = spline([tip, ((b[0] + tip[0]) / 2 + 6, (b[1] + tip[1]) / 2 + 7), b], 10)
    d.polygon(sc(lead + trail), fill=col, outline=OL)
    for k in range(1, 9):
        q = trail[int(k / 9 * (len(trail) - 1))]
        d.line(sc([((a[0] + b[0]) / 2, (a[1] + b[1]) / 2), q]), fill=ray, width=lw(0.6))
    d.line(sc(lead), fill=(60, 62, 68, 255), width=lw(1.6))


def tern_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    # far long pectoral, raised up and back
    wing(d, (132, 112), (120, 116), (60, 62), TWD, TWL)
    spine = [(170 - t * 4.2, 120 + (t / 25) ** 2 * 4) for t in range(26)]
    top, bot, body = body_of(spine, [26, 30, 26, 20, 13, 7, 4], 0.16)
    tx, ty = spine[-1]
    # the forked tail: a fish's, with long streamers like a tern's
    d.polygon(sc([(tx + 4, ty - 3), (tx - 40, ty - 22), (tx - 14, ty), (tx - 40, ty + 20), (tx + 4, ty + 3)]), fill=TW, outline=OL)
    for k in range(7): d.line(sc([(tx, ty), (tx - 36 + abs(k - 3) * 6, ty - 18 + k * 6)]), fill=TWD, width=lw(0.6))
    out = outlined(layer_poly(body, TW), 1.0)
    veins(out, body, rnd, (66, 108, 160, 136), 9)
    sc_ = new(); sd = ImageDraw.Draw(sc_)
    for i in range(7):                                                                                          # faint scales
        for j in range(4):
            x, y = 80 + i * 10 + (j % 2) * 5, 112 + j * 6
            sd.arc(sc([(x - 5, y - 4), (x + 5, y + 4)]), 270, 90, fill=(210, 212, 216, 255), width=lw(0.6))
    out.alpha_composite(clip_to(sc_, body))
    soft(out, body, [([(60, 126), (180, 142)], (255, 255, 255, 140)), ([(60, 100), (180, 112)], (150, 154, 162, 110))])
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the black cap round the big black eye, the black bill, the gills
    d.chord(sc([(150, 104), (184, 130)]), 180, 360, fill=(70, 72, 78, 255))
    eye(d, 168, 114, 4.6, iris=(14, 14, 16, 255))
    d.polygon(sc([(180, 115), (210, 119), (180, 123)]), fill=TBLK, outline=OL)
    d.line(sc([(181, 119), (206, 119)]), fill=(70, 70, 76, 255), width=lw(0.6))
    for k in range(3): d.line(sc(spline([(156 - k * 4, 114), (154 - k * 4, 121), (156 - k * 4, 128)], 6)), fill=VEIN, width=lw(1.0))
    # a little dorsal fin, the black webbed-foot pelvic fins
    d.polygon(sc([(112, 107), (104, 96), (94, 98), (98, 108)]), fill=TW, outline=OL)
    fan(d, 120, 136, 80, 120, 14, TBLK, (90, 90, 96, 255), 6)
    # near long pectoral, swept back: a flying fish's wing
    wing(d, (142, 120), (124, 126), (46, 100), TW, TWD)
    return im


def tern_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1):                                                                                           # the long pectorals
        pts = [(cx + s * 8, 84), (cx + s * 96, 112), (cx + s * 92, 120), (cx + s * 10, 104)]
        d.polygon(sc(spline(pts + [pts[0]], 10)), fill=TW, outline=OL)
        for k in range(8): d.line(sc([(cx + s * 9, 92), (cx + s * (30 + k * 9), 104 + k * 1.5)]), fill=TWD, width=lw(0.6))
        d.line(sc([(cx + s * 8, 84), (cx + s * 96, 112)]), fill=(60, 62, 68, 255), width=lw(1.4))
        d.polygon(sc([(cx + s * 4, 128), (cx + s * 16, 140), (cx + s * 4, 140)]), fill=TBLK, outline=OL)
    d.polygon(sc([(cx - 3, 160), (cx - 22, 206), (cx, 186), (cx + 22, 206), (cx + 3, 160)]), fill=TW, outline=OL)
    spine = [(cx, 46 + t * 4.6) for t in range(26)]
    top, bot = nosed(spine, [12, 18, 17, 14, 9, 5, 3], 0.16)
    body = poly(top, bot)
    out = outlined(layer_poly(body, TW), 1.0)
    veins(out, body, rnd, (cx - 26, 50, cx + 4, 160), 9)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - 9, 46), (cx + 9, 66)]), fill=(70, 72, 78, 255))
    d.polygon(sc([(cx - 3, 48), (cx, 22), (cx + 3, 48)]), fill=TBLK, outline=OL)
    for s in (-1, 1): eye(d, cx + s * 8, 58, 2.8, iris=(14, 14, 16, 255))
    return im


# ---------------- the choir tuatara
TU, TUD, TUL = (222, 212, 186, 255), (156, 144, 118, 255), (246, 240, 222, 255)
SAIL = (236, 226, 204, 200)


def lobe_fin(d, x, y, a, L, col, dark):
    """A fleshy lobe fin like a coelacanth's: a scaled stalk with a fan of rays at the end."""
    ca, sa = math.cos(math.radians(a)), math.sin(math.radians(a))
    nx, ny = -sa, ca
    stalk = [(x + nx * 5, y + ny * 5), (x + ca * L * 0.6 + nx * 4, y + sa * L * 0.6 + ny * 4), (x + ca * L * 0.6 - nx * 4, y + sa * L * 0.6 - ny * 4), (x - nx * 5, y - ny * 5)]
    fan(d, x + ca * L * 0.55, y + sa * L * 0.55, a - 34, a + 34, L * 0.6, col, dark, 6)
    d.polygon(sc(stalk), fill=col, outline=OL)
    for k in range(3):
        t = 0.15 + k * 0.17
        d.line(sc([(x + ca * L * t + nx * 4, y + sa * L * t + ny * 4), (x + ca * L * t - nx * 4, y + sa * L * t - ny * 4)]), fill=dark, width=lw(0.7))


def tuatara_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    lobe_fin(d, 152, 134, 120, 26, TUD, (120, 108, 86, 255))                                                     # far fins
    lobe_fin(d, 90, 134, 110, 24, TUD, (120, 108, 86, 255))
    spine = [(186 - t * 6.4, 126 + math.sin(t / 25 * math.pi * 1.4) * 3) for t in range(26)]
    top, bot, body = body_of(spine, [24, 26, 20, 28, 32, 30, 24, 14, 8, 4, 2], 0.1)
    tx, ty = spine[-1]
    tailfan(d, tx + 6, ty, 14, 22, TUD, TUL, 8)
    # the crest: soft spines joined by a sail of fin, from the nape to the tail
    sail = []
    for i in range(4, 24):
        x, y = at(top, spine[i][0])
        h = (8 + 22 * math.sin((i - 4) / 19.0 * math.pi) ** 0.7) * (1 - i / 34) if 4 < i < 23 else 2
        sail.append((x, y - h))
    l = new(); ld = ImageDraw.Draw(l)
    ld.polygon(sc([at(top, spine[4][0])] + sail + [at(top, spine[23][0])] + [(at(top, spine[i][0])[0], at(top, spine[i][0])[1] + 4) for i in range(23, 3, -1)]), fill=SAIL)
    for (x, y) in sail[::2]:
        bx, by = at(top, x)
        ld.line(sc([(bx, by + 2), (x - 1, y - 3)]), fill=TUD, width=lw(1.2))      # the soft spines stand just proud of it
    im.alpha_composite(outlined(l, 0.8))
    out = outlined(layer_poly(body, TU), 1.0)
    sp = new(); spd = ImageDraw.Draw(sp)
    for _ in range(90):                                                                                         # the speckle
        x, y = rnd.uniform(30, 190), rnd.uniform(108, 146)
        r = rnd.uniform(0.6, 1.6)
        spd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([TUD, (180, 168, 140, 255)]))
    for k in range(6):                                                                                          # ribs showing faintly
        x = 104 + k * 9
        spd.line(sc(spline([(x, 116), (x - 3, 128), (x, 140)], 6)), fill=(200, 188, 160, 255), width=lw(1.2))
    out.alpha_composite(clip_to(sp, body))
    soft(out, body, [([(30, 132), (200, 150)], (255, 250, 236, 140)), ([(30, 104), (200, 116)], (140, 126, 96, 100))])
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    eye(d, 178, 120, 3.4, iris=(90, 70, 30, 255))
    d.line(sc(spline([(174, 129), (180, 130), (185, 128)], 5)), fill=TUD, width=lw(1.0))                         # the mouth
    d.ellipse(sc([(172, 110), (178, 114)]), fill=(150, 190, 200, 255), outline=OL, width=lw(0.6))               # the third eye
    for k in range(4): d.line(sc(spline([(170 - k * 4, 118), (168 - k * 4, 126), (170 - k * 4, 134)], 6)), fill=TUD, width=lw(1.0))
    lobe_fin(d, 158, 140, 100, 28, TU, TUD)                                                                     # near fins
    lobe_fin(d, 96, 140, 96, 26, TU, TUD)
    return im


def tuatara_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx + math.sin(t / 25 * math.pi) * 4, 22 + t * 7.2) for t in range(26)]
    for (y, s) in ((62, -1), (62, 1), (132, -1), (132, 1)):
        lobe_fin(d, cx + s * 12, y, 90 - s * 70 + (0 if y < 100 else s * 20), 30, TUD, (120, 108, 86, 255))
    tl = spine[-1]
    d.polygon(sc([(tl[0] - 3, tl[1] - 8), (tl[0] - 14, tl[1] + 16), (tl[0], tl[1] + 10), (tl[0] + 14, tl[1] + 16), (tl[0] + 3, tl[1] - 8)]), fill=TUD, outline=OL)
    top, bot = nosed(spine, [22, 24, 18, 28, 30, 28, 20, 11, 5], 0.1)
    body = poly(top, bot)
    out = outlined(layer_poly(body, TU), 1.0)
    sp = new(); spd = ImageDraw.Draw(sp)
    for _ in range(70):
        x, y = rnd.uniform(cx - 18, cx + 18), rnd.uniform(24, 200)
        r = rnd.uniform(0.6, 1.5)
        spd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([TUD, (180, 168, 140, 255)]))
    out.alpha_composite(clip_to(sp, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for i in range(3, 23):                                                                                      # the sail seen edge on
        x, y = spine[i]
        d.line(sc([(x, y - 3), (x, y + 3)]), fill=TUL, width=lw(2.2))
    d.line(sc([spine[3], spine[22]]), fill=TUD, width=lw(0.6))
    for s in (-1, 1): eye(d, cx + s * 9, 34, 2.6, iris=(90, 70, 30, 255))
    d.ellipse(sc([(cx - 2.5, 40), (cx + 2.5, 45)]), fill=(150, 190, 200, 255), outline=OL, width=lw(0.6))
    return im


save_all('Fish_Pit_MothJelly', moth_side(random.Random(5731)), moth_top(random.Random(5731)))
save_all('Fish_Pit_MarbleCrab', tern_side(random.Random(5732)), tern_top(random.Random(5732)))
save_all('Fish_Pit_ChoirSpider', tuatara_side(random.Random(5733)), tuatara_top(random.Random(5733)))
print('ok')
