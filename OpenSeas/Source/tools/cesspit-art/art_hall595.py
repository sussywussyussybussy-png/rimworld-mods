# Round 595 of the perfect cesspit: the drowned hall's votive lamps, offered helmets, books of names and mason's
# benches (PitPlaces13.cs, the end of HallLayout).
#   VotiveLamps    three tin cups of oil on the flags, a flame in each, green coins scattered round, a warm glow
#   OfferedHelmet  a brass diving helmet set down on the flags, faceplate open, dried sea-lavender through its window
#   BookOfNames    an oak lectern seen from above and a little in front, a great book open on it under a glass lid,
#                  crowded columns of names, the last page half empty, a pen in the gutter
#   MasonsBench    a marble block on a trestle with a stone diver coming out of it to the knees, chalk lines of a
#                  helmet on the rough top, chisels and a mallet on a cloth beside it, fresh chips
#   128x128 each, drawn at 4x and brought down.
#   python art_hall595.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_dark574.py')).read()
exec(src[src.index("import sys"):src.index("def chalkline(")])

BR, BRD, BRL = (184, 140, 70, 255), (110, 80, 36, 255), (236, 204, 130, 255)
VER = (90, 160, 130, 220)
MB, MBD, MBL = (226, 222, 214, 255), (164, 160, 152, 255), (246, 244, 238, 255)
OAK, OAKD, OAKL = (120, 80, 44, 255), (76, 48, 24, 255), (160, 116, 70, 255)


def glow(im, box, col, blur):
    g = new(); ImageDraw.Draw(g).ellipse(sc([(box[0], box[1]), (box[2], box[3])]), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))


def coin(d, x, y, r=2.6):
    d.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=(120, 150, 110, 255), outline=OL)
    d.arc(sc([(x - r * 0.6, y - r * 0.45), (x + r * 0.6, y + r * 0.45)]), 200, 340, fill=(190, 200, 160, 255), width=lw(0.6))


def votive():
    rnd = random.Random(5951)
    im = new()
    glow(im, (20, 30, 108, 104), (255, 180, 90, 110), 9)
    d = ImageDraw.Draw(im)
    for _ in range(9):
        coin(d, rnd.uniform(26, 102), rnd.uniform(74, 100), rnd.uniform(2.2, 3.0))
    for k, (x, y) in enumerate(((40, 70), (64, 62), (88, 72))):
        # the tin cup: a short cylinder, its rim an ellipse of oil, a floating wick
        d.rectangle(sc([(x - 10, y), (x + 10, y + 12)]), fill=(150, 150, 146, 255), outline=OL)
        d.ellipse(sc([(x - 10, y + 7), (x + 10, y + 16)]), fill=(150, 150, 146, 255), outline=OL)
        d.rectangle(sc([(x - 9, y + 1), (x + 9, y + 11)]), fill=(150, 150, 146, 255))
        d.line(sc([(x - 8, y + 3), (x - 8, y + 11)]), fill=(200, 200, 196, 255), width=lw(1.2))
        d.ellipse(sc([(x - 10, y - 4), (x + 10, y + 4)]), fill=(120, 120, 116, 255), outline=OL)
        d.ellipse(sc([(x - 8, y - 3), (x + 8, y + 3)]), fill=(196, 150, 60, 255))
        d.ellipse(sc([(x - 2, y - 1), (x + 2, y + 1)]), fill=(240, 236, 220, 255), outline=OL)
        g = new(); ImageDraw.Draw(g).ellipse(sc([(x - 7, y - 22), (x + 7, y - 2)]), fill=(255, 200, 100, 170))
        im.alpha_composite(g.filter(ImageFilter.GaussianBlur(3 * S)))
        d = ImageDraw.Draw(im)
        d.polygon(sc([(x, y - 16), (x + 4, y - 6), (x, y - 1), (x - 4, y - 6)]), fill=(255, 170, 60, 255), outline=(200, 90, 20, 255))
        d.polygon(sc([(x, y - 11), (x + 2, y - 5), (x, y - 2), (x - 2, y - 5)]), fill=(255, 250, 200, 255))
    return im


def helmet():
    rnd = random.Random(5952)
    im = new()
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(22, 84), (110, 112)]), fill=(10, 10, 14, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # the breastplate, the corselet the helmet sits on
    d.polygon(sc([(22, 96), (30, 80), (98, 80), (106, 96), (96, 104), (32, 104)]), fill=BR, outline=OL)
    for x in range(30, 100, 9): d.ellipse(sc([(x - 1.4, 97), (x + 1.4, 100)]), fill=BRL, outline=BRD)
    # the dome
    d.ellipse(sc([(28, 18), (100, 92)]), fill=BR, outline=OL, width=lw(1.4))
    d.arc(sc([(36, 24), (92, 80)]), 200, 280, fill=BRL, width=lw(3.0))
    for _ in range(14):
        x, y = rnd.uniform(34, 94), rnd.uniform(26, 86)
        d.ellipse(sc([(x - 3, y - 2), (x + 3, y + 2)]), fill=VER)
    # the side ports with their grilles
    for cx in (34, 94):
        d.ellipse(sc([(cx - 7, 46), (cx + 7, 62)]), fill=BRD, outline=OL)
        d.ellipse(sc([(cx - 5, 48), (cx + 5, 60)]), fill=(40, 60, 64, 255))
        for k in (-2, 0, 2): d.line(sc([(cx + k, 48), (cx + k, 60)]), fill=BR, width=lw(0.9))
    # the faceplate swung open on its hinge, and the window with the dried flowers through it
    d.ellipse(sc([(46, 34), (82, 70)]), fill=BRD, outline=OL, width=lw(1.2))
    d.ellipse(sc([(50, 38), (78, 66)]), fill=(28, 34, 38, 255))
    d.ellipse(sc([(80, 28), (106, 54)]), fill=BR, outline=OL)        # the opened plate, hanging to the side
    d.ellipse(sc([(84, 32), (102, 50)]), fill=(150, 190, 190, 180), outline=BRD)
    d.line(sc([(86, 36), (92, 34)]), fill=(240, 255, 255, 220), width=lw(1.0))
    for k in range(12):   # the sea-lavender: grey-green stems, mauve heads, through the window and out
        a = math.radians(-160 + k * 14)
        x0, y0 = 64 + rnd.uniform(-4, 4), 56
        x1, y1 = x0 + math.cos(a) * rnd.uniform(14, 22), y0 + math.sin(a) * rnd.uniform(12, 20)
        d.line(sc([(x0, y0), (x1, y1)]), fill=(130, 150, 120, 255), width=lw(1.0))
        for j in range(4):
            t = 0.55 + j * 0.15
            px, py = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
            d.ellipse(sc([(px - 1.6, py - 1.6), (px + 1.6, py + 1.6)]), fill=rnd.choice([(170, 130, 190, 255), (196, 160, 210, 255), (140, 100, 160, 255)]))
    d.ellipse(sc([(58, 12), (70, 22)]), fill=BRD, outline=OL)   # the valve on top
    return im


def book():
    rnd = random.Random(5953)
    im = new()
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(24, 96), (104, 120)]), fill=(10, 10, 14, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # the lectern's post and foot, under its sloped top
    d.polygon(sc([(56, 70), (72, 70), (74, 104), (54, 104)]), fill=OAKD, outline=OL)
    d.polygon(sc([(36, 100), (92, 100), (98, 112), (30, 112)]), fill=OAK, outline=OL)
    d.line(sc([(36, 104), (92, 104)]), fill=OAKL, width=lw(1.0))
    top = [(12, 30), (116, 30), (122, 76), (6, 76)]
    d.polygon(sc(top), fill=OAK, outline=OL, width=lw(1.4))
    d.line(sc([(8, 72), (120, 72)]), fill=OAKD, width=lw(2.0))
    # the open book: two pages, the gutter, crowded names
    for side in (-1, 1):
        pg = [(64, 36), (64 + side * 46, 34), (64 + side * 48, 70), (64, 72)]
        d.polygon(sc(pg), fill=(232, 222, 196, 255), outline=OL)
    d.line(sc([(64, 34), (64, 72)]), fill=(150, 130, 100, 255), width=lw(1.6))
    for side in (-1, 1):
        rows = 10 if side < 0 else 5   # the last page half full
        for col in range(2):
            for r in range(rows):
                y = 40 + r * 3.0
                x0 = 64 + side * (6 + col * 20)
                L = rnd.uniform(8, 16)
                d.line(sc([(x0, y), (x0 + side * L, y)]), fill=(60, 50, 60, 255), width=lw(0.8))
    # the pen in the gutter, the gilt clasps, the glass lid's shine
    d.line(sc([(62, 64), (78, 44)]), fill=OL, width=lw(2.4)); d.line(sc([(62, 64), (78, 44)]), fill=(40, 40, 46, 255), width=lw(1.2))
    d.polygon(sc([(78, 44), (82, 39), (80, 46)]), fill=(200, 190, 160, 255))
    for y in (40, 64):
        for x in (18, 108): d.rectangle(sc([(x - 3, y - 2), (x + 3, y + 2)]), fill=(222, 178, 60, 255), outline=OL)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc([(10, 28), (118, 28), (122, 76), (6, 76)]), fill=(200, 230, 255, 40), outline=(230, 245, 255, 160))
    gd.line(sc([(20, 34), (44, 32)]), fill=(255, 255, 255, 200), width=lw(1.4))
    im.alpha_composite(g)
    return im


def bench():
    rnd = random.Random(5954)
    im = new()
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(10, 92), (122, 122)]), fill=(10, 10, 14, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # the chips round it
    for _ in range(40):
        x, y = rnd.uniform(10, 118), rnd.uniform(96, 120)
        r = rnd.uniform(1, 2.6)
        d.polygon(sc([(x - r, y), (x, y - r * 0.7), (x + r, y + r * 0.2)]), fill=rnd.choice([MB, MBL, MBD]))
    # the trestle
    d.rectangle(sc([(22, 92), (82, 98)]), fill=OAK, outline=OL)
    for x in (26, 76):
        d.polygon(sc([(x - 2, 98), (x + 2, 98), (x + 6, 116), (x - 6, 116)]), fill=OAKD, outline=OL)
    # the block: rough at the top with the chalked helmet, a diver cut out of it below to the knees
    block = [(30, 20), (74, 18), (78, 56), (26, 58)]
    d.polygon(sc(block), fill=MBD, outline=OL)
    for _ in range(30):
        x, y = rnd.uniform(30, 74), rnd.uniform(22, 54)
        d.line(sc([(x, y), (x + rnd.uniform(-3, 3), y + rnd.uniform(1, 3))]), fill=(140, 136, 128, 255), width=lw(0.8))
    d.ellipse(sc([(40, 24), (64, 48)]), outline=(250, 250, 250, 255), width=lw(1.2))   # chalk: the helmet
    d.ellipse(sc([(46, 30), (58, 42)]), outline=(250, 250, 250, 255), width=lw(0.9))
    d.line(sc([(34, 52), (70, 52)]), fill=(250, 250, 250, 255), width=lw(0.9))
    # the cut part: the weighted belt, the legs, the boots
    d.polygon(sc([(30, 56), (78, 56), (74, 64), (34, 64)]), fill=MB, outline=OL)
    for x in (38, 48, 58, 68): d.rectangle(sc([(x - 3, 57), (x + 3, 63)]), fill=MBD, outline=OL)   # the lead weights
    for x0 in (38, 56):
        d.polygon(sc([(x0, 64), (x0 + 12, 64), (x0 + 11, 84), (x0 + 1, 84)]), fill=MB, outline=OL)
        d.line(sc([(x0 + 3, 66), (x0 + 3, 82)]), fill=MBL, width=lw(1.2))
        d.ellipse(sc([(x0 + 1, 72), (x0 + 11, 78)]), outline=MBD, width=lw(0.9))   # the knee
        d.polygon(sc([(x0 - 2, 84), (x0 + 14, 84), (x0 + 15, 92), (x0 - 3, 92)]), fill=MBL, outline=OL)   # the great boot
    # the cloth with the tools laid in order, and the mallet
    d.polygon(sc([(84, 70), (122, 66), (124, 90), (86, 94)]), fill=(196, 180, 150, 255), outline=OL)
    for k in range(5):
        x = 90 + k * 6.5
        d.line(sc([(x, 72 + k * 0.4), (x + 1, 86 + k * 0.4)]), fill=OL, width=lw(2.6))
        d.line(sc([(x, 72 + k * 0.4), (x + 1, 80 + k * 0.4)]), fill=OAKL, width=lw(1.4))
        d.line(sc([(x + 0.6, 80 + k * 0.4), (x + 1, 86 + k * 0.4)]), fill=(170, 176, 184, 255), width=lw(1.2))
    d.line(sc([(88, 100), (110, 108)]), fill=OL, width=lw(3.4)); d.line(sc([(88, 100), (110, 108)]), fill=OAKL, width=lw(2.0))
    d.rounded_rectangle(sc([(80, 94), (92, 106)]), radius=2 * S, fill=OAK, outline=OL)
    return im


save(votive(), 'VotiveLamps')
save(helmet(), 'OfferedHelmet')
save(book(), 'BookOfNames')
save(bench(), 'MasonsBench')
