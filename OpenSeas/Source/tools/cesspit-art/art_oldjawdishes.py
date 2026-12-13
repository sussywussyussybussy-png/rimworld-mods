# The Old Jaw's two dishes (Design/PitLeviathans.md). 128x128, in the cooking art's manner: thick dark outlines,
# flat colour with a highlight.
#   Cooking/SignatureOldJaw.png      old jaw usuzukuri: a split slab of fossil-bed stone with the print of a shell in one
#                                    corner, and on it the pale firm flesh cut paper-thin, the slices laid overlapping in a
#                                    spiral like an ammonite's coil, a little green jade-coloured dipping sauce in a stone
#                                    cup beside
#   Cooking/SignaturePlateRoast.png  plate-roasted Old Jaw: one of its helmet's plates, curved like a dish, bronze and grey
#                                    and pitted, still riveted at the edge, with a thick piece of the flank roasted brown in
#                                    it over the coals, a crust of sea salt on top and its juices pooled round it
#   python art_oldjawdishes.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
OL = (26, 22, 24, 255)
STONE, STONE2, STONEHI = (150, 140, 124, 255), (110, 102, 90, 255), (186, 178, 160, 255)
FLESH, FLESH2, FLESHHI = (244, 226, 212, 205), (222, 190, 176, 255), (255, 246, 238, 255)
JADE, JADE2 = (90, 160, 110, 255), (50, 110, 70, 255)
PLATE, PLATE2, PLATEG = (124, 92, 58, 255), (78, 56, 36, 255), (112, 112, 116, 255)
ROAST, ROAST2, ROASTHI = (156, 96, 52, 255), (110, 62, 30, 255), (206, 150, 96, 255)
SALT = (246, 244, 238, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def shadow(im, pts, dx=2, dy=3, a=90):
    lay = new(); ImageDraw.Draw(lay).polygon(sc([(x + dx, y + dy) for x, y in pts]), fill=(20, 16, 14, a))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(2 * S)))


def usuzukuri():
    rnd = random.Random(21)
    im = new()
    slab = [(8, 34), (112, 22), (122, 92), (20, 106)]
    shadow(im, slab)
    d = ImageDraw.Draw(im)
    d.polygon(sc(slab), fill=STONE, outline=OL, width=int(1.3 * S))
    d.line(sc([(10, 38), (112, 26)]), fill=STONEHI, width=int(1.4 * S))
    for _ in range(90):
        x, y = rnd.uniform(14, 116), rnd.uniform(30, 100)
        d.point(sc([(x, y)]), fill=STONE2)
    # the print of a shell, pressed into the stone in one corner
    cx, cy = 100, 82
    for k in range(14):
        a = k * 0.55; r = 2 + k * 0.75
        d.arc(sc([(cx - r, cy - r), (cx + r, cy + r)]), math.degrees(a), math.degrees(a) + 60, fill=STONE2, width=int(0.9 * S))
    # the slices, paper-thin and overlapping, laid round in an ammonite's coil
    cx, cy = 56, 64
    n = 24
    for k in range(n, 0, -1):
        t = k / n
        a = t * 4.6 * math.pi / 2 + 0.4
        r = 6 + t * 30
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.82
        w = 4 + t * 5
        petal = [(x + math.cos(a + 1.57) * w, y + math.sin(a + 1.57) * w * 0.8), (x + math.cos(a) * w * 0.7, y + math.sin(a) * w * 0.6),
                 (x - math.cos(a + 1.57) * w, y - math.sin(a + 1.57) * w * 0.8), (x - math.cos(a) * w * 0.7, y - math.sin(a) * w * 0.6)]
        lay = new(); ld = ImageDraw.Draw(lay)
        ld.ellipse(sc([(x - w, y - w * 0.75), (x + w, y + w * 0.75)]), fill=FLESH, outline=(150, 110, 96, 255), width=int(0.8 * S))
        ld.line(sc([(x - w * 0.6, y - w * 0.2), (x + w * 0.5, y - w * 0.4)]), fill=FLESHHI, width=int(1 * S))
        ld.line(sc([(x - w * 0.4, y + w * 0.3), (x + w * 0.6, y + w * 0.1)]), fill=FLESH2, width=int(0.7 * S))
        im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - 5, cy - 4), (cx + 5, cy + 4)]), fill=FLESH2, outline=(150, 110, 96, 255))
    # the stone cup of green sauce
    d.ellipse(sc([(94, 34), (114, 50)]), fill=STONE2, outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(97, 37), (111, 47)]), fill=JADE, outline=JADE2)
    d.ellipse(sc([(100, 38), (105, 41)]), fill=(170, 220, 180, 255))
    return im


def smooth(ps, n=6):
    out = []
    for i in range(len(ps)):
        a, b = ps[i], ps[(i + 1) % len(ps)]
        for k in range(n):
            t = k / n; out.append((a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t))
    for _ in range(3):
        out = [((out[i - 1][0] + 2 * out[i][0] + out[(i + 1) % len(out)][0]) / 4, (out[i - 1][1] + 2 * out[i][1] + out[(i + 1) % len(out)][1]) / 4) for i in range(len(out))]
    return out


def plate_roast():
    rnd = random.Random(22)
    im = new()
    dish = [(10, 60), (24, 34), (64, 24), (106, 32), (122, 60), (108, 92), (64, 104), (22, 92)]
    shadow(im, dish)
    d = ImageDraw.Draw(im)
    d.polygon(sc(smooth(dish)), fill=PLATE, outline=OL, width=int(1.4 * S))
    # the pitted bone, a grey patch where the plate met the next one, rivets round the edge
    inner = [(22, 60), (32, 42), (64, 34), (96, 40), (110, 60), (98, 82), (64, 92), (30, 82)]
    d.polygon(sc(smooth(inner)), fill=PLATE2)
    for _ in range(120):
        x, y = rnd.uniform(12, 120), rnd.uniform(28, 100)
        d.point(sc([(x, y)]), fill=(60, 42, 26, 255))
    d.polygon(sc([(10, 60), (24, 34), (34, 40), (22, 62)]), fill=PLATEG, outline=OL)
    for p in dish:
        x, y = p[0] + (64 - p[0]) * 0.08, p[1] + (64 - p[1]) * 0.08
        d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 2)]), fill=(186, 156, 112, 255), outline=OL)
    # the juices pooled in the curve of the plate
    d.polygon(sc([(30, 66), (40, 52), (90, 50), (100, 66), (84, 82), (44, 82)]), fill=(150, 90, 40, 200))
    # the roast: a thick piece of flank, browned, the grain showing, a crust of salt
    roast = [(36, 58), (52, 44), (86, 44), (96, 58), (84, 74), (48, 76)]
    d.polygon(sc(smooth(roast, 4)), fill=ROAST, outline=OL, width=int(1.3 * S))
    d.polygon(sc([(40, 58), (54, 48), (84, 48), (90, 56), (60, 58)]), fill=ROASTHI)
    for k in range(6):
        x = 46 + k * 8
        d.line(sc([(x, 60), (x + 4, 72)]), fill=ROAST2, width=int(1 * S))
    for _ in range(26):
        x, y = rnd.uniform(46, 86), rnd.uniform(46, 58)
        d.rectangle(sc([(x, y), (x + 1.4, y + 1.4)]), fill=SALT)
    # a sprig laid across it
    d.line(sc([(54, 52), (78, 66)]), fill=(60, 110, 50, 255), width=int(1.6 * S))
    for k in range(4):
        x, y = 58 + k * 5, 54 + k * 3
        d.ellipse(sc([(x - 2, y - 3.4), (x + 2, y)]), fill=(90, 150, 70, 255), outline=(40, 70, 34, 255))
    return im


for name, fn in (('SignatureOldJaw', usuzukuri), ('SignaturePlateRoast', plate_roast)):
    im = fn()
    bb = im.getbbox()
    side = max(bb[2] - bb[0], bb[3] - bb[1]) + 6 * S
    out = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    out.alpha_composite(im.crop(bb), ((side - (bb[2] - bb[0])) // 2, (side - (bb[3] - bb[1])) // 2))
    out.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))
print('ok')
