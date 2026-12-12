# Round 222 of the perfect cesspit: bathing in the sulphur springs. 128x128 each, 1x1.
#   BathingSteps.png  three plank steps going down into a spring pool, the lowest under the water, a rope rail on posts
#                     either side, steam coming off.
#   RobeBench.png     a plank bench by the pool with folded robes on it, a striped towel over the end, wooden clogs
#                     under it and a bucket with a dipper.
#   RobeBenchLit.png  the same at night, a lantern on the bench end.
#   python art_springbath.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (32, 28, 26, 255)
WOOD, WOOD2, WOOD3 = (176, 132, 84, 255), (138, 100, 62, 255), (100, 72, 46, 255)
WET = (96, 110, 80, 200)
ROPE, ROPE2 = (214, 192, 140, 255), (164, 140, 96, 255)
ROBE, ROBE2 = (236, 232, 220, 255), (196, 190, 178, 255)
TOWEL, TOWEL2 = (70, 130, 170, 255), (232, 228, 214, 255)
CLOG, CLOG2 = (150, 106, 64, 255), (60, 44, 36, 255)
IRON = (70, 72, 80, 255)
FLAME, FLAME2 = (255, 200, 90, 255), (255, 246, 210, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def steam(im, puffs, a=110):
    st = Image.new('RGBA', im.size, (0, 0, 0, 0))
    sd = ImageDraw.Draw(st)
    for (x, y, r) in puffs:
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(240, 240, 232, a))
    im.alpha_composite(st.filter(ImageFilter.GaussianBlur(2.6 * S)))


def steps():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    # the stringers, running down from the bank (top) into the water (bottom)
    for x in (34, 94):
        d.rectangle(sc([(x - 4, 18), (x + 4, 112)]), fill=WOOD3, outline=OL, width=int(1.8 * S))
    # three treads, each a little lower and darker; the last under the water
    for i, (y, c, c2) in enumerate(((30, WOOD, WOOD2), (58, WOOD2, WOOD3), (86, WOOD3, (80, 58, 38, 255)))):
        d.rectangle(sc([(26, y - 9), (102, y + 9)]), fill=c, outline=OL, width=int(2 * S))
        d.line(sc([(28, y + 3), (100, y + 3)]), fill=c2, width=int(1.4 * S))
        for x in (32, 96):
            d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=OL)
    # the bottom tread is under the water: fade it, and ripples where the surface crosses
    im2 = Image.new('RGBA', im.size, (0, 0, 0, 0))
    im2.paste(im.crop((0, 74 * S, 128 * S, 116 * S)), (0, 74 * S))
    r, g, b, a = im2.split()
    a = a.point(lambda v: int(v * 0.45))
    im2 = Image.merge('RGBA', (r, g, b, a))
    base = im.copy()
    ImageDraw.Draw(base).rectangle(sc([(0, 74), (128, 116)]), fill=(0, 0, 0, 0))
    im = base
    im.alpha_composite(im2)
    d = ImageDraw.Draw(im)
    for (x0, x1, y) in ((24, 50, 75), (58, 92, 76), (36, 70, 94), (78, 104, 98)):
        d.arc(sc([(x0, y - 3), (x1, y + 3)]), 200, 340, fill=(236, 240, 220, 200), width=int(1.4 * S))
    # posts and rope rails either side
    for x in (16, 112):
        for y in (16, 66):
            d.ellipse(sc([(x - 5, y - 5), (x + 5, y + 5)]), fill=WOOD2, outline=OL, width=int(1.8 * S))
            d.ellipse(sc([(x - 2, y - 3), (x + 1, y)]), fill=WOOD)
        d.line(sc([(x, 20), (x + (1 if x < 64 else -1), 42), (x, 62)]), fill=OL, width=int(3.4 * S))
        d.line(sc([(x, 20), (x + (1 if x < 64 else -1), 42), (x, 62)]), fill=ROPE, width=int(1.8 * S))
        d.line(sc([(x, 70), (x, 96)]), fill=OL, width=int(3.4 * S))
        d.line(sc([(x, 70), (x, 96)]), fill=ROPE2, width=int(1.8 * S))
    steam(im, ((48, 92, 6), (78, 86, 7), (62, 104, 5)), 80)
    return im


def lantern(d, x, y, w=11, h=15):
    d.rectangle(sc([(x - w / 2, y - h / 2), (x + w / 2, y + h / 2)]), fill=IRON, outline=OL, width=2 * S)
    d.rectangle(sc([(x - w / 2 + 2.6, y - h / 2 + 3), (x + w / 2 - 2.6, y + h / 2 - 3)]), fill=FLAME)
    d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 3)]), fill=FLAME2)
    d.line(sc([(x - w / 2 - 1, y - h / 2), (x + w / 2 + 1, y - h / 2)]), fill=OL, width=int(2.4 * S))
    d.arc(sc([(x - 4, y - h / 2 - 6), (x + 4, y - h / 2 + 2)]), 180, 360, fill=OL, width=int(1.4 * S))


def bench(lit):
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    if lit:
        glow = Image.new('RGBA', im.size, (0, 0, 0, 0))
        ImageDraw.Draw(glow).ellipse(sc([(70, 30), (118, 78)]), fill=(255, 200, 120, 170))
        im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(6 * S)))
    d = ImageDraw.Draw(im)
    # clogs under the bench, showing in front of it
    for (x, y) in ((40, 98), (52, 100)):
        d.rounded_rectangle(sc([(x - 5, y - 9), (x + 5, y + 9)]), 4 * S, fill=CLOG, outline=OL, width=int(1.6 * S))
        d.rectangle(sc([(x - 4, y - 7), (x + 4, y - 2)]), fill=CLOG2)
    # the bench: a thick plank on two legs
    for x in (22, 106):
        d.rectangle(sc([(x - 5, 56), (x + 5, 86)]), fill=WOOD3, outline=OL, width=int(1.8 * S))
    d.rectangle(sc([(10, 42), (118, 70)]), fill=WOOD, outline=OL, width=int(2.2 * S))
    d.line(sc([(12, 56), (116, 56)]), fill=WOOD2, width=int(1.4 * S))
    # folded robes
    for (x, y) in ((30, 52), (54, 50)):
        d.rounded_rectangle(sc([(x - 11, y - 8), (x + 11, y + 10)]), 3 * S, fill=ROBE, outline=OL, width=int(1.6 * S))
        d.line(sc([(x - 9, y + 2), (x + 9, y + 2)]), fill=ROBE2, width=int(1.4 * S))
        d.line(sc([(x - 3, y - 7), (x + 3, y + 1)]), fill=ROBE2, width=int(1.2 * S))
    # the towel over the end, hanging down the front
    d.polygon(sc([(80, 40), (98, 40), (100, 82), (82, 84)]), fill=TOWEL, outline=OL, width=int(1.6 * S))
    for y in (50, 62, 74):
        d.line(sc([(81, y), (99, y)]), fill=TOWEL2, width=int(2.2 * S))
    # the bucket with its dipper
    d.ellipse(sc([(64, 86), (88, 112)]), fill=WOOD2, outline=OL, width=int(2 * S))
    d.ellipse(sc([(68, 89), (84, 105)]), fill=(120, 150, 120, 255), outline=OL, width=int(1.2 * S))
    d.arc(sc([(62, 84), (90, 114)]), 200, 340, fill=IRON, width=int(1.6 * S))
    d.line(sc([(76, 98), (94, 116)]), fill=OL, width=int(3.4 * S))
    d.line(sc([(76, 98), (94, 116)]), fill=WOOD, width=int(1.8 * S))
    if lit:
        lantern(d, 108, 48)
    return im


save(steps(), 'BathingSteps')
save(bench(False), 'RobeBench')
save(bench(True), 'RobeBenchLit')
print('ok')
