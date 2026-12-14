# The Wreck-Borer, the ship graveyard's leviathan (PitLeviathans.cs, WreckBorer).
#   Fish_Pit_WreckBorer   a shipworm as long as a ship: a pale, translucent, ringed body with the dark line of its gut
#                         full of sawdust showing through, and on its head two shell-blades, white, ridged like files in
#                         rows and edged like ploughshares, the pink sucker-foot between them; at the tail two feathery
#                         pallets and the short siphons; flecks of chalk from its tube on it
#   FishAnimal/Fish_Pit_WreckBorer_{east,north,south}.png 224x224   Cesspit/Fish/Fish_Pit_WreckBorer.png 128x128
#   Cesspit/PitBorerBlades.png 128x128: the two shell-blades set back to back in a block of old ship's oak with wormholes
#   Cesspit/PitBorerTube.png 128x128: a stub of chalky white tube, ringed, wet, cracking, dark inside
#   python art_wreckborer.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
W = 224
OL = (14, 12, 12, 255)
BODY, BODY2, GUT = (226, 202, 194, 255), (186, 156, 152, 255), (110, 84, 56, 255)
SHELL, SHELL2, SHELL3 = (244, 240, 226, 255), (196, 188, 168, 255), (150, 140, 120, 255)
FOOT, CHALK = (232, 150, 150, 255), (236, 234, 222, 255)
OAK, OAK2 = (112, 80, 52, 255), (76, 52, 32, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(w=W): return Image.new('RGBA', (w * S, w * S), (0, 0, 0, 0))


def outlined(im, w=1.6):
    a = im.split()[3].point(lambda v: 255 if v > 40 else 0)
    k = int(w * S) * 2 + 1
    out = Image.new('RGBA', im.size, OL)
    out.putalpha(a.filter(ImageFilter.MaxFilter(k)))
    out.alpha_composite(im)
    return out


def fit(im, pad=6):
    x0, y0, x1, y1 = im.getbbox()
    side = max(x1 - x0, y1 - y0) + pad * 2 * S
    out = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    out.alpha_composite(im.crop((x0, y0, x1, y1)), ((side - (x1 - x0)) // 2, (side - (y1 - y0)) // 2))
    return out.resize((W * S, W * S), Image.LANCZOS)


def mask_of(pts, w=W):
    m = Image.new('L', (w * S, w * S), 0)
    ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    return m


def within(im, layer):
    layer.putalpha(ImageChops.multiply(layer.split()[3], im.split()[3]))
    im.alpha_composite(layer)


def curve(p0, p1, p2, n=24):
    return [((1 - t) ** 2 * p0[0] + 2 * (1 - t) * t * p1[0] + t * t * p2[0], (1 - t) ** 2 * p0[1] + 2 * (1 - t) * t * p1[1] + t * t * p2[1])
            for t in [i / n for i in range(n + 1)]]


def tube(spine, widths):
    top, bot = [], []
    for i in range(len(spine)):
        x0, y0 = spine[max(0, i - 1)]; x1, y1 = spine[min(len(spine) - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        top.append((spine[i][0] - nx * widths[i] / 2, spine[i][1] - ny * widths[i] / 2))
        bot.append((spine[i][0] + nx * widths[i] / 2, spine[i][1] + ny * widths[i] / 2))
    return top, bot


def spline(pts, n=8):
    p = [pts[0]] + pts + [pts[-1]]
    out = []
    for i in range(1, len(p) - 2):
        p0, p1, p2, p3 = p[i - 1], p[i], p[i + 1], p[i + 2]
        for k in range(n):
            t = k / n
            out.append(tuple(0.5 * (2 * p1[j] + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t * t
                                    + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t ** 3) for j in range(2)))
    out.append(pts[-1])
    return out


def worm(im, spine_pts, wfun, rnd):
    # the long ringed body: translucent, the gut showing through as a dark line, rings across it
    spine = spline(spine_pts, 10)
    n = len(spine)
    widths = [wfun(i / (n - 1)) for i in range(n)]
    top, bot = tube(spine, widths)
    body = top + bot[::-1]
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=BODY)
    layer = new(); g = ImageDraw.Draw(layer)
    g.line(sc([(x, y + w * 0.22) for (x, y), w in zip(spine, widths)]), fill=BODY2[:3] + (220,), width=int(7 * S))
    within(im, layer.filter(ImageFilter.GaussianBlur(4 * S)))
    gut = new(); g = ImageDraw.Draw(gut)
    g.line(sc([(x, y + w * 0.05) for (x, y), w in zip(spine, widths)][3:-3]), fill=GUT[:3] + (170,), width=int(4.5 * S))
    within(im, gut.filter(ImageFilter.GaussianBlur(1.6 * S)))
    hl = new(); g = ImageDraw.Draw(hl)
    g.line(sc([(x, y - w * 0.28) for (x, y), w in zip(spine, widths)]), fill=(255, 250, 246, 200), width=int(2.6 * S))
    within(im, hl.filter(ImageFilter.GaussianBlur(1.2 * S)))
    rings = new(); g = ImageDraw.Draw(rings)
    for i in range(4, n - 4, 3):
        g.line(sc([top[i], bot[i]]), fill=(150, 120, 116, 150), width=int(1.0 * S))
    within(im, rings)
    ch = new(); g = ImageDraw.Draw(ch)
    for _ in range(14):
        i = rnd.randrange(4, n - 4)
        x, y = spine[i]; w = widths[i]
        y += rnd.uniform(-w * 0.4, w * 0.4)
        r = rnd.uniform(0.8, 2.0)
        g.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=CHALK)
    within(im, ch)
    return spine, widths, top, bot


def blade(im, cx, cy, rx, ry, rot, col, dark=False):
    # one shell-blade: a rounded wedge, ridged in rows of file-teeth, the front edge a ploughshare
    pts = []
    for k in range(60):
        a = math.pi * (-0.5 + k / 59.0)
        r = 1.0 - 0.18 * (math.cos(a) ** 6)
        x, y = rx * math.cos(a) * r, ry * math.sin(a)
        x -= rx * 0.55
        pts.append((x, y))
    pts += [(-rx * 0.85, ry * 0.4), (-rx * 0.9, 0), (-rx * 0.85, -ry * 0.4)]
    ca, sa = math.cos(rot), math.sin(rot)
    P = [(cx + x * ca - y * sa, cy + x * sa + y * ca) for (x, y) in pts]
    d = ImageDraw.Draw(im)
    d.polygon(sc(P), fill=col, outline=OL)
    lay = new(); g = ImageDraw.Draw(lay)
    for k in range(1, 6):
        f = k / 6.0
        arc = [(cx + (x * f + (1 - f) * -rx * 0.6) * ca - y * f * sa, cy + (x * f + (1 - f) * -rx * 0.6) * sa + y * f * ca) for (x, y) in pts[:60]]
        g.line(sc(arc), fill=SHELL3[:3] + (200,), width=int(1.0 * S))
        for (x, y) in arc[2::4]:
            g.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(120, 110, 96, 210))
    if dark:
        g.polygon(sc(P), fill=(0, 0, 0, 60))
    mask = mask_of(P)
    lay.putalpha(ImageChops.multiply(lay.split()[3], mask))
    im.alpha_composite(lay)
    # the ploughshare edge
    d = ImageDraw.Draw(im)
    d.line(sc(P[8:52]), fill=(255, 255, 250, 255), width=int(1.4 * S))


def pallets(im, base, ang, length):
    # the two feathery pallets at the tail: stacked cones
    d = ImageDraw.Draw(im)
    for off in (-5, 5):
        ca, sa = math.cos(ang), math.sin(ang)
        bx, by = base[0] - sa * off * 0.8, base[1] + ca * off * 0.8
        stalk_end = (bx + ca * length * 0.3, by + sa * length * 0.3)
        d.line(sc([(bx, by), stalk_end]), fill=OL, width=int(3.4 * S))
        d.line(sc([(bx, by), stalk_end]), fill=SHELL2, width=int(1.8 * S))
        for k in range(5):
            t = 0.3 + 0.7 * k / 4
            x, y = bx + ca * length * t, by + sa * length * t
            w = 5.5 - k * 0.5
            cone = [(x - sa * w, y + ca * w), (x + ca * 5, y + sa * 5), (x + sa * w, y - ca * w)]
            d.polygon(sc(cone), fill=SHELL, outline=OL)


def side():
    rnd = random.Random(5)
    im = new()
    pallets(im, (22, 124), math.pi + 0.15, 20)
    d = ImageDraw.Draw(im)
    # the siphons
    for (dy, l) in ((-4, 12), (5, 9)):
        d.line(sc([(24, 122 + dy), (14, 118 + dy * 1.6)]), fill=OL, width=int(4.4 * S))
        d.line(sc([(24, 122 + dy), (14, 118 + dy * 1.6)]), fill=BODY2, width=int(2.6 * S))
    pts = [(24, 122), (50, 112), (80, 118), (110, 128), (140, 122), (168, 112), (186, 110)]
    worm(im, pts, lambda t: 16 + 22 * t ** 0.8, rnd)
    # the far shell-blade, darker, behind the head
    blade(im, 198, 100, 34, 40, -0.35, SHELL2, True)
    # the sucker-foot between them
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(206, 100), (228, 126)]), fill=FOOT, outline=OL)
    d.ellipse(sc([(211, 106), (223, 120)]), fill=(196, 104, 110, 255))
    # the near blade
    blade(im, 196, 120, 36, 42, 0.25, SHELL)
    return outlined(im, 1.4)


def top():
    rnd = random.Random(6)
    im = new()
    pallets(im, (112, 200), math.pi / 2 + 0.1, 20)
    pts = [(112, 202), (104, 176), (118, 148), (108, 120), (114, 92), (112, 62)]
    worm(im, pts, lambda t: 16 + 22 * t ** 0.8, rnd)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(100, 14), (124, 40)]), fill=FOOT, outline=OL)
    # the two blades either side of the head, spread like a plough
    blade(im, 88, 48, 32, 38, -math.pi / 2 - 0.5, SHELL)
    blade(im, 136, 48, 32, 38, -math.pi / 2 + 0.5, SHELL)
    return outlined(im, 1.4)


def trophy():
    im = new(128)
    d = ImageDraw.Draw(im)
    sh = new(128)
    ImageDraw.Draw(sh).ellipse(sc([(14, 104), (114, 122)]), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(4 * S)))
    d = ImageDraw.Draw(im)
    # the block of old ship's oak, wormholed
    d.polygon(sc([(22, 94), (106, 94), (112, 116), (16, 116)]), fill=OAK, outline=OL)
    d.polygon(sc([(22, 94), (106, 94), (100, 86), (28, 86)]), fill=(138, 100, 66, 255), outline=OL)
    for x in range(26, 108, 9):
        d.line(sc([(x, 97), (x - 2, 114)]), fill=OAK2, width=int(0.8 * S))
    rnd = random.Random(8)
    for _ in range(14):
        x, y = rnd.uniform(24, 104), rnd.uniform(98, 113)
        d.ellipse(sc([(x - 1.3, y - 1.1), (x + 1.3, y + 1.1)]), fill=(30, 20, 12, 255))
    # the two blades back to back, standing up out of the oak
    tmp = new();
    bl = Image.new('RGBA', (W * S, W * S), (0, 0, 0, 0))
    blade(bl, 112 - 20, 96, 34, 40, -math.pi / 2 + 0.2, SHELL)
    blade(bl, 112 + 20, 96, 34, 40, -math.pi / 2 - 0.2, SHELL2)
    blade(bl, 112 - 20, 96, 34, 40, -math.pi / 2 + 0.2, SHELL)
    bl = bl.crop((40 * S, 30 * S, 184 * S, 140 * S)).resize((int(104 * S), int(80 * S)), Image.LANCZOS)
    im.alpha_composite(bl, (int(12 * S), int(26 * S)))
    d = ImageDraw.Draw(im)
    # splinters caught in the ridges
    for (x0, y0, x1, y1) in ((40, 62, 46, 56), (80, 66, 88, 70), (58, 52, 63, 47)):
        d.line(sc([(x0, y0), (x1, y1)]), fill=OAK2, width=int(1.6 * S))
        d.line(sc([(x0, y0), (x1, y1)]), fill=(170, 130, 86, 255), width=int(0.8 * S))
    return outlined(im, 1.2)


def tube_piece():
    im = new(128)
    sh = new(128)
    ImageDraw.Draw(sh).ellipse(sc([(24, 96), (104, 116)]), fill=(0, 0, 0, 100))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(4 * S)))
    d = ImageDraw.Draw(im)
    # a stubby column of chalk tube seen a little from above
    d.rectangle(sc([(34, 34), (94, 104)]), fill=CHALK)
    d.ellipse(sc([(34, 94), (94, 114)]), fill=CHALK)
    shade = new(128); g = ImageDraw.Draw(shade)
    g.rectangle(sc([(74, 30), (98, 112)]), fill=(150, 146, 130, 140))
    g.rectangle(sc([(30, 30), (44, 112)]), fill=(255, 255, 250, 120))
    within(im, shade.filter(ImageFilter.GaussianBlur(4 * S)))
    d = ImageDraw.Draw(im)
    for y in range(44, 106, 8):
        d.arc(sc([(34, y - 6), (94, y + 6)]), 0, 180, fill=(170, 164, 148, 255), width=int(1.4 * S))
    # wet sheen and cracks
    d.line(sc([(58, 60), (62, 72), (56, 84)]), fill=(120, 116, 104, 255), width=int(1.0 * S))
    d.line(sc([(78, 48), (74, 60)]), fill=(120, 116, 104, 255), width=int(1.0 * S))
    # the open top, dark inside
    d.ellipse(sc([(34, 24), (94, 44)]), fill=(210, 206, 192, 255), outline=OL)
    d.ellipse(sc([(42, 28), (86, 41)]), fill=(40, 34, 30, 255))
    rnd = random.Random(3)
    for _ in range(8):
        x, y = rnd.uniform(26, 102), rnd.uniform(104, 118)
        r = rnd.uniform(1, 2.4)
        d.ellipse(sc([(x - r, y - r * 0.6), (x + r, y + r * 0.6)]), fill=CHALK)
    return outlined(im, 1.2)


e, n = fit(side()), fit(top())
e.resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', 'Fish_Pit_WreckBorer_east.png'))
n.resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', 'Fish_Pit_WreckBorer_north.png'))
n.transpose(Image.FLIP_TOP_BOTTOM).resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', 'Fish_Pit_WreckBorer_south.png'))
e.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cesspit', 'Fish', 'Fish_Pit_WreckBorer.png'))
trophy().resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cesspit', 'PitBorerBlades.png'))
tube_piece().resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cesspit', 'PitBorerTube.png'))
