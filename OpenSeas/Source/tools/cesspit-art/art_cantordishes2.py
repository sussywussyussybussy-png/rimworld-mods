# The Cantor's table (15 Dec, PitCantorDishes.cs): seven more dishes of it. 128x128, in the cooking art's manner (as
# art_cantordishes.py): thick dark outlines, colour with soft shading and a highlight, a soft drop shadow.
#   Cooking/SignatureCantorNigiri.png    choir nigiri: eight slabs of white throat over rice in a row on a long bone board
#   Cooking/SignatureCantorTataki.png    hymn tataki: seared-rimmed slices fanned on a dark plate, ginger, onion, ponzu
#   Cooking/SignatureCantorMarrow.png    pipe marrow: two split pipe-bones, violet-tinged marrow, salt, a spoon
#   Cooking/SignatureCantorNabe.png      bone-choir nabe: a clay pot of white broth, slices, bone rings, greens
#   Cooking/SignatureCantorConsomme.png  ghost-light consomme: a clear violet-lit broth in a white bowl, one pale cut
#   Cooking/SignatureCantorAspic.png     choir aspic: pale jellies like organ pipes standing in a row on a slate
#   Cooking/SignatureCantorRequiem.png   the requiem: a lacquer tray of little plates, nine of them, and a sugared shard
#   python art_cantordishes2.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
OL = (26, 22, 24, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]
def new(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
def W(w): return max(1, int(w * S))


def shadow(im, draw_fn, a=95, blur=2.2, off=(2, 3)):
    lay = new(); draw_fn(ImageDraw.Draw(lay), off, (20, 16, 14, a))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(blur * S)))


def glow(im, box, col, blur=4):
    x0, y0, x1, y1 = box
    lay = new(); ImageDraw.Draw(lay).ellipse(sc([(x0, y0), (x1, y1)]), fill=col)
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(blur * S)))


def save(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))
    print('wrote', name)


def rot(pts, cx, cy, a):
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + (x - cx) * ca - (y - cy) * sa, cy + (x - cx) * sa + (y - cy) * ca) for x, y in pts]


def rect(cx, cy, w, h): return [(cx - w / 2, cy - h / 2), (cx + w / 2, cy - h / 2), (cx + w / 2, cy + h / 2), (cx - w / 2, cy + h / 2)]


def shade_poly(im, pts, top, bottom, outline=OL, ow=1.0):
    """a polygon filled with a vertical gradient (top to bottom colour), outlined"""
    ys = [p[1] for p in pts]; y0, y1 = min(ys), max(ys)
    grad = new(); gd = ImageDraw.Draw(grad)
    for y in range(int(y0 * S), int(y1 * S) + 1):
        t = (y / S - y0) / max(0.01, y1 - y0)
        c = tuple(int(top[k] + (bottom[k] - top[k]) * t) for k in range(4))
        gd.line([(0, y), (128 * S, y)], fill=c)
    m = Image.new('L', grad.size, 0); ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    grad.putalpha(ImageChops.multiply(grad.split()[3], m))
    im.alpha_composite(grad)
    ImageDraw.Draw(im).polygon(sc(pts), outline=outline, width=W(ow))


BONE, BONE2, BONEHI, BONED = (236, 230, 214, 255), (196, 188, 168, 255), (252, 250, 242, 255), (150, 138, 116, 255)
THROAT, THROATE, RICE, RICE2 = (250, 246, 242, 255), (214, 204, 196, 255), (248, 248, 244, 255), (214, 214, 206, 255)
VIOLET, VIOLETL = (150, 90, 230, 255), (205, 170, 255, 255)
SHISO, SHISO2, ONION, ONION2, GINGER = (80, 150, 70, 255), (50, 110, 46, 255), (110, 180, 80, 255), (200, 236, 170, 255), (240, 190, 150, 255)
SEAR, SEAR2 = (60, 40, 34, 255), (110, 70, 52, 255)
LAQ, LAQ2, LAQHI = (34, 26, 30, 255), (120, 30, 34, 255), (90, 80, 86, 255)
SLATE, SLATE2 = (60, 62, 66, 255), (40, 42, 46, 255)
CLAY, CLAY2, CLAYHI = (150, 90, 60, 255), (100, 58, 40, 255), (196, 136, 96, 255)
BROTH = (244, 240, 228, 255)


def board(im, cx, cy, w, h, a, col=BONE, col2=BONE2):
    pts = rot(rect(cx, cy, w, h), cx, cy, a)
    shadow(im, lambda d, o, c: d.polygon(sc([(x + o[0], y + o[1]) for x, y in pts]), fill=c))
    shade_poly(im, pts, col, col2, ow=1.2)
    d = ImageDraw.Draw(im)
    d.line(sc(rot([(cx - w / 2 + 3, cy - h / 2 + 2), (cx + w / 2 - 3, cy - h / 2 + 2)], cx, cy, a)), fill=BONEHI, width=W(1.0))
    return pts


def nigiri():
    im = new()
    cx, cy, a = 64, 64, math.radians(-24)
    board(im, cx, cy, 112, 40, a)
    for k in range(8):
        x = cx - 45 + k * 12.8
        # rice: a soft pillow
        rp = rot(rect(x, cy + 2, 10.5, 15), cx, cy, a)
        rp = rot(rp, *rot([(x, cy + 2)], cx, cy, a)[0], 0.0)
        shade_poly(im, rp, RICE, RICE2, ow=0.8)
        # the slab draped over it, a little longer than the rice
        sp = rot([(x - 6, cy - 7.5), (x + 6, cy - 8.5), (x + 6.5, cy + 8.5), (x - 5.5, cy + 9.5)], cx, cy, a)
        shade_poly(im, sp, (255, 252, 250, 255), (226, 218, 212, 255), ow=0.9)
        d = ImageDraw.Draw(im)
        d.line(sc(rot([(x - 4.5, cy - 6.5), (x + 4.5, cy - 7.3)], cx, cy, a)), fill=(255, 255, 255, 255), width=W(0.8))
        for g in range(3):     # the grain of the meat
            d.line(sc(rot([(x - 4 + g * 3.5, cy - 4), (x - 2.5 + g * 3.5, cy + 7)], cx, cy, a)), fill=(232, 222, 218, 255), width=W(0.5))
        sx, sy = rot([(x + 1.5, cy)], cx, cy, a)[0]
        d.ellipse(sc([(sx - 1.1, sy - 1.1), (sx + 1.1, sy + 1.1)]), fill=(150, 90, 230, 230))      # a fleck of violet salt
    save(im, 'SignatureCantorNigiri')


def tataki():
    im = new()
    cx, cy = 64, 66
    shadow(im, lambda d, o, c: d.ellipse(sc([(10 + o[0], 18 + o[1]), (118 + o[0], 116 + o[1])]), fill=c))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(10, 18), (118, 116)]), fill=SLATE2, outline=OL, width=W(1.3))
    d.ellipse(sc([(15, 22), (113, 110)]), fill=SLATE)
    d.arc(sc([(13, 20), (115, 114)]), 200, 290, fill=(110, 112, 118, 255), width=W(1.2))
    for k in range(9):         # the slices, fanned
        ang = math.radians(-150 + k * 15)
        px, py = cx + math.cos(ang) * 22, cy + 6 + math.sin(ang) * 18
        sl = rot(rect(px, py, 11, 26), px, py, ang + math.pi / 2)
        lay = new(); ld = ImageDraw.Draw(lay)
        ld.polygon(sc(sl), fill=SEAR, outline=OL)
        inner = rot(rect(px, py, 7.5, 22), px, py, ang + math.pi / 2)
        ld.polygon(sc(inner), fill=(246, 214, 212, 255))
        core = rot(rect(px, py, 4, 18), px, py, ang + math.pi / 2)
        ld.polygon(sc(core), fill=(252, 236, 236, 255))
        im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    gx, gy = 64, 82          # ginger and onion in the middle
    d.ellipse(sc([(gx - 9, gy - 6), (gx + 9, gy + 6)]), fill=GINGER, outline=OL, width=W(0.8))
    d.ellipse(sc([(gx - 5, gy - 4), (gx + 3, gy + 1)]), fill=(250, 220, 190, 255))
    rnd = random.Random(7)
    for k in range(8):
        x, y = gx + rnd.uniform(-14, 14), gy + 8 + rnd.uniform(-3, 4)
        d.ellipse(sc([(x - 2, y - 1.6), (x + 2, y + 1.6)]), fill=ONION, outline=OL, width=W(0.5))
        d.ellipse(sc([(x - 0.7, y - 0.6), (x + 0.7, y + 0.6)]), fill=ONION2)
    px, py = 100, 102         # the ponzu
    d.ellipse(sc([(px - 12, py - 8), (px + 12, py + 8)]), fill=BONE2, outline=OL, width=W(1.0))
    d.ellipse(sc([(px - 9, py - 5.5), (px + 9, py + 5.5)]), fill=(130, 80, 40, 255))
    d.arc(sc([(px - 7, py - 4), (px + 7, py + 4)]), 200, 280, fill=(200, 150, 100, 255), width=W(1.0))
    save(im, 'SignatureCantorTataki')


def pipe_bone(im, cx, cy, ln, wd, a):
    outer = rot(rect(cx, cy, ln, wd), cx, cy, a)
    shadow(im, lambda d, o, c: d.polygon(sc([(x + o[0], y + o[1]) for x, y in outer]), fill=c))
    shade_poly(im, outer, BONE, BONED, ow=1.2)
    # the split: the hollow, with the marrow in it
    inner = rot(rect(cx, cy, ln - 8, wd - 6), cx, cy, a)
    shade_poly(im, inner, (190, 150, 210, 255), (130, 90, 160, 255), ow=0.8)
    lay = new(); ld = ImageDraw.Draw(lay)
    for k in range(5):
        x = cx - (ln - 14) / 2 + k * (ln - 14) / 4
        p = rot([(x, cy)], cx, cy, a)[0]
        ld.ellipse(sc([(p[0] - 3.2, p[1] - 2.2), (p[0] + 3.2, p[1] + 2.2)]), fill=(230, 200, 245, 200))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(1.2 * S)))
    d = ImageDraw.Draw(im)
    d.line(sc(rot([(cx - ln / 2 + 3, cy - wd / 2 + 1.2), (cx + ln / 2 - 3, cy - wd / 2 + 1.2)], cx, cy, a)), fill=BONEHI, width=W(0.9))
    # the bone's ends, rings
    for e in (-1, 1):
        p = rot([(cx + e * ln / 2, cy)], cx, cy, a)[0]
        d.ellipse(sc([(p[0] - 3, p[1] - wd / 2 - 0.5), (p[0] + 3, p[1] + wd / 2 + 0.5)]), fill=BONE2, outline=OL, width=W(0.9))
        d.ellipse(sc([(p[0] - 1.4, p[1] - wd / 4), (p[0] + 1.4, p[1] + wd / 4)]), fill=(110, 80, 70, 255))


def marrow():
    im = new()
    board(im, 64, 70, 116, 70, math.radians(-8), col=(120, 84, 60, 255), col2=(84, 56, 40, 255))      # a wooden board
    pipe_bone(im, 58, 56, 86, 18, math.radians(-14))
    pipe_bone(im, 66, 84, 86, 18, math.radians(-6))
    d = ImageDraw.Draw(im)
    rnd = random.Random(3)
    for k in range(14):        # coarse salt
        x, y = rnd.uniform(26, 98), rnd.uniform(46, 96)
        d.rectangle(sc([(x, y), (x + 1.4, y + 1.2)]), fill=(250, 250, 250, 255))
    # a spoon
    sp = [(98, 28), (118, 16)]
    d.line(sc(sp), fill=OL, width=W(3.2)); d.line(sc(sp), fill=(200, 200, 206, 255), width=W(1.8))
    d.ellipse(sc([(88, 26), (100, 36)]), fill=(200, 200, 206, 255), outline=OL, width=W(1.0))
    d.arc(sc([(90, 27), (98, 33)]), 200, 280, fill=(250, 250, 255, 255), width=W(0.8))
    save(im, 'SignatureCantorMarrow')


def nabe():
    im = new()
    shadow(im, lambda d, o, c: d.ellipse(sc([(8 + o[0], 22 + o[1]), (120 + o[0], 120 + o[1])]), fill=c))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(8, 22), (120, 120)]), fill=CLAY2, outline=OL, width=W(1.4))
    d.ellipse(sc([(12, 24), (116, 108)]), fill=CLAY)
    d.arc(sc([(10, 23), (118, 114)]), 195, 300, fill=CLAYHI, width=W(1.6))
    d.ellipse(sc([(18, 30), (110, 102)]), fill=BROTH, outline=OL, width=W(0.9))
    glow(im, (30, 40, 98, 92), (255, 255, 250, 120), 5)
    d = ImageDraw.Draw(im)
    # slices of throat
    for k, (x, y, a) in enumerate([(40, 50, -0.4), (56, 44, 0.1), (74, 48, 0.5), (34, 70, -0.1)]):
        sl = rot(rect(x, y, 18, 9), x, y, a)
        shade_poly(im, sl, (255, 252, 250, 255), (228, 220, 214, 255), ow=0.9)
    # bone rings
    d = ImageDraw.Draw(im)
    for (bx, by) in [(80, 72), (62, 82)]:
        d.ellipse(sc([(bx - 8.5, by - 6.5), (bx + 8.5, by + 6.5)]), fill=(228, 220, 198, 255), outline=OL, width=W(1.0))
        d.ellipse(sc([(bx - 4.2, by - 3.2), (bx + 4.2, by + 3.2)]), fill=(170, 120, 200, 255), outline=OL, width=W(0.6))
        d.arc(sc([(bx - 7, by - 5.2), (bx + 7, by + 5.2)]), 200, 280, fill=(250, 246, 232, 255), width=W(0.9))
    # tofu
    for (tx, ty) in [(90, 54), (46, 86)]:
        shade_poly(im, rect(tx, ty, 11, 9), (252, 250, 240, 255), (222, 218, 200, 255), ow=0.8)
    # greens
    d = ImageDraw.Draw(im)
    for (gx, gy, a) in [(28, 58, 0.6), (96, 76, -0.5), (54, 66, 0.2)]:
        leaf = [(gx + 8 * math.cos(t) * (1 - 0.35 * abs(math.sin(t))), gy + 4.5 * math.sin(t)) for t in [i * 2 * math.pi / 24 for i in range(24)]]
        leaf = rot(leaf, gx, gy, a)
        d.polygon(sc(leaf), fill=SHISO, outline=OL)
        d.line(sc(rot([(gx - 7, gy), (gx + 7, gy)], gx, gy, a)), fill=SHISO2, width=W(0.7))
    # steam
    lay = new(); ld = ImageDraw.Draw(lay)
    for k in range(3):
        x0 = 44 + k * 18
        pts = [(x0 + math.sin(t * 0.5 + k) * 3, 30 - t * 2.4) for t in range(10)]
        ld.line(sc(pts), fill=(255, 255, 255, 120), width=W(2.2))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(1.2 * S)))
    save(im, 'SignatureCantorNabe')


def consomme():
    im = new()
    shadow(im, lambda d, o, c: d.ellipse(sc([(10 + o[0], 26 + o[1]), (118 + o[0], 116 + o[1])]), fill=c))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(10, 26), (118, 116)]), fill=BONE2, outline=OL, width=W(1.3))
    d.ellipse(sc([(14, 28), (114, 104)]), fill=BONE)
    d.arc(sc([(12, 27), (116, 112)]), 200, 300, fill=BONEHI, width=W(1.5))
    d.ellipse(sc([(22, 34), (106, 96)]), fill=(70, 50, 100, 255), outline=OL, width=W(0.9))
    glow(im, (30, 40, 98, 90), (170, 120, 255, 170), 6)
    glow(im, (48, 52, 80, 78), (230, 210, 255, 150), 4)
    # the one cut of throat, translucent
    lay = new(); ld = ImageDraw.Draw(lay)
    sl = rot(rect(64, 64, 30, 13), 64, 64, -0.25)
    ld.polygon(sc(sl), fill=(250, 244, 255, 200), outline=(200, 180, 230, 255))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    d.line(sc(rot([(51, 59), (77, 59)], 64, 64, -0.25)), fill=(255, 255, 255, 255), width=W(0.8))
    # a single chive and two drops of oil
    d.line(sc([(70, 76), (90, 70)]), fill=OL, width=W(2.0)); d.line(sc([(70, 76), (90, 70)]), fill=ONION, width=W(1.1))
    for (x, y) in [(40, 72), (86, 50)]:
        d.ellipse(sc([(x - 2.4, y - 1.8), (x + 2.4, y + 1.8)]), outline=(220, 200, 255, 255), width=W(0.6))
    # cold steam
    lay = new(); ld = ImageDraw.Draw(lay)
    for k in range(2):
        x0 = 54 + k * 18
        ld.line(sc([(x0 + math.sin(t * 0.6 + k) * 3, 34 - t * 2.5) for t in range(9)]), fill=(210, 190, 255, 110), width=W(2.0))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(1.2 * S)))
    save(im, 'SignatureCantorConsomme')


def aspic():
    im = new()
    cx, cy, a = 64, 78, math.radians(-6)
    board(im, cx, cy, 116, 38, a, col=SLATE, col2=SLATE2)
    hs = [34, 44, 52, 58, 52, 44, 34]
    for k, h in enumerate(hs):
        x = 22 + k * 14
        base = cy + 6 + (x - cx) * math.tan(a)
        pts = [(x - 5.5, base), (x - 5.5, base - h + 5), (x - 3, base - h), (x + 3, base - h), (x + 5.5, base - h + 5), (x + 5.5, base)]
        lay = new()
        shade_poly(lay, pts, (246, 236, 214, 215), (214, 196, 170, 235), ow=1.0)
        ld = ImageDraw.Draw(lay)
        # cubes of throat and a fleck of fin set in the jelly
        rnd = random.Random(k)
        for q in range(3):
            yy = base - 6 - q * (h - 12) / 3 - rnd.uniform(0, 3)
            ld.rectangle(sc([(x - 2.5 + rnd.uniform(-1, 1), yy - 2.5), (x + 2.5 + rnd.uniform(-1, 1), yy + 2.5)]), fill=(255, 252, 248, 220))
        ld.ellipse(sc([(x - 1.5, base - h * 0.55 - 1.5), (x + 1.5, base - h * 0.55 + 1.5)]), fill=(170, 120, 220, 200))
        ld.line(sc([(x - 3.6, base - h + 4), (x - 3.6, base - 3)]), fill=(255, 255, 255, 190), width=W(0.9))
        # the pipe's mouth, a dark slot like an organ pipe's
        ld.polygon(sc([(x - 3, base - h * 0.3), (x + 3, base - h * 0.3), (x + 2, base - h * 0.3 - 3), (x - 2, base - h * 0.3 - 3)]), fill=(120, 96, 80, 200))
        im.alpha_composite(lay)
    save(im, 'SignatureCantorAspic')


def requiem():
    im = new()
    tray = rect(64, 66, 118, 96)
    shadow(im, lambda d, o, c: d.rounded_rectangle(sc([(5 + o[0], 18 + o[1]), (123 + o[0], 114 + o[1])]), radius=6 * S, fill=c))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(5, 18), (123, 114)]), radius=6 * S, fill=LAQ, outline=OL, width=W(1.4))
    d.rounded_rectangle(sc([(9, 21), (119, 110)]), radius=5 * S, fill=LAQ2)
    d.line(sc([(12, 22.5), (116, 22.5)]), fill=(170, 60, 64, 255), width=W(1.0))
    cells = [(26, 38), (64, 38), (102, 38), (26, 66), (64, 66), (102, 66), (26, 94), (64, 94), (102, 94)]
    for i, (x, y) in enumerate(cells):
        d = ImageDraw.Draw(im)
        d.ellipse(sc([(x - 15, y - 11.5), (x + 15, y + 11.5)]), fill=BONE2, outline=OL, width=W(1.0))
        d.ellipse(sc([(x - 13, y - 10), (x + 13, y + 9)]), fill=BONE)
        d.arc(sc([(x - 14, y - 11), (x + 14, y + 10)]), 200, 290, fill=BONEHI, width=W(0.8))
        if i == 0:      # usuzukuri: thin slices in a row
            for k in range(4): d.ellipse(sc([(x - 10 + k * 5, y - 4), (x - 4 + k * 5, y + 4)]), fill=(250, 246, 240, 210), outline=THROATE, width=W(0.4))
        elif i == 1:    # nigiri
            for k in range(2):
                xx = x - 5 + k * 10
                shade_poly(im, rect(xx, y + 1, 7, 9), RICE, RICE2, ow=0.6)
                shade_poly(im, rect(xx, y - 1, 8, 10), (255, 252, 250, 255), (226, 218, 212, 255), ow=0.7)
        elif i == 2:    # tataki
            for k in range(3):
                xx = x - 6 + k * 6
                shade_poly(im, rect(xx, y, 5, 12), SEAR2, SEAR, ow=0.6)
                ImageDraw.Draw(im).rectangle(sc([(xx - 1.3, y - 4.5), (xx + 1.3, y + 4.5)]), fill=(246, 214, 212, 255))
        elif i == 3:    # aspic
            for k in range(3):
                xx = x - 6 + k * 6; h = 12 + 3 * (k == 1)
                shade_poly(im, [(xx - 2.5, y + 4), (xx - 2.5, y + 4 - h), (xx + 2.5, y + 4 - h), (xx + 2.5, y + 4)], (246, 236, 214, 230), (214, 196, 170, 240), ow=0.6)
        elif i == 4:    # consomme
            d.ellipse(sc([(x - 9, y - 6.5), (x + 9, y + 6.5)]), fill=(70, 50, 100, 255), outline=OL, width=W(0.6))
            glow(im, (x - 7, y - 5, x + 7, y + 5), (180, 130, 255, 170), 2.5)
        elif i == 5:    # marrow in its pipe
            pts = rot(rect(x, y, 22, 7), x, y, -0.3)
            shade_poly(im, pts, BONE, BONED, ow=0.8)
            shade_poly(im, rot(rect(x, y, 17, 3.6), x, y, -0.3), (200, 160, 220, 255), (140, 100, 170, 255), ow=0.4)
        elif i == 6:    # nabe, a little clay bowl of it
            d.ellipse(sc([(x - 10, y - 7.5), (x + 10, y + 7.5)]), fill=CLAY, outline=OL, width=W(0.8))
            d.ellipse(sc([(x - 7.5, y - 5.5), (x + 7.5, y + 5)]), fill=BROTH)
            d.ellipse(sc([(x - 3, y - 2.4), (x + 3, y + 2.4)]), fill=(228, 220, 198, 255), outline=OL, width=W(0.4))
        elif i == 7:    # rice with broth
            d.ellipse(sc([(x - 9, y - 6.5), (x + 9, y + 6.5)]), fill=LAQ, outline=OL, width=W(0.7))
            d.ellipse(sc([(x - 7, y - 5), (x + 7, y + 4.5)]), fill=RICE)
            glow(im, (x - 5, y - 3, x + 5, y + 3), (255, 250, 230, 150), 1.5)
        else:           # the last note: a sugared shard of pipe-bone, ringing
            sh = [(x - 7, y + 4), (x - 2, y - 8), (x + 1, y - 7), (x + 7, y + 5), (x + 1, y + 2)]
            glow(im, (x - 12, y - 10, x + 12, y + 10), (190, 150, 255, 150), 3)
            shade_poly(im, sh, (255, 255, 255, 255), (220, 210, 240, 255), ow=0.8)
            dd = ImageDraw.Draw(im)
            for k in range(6):
                rr = random.Random(k)
                xx, yy = x + rr.uniform(-5, 5), y + rr.uniform(-5, 4)
                dd.point((xx * S, yy * S), fill=(255, 255, 255, 255))
            for e in (-1, 1):
                dd.arc(sc([(x - 13 - e * 0, y - 9), (x + 13, y + 9)]), 300 if e > 0 else 120, 340 if e > 0 else 160, fill=(220, 200, 255, 220), width=W(0.7))
    save(im, 'SignatureCantorRequiem')


which = sys.argv[2:] or ['nigiri', 'tataki', 'marrow', 'nabe', 'consomme', 'aspic', 'requiem']
for w in which: globals()[w]()
