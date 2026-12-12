# Round 180 of the perfect cesspit: the pressing dark's tunnels get the marks of the divers who went down them in pairs.
# 128x128 each.
#   GuideStake.png     (1x1, drawn at 1.3) an iron stake hammered slantwise into the rock at the tunnel wall, a knotted
#                      guide line tied off on it and running away both ways, a little brass tag hung on the stake.
#   DeadEndCache.png   (1x1, drawn at 1.3) a bundle wrapped in oilskin and lashed with cord, left at a tunnel's dead end
#                      for whoever comes next, a dead lantern on top, an arrow chalked on the rock behind pointing back.
#   python art_dark.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (18, 16, 18, 255)
IRON, IRON2, IRON3 = (78, 78, 86, 255), (54, 54, 60, 255), (120, 120, 130, 255)
ROPE, ROPE2 = (196, 170, 120, 255), (150, 124, 82, 255)
ROCK, ROCK2 = (92, 88, 92, 255), (66, 62, 66, 255)
BRASS = (214, 176, 80, 255)
OILSKIN, OILSKIN2, OILSKIN3 = (120, 108, 52, 255), (92, 82, 38, 255), (154, 140, 74, 255)
CHALK = (226, 226, 214, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def rope(d, pts, knots=()):
    d.line(sc(pts), fill=OL, width=int(4.4 * S), joint='curve')
    d.line(sc(pts), fill=ROPE, width=int(2.6 * S), joint='curve')
    for i in range(len(pts) - 1):                                                               # the lay of the rope
        (x0, y0), (x1, y1) = pts[i], pts[i + 1]
        n = int(math.hypot(x1 - x0, y1 - y0) / 4)
        for k in range(n):
            t = (k + 0.5) / max(n, 1)
            x, y = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
            d.line(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=ROPE2, width=S)
    for x, y in knots:
        d.ellipse(sc([(x - 3.5, y - 3.5), (x + 3.5, y + 3.5)]), fill=ROPE, outline=OL, width=int(1.6 * S))


# ---------------------------------------------------------------- the guide stake
im, d = canvas()
wall = [(8, 44), (14, 28), (30, 22), (42, 12), (62, 16), (76, 10), (96, 20), (104, 36), (92, 52), (74, 58), (52, 62), (28, 58)]
d.polygon(sc(wall), fill=ROCK, outline=OL, width=3 * S)                                         # the bit of wall it is in
d.polygon(sc([(28, 48), (52, 52), (74, 46), (92, 52), (74, 58), (52, 62), (28, 58)]), fill=ROCK2)
d.line(sc([(30, 30), (44, 34), (50, 24)]), fill=ROCK2, width=int(1.6 * S))
d.line(sc([(72, 22), (84, 34)]), fill=ROCK2, width=int(1.6 * S))
d.ellipse(sc([(44, 40), (58, 50)]), fill=ROCK2, outline=OL, width=2 * S)                         # the hole it was driven into
# the line running away both ways, sagging
rope(d, [(4, 98), (22, 92), (40, 84), (52, 72)], knots=((20, 93),))
rope(d, [(56, 72), (78, 84), (100, 96), (124, 104)], knots=((90, 91),))
# the stake, slanting out of the rock
d.line(sc([(50, 46), (62, 92)]), fill=OL, width=int(8 * S))
d.line(sc([(50, 46), (62, 92)]), fill=IRON, width=int(5.4 * S))
d.line(sc([(49, 50), (59, 90)]), fill=IRON3, width=int(1.4 * S))
d.ellipse(sc([(54, 86), (70, 98)]), fill=IRON2, outline=OL, width=2 * S)                         # the eye at the end
d.ellipse(sc([(59, 89), (65, 95)]), fill=(0, 0, 0, 0), outline=OL, width=int(1.4 * S))
rope(d, [(52, 72), (56, 70), (60, 74), (56, 76), (54, 72)])                                     # the hitch round it
# the brass tag
d.line(sc([(62, 94), (70, 106)]), fill=OL, width=int(1.4 * S))
d.rounded_rectangle(sc([(64, 104), (80, 116)]), radius=2 * S, fill=BRASS, outline=OL, width=2 * S)
d.line(sc([(68, 109), (76, 109)]), fill=(120, 90, 40, 255), width=S)
d.line(sc([(68, 112), (74, 112)]), fill=(120, 90, 40, 255), width=S)
save(im, 'GuideStake')

# ---------------------------------------------------------------- the dead-end cache
im, d = canvas()
end = [(4, 58), (2, 34), (14, 16), (34, 8), (58, 4), (84, 6), (106, 12), (122, 28), (126, 54), (104, 62), (64, 64), (26, 64)]
d.polygon(sc(end), fill=ROCK, outline=OL, width=3 * S)                                          # the rock at the dead end
d.polygon(sc([(4, 52), (40, 46), (80, 48), (124, 44), (126, 54), (104, 62), (64, 64), (26, 64), (4, 58)]), fill=ROCK2)
d.line(sc([(16, 36), (24, 24), (36, 20)]), fill=ROCK2, width=int(1.6 * S))
d.line(sc([(110, 22), (114, 36)]), fill=ROCK2, width=int(1.6 * S))
d.line(sc([(84, 22), (40, 26)]), fill=CHALK, width=int(3 * S))                                   # the chalked arrow, pointing back
d.line(sc([(40, 26), (50, 18)]), fill=CHALK, width=int(3 * S))
d.line(sc([(40, 26), (50, 34)]), fill=CHALK, width=int(3 * S))
for k in range(3):                                                                              # and a tally: three have been this far
    d.line(sc([(92 + k * 6, 16), (92 + k * 6, 32)]), fill=CHALK, width=int(2.4 * S))
d.ellipse(sc([(14, 104), (114, 124)]), fill=(10, 10, 12, 110))
# the bundle
d.rounded_rectangle(sc([(20, 62), (108, 114)]), radius=14 * S, fill=OILSKIN, outline=OL, width=3 * S)
d.rounded_rectangle(sc([(26, 66), (104, 82)]), radius=8 * S, fill=OILSKIN3)
d.rounded_rectangle(sc([(26, 96), (104, 112)]), radius=8 * S, fill=OILSKIN2)
for x0, x1 in ((34, 38), (86, 90)):                                                             # the lashing
    d.line(sc([(x0, 62), (x1, 114)]), fill=OL, width=int(4.4 * S))
    d.line(sc([(x0, 62), (x1, 114)]), fill=ROPE, width=int(2.6 * S))
d.line(sc([(20, 88), (108, 88)]), fill=OL, width=int(4.4 * S))
d.line(sc([(20, 88), (108, 88)]), fill=ROPE, width=int(2.6 * S))
d.rounded_rectangle(sc([(20, 62), (108, 114)]), radius=14 * S, outline=OL, width=3 * S)
# the dead lantern on top
d.rectangle(sc([(56, 44), (76, 66)]), fill=(60, 70, 74, 255), outline=OL, width=2 * S)
d.rectangle(sc([(60, 48), (72, 62)]), fill=(40, 46, 50, 255))
d.polygon(sc([(54, 44), (78, 44), (72, 36), (60, 36)]), fill=IRON, outline=OL, width=2 * S)
d.arc(sc([(58, 26), (74, 42)]), 180, 360, fill=OL, width=int(2 * S))
save(im, 'DeadEndCache')
print('ok')
