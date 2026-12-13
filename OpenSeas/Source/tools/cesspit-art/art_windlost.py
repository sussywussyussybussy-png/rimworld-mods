# Round 225 of the perfect cesspit: things the wind took, come down in the drowned sky (Graphic_Random). 128x128, 1x1.
#   WindLost/WindLostA.png  an umbrella blown inside out, lying on its back, black with a red lining, ribs showing.
#   WindLost/WindLostB.png  a hat with a ribbon round it, a feather in the band.
#   WindLost/WindLostC.png  a shirt off somebody's line, sleeves out, a peg still on its shoulder.
#   WindLost/WindLostD.png  a bundle of letters tied with string, two come loose and lying open.
#   python art_windlost.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw, ImageFilter

D = os.path.join(sys.argv[1], 'WindLost')
S = 4
OL = (30, 30, 40, 255)
SHADOW = (60, 80, 110, 60)
BLACK, BLACK2 = (44, 44, 52, 255), (70, 70, 80, 255)
RED, RED2 = (196, 52, 56, 255), (150, 36, 42, 255)
STEEL = (180, 186, 196, 255)
WOOD, WOOD2 = (150, 106, 64, 255), (110, 76, 46, 255)
FELT, FELT2, FELT3 = (110, 84, 62, 255), (84, 62, 46, 255), (140, 110, 84, 255)
RIB, RIB2 = (60, 90, 150, 255), (40, 64, 110, 255)
FEATHER, FEATHER2 = (236, 232, 214, 255), (196, 188, 166, 255)
SHIRT, SHIRT2 = (232, 230, 220, 255), (196, 196, 190, 255)
STRIPE = (120, 150, 200, 255)
PAPER, PAPER2, INK = (238, 228, 200, 255), (206, 194, 160, 255), (90, 84, 110, 255)
STRING = (190, 150, 100, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def canvas(shadow_box):
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(sh).ellipse(sc(shadow_box), fill=SHADOW)
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    return im


def umbrella():
    im = canvas([(18, 66), (112, 108)])
    d = ImageDraw.Draw(im)
    cx, cy, R = 62, 70, 38
    n = 8
    pts = [(cx + math.cos(2 * math.pi * k / n + 0.2) * R, cy + math.sin(2 * math.pi * k / n + 0.2) * R * 0.62) for k in range(n)]
    # the canopy, scalloped, the red lining up because it's inside out
    for k in range(n):
        a, b = pts[k], pts[(k + 1) % n]
        d.polygon(sc([(cx, cy), a, b]), fill=RED if k % 2 else RED2, outline=OL, width=int(1.8 * S))
    for k in range(n):
        a, b = pts[k], pts[(k + 1) % n]
        mx, my = (a[0] + b[0]) / 2, (a[1] + b[1]) / 2
        d.polygon(sc([a, b, (mx + (mx - cx) * 0.12, my + (my - cy) * 0.12)]), fill=BLACK, outline=OL, width=int(1.4 * S))
    for (x, y) in pts:   # the ribs, bent
        d.line(sc([(cx, cy), (x, y)]), fill=OL, width=int(2.6 * S))
        d.line(sc([(cx, cy), (x, y)]), fill=STEEL, width=int(1 * S))
    # the shaft and crook handle, sticking up out of the middle and over
    d.line(sc([(cx, cy), (cx + 22, cy - 30)]), fill=OL, width=int(4 * S))
    d.line(sc([(cx, cy), (cx + 22, cy - 30)]), fill=STEEL, width=int(2 * S))
    d.arc(sc([(cx + 16, cy - 44), (cx + 34, cy - 26)]), 160, 360, fill=OL, width=int(5 * S))
    d.arc(sc([(cx + 16, cy - 44), (cx + 34, cy - 26)]), 160, 360, fill=WOOD, width=int(3 * S))
    return im


def hat():
    im = canvas([(24, 70), (108, 104)])
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(20, 56), (108, 100)]), fill=FELT2, outline=OL, width=int(2.4 * S))        # brim
    d.ellipse(sc([(28, 60), (100, 94)]), fill=FELT)
    d.ellipse(sc([(38, 52), (90, 86)]), fill=FELT, outline=OL, width=int(2.2 * S))           # crown, from above
    d.arc(sc([(38, 52), (90, 86)]), 20, 160, fill=RIB, width=int(5 * S))                       # the ribbon round it
    d.arc(sc([(38, 52), (90, 86)]), 30, 150, fill=RIB2, width=int(1.4 * S))
    d.ellipse(sc([(46, 58), (82, 78)]), fill=FELT3)
    d.line(sc([(52, 66), (76, 64)]), fill=FELT2, width=int(1.6 * S))                            # the pinch
    # a feather tucked in the band
    d.polygon(sc([(84, 80), (112, 54), (116, 58), (90, 84)]), fill=FEATHER, outline=OL, width=int(1.6 * S))
    d.line(sc([(86, 82), (114, 56)]), fill=FEATHER2, width=int(1.2 * S))
    return im


def shirt():
    im = canvas([(14, 70), (114, 110)])
    d = ImageDraw.Draw(im)
    body = [(44, 36), (58, 32), (70, 32), (84, 36), (112, 50), (104, 62), (88, 54), (90, 100), (38, 100), (40, 54), (22, 64), (14, 52)]
    d.polygon(sc(body), fill=SHIRT, outline=OL, width=int(2.2 * S))
    for x in (50, 62, 74, 86):
        d.line(sc([(x - 4, 40), (x - 4, 98)]), fill=STRIPE, width=int(1.6 * S))
    d.polygon(sc([(56, 32), (64, 44), (72, 32)]), fill=SHIRT2, outline=OL, width=int(1.6 * S))   # collar
    d.line(sc([(64, 44), (64, 98)]), fill=SHIRT2, width=int(1.4 * S))
    for y in (54, 66, 78, 90):
        d.ellipse(sc([(62, y - 1.6), (66, y + 1.6)]), fill=OL)
    # the peg still on the shoulder
    d.rectangle(sc([(82, 24), (88, 44)]), fill=WOOD, outline=OL, width=int(1.4 * S))
    d.line(sc([(85, 26), (85, 42)]), fill=WOOD2, width=int(1 * S))
    return im


def letters():
    im = canvas([(16, 66), (114, 108)])
    d = ImageDraw.Draw(im)
    # two loose, open
    for (x, y, rot) in ((34, 76, -12), (94, 70, 14)):
        w, h = 22, 28
        c, s_ = math.cos(math.radians(rot)), math.sin(math.radians(rot))
        corners = [(-w / 2, -h / 2), (w / 2, -h / 2), (w / 2, h / 2), (-w / 2, h / 2)]
        pts = [(x + px * c - py * s_, y + px * s_ + py * c) for px, py in corners]
        d.polygon(sc(pts), fill=PAPER, outline=OL, width=int(1.6 * S))
        for k in range(5):
            yy = -h / 2 + 6 + k * 4.4
            a = (x + (-w / 2 + 4) * c - yy * s_, y + (-w / 2 + 4) * s_ + yy * c)
            b = (x + (w / 2 - 4 - (k == 4) * 6) * c - yy * s_, y + (w / 2 - 4 - (k == 4) * 6) * s_ + yy * c)
            d.line(sc([a, b]), fill=INK, width=int(1 * S))
    # the bundle, tied
    for k, (dx, dy) in enumerate(((0, 6), (-2, 2), (1, -2))):
        d.rectangle(sc([(46 + dx, 50 + dy), (84 + dx, 76 + dy)]), fill=PAPER if k % 2 == 0 else PAPER2, outline=OL, width=int(1.6 * S))
    d.polygon(sc([(47, 48), (65, 62), (83, 48)]), fill=PAPER2, outline=OL, width=int(1.2 * S))   # the top envelope's flap
    d.line(sc([(65, 46), (65, 84)]), fill=STRING, width=int(1.8 * S))
    d.line(sc([(44, 64), (86, 64)]), fill=STRING, width=int(1.8 * S))
    d.ellipse(sc([(62, 61), (68, 67)]), fill=STRING, outline=OL, width=int(1 * S))
    d.ellipse(sc([(70, 68), (78, 74)]), fill=(190, 50, 50, 255), outline=OL, width=int(1 * S))     # a stamp
    return im


save(umbrella(), 'WindLostA')
save(hat(), 'WindLostB')
save(shirt(), 'WindLostC')
save(letters(), 'WindLostD')
print('ok')
