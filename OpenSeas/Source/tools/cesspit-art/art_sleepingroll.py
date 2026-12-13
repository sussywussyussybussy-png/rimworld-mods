# Round 278 of the perfect cesspit: the pilgrims who sleep in the heart's warm chambers, three ways (Graphic_Random). 1x1.
#   SleepingRoll/SleepingRollA.png  a blanket roll laid out, a patched pillow at its head, the blanket turned back.
#   SleepingRoll/SleepingRollB.png  a striped blanket over a straw pallet, boots stood at its foot, a tin cup by them.
#   SleepingRoll/SleepingRollC.png  a roll tied up tight with cord for the morning, a staff and a pilgrim's hat laid on it.
#   python art_sleepingroll.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'SleepingRoll')
S = 4
OL = (30, 22, 22, 255)
WOOL, WOOL2 = (150, 64, 58, 255), (112, 44, 42, 255)
STRIPE = (226, 196, 120, 255)
LINEN, LINEN2 = (226, 214, 188, 255), (184, 170, 142, 255)
PATCH = (96, 116, 150, 255)
STRAW, STRAW2 = (214, 182, 104, 255), (170, 138, 70, 255)
BLUE, BLUE2 = (70, 92, 128, 255), (50, 66, 96, 255)
LEATHER, LEATHER2 = (110, 74, 48, 255), (78, 52, 34, 255)
TIN, TIN2 = (196, 200, 206, 255), (140, 146, 156, 255)
WOOD, WOOD2 = (150, 110, 70, 255), (110, 78, 48, 255)
SHADOW = (20, 10, 10, 70)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def a():
    im, d = new()
    d.rounded_rectangle(sc([(38, 18), (94, 116)]), 6 * S, fill=SHADOW)
    d.rounded_rectangle(sc([(34, 14), (90, 112)]), 6 * S, fill=WOOL, outline=OL, width=int(2 * S))
    for y in range(26, 110, 9):
        d.line(sc([(38, y), (86, y)]), fill=WOOL2, width=int(1 * S))
    # the turned back corner, showing the lining
    d.polygon(sc([(34, 40), (90, 40), (90, 56), (52, 40)]), fill=LINEN, outline=OL, width=int(1.6 * S))
    # the pillow
    d.rounded_rectangle(sc([(40, 16), (84, 36)]), 5 * S, fill=LINEN, outline=OL, width=int(1.8 * S))
    d.rectangle(sc([(66, 20), (76, 28)]), fill=PATCH, outline=OL, width=int(1 * S))
    d.line(sc([(46, 30), (60, 26)]), fill=LINEN2, width=int(1.2 * S))
    return im


def b():
    im, d = new()
    d.rounded_rectangle(sc([(26, 16), (90, 104)]), 5 * S, fill=SHADOW)
    d.rounded_rectangle(sc([(22, 12), (86, 100)]), 5 * S, fill=STRAW, outline=OL, width=int(2 * S))
    for x in range(26, 84, 5):
        d.line(sc([(x, 14), (x + 2, 98)]), fill=STRAW2, width=int(0.8 * S))
    d.rounded_rectangle(sc([(26, 34), (82, 96)]), 4 * S, fill=BLUE, outline=OL, width=int(1.8 * S))
    for y in (46, 62, 78):
        d.rectangle(sc([(27, y), (81, y + 4)]), fill=STRIPE)
    d.rounded_rectangle(sc([(26, 34), (82, 96)]), 4 * S, outline=OL, width=int(1.8 * S))
    # boots at the foot
    for x in (34, 50):
        d.rounded_rectangle(sc([(x, 102), (x + 12, 120)]), 4 * S, fill=LEATHER, outline=OL, width=int(1.6 * S))
        d.ellipse(sc([(x + 2, 103), (x + 10, 110)]), fill=LEATHER2)
    # a tin cup
    d.ellipse(sc([(94, 100), (108, 114)]), fill=TIN, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(97, 103), (105, 111)]), fill=TIN2)
    d.arc(sc([(104, 102), (114, 112)]), 270, 90, fill=OL, width=int(1.4 * S))
    return im


def c():
    im, d = new()
    d.rounded_rectangle(sc([(22, 56), (112, 92)]), 14 * S, fill=SHADOW)
    d.rounded_rectangle(sc([(18, 50), (108, 86)]), 14 * S, fill=WOOL, outline=OL, width=int(2 * S))
    d.ellipse(sc([(92, 50), (108, 86)]), fill=WOOL2, outline=OL, width=int(1.6 * S))
    d.arc(sc([(96, 58), (104, 78)]), 0, 360, fill=WOOL, width=int(1.2 * S))
    for x in (40, 72):
        d.line(sc([(x, 48), (x - 3, 88)]), fill=STRAW2, width=int(2.4 * S))
    # the staff laid across
    d.line(sc([(12, 104), (116, 30)]), fill=OL, width=int(6 * S))
    d.line(sc([(12, 104), (116, 30)]), fill=WOOD, width=int(3.6 * S))
    # the hat
    d.ellipse(sc([(22, 18), (62, 46)]), fill=LEATHER, outline=OL, width=int(1.8 * S))
    d.ellipse(sc([(32, 24), (52, 40)]), fill=LEATHER2, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(36, 26), (42, 32)]), fill=TIN)
    return im


save(a(), 'SleepingRollA')
save(b(), 'SleepingRollB')
save(c(), 'SleepingRollC')
print('ok')
