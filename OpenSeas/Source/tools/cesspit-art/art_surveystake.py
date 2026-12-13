# Round 230 of the perfect cesspit: the surveyors' stakes across the unbottom. 128x128 each, 1x1.
#   SurveyStake.png     a stake painted in red and white bands driven into a crack between two slabs, wedged with three
#                       stones, a rag of red cloth tied at the top, a tin plate nailed on with the fathom marks scratched.
#   SurveyStakeLit.png  the same at night, a lantern hung on a nail.
#   python art_surveystake.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (20, 20, 24, 255)
WHITE, RED, RED2 = (236, 232, 222, 255), (196, 52, 46, 255), (150, 36, 34, 255)
STONE, STONE2 = (92, 92, 100, 255), (66, 66, 74, 255)
TIN, TIN2 = (190, 194, 200, 255), (130, 134, 142, 255)
IRON = (70, 72, 80, 255)
FLAME, FLAME2 = (255, 200, 90, 255), (255, 246, 210, 255)
SHADOW = (0, 0, 0, 80)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def lantern(d, x, y, w=11, h=15):
    d.rectangle(sc([(x - w / 2, y - h / 2), (x + w / 2, y + h / 2)]), fill=IRON, outline=OL, width=2 * S)
    d.rectangle(sc([(x - w / 2 + 2.6, y - h / 2 + 3), (x + w / 2 - 2.6, y + h / 2 - 3)]), fill=FLAME)
    d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 3)]), fill=FLAME2)
    d.line(sc([(x - w / 2 - 1, y - h / 2), (x + w / 2 + 1, y - h / 2)]), fill=OL, width=int(2.4 * S))
    d.arc(sc([(x - 4, y - h / 2 - 6), (x + 4, y - h / 2 + 2)]), 180, 360, fill=OL, width=int(1.4 * S))


def stake(lit):
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    if lit:
        glow = Image.new('RGBA', im.size, (0, 0, 0, 0))
        ImageDraw.Draw(glow).ellipse(sc([(52, 40), (108, 96)]), fill=(255, 200, 120, 170))
        im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(7 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(40, 100), (92, 114)]), fill=SHADOW)
    # the stake
    x0, x1, top, foot = 58, 70, 14, 106
    d.rectangle(sc([(x0, top), (x1, foot)]), fill=WHITE, outline=OL, width=int(2 * S))
    for y in range(top + 12, foot - 6, 24):
        d.rectangle(sc([(x0 + 1, y), (x1 - 1, y + 12)]), fill=RED)
        d.line(sc([(x1 - 3, y + 1), (x1 - 3, y + 11)]), fill=RED2, width=int(1.4 * S))
    d.polygon(sc([(x0, top), (x1, top), (x0 + 6, top - 5)]), fill=WHITE, outline=OL, width=int(1.6 * S))
    # the rag at the top, blowing out to the right
    d.polygon(sc([(x1, top + 3), (94, top - 2), (88, top + 6), (98, top + 12), (x1, top + 11)]), fill=RED, outline=OL, width=int(1.6 * S))
    d.line(sc([(x1 + 2, top + 7), (88, top + 6)]), fill=RED2, width=int(1.2 * S))
    # the tin plate with the fathom marks
    d.rectangle(sc([(x0 - 4, 44), (x1 + 4, 62)]), fill=TIN, outline=OL, width=int(1.6 * S))
    for k in range(5):
        d.line(sc([(x0 - 1 + k * 3.2, 48), (x0 - 1 + k * 3.2, 58)]), fill=TIN2, width=int(1.2 * S))
    d.line(sc([(x0 - 2, 56), (x1 + 2, 49)]), fill=TIN2, width=int(1.2 * S))
    for (x, y) in ((x0 - 2, 46), (x1 + 2, 46), (x0 - 2, 60), (x1 + 2, 60)):
        d.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=OL)
    # the three stones wedging the foot
    for (x, y, r) in ((50, 104, 9), (78, 104, 8), (64, 110, 8)):
        d.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=STONE, outline=OL, width=int(1.6 * S))
        d.arc(sc([(x - r * 0.7, y - r * 0.5), (x + r * 0.3, y + r * 0.2)]), 180, 270, fill=(130, 130, 140, 255), width=int(1.2 * S))
    if lit:
        d.line(sc([(x1, 70), (82, 70)]), fill=OL, width=int(2 * S))   # the nail
        lantern(d, 82, 82)
    return im


save(stake(False), 'SurveyStake')
save(stake(True), 'SurveyStakeLit')
print('ok')
