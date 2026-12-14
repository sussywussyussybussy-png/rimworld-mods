# The Cantor's two dishes (Design/PitLeviathans.md). 128x128, in the cooking art's manner: thick dark outlines,
# flat colour with a highlight.
#   Cooking/SignatureCantor.png      choir usuzukuri: a long bone-white plate on the slant, the Cantor's white throat cut
#                                    nearly clear and laid in two rows like the choir's stalls, an aisle of grated daikon
#                                    down the middle, a shiso leaf at the head where the organ stands, a little dish of
#                                    ponzu beside
#   Cooking/SignatureChoirBroth.png  choir broth: a deep black lacquer bowl of broth gone white as milk, noodles in it, a
#                                    slice of its throat laid over them, spring onion, and one ring of its hollow bone
#   python art_cantordishes.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
OL = (26, 22, 24, 255)
SALT, SAUCE, DISH = (246, 244, 238, 255), (190, 70, 40, 255), (236, 232, 226, 255)
def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def shadow_ellipse(im, box, a=90):
    lay = new(); x0, y0, x1, y1 = box
    ImageDraw.Draw(lay).ellipse(sc([(x0 + 2, y0 + 3), (x1 + 2, y1 + 3)]), fill=(20, 16, 14, a))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(2 * S)))


def save(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


PLATE, PLATE2, PLATEHI = (236, 230, 214, 255), (196, 188, 168, 255), (252, 250, 242, 255)
SLICE, SLICEE = (250, 246, 240, 190), (214, 206, 196, 255)
DAIKON, SHISO, SHISO2, PONZU = (246, 246, 240, 255), (80, 150, 70, 255), (50, 110, 46, 255), (130, 80, 40, 255)


def rot(pts, cx, cy, a):
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + (x - cx) * ca - (y - cy) * sa, cy + (x - cx) * sa + (y - cy) * ca) for x, y in pts]


def usuzukuri():
    rnd = random.Random(1402)
    im = new()
    cx, cy, a = 60, 62, math.radians(-28)
    plate = rot([(cx - 54, cy - 20), (cx + 54, cy - 20), (cx + 54, cy + 20), (cx - 54, cy + 20)], cx, cy, a)
    sh = new(); ImageDraw.Draw(sh).polygon(sc([(x + 2, y + 3) for x, y in plate]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc(plate), fill=PLATE2, outline=OL)
    d.polygon(sc(rot([(cx - 50, cy - 16), (cx + 50, cy - 16), (cx + 50, cy + 16), (cx - 50, cy + 16)], cx, cy, a)), fill=PLATE)
    d.line(sc(rot([(cx - 50, cy - 15), (cx + 50, cy - 15)], cx, cy, a)), fill=PLATEHI, width=int(1.2 * S))
    d.polygon(sc(rot([(cx - 44, cy - 2.5), (cx + 34, cy - 2.5), (cx + 34, cy + 2.5), (cx - 44, cy + 2.5)], cx, cy, a)), fill=DAIKON, outline=(200, 200, 190, 255))
    for k in range(40):
        x, y = rot([(cx + rnd.uniform(-43, 33), cy + rnd.uniform(-2, 2))], cx, cy, a)[0]
        d.point((x * S, y * S), fill=(220, 220, 206, 255))
    for row in (-1, 1):                                                                                 # the stalls
        for k in range(8):
            sx = cx - 42 + k * 10
            sy = cy + row * 9.5
            g = new(); gd = ImageDraw.Draw(g)
            sl = rot([(sx - 5, sy - 5.5), (sx + 5, sy - 5.5), (sx + 5, sy + 5.5), (sx - 5, sy + 5.5)], sx, sy, 0.15 * row)
            sl = rot(sl, cx, cy, a)
            gd.polygon(sc(sl), fill=SLICE, outline=SLICEE)
            gd.line(sc(sl[0:2]), fill=(255, 255, 255, 230), width=int(0.7 * S))
            im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    hx, hy = rot([(cx + 44, cy)], cx, cy, a)[0]                                                          # the shiso at the head
    leaf = [(hx + 9 * math.cos(t) * (1 - 0.3 * abs(math.sin(t))), hy + 6 * math.sin(t)) for t in [i * 2 * math.pi / 30 for i in range(30)]]
    d.polygon(sc(leaf), fill=SHISO, outline=OL)
    d.line(sc([(hx - 8, hy), (hx + 8, hy)]), fill=SHISO2, width=int(0.8 * S))
    px, py = 100, 96                                                                                    # the ponzu
    d.ellipse(sc([(px - 13, py - 9), (px + 13, py + 9)]), fill=PLATE2, outline=OL, width=int(1.1 * S))
    d.ellipse(sc([(px - 10, py - 6.5), (px + 10, py + 6.5)]), fill=PONZU)
    d.arc(sc([(px - 8, py - 5), (px + 8, py + 5)]), 200, 280, fill=(200, 150, 100, 255), width=int(1.0 * S))
    save(im, 'SignatureCantor')


LAQ, LAQ2, LAQHI, BROTH, NOODLE = (34, 26, 30, 255), (120, 30, 34, 255), (90, 80, 86, 255), (244, 240, 228, 255), (240, 214, 140, 255)


def broth():
    rnd = random.Random(1403)
    im = new()
    shadow_ellipse(im, (12, 28, 116, 116))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(12, 28), (116, 116)]), fill=LAQ, outline=OL, width=int(1.3 * S))
    d.ellipse(sc([(16, 30), (112, 104)]), fill=LAQ2)
    d.arc(sc([(14, 30), (114, 112)]), 200, 300, fill=LAQHI, width=int(1.4 * S))
    d.ellipse(sc([(20, 34), (108, 100)]), fill=BROTH, outline=OL, width=int(0.8 * S))
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(9):                                                                                  # the noodles
        y0 = 46 + k * 5.5
        pts = [(26 + t * 3.2, y0 + math.sin(t * 0.9 + k) * 1.8) for t in range(26)]
        gd.line(sc(pts), fill=NOODLE, width=int(1.4 * S))
        gd.line(sc(pts), fill=(250, 236, 186, 255), width=int(0.5 * S))
    m = Image.new('L', g.size, 0); ImageDraw.Draw(m).ellipse(sc([(22, 36), (106, 98)]), fill=255)
    g.putalpha(ImageChops.multiply(g.split()[3], m))
    im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    milk = new(); ImageDraw.Draw(milk).ellipse(sc([(30, 40), (96, 92)]), fill=(255, 255, 250, 110)); im.alpha_composite(milk.filter(ImageFilter.GaussianBlur(4 * S)))
    d = ImageDraw.Draw(im)
    sl = [(44, 52), (78, 46), (84, 60), (50, 68)]                                                        # a slice of its throat
    d.polygon(sc(sl), fill=(252, 248, 244, 255), outline=OL)
    d.line(sc([(46, 54), (78, 48)]), fill=(255, 255, 255, 255), width=int(0.8 * S))
    for k in range(4): d.line(sc([(52 + k * 7, 52), (56 + k * 7, 64)]), fill=(226, 214, 206, 255), width=int(0.6 * S))
    bx, by = 78, 78                                                                                     # a ring of its hollow bone
    d.ellipse(sc([(bx - 11, by - 8), (bx + 11, by + 8)]), fill=(228, 220, 198, 255), outline=OL, width=int(1.1 * S))
    d.ellipse(sc([(bx - 6, by - 4.4), (bx + 6, by + 4.4)]), fill=(150, 120, 100, 255), outline=OL, width=int(0.7 * S))
    d.arc(sc([(bx - 9, by - 6.5), (bx + 9, by + 6.5)]), 200, 280, fill=(250, 246, 232, 255), width=int(1.0 * S))
    for k in range(9):
        x, y = rnd.uniform(34, 70), rnd.uniform(72, 92)
        d.ellipse(sc([(x - 2.2, y - 1.8), (x + 2.2, y + 1.8)]), fill=(110, 180, 80, 255), outline=OL, width=int(0.5 * S))
        d.ellipse(sc([(x - 0.8, y - 0.7), (x + 0.8, y + 0.7)]), fill=(200, 236, 170, 255))
    save(im, 'SignatureChoirBroth')


usuzukuri()
broth()
print('ok')
