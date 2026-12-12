# Round 167 of the perfect cesspit: the ice grotto gets the last camp of an expedition that wintered in it. 128x128.
#   FrozenTent.png     (2x2, drawn at 2.6) a pyramid tent of green canvas, seen from the front: the door sleeve tied
#                      shut, frost white along its seams, snow and ice banked round its skirt, the guys out to their
#                      pegs, icicles from the peak where the poles cross.
#   FrozenTentLit.png  its night twin (round 168), below.
#   ManhaulSledge.png  (2x1, drawn at 2.6: the sledge fills the middle band of the square) a man-hauling sledge from
#                      above: two long ash runners curled up at the front, the slatted bed, the load lashed on it
#                      (canvas sacks, a tin box, a pair of skis), the harness traces lying slack in front of it.
#   python art_ice.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (30, 34, 40, 255)
CANVAS, CANVAS2, FROST = (112, 128, 96, 255), (88, 102, 76, 255), (236, 244, 250, 255)
ICE, ICE2 = (196, 222, 240, 255), (150, 190, 220, 255)
ASH, ASH2 = (196, 160, 110, 255), (150, 116, 74, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


# ---------------------------------------------------------------- the tent
im, d = canvas()
d.ellipse(sc([(6, 94), (122, 124)]), fill=(24, 28, 34, 90))                            # shadow
for (x0, y0, x1, y1) in ((10, 100, 26, 86), (118, 100, 102, 86)):                      # guys out to their pegs
    d.line(sc([(x1, y1), (64, 18)]), fill=(70, 70, 66, 255), width=S)
    d.rectangle(sc([(x0 - 2, y0 - 4), (x0 + 2, y0 + 2)]), fill=ASH2, outline=OL, width=S)
d.polygon(sc([(64, 14), (20, 102), (64, 110)]), fill=CANVAS2, outline=OL, width=3 * S)  # the shaded side
d.polygon(sc([(64, 14), (108, 102), (64, 110)]), fill=CANVAS, outline=OL, width=3 * S)  # the lit side
for t in (0.35, 0.6, 0.82):                                                            # frost along the seams
    d.line(sc([(64, 14), (64 - 44 * t, 14 + 88 * t)]), fill=FROST, width=int(1.2 * S))
    d.line(sc([(64, 14), (64 + 44 * t, 14 + 88 * t)]), fill=FROST, width=int(1.2 * S))
d.line(sc([(64, 16), (64, 108)]), fill=FROST, width=int(1.6 * S))
# the door sleeve, tied shut
d.polygon(sc([(64, 52), (52, 100), (76, 100)]), fill=(76, 90, 66, 255), outline=OL, width=2 * S)
d.line(sc([(58, 76), (70, 76)]), fill=(180, 160, 120, 255), width=int(2 * S))
d.line(sc([(64, 76), (60, 84)]), fill=(180, 160, 120, 255), width=int(1.4 * S))
d.line(sc([(64, 76), (68, 84)]), fill=(180, 160, 120, 255), width=int(1.4 * S))
# the crossed pole tops at the peak, icicles hanging off them
d.line(sc([(56, 6), (70, 22)]), fill=ASH2, width=int(2.5 * S))
d.line(sc([(72, 6), (58, 22)]), fill=ASH2, width=int(2.5 * S))
for (x, l) in ((58, 9), (62, 6), (67, 10), (70, 5)):
    d.polygon(sc([(x - 1.5, 20), (x + 1.5, 20), (x, 20 + l)]), fill=ICE, outline=ICE2)
# snow and ice banked round the skirt
d.polygon(sc([(14, 104), (30, 96), (48, 104), (64, 100), (82, 106), (100, 96), (116, 104), (112, 114), (16, 114)]), fill=FROST, outline=OL, width=2 * S)
d.line(sc([(22, 110), (106, 110)]), fill=ICE2, width=S)
save(im, 'FrozenTent')

# Round 168: its night twin, FrozenTentLit.png: dusked, and a lamp lit inside, the canvas glowing warm from within and
# on it the shadow of somebody sitting up, head bowed, as if writing.
lit = im.copy(); px = lit.load()
inside = Image.new('L', im.size, 0)
ImageDraw.Draw(inside).polygon(sc([(64, 16), (22, 101), (106, 101)]), fill=255)
ins = inside.load()
for y in range(lit.height):
    for x in range(lit.width):
        r, g, b, a = px[x, y]
        if not a: continue
        if ins[x, y] and (r, g, b) != OL[:3] and g < 200:
            px[x, y] = (min(255, int(r * 0.6 + 100)), min(255, int(g * 0.6 + 70)), min(255, int(b * 0.4 + 16)), a)
        else:
            px[x, y] = (int(r * 0.5), int(g * 0.52), int(b * 0.66), a)
from PIL import ImageFilter
lamp = Image.new('RGBA', lit.size, (0, 0, 0, 0))                                       # brighter round the lamp
ImageDraw.Draw(lamp).ellipse(sc([(36, 62), (84, 104)]), fill=(255, 236, 170, 120))
lamp = lamp.filter(ImageFilter.GaussianBlur(9 * S))
lit.paste(Image.alpha_composite(lit, lamp), (0, 0), inside)
fig = Image.new('RGBA', lit.size, (0, 0, 0, 0))
f = ImageDraw.Draw(fig)
f.ellipse(sc([(71, 55), (80, 64)]), fill=(70, 46, 26, 190))                           # the head, bowed
f.polygon(sc([(70, 64), (81, 64), (88, 74), (91, 97), (61, 97), (64, 76)]), fill=(70, 46, 26, 190))   # the back, hunched
f.line(sc([(66, 74), (58, 82), (52, 84)]), fill=(70, 46, 26, 190), width=int(3 * S), joint='curve')    # an arm, writing
fig = fig.filter(ImageFilter.GaussianBlur(1.6 * S))
lit.paste(Image.alpha_composite(lit, fig), (0, 0), inside)
glow = Image.new('RGBA', lit.size, (0, 0, 0, 0))
ImageDraw.Draw(glow).ellipse(sc([(14, 60), (114, 128)]), fill=(255, 190, 110, 60))
glow = glow.filter(ImageFilter.GaussianBlur(8 * S))
save(Image.alpha_composite(glow, lit), 'FrozenTentLit')

# ---------------------------------------------------------------- the sledge
im, d = canvas()
TOP, BOT = 44, 84
d.rectangle(sc([(14, TOP + 6), (112, BOT + 6)]), fill=(24, 28, 34, 80))                 # shadow
for y in (TOP + 4, BOT - 4):                                                          # the two runners, curled up in front
    d.line(sc([(12, y), (100, y)]), fill=OL, width=int(6 * S))
    d.line(sc([(12, y), (100, y)]), fill=ASH, width=int(3.6 * S))
    d.arc(sc([(94, y - 6), (110, y + 6)]), 270, 90, fill=OL, width=int(6 * S))
    d.arc(sc([(94, y - 6), (110, y + 6)]), 270, 90, fill=ASH, width=int(3.6 * S))
for x in range(18, 98, 9):                                                            # the slats of the bed
    d.rectangle(sc([(x, TOP + 4), (x + 5, BOT - 4)]), fill=ASH2, outline=OL, width=S)
# the load lashed on: two canvas sacks, a tin box, the skis along the top
d.rounded_rectangle(sc([(20, TOP + 9), (46, BOT - 9)]), 6 * S, fill=(176, 164, 132, 255), outline=OL, width=2 * S)
d.rounded_rectangle(sc([(48, TOP + 10), (70, BOT - 10)]), 6 * S, fill=(160, 148, 118, 255), outline=OL, width=2 * S)
d.rectangle(sc([(73, TOP + 11), (90, BOT - 11)]), fill=(150, 152, 150, 255), outline=OL, width=2 * S)
d.line(sc([(76, TOP + 14), (87, TOP + 14)]), fill=(200, 60, 50, 255), width=int(1.5 * S))   # the box's painted label
for y in (TOP + 7, TOP + 10):
    d.line(sc([(16, y), (96, y)]), fill=OL, width=int(3.4 * S))
    d.line(sc([(16, y), (96, y)]), fill=(120, 84, 50, 255), width=int(2 * S))
for x in (34, 60, 82):                                                                 # the lashings
    d.line(sc([(x, TOP + 3), (x + 2, BOT - 3)]), fill=(190, 176, 140, 255), width=int(1.4 * S))
# frost on the load, the traces slack in front
for (x, y) in ((24, TOP + 14), (54, BOT - 14), (80, TOP + 18), (40, BOT - 12)):
    d.ellipse(sc([(x - 3, y - 2), (x + 3, y + 2)]), fill=FROST)
d.line(sc([(104, TOP + 4), (114, TOP + 8), (122, TOP + 2), (126, TOP + 10)]), fill=(150, 130, 96, 255), width=int(1.6 * S), joint='curve')
d.line(sc([(104, BOT - 4), (116, BOT - 2), (122, BOT + 6)]), fill=(150, 130, 96, 255), width=int(1.6 * S), joint='curve')
save(im, 'ManhaulSledge')
print('ok')
