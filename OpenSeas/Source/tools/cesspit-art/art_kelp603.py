# Round 603 of the perfect cesspit: the kelp cathedral's wild kelp (PitPlacesG.cs, the end of KelpLayout).
#   OtterAnvils  from above: a flat grey stone worn smooth with a pit in the middle, ringed by a drift of cracked shells:
#                purple urchin tests in halves, abalone turned up pearly, crab claws, mussel halves
#   SeaHareEggs  from above: a tangle of thin yellow-orange string in loops and knots over a fallen brown frond
#   Sunflecks    from above: a pool of dappled light, bright quivering scraps on the kelp bed, soft gold, mostly clear
#   128x128 each, drawn at 4x and brought down.
#   python art_kelp603.py Textures/OpenSeas/Cesspit/Features
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_dark574.py')).read()
exec(src[src.index("import sys"):src.index("def chalkline(")])
from PIL import ImageChops


def blobpts(cx, cy, rx, ry, n, rnd, j=0.18):
    return [(cx + math.cos(a) * rx * (1 + rnd.uniform(-j, j)), cy + math.sin(a) * ry * (1 + rnd.uniform(-j, j)))
            for a in [k * 2 * math.pi / n for k in range(n)]]


def otter_anvils():
    rnd = random.Random(6031)
    im = new()
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(22, 40), (110, 104)]), fill=(10, 14, 12, 90))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(4 * S)))
    d = ImageDraw.Draw(im)
    # the drift of shells round it first
    for _ in range(70):
        a = rnd.uniform(0, 2 * math.pi); r = rnd.uniform(26, 46)
        x, y = 64 + math.cos(a) * r, 66 + math.sin(a) * r * 0.78
        kind = rnd.random()
        if kind < 0.35:      # a half urchin test, purple, dotted
            rr = rnd.uniform(3.4, 5.2)
            d.chord(sc([(x - rr, y - rr), (x + rr, y + rr)]), rnd.uniform(0, 360), 0, fill=(130, 60, 120, 255), outline=OL)
            d.chord(sc([(x - rr, y - rr), (x + rr, y + rr)]), 0, 180, fill=(170, 100, 160, 255), outline=OL)
            for k in range(4): d.ellipse(sc([(x - rr * 0.6 + k * rr * 0.4 - 0.5, y + rr * 0.2), (x - rr * 0.6 + k * rr * 0.4 + 0.5, y + rr * 0.2 + 1)]), fill=(230, 200, 230, 255))
        elif kind < 0.6:     # an abalone turned up, pearly
            rr = rnd.uniform(4, 6.5)
            d.polygon(sc(blobpts(x, y, rr, rr * 0.7, 10, rnd, 0.1)), fill=(200, 210, 220, 255), outline=OL)
            d.polygon(sc(blobpts(x, y, rr * 0.7, rr * 0.48, 10, rnd, 0.1)), fill=(170, 220, 210, 255))
            d.arc(sc([(x - rr * 0.6, y - rr * 0.4), (x + rr * 0.3, y + rr * 0.3)]), 180, 300, fill=(240, 200, 240, 255), width=lw(0.8))
        elif kind < 0.8:     # a mussel half, blue-black
            rr = rnd.uniform(3, 5)
            ang = rnd.uniform(0, math.pi)
            pts = [(x + math.cos(ang) * rr, y + math.sin(ang) * rr), (x + math.cos(ang + 2.6) * rr * 0.5, y + math.sin(ang + 2.6) * rr * 0.5),
                   (x - math.cos(ang) * rr, y - math.sin(ang) * rr), (x + math.cos(ang - 2.6) * rr * 0.5, y + math.sin(ang - 2.6) * rr * 0.5)]
            d.polygon(sc(pts), fill=(40, 44, 70, 255), outline=OL)
        else:                # a crab claw, red-orange
            rr = rnd.uniform(3, 4.6)
            d.polygon(sc(blobpts(x, y, rr, rr * 0.6, 8, rnd, 0.1)), fill=(214, 100, 60, 255), outline=OL)
            d.line(sc([(x + rr * 0.6, y), (x + rr * 1.6, y - rr * 0.5)]), fill=OL, width=lw(1.6))
            d.line(sc([(x + rr * 0.6, y), (x + rr * 1.6, y + rr * 0.3)]), fill=OL, width=lw(1.6))
    # the stone: flat, grey, worn smooth, a pit in the middle
    d.polygon(sc(blobpts(64, 64, 30, 22, 16, rnd, 0.1)), fill=(120, 124, 120, 255), outline=OL)
    d.polygon(sc(blobpts(62, 61, 25, 17, 16, rnd, 0.08)), fill=(150, 154, 148, 255))
    d.ellipse(sc([(56, 58), (70, 68)]), fill=(96, 100, 96, 255), outline=(80, 84, 80, 255))
    d.ellipse(sc([(58, 60), (66, 64)]), fill=(80, 84, 80, 255))
    for _ in range(14):   # shell chips stuck on the stone
        x, y = rnd.uniform(44, 84), rnd.uniform(50, 76)
        d.ellipse(sc([(x - 0.8, y - 0.6), (x + 0.8, y + 0.6)]), fill=rnd.choice([(230, 220, 240, 255), (170, 100, 160, 255)]))
    d.arc(sc([(40, 44), (80, 74)]), 200, 280, fill=(196, 200, 194, 255), width=lw(1.6))
    return im


def sea_hare_eggs():
    rnd = random.Random(6032)
    im = new()
    d = ImageDraw.Draw(im)
    # a fallen frond under it, brown, ruffled
    pts = []
    for i in range(30):
        t = i / 29.0
        pts.append((14 + t * 100, 70 + math.sin(t * 3.0) * 10))
    top = [(x, y - 13 * math.sin(math.pi * min(1, (x - 14) / 100 + 0.08)) + math.sin(i * 1.9) * 1.6) for i, (x, y) in enumerate(pts)]
    bot = [(x, y + 13 * math.sin(math.pi * min(1, (x - 14) / 100 + 0.08)) + math.cos(i * 1.7) * 1.6) for i, (x, y) in enumerate(pts)]
    d.polygon(sc(top + bot[::-1]), fill=(118, 84, 40, 255), outline=OL)
    d.line(sc(pts), fill=(160, 120, 60, 255), width=lw(1.4))
    # the egg strings: one long thread in loops and knots
    x, y = 40, 60
    a = 0.0
    path = [(x, y)]
    for i in range(420):
        a += rnd.uniform(-0.55, 0.55) + 0.12 * math.sin(i * 0.17)
        x += math.cos(a) * 1.2; y += math.sin(a) * 1.2
        # keep it in a skein about the middle
        dx, dy = x - 64, y - 66
        if dx * dx / 34 ** 2 + dy * dy / 26 ** 2 > 1: a += math.pi * 0.6
        path.append((x, y))
    d.line(sc(path), fill=(150, 90, 20, 255), width=lw(2.6))
    d.line(sc(path), fill=(246, 180, 50, 255), width=lw(1.6))
    for i in range(0, len(path), 6):
        px, py = path[i]
        d.ellipse(sc([(px - 0.5, py - 0.5), (px + 0.5, py + 0.5)]), fill=(255, 230, 140, 255))
    return im


def sunflecks():
    rnd = random.Random(6033)
    im = new()
    # the pool, very soft
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(14, 22), (114, 106)]), fill=(255, 236, 160, 70))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(8 * S)))
    # the scraps of light: soft bright dapples, thickest and brightest in the middle, a few hot specks among them
    g = new(); gd = ImageDraw.Draw(g)
    for _ in range(46):
        cx, cy = rnd.uniform(18, 110), rnd.uniform(24, 104)
        f = 1 - min(1, ((cx - 64) / 50) ** 2 + ((cy - 64) / 42) ** 2)
        if f <= 0: continue
        gd.polygon(sc(blobpts(cx, cy, rnd.uniform(3, 7), rnd.uniform(2.4, 5), 9, rnd, 0.3)), fill=(255, 246, 190, int(50 + 150 * f)))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(1.6 * S)))
    g = new(); gd = ImageDraw.Draw(g)
    for _ in range(18):
        cx, cy = rnd.uniform(34, 94), rnd.uniform(38, 90)
        gd.ellipse(sc([(cx - 1.4, cy - 1), (cx + 1.4, cy + 1)]), fill=(255, 255, 236, 220))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(0.5 * S)))
    return im


save(otter_anvils(), 'OtterAnvils')
save(sea_hare_eggs(), 'SeaHareEggs')
save(sunflecks(), 'Sunflecks')
