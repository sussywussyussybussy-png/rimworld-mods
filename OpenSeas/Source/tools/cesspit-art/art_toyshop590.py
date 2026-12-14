# Round 590 (14 Dec): the drowned toyshop's floor. A tin top (a big striped tin spinning top lying tipped over on its
# side, its plunger up, a little rust at the seam), a soldiers' fort (a wooden toy fort with crenellated walls and a
# gatehouse, a regiment of red-coated tin soldiers drawn up in the yard and two fallen over), a teddy pile (a heap of
# drowned teddy bears, brown and gold and one pink, button eyes, a ribbon) and a puppet theatre (a little striped booth,
# red curtains half drawn, a painted proscenium and a puppet slumped over the playboard). Seen from above. 128.
#   python art_toyshop590.py <OpenSeas Textures>/Cesspit/Features
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (24, 20, 18, 255)
TIN, TIND, TINL = (196, 200, 204, 255), (112, 116, 122, 255), (236, 238, 240, 255)
RED, REDD = (200, 50, 46, 255), (120, 26, 24, 255)
BLUE, BLUED = (60, 100, 180, 255), (30, 56, 110, 255)
GOLD, GOLDD = (226, 186, 80, 255), (150, 116, 40, 255)
WOOD, WOODD, WOODL = (168, 120, 72, 255), (104, 70, 40, 255), (206, 164, 110, 255)
RUST = (150, 80, 40, 200)
BEAR = [((150, 100, 60, 255), (96, 60, 34, 255)), ((206, 160, 80, 255), (140, 100, 44, 255)), ((230, 160, 170, 255), (160, 100, 110, 255)), ((120, 84, 56, 255), (76, 50, 30, 255))]


def save(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, name + '.png'))


def sc(pts): return [(x * S, y * S) for x, y in pts]
def new(): return Image.new('RGBA', (W, W), (0, 0, 0, 0))
def lw(w): return max(1, int(w * S))


def shadow(im, box, blur=3, a=90):
    s = new(); ImageDraw.Draw(s).ellipse(sc([box[:2], box[2:]]), fill=(0, 0, 0, a))
    im.alpha_composite(s.filter(ImageFilter.GaussianBlur(blur * S)))


# ---------------- the tin top, tipped on its side
def tin_top():
    im = new()
    shadow(im, (16, 70, 116, 112))
    d = ImageDraw.Draw(im)
    # the body seen from above as it lies: a fat lens shape, widest at the middle, the point to the left
    cx, cy = 66, 66
    body = [(18, 66)]
    for k in range(1, 30):
        t = k / 30.0
        x = 18 + t * 86
        h = math.sin(t * math.pi) ** 0.7 * 40 * (0.6 + 0.4 * t)
        body.append((x, cy - h))
    body.append((106, 66))
    for k in range(29, 0, -1):
        t = k / 30.0
        x = 18 + t * 86
        h = math.sin(t * math.pi) ** 0.7 * 40 * (0.6 + 0.4 * t)
        body.append((x, cy + h))
    d.polygon(sc(body), fill=TIN, outline=OL)
    stripes = new(); sd = ImageDraw.Draw(stripes)
    cols = [RED, BLUE, GOLD, RED, BLUE, GOLD, RED]
    for k, col in enumerate(cols):   # curved bands round it, like lines of latitude seen side-on
        x = 30 + k * 11
        sd.arc(sc([(x - 8, cy - 46), (x + 8, cy + 46)]), 270, 90, fill=col, width=lw(4.4))
    mask = Image.new('L', (W, W), 0); ImageDraw.Draw(mask).polygon(sc(body), fill=255)
    stripes.putalpha(Image.composite(stripes.split()[3], Image.new('L', (W, W), 0), mask))
    im.alpha_composite(stripes)
    d = ImageDraw.Draw(im)
    d.line(sc([(40, 34), (90, 34)]), fill=TINL, width=lw(2.4))   # a shine along the top
    d.ellipse(sc([(98, 52), (112, 80)]), fill=TIND, outline=OL)   # the flat top end, the plunger's collar
    d.rectangle(sc([(110, 62), (124, 70)]), fill=TINL, outline=OL)   # the plunger rod
    d.ellipse(sc([(120, 58), (127, 74)]), fill=RED, outline=OL)       # its wooden knob
    d.line(sc([(18, 66), (10, 67)]), fill=OL, width=lw(1.6))          # the point
    for x, y in ((70, 96), (78, 98), (60, 94)): d.ellipse(sc([(x - 3, y - 2), (x + 3, y + 2)]), fill=RUST)
    save(im, 'TinTop')


# ---------------- the soldiers' fort
def soldier(d, x, y, fallen=False, a=0.0):
    if fallen:
        ux, uy = math.cos(a), math.sin(a)
        d.line(sc([(x - ux * 4, y - uy * 4), (x + ux * 4, y + uy * 4)]), fill=OL, width=lw(3.4))
        d.line(sc([(x - ux * 4, y - uy * 4), (x + ux * 1, y + uy * 1)]), fill=RED, width=lw(2.2))
        d.ellipse(sc([(x + ux * 4 - 1.8, y + uy * 4 - 1.8), (x + ux * 4 + 1.8, y + uy * 4 + 1.8)]), fill=(20, 20, 24, 255))
        return
    d.ellipse(sc([(x - 2.6, y - 2.6), (x + 2.6, y + 2.6)]), fill=RED, outline=OL)   # red coat shoulders, from above
    d.ellipse(sc([(x - 1.6, y - 1.8), (x + 1.6, y + 1.4)]), fill=(20, 20, 24, 255))   # the black busby
    d.line(sc([(x + 2.2, y - 3.6), (x + 2.2, y + 1)]), fill=TIN, width=lw(0.8))        # the musket


def fort():
    rnd = random.Random(5902)
    im = new()
    shadow(im, (10, 14, 122, 124), a=80)
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(14, 14), (114, 114)]), fill=(120, 150, 90, 255), outline=OL, width=lw(1.2))   # the painted green yard
    for side in range(4):   # the walls, crenellated
        for k in range(10):
            if side == 0: x0, y0, x1, y1 = 14 + k * 10, 14, 24 + k * 10, 22
            elif side == 1: x0, y0, x1, y1 = 14 + k * 10, 106, 24 + k * 10, 114
            elif side == 2: x0, y0, x1, y1 = 14, 14 + k * 10, 22, 24 + k * 10
            else: x0, y0, x1, y1 = 106, 14 + k * 10, 114, 24 + k * 10
            d.rectangle(sc([(x0, y0), (x1, y1)]), fill=WOODL if k % 2 else WOOD, outline=WOODD, width=lw(0.8))
    for x, y in ((8, 8), (102, 8), (8, 102), (102, 102)):   # corner towers
        d.rectangle(sc([(x, y), (x + 18, y + 18)]), fill=WOOD, outline=OL, width=lw(1.2))
        d.rectangle(sc([(x + 4, y + 4), (x + 14, y + 14)]), fill=(70, 50, 34, 255))
    d.rectangle(sc([(52, 104), (76, 122)]), fill=WOOD, outline=OL, width=lw(1.2))   # the gatehouse
    d.rectangle(sc([(58, 110), (70, 122)]), fill=(60, 40, 26, 255))
    d.line(sc([(64, 30), (64, 52)]), fill=OL, width=lw(1.2))   # a flagpole and flag in the yard
    d.polygon(sc([(64, 30), (78, 34), (64, 38)]), fill=BLUE, outline=OL)
    for row in range(3):   # the regiment drawn up
        for col in range(6):
            soldier(d, 38 + col * 10, 62 + row * 10)
    soldier(d, 92, 88, True, 0.6); soldier(d, 30, 90, True, 2.4)
    save(im, 'SoldierFort')


# ---------------- the teddy pile
def bear(d, x, y, r, a, col, dark, rnd, ribbon=False):
    ux, uy = math.cos(a), math.sin(a)
    def P(dx, dy): return (x + dx * ux - dy * uy, y + dx * uy + dy * ux)
    for dx, dy in ((-r * 0.9, -r * 0.7), (-r * 0.9, r * 0.7), (r * 0.5, -r * 0.95), (r * 0.5, r * 0.95)):   # arms and legs
        cx, cy = P(dx, dy)
        d.ellipse(sc([(cx - r * 0.42, cy - r * 0.42), (cx + r * 0.42, cy + r * 0.42)]), fill=col, outline=OL)
    bx, by = P(0, 0)
    d.ellipse(sc([(bx - r * 0.85, by - r * 0.85), (bx + r * 0.85, by + r * 0.85)]), fill=col, outline=OL)
    d.ellipse(sc([(bx - r * 0.45, by - r * 0.45), (bx + r * 0.45, by + r * 0.45)]), fill=dark[:3] + (90,))   # a worn tummy
    hx, hy = P(-r * 1.3, 0)
    for s in (-1, 1):   # ears
        ex, ey = P(-r * 1.75, s * r * 0.5)
        d.ellipse(sc([(ex - r * 0.3, ey - r * 0.3), (ex + r * 0.3, ey + r * 0.3)]), fill=col, outline=OL)
    d.ellipse(sc([(hx - r * 0.62, hy - r * 0.62), (hx + r * 0.62, hy + r * 0.62)]), fill=col, outline=OL)
    for s in (-1, 1):   # button eyes
        ex, ey = P(-r * 1.4, s * r * 0.25)
        d.ellipse(sc([(ex - 1.2, ey - 1.2), (ex + 1.2, ey + 1.2)]), fill=(20, 18, 16, 255))
    mx, my = P(-r * 1.0, 0)
    d.ellipse(sc([(mx - r * 0.22, my - r * 0.22), (mx + r * 0.22, my + r * 0.22)]), fill=dark)
    if ribbon:
        rx, ry = P(-r * 0.75, 0)
        d.ellipse(sc([(rx - 2.4, ry - 2.4), (rx + 2.4, ry + 2.4)]), fill=BLUE, outline=OL)
        for s in (-1, 1):
            qx, qy = P(-r * 0.6, s * r * 0.5)
            d.polygon(sc([(rx, ry), (qx - 2, qy), (qx + 2, qy + 2)]), fill=BLUE, outline=OL)


def teddies():
    rnd = random.Random(5903)
    im = new()
    shadow(im, (14, 24, 118, 118), a=90)
    d = ImageDraw.Draw(im)
    spots = [(44, 80, 13, 0.4), (82, 84, 12, 2.8), (62, 96, 11, 1.6), (36, 50, 12, -0.6), (88, 52, 13, 3.6), (64, 64, 14, 1.2), (60, 36, 11, -1.4)]
    for k, (x, y, r, a) in enumerate(spots):
        col, dark = BEAR[k % len(BEAR)]
        bear(d, x, y, r, a, col, dark, rnd, ribbon=(k == 5))
    save(im, 'TeddyPile')


# ---------------- the puppet theatre
def theatre():
    im = new()
    shadow(im, (14, 30, 118, 114), a=90)
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(18, 40), (110, 104)]), fill=(240, 236, 220, 255), outline=OL, width=lw(1.4))   # the booth's roof, striped
    for k in range(8):
        if k % 2: d.rectangle(sc([(18 + k * 11.5, 40), (29.5 + k * 11.5, 104)]), fill=RED)
    d.rectangle(sc([(18, 40), (110, 104)]), outline=OL, width=lw(1.4))
    d.polygon(sc([(14, 96), (114, 96), (110, 106), (18, 106)]), fill=GOLD, outline=OL)   # the painted proscenium, along the front
    for k in range(9):
        d.ellipse(sc([(20 + k * 10.5, 98), (26 + k * 10.5, 104)]), fill=GOLDD)
    d.rectangle(sc([(26, 106), (102, 114)]), fill=WOOD, outline=OL)   # the playboard
    for s in (-1, 1):   # red curtains, half drawn, bunched at the sides
        x0 = 64 + s * 38
        pts = [(x0, 106), (x0 - s * 16, 106), (x0 - s * 12, 112), (x0, 114)]
        d.polygon(sc(pts), fill=RED, outline=OL)
        for j in range(3): d.line(sc([(x0 - s * (4 + j * 4), 106), (x0 - s * (3 + j * 4), 113)]), fill=REDD, width=lw(0.8))
    # a puppet slumped over the playboard: a long-nosed jester in red and gold
    d.ellipse(sc([(56, 104), (72, 118)]), fill=GOLD, outline=OL)   # its body
    d.ellipse(sc([(60, 114), (70, 124)]), fill=(240, 206, 180, 255), outline=OL)   # its head, hanging over
    d.polygon(sc([(64, 122), (66, 127), (68, 122)]), fill=(220, 120, 100, 255), outline=OL)   # the long nose
    for s in (-1, 1): d.polygon(sc([(65 + s * 2, 114), (65 + s * 10, 110), (65 + s * 6, 116)]), fill=RED, outline=OL)   # the cap's points
    d.line(sc([(50, 108), (56, 112)]), fill=(240, 206, 180, 255), width=lw(2))   # an arm
    d.line(sc([(78, 108), (72, 112)]), fill=(240, 206, 180, 255), width=lw(2))
    d.polygon(sc([(56, 40), (64, 26), (72, 40)]), fill=GOLD, outline=OL)   # the pediment at the back of the roof
    save(im, 'PuppetTheatre')


tin_top(); fort(); teddies(); theatre()
print('ok')
