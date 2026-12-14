# The Showcase (leviathan 41, the upturned aquarium, 14 Dec): a hermit crab the size of a cart living in the aquarium's
# great show tank for a shell, a long glass tank in a green brass frame tipped on its side with the open top to the
# front, cracked across one corner, half full of water, gravel slid to the low side, weed, a little pink-and-gold painted
# castle and goldfish inside; out of the open end its stalked eyes, red-and-white banded walking legs, a little cutting
# claw and one huge orange crusher claw, the keepers' brass plate on the frame. Also the castle, set in a little brass
# case as a plaque (OS_PitShowcaseCastle), and its two dishes: showcase kani korokke (croquettes on a doily in a pressed
# glass dish, lemon and cabbage) and showcase kani sashimi (long raw strands on shaved ice in a cut-glass bowl).
#   python art_showcase.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

def lw(w): return max(1, int(w * S))


def layer_poly(pts, col):
    l = new(); ImageDraw.Draw(l).polygon(sc(pts), fill=col); return l


def glow(im, pts, col, r, blur=4):
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    for (x, y) in pts: gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


BRASS, BRASSD, BRASSL = (120, 140, 80, 255), (70, 84, 44, 255), (180, 196, 120, 255)
GLASS, GLASSL = (190, 230, 240, 70), (240, 252, 255, 170)
WATER = (90, 160, 190, 110)
GRAVEL = [(170, 150, 120, 255), (120, 104, 84, 255), (210, 196, 170, 255), (150, 90, 70, 255)]
PINK, GOLD = (232, 150, 170, 255), (236, 196, 80, 255)
WEED = (70, 150, 80, 255)
GOLDFISH = (250, 140, 40, 255)
CRAB, CRABD, CRABL = (236, 110, 50, 255), (150, 56, 24, 255), (255, 170, 110, 255)
BAND = (250, 236, 220, 255)


def goldfish(d, x, y, s, flip=False):
    f = -1 if flip else 1
    d.ellipse(sc([(x - 4 * s, y - 2.4 * s), (x + 4 * s, y + 2.4 * s)]), fill=GOLDFISH, outline=OL, width=lw(0.6))
    d.polygon(sc([(x - 4 * s * f, y), (x - 8 * s * f, y - 3 * s), (x - 7 * s * f, y + 3 * s)]), fill=GOLDFISH, outline=OL)
    d.ellipse(sc([(x + 2 * s * f - 0.8, y - 1.2), (x + 2 * s * f + 0.8, y + 0.4)]), fill=OL)


def castle(d, x, y, s):
    # a little painted castle: three towers and an arch, pink and gold
    for tx, th in ((-10, 18), (0, 26), (10, 18)):
        d.rectangle(sc([(x + tx * s - 4 * s, y - th * s), (x + tx * s + 4 * s, y)]), fill=PINK, outline=OL, width=lw(0.8))
        for k in range(3): d.rectangle(sc([(x + tx * s - 4 * s + k * 3 * s, y - th * s - 2.4 * s), (x + tx * s - 2.6 * s + k * 3 * s, y - th * s)]), fill=PINK, outline=OL, width=lw(0.5))
        d.polygon(sc([(x + tx * s - 4.6 * s, y - th * s - 2.4 * s), (x + tx * s, y - th * s - 9 * s), (x + tx * s + 4.6 * s, y - th * s - 2.4 * s)]), fill=GOLD, outline=OL)
    d.chord(sc([(x - 4 * s, y - 9 * s), (x + 4 * s, y + 1 * s)]), 180, 360, fill=(60, 40, 50, 255))


def banded_leg(d, pts, w=3.4):
    d.line(sc(pts), fill=OL, width=lw(w + 1.6), joint='curve')
    d.line(sc(pts), fill=CRAB, width=lw(w), joint='curve')
    for i in range(1, len(pts), 2):
        x, y = pts[i]; d.ellipse(sc([(x - w * 0.55, y - w * 0.55), (x + w * 0.55, y + w * 0.55)]), fill=BAND)


def crusher(d, x, y, s, ang):
    # the huge orange crusher claw: a fat palm and a stubby curved finger, knobbled, dark tips
    ca, sa = math.cos(ang), math.sin(ang)
    def R(px, py): return (x + (px * ca - py * sa) * s, y + (px * sa + py * ca) * s)
    palm = [R(-4, -10), R(16, -12), R(30, -8), R(36, -2), R(30, 4), R(16, 10), R(-4, 10)]
    d.polygon(sc(spline(palm + [palm[0]], 6)), fill=CRAB, outline=OL)
    fing = [R(30, -8), R(44, -10), R(50, -4), R(42, -2), R(32, -2)]
    d.polygon(sc(fing), fill=CRAB, outline=OL)
    dac = [R(28, 2), R(42, 4), R(48, 9), R(38, 9), R(28, 7)]
    d.polygon(sc(dac), fill=CRABL, outline=OL)
    for (px, py) in ((6, -4), (14, -6), (10, 2), (20, 0), (24, -4)):
        X, Y = R(px, py); d.ellipse(sc([(X - 1.4 * s, Y - 1.4 * s), (X + 1.4 * s, Y + 1.4 * s)]), fill=CRABL)
    for P in (R(48, -5), R(46, 8)):
        d.ellipse(sc([(P[0] - 2 * s, P[1] - 2 * s), (P[0] + 2 * s, P[1] + 2 * s)]), fill=(60, 30, 20, 255))


def eyestalk(d, x0, y0, x1, y1):
    d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=lw(4)); d.line(sc([(x0, y0), (x1, y1)]), fill=CRAB, width=lw(2.6))
    d.ellipse(sc([(x1 - 3.4, y1 - 3.4), (x1 + 3.4, y1 + 3.4)]), fill=(30, 24, 30, 255), outline=OL)
    d.ellipse(sc([(x1 - 1.6, y1 - 2), (x1 - 0.2, y1 - 0.6)]), fill=(240, 240, 240, 255))


def tank_side(im, rnd, x0, y0, x1, y1):
    d = ImageDraw.Draw(im)
    gl = new(); gd = ImageDraw.Draw(gl)
    gd.rectangle(sc([(x0, y0), (x1, y1)]), fill=GLASS)
    gd.rectangle(sc([(x0, y0 + (y1 - y0) * 0.38), (x1, y1)]), fill=WATER)   # water to the brim on the low side
    im.alpha_composite(gl)
    d = ImageDraw.Draw(im)
    for _ in range(140):   # gravel slid down to the low side
        x, y = rnd.uniform(x0 + 2, x1 - 2), rnd.uniform(y1 - 10, y1 - 1); r = rnd.uniform(1, 2.2)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice(GRAVEL))
    for k in range(5):   # weed
        bx = x0 + 10 + k * (x1 - x0 - 20) / 4
        pts = spline([(bx, y1 - 6), (bx + rnd.uniform(-6, 6), y1 - 22), (bx + rnd.uniform(-8, 8), y1 - 38)], 6)
        d.line(sc(pts), fill=WEED, width=lw(2.2))
    castle(d, (x0 + x1) / 2 - 8, y1 - 6, 1.0)
    for k in range(4): goldfish(d, x0 + 18 + k * (x1 - x0 - 30) / 3 + rnd.uniform(-4, 4), y0 + (y1 - y0) * 0.55 + rnd.uniform(-8, 8), 1.0, k % 2 == 1)
    hi = new(); ImageDraw.Draw(hi).polygon(sc([(x0 + 8, y0 + 4), (x0 + 22, y0 + 4), (x0 + 6, y1 - 4), (x0 + 2, y1 - 4)]), fill=GLASSL[:3] + (60,))
    im.alpha_composite(hi)
    d = ImageDraw.Draw(im)
    d.line(sc([(x0, y0 + (y1 - y0) * 0.38), (x1, y0 + (y1 - y0) * 0.38)]), fill=GLASSL, width=lw(1))   # the waterline
    for (a, b) in (((x0 + 4, y0 + 6), (x0 + 20, y0 + 14)), ((x0 + 20, y0 + 14), (x0 + 26, y0 + 4)), ((x0 + 20, y0 + 14), (x0 + 34, y0 + 22))):   # the crack across one corner
        d.line(sc([a, b]), fill=(255, 255, 255, 230), width=lw(1))
    d.rectangle(sc([(x0, y0), (x1, y1)]), outline=BRASSD, width=lw(4))   # the brass frame
    d.rectangle(sc([(x0, y0), (x1, y1)]), outline=BRASS, width=lw(2.4))
    for (x, y) in ((x0, y0), (x1, y0), (x0, y1), (x1, y1)):
        d.rectangle(sc([(x - 3, y - 3), (x + 3, y + 3)]), fill=BRASSL, outline=OL)
    d.rectangle(sc([((x0 + x1) / 2 - 12, y1 - 2), ((x0 + x1) / 2 + 12, y1 + 4)]), fill=(220, 190, 110, 255), outline=OL)   # the keepers' plate


def side_view():
    rnd = random.Random(4101)
    im = new()
    d = ImageDraw.Draw(im)
    # far legs behind
    for k in range(3):
        x = 150 + k * 6
        banded_leg(d, spline([(x, 128), (x + 14, 140), (x + 18 + k * 4, 166), (x + 22 + k * 6, 178)], 6), 3)
    d = ImageDraw.Draw(im)
    # its soft body out of the open end, then the tank
    d.ellipse(sc([(138, 96), (176, 150)]), fill=CRABD, outline=OL)
    tank_side(im, rnd, 20, 66, 150, 156)
    d = ImageDraw.Draw(im)
    # head and eyestalks, near legs, the little claw and the huge crusher
    d.ellipse(sc([(146, 92), (180, 128)]), fill=CRAB, outline=OL)
    for k in range(4): d.arc(sc([(150, 96 + k * 6), (176, 110 + k * 6)]), 300, 60, fill=CRABD, width=lw(1))
    eyestalk(d, 166, 96, 176, 72); eyestalk(d, 172, 98, 186, 78)
    for k in range(3):
        x = 156 + k * 8
        banded_leg(d, spline([(x, 128), (x + 16, 144), (x + 22 + k * 4, 168), (x + 28 + k * 6, 182)], 6), 3.8)
    d.line(sc(spline([(176, 120), (190, 126), (200, 120)], 6)), fill=OL, width=lw(4.4)); d.line(sc(spline([(176, 120), (190, 126), (200, 120)], 6)), fill=CRAB, width=lw(3))
    d.polygon(sc([(198, 114), (208, 116), (204, 122), (198, 124)]), fill=CRABL, outline=OL)   # the little cutting claw
    crusher(d, 168, 140, 1.15, -0.08)
    return im


def top_view():
    rnd = random.Random(4102)
    im = new()
    cx = 112
    d = ImageDraw.Draw(im)
    for s in (-1, 1):   # the walking legs out either side of the open end
        for k in range(3):
            y = 74 + k * 10
            banded_leg(d, spline([(cx + s * 20, y), (cx + s * 44, y - 6), (cx + s * 62, y + 4), (cx + s * (72 + k * 4), y + 20)], 6), 3.8)
    d.ellipse(sc([(cx - 26, 54), (cx + 26, 104)]), fill=CRAB, outline=OL)
    for k in range(3): d.arc(sc([(cx - 22, 60 + k * 8), (cx + 22, 80 + k * 8)]), 200, 340, fill=CRABD, width=lw(1))
    eyestalk(d, cx - 6, 58, cx - 10, 36); eyestalk(d, cx + 6, 58, cx + 10, 36)
    crusher(d, cx + 16, 58, 1.0, -1.35)
    d.line(sc([(cx - 14, 60), (cx - 24, 44)]), fill=OL, width=lw(4.4)); d.line(sc([(cx - 14, 60), (cx - 24, 44)]), fill=CRAB, width=lw(3))
    d.polygon(sc([(cx - 28, 46), (cx - 24, 36), (cx - 20, 40), (cx - 22, 48)]), fill=CRABL, outline=OL)
    tank_side(im, rnd, cx - 38, 96, cx + 38, 214)
    return im


def castle_trophy():
    rnd = random.Random(4103)
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(14, 98), (114, 122)]), fill=(0, 0, 0, 130))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(16, 100), (112, 112)]), fill=(70, 50, 34, 255), outline=OL, width=lw(1.2))          # the dark wood stand
    gl = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(gl)
    gd.rectangle(sc([(22, 26), (106, 100)]), fill=(190, 230, 240, 60))
    im.alpha_composite(gl)
    d = ImageDraw.Draw(im)
    for _ in range(60):
        x, y = rnd.uniform(24, 104), rnd.uniform(92, 99); r = rnd.uniform(1, 2)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice(GRAVEL))
    castle(d, 64, 94, 2.0)
    hi = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(hi).polygon(sc([(28, 30), (40, 30), (28, 96), (24, 96)]), fill=(255, 255, 255, 60))
    im.alpha_composite(hi)
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(22, 26), (106, 100)]), outline=BRASSD, width=lw(3.4))
    d.rectangle(sc([(22, 26), (106, 100)]), outline=BRASS, width=lw(2))
    d.rounded_rectangle(sc([(44, 103), (84, 109)]), radius=1 * S, fill=(236, 210, 140, 255), outline=OL)
    return im.resize((256, 256), Image.LANCZOS)


def korokke():
    rnd = random.Random(4104)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 16), (124, 124)]), fill=(20, 16, 14, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(8, 12), (120, 120)]), fill=(200, 230, 236, 230), outline=OL, width=lw(1.6))      # a pressed-glass dish
    for k in range(24):
        a = k * 2 * math.pi / 24
        d.line(sc([(64 + math.cos(a) * 44, 66 + math.sin(a) * 44), (64 + math.cos(a) * 54, 66 + math.sin(a) * 54)]), fill=(160, 200, 210, 255), width=lw(1))
    pts = [(64 + math.cos(k * math.pi / 16) * (40 + (3 if k % 2 else 0)), 66 + math.sin(k * math.pi / 16) * (40 + (3 if k % 2 else 0))) for k in range(32)]
    d.polygon(sc(pts), fill=(250, 248, 244, 255), outline=(200, 196, 190, 255))                     # the paper doily
    for _ in range(40):
        x, y = rnd.uniform(70, 100), rnd.uniform(70, 96)
        d.line(sc([(x, y), (x + rnd.uniform(-6, 6), y + rnd.uniform(-2, 2))]), fill=(210, 236, 180, 255), width=lw(1))   # shredded cabbage
    for k, (x, y, a) in enumerate(((48, 50, 0.3), (60, 72, -0.2), (40, 74, 0.8))):                     # three croquettes
        ca, sa = math.cos(a), math.sin(a)
        poly = [(x + ca * dx - sa * dy, y + sa * dx + ca * dy) for dx, dy in [(-14, -7), (14, -7), (17, 0), (14, 7), (-14, 7), (-17, 0)]]
        d.polygon(sc(poly), fill=(214, 150, 60, 255), outline=OL)
        for _ in range(26):
            px, py = x + rnd.uniform(-13, 13), y + rnd.uniform(-5, 5)
            px, py = x + (px - x) * ca - (py - y) * sa, y + (px - x) * sa + (py - y) * ca
            d.ellipse(sc([(px - 0.9, py - 0.9), (px + 0.9, py + 0.9)]), fill=(240, 196, 110, 255))
    d.chord(sc([(84, 40), (104, 60)]), 0, 180, fill=(250, 230, 90, 255), outline=OL)                  # lemon
    dsave(im, 'SignatureShowcase')


def sashimi():
    rnd = random.Random(4105)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(10, 16), (122, 124)]), fill=(20, 20, 30, 100))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(8, 12), (120, 120)]), fill=(210, 236, 246, 220), outline=OL, width=lw(1.6))      # a cut-glass bowl
    for k in range(16):
        a = k * 2 * math.pi / 16
        d.polygon(sc([(64 + math.cos(a) * 54, 66 + math.sin(a) * 54), (64 + math.cos(a + 0.2) * 46, 66 + math.sin(a + 0.2) * 46), (64 + math.cos(a + 0.39) * 54, 66 + math.sin(a + 0.39) * 54)]), outline=(170, 210, 226, 255))
    l = dnew(); ld = ImageDraw.Draw(l)
    for _ in range(140):                                                                   # shaved ice
        x, y = rnd.uniform(24, 104), rnd.uniform(28, 106)
        if (x - 64) ** 2 + (y - 67) ** 2 > 40 ** 2: continue
        ld.ellipse(sc([(x - 2, y - 2), (x + 2, y + 2)]), fill=(250, 254, 255, 220))
    im.alpha_composite(l)
    d = ImageDraw.Draw(im)
    for k in range(14):                                                                    # long sweet strands of the claw meat
        x = 40 + k * 3.4
        pts = spline([(x, 40 + rnd.uniform(-3, 3)), (x + 6, 66), (x + 2, 92 + rnd.uniform(-3, 3))], 6)
        d.line(sc(pts), fill=(250, 240, 236, 255), width=lw(2.4))
        d.line(sc(pts[:3]), fill=(250, 170, 130, 255), width=lw(1.2))
    crusher(d, 40, 34, 0.5, 0.3)                                                           # the claw's orange tip across the top
    d.ellipse(sc([(96, 94), (110, 108)]), fill=(140, 200, 100, 255), outline=OL)           # a curl of wasabi
    dsave(im, 'SignatureShowcaseSashimi')


if __name__ == '__main__' or True:
    save_all('Fish_Pit_Showcase', side_view(), top_view())
    castle_trophy().save(os.path.join(T, 'Cesspit', 'PitShowcaseCastle.png'))
    korokke()
    sashimi()
    print('ok')
