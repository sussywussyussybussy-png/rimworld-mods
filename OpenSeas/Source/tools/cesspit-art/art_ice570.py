# Round 570 of the perfect cesspit: the ice grotto's expedition depots, ice axes, light shafts and frost flowers
# (PitPlacesG.cs, the end of IceLayout).
#   ExpeditionDepot    a cairn of cut ice blocks, a bamboo pole in the top with a black pennant frozen stiff, the tins
#                      stacked and lashed under canvas in its lee, a cocoa tin tied to the pole
#   IceAxe             an ice axe driven to the head into a lump of the blue wall-ice, shaft standing out, a coil of
#                      hemp rope hung on it
#   IceLightShaft      a pool of blue light on the ice from a thin place in the roof, motes turning in it
#   IceLightShaftMoon  the same pool at night: faint silver moonlight with the roof's bubbles' shadows in it
#   IceFrostFlowers    a patch of little feathery ice-crystal rosettes furring the blue ice
#   128x128 each, drawn at 4x and brought down.
#   python art_ice570.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (22, 24, 30, 255)


def save(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, name + '.png'))


def sc(pts): return [(x * S, y * S) for x, y in pts]
def new(): return Image.new('RGBA', (W, W), (0, 0, 0, 0))
def lw(w): return max(1, int(w * S))


def shadow(im, box, a=110):
    l = new(); ImageDraw.Draw(l).ellipse(sc([box[:2], box[2:]]), fill=(10, 14, 24, a))
    im.alpha_composite(l.filter(ImageFilter.GaussianBlur(3 * S)))


ICE, ICED, ICEL = (176, 214, 236, 255), (110, 156, 196, 255), (230, 244, 252, 255)


def block(d, x, y, w, h):
    d.rectangle(sc([(x, y), (x + w, y + h)]), fill=ICE, outline=OL)
    d.rectangle(sc([(x + 1, y + 1), (x + w - 1, y + 3)]), fill=ICEL)
    d.line(sc([(x + w - 1.5, y + 3), (x + w - 1.5, y + h - 1)]), fill=ICED, width=lw(1.2))


def depot():
    rnd = random.Random(5701)
    im = new()
    shadow(im, (14, 92, 116, 120))
    d = ImageDraw.Draw(im)
    # the tins in its lee, under a canvas sheet lashed down
    d.polygon(sc([(70, 112), (112, 112), (110, 92), (96, 86), (74, 90)]), fill=(196, 184, 150, 255), outline=OL)
    for k in range(4): d.line(sc([(74 + k * 10, 90 - (k % 2) * 2), (72 + k * 10, 112)]), fill=(150, 138, 104, 255), width=lw(1))
    d.line(sc([(70, 100), (112, 102)]), fill=(120, 90, 60, 255), width=lw(1.4))
    for k in range(3):                                                             # tins showing at the edge
        x = 92 + k * 7
        d.rectangle(sc([(x, 104), (x + 6, 112)]), fill=(170, 60, 50, 255), outline=OL)
        d.line(sc([(x, 107), (x + 6, 107)]), fill=(230, 200, 120, 255), width=lw(1))
    # the cairn: rows of cut ice blocks, narrowing
    rows = [(18, 98, 6, 14), (24, 84, 5, 14), (30, 70, 4, 14), (36, 56, 3, 14)]
    for (x0, y0, n, h) in rows:
        for k in range(n):
            block(d, x0 + k * 12 + rnd.uniform(-1, 1), y0, 12, h)
    # the pole and the frozen pennant, the cocoa tin tied on
    d.line(sc([(54, 58), (54, 8)]), fill=OL, width=lw(3.2)); d.line(sc([(54, 58), (54, 8)]), fill=(206, 186, 120, 255), width=lw(1.8))
    for y in (20, 34, 48): d.line(sc([(52.4, y), (55.6, y)]), fill=(150, 130, 70, 255), width=lw(1))
    d.polygon(sc([(55, 10), (84, 14), (78, 19), (86, 24), (55, 26)]), fill=(28, 28, 34, 255), outline=OL)
    d.line(sc([(60, 14), (80, 18)]), fill=(240, 248, 255, 200), width=lw(0.8))   # rime on it
    d.rectangle(sc([(56, 36), (63, 46)]), fill=(150, 90, 50, 255), outline=OL)
    d.line(sc([(55, 38), (57, 38)]), fill=(200, 180, 140, 255), width=lw(1))
    # rime on the blocks
    for _ in range(30):
        x, y = rnd.uniform(20, 80), rnd.uniform(56, 112)
        d.point(sc([(x, y)])[0], fill=(255, 255, 255, 255))
    return im


def axe():
    im = new()
    shadow(im, (24, 96, 110, 118))
    d = ImageDraw.Draw(im)
    # a lump of the wall's blue ice, the axe's pick buried in it
    d.polygon(sc([(8, 116), (12, 60), (30, 36), (54, 34), (62, 56), (60, 116)]), fill=ICE, outline=OL)
    d.polygon(sc([(14, 112), (18, 64), (32, 44), (46, 42)]), fill=ICEL)
    d.line(sc([(50, 40), (56, 110)]), fill=ICED, width=lw(2))
    d.polygon(sc([(52, 62), (60, 60), (60, 68), (52, 70)]), fill=(60, 64, 72, 255), outline=OL)    # the head, at the ice
    # the shaft standing out, leaning down
    d.line(sc([(58, 64), (110, 92)]), fill=OL, width=lw(5)); d.line(sc([(58, 64), (110, 92)]), fill=(170, 120, 70, 255), width=lw(3.2))
    d.polygon(sc([(108, 88), (116, 92), (112, 100), (106, 96)]), fill=(120, 124, 132, 255), outline=OL)   # the spike
    d.line(sc([(62, 64), (106, 88)]), fill=(214, 170, 110, 255), width=lw(0.8))
    # a coil of hemp rope hung on it, frozen
    for k in range(4):
        d.ellipse(sc([(70 + k, 70 + k * 1.5), (96 - k, 108 - k)]), outline=OL, width=lw(3.4))
        d.ellipse(sc([(70 + k, 70 + k * 1.5), (96 - k, 108 - k)]), outline=(196, 170, 110, 255), width=lw(2))
    d.line(sc([(84, 108), (88, 120)]), fill=(196, 170, 110, 255), width=lw(2))
    d.line(sc([(74, 80), (92, 78)]), fill=(240, 248, 255, 220), width=lw(1))      # rime
    return im


def shaft(night=False):
    rnd = random.Random(5703 if not night else 5704)
    im = new()
    col = (150, 210, 255) if not night else (214, 222, 240)
    g = new(); gd = ImageDraw.Draw(g)
    a0 = 150 if not night else 90
    gd.ellipse(sc([(14, 30), (114, 100)]), fill=col + (a0,))
    gd.ellipse(sc([(30, 42), (98, 88)]), fill=(255, 255, 255, 90 if not night else 50))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(9 * S)))
    d = ImageDraw.Draw(im)
    if night:
        for _ in range(9):                                                         # the roof's bubbles' shadows
            x, y, r = rnd.uniform(30, 98), rnd.uniform(44, 86), rnd.uniform(2, 5)
            d.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), outline=(150, 160, 190, 90), width=lw(1.2))
    else:
        for _ in range(14):                                                        # motes turning in it
            x, y, r = rnd.uniform(30, 98), rnd.uniform(20, 96), rnd.uniform(0.6, 1.4)
            d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(240, 250, 255, 220))
        for k in range(3):                                                         # caustic ripples
            y = 52 + k * 10
            d.arc(sc([(36 + k * 4, y - 6), (92 - k * 4, y + 6)]), 200, 340, fill=(220, 240, 255, 120), width=lw(1))
    return im


def frost():
    rnd = random.Random(5705)
    im = new()
    g = new(); ImageDraw.Draw(g).ellipse(sc([(12, 30), (116, 104)]), fill=(200, 226, 244, 90))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(6 * S)))
    d = ImageDraw.Draw(im)
    for _ in range(26):
        x, y = rnd.gauss(64, 20), rnd.gauss(67, 13)
        if not (12 < x < 116 and 30 < y < 104): continue
        r = rnd.uniform(3, 6.5)
        n = rnd.randint(5, 7)
        for k in range(n):
            a = k / n * math.pi * 2 + rnd.uniform(-0.2, 0.2)
            ex, ey = x + math.cos(a) * r, y + math.sin(a) * r * 0.7
            d.line(sc([(x, y), (ex, ey)]), fill=(140, 180, 214, 255), width=lw(1.4))
            d.line(sc([(x, y), (ex, ey)]), fill=(252, 254, 255, 255), width=lw(0.8))
            for t in (0.45, 0.75):                                                 # feathered barbs
                bx, by = x + math.cos(a) * r * t, y + math.sin(a) * r * 0.7 * t
                for s in (-1, 1):
                    d.line(sc([(bx, by), (bx + math.cos(a + s * 0.8) * r * 0.3, by + math.sin(a + s * 0.8) * r * 0.21)]), fill=(240, 248, 255, 255), width=lw(0.6))
        d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(255, 255, 255, 255))
    return im


save(depot(), 'ExpeditionDepot')
save(axe(), 'IceAxe')
save(shaft(), 'IceLightShaft')
save(shaft(True), 'IceLightShaftMoon')
save(frost(), 'IceFrostFlowers')
print('ok')
