# The Amber Sleeper's two dishes (Design/PitLeviathans.md). 128x128, in the cooking art's manner: thick dark outlines,
# flat colour with a highlight.
#   Cooking/SignatureAmberSleeper.png   amber-cured sashimi: a long slab of honey-gold amber for a plate, see-through, with
#                                       bubbles caught in it; on it thin slices of the pale meat fanned out, each edged
#                                       gold where the amber cured it, a sprig of pine and a few drops of resin
#   Cooking/SignatureFirstSeaSoup.png   first-sea soup: a bowl of dark trench stone, a clear broth gold-green as the first
#                                       sea, pieces of the blue-skinned fish in it blotched white, ribbons of the oldest
#                                       weed, a bubble or two rising, steam curling up
#   python art_amberdishes.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
OL = (26, 22, 24, 255)
AMB, AMB2, AMB3 = (226, 146, 40, 255), (250, 200, 96, 255), (176, 96, 24, 255)
MEAT, MEAT2, MEAT3 = (246, 222, 212, 255), (232, 190, 176, 255), (255, 244, 238, 255)
PINE, PINE2 = (60, 110, 60, 255), (100, 150, 80, 255)
STONE, STONE2, STONE3 = (78, 70, 64, 255), (56, 50, 46, 255), (116, 106, 96, 255)
BROTH, BROTH2 = (196, 186, 90, 255), (226, 214, 130, 255)
SKIN, SKIN2 = (52, 84, 140, 255), (226, 232, 236, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def curve(p0, p1, p2, n=16):
    return [((1 - t) ** 2 * p0[0] + 2 * (1 - t) * t * p1[0] + t * t * p2[0], (1 - t) ** 2 * p0[1] + 2 * (1 - t) * t * p1[1] + t * t * p2[1])
            for t in [i / n for i in range(n + 1)]]


def sashimi():
    im = new(); d = ImageDraw.Draw(im)
    rnd = random.Random(8801)
    # the amber slab, a little from above: a rounded oblong, thick, see-through
    slab = []
    for i in range(48):
        a = 2 * math.pi * i / 48
        rx, ry = 54 + 3 * math.sin(3 * a + 0.5), 24 + 2 * math.sin(5 * a)
        slab.append((64 + rx * math.cos(a), 70 + ry * math.sin(a) - 4 * math.cos(a)))
    side = [(x, y + 7) for (x, y) in slab]
    d.polygon(sc(side), fill=AMB3, outline=OL)
    lay = new(); ld = ImageDraw.Draw(lay)
    ld.polygon(sc(slab), fill=AMB)
    glow = new(); ImageDraw.Draw(glow).polygon(sc([(30, 60), (90, 54), (96, 74), (34, 82)]), fill=AMB2)
    lay.alpha_composite(glow.filter(ImageFilter.GaussianBlur(6 * S)))
    ld = ImageDraw.Draw(lay)
    for _ in range(12):
        x, y = rnd.uniform(18, 110), rnd.uniform(52, 90)
        r = rnd.uniform(0.7, 1.6)
        ld.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=(255, 236, 190, 230), width=int(0.6 * S))
    m = Image.new('L', lay.size, 0); ImageDraw.Draw(m).polygon(sc(slab), fill=255)
    lay.putalpha(ImageChops.multiply(lay.split()[3], m))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    d.polygon(sc(slab), outline=OL, width=int(1.2 * S))
    d.line(sc(slab[28:40]), fill=(255, 240, 200, 255), width=int(1.4 * S))
    # the slices, overlapped like shingles: each a long leaf of pale meat with lines of fat, gold where the amber cured it
    for k in range(6):
        cx, cy = 30 + k * 11, 72 - k * 2
        a = -0.9 + k * 0.06
        pts = []
        for i in range(24):
            t = 2 * math.pi * i / 24
            px, py = 16 * math.cos(t), 6.5 * math.sin(t) * (1 + 0.25 * math.cos(t))
            pts.append((cx + px * math.cos(a) - py * math.sin(a), cy + px * math.sin(a) + py * math.cos(a)))
        d.polygon(sc(pts), fill=MEAT, outline=OL)
        d.line(sc(pts[2:11]), fill=AMB2, width=int(2.2 * S))
        d.line(sc(pts[2:11]), fill=AMB, width=int(1.0 * S))
        for f in (-2.0, 1.5):
            q0 = (cx - 10 * math.cos(a) - f * math.sin(a), cy - 10 * math.sin(a) + f * math.cos(a))
            q1 = (cx + 9 * math.cos(a) - (f - 1) * math.sin(a), cy + 9 * math.sin(a) + (f - 1) * math.cos(a))
            d.line(sc([q0, q1]), fill=MEAT3 if f < 0 else MEAT2, width=int(0.9 * S))
    # a sprig of pine, and drops of resin
    stem = curve((90, 86), (104, 80), (114, 70), 10)
    d.line(sc(stem), fill=OL, width=int(2.2 * S))
    d.line(sc(stem), fill=(110, 80, 50, 255), width=int(1.2 * S))
    for i in range(1, 10):
        x, y = stem[i]
        for sgn in (-1, 1):
            d.line(sc([(x, y), (x + 3 + sgn * 1.5, y + sgn * 4)]), fill=PINE if i % 2 else PINE2, width=int(1.0 * S))
    for (x, y, r) in ((18, 76, 1.8), (24, 84, 1.2), (98, 90, 1.5)):
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=AMB2, outline=OL)
    return im


def soup():
    im = new(); d = ImageDraw.Draw(im)
    rnd = random.Random(8802)
    # the stone bowl, from a little above
    d.polygon(sc(curve((10, 62), (64, 128), (118, 62), 24)), fill=STONE2, outline=OL)
    d.ellipse(sc([(10, 40), (118, 84)]), fill=STONE, outline=OL)
    d.ellipse(sc([(16, 44), (112, 80)]), fill=STONE2)
    d.arc(sc([(10, 40), (118, 84)]), 200, 300, fill=STONE3, width=int(1.4 * S))
    # the broth
    lay = new(); ld = ImageDraw.Draw(lay)
    ld.ellipse(sc([(19, 47), (109, 78)]), fill=BROTH)
    g = new(); ImageDraw.Draw(g).ellipse(sc([(30, 50), (80, 66)]), fill=BROTH2)
    lay.alpha_composite(g.filter(ImageFilter.GaussianBlur(5 * S)))
    m = Image.new('L', lay.size, 0); ImageDraw.Draw(m).ellipse(sc([(19, 47), (109, 78)]), fill=255)
    lay.putalpha(ImageChops.multiply(lay.split()[3], m))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    # ribbons of the oldest weed
    for (p0, p1, p2) in (((28, 60), (40, 52), (52, 62)), ((70, 70), (84, 62), (98, 70)), ((86, 54), (94, 50), (102, 58))):
        path = curve(p0, p1, p2, 12)
        d.line(sc(path), fill=OL, width=int(3.2 * S))
        d.line(sc(path), fill=(90, 140, 90, 255), width=int(2.0 * S))
    # pieces of the fish: rough pale blocks of the flesh, a strip of its blue skin along the top of each, blotched white
    for (cx, cy, w, h, a) in ((46, 64, 11, 7, -0.2), (74, 58, 10, 6, 0.25), (62, 71, 8, 5.5, 0.05)):
        ca, sa = math.cos(a), math.sin(a)
        def rot(px, py): return (cx + px * ca - py * sa, cy + px * sa + py * ca)
        block = [rot(-w, -h * 0.6), rot(-w * 0.6, -h), rot(w * 0.7, -h * 0.9), rot(w, -h * 0.3), rot(w * 0.9, h * 0.8), rot(-w * 0.8, h)]
        d.polygon(sc(block), fill=MEAT, outline=OL)
        skin = [rot(-w, -h * 0.6), rot(-w * 0.6, -h), rot(w * 0.7, -h * 0.9), rot(w, -h * 0.3), rot(w * 0.8, -h * 0.05), rot(-w * 0.9, -h * 0.25)]
        d.polygon(sc(skin), fill=SKIN, outline=OL)
        for _ in range(3):
            px, py = rnd.uniform(-w * 0.6, w * 0.6), rnd.uniform(-h * 0.75, -h * 0.35)
            x, y = rot(px, py)
            d.ellipse(sc([(x - 1.3, y - 0.8), (x + 1.3, y + 0.8)]), fill=SKIN2)
        x0, y0 = rot(-w * 0.5, h * 0.3); x1, y1 = rot(w * 0.6, h * 0.1)
        d.line(sc([(x0, y0), (x1, y1)]), fill=MEAT2, width=int(0.8 * S))
    # bubbles rising
    for (x, y, r) in ((90, 66, 1.8), (36, 54, 1.3), (64, 52, 1.0)):
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=(250, 246, 200, 255), width=int(0.7 * S))
    # steam
    st = new(); sd = ImageDraw.Draw(st)
    for (x0, ph) in ((40, 0.0), (64, 1.3), (88, 2.4)):
        pts = [(x0 + 5 * math.sin(ph + t * 0.35), 44 - t * 1.6) for t in range(0, 22)]
        sd.line(sc(pts), fill=(255, 255, 255, 140), width=int(2.4 * S), joint='curve')
    im.alpha_composite(st.filter(ImageFilter.GaussianBlur(1.2 * S)))
    return im


for name, fn in (('SignatureAmberSleeper', sashimi), ('SignatureFirstSeaSoup', soup)):
    im = fn()
    bb = im.getbbox()
    side = max(bb[2] - bb[0], bb[3] - bb[1]) + 6 * S
    out = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    out.alpha_composite(im.crop(bb), ((side - (bb[2] - bb[0])) // 2, (side - (bb[3] - bb[1])) // 2))
    out.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))
print('ok')
