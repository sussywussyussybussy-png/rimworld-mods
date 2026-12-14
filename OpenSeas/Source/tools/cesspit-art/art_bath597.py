# Round 597 of the perfect cesspit: the drowned bathhouse's weighing chairs, the paybox's tray of things handed in, the
# shower roses and the crates of carbolic soap (PitPlaces15.cs, the end of BathLayout).
#   BathScales    a brass weighing chair seen from above and a little in front: a cane seat hung from a beam on a brass
#                 column, the sliding weight on the beam, a round dial with its needle stuck
#   HandedInTray  a shallow wooden tray, compartments: rings, spectacles, a wristwatch, a locket, false teeth, keys on a
#                 string, a paper ticket tied to each
#   ShowerRose    a green pipe column with a big brass rose at the top seen from above, a pull chain, a dark wet puddle
#                 of tile under it
#   SoapCrate     an open crate packed with straw, red bars of soap wrapped in paper printed with a wave
#   128x128 each, drawn at 4x and brought down.
#   python art_bath597.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_dark574.py')).read()
exec(src[src.index("import sys"):src.index("def chalkline(")])
from PIL import ImageChops

BR, BRD, BRL = (196, 150, 64, 255), (120, 86, 30, 255), (240, 210, 130, 255)
WOOD, WOODD, WOODL = (138, 96, 58, 255), (84, 56, 32, 255), (182, 138, 92, 255)
PIPE, PIPED, PIPEL = (70, 120, 96, 255), (34, 70, 54, 255), (130, 180, 150, 255)
TILE_W, TILE_G = (226, 236, 230, 255), (90, 150, 130, 255)


def shadow(im, pts, blur=4, a=110):
    sh = new(); ImageDraw.Draw(sh).polygon(sc(pts), fill=(10, 10, 14, a))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(blur * S)))


def scales():
    im = new()
    shadow(im, [(24, 30), (108, 30), (112, 116), (20, 116)])
    d = ImageDraw.Draw(im)
    # the base plate and the column
    d.rounded_rectangle(sc([(38, 92), (90, 112)]), radius=4 * S, fill=BRD, outline=OL, width=lw(1.4))
    d.rounded_rectangle(sc([(40, 92), (88, 104)]), radius=3 * S, fill=BR)
    d.rectangle(sc([(80, 26), (88, 100)]), fill=BR, outline=OL, width=lw(1.4))
    d.line(sc([(82, 28), (82, 98)]), fill=BRL, width=lw(1.6))
    # the beam across the top with its notches and the sliding weight
    d.rectangle(sc([(22, 20), (100, 28)]), fill=BR, outline=OL, width=lw(1.4))
    for k in range(14):
        x = 26 + k * 5
        d.line(sc([(x, 20), (x, 24 if k % 2 else 26)]), fill=BRD, width=lw(0.8))
    d.rectangle(sc([(52, 16), (60, 32)]), fill=BRD, outline=OL, width=lw(1.2))
    d.line(sc([(53, 18), (53, 30)]), fill=BRL, width=lw(0.8))
    # the cane seat hung on chains from the end of the beam
    for x in (28, 64):
        d.line(sc([(x + 10 if x == 28 else x - 6, 28), (x + (2 if x == 28 else -2), 62)]), fill=(150, 150, 150, 255), width=lw(1.2))
    seat = [(24, 60), (70, 60), (74, 82), (20, 82)]
    d.polygon(sc(seat), fill=(214, 182, 120, 255), outline=OL)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(-10, 20):
        gd.line(sc([(20 + k * 3.4, 60), (32 + k * 3.4, 82)]), fill=(170, 136, 80, 255), width=lw(0.9))
        gd.line(sc([(32 + k * 3.4, 60), (20 + k * 3.4, 82)]), fill=(190, 156, 96, 255), width=lw(0.7))
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).polygon(sc(seat), fill=255)
    g.putalpha(ImageChops.multiply(g.split()[3], m)); im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    d.polygon(sc(seat), outline=OL)
    d.line(sc([(20, 82), (74, 82)]), fill=WOODD, width=lw(2.4))
    # the dial on the column, the needle stuck
    d.ellipse(sc([(70, 40), (98, 68)]), fill=BRD, outline=OL, width=lw(1.4))
    d.ellipse(sc([(73, 43), (95, 65)]), fill=(240, 234, 214, 255))
    for k in range(12):
        a = math.radians(-210 + k * 22)
        d.line(sc([(84 + math.cos(a) * 8, 54 + math.sin(a) * 8), (84 + math.cos(a) * 10, 54 + math.sin(a) * 10)]), fill=OL, width=lw(0.7))
    a = math.radians(-40)
    d.line(sc([(84, 54), (84 + math.cos(a) * 9, 54 + math.sin(a) * 9)]), fill=(170, 30, 30, 255), width=lw(1.2))
    d.ellipse(sc([(82.6, 52.6), (85.4, 55.4)]), fill=OL)
    # a towel left on the seat
    d.polygon(sc([(30, 64), (50, 62), (52, 78), (32, 80)]), fill=(240, 244, 240, 255), outline=OL)
    d.line(sc([(31, 74), (51, 72)]), fill=TILE_G, width=lw(1.4))
    save(im, 'BathScales')


def tray():
    rnd = random.Random(5972)
    im = new()
    shadow(im, [(14, 28), (116, 28), (118, 110), (12, 110)])
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(10, 24), (118, 104)]), fill=WOODD, outline=OL, width=lw(1.6))
    d.rectangle(sc([(14, 28), (114, 100)]), fill=(46, 70, 60, 255))   # green baize
    for x in (47, 81): d.line(sc([(x, 28), (x, 100)]), fill=WOOD, width=lw(2.6))
    d.line(sc([(14, 64), (114, 64)]), fill=WOOD, width=lw(2.6))

    def ticket(x, y):
        d.line(sc([(x, y), (x + 5, y + 4)]), fill=(220, 210, 190, 255), width=lw(0.7))
        d.polygon(sc([(x + 4, y + 3), (x + 11, y + 1), (x + 12, y + 6), (x + 5, y + 8)]), fill=(236, 226, 196, 255), outline=OL)
        d.line(sc([(x + 6, y + 4), (x + 10, y + 3)]), fill=(80, 70, 120, 255), width=lw(0.5))
    # rings
    for (x, y, c) in ((22, 38, BR), (34, 42, (200, 200, 206, 255)), (26, 52, BR)):
        d.ellipse(sc([(x - 5, y - 5), (x + 5, y + 5)]), outline=OL, width=lw(3.0))
        d.ellipse(sc([(x - 5, y - 5), (x + 5, y + 5)]), outline=c, width=lw(1.8))
    ticket(36, 50)
    # spectacles
    for x in (56, 70):
        d.ellipse(sc([(x - 6, 40), (x + 6, 50)]), fill=(200, 220, 230, 120), outline=OL, width=lw(1.2))
    d.arc(sc([(60, 40), (66, 48)]), 200, 340, fill=OL, width=lw(1.2))
    d.line(sc([(50, 44), (50, 56)]), fill=OL, width=lw(1.0)); d.line(sc([(76, 44), (77, 56)]), fill=OL, width=lw(1.0))
    ticket(66, 52)
    # a wristwatch
    d.rectangle(sc([(92, 32), (98, 60)]), fill=(90, 60, 40, 255), outline=OL)
    d.ellipse(sc([(88, 40), (102, 54)]), fill=(200, 200, 206, 255), outline=OL, width=lw(1.2))
    d.ellipse(sc([(90, 42), (100, 52)]), fill=(244, 240, 226, 255))
    d.line(sc([(95, 47), (95, 43)]), fill=OL, width=lw(0.7)); d.line(sc([(95, 47), (98, 48)]), fill=OL, width=lw(0.7))
    ticket(100, 52)
    # false teeth
    d.chord(sc([(18, 70), (42, 92)]), 180, 360, fill=(220, 110, 120, 255), outline=OL)
    for k in range(7):
        x = 21 + k * 3
        d.rectangle(sc([(x, 76), (x + 2.6, 81)]), fill=(250, 248, 236, 255), outline=(150, 140, 120, 255))
    ticket(30, 86)
    # a locket on its chain
    for k in range(14):
        a = 2 * math.pi * k / 14
        d.ellipse(sc([(64 + math.cos(a) * 10 - 0.8, 80 + math.sin(a) * 7 - 0.8), (64 + math.cos(a) * 10 + 0.8, 80 + math.sin(a) * 7 + 0.8)]), fill=BRL)
    d.ellipse(sc([(58, 82), (70, 94)]), fill=BR, outline=OL, width=lw(1.2))
    d.ellipse(sc([(61, 85), (67, 91)]), fill=BRL)
    # keys on a string
    d.line(sc([(88, 72), (106, 74)]), fill=(220, 210, 190, 255), width=lw(0.8))
    for k, x in enumerate((90, 98, 104)):
        d.ellipse(sc([(x - 3, 72), (x + 3, 78)]), outline=(180, 180, 186, 255), width=lw(1.4))
        d.line(sc([(x, 78), (x + 1, 92)]), fill=(180, 180, 186, 255), width=lw(1.6))
        d.line(sc([(x + 1, 88), (x + 4, 88)]), fill=(180, 180, 186, 255), width=lw(1.2))
    save(im, 'HandedInTray')


def shower():
    im = new()
    # the wet puddle of tile under it, green and white, dark
    g = new(); gd = ImageDraw.Draw(g)
    for x in range(20, 112, 12):
        for y in range(28, 120, 12):
            gd.rectangle(sc([(x, y), (x + 11, y + 11)]), fill=TILE_W if ((x + y) // 12) % 2 else TILE_G)
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).ellipse(sc([(22, 34), (110, 114)]), fill=255)
    m = m.filter(ImageFilter.GaussianBlur(5 * S))
    g.putalpha(ImageChops.multiply(g.split()[3], m.point(lambda v: v * 0.55)))
    im.alpha_composite(g)
    wet = new(); ImageDraw.Draw(wet).ellipse(sc([(30, 44), (104, 106)]), fill=(20, 40, 50, 90))
    im.alpha_composite(wet.filter(ImageFilter.GaussianBlur(4 * S)))
    d = ImageDraw.Draw(im)
    for (x, y) in ((44, 60), (82, 54), (60, 92), (92, 86), (40, 84)):   # drips
        d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=(200, 230, 240, 200))
    # the column of pipe going up from the floor at the edge, bent over, and the big rose at the top
    d.line(sc([(100, 112), (100, 30)]), fill=OL, width=lw(8))
    d.line(sc([(100, 112), (100, 30)]), fill=PIPE, width=lw(6))
    d.line(sc([(98, 110), (98, 32)]), fill=PIPEL, width=lw(1.6))
    d.line(sc([(100, 30), (70, 30)]), fill=OL, width=lw(8)); d.line(sc([(100, 30), (70, 30)]), fill=PIPE, width=lw(6))
    d.ellipse(sc([(94, 24), (106, 36)]), fill=PIPE, outline=OL, width=lw(1.2))
    for y in (60, 90): d.rectangle(sc([(95, y), (105, y + 4)]), fill=PIPED, outline=OL)
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(38, 52), (90, 92)]), fill=(10, 10, 14, 90))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(4 * S)))
    d = ImageDraw.Draw(im)
    d.line(sc([(70, 30), (64, 52)]), fill=OL, width=lw(6)); d.line(sc([(70, 30), (64, 52)]), fill=BR, width=lw(4))
    d.ellipse(sc([(40, 44), (88, 80)]), fill=BRD, outline=OL, width=lw(1.6))
    d.ellipse(sc([(44, 47), (84, 77)]), fill=BR)
    d.ellipse(sc([(50, 50), (72, 64)]), fill=BRL)
    for r in (6, 11, 16):
        for k in range(int(r * 1.6)):
            a = 2 * math.pi * k / int(r * 1.6)
            x, y = 64 + math.cos(a) * r, 62 + math.sin(a) * r * 0.72
            d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=BRD)
    # the pull chain and its handle
    for k in range(12):
        d.ellipse(sc([(84 + k * 0.4 - 1, 34 + k * 3.4 - 1), (84 + k * 0.4 + 1, 34 + k * 3.4 + 1)]), outline=(170, 170, 176, 255), width=lw(0.6))
    d.rounded_rectangle(sc([(84, 74), (92, 80)]), radius=2 * S, fill=WOODL, outline=OL)
    save(im, 'ShowerRose')


def soap():
    rnd = random.Random(5974)
    im = new()
    shadow(im, [(16, 30), (116, 30), (118, 114), (14, 114)])
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(12, 24), (116, 108)]), fill=WOODD, outline=OL, width=lw(1.6))
    d.rectangle(sc([(17, 29), (111, 103)]), fill=(196, 168, 92, 255))   # straw
    for _ in range(140):
        x, y = rnd.uniform(18, 110), rnd.uniform(30, 102)
        a = rnd.uniform(0, math.pi)
        d.line(sc([(x, y), (x + math.cos(a) * 7, y + math.sin(a) * 7)]), fill=rnd.choice([(230, 200, 110, 255), (160, 130, 60, 255), (210, 180, 96, 255)]), width=lw(0.7))
    for x in (12, 112):
        d.line(sc([(x + 2, 24), (x + 2, 108)]), fill=WOOD, width=lw(3))
    for y in (24, 108):
        d.line(sc([(12, y), (116, y)]), fill=WOODL, width=lw(2.6))
    # the bars, some wrapped, some bare red
    k = 0
    for row in range(3):
        for col in range(4):
            x, y = 22 + col * 22 + rnd.uniform(-1.5, 1.5), 34 + row * 22 + rnd.uniform(-1.5, 1.5)
            if (row, col) in ((1, 2), (2, 0)): continue   # gaps where bars were taken
            bar = [(x, y), (x + 18, y + 1), (x + 17, y + 13), (x - 1, y + 12)]
            wrapped = (row + col) % 3 != 0
            d.polygon(sc(bar), fill=(240, 232, 210, 255) if wrapped else (176, 46, 40, 255), outline=OL)
            if wrapped:
                for j in range(3):
                    yy = y + 3 + j * 3.4
                    d.line(sc(spline([(x + 2, yy), (x + 6, yy - 1.4), (x + 10, yy), (x + 15, yy - 1.4)], 4)), fill=(60, 120, 150, 255), width=lw(0.8))
                d.line(sc([(x + 1, y + 12), (x + 17, y + 13)]), fill=(176, 46, 40, 255), width=lw(1.4))
            else:
                d.line(sc([(x + 2, y + 2), (x + 15, y + 3)]), fill=(220, 100, 90, 255), width=lw(1.2))
                d.rectangle(sc([(x + 5, y + 5), (x + 12, y + 8)]), outline=(130, 30, 26, 255), width=lw(0.6))
    # the stencil on the crate's front rail
    d.rectangle(sc([(40, 104), (88, 112)]), fill=WOOD, outline=OL)
    d.text((46 * S, 104 * S), "", fill=OL)
    for k in range(5):
        d.line(sc([(46 + k * 8, 106), (50 + k * 8, 110)]), fill=(40, 30, 20, 255), width=lw(1.2))
    save(im, 'SoapCrate')


def spline(pts, n):
    out = []
    for i in range(len(pts) - 1):
        p0 = pts[i - 1] if i > 0 else pts[i]; p1 = pts[i]; p2 = pts[i + 1]; p3 = pts[i + 2] if i + 2 < len(pts) else pts[i + 1]
        for k in range(n):
            t = k / float(n)
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t * t + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t * t * t) for j in range(2)))
    out.append(pts[-1])
    return out


scales(); tray(); shower(); soap()
