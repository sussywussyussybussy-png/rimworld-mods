# The Road-Mother (PitRoadMother.cs), the leviathan's road's leviathan: the oldest of the black-and-gold serpents, so
# long the canvas holds only a loop of her, black with gold ridges across every door-sized scale, a mane of gold fins
# all down her back like a banner, a head like a ship's prow with a jutting jaw and two lamp-yellow eyes. Her trophy,
# one of her scales stood on edge in an iron cradle (OS_PitRoadMotherScale); and her two dishes, road-mother roast (a
# round of tail on its ring of bone, the gold-ridged scales blistered and crackling, slices carved off it with gravy)
# and road-mother tartare (a mound of dark chopped flesh with capers and onion in one of her small black-and-gold
# scales, a raw yolk on top).
#   python art_roadmother.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

BK, BKD, BKL = (40, 36, 34, 255), (18, 16, 16, 255), (84, 76, 66, 255)
GD, GDD, GDL = (226, 176, 60, 255), (150, 108, 30, 255), (255, 226, 130, 255)
LAMP = (255, 230, 120, 255)


def lw(w): return max(1, int(w * S))


def at(line, x): return min(line, key=lambda q: abs(q[0] - x))


def serpent_side(rnd):
    # head to the right: an S of body across the canvas, tail at the left
    spine = [(8 + t * 6.4, 128 + 26 * math.sin(t / 30 * math.pi * 2.0 + 0.6) * (0.4 + 0.6 * t / 30)) for t in range(31)]
    ws = [5, 10, 16, 22, 27, 30, 32, 34]
    top, bot = tubei(spine, ws)
    body = poly(top, bot)
    im = new()
    # the gold mane down her back, a banner of fin rays
    mane = new(); md = ImageDraw.Draw(mane)
    for i in range(3, len(top) - 3):
        x, y = top[i]
        nx, ny = top[i + 1]
        h = 7 + 6 * math.sin(i * 0.9) ** 2
        md.polygon(sc([(x, y + 1), (x - 3, y - h), (nx + 1, y - h * 0.7), (nx, ny + 1)]), fill=GD)
    im.alpha_composite(outlined(mane, 0.8))
    d = ImageDraw.Draw(im)
    for i in range(3, len(top) - 3, 1):
        x, y = top[i]
        d.line(sc([(x, y), (x - 2, y - 8)]), fill=GDD, width=lw(0.7))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=BK); im.alpha_composite(outlined(b, 1.0))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.line(sc(top), fill=BKD, width=int(8 * S)); sd.line(sc(bot), fill=(110, 92, 60, 255), width=int(7 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(3 * S)), body))
    # the scales: gold ridges across the body, door-sized, worn pale on the belly
    l = new(); ld = ImageDraw.Draw(l)
    for i in range(1, len(spine) - 1):
        a, c = top[min(i, len(top) - 1)], bot[min(i, len(bot) - 1)]
        ld.line(sc([a, c]), fill=GD, width=lw(1.4))
        m = ((a[0] + c[0]) / 2, (a[1] + c[1]) / 2)
        ld.line(sc([m, c]), fill=GDL, width=lw(0.8))
    for i in range(1, len(spine) - 2):                                       # a row of ridged keels along the side
        x, y = spine[i]
        ld.polygon(sc([(x - 2, y), (x + 1, y - 2), (x + 4, y)]), fill=GDL)
    im.alpha_composite(clip_to(l, body))
    d = ImageDraw.Draw(im)
    # the prow of a head
    hx, hy = spine[-1]
    head = [(hx - 10, hy - 14), (hx + 10, hy - 16), (hx + 30, hy - 8), (hx + 34, hy), (hx + 26, hy + 6), (hx + 30, hy + 12), (hx + 10, hy + 14), (hx - 10, hy + 12)]
    hl = new(); ImageDraw.Draw(hl).polygon(sc(spline(head, 4)), fill=BK); im.alpha_composite(outlined(hl, 1.0))
    d = ImageDraw.Draw(im)
    d.line(sc([(hx - 4, hy - 14), (hx + 28, hy - 6)]), fill=GD, width=lw(1.8))                     # the gold brow ridge
    d.line(sc([(hx + 2, hy + 4), (hx + 28, hy + 5)]), fill=OL, width=lw(1.2))                      # the jaw line
    for k in range(6): d.polygon(sc([(hx + 6 + k * 4, hy + 4), (hx + 7.2 + k * 4, hy + 8), (hx + 8.4 + k * 4, hy + 4)]), fill=(240, 232, 210, 255))
    g = new(); ImageDraw.Draw(g).ellipse(sc([(hx + 4, hy - 14), (hx + 20, hy - 2)]), fill=(255, 220, 100, 140))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(hx + 8, hy - 11), (hx + 16, hy - 5)]), fill=LAMP, outline=OL)                     # the lamp eye
    d.ellipse(sc([(hx + 11, hy - 10), (hx + 13, hy - 6)]), fill=(40, 20, 10, 255))
    for k in range(3):                                                       # gill slits
        d.arc(sc([(hx - 8 - k * 4, hy - 8), (hx - 2 - k * 4, hy + 8)]), 280, 80, fill=GDD, width=lw(1.2))
    for (sx, sy) in ((hx - 6, hy + 10), (60, at(bot, 60)[1] + 2)):          # pectoral fins
        d.polygon(sc([(sx, sy), (sx - 10, sy + 10), (sx + 4, sy + 6)]), fill=GD, outline=OL)
    return im


def serpent_top(rnd):
    cx = 112
    spine = [(cx + 22 * math.sin(t / 30 * math.pi * 2.2 + 1.2) * (0.3 + 0.7 * (1 - t / 30)), 30 + t * 6.0) for t in range(31)]
    ws = [26, 24, 22, 20, 16, 12, 8, 4]
    top, bot = tubei(spine, ws)
    body = poly(top, bot)
    im = new()
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=BK); im.alpha_composite(outlined(b, 1.0))
    l = new(); ld = ImageDraw.Draw(l)
    for i in range(len(spine)):
        a, c = top[min(i, len(top) - 1)], bot[min(i, len(bot) - 1)]
        ld.line(sc([a, c]), fill=GD, width=lw(1.2))
    ld.line(sc(spine), fill=GD, width=lw(4))                                  # the mane down the back
    for i in range(0, len(spine) - 1):
        x, y = spine[i]
        ld.line(sc([(x - 3, y - 2), (x + 3, y + 2)]), fill=GDD, width=lw(0.8))
    im.alpha_composite(clip_to(l, body))
    d = ImageDraw.Draw(im)
    hx, hy = spine[0]
    head = [(hx - 12, hy + 4), (hx - 10, hy - 14), (hx, hy - 24), (hx + 10, hy - 14), (hx + 12, hy + 4)]
    d.polygon(sc(spline(head, 4)), fill=BK, outline=OL)
    for s in (-1, 1):
        d.ellipse(sc([(hx + s * 7 - 2.5, hy - 10), (hx + s * 7 + 2.5, hy - 5)]), fill=LAMP, outline=OL)
    d.line(sc([(hx, hy - 22), (hx, hy + 2)]), fill=GD, width=lw(1.6))
    return im


def scale_trophy():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(20, 106), (108, 124)]), fill=(0, 0, 0, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # the iron cradle
    d.polygon(sc([(22, 118), (106, 118), (100, 104), (28, 104)]), fill=(70, 72, 78, 255), outline=OL)
    # the scale stood on its edge: a broad rounded shield, black, ridged with gold, worn pale at the foot
    sc_ = [(64, 8), (96, 18), (108, 50), (102, 90), (64, 108), (26, 90), (20, 50), (32, 18)]
    d.polygon(sc(spline(sc_, 6)), fill=BK, outline=OL)
    for k in range(5):
        y = 26 + k * 16
        w = 34 - abs(k - 2) * 5
        d.arc(sc([(64 - w, y - 10), (64 + w, y + 10)]), 200, 340, fill=GD, width=lw(2.2))
    d.line(sc([(64, 12), (64, 104)]), fill=GDL, width=lw(2))
    d.chord(sc([(30, 80), (98, 110)]), 0, 180, fill=(110, 96, 74, 255))            # the worn underside
    for k in range(6): d.line(sc([(40 + k * 10, 92), (42 + k * 10, 104)]), fill=(80, 70, 56, 255), width=lw(0.8))
    for x in (34, 94): d.rectangle(sc([(x - 4, 88), (x + 4, 110)]), fill=(90, 92, 98, 255), outline=OL)
    return im.resize((256, 256), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def roast():
    rnd = random.Random(9332)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(6, 44), (124, 124)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(4, 40), (124, 120)]), fill=(130, 96, 60, 255), outline=OL)              # the board
    d.ellipse(sc([(10, 46), (118, 114)]), outline=(100, 72, 44, 255), width=lw(1))
    # the round of tail, seen end on: crackling scales round the rim, dark meat, the ring of bone in the middle
    d.ellipse(sc([(18, 42), (86, 102)]), fill=(70, 46, 28, 255), outline=OL)
    for k in range(18):
        a = k * 20
        x, y = 52 + math.cos(math.radians(a)) * 31, 72 + math.sin(math.radians(a)) * 27
        d.ellipse(sc([(x - 5, y - 4), (x + 5, y + 4)]), fill=(120, 80, 40, 255) if k % 2 else (160, 110, 50, 255), outline=OL)
        d.line(sc([(x - 3, y), (x + 3, y)]), fill=GD, width=lw(1.2))
    d.ellipse(sc([(26, 50), (78, 94)]), fill=(150, 70, 56, 255))
    d.ellipse(sc([(34, 56), (70, 88)]), fill=(176, 92, 74, 255))
    d.ellipse(sc([(44, 64), (60, 80)]), fill=(240, 230, 206, 255), outline=OL)              # the bone ring
    d.ellipse(sc([(49, 69), (55, 75)]), fill=(120, 80, 60, 255))
    # slices carved off, fanned, with gravy
    for k in range(3):
        x, y = 92 + k * 6, 66 + k * 12
        d.polygon(sc([(x - 10, y - 6), (x + 10, y - 8), (x + 12, y + 2), (x - 8, y + 4)]), fill=(170, 86, 70, 255), outline=OL)
        d.line(sc([(x - 10, y - 6), (x + 10, y - 8)]), fill=(120, 80, 40, 255), width=lw(2))
    d.ellipse(sc([(84, 96), (112, 110)]), fill=(100, 56, 30, 255), outline=OL)
    d.ellipse(sc([(90, 98), (98, 102)]), fill=(150, 90, 50, 255))
    dsave(im, 'SignatureRoadMother')


def tartare():
    rnd = random.Random(9333)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 50), (122, 122)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    # the scale as a dish: black, ridged gold
    dish = [(64, 34), (104, 46), (118, 78), (100, 108), (64, 118), (28, 108), (10, 78), (24, 46)]
    d.polygon(sc(spline(dish, 6)), fill=BK, outline=OL)
    for k in range(3):
        d.arc(sc([(20 + k * 6, 44 + k * 10), (108 - k * 6, 118 - k * 4)]), 200, 340, fill=GD, width=lw(1.8))
    # the mound of chopped dark flesh
    d.ellipse(sc([(36, 56), (92, 100)]), fill=(120, 40, 44, 255), outline=OL)
    for _ in range(80):
        x, y = rnd.uniform(40, 88), rnd.uniform(60, 96)
        if ((x - 64) / 26) ** 2 + ((y - 78) / 20) ** 2 > 1: continue
        d.ellipse(sc([(x - 1.2, y - 1), (x + 1.2, y + 1)]), fill=rnd.choice([(150, 52, 56, 255), (96, 30, 34, 255), (170, 70, 70, 255)]))
    for _ in range(10):                                                       # capers and onion
        x, y = rnd.uniform(42, 86), rnd.uniform(62, 96)
        if rnd.random() < 0.5: d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=(100, 120, 60, 255), outline=OL)
        else: d.rectangle(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=(240, 236, 220, 255))
    # the yolk in a dip on top
    d.ellipse(sc([(54, 64), (74, 80)]), fill=(250, 170, 30, 255), outline=OL)
    d.ellipse(sc([(58, 66), (64, 71)]), fill=(255, 220, 120, 255))
    dsave(im, 'SignatureRoadMotherTartare')


save_all('Fish_Pit_RoadMother', serpent_side(random.Random(9330)), serpent_top(random.Random(9330)))
scale_trophy().save(os.path.join(T, 'Cesspit', 'PitRoadMotherScale.png'))
roast()
tartare()
print('ok')
