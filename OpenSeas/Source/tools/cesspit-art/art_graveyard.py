# Round 185 of the perfect cesspit: the ship graveyard gets salvagers, camped beside the great ship. 128x128 each.
#   SalvageWinch.png  (1x1, drawn at 1.6) an A-frame of two lashed spars over a hand winch, the line running up over a
#                     block at the top and down to a hook with a ship's bell on it, halfway up.
#   FittingsPile.png  (1x1, drawn at 1.4) what the salvagers have pulled out of the wrecks, sorted on a square of
#                     canvas: brass portholes with their glass, cleats, a bucket of copper nails, a lantern.
#   python art_graveyard.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (28, 24, 20, 255)
SPAR, SPAR2, SPAR3 = (132, 100, 66, 255), (96, 70, 44, 255), (164, 130, 92, 255)
IRON, IRON2 = (80, 82, 88, 255), (120, 122, 130, 255)
ROPE = (200, 176, 126, 255)
BRASS, BRASS2, BRASS3 = (200, 152, 62, 255), (150, 108, 40, 255), (240, 204, 120, 255)
VERD = (90, 160, 130, 255)
GLASS = (150, 190, 200, 255)
CANVAS, CANVAS2 = (196, 184, 150, 255), (164, 152, 120, 255)
COPPER = (190, 110, 60, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def spar(d, a, b, w=5):
    d.line(sc([a, b]), fill=OL, width=int((w + 2.4) * S))
    d.line(sc([a, b]), fill=SPAR, width=int(w * S))
    d.line(sc([(a[0] - 1, a[1]), (b[0] - 1, b[1])]), fill=SPAR3, width=int(1.4 * S))


def bell(d, cx, top, w, h):
    body = [(cx - w * 0.3, top), (cx + w * 0.3, top), (cx + w * 0.38, top + h * 0.6), (cx + w * 0.5, top + h), (cx - w * 0.5, top + h), (cx - w * 0.38, top + h * 0.6)]
    d.polygon(sc(body), fill=BRASS, outline=OL, width=int(2.4 * S))
    d.polygon(sc([(cx + w * 0.1, top), (cx + w * 0.3, top), (cx + w * 0.38, top + h * 0.6), (cx + w * 0.5, top + h), (cx + w * 0.2, top + h)]), fill=BRASS2)
    d.line(sc([(cx - w * 0.2, top + 3), (cx - w * 0.28, top + h * 0.7)]), fill=BRASS3, width=int(1.6 * S))
    d.line(sc([(cx - w * 0.46, top + h * 0.82), (cx + w * 0.46, top + h * 0.82)]), fill=BRASS2, width=S)
    for k in range(3):                                                                          # green bloom
        d.ellipse(sc([(cx - w * 0.3 + k * w * 0.22, top + h * 0.45), (cx - w * 0.2 + k * w * 0.22, top + h * 0.58)]), fill=VERD)
    d.polygon(sc(body), outline=OL, width=int(2.4 * S))
    d.rectangle(sc([(cx - 3, top - 5), (cx + 3, top)]), fill=BRASS2, outline=OL, width=int(1.4 * S))


# ---------------------------------------------------------------- the winch
im, d = canvas()
d.ellipse(sc([(10, 104), (118, 124)]), fill=(20, 18, 16, 100))
spar(d, (22, 116), (62, 10))                                                                    # the A-frame
spar(d, (104, 116), (66, 10))
spar(d, (36, 80), (92, 80), 4)                                                                  # the cross-bar
for x, y in ((63, 14), (42, 80), (86, 80)):                                                     # lashings
    d.ellipse(sc([(x - 4, y - 4), (x + 4, y + 4)]), fill=ROPE, outline=OL, width=int(1.4 * S))
d.ellipse(sc([(57, 12), (71, 26)]), fill=IRON, outline=OL, width=2 * S)                         # the block
d.ellipse(sc([(61, 16), (67, 22)]), fill=IRON2)
# the winch drum at the foot of one leg
d.rounded_rectangle(sc([(76, 96), (106, 110)]), radius=3 * S, fill=SPAR2, outline=OL, width=2 * S)
for x in range(80, 104, 4):
    d.line(sc([(x, 97), (x + 2, 109)]), fill=ROPE, width=int(1.6 * S))
d.line(sc([(106, 103), (116, 103), (116, 92)]), fill=OL, width=int(3.4 * S))
d.line(sc([(106, 103), (116, 103), (116, 92)]), fill=IRON2, width=int(1.8 * S))
# the line: from the drum up to the block, down to the hook
d.line(sc([(90, 97), (68, 20)]), fill=OL, width=int(3 * S))
d.line(sc([(90, 97), (68, 20)]), fill=ROPE, width=int(1.6 * S))
d.line(sc([(62, 22), (62, 50)]), fill=OL, width=int(3 * S))
d.line(sc([(62, 22), (62, 50)]), fill=ROPE, width=int(1.6 * S))
d.arc(sc([(58, 48), (66, 58)]), 0, 270, fill=OL, width=int(3 * S))
bell(d, 62, 58, 30, 30)
save(im, 'SalvageWinch')

# ---------------------------------------------------------------- the fittings pile
im, d = canvas()
rnd = random.Random(4)
d.polygon(sc([(6, 58), (104, 48), (124, 104), (22, 118)]), fill=CANVAS, outline=OL, width=3 * S)  # the canvas sheet
d.polygon(sc([(30, 112), (124, 104), (118, 92), (40, 100)]), fill=CANVAS2)
d.line(sc([(16, 86), (112, 76)]), fill=CANVAS2, width=int(1.4 * S))
# portholes, stacked and leaning
for cx, cy, r in ((34, 72, 15), (60, 64, 14), (46, 92, 13)):
    d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=BRASS, outline=OL, width=int(2.6 * S))
    d.ellipse(sc([(cx - r * 0.66, cy - r * 0.66), (cx + r * 0.66, cy + r * 0.66)]), fill=GLASS, outline=OL, width=int(1.8 * S))
    d.arc(sc([(cx - r * 0.5, cy - r * 0.5), (cx + r * 0.3, cy + r * 0.3)]), 200, 260, fill=(230, 245, 250, 255), width=int(1.6 * S))
    for k in range(6):
        a = k * math.pi / 3
        x, y = cx + r * 0.84 * math.cos(a), cy + r * 0.84 * math.sin(a)
        d.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=BRASS2)
    d.ellipse(sc([(cx + r * 0.2, cy + r * 0.3), (cx + r * 0.6, cy + r * 0.6)]), fill=VERD)
# cleats in a row
for k in range(3):
    x, y = 80 + k * 12, 70 - k * 1.5
    d.polygon(sc([(x - 6, y), (x + 6, y), (x + 4, y - 4), (x + 2, y - 3), (x - 2, y - 3), (x - 4, y - 4)]), fill=BRASS, outline=OL, width=int(1.6 * S))
    d.rectangle(sc([(x - 2, y), (x + 2, y + 4)]), fill=BRASS2, outline=OL, width=S)
# the bucket of copper nails
d.polygon(sc([(84, 82), (108, 82), (104, 106), (88, 106)]), fill=IRON, outline=OL, width=2 * S)
d.ellipse(sc([(84, 78), (108, 86)]), fill=COPPER, outline=OL, width=2 * S)
for k in range(10):
    x, y = rnd.uniform(87, 105), rnd.uniform(79, 85)
    d.line(sc([(x, y), (x + rnd.uniform(-3, 3), y - rnd.uniform(2, 5))]), fill=(220, 140, 80, 255), width=S)
d.arc(sc([(84, 66), (108, 90)]), 200, 340, fill=OL, width=int(1.6 * S))                          # the handle
# the lantern
d.rectangle(sc([(66, 92), (80, 110)]), fill=(60, 66, 70, 255), outline=OL, width=2 * S)
d.rectangle(sc([(69, 95), (77, 107)]), fill=(140, 150, 130, 255))
d.polygon(sc([(64, 92), (82, 92), (77, 86), (69, 86)]), fill=IRON2, outline=OL, width=int(1.6 * S))
save(im, 'FittingsPile')
print('ok')
