# Round 596 of the perfect cesspit: the fallen stars' melt glass, sawn star-iron, collectors' flags and star-watcher's
# chairs (PitPlacesH.cs, the end of StarfallLayout).
#   MeltGlass          a puddle of black glass, smooth, bubbled, threads of silver dust frozen in it, a faint blue light deep in
#   SawnStarIron       a hog-sized lump of star-iron on a timber trestle, sawn through, the cut face polished and etched with
#                      the crossed lattice of star-iron, the saw left in a second cut
#   FindFlags          a little wire flag in the dust, red cloth, a number inked on it, beside a small black tektite
#   StarWatchersChair  a canvas deckchair tipped right back, seen from above, blanket over an arm, notebook on the seat, flask
#   128x128 each, drawn at 4x and brought down.
#   python art_starfall596.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_dark574.py')).read()
exec(src[src.index("import sys"):src.index("def chalkline(")])
from PIL import ImageChops

IRON, IROND, IRONL = (120, 116, 112, 255), (62, 58, 56, 255), (196, 194, 190, 255)
RUST = (138, 80, 46, 255)
WOOD, WOODD, WOODL = (132, 92, 54, 255), (82, 54, 30, 255), (176, 132, 86, 255)


def blobp(cx, cy, rx, ry, rnd, n=28, j=0.12):
    return [(cx + rx * (1 + rnd.uniform(-j, j)) * math.cos(2 * math.pi * k / n), cy + ry * (1 + rnd.uniform(-j, j)) * math.sin(2 * math.pi * k / n)) for k in range(n)]


def smooth(pts, k=2):
    for _ in range(k):
        q = []
        for i in range(len(pts)):
            a, b = pts[i], pts[(i + 1) % len(pts)]
            q.append((a[0] * 0.75 + b[0] * 0.25, a[1] * 0.75 + b[1] * 0.25)); q.append((a[0] * 0.25 + b[0] * 0.75, a[1] * 0.25 + b[1] * 0.75))
        pts = q
    return pts


def melt():
    rnd = random.Random(5961)
    im = new()
    body = smooth(blobp(64, 66, 50, 38, rnd, 14, 0.22), 3)
    g = new(); ImageDraw.Draw(g).polygon(sc(body), fill=(120, 140, 255, 90))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(5 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=(14, 16, 24, 255), outline=OL)
    inner = smooth(blobp(64, 66, 40, 29, rnd, 12, 0.2), 3)
    d.polygon(sc(inner), fill=(24, 28, 40, 255))
    # the light caught deep in it
    g = new(); ImageDraw.Draw(g).ellipse(sc([(44, 52), (86, 80)]), fill=(110, 140, 255, 120))
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).polygon(sc(inner), fill=255)
    g = g.filter(ImageFilter.GaussianBlur(6 * S)); g.putalpha(ImageChops.multiply(g.split()[3], m)); im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    # threads of silver dust frozen in it, flow lines
    for k in range(6):
        y0 = 48 + k * 6
        ps = [(22 + t * 8, y0 + 4 * math.sin(t * 0.7 + k)) for t in range(11)]
        g = new(); ImageDraw.Draw(g).line(sc(ps), fill=(200, 206, 230, 150), width=lw(0.8))
        g.putalpha(ImageChops.multiply(g.split()[3], m)); im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    # bubbles, and the lit gloss
    for _ in range(14):
        x, y, r = rnd.uniform(30, 98), rnd.uniform(42, 90), rnd.uniform(1.2, 3.2)
        if (x - 64) ** 2 / 40 ** 2 + (y - 66) ** 2 / 28 ** 2 > 1: continue
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=(150, 160, 190, 255), width=lw(0.7))
        d.ellipse(sc([(x - r * 0.6, y - r * 0.6), (x - r * 0.1, y - r * 0.1)]), fill=(230, 236, 255, 220))
    d.arc(sc([(26, 34), (90, 80)]), 200, 260, fill=(220, 226, 255, 255), width=lw(2.2))
    d.arc(sc([(32, 40), (84, 76)]), 205, 235, fill=(255, 255, 255, 255), width=lw(1.0))
    # silver dust lapping the edge
    for _ in range(40):
        a = rnd.uniform(0, 2 * math.pi)
        x, y = 64 + math.cos(a) * rnd.uniform(48, 56), 66 + math.sin(a) * rnd.uniform(36, 42)
        d.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=(186, 190, 200, 255))
    return im


def sawn():
    rnd = random.Random(5962)
    im = new()
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(10, 86), (122, 120)]), fill=(10, 10, 14, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # the trestle: two A-frames and a plank, seen a little from above and in front
    for x in (24, 104):
        d.polygon(sc([(x - 10, 112), (x - 6, 112), (x + 1, 82), (x - 1, 82)]), fill=WOODD, outline=OL)
        d.polygon(sc([(x + 10, 112), (x + 6, 112), (x - 1, 82), (x + 1, 82)]), fill=WOOD, outline=OL)
    d.rectangle(sc([(12, 80), (116, 90)]), fill=WOOD, outline=OL)
    d.line(sc([(14, 83), (114, 83)]), fill=WOODL, width=lw(1.0))
    # the far half of the stone: lumpy, black-brown, pitted with thumbprints
    back = smooth([(18, 80), (16, 56), (30, 30), (52, 22), (62, 24), (62, 80)], 2)
    d.polygon(sc(back), fill=IROND, outline=OL)
    for _ in range(12):
        x, y, r = rnd.uniform(22, 58), rnd.uniform(30, 76), rnd.uniform(2.5, 5)
        d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=(46, 40, 38, 255))
        d.arc(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), 200, 320, fill=RUST, width=lw(0.8))
    # the near half, slid apart along the cut, its cut face toward us: bright etched metal with the lattice in it
    face = [(66, 82), (66, 26), (88, 20), (106, 30), (114, 56), (110, 82)]
    face = smooth(face, 2)
    d.polygon(sc(face), fill=IRONL, outline=OL, width=lw(1.4))
    g = new(); gd = ImageDraw.Draw(g)
    for ang, col in ((30, (110, 110, 112, 255)), (-30, (124, 124, 126, 255)), (90, (150, 150, 150, 255))):
        a = math.radians(ang)
        dx, dy = math.cos(a), math.sin(a)
        for k in range(-10, 11):
            ox, oy = 88 + -dy * k * 9, 52 + dx * k * 9
            w = 1.8 if k % 2 else 3.0
            gd.line(sc([(ox - dx * 60, oy - dy * 60), (ox + dx * 60, oy + dy * 60)]), fill=col, width=lw(w))
    for _ in range(8):   # the bright plessite between
        x, y = rnd.uniform(70, 110), rnd.uniform(26, 80)
        gd.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=(232, 232, 228, 255))
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).polygon(sc(face), fill=255)
    g.putalpha(ImageChops.multiply(g.split()[3], m)); im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    d.polygon(sc(face), outline=OL)
    d.arc(sc([(72, 26), (108, 60)]), 200, 260, fill=(255, 255, 255, 200), width=lw(1.4))
    # the rind round the cut face, and a crack of rust
    d.line(sc(face[:len(face) // 2]), fill=IROND, width=lw(2.2))
    # the saw, its blade in a second cut in the far half, the handle sticking up
    d.polygon(sc([(30, 34), (48, 30), (50, 40), (32, 44)]), fill=(70, 70, 76, 255), outline=OL)
    d.polygon(sc([(48, 30), (60, 8), (68, 12), (56, 36)]), fill=(196, 200, 206, 255), outline=OL)
    for k in range(6): d.line(sc([(50 + k * 1.6, 28 - k * 3.2), (53 + k * 1.6, 29 - k * 3.2)]), fill=(120, 120, 126, 255), width=lw(0.6))
    d.rounded_rectangle(sc([(58, 4), (76, 14)]), radius=3 * S, fill=WOOD, outline=OL)
    d.rounded_rectangle(sc([(62, 7), (72, 11)]), radius=1 * S, fill=(40, 26, 14, 255))
    # filings on the plank
    for _ in range(20):
        x, y = rnd.uniform(56, 72), rnd.uniform(82, 90)
        d.ellipse(sc([(x - 0.8, y - 0.6), (x + 0.8, y + 0.6)]), fill=IRONL)
    return im


def flags():
    rnd = random.Random(5963)
    im = new()
    # the dust and a small black tektite, a teardrop
    g = new(); ImageDraw.Draw(g).ellipse(sc([(24, 70), (104, 112)]), fill=(170, 174, 186, 120))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(5 * S)))
    d = ImageDraw.Draw(im)
    tk = [(36, 90), (44, 82), (56, 80), (64, 86), (60, 94), (46, 96)]
    d.polygon(sc(smooth(tk, 2)), fill=(20, 18, 22, 255), outline=OL)
    for k in range(4): d.arc(sc([(40 + k * 3, 84), (58 + k * 2, 96)]), 200, 300, fill=(70, 66, 74, 255), width=lw(0.7))
    d.ellipse(sc([(42, 84), (48, 87)]), fill=(150, 150, 170, 220))
    # the pin: steel wire stuck in the dust, slightly leaning
    px, py = 82, 100
    d.ellipse(sc([(px - 4, py - 1.5), (px + 4, py + 2.5)]), fill=(90, 90, 100, 140))
    d.line(sc([(px, py), (px - 4, 22)]), fill=OL, width=lw(2.8))
    d.line(sc([(px, py), (px - 4, 22)]), fill=(200, 204, 210, 255), width=lw(1.4))
    # the flag: red cloth, a little rippled, with a number
    fl = [(px - 4, 22), (px + 30, 26), (px + 26, 34), (px + 32, 42), (px - 3, 44)]
    d.polygon(sc(fl), fill=(206, 50, 40, 255), outline=OL)
    d.line(sc([(px - 2, 30), (px + 24, 33)]), fill=(232, 90, 70, 255), width=lw(1.0))
    # the inked number and the north arrow
    for k, x in enumerate((px + 2, px + 8, px + 14)):
        d.line(sc([(x, 30), (x + 1, 40)]), fill=(30, 20, 20, 255), width=lw(1.1))
        d.arc(sc([(x - 1, 30), (x + 4, 35)]), 270 if k % 2 else 180, 90 if k % 2 else 360, fill=(30, 20, 20, 255), width=lw(1.0))
    d.line(sc([(px + 21, 41), (px + 21, 31)]), fill=(30, 20, 20, 255), width=lw(1.0))
    d.polygon(sc([(px + 21, 29), (px + 19, 33), (px + 23, 33)]), fill=(30, 20, 20, 255))
    return im


def chair():
    rnd = random.Random(5964)
    im = new()
    sh = new(); ImageDraw.Draw(sh).polygon(sc([(30, 24), (100, 24), (108, 112), (22, 112)]), fill=(10, 10, 14, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(4 * S)))
    d = ImageDraw.Draw(im)
    # the frame, seen from above: two long side rails and the cross bars, the back tipped right down
    for x0, x1 in ((32, 26), (96, 102)):
        d.line(sc([(x0, 16), (x1, 112)]), fill=OL, width=lw(5.4))
        d.line(sc([(x0, 16), (x1, 112)]), fill=WOOD, width=lw(3.4))
    for y in (16, 64, 112):
        d.line(sc([(30, y), (98, y)]), fill=OL, width=lw(4.6)); d.line(sc([(30, y), (98, y)]), fill=WOODL, width=lw(2.6))
    # the canvas, striped, sagging
    cv = [(34, 18), (94, 18), (98, 108), (30, 108)]
    d.polygon(sc(cv), fill=(220, 210, 180, 255), outline=OL)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(5):
        x = 38 + k * 12
        gd.polygon(sc([(x, 18), (x + 6, 18), (x + 6 + k * 0.4, 108), (x + k * 0.4, 108)]), fill=(60, 110, 150, 255))
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).polygon(sc(cv), fill=255)
    g.putalpha(ImageChops.multiply(g.split()[3], m)); im.alpha_composite(g)
    shade = new(); ImageDraw.Draw(shade).ellipse(sc([(36, 50), (94, 90)]), fill=(20, 20, 30, 70))
    shade = shade.filter(ImageFilter.GaussianBlur(6 * S)); shade.putalpha(ImageChops.multiply(shade.split()[3], m)); im.alpha_composite(shade)
    d = ImageDraw.Draw(im)
    d.polygon(sc(cv), outline=OL)
    # the blanket folded over the left rail, plaid
    bl = [(18, 40), (40, 38), (42, 72), (20, 74)]
    d.polygon(sc(bl), fill=(130, 44, 44, 255), outline=OL)
    for y in (46, 56, 66): d.line(sc([(19, y), (41, y - 1)]), fill=(200, 170, 80, 255), width=lw(1.0))
    for x in (26, 34): d.line(sc([(x, 39), (x + 1, 73)]), fill=(80, 24, 24, 255), width=lw(1.0))
    # the notebook open on the seat, columns of times and little stars
    nb = [(54, 74), (88, 72), (90, 96), (56, 98)]
    d.polygon(sc(nb), fill=(240, 234, 214, 255), outline=OL)
    d.line(sc([(72, 73), (73, 97)]), fill=(170, 160, 140, 255), width=lw(0.9))
    for k in range(6):
        y = 77 + k * 3.4
        d.line(sc([(58, y), (68, y)]), fill=(60, 60, 90, 255), width=lw(0.6))
        d.line(sc([(76, y - 0.2), (84, y - 0.2)]), fill=(60, 60, 90, 255), width=lw(0.6))
        if k % 2 == 0 and k < 5:
            sx, sy = 70, y
            d.polygon(sc([(sx, sy - 1.4), (sx + 0.5, sy - 0.3), (sx + 1.5, sy), (sx + 0.5, sy + 0.4), (sx, sy + 1.4), (sx - 0.5, sy + 0.4), (sx - 1.5, sy), (sx - 0.5, sy - 0.3)]), fill=(200, 160, 40, 255))
    # the flask in the dust beside it
    d.ellipse(sc([(104, 86), (118, 100)]), fill=(150, 150, 156, 255), outline=OL)
    d.ellipse(sc([(108, 90), (114, 96)]), fill=(70, 70, 76, 255), outline=OL)
    d.arc(sc([(105, 87), (117, 99)]), 200, 260, fill=(230, 230, 236, 255), width=lw(1.0))
    return im


save(melt(), 'MeltGlass')
save(sawn(), 'SawnStarIron')
save(flags(), 'FindFlags')
save(chair(), 'StarWatchersChair')
