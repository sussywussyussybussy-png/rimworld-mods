# The Widower (PitWidower.cs), the sponge cathedral's leviathan: a basket shrimp the size of a cart, pale and glassy so
# its slow pink heart and dark gut show through, a long saw-toothed rostrum, two great black eyes on stalks, long white
# feelers trailing back over it, thin walking legs and swimmerets, a tail fan, and on its back the broken lattice of the
# glass sponge it lived in, grown into its shell and trailing off behind like a veil; its veil cut off and stood up as a
# trophy (OS_PitWidowerVeil, with the two little cast shells inside), and its two dishes, widower amaebi (glassy tail
# pieces laid in pairs over two mounds of rice, pink roe, a fan of white feelers) and fried widower heads (crisp pieces
# of shell in a woven kelp basket, lime, coarse salt).
#   python art_widower.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

SH, SHD, SHL = (214, 230, 228, 225), (150, 178, 182, 235), (240, 248, 246, 230)     # glassy shell, its shadow, its shine
HEART, GUT = (255, 120, 150, 255), (120, 90, 80, 200)
GLASS, GLASSD = (226, 244, 250, 255), (150, 196, 214, 255)
LEG = (196, 214, 214, 235)


def sidebody(spine, ws, nose):
    top, bot = nosed(spine, ws, nose)
    if sum(p[1] for p in top) > sum(p[1] for p in bot): top, bot = bot, top
    return top, bot


def at(line, x): return min(line, key=lambda q: abs(q[0] - x))


def lattice(d, box, step, rnd, col, dcol, jag_top=True, w=1.0):
    """A woven glass lattice in a box: the square mesh and the diagonals over it, broken off jagged along the top."""
    x0, y0, x1, y1 = box
    x = x0
    while x <= x1 + 0.1:
        ytop = y0 + (rnd.uniform(0, step * 1.6) if jag_top else 0)
        d.line(sc([(x, ytop), (x, y1)]), fill=col, width=max(1, int(w * S)))
        x += step
    y = y0 + step
    while y <= y1 + 0.1:
        d.line(sc([(x0, y), (x1, y)]), fill=col, width=max(1, int(w * S)))
        y += step
    k = x0 - (y1 - y0)
    while k < x1:
        a0 = (max(x0, k), y1 - (max(x0, k) - k)); a1 = (min(x1, k + (y1 - y0)), y1 - (min(x1, k + (y1 - y0)) - k))
        if a0[1] > y0 + step * 0.6: d.line(sc([a0, (a1[0], max(a1[1], y0 + step * 0.6))]), fill=dcol, width=max(1, int(w * 0.6 * S)))
        k += step * 2


def widower_side(rnd):
    # head first (at the right): the carapace, then the abdomen curving down and back to the tail fan at the left
    spine = [(190 - t * 5.6, 104 - 6 * math.sin(min(1.0, t / 14.0) * math.pi) + max(0.0, (t - 12)) ** 1.45 * 1.0) for t in range(30)]
    ws = [28, 42, 44, 38, 31, 24, 17, 11]
    top, bot = sidebody(spine, ws, 0.12)
    body = poly(top, bot)
    tx, ty = spine[-1]
    back = new(); bd = ImageDraw.Draw(back)
    # the long white feelers, trailing back over it, and the two short pairs in front
    for (k, dy) in ((0, -2), (1, 4)):
        pts = spline([(204, 100 + dy), (214, 80 + dy * 2), (190, 46 + dy * 3), (120, 30 + dy * 4), (40, 38 + dy * 5), (8, 62 + dy * 4)], 12)
        bd.line(sc(pts), fill=(240, 244, 240, 255), width=max(1, int(1.3 * S)))
    for (a, b) in (((206, 108), (222, 92)), ((206, 110), (224, 102))):
        bd.line(sc(spline([a, ((a[0] + b[0]) / 2 + 2, a[1] - 6), b], 6)), fill=(230, 236, 232, 255), width=max(1, int(1.1 * S)))
    # the walking legs, thin and jointed, and the swimmerets under the abdomen
    for k in range(5):
        b = at(bot, 172 - k * 9)
        kx, ky = b[0] + 6 - k, b[1] + 16
        bd.line(sc([(b[0], b[1] - 2), (kx, ky), (kx - 4 - k, ky + 18)]), fill=LEG, width=max(1, int(1.5 * S)))
    for k in range(5):
        b = at(bot, 120 - k * 13)
        bd.polygon(sc([(b[0] + 3, b[1] - 2), (b[0] - 2, b[1] + 11), (b[0] - 7, b[1] + 10), (b[0] - 3, b[1] - 2)]), fill=LEG)
    # the tail fan
    for (a, L) in ((-1.0, 24), (-0.45, 30), (0.1, 30), (0.65, 24)):          # the tail fan, its blades spread
        ang = math.atan2(ty - spine[-4][1], tx - spine[-4][0]) + a
        ex, ey = tx + math.cos(ang) * L, ty + math.sin(ang) * L
        nx, ny = -math.sin(ang) * 4.5, math.cos(ang) * 4.5
        bd.polygon(sc([(tx + nx * 0.4, ty + ny * 0.4), (ex + nx, ey + ny), (ex + math.cos(ang) * 4, ey + math.sin(ang) * 4), (ex - nx, ey - ny), (tx - nx * 0.4, ty - ny * 0.4)]), fill=SH, outline=SHD)
    im = new()
    im.alpha_composite(outlined(back, 0.8))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=SH)
    im.alpha_composite(outlined(b, 1.0))
    sh = new(); shd = ImageDraw.Draw(sh)
    shd.line(sc(top), fill=SHL, width=int(10 * S)); shd.line(sc(bot), fill=SHD, width=int(12 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(4 * S)), body))
    # what shows through: the dark gut down its length, and its slow pink heart behind the head
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc(spline([(176, 100), (140, 98), (100, 104), (64, 126), (38, 152)], 10)), fill=GUT, width=int(3 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1 * S)), body))
    glowdot(im, 156, 96, 10, (255, 110, 150, 150), 5)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(149, 90), (163, 102)]), fill=HEART, outline=(200, 70, 100, 255), width=max(1, int(0.8 * S)))
    d.ellipse(sc([(152, 92), (156, 95)]), fill=(255, 200, 214, 255))
    # the segments of the abdomen, and the carapace's edge
    for k in range(6):
        p0, p1 = at(top, 134 - k * 14), at(bot, 130 - k * 14)
        d.line(sc(spline([p0, ((p0[0] + p1[0]) / 2 + 4, (p0[1] + p1[1]) / 2), p1], 6)), fill=SHD, width=max(1, int(1.1 * S)))
    d.line(sc(spline([at(top, 146), (150, 104), (146, 122), at(bot, 148)], 8)), fill=SHD, width=max(1, int(1.4 * S)))
    # the saw-toothed rostrum out over its eyes
    rx = at(top, 186)
    ros = [(rx[0] - 6, rx[1] + 2), (rx[0] + 30, rx[1] - 6), (rx[0] + 32, rx[1] - 4), (rx[0] + 2, rx[1] + 8)]
    d.polygon(sc(ros), fill=SH, outline=OL)
    for k in range(5):
        x = rx[0] + 2 + k * 6
        y = rx[1] + 1 - k * 1.6
        d.polygon(sc([(x, y), (x + 2, y - 4), (x + 4, y - 0.6)]), fill=SH, outline=OL)
    # the great black eyes on stalks
    d.line(sc([(190, 102), (200, 92)]), fill=OL, width=int(3.4 * S))
    d.line(sc([(190, 102), (200, 92)]), fill=SH, width=int(2 * S))
    d.ellipse(sc([(193, 82), (209, 98)]), fill=(16, 16, 20, 255), outline=OL, width=max(1, int(0.8 * S)))
    d.ellipse(sc([(197, 85), (202, 90)]), fill=(200, 220, 230, 255))
    # the veil: the broken glass lattice grown into its back, trailing up and behind it, jagged where it broke
    v = new(); vd = ImageDraw.Draw(v)
    vpoly = [at(top, 160), (150, 52), (120, 40), (84, 44), (54, 60), (34, 84), at(top, 70), at(top, 110)]
    vd.polygon(sc(vpoly), fill=(200, 230, 240, 70))
    lattice(vd, (30, 36, 166, 118), 9, rnd, GLASS, GLASSD)
    mk = Image.new('L', v.size, 0); ImageDraw.Draw(mk).polygon(sc(vpoly), fill=255)
    v.putalpha(ImageChops.multiply(v.split()[3], mk))
    im.alpha_composite(outlined(v, 0.5))
    d = ImageDraw.Draw(im)
    for k in range(7):                                                    # the jagged broken rim along the top of it
        x = 46 + k * 15 + rnd.uniform(-3, 3); y = 46 + abs(k - 3.5) * 3 + rnd.uniform(-2, 2)
        d.polygon(sc([(x - 3, y + 4), (x, y - 7 - rnd.uniform(0, 5)), (x + 3, y + 4)]), fill=GLASS, outline=GLASSD)
    return im


def widower_top(rnd):
    cx = 112
    im = new()
    back = new(); bd = ImageDraw.Draw(back)
    for s in (-1, 1):                                                     # the long feelers, swept back either side
        bd.line(sc(spline([(cx + s * 4, 26), (cx + s * 24, 16), (cx + s * 50, 40), (cx + s * 60, 120), (cx + s * 50, 208)], 12)), fill=(240, 244, 240, 255), width=max(1, int(1.3 * S)))
        for k in range(5):                                                # the walking legs
            y = 62 + k * 10
            bd.line(sc([(cx + s * 16, y), (cx + s * 34, y + 4 - k), (cx + s * 42, y + 14)]), fill=LEG, width=max(1, int(1.5 * S)))
    bd.polygon(sc([(cx - 6, 186), (cx - 26, 214), (cx - 8, 220), (cx, 210), (cx + 8, 220), (cx + 26, 214), (cx + 6, 186)]), fill=SH)    # the tail fan
    im.alpha_composite(outlined(back, 0.8))
    spine = [(cx, 30 + t * 5.4) for t in range(30)]
    top, bot = nosed(spine, [22, 32, 30, 26, 22, 18, 14, 10], 0.1)
    body = poly(top, bot)
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=SH)
    im.alpha_composite(outlined(b, 1.0))
    sh = new(); ImageDraw.Draw(sh).line(sc([(cx, 30), (cx, 190)]), fill=SHL, width=int(8 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(3 * S)), body))
    g = new(); ImageDraw.Draw(g).line(sc([(cx, 60), (cx, 180)]), fill=GUT, width=int(3 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1 * S)), body))
    glowdot(im, cx, 66, 9, (255, 110, 150, 150), 4)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - 6, 60), (cx + 6, 72)]), fill=HEART, outline=(200, 70, 100, 255))
    for k in range(6):                                                    # the abdomen's segments
        y = 96 + k * 14
        d.arc(sc([(cx - 22, y - 8), (cx + 22, y + 8)]), 20, 160, fill=SHD, width=max(1, int(1.1 * S)))
    d.polygon(sc([(cx - 3, 32), (cx, 4), (cx + 3, 32)]), fill=SH, outline=OL)          # the rostrum
    for s in (-1, 1):                                                     # the eyes on their stalks
        d.line(sc([(cx + s * 8, 36), (cx + s * 18, 28)]), fill=OL, width=int(3 * S))
        d.ellipse(sc([(cx + s * 18 - 6, 22), (cx + s * 18 + 6, 34)]), fill=(16, 16, 20, 255), outline=OL)
    # the veil over its back, a broken basket seen from above, trailing behind
    v = new(); vd = ImageDraw.Draw(v)
    vpoly = [(cx - 30, 70), (cx + 30, 70), (cx + 40, 150), (cx + 24, 196), (cx - 24, 196), (cx - 40, 150)]
    vd.polygon(sc(vpoly), fill=(200, 230, 240, 70))
    lattice(vd, (cx - 42, 62, cx + 42, 200), 9, rnd, GLASS, GLASSD, jag_top=False)
    mk = Image.new('L', v.size, 0); ImageDraw.Draw(mk).polygon(sc(vpoly), fill=255)
    v.putalpha(ImageChops.multiply(v.split()[3], mk))
    im.alpha_composite(outlined(v, 0.5))
    return im


def veil_trophy():
    rnd = random.Random(8201)
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(20, 104), (108, 124)]), fill=(0, 0, 0, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(30, 104), (98, 104), (104, 116), (24, 116)]), fill=(64, 42, 28, 255), outline=OL)       # a dark wooden stand
    d.polygon(sc([(24, 116), (104, 116), (104, 121), (24, 121)]), fill=(48, 32, 20, 255), outline=OL)
    # the basket: a tall hollow vase of woven glass, wider at the top, broken off jagged
    v = Image.new('RGBA', im.size, (0, 0, 0, 0)); vd = ImageDraw.Draw(v)
    vpoly = [(48, 104), (80, 104), (88, 60), (92, 22), (36, 22), (40, 60)]
    vd.polygon(sc(vpoly), fill=(200, 232, 242, 90))
    # the two little cast shells inside, where they lived
    for (x, y, f) in ((58, 82, 1), (70, 88, -1)):
        vd.arc(sc([(x - 8, y - 5), (x + 8, y + 5)]), 200 if f > 0 else -20, 360 if f > 0 else 160, fill=(250, 214, 196, 255), width=int(2.2 * S))
        vd.ellipse(sc([(x + f * 6 - 2, y - 6), (x + f * 6 + 2, y - 2)]), fill=(250, 214, 196, 255))
    lattice(vd, (34, 22, 94, 104), 7, rnd, GLASS, GLASSD, jag_top=False, w=0.8)
    mk = Image.new('L', v.size, 0); ImageDraw.Draw(mk).polygon(sc(vpoly), fill=255)
    v.putalpha(ImageChops.multiply(v.split()[3], mk))
    im.alpha_composite(outlined(v, 0.6))
    d = ImageDraw.Draw(im)
    for k in range(8):                                                    # the jagged broken rim
        x = 38 + k * 7.4; h = rnd.uniform(4, 14)
        d.polygon(sc([(x - 3, 24), (x + rnd.uniform(-1, 1), 24 - h), (x + 3, 24)]), fill=GLASS, outline=GLASSD)
    d.line(sc([(44, 30), (50, 96)]), fill=(255, 255, 255, 180), width=max(1, int(1 * S)))
    return im.resize((256, 256), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def amaebi():
    rnd = random.Random(8202)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 40), (120, 124)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(8, 36), (116, 116)]), radius=10 * S, fill=(40, 36, 44, 255), outline=OL, width=int(1.2 * S))   # a dark plate
    for (cx, cy) in ((40, 80), (82, 70)):                                 # two mounds of rice, a pair of glassy tail pieces over each
        d.ellipse(sc([(cx - 20, cy - 8), (cx + 20, cy + 16)]), fill=(244, 242, 236, 255), outline=OL)
        for _ in range(14):
            x, y = cx + rnd.uniform(-16, 16), cy + rnd.uniform(-4, 12)
            d.ellipse(sc([(x - 1.6, y - 1), (x + 1.6, y + 1)]), outline=(214, 210, 200, 255))
        for (dy, sk) in ((-3, -1), (5, 1)):                                 # the pair of glassy tail pieces draped over the mound
            pts = spline([(cx - 22, cy + dy + 4 + sk), (cx - 10, cy + dy - 4), (cx + 6, cy + dy - 5), (cx + 22, cy + dy + 2 - sk)], 8)
            low = spline([(cx + 21, cy + dy + 8 - sk), (cx + 6, cy + dy + 3), (cx - 10, cy + dy + 4), (cx - 21, cy + dy + 10 + sk)], 8)
            d.polygon(sc(pts + low), fill=(250, 222, 222, 230), outline=OL)
            for k in range(4):
                x = cx - 12 + k * 8
                d.line(sc([(x, cy + dy - 3), (x + 3, cy + dy + 4)]), fill=(240, 170, 176, 255), width=max(1, int(0.8 * S)))
            d.line(sc(spline([(cx - 16, cy + dy + 1), (cx, cy + dy - 2), (cx + 16, cy + dy)], 6)), fill=(255, 250, 250, 220), width=max(1, int(0.8 * S)))
        for _ in range(9):                                                # the pink roe scattered over them
            x, y = cx + rnd.uniform(-14, 14), cy + rnd.uniform(-6, 8)
            d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=(255, 120, 150, 255))
    for k in range(5):                                                    # a fan of its white feelers
        a = -0.9 + k * 0.18
        d.line(sc(spline([(100, 108), (100 + math.cos(a) * 8, 108 + math.sin(a) * 30), (104 + math.cos(a) * 16, 106 + math.sin(a) * 60)], 6)), fill=(244, 244, 240, 255), width=max(1, int(0.9 * S)))
    dsave(im, 'SignatureWidower')


def heads():
    rnd = random.Random(8203)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 50), (120, 124)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    # a basket woven of kelp
    d.ellipse(sc([(12, 46), (116, 120)]), fill=(70, 84, 40, 255), outline=OL, width=int(1.2 * S))
    for k in range(9):
        d.arc(sc([(12 + k * 2, 46 + k * 2), (116 - k * 2, 120 - k * 2)]), 0, 360, fill=(96, 112, 52, 255) if k % 2 else (58, 70, 32, 255), width=max(1, int(1 * S)))
    for k in range(12):
        a = k * math.pi / 6
        d.line(sc([(64 + math.cos(a) * 44, 83 + math.sin(a) * 30), (64 + math.cos(a) * 52, 83 + math.sin(a) * 37)]), fill=(46, 56, 26, 255), width=max(1, int(1.4 * S)))
    # the fried pieces of head, shell and all, crisp and golden, an eye and a feeler here and there
    for _ in range(11):
        x, y = rnd.uniform(34, 94), rnd.uniform(64, 102)
        r = rnd.uniform(7, 11)
        pts = [(x + math.cos(t) * r * rnd.uniform(0.7, 1.1), y + math.sin(t) * r * 0.7 * rnd.uniform(0.7, 1.1)) for t in [k * math.pi / 4 for k in range(8)]]
        d.polygon(sc(pts), fill=(226, 168, 92, 255), outline=OL)
        d.line(sc([(x - r * 0.5, y - 1), (x + r * 0.4, y - 3)]), fill=(250, 214, 150, 255), width=max(1, int(1 * S)))
        if rnd.random() < 0.4: d.ellipse(sc([(x + 2, y - 2), (x + 5, y + 1)]), fill=(20, 18, 20, 255))
        if rnd.random() < 0.3: d.line(sc([(x, y), (x + rnd.uniform(-14, 14), y - rnd.uniform(10, 20))]), fill=(240, 200, 140, 255), width=max(1, int(0.8 * S)))
    for _ in range(18):                                                   # coarse salt
        x, y = rnd.uniform(34, 94), rnd.uniform(60, 104)
        d.rectangle(sc([(x, y), (x + 1.4, y + 1.4)]), fill=(250, 250, 250, 255))
    d.chord(sc([(88, 30), (120, 62)]), 140, 320, fill=(150, 200, 70, 255), outline=OL)                 # a wedge of lime
    d.chord(sc([(91, 33), (117, 59)]), 140, 320, fill=(214, 240, 150, 255))
    dsave(im, 'SignatureWidowerHeads')


save_all('Fish_Pit_Widower', widower_side(random.Random(8200)), widower_top(random.Random(8200)))
veil_trophy().save(os.path.join(T, 'Cesspit', 'PitWidowerVeil.png'))
amaebi()
heads()
print('ok')
