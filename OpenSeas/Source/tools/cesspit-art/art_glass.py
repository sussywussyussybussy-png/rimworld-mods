# Round 169 of the perfect cesspit: the glass forest gets a glass-cutters' clearing. 128x128 each.
#   SpireStump.png  (1x1, drawn at 1.4) a glass spire sawn off a foot above the floor: pale faceted glass, the fresh
#                   cut face shining, a bow saw left in a second cut, chips of glass scattered round.
#   PaneRack.png    (2x1, drawn at 2.6: the rack fills the middle band of the square) an A-frame rack of rough wood with
#                   the cut panes of pit glass leaning against it on both sides, some wrapped in sacking, a coil of rope.
#   python art_glass.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (30, 36, 42, 255)
GL, GL2, GL3, SHINE = (196, 226, 230, 255), (150, 192, 204, 255), (118, 160, 178, 255), (246, 252, 252, 255)
WOOD, WOOD2 = (132, 96, 60, 255), (96, 68, 42, 255)
STEEL, SACK = (160, 170, 178, 255), (176, 150, 104, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


# ---------------------------------------------------------------- the stump
im, d = canvas()
d.ellipse(sc([(14, 94), (114, 122)]), fill=(24, 28, 34, 90))
# a hexagonal prism of glass, sawn flat across: the top a hexagon seen from a little above, three faces below it
top = [(38, 40), (74, 34), (96, 46), (90, 62), (54, 68), (32, 56)]
h = 40
faces = [((32, 56), (54, 68), GL), ((54, 68), (90, 62), GL2), ((90, 62), (96, 46), GL3)]
for (a_, b_, col) in faces:
    d.polygon(sc([a_, b_, (b_[0], b_[1] + h), (a_[0], a_[1] + h)]), fill=col, outline=OL, width=3 * S)
d.line(sc([(40, 66), (44, 100)]), fill=SHINE, width=int(1.6 * S))                          # glints down the lit face
d.line(sc([(62, 74), (63, 104)]), fill=(190, 222, 228, 255), width=int(1.2 * S))
for (x, y) in ((70, 80), (80, 92), (60, 90)):                                              # flaws in the glass
    d.line(sc([(x, y), (x + 6, y - 3)]), fill=(120, 164, 180, 255), width=S)
d.polygon(sc(top), fill=SHINE, outline=OL, width=3 * S)                                    # the fresh cut, shining
for k in range(3):                                                                         # saw marks across it
    d.line(sc([(42 + k * 8, 58 - k), (70 + k * 8, 42 - k)]), fill=(206, 232, 238, 255), width=int(1.4 * S))
# the bow saw put down beside it
d.line(sc([(70, 112), (122, 100)]), fill=STEEL, width=int(2 * S))
d.arc(sc([(66, 84), (126, 126)]), 195, 345, fill=OL, width=int(4.6 * S))
d.arc(sc([(66, 84), (126, 126)]), 195, 345, fill=WOOD, width=int(2.8 * S))
# chips of glass on the floor
for (x, y, w) in ((12, 100, 5), (18, 112, 4), (40, 116, 5), (104, 84, 4), (8, 88, 3)):
    d.polygon(sc([(x, y), (x + w, y - 2), (x + w + 1, y + 2), (x + 1, y + 3)]), fill=SHINE, outline=GL3, width=S)
save(im, 'SpireStump')

# ---------------------------------------------------------------- the pane rack
im, d = canvas()
TOP, BOT = 36, 92
d.ellipse(sc([(6, BOT - 6), (122, BOT + 10)]), fill=(24, 28, 34, 90))
# the A-frame: two legs each end and a ridge pole
for x in (16, 110):
    d.line(sc([(x - 10, BOT), (x, TOP), (x + 10, BOT)]), fill=OL, width=int(6 * S), joint='curve')
    d.line(sc([(x - 10, BOT), (x, TOP), (x + 10, BOT)]), fill=WOOD, width=int(3.6 * S), joint='curve')
d.line(sc([(12, TOP + 2), (114, TOP + 2)]), fill=OL, width=int(6 * S))
d.line(sc([(12, TOP + 2), (114, TOP + 2)]), fill=WOOD2, width=int(3.6 * S))
d.line(sc([(8, BOT - 6), (120, BOT - 6)]), fill=OL, width=int(5 * S))                       # the bottom rail the panes stand on
d.line(sc([(8, BOT - 6), (120, BOT - 6)]), fill=WOOD, width=int(3 * S))
# the panes leaning on it, rough-edged, each a little different
x = 22
k = 0
while x < 102:
    w = 11 + (k * 7) % 6
    col = (GL, GL2, (176, 214, 220, 255))[k % 3]
    pts = [(x, BOT - 7), (x + w, BOT - 7), (x + w + 3, TOP + 8 + (k * 5) % 7), (x + 2, TOP + 5 + (k * 3) % 6)]
    if k in (2, 5):                                                                     # wrapped in sacking
        d.polygon(sc(pts), fill=SACK, outline=OL, width=2 * S)
        d.line(sc([(x + 1, BOT - 26), (x + w + 2, BOT - 26)]), fill=(120, 100, 70, 255), width=int(1.6 * S))
        d.line(sc([(x + 2, TOP + 22), (x + w + 3, TOP + 22)]), fill=(120, 100, 70, 255), width=int(1.6 * S))
    else:
        d.polygon(sc(pts), fill=col, outline=OL, width=2 * S)
        d.line(sc([(x + 3, BOT - 12), (x + 6, TOP + 14)]), fill=SHINE, width=int(1.4 * S))   # a glint
    x += w - 2
    k += 1
# a coil of rope at the foot, a mallet
d.ellipse(sc([(96, BOT - 8), (118, BOT + 2)]), fill=(186, 160, 110, 255), outline=OL, width=2 * S)
d.ellipse(sc([(101, BOT - 5), (113, BOT - 1)]), outline=(130, 106, 70, 255), width=S)
d.line(sc([(6, BOT + 2), (24, BOT - 2)]), fill=WOOD2, width=int(2 * S))
d.rectangle(sc([(2, BOT - 2), (10, BOT + 6)]), fill=WOOD, outline=OL, width=S)
save(im, 'PaneRack')
print('ok')
