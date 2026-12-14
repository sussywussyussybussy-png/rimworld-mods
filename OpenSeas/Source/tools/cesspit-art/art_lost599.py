# Round 599 of the perfect cesspit: the lost property office's unclaimed bicycles, the porter's trolley of suitcases,
# the basket of odd gloves and the ventriloquist's dummy (PitPlaces2.cs, LostLayout).
#   LostBicycles    two bicycles seen from above leaning one on the other: black roadster with a basket, a red child's
#                   bike with a bell, brown labels on strings from the handlebars
#   LuggageTrolley  a porter's flat trolley from above, iron wheels and a long handle, stacked with cases: cardboard tied
#                   with string, pigskin with hotel labels, a round hatbox, a trunk
#   OddGloves       a round wicker basket heaped with gloves of every colour, none matching
#   LostDummy       a ventriloquist's dummy sitting propped, check suit, bow tie, painted eyes, jaw open, a ticket round
#                   its neck
#   128x128 each, drawn at 4x and brought down.
#   python art_lost599.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_dark574.py')).read()
exec(src[src.index("import sys"):src.index("def chalkline(")])
from PIL import ImageChops

IRON, IRONL = (52, 54, 60, 255), (120, 124, 132, 255)
LAB = (214, 186, 130, 255)


def shadow(im, pts, blur=4, a=110):
    sh = new(); ImageDraw.Draw(sh).polygon(sc(pts), fill=(10, 10, 14, a))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(blur * S)))


def wheel(d, cx, cy, rx, ry, rim=(30, 30, 34, 255)):
    d.ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), outline=OL, width=lw(3.2))
    d.ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), outline=rim, width=lw(2.0))
    for k in range(8):
        a = k * math.pi / 8
        d.line(sc([(cx - math.cos(a) * rx * 0.9, cy - math.sin(a) * ry * 0.9), (cx + math.cos(a) * rx * 0.9, cy + math.sin(a) * ry * 0.9)]), fill=IRONL, width=lw(0.5))
    d.ellipse(sc([(cx - 1.6, cy - 1.6), (cx + 1.6, cy + 1.6)]), fill=IRONL, outline=OL)


def bike(d, x0, y, L, frame, small=False, basket=False):
    """A bicycle side-on (leant against the wall it shows its side): two wheels, the diamond frame, saddle, bars."""
    r = 11 if small else 15
    wa, wb = (x0 + r, y), (x0 + L - r, y)
    wheel(d, wa[0], wa[1], r, r)
    wheel(d, wb[0], wb[1], r, r)
    top = y - r * 1.1
    sx, hx = x0 + L * 0.42, x0 + L * 0.72
    crank = (x0 + L * 0.48, y)
    for a, b in ((wa, (sx, top)), ((sx, top), (hx, top)), ((hx, top), wb), (wa, crank), (crank, (sx, top)), (crank, (hx, top))):
        d.line(sc([a, b]), fill=OL, width=lw(3.4)); d.line(sc([a, b]), fill=frame, width=lw(2.0))
    d.ellipse(sc([(crank[0] - 3, crank[1] - 3), (crank[0] + 3, crank[1] + 3)]), fill=IRONL, outline=OL)
    d.polygon(sc([(sx - 6, top - 5), (sx + 5, top - 6), (sx + 4, top - 2), (sx - 5, top - 2)]), fill=(70, 40, 28, 255), outline=OL)   # saddle
    d.line(sc([(sx, top - 2), (sx, top)]), fill=OL, width=lw(1.6))
    d.line(sc([(hx, top), (hx + 3, top - 8)]), fill=OL, width=lw(2.2))
    d.line(sc([(hx - 4, top - 9), (hx + 9, top - 7)]), fill=OL, width=lw(2.6)); d.line(sc([(hx - 4, top - 9), (hx + 9, top - 7)]), fill=IRONL, width=lw(1.2))
    if basket:
        d.rectangle(sc([(hx + 4, top - 6), (hx + 18, top + 6)]), fill=(170, 130, 74, 255), outline=OL, width=lw(1.2))
        for k in range(4): d.line(sc([(hx + 4, top - 3 + k * 3), (hx + 18, top - 3 + k * 3)]), fill=(120, 86, 44, 255), width=lw(0.6))
        d.ellipse(sc([(hx + 7, top - 9), (hx + 15, top - 4)]), fill=(110, 90, 60, 255), outline=OL)   # the nest
    else:
        d.ellipse(sc([(hx - 3, top - 12), (hx + 2, top - 7)]), fill=(220, 210, 120, 255), outline=OL)  # the bell
    # the label on its string
    d.line(sc([(hx + 8, top - 7), (hx + 10, top + 4)]), fill=(200, 196, 180, 255), width=lw(0.6))
    d.polygon(sc([(hx + 7, top + 4), (hx + 14, top + 4), (hx + 14, top + 12), (hx + 7, top + 12)]), fill=LAB, outline=OL)
    d.line(sc([(hx + 8, top + 7), (hx + 13, top + 7)]), fill=(90, 70, 50, 255), width=lw(0.5))


def bicycles():
    im = new()
    shadow(im, [(8, 64), (122, 64), (122, 112), (8, 112)])
    d = ImageDraw.Draw(im)
    bike(d, 10, 98, 84, (40, 42, 48, 255), basket=True)
    bike(d, 48, 104, 64, (190, 50, 44, 255), small=True)
    save(im, 'LostBicycles')


def case(d, box, col, dark, band=None, labels=0, rnd=None):
    d.rounded_rectangle(sc([box[:2], box[2:]]), radius=2 * S, fill=col, outline=OL, width=lw(1.3))
    x0, y0, x1, y1 = box
    d.line(sc([(x0 + 2, y0 + 2), (x1 - 2, y0 + 2)]), fill=dark, width=lw(0.8))
    if band:
        for t in (0.3, 0.7):
            x = x0 + (x1 - x0) * t
            d.line(sc([(x, y0), (x, y1)]), fill=band, width=lw(1.4))
    for k in range(labels):
        lx, ly = rnd.uniform(x0 + 3, x1 - 12), rnd.uniform(y0 + 3, y1 - 9)
        d.ellipse(sc([(lx, ly), (lx + 9, ly + 6)]), fill=rnd.choice([(230, 210, 90, 255), (90, 140, 200, 255), (200, 80, 70, 255)]), outline=OL)
    cx = (x0 + x1) / 2.0
    d.rectangle(sc([(cx - 3, y0 - 2), (cx + 3, y0)]), fill=dark, outline=OL)    # the handle


def trolley():
    rnd = random.Random(5992)
    im = new()
    shadow(im, [(10, 30), (118, 30), (118, 110), (10, 110)])
    d = ImageDraw.Draw(im)
    # the bed and the handle
    d.rectangle(sc([(14, 40), (100, 104)]), fill=(140, 100, 60, 255), outline=OL, width=lw(1.6))
    for k in range(6): d.line(sc([(16, 44 + k * 11), (98, 44 + k * 11)]), fill=(100, 70, 40, 255), width=lw(0.8))
    d.line(sc([(100, 50), (122, 46)]), fill=OL, width=lw(3)); d.line(sc([(100, 94), (122, 98)]), fill=OL, width=lw(3))
    d.line(sc([(100, 50), (122, 46)]), fill=IRON, width=lw(1.6)); d.line(sc([(100, 94), (122, 98)]), fill=IRON, width=lw(1.6))
    d.line(sc([(122, 44), (122, 100)]), fill=OL, width=lw(3.4)); d.line(sc([(122, 44), (122, 100)]), fill=IRONL, width=lw(1.8))
    for x, y in ((14, 40), (100, 40), (14, 104), (100, 104)):
        d.ellipse(sc([(x - 4, y - 4), (x + 4, y + 4)]), fill=IRON, outline=OL)
    # the cases: a trunk, a cardboard one tied with string, a pigskin with labels, and a hatbox on top
    case(d, (18, 72, 62, 100), (60, 80, 110, 255), (30, 44, 66, 255), band=(150, 110, 60, 255))
    case(d, (64, 66, 96, 100), (176, 150, 110, 255), (120, 96, 66, 255))
    d.line(sc([(64, 83), (96, 83)]), fill=(220, 210, 180, 255), width=lw(1.0)); d.line(sc([(80, 66), (80, 100)]), fill=(220, 210, 180, 255), width=lw(1.0))
    case(d, (24, 44, 70, 70), (190, 130, 80, 255), (130, 84, 46, 255), labels=3, rnd=rnd)
    d.ellipse(sc([(70, 40), (96, 64)]), fill=(200, 70, 90, 255), outline=OL, width=lw(1.3))
    d.ellipse(sc([(74, 44), (92, 60)]), outline=(240, 220, 200, 255), width=lw(1.0))
    d.ellipse(sc([(80, 50), (86, 54)]), fill=(240, 220, 200, 255))
    # a case set down on the floor beside it
    case(d, (8, 108, 40, 124), (110, 70, 50, 255), (70, 44, 30, 255), labels=1, rnd=rnd)
    save(im, 'LuggageTrolley')


def glove(d, cx, cy, ang, col, rnd, mitten=False):
    ca, sa = math.cos(ang), math.sin(ang)
    def P(u, v): return (cx + ca * u - sa * v, cy + sa * u + ca * v)
    palm = [P(-8, -6), P(4, -7), P(6, 7), P(-8, 6)]
    d.polygon(sc(palm), fill=col, outline=OL)
    dark = tuple(int(c * 0.7) for c in col[:3]) + (255,)
    d.polygon(sc([P(-14, -5), P(-8, -6), P(-8, 6), P(-14, 5)]), fill=dark, outline=OL)    # the cuff
    if mitten:
        d.ellipse(sc([(P(9, 0)[0] - 7, P(9, 0)[1] - 7), (P(9, 0)[0] + 7, P(9, 0)[1] + 7)]), fill=col, outline=OL)
    else:
        for k, v in enumerate((-5, -2, 1, 4)):
            L = (8, 10, 9, 7)[k]
            d.line(sc([P(4, v), P(4 + L, v * 1.2)]), fill=OL, width=lw(3.6)); d.line(sc([P(4, v), P(4 + L, v * 1.2)]), fill=col, width=lw(2.2))
    d.line(sc([P(-2, 6), P(4, 12)]), fill=OL, width=lw(3.6)); d.line(sc([P(-2, 6), P(4, 12)]), fill=col, width=lw(2.2))   # the thumb


def gloves():
    rnd = random.Random(5993)
    im = new()
    shadow(im, [(16, 26), (112, 26), (114, 116), (14, 116)])
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(14, 18), (114, 114)]), fill=(150, 110, 60, 255), outline=OL, width=lw(1.8))
    for k in range(9):
        r = 48 - k * 1.2
        d.ellipse(sc([(64 - r, 66 - r), (64 + r, 66 + r)]), outline=(120, 84, 40, 255) if k % 2 else (176, 134, 80, 255), width=lw(0.9))
    d.ellipse(sc([(22, 26), (106, 106)]), fill=(70, 50, 30, 255))
    cols = [(110, 70, 44, 255), (30, 30, 34, 255), (200, 60, 60, 255), (60, 110, 180, 255), (240, 236, 224, 255), (90, 140, 70, 255),
            (220, 180, 80, 255), (150, 80, 150, 255), (180, 140, 110, 255), (40, 60, 100, 255)]
    rnd.shuffle(cols)
    for k in range(13):
        a = rnd.uniform(0, 2 * math.pi); r = rnd.uniform(0, 26)
        glove(d, 64 + math.cos(a) * r, 66 + math.sin(a) * r, rnd.uniform(0, 2 * math.pi), cols[k % len(cols)], rnd, mitten=(k % 5 == 2))
    # one hanging over the rim
    glove(d, 104, 92, 0.9, (230, 230, 236, 255), rnd)
    save(im, 'OddGloves')


def dummy():
    im = new()
    shadow(im, [(30, 50), (98, 50), (102, 118), (26, 118)])
    d = ImageDraw.Draw(im)
    # legs out in front, little shoes
    for x in (50, 72):
        d.rectangle(sc([(x - 6, 92), (x + 6, 114)]), fill=(150, 120, 80, 255), outline=OL, width=lw(1.2))
        d.ellipse(sc([(x - 8, 110), (x + 8, 122)]), fill=(30, 26, 24, 255), outline=OL)
    # the check suit
    d.rounded_rectangle(sc([(36, 58), (90, 98)]), radius=6 * S, fill=(176, 140, 90, 255), outline=OL, width=lw(1.4))
    for k in range(7):
        d.line(sc([(38 + k * 8, 60), (38 + k * 8, 96)]), fill=(120, 80, 50, 255), width=lw(0.6))
    for k in range(5):
        d.line(sc([(38, 64 + k * 8), (88, 64 + k * 8)]), fill=(120, 80, 50, 255), width=lw(0.6))
    d.polygon(sc([(56, 58), (63, 74), (70, 58)]), fill=(240, 236, 224, 255), outline=OL)       # shirt front
    d.polygon(sc([(56, 60), (63, 64), (56, 68)]), fill=(180, 40, 40, 255), outline=OL); d.polygon(sc([(70, 60), (63, 64), (70, 68)]), fill=(180, 40, 40, 255), outline=OL)   # bow tie
    # arms limp
    for s in (-1, 1):
        x = 63 + s * 28
        d.rounded_rectangle(sc([(x - 5, 62), (x + 5, 92)]), radius=4 * S, fill=(166, 130, 84, 255), outline=OL)
        d.ellipse(sc([(x - 5, 88), (x + 5, 98)]), fill=(240, 236, 228, 255), outline=OL)
    # the head, big, painted
    d.ellipse(sc([(40, 14), (86, 58)]), fill=(236, 200, 170, 255), outline=OL, width=lw(1.6))
    d.chord(sc([(40, 12), (86, 40)]), 180, 360, fill=(60, 36, 24, 255), outline=OL)        # painted hair
    for x in (54, 72):
        d.ellipse(sc([(x - 6, 26), (x + 6, 38)]), fill=(250, 250, 248, 255), outline=OL)
        d.ellipse(sc([(x - 3, 29), (x + 3, 35)]), fill=(40, 70, 140, 255))
        d.ellipse(sc([(x - 1.4, 30.5), (x + 1.4, 33.5)]), fill=(10, 10, 14, 255))
        d.arc(sc([(x - 7, 21), (x + 7, 30)]), 200, 340, fill=OL, width=lw(1.2))
    for x in (48, 78): d.ellipse(sc([(x - 4, 38), (x + 4, 44)]), fill=(230, 140, 130, 255))
    # the jaw hanging open on its slots
    d.line(sc([(52, 44), (52, 54)]), fill=OL, width=lw(1)); d.line(sc([(74, 44), (74, 54)]), fill=OL, width=lw(1))
    d.rectangle(sc([(53, 46), (73, 50)]), fill=(60, 14, 20, 255))
    d.rectangle(sc([(52, 50), (74, 58)]), fill=(232, 196, 166, 255), outline=OL)
    d.line(sc([(56, 46), (70, 46)]), fill=(200, 60, 60, 255), width=lw(1.4))
    # the claim ticket round its neck
    d.line(sc([(54, 58), (63, 70), (72, 58)]), fill=(210, 200, 180, 255), width=lw(0.7))
    d.polygon(sc([(58, 70), (70, 70), (70, 80), (58, 80)]), fill=LAB, outline=OL)
    d.line(sc([(60, 74), (68, 74)]), fill=(90, 70, 50, 255), width=lw(0.6)); d.line(sc([(60, 77), (66, 77)]), fill=(90, 70, 50, 255), width=lw(0.6))
    save(im, 'LostDummy')


bicycles(); trolley(); gloves(); dummy()
