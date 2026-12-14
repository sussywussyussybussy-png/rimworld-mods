# The Ironfoot's two dishes (Design/PitLeviathans.md). 128x128, in the cooking art's manner: thick dark outlines,
# flat colour with a highlight.
#   Cooking/SignatureIronfoot.png         ironfoot escargot: a round iron dish with six hollows, in each a round of the
#                                         pale foot meat in green garlic butter, bubbling, the butter running over; a
#                                         loose iron scale or two from the foot on the rim, and a little two-tined fork
#   Cooking/SignatureVentSmokedFoot.png   vent-smoked foot: a block of the foot smoked dark amber outside on a black
#                                         slate, cut to show the pale meat inside, slices fanned out in front of it, a
#                                         rind of its iron scales left on along the top, and a thread of smoke still going up
#   python art_ironfootdishes.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

T = sys.argv[1]
S = 4
OL = (26, 22, 24, 255)
IRON, IRON2, IRON3 = (70, 72, 80, 255), (48, 50, 56, 255), (130, 134, 146, 255)
FOOT, FOOT2, FOOT3 = (236, 222, 200, 255), (214, 192, 164, 255), (250, 244, 232, 255)
BUT, BUT2 = (122, 160, 70, 255), (178, 200, 96, 255)
SMK, SMK2 = (150, 86, 40, 255), (104, 56, 26, 255)
SC1, SCH = (78, 76, 82, 255), (170, 160, 140, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def scale(d, x, y, r, ang=0.0):
    pts = [(-r, -r * 0.7), (r, -r * 0.7), (r * 0.95, r * 0.25), (r * 0.4, r * 0.95), (0, r * 1.2), (-r * 0.4, r * 0.95), (-r * 0.95, r * 0.25)]
    c, s_ = math.cos(ang), math.sin(ang)
    pts = [(x + px * c - py * s_, y + px * s_ + py * c) for px, py in pts]
    d.polygon(sc(pts), fill=SC1, outline=OL)
    d.line(sc([pts[0], pts[1]]), fill=SCH, width=int(0.8 * S))


def escargot():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(7201)
    # the iron dish, a little from above
    d.ellipse(sc([(8, 30), (120, 112)]), fill=OL)
    d.ellipse(sc([(11, 33), (117, 109)]), fill=IRON)
    d.arc(sc([(11, 33), (117, 109)]), 200, 290, fill=IRON3, width=int(2 * S))
    d.ellipse(sc([(18, 40), (110, 102)]), fill=IRON2)
    # six hollows round, one in the middle is the seventh
    spots = [(64 + 30 * math.cos(math.radians(a)), 71 + 20 * math.sin(math.radians(a))) for a in range(0, 360, 60)] + [(64, 71)]
    for (x, y) in spots:
        d.ellipse(sc([(x - 11, y - 8), (x + 11, y + 8)]), fill=OL)
        d.ellipse(sc([(x - 9.5, y - 6.6), (x + 9.5, y + 6.6)]), fill=(36, 38, 42, 255))
        # the butter, green, run over a little
        d.ellipse(sc([(x - 8.6, y - 5.8), (x + 8.6, y + 5.8)]), fill=BUT)
        # a round of the pale foot meat, its cut face showing the grain
        d.ellipse(sc([(x - 6, y - 5.4), (x + 6, y + 3.4)]), fill=OL)
        d.ellipse(sc([(x - 4.8, y - 4.4), (x + 4.8, y + 2.4)]), fill=FOOT)
        d.arc(sc([(x - 3.4, y - 3.2), (x + 3.4, y + 1.2)]), 180, 360, fill=FOOT2, width=int(0.8 * S))
        d.ellipse(sc([(x - 3.6, y - 3.8), (x - 1, y - 2.4)]), fill=FOOT3)
        # bubbles, and flecks of herb
        for k in range(3):
            bx, by = x + rnd.uniform(-7, 7), y + rnd.uniform(1, 4.5)
            br = rnd.uniform(0.6, 1.2)
            d.ellipse(sc([(bx - br, by - br), (bx + br, by + br)]), fill=BUT2)
        for k in range(3):
            fx, fy = x + rnd.uniform(-6, 6), y + rnd.uniform(-4, 3)
            d.ellipse(sc([(fx - 0.6, fy - 0.6), (fx + 0.6, fy + 0.6)]), fill=(40, 90, 30, 255))
    # loose iron scales on the rim
    scale(d, 20, 50, 4.6, -0.6)
    scale(d, 108, 88, 4.0, 0.8)
    # the little fork
    d.line(sc([(96, 36), (118, 14)]), fill=OL, width=int(3.6 * S))
    d.line(sc([(96, 36), (118, 14)]), fill=(200, 200, 210, 255), width=int(1.8 * S))
    for o in (-2, 2):
        d.line(sc([(96 + o * 0.7, 36 + o * 0.7), (88 + o * 0.7, 46 + o * 0.7)]), fill=OL, width=int(2.4 * S))
        d.line(sc([(96 + o * 0.7, 36 + o * 0.7), (88 + o * 0.7, 46 + o * 0.7)]), fill=(200, 200, 210, 255), width=int(1.0 * S))
    # steam
    st = Image.new('RGBA', im.size, (0, 0, 0, 0)); sd = ImageDraw.Draw(st)
    for k, x0 in enumerate((44, 64, 84)):
        pts = [(x0 + 4 * math.sin(t * 0.6 + k), 48 - t * 3.4) for t in range(10)]
        sd.line(sc(pts), fill=(255, 255, 255, 130), width=int(3.2 * S), joint='curve')
    im.alpha_composite(st.filter(ImageFilter.GaussianBlur(1.4 * S)))
    return im


def smoked():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(7202)
    # the black slate
    d.polygon(sc([(6, 74), (104, 58), (124, 84), (24, 104)]), fill=OL)
    d.polygon(sc([(10, 75), (102, 61), (119, 84), (25, 100.5)]), fill=(52, 54, 60, 255))
    d.line(sc([(12, 76), (100, 62)]), fill=(96, 98, 106, 255), width=int(1.4 * S))
    # the block of smoked foot, a rounded loaf: its smoked outside dark amber, glossy on top
    blk = [(22, 74), (24, 56), (34, 46), (74, 40), (88, 46), (92, 62), (86, 76), (34, 84)]
    d.polygon(sc(blk), fill=OL)
    d.polygon(sc([(25, 73), (27, 57), (36, 49), (73.5, 43), (85.5, 48.5), (89, 62), (84, 73.5), (35, 81)]), fill=SMK2)
    d.polygon(sc([(28, 60), (37, 50.5), (73, 45), (84, 50), (86, 58), (40, 64)]), fill=SMK)
    d.line(sc([(38, 52), (72, 47)]), fill=(214, 150, 90, 255), width=int(1.6 * S))        # the gloss
    for k in range(5):
        x = 34 + k * 10
        d.line(sc([(x, 66 - k * 1.2), (x + 2, 78 - k * 1.4)]), fill=(80, 40, 18, 255), width=int(1.0 * S))    # the smoke's stripes from the rack
    # the cut face at the front end, pale, with the grain in rings
    d.ellipse(sc([(70, 52), (94, 78)]), fill=OL)
    d.ellipse(sc([(72, 54), (92, 76)]), fill=SMK)
    d.ellipse(sc([(74, 56), (90, 74)]), fill=FOOT)
    for k in range(3):
        d.ellipse(sc([(76 + k * 2.4, 58 + k * 2.4), (88 - k * 2.4, 72 - k * 2.4)]), outline=FOOT2, width=int(0.8 * S))
    # loose iron scales from its foot on the slate
    scale(d, 16, 84, 4.4, -0.4)
    scale(d, 104, 66, 4.0, 0.9)
    # slices fanned out in front
    for k in range(4):
        x, y = 40 + k * 12, 90 - k * 3
        d.ellipse(sc([(x - 8, y - 5), (x + 8, y + 5)]), fill=OL)
        d.ellipse(sc([(x - 6.6, y - 3.8), (x + 6.6, y + 3.8)]), fill=FOOT)
        d.arc(sc([(x - 6.6, y - 3.8), (x + 6.6, y + 3.8)]), 180, 360, fill=SMK, width=int(1.4 * S))
        d.ellipse(sc([(x - 4, y - 2.6), (x - 1, y - 1)]), fill=FOOT3)
    # a pinch of red salt and a green sprig
    for k in range(10):
        x, y = rnd.uniform(90, 108), rnd.uniform(70, 82)
        d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(200, 80, 60, 255))
    d.line(sc([(96, 64), (104, 54)]), fill=(40, 110, 40, 255), width=int(1.6 * S))
    for k in range(4):
        d.ellipse(sc([(98 + k * 1.8 - 1.6, 62 - k * 2.4 - 1), (98 + k * 1.8 + 1.6, 62 - k * 2.4 + 1)]), fill=(70, 150, 60, 255))
    # a thread of smoke
    st = Image.new('RGBA', im.size, (0, 0, 0, 0)); sd = ImageDraw.Draw(st)
    pts = [(56 + 5 * math.sin(t * 0.5), 34 - t * 3.0) for t in range(10)]
    sd.line(sc(pts), fill=(220, 220, 226, 150), width=int(3 * S), joint='curve')
    im.alpha_composite(st.filter(ImageFilter.GaussianBlur(1.3 * S)))
    return im


for name, fn in (('SignatureIronfoot', escargot), ('SignatureVentSmokedFoot', smoked)):
    im = fn()
    bb = im.getbbox()
    side = max(bb[2] - bb[0], bb[3] - bb[1]) + 6 * S
    out = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    out.alpha_composite(im.crop(bb), ((side - (bb[2] - bb[0])) // 2, (side - (bb[3] - bb[1])) // 2))
    out.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))
print('ok')
