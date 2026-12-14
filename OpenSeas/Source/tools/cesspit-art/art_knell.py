# The Knell (leviathan 40, the field of bells, 14 Dec): a jellyfish whose bell is a vast old cast-iron diving bell,
# domed and riveted in bands, green with verdigris and red with rust, three round portholes in it lit a faint drowned
# green from inside where the crew's air is still trapped; under the rim a frill of pale oral arms, a ring of long
# stinging tentacles trailing like bell ropes, two of the field's old chains and an air hose tangled in among them, and
# hanging down out of the middle its clapper, a great knot of bronze-green stinging flesh. Also its clapper, hung in a
# little oak bell frame as a plaque (OS_PitKnellClapper), and its two dishes: knell nabe (the bell's flesh simmered in
# a bell-shaped iron pot with tofu and greens) and knell kurage (raw, cut into crisp strips like jellyfish salad, with
# ponzu and sesame, in a bowl rung like a bell).
#   python art_knell.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

IRON, IROND, IRONL = (70, 78, 74, 255), (36, 40, 40, 255), (118, 128, 120, 255)
VERD, VERDL = (86, 150, 126, 255), (140, 196, 170, 255)
RUST = (150, 76, 40, 255)
PORT, PORTL = (110, 220, 170, 255), (210, 255, 230, 255)
JELLY, JELLYD = (220, 214, 236, 170), (160, 150, 190, 200)
CLAP, CLAPD = (96, 120, 70, 255), (54, 70, 40, 255)
CHAIN = (90, 86, 80, 255)
HOSE = (60, 56, 50, 255)
OAK, OAKD = (150, 104, 60, 255), (94, 62, 34, 255)


def lw(w): return max(1, int(w * S))


def layer_poly(pts, col):
    l = new(); ImageDraw.Draw(l).polygon(sc(pts), fill=col); return l


def glow(im, pts, col, r, blur=4):
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    for (x, y) in pts: gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))


def porthole(d, x, y, r):
    d.ellipse(sc([(x - r - 2, y - r - 2), (x + r + 2, y + r + 2)]), fill=IRONL, outline=OL, width=lw(1))
    for k in range(8):
        a = k * math.pi / 4
        d.ellipse(sc([(x + math.cos(a) * (r + 1) - 0.8, y + math.sin(a) * (r + 1) - 0.8), (x + math.cos(a) * (r + 1) + 0.8, y + math.sin(a) * (r + 1) + 0.8)]), fill=IROND)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=PORT, outline=OL, width=lw(0.8))
    d.ellipse(sc([(x - r * 0.6, y - r * 0.7), (x - r * 0.1, y - r * 0.2)]), fill=PORTL)


def chain(d, pts, r=2.2):
    for i, (x, y) in enumerate(pts):
        if i % 2: d.ellipse(sc([(x - r, y - r * 0.6), (x + r, y + r * 0.6)]), outline=CHAIN, width=lw(1.2))
        else: d.ellipse(sc([(x - r * 0.6, y - r), (x + r * 0.6, y + r)]), outline=CHAIN, width=lw(1.2))


def tentacle(d, pts, w, col):
    d.line(sc(pts), fill=col, width=lw(w), joint='curve')


def rust_and_verdigris(im, body, rnd, box):
    l = new(); ld = ImageDraw.Draw(l)
    (x0, y0), (x1, y1) = box
    for _ in range(70):
        x, y = rnd.uniform(x0, x1), rnd.uniform(y0, y1); r = rnd.uniform(1.5, 5)
        ld.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=rnd.choice([VERD, VERDL, RUST])[:3] + (rnd.randint(90, 170),))
    im.alpha_composite(clip_to(l.filter(ImageFilter.GaussianBlur(0.8 * S)), body))


def side_view():
    rnd = random.Random(4001)
    im = new()
    cx = 112
    # what hangs under it, behind: the tentacles trailing like bell ropes, the chains and the hose
    tl = new(); td = ImageDraw.Draw(tl)
    for k in range(9):
        x0 = cx - 46 + k * 11.5
        pts = spline([(x0, 120), (x0 - 6 + rnd.uniform(-4, 4), 150), (x0 - 14 + rnd.uniform(-6, 6), 180), (x0 - 24 + rnd.uniform(-8, 8), 214)], 10)
        tentacle(td, pts, 2.2, JELLYD)
    im.alpha_composite(tl)
    d = ImageDraw.Draw(im)
    chain(d, spline([(cx - 34, 122), (cx - 40, 160), (cx - 56, 196), (cx - 66, 220)], 14))
    d.line(sc(spline([(cx + 30, 122), (cx + 34, 156), (cx + 20, 190), (cx + 6, 220)], 12)), fill=OL, width=lw(4.4))
    d.line(sc(spline([(cx + 30, 122), (cx + 34, 156), (cx + 20, 190), (cx + 6, 220)], 12)), fill=HOSE, width=lw(3))
    # the clapper hanging out of the middle
    clap = spline([(cx - 10, 116), (cx - 14, 140), (cx - 8, 162), (cx, 170), (cx + 8, 162), (cx + 14, 140), (cx + 10, 116)], 10)
    out = outlined(layer_poly(clap, CLAP), 1.0)
    sp = new(); sd = ImageDraw.Draw(sp)
    for _ in range(40):
        x, y = rnd.uniform(cx - 14, cx + 14), rnd.uniform(118, 168); r = rnd.uniform(1, 2.6)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([CLAPD, (150, 176, 100, 255)]))
    out.alpha_composite(clip_to(sp, clap))
    im.alpha_composite(out)
    # the frill of oral arms under the rim
    fr = new(); fd = ImageDraw.Draw(fr)
    for k in range(14):
        x = cx - 52 + k * 8
        fd.polygon(sc([(x - 4, 116), (x + 4, 116), (x + 2 + rnd.uniform(-2, 2), 132 + rnd.uniform(0, 6)), (x - 2, 128)]), fill=JELLY)
    im.alpha_composite(fr)
    # the bell: a domed, flaring diving bell
    bell = spline([(cx - 58, 120), (cx - 52, 108), (cx - 44, 76), (cx - 38, 46), (cx - 22, 28), (cx, 24), (cx + 22, 28), (cx + 38, 46), (cx + 44, 76), (cx + 52, 108), (cx + 58, 120)], 14)
    bell = bell + [(cx + 58, 124), (cx - 58, 124)]
    out = outlined(layer_poly(bell, IRON), 1.4)
    rust_and_verdigris(out, bell, rnd, ((cx - 58, 24), (cx + 58, 124)))
    sh = new(); shd = ImageDraw.Draw(sh)
    shd.ellipse(sc([(cx - 40, 30), (cx - 10, 110)]), fill=IRONL[:3] + (120,))
    shd.ellipse(sc([(cx + 20, 40), (cx + 60, 124)]), fill=IROND[:3] + (140,))
    out.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(5 * S)), bell))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # riveted bands round it
    for yy, half in ((52, 37), (84, 45), (114, 55)):
        d.line(sc([(cx - half, yy), (cx + half, yy)]), fill=IROND, width=lw(2.4))
        for k in range(int(half * 2 / 7)):
            x = cx - half + 3 + k * 7
            d.ellipse(sc([(x - 1.1, yy - 1.1), (x + 1.1, yy + 1.1)]), fill=IRONL)
    d.rectangle(sc([(cx - 58, 118), (cx + 58, 124)]), fill=IROND, outline=OL, width=lw(1))      # the heavy rim
    # the lifting eye on the crown, a broken length of chain off it
    d.ellipse(sc([(cx - 7, 12), (cx + 7, 26)]), outline=IROND, width=lw(3))
    chain(d, [(cx + 6, 12), (cx + 12, 8), (cx + 18, 6), (cx + 24, 8)], 2.4)
    glow(im, [(cx - 24, 70), (cx, 64), (cx + 24, 70)], (110, 230, 170, 120), 10, 5)
    d = ImageDraw.Draw(im)
    for x in (cx - 24, cx, cx + 24): porthole(d, x, 68 if x != cx else 64, 7)
    return im


def top_view():
    rnd = random.Random(4002)
    im = new()
    cx, cy = 112, 112
    tl = new(); td = ImageDraw.Draw(tl)
    for k in range(18):
        a = k * 2 * math.pi / 18 + rnd.uniform(-0.08, 0.08)
        pts = [(cx + math.cos(a + t * 0.25) * (54 + t * 50), cy + math.sin(a + t * 0.25) * (54 + t * 50)) for t in [j / 6 for j in range(7)]]
        tentacle(td, pts, 2.2, JELLYD)
    im.alpha_composite(tl)
    d = ImageDraw.Draw(im)
    chain(d, [(cx - 50 - k * 5, cy + 30 + k * 4) for k in range(10)])
    d.line(sc(spline([(cx + 40, cy - 40), (cx + 70, cy - 60), (cx + 90, cy - 50), (cx + 104, cy - 70)], 10)), fill=OL, width=lw(4.4))
    d.line(sc(spline([(cx + 40, cy - 40), (cx + 70, cy - 60), (cx + 90, cy - 50), (cx + 104, cy - 70)], 10)), fill=HOSE, width=lw(3))
    fr = new(); fd = ImageDraw.Draw(fr)
    for k in range(28):
        a = k * 2 * math.pi / 28
        fd.ellipse(sc([(cx + math.cos(a) * 58 - 6, cy + math.sin(a) * 58 - 6), (cx + math.cos(a) * 58 + 6, cy + math.sin(a) * 58 + 6)]), fill=JELLY)
    im.alpha_composite(fr)
    dome = [(cx + math.cos(k * math.pi / 40) * 56, cy + math.sin(k * math.pi / 40) * 56) for k in range(80)]
    out = outlined(layer_poly(dome, IRON), 1.4)
    rust_and_verdigris(out, dome, rnd, ((cx - 56, cy - 56), (cx + 56, cy + 56)))
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(cx - 44, cy - 44), (cx + 4, cy + 4)]), fill=IRONL[:3] + (130,))
    out.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(6 * S)), dome))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for r in (22, 38, 54):
        d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), outline=IROND, width=lw(2.2))
        for k in range(int(r * 0.9)):
            a = k * 2 * math.pi / int(r * 0.9)
            x, y = cx + math.cos(a) * r, cy + math.sin(a) * r
            d.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=IRONL)
    pts = [(cx + math.cos(a) * 30, cy + math.sin(a) * 30) for a in (0.5, 2.6, 4.7)]
    glow(im, pts, (110, 230, 170, 120), 9, 5)
    d = ImageDraw.Draw(im)
    for x, y in pts: porthole(d, x, y, 6)
    d.ellipse(sc([(cx - 7, cy - 7), (cx + 7, cy + 7)]), outline=IROND, width=lw(3))
    return im


def clapper_trophy():
    rnd = random.Random(4003)
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(16, 98), (112, 122)]), fill=(0, 0, 0, 130))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # a little oak bell frame: two posts, a headstock, a foot
    d.rectangle(sc([(18, 104), (110, 114)]), fill=OAKD, outline=OL, width=lw(1.2))
    for x in (24, 96):
        d.rectangle(sc([(x, 20), (x + 8, 108)]), fill=OAK, outline=OL, width=lw(1.2))
        d.line(sc([(x + 2, 24), (x + 2, 104)]), fill=(190, 140, 90, 255), width=lw(0.8))
    d.rectangle(sc([(18, 14), (110, 24)]), fill=OAK, outline=OL, width=lw(1.2))
    for k in range(6): d.line(sc([(24 + k * 15, 16), (30 + k * 15, 22)]), fill=OAKD, width=lw(0.8))
    # the clapper on its iron strap: a great knot of bronze-green flesh, cured hard
    d.line(sc([(64, 24), (64, 44)]), fill=OL, width=lw(4)); d.line(sc([(64, 24), (64, 44)]), fill=IRON, width=lw(2.4))
    clap = spline([(56, 44), (50, 64), (52, 84), (64, 96), (76, 84), (78, 64), (72, 44)], 10)
    d.polygon(sc(clap), fill=CLAP, outline=OL)
    for _ in range(30):
        x, y = rnd.uniform(52, 76), rnd.uniform(48, 92)
        r = rnd.uniform(1, 2.6)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([CLAPD, (150, 176, 100, 255), VERDL]))
    d.arc(sc([(54, 50), (68, 90)]), 120, 240, fill=(170, 200, 130, 255), width=lw(1.4))
    # a short bell rope off the headstock, and the brass plate on the foot
    d.line(sc(spline([(90, 24), (88, 50), (92, 70)], 6)), fill=(200, 180, 130, 255), width=lw(2))
    d.ellipse(sc([(88, 68), (96, 78)]), fill=(170, 60, 50, 255), outline=OL)
    d.rounded_rectangle(sc([(48, 106), (80, 112)]), radius=1 * S, fill=(236, 210, 140, 255), outline=OL)
    return im.resize((256, 256), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def nabe():
    rnd = random.Random(4004)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 16), (124, 124)]), fill=(20, 16, 14, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(8, 12), (120, 120)]), fill=IROND, outline=OL, width=lw(1.6))            # the iron pot, a bell's mouth from above, riveted
    for k in range(24):
        a = k * 2 * math.pi / 24
        d.ellipse(sc([(64 + math.cos(a) * 52 - 1.2, 66 + math.sin(a) * 52 - 1.2), (64 + math.cos(a) * 52 + 1.2, 66 + math.sin(a) * 52 + 1.2)]), fill=IRONL)
    d.ellipse(sc([(16, 20), (112, 112)]), fill=(196, 150, 96, 255))                         # the broth
    for _ in range(8):                                                                     # tofu
        x, y = rnd.uniform(28, 96), rnd.uniform(34, 98)
        d.rectangle(sc([(x - 6, y - 5), (x + 6, y + 5)]), fill=(244, 238, 222, 255), outline=(170, 160, 140, 255))
    for _ in range(7):                                                                     # the bell's flesh, pale and frilled
        x, y = rnd.uniform(28, 96), rnd.uniform(34, 98)
        d.chord(sc([(x - 9, y - 7), (x + 9, y + 7)]), 180, 360, fill=(226, 210, 236, 255), outline=(150, 130, 170, 255))
        for k in range(4): d.line(sc([(x - 7 + k * 4.5, y), (x - 7 + k * 4.5, y + 4)]), fill=(200, 180, 210, 255), width=lw(1))
    for _ in range(6):                                                                     # greens
        x, y = rnd.uniform(28, 96), rnd.uniform(34, 98)
        d.ellipse(sc([(x - 7, y - 3), (x + 7, y + 3)]), fill=(70, 130, 60, 255), outline=(40, 80, 34, 255))
    d.ellipse(sc([(56, 58), (72, 74)]), fill=(150, 176, 100, 255), outline=OL)              # a disc of the clapper in the middle
    d.ellipse(sc([(60, 62), (68, 70)]), fill=CLAPD)
    for k in range(3): d.arc(sc([(40 + k * 12, 8 - k * 2), (52 + k * 12, 20 - k * 2)]), 180, 360, fill=(240, 240, 240, 150), width=lw(1.2))   # steam
    dsave(im, 'SignatureKnell')


def kurage():
    rnd = random.Random(4005)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(10, 16), (122, 124)]), fill=(20, 20, 30, 100))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(8, 12), (120, 120)]), fill=(196, 150, 70, 255), outline=OL, width=lw(1.6))   # a bronze bowl, rung like a bell
    for r in (52, 44): d.ellipse(sc([(64 - r, 66 - r), (64 + r, 66 + r)]), outline=(140, 100, 40, 255), width=lw(1))
    d.ellipse(sc([(22, 26), (106, 108)]), fill=(90, 50, 30, 255))                           # ponzu at the bottom
    l = dnew(); ld = ImageDraw.Draw(l)
    for _ in range(90):                                                                    # crisp strips of the raw bell, piled
        x, y = rnd.uniform(34, 94), rnd.uniform(38, 96)
        if (x - 64) ** 2 + (y - 67) ** 2 > 34 ** 2: continue
        a = rnd.uniform(0, math.pi); L = rnd.uniform(8, 16)
        ld.line(sc([(x - math.cos(a) * L / 2, y - math.sin(a) * L / 2), (x + math.cos(a) * L / 2, y + math.sin(a) * L / 2)]), fill=(232, 222, 240, rnd.randint(180, 240)), width=lw(rnd.uniform(1.6, 2.6)))
    im.alpha_composite(l)
    d = ImageDraw.Draw(im)
    for _ in range(30):
        x, y = rnd.uniform(36, 92), rnd.uniform(40, 94)
        d.ellipse(sc([(x - 0.9, y - 0.6), (x + 0.9, y + 0.6)]), fill=(250, 244, 220, 255))
    for k in range(5): d.line(sc([(60 + k * 2, 50), (58 + k * 3, 58)]), fill=(90, 160, 70, 255), width=lw(1.2))   # spring onion
    d.ellipse(sc([(98, 98), (110, 110)]), fill=(250, 220, 90, 255), outline=OL)             # a wedge of yuzu
    dsave(im, 'SignatureKnellKurage')


if __name__ == '__main__' or True:
    save_all('Fish_Pit_Knell', side_view(), top_view())
    clapper_trophy().save(os.path.join(T, 'Cesspit', 'PitKnellClapper.png'))
    nabe()
    kurage()
    print('ok')
