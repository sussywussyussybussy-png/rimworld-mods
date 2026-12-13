# Round 265 of the perfect cesspit: the lighthouse's buoys, three ways (Graphic_Random). 1x1.
#   ChannelBuoy/ChannelBuoyA.png  a red can buoy, flat-topped, a can topmark on its pole, riding in its own ring of wash.
#   ChannelBuoy/ChannelBuoyB.png  a green cone buoy, a cone topmark on its pole.
#   ChannelBuoy/ChannelBuoyC.png  a black-and-yellow danger mark with two cones on top and a bell in a cage that rings in the swell.
#   python art_channelbuoy.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'ChannelBuoy')
S = 4
OL = (18, 18, 24, 255)
RED, RED2, RED3 = (200, 58, 48, 255), (150, 38, 34, 255), (236, 110, 96, 255)
GRN, GRN2, GRN3 = (52, 140, 78, 255), (34, 100, 56, 255), (110, 196, 130, 255)
YEL, YEL2 = (236, 196, 52, 255), (186, 148, 30, 255)
BLK, BLK2 = (40, 40, 46, 255), (70, 70, 80, 255)
IRON, IRON2 = (110, 110, 118, 255), (76, 76, 84, 255)
BRASS = (210, 170, 70, 255)
WASH, WASH2 = (232, 236, 240, 150), (200, 210, 220, 90)
RUST = (150, 86, 50, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def wash(d, cx, cy, w):
    d.ellipse(sc([(cx - w - 8, cy - w * 0.32 - 4), (cx + w + 8, cy + w * 0.32 + 4)]), outline=WASH2, width=int(2 * S))
    d.ellipse(sc([(cx - w, cy - w * 0.3), (cx + w, cy + w * 0.3)]), fill=WASH, outline=(255, 255, 255, 170), width=int(1.4 * S))


def float_body(d, cx, cy, w, col, col2):
    # the round float the mark stands on, half under
    d.pieslice(sc([(cx - w, cy - w * 0.6), (cx + w, cy + w * 0.6)]), 180, 360, fill=col2, outline=OL, width=int(1.8 * S))
    d.line(sc([(cx - w + 1, cy), (cx + w - 1, cy)]), fill=OL, width=int(1.8 * S))


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    cx, cy = 64, 98
    wash(d, cx, cy, 30)
    float_body(d, cx, cy, 24, RED, RED2)
    # the can
    d.rectangle(sc([(cx - 16, 52), (cx + 16, cy - 8)]), fill=RED, outline=OL, width=int(2 * S))
    d.rectangle(sc([(cx + 6, 54), (cx + 14, cy - 10)]), fill=RED2)
    d.rectangle(sc([(cx - 13, 55), (cx - 9, cy - 12)]), fill=RED3)
    d.ellipse(sc([(cx - 16, 46), (cx + 16, 58)]), fill=RED3, outline=OL, width=int(2 * S))
    # rust weeping from the rivets
    for x in (cx - 4, cx + 4):
        d.line(sc([(x, 62), (x, 72)]), fill=RUST, width=int(1.2 * S))
    # the pole and its can topmark
    d.line(sc([(cx, 50), (cx, 26)]), fill=OL, width=int(3.6 * S))
    d.line(sc([(cx, 50), (cx, 26)]), fill=IRON, width=int(1.6 * S))
    d.rectangle(sc([(cx - 7, 12), (cx + 7, 26)]), fill=RED, outline=OL, width=int(1.8 * S))
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    cx, cy = 64, 98
    wash(d, cx, cy, 30)
    float_body(d, cx, cy, 24, GRN, GRN2)
    # the cone
    d.polygon(sc([(cx - 18, cy - 8), (cx + 18, cy - 8), (cx, 46)]), fill=GRN, outline=OL, width=int(2 * S))
    d.polygon(sc([(cx + 4, cy - 10), (cx + 15, cy - 10), (cx + 1, 52)]), fill=GRN2)
    d.polygon(sc([(cx - 12, cy - 11), (cx - 7, cy - 11), (cx - 2, 56)]), fill=GRN3)
    d.line(sc([(cx, 50), (cx, 26)]), fill=OL, width=int(3.6 * S))
    d.line(sc([(cx, 50), (cx, 26)]), fill=IRON, width=int(1.6 * S))
    d.polygon(sc([(cx - 8, 28), (cx + 8, 28), (cx, 12)]), fill=GRN, outline=OL, width=int(1.8 * S))
    # a gull sitting on the float's lip
    gx, gy = cx + 22, cy - 6
    d.ellipse(sc([(gx - 6, gy - 5), (gx + 6, gy + 2)]), fill=(240, 240, 236, 255), outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(gx + 2, gy - 9), (gx + 8, gy - 3)]), fill=(240, 240, 236, 255), outline=OL, width=int(1.2 * S))
    d.polygon(sc([(gx - 6, gy - 3), (gx + 1, gy - 4), (gx - 2, gy + 1)]), fill=(150, 156, 166, 255))
    d.line(sc([(gx + 8, gy - 6), (gx + 11, gy - 5)]), fill=YEL, width=int(1.4 * S))
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    cx, cy = 64, 100
    wash(d, cx, cy, 32)
    float_body(d, cx, cy, 26, BLK, BLK2)
    # the body in black over yellow bands
    d.polygon(sc([(cx - 16, cy - 8), (cx + 16, cy - 8), (cx + 12, 54), (cx - 12, 54)]), fill=YEL, outline=OL, width=int(2 * S))
    d.polygon(sc([(cx - 15, cy - 9), (cx + 15, cy - 9), (cx + 14, cy - 22), (cx - 14, cy - 22)]), fill=BLK)
    d.polygon(sc([(cx + 5, cy - 24), (cx + 13, cy - 24), (cx + 11, 56), (cx + 5, 56)]), fill=YEL2)
    # the cage with the bell in it
    for x in (cx - 10, cx + 10):
        d.line(sc([(x, 54), (cx + (x - cx) * 0.6, 30)]), fill=OL, width=int(3 * S))
        d.line(sc([(x, 54), (cx + (x - cx) * 0.6, 30)]), fill=IRON, width=int(1.4 * S))
    d.line(sc([(cx - 7, 30), (cx + 7, 30)]), fill=OL, width=int(3 * S))
    d.pieslice(sc([(cx - 7, 36), (cx + 7, 52)]), 180, 360, fill=BRASS, outline=OL, width=int(1.4 * S))
    d.rectangle(sc([(cx - 7, 43), (cx + 7, 46)]), fill=BRASS, outline=OL, width=int(1 * S))
    d.line(sc([(cx, 30), (cx, 37)]), fill=OL, width=int(1.4 * S))
    # two black cones, points up, on the pole
    d.line(sc([(cx, 30), (cx, 8)]), fill=OL, width=int(3.4 * S))
    d.polygon(sc([(cx - 7, 30), (cx + 7, 30), (cx, 20)]), fill=BLK, outline=OL, width=int(1.4 * S))
    d.polygon(sc([(cx - 7, 19), (cx + 7, 19), (cx, 9)]), fill=BLK, outline=OL, width=int(1.4 * S))
    return im


save(a(), 'ChannelBuoyA')
save(b(), 'ChannelBuoyB')
save(c(), 'ChannelBuoyC')
print('ok')
