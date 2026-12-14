# The Old Light (leviathan 39, the drowned lighthouse, 14 Dec): a giant squid as tall as the tower, its mantle banded
# red and white like the lighthouse, its fins at the mantle's tip spread like the lantern room's roof, one great eye
# ringed in glass like a Fresnel lens with the lamp lit in it, its arms reaching forward and its two long tentacles.
# Also its lens on a brass lamp stand, as a plaque (OS_PitOldLightLens), and its two dishes: old light ikayaki (rings
# grilled on skewers, brushed with soy) and old light ika somen (raw threads fine as rays of light, fanned round a quail
# yolk like a lamp).
#   python art_oldlight.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

RED, REDD, REDL = (196, 44, 40, 255), (120, 22, 24, 255), (232, 96, 84, 255)
WHT, WHTD = (240, 234, 226, 255), (186, 176, 168, 255)
SKIN, SKIND, SKINL = (214, 120, 104, 255), (150, 70, 64, 255), (238, 170, 150, 255)
GLASS, GLASSL, GLASSD = (190, 220, 226, 255), (236, 250, 252, 255), (110, 150, 160, 255)
LAMP, LAMPL = (255, 226, 140, 255), (255, 250, 220, 255)
BRASS, BRASSD = (206, 168, 84, 255), (130, 98, 40, 255)


def lw(w): return max(1, int(w * S))


def layer_poly(pts, col):
    l = new(); ImageDraw.Draw(l).polygon(sc(pts), fill=col); return l


def glow(im, pts, col, r, blur=4):
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    for (x, y) in pts: gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))


def lens(im, x, y, r, rings=5):
    """The Fresnel eye: a glass disc in concentric prism rings, each lit along one edge, the lamp at the heart."""
    glow(im, [(x, y)], (255, 230, 150, 150), r * 1.5, r * 0.5)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(x - r - 2, y - r - 2), (x + r + 2, y + r + 2)]), fill=BRASS, outline=OL, width=lw(1.2))
    for k in range(rings):
        rr = r * (1 - k / rings)
        d.ellipse(sc([(x - rr, y - rr), (x + rr, y + rr)]), fill=GLASS if k % 2 == 0 else GLASSD, outline=OL, width=lw(0.6))
        d.arc(sc([(x - rr + 1, y - rr + 1), (x + rr - 1, y + rr - 1)]), 200, 300, fill=GLASSL, width=lw(1.4))
    rl = r / rings * 1.3
    glow(im, [(x, y)], (255, 240, 180, 230), rl * 1.6, 2)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(x - rl, y - rl), (x + rl, y + rl)]), fill=LAMP, outline=OL, width=lw(0.8))
    d.ellipse(sc([(x - rl * 0.5, y - rl * 0.6), (x + rl * 0.1, y - rl * 0.1)]), fill=LAMPL)


def banded(body, x0, x1, n, horizontal=True):
    """The mantle's red and white bands, across it."""
    b = new(); bd = ImageDraw.Draw(b)
    w = (x1 - x0) / n
    for k in range(n):
        if k % 2: continue
        if horizontal: bd.rectangle(sc([(x0 + k * w, 0), (x0 + (k + 1) * w, W)]), fill=WHT)
        else: bd.rectangle(sc([(0, x0 + k * w), (W, x0 + (k + 1) * w)]), fill=WHT)
    return clip_to(b, body)


def arm(d, pts, w0, col, dark, suckers=True):
    sp = spline(pts, 10)
    n = len(sp)
    for i in range(n - 1):
        t = i / (n - 1); w = w0 * (1 - t * 0.85)
        d.line(sc([sp[i], sp[i + 1]]), fill=OL, width=lw(w + 1.6))
    for i in range(n - 1):
        t = i / (n - 1); w = w0 * (1 - t * 0.85)
        d.line(sc([sp[i], sp[i + 1]]), fill=col, width=lw(w))
    if suckers:
        for i in range(2, n - 2, 3):
            t = i / (n - 1); r = max(0.6, w0 * 0.22 * (1 - t * 0.8))
            x, y = sp[i]
            d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=SKINL, outline=dark)


def side_view():
    rnd = random.Random(3901)
    im = new(); d = ImageDraw.Draw(im)
    # the far arms first, reaching forward
    for k, (dy, bend) in enumerate(((-14, -10), (-4, -4), (10, 8))):
        arm(d, [(150, 112 + dy * 0.3), (176, 108 + dy), (196, 104 + dy + bend), (214, 112 + dy + bend * 1.6)], 6, SKIND, OL, False)
    # the two long tentacles, out ahead with their clubs
    for dy, c in ((-6, SKIND), (8, SKIN)):
        pts = [(150, 114), (178, 120 + dy), (200, 132 + dy * 1.4), (216, 128 + dy * 2)]
        arm(d, pts, 3, c, SKIND, False)
        x, y = pts[-1]
        d.ellipse(sc([(x - 5, y - 3.5), (x + 6, y + 3.5)]), fill=c, outline=OL)
        for j in range(3): d.ellipse(sc([(x - 3 + j * 3, y - 1), (x - 1.6 + j * 3, y + 0.4)]), fill=SKINL)
    # the mantle, long, its tip at the left, and the fins there spread like a lantern room's roof
    fin = [(22, 112), (40, 82), (64, 104), (64, 120), (40, 142)]
    d.polygon(sc(fin), fill=RED, outline=OL)
    for k in range(6): d.line(sc([(30, 112), (40 + k * 4, 86 + k * 9)]), fill=REDD, width=lw(0.7))
    d.polygon(sc([(22, 112), (12, 108), (12, 116)]), fill=BRASS, outline=OL)                # the vane on the roof's peak
    mantle = spline([(30, 112), (52, 96), (90, 88), (128, 90), (148, 98), (152, 112), (148, 126), (128, 134), (90, 136), (52, 128), (30, 112)], 10)
    out = outlined(layer_poly(mantle, RED), 1.0)
    out.alpha_composite(banded(mantle, 40, 150, 6))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(40, 86), (150, 104)]), fill=(255, 255, 255, 90)); sd.ellipse(sc([(40, 122), (150, 140)]), fill=(60, 10, 10, 120))
    out.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(4 * S)), mantle))
    sp = new(); spd = ImageDraw.Draw(sp)                                                     # chromatophore freckles
    for _ in range(80):
        x, y = rnd.uniform(36, 150), rnd.uniform(88, 136); r = rnd.uniform(0.6, 1.6)
        spd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(140, 30, 30, 140))
    out.alpha_composite(clip_to(sp, mantle))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the head under the mantle's lip
    head = spline([(144, 98), (162, 96), (176, 106), (178, 118), (166, 128), (146, 128)], 8)
    d.polygon(sc(head), fill=SKIN, outline=OL)
    d.line(sc([(150, 96), (150, 128)]), fill=REDD, width=lw(1.4))                            # the mantle's lip
    lens(im, 162, 111, 11)
    d = ImageDraw.Draw(im)
    # the near arms, thick, curling forward and down
    for dy, bend in ((-8, -6), (4, 6), (14, 14)):
        arm(d, [(170, 116 + dy * 0.2), (190, 114 + dy), (206, 118 + dy + bend), (220, 130 + dy + bend * 1.4)], 7.5, SKIN, SKIND)
    return im


def top_view():
    rnd = random.Random(3902)
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    # the arms and tentacles reaching up (north), spread
    for k in range(-3, 4):
        if k == 0: continue
        a = math.radians(-90 + k * 14)
        pts = [(cx + k * 3, 74), (cx + math.cos(a) * 22, 74 + math.sin(a) * 22), (cx + math.cos(a) * 40 + k * 2, 74 + math.sin(a) * 42), (cx + math.cos(a) * 52 + k * 4, 74 + math.sin(a) * 58)]
        arm(d, pts, 6, SKIN if abs(k) % 2 else SKIND, SKIND)
    for s in (-1, 1):
        pts = [(cx + s * 4, 74), (cx + s * 10, 40), (cx + s * 8, 14), (cx + s * 12, 4)]
        arm(d, pts, 3, SKIND, SKIND, False)
        x, y = pts[-1]; d.ellipse(sc([(x - 4, y - 5), (x + 4, y + 5)]), fill=SKIND, outline=OL)
    # the fins at the bottom, the lantern-room roof seen from above: a broad diamond
    d.polygon(sc([(cx, 216), (cx - 32, 186), (cx, 172), (cx + 32, 186)]), fill=RED, outline=OL)
    for k in range(-3, 4): d.line(sc([(cx, 210), (cx + k * 8, 184)]), fill=REDD, width=lw(0.7))
    mantle = spline([(cx, 210), (cx - 20, 180), (cx - 26, 130), (cx - 22, 96), (cx, 86), (cx + 22, 96), (cx + 26, 130), (cx + 20, 180), (cx, 210)], 10)
    out = outlined(layer_poly(mantle, RED), 1.0)
    out.alpha_composite(banded(mantle, 96, 206, 6, horizontal=False))
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(cx - 22, 96), (cx - 4, 200)]), fill=(255, 255, 255, 90))
    out.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(4 * S)), mantle))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    head = spline([(cx - 20, 96), (cx - 22, 80), (cx - 10, 68), (cx + 10, 68), (cx + 22, 80), (cx + 20, 96)], 8)
    d.polygon(sc(head), fill=SKIN, outline=OL)
    lens(im, cx, 82, 12)
    return im


def lens_trophy():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(24, 92), (108, 120)]), fill=(0, 0, 0, 130))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # the brass lamp stand: a round foot, a column, a cradle ring
    d.ellipse(sc([(30, 94), (98, 116)]), fill=BRASSD, outline=OL, width=lw(1.2))
    d.ellipse(sc([(34, 92), (94, 110)]), fill=BRASS, outline=OL, width=lw(1))
    d.rectangle(sc([(58, 70), (70, 100)]), fill=BRASS, outline=OL, width=lw(1))
    d.line(sc([(61, 72), (61, 98)]), fill=(240, 210, 140, 255), width=lw(1))
    for k in range(3): d.line(sc([(58, 78 + k * 7), (70, 78 + k * 7)]), fill=BRASSD, width=lw(0.8))
    # the red and white band of its mantle left round the cradle, for remembrance
    d.rounded_rectangle(sc([(42, 62), (86, 72)]), radius=2 * S, fill=RED, outline=OL)
    for k in range(4): d.rectangle(sc([(46 + k * 11, 63), (51 + k * 11, 71)]), fill=WHT)
    lens(im, 64, 38, 26, 7)
    d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(48, 104), (80, 111)]), radius=1 * S, fill=(236, 210, 140, 255), outline=OL)
    for k in range(4): d.line(sc([(52 + k * 7, 107.5), (56 + k * 7, 107.5)]), fill=BRASSD, width=lw(0.5))
    return im.resize((256, 256), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def ikayaki():
    rnd = random.Random(3903)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 26), (124, 116)]), fill=(20, 16, 14, 100))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(6, 22), (122, 112)]), fill=(232, 226, 214, 255), outline=OL, width=lw(1.4))    # a long oval plate, white with a red rim band
    d.ellipse(sc([(10, 26), (118, 108)]), outline=(196, 44, 40, 255), width=lw(2))
    for s, y in enumerate((50, 70, 90)):                                                    # three skewers of rings
        d.line(sc([(14, y - 6), (114, y + 6)]), fill=(222, 200, 150, 255), width=lw(1.6))
        for k in range(5):
            x = 26 + k * 17; yy = y - 6 + (x - 14) * 0.12
            d.ellipse(sc([(x - 7, yy - 8), (x + 7, yy + 8)]), fill=(168, 84, 40, 255), outline=OL, width=lw(1))
            d.ellipse(sc([(x - 3.5, yy - 4.5), (x + 3.5, yy + 4.5)]), fill=(232, 226, 214, 255), outline=(100, 44, 20, 255))
            d.arc(sc([(x - 6, yy - 7), (x + 6, yy + 7)]), 200, 280, fill=(230, 150, 90, 255), width=lw(1))     # the glaze's shine
            d.line(sc([(x - 5, yy + 2), (x + 5, yy - 2)]), fill=(80, 34, 14, 255), width=lw(0.8))             # a grill mark
    for _ in range(26):                                                                     # a scatter of aonori and sesame
        x, y = rnd.uniform(18, 110), rnd.uniform(36, 98)
        d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=rnd.choice([(70, 110, 50, 255), (240, 230, 200, 255)]))
    dsave(im, 'SignatureOldLight')


def somen():
    rnd = random.Random(3904)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 14), (124, 124)]), fill=(20, 20, 30, 100))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(6, 10), (122, 120)]), fill=(24, 30, 44, 255), outline=OL, width=lw(1.4))   # a dark blue plate, the night sea
    d.ellipse(sc([(12, 16), (116, 114)]), outline=(50, 60, 80, 255), width=lw(0.8))
    cx, cy = 64, 65
    l = dnew(); ld = ImageDraw.Draw(l)
    for k in range(160):                                                                    # threads fine as rays of light, out from the lamp
        a = rnd.uniform(0, 2 * math.pi); r0 = rnd.uniform(9, 14); r1 = rnd.uniform(34, 48)
        bend = rnd.uniform(-0.12, 0.12)
        pts = [(cx + math.cos(a + bend * t) * (r0 + (r1 - r0) * t), cy + math.sin(a + bend * t) * (r0 + (r1 - r0) * t)) for t in [j / 6 for j in range(7)]]
        ld.line(sc(pts), fill=(248, 244, 236, rnd.randint(150, 230)), width=lw(rnd.uniform(0.5, 0.9)))
    im.alpha_composite(l)
    glow(im, [(cx, cy)], (255, 220, 120, 160), 14, 4)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - 8, cy - 8), (cx + 8, cy + 8)]), fill=(255, 196, 60, 255), outline=OL)   # the quail yolk, the lamp
    d.ellipse(sc([(cx - 4, cy - 5), (cx, cy - 1)]), fill=(255, 240, 190, 255))
    d.ellipse(sc([(96, 92), (112, 106)]), fill=(60, 34, 20, 255), outline=OL)              # tsuyu
    d.ellipse(sc([(14, 90), (24, 100)]), fill=(120, 170, 80, 255), outline=OL)             # a dab of wasabi
    dsave(im, 'SignatureOldLightSomen')


save_all('Fish_Pit_OldLight', side_view(), top_view())
lens_trophy().save(os.path.join(T, 'Cesspit', 'PitOldLightLens.png'))
ikayaki()
somen()
print('ok')
