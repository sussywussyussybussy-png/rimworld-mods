# Plants round 588 (14 Dec): four more drowned places that grew nothing get a plant of their own: bath mint (the drowned
# baths: water mint's square stems and paired, toothed, purple-veined leaves, lilac pom-pom flowers at the tops, on a bed
# of white bath tile), velvet weed (the drowned theatre: a red algae in deep crimson velvet fronds hanging in folds like a
# stage curtain, gold-edged where the light catches it), straw eelgrass (the drowned menagerie: long flat ribbons of
# eelgrass grown up out of old cage straw, gone pale gold at the tips like the straw itself) and lido sea lettuce (the
# drowned lido: bright green ruffled sheets of sea lettuce, thin as tissue, lying over pool tiles with the old lane line
# under them); three growing looks each (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME, 128).
#   python art_plants588.py <OpenSeas Textures>/Cesspit
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_plants552.py')).read()
exec(src[src.index("import sys"):src.index("# ---------------- sucker kelp")])
from PIL import Image, ImageDraw, ImageFilter


def lw(w): return max(1, int(w * S))


def stalk(d, pts, col, w=2.6):
    d.line(sc(pts), fill=OL, width=lw(w + 1.6)); d.line(sc(pts), fill=col, width=lw(w))


def bed(d, col, rnd, specks):
    d.ellipse(sc([(58, 222), (198, 246)]), fill=col, outline=OL)
    for _ in range(18):
        x, y = rnd.uniform(70, 186), rnd.uniform(227, 241)
        d.ellipse(sc([(x - 1, y - 0.8), (x + 1, y + 0.8)]), fill=specks)


def glowdots(im, pts, col, r, blur, n=256):
    g = new(n); gd = ImageDraw.Draw(g)
    for (x, y) in pts: gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))


SILT, SILTD = (150, 136, 110, 255), (110, 98, 78, 255)
TILE, TILED = (230, 234, 236, 255), (170, 176, 180, 255)
POOL, POOLD = (110, 180, 210, 255), (60, 120, 160, 255)
STRAW, STRAWD = (210, 180, 100, 255), (150, 120, 60, 255)


def tiles(d, col, grout, x0=58, x1=198, y0=222, y1=246):
    d.ellipse(sc([(x0, y0), (x1, y1)]), fill=col, outline=OL)
    for x in range(int(x0) + 10, int(x1), 12): d.line(sc([(x, y0 + 2), (x - 2, y1 - 2)]), fill=grout, width=lw(0.8))
    d.line(sc([(x0 + 8, (y0 + y1) / 2), (x1 - 8, (y0 + y1) / 2)]), fill=grout, width=lw(0.8))


# ---------------- bath mint
MI, MID, MIL = (90, 150, 80, 255), (50, 96, 50, 255), (150, 200, 120, 255)
LILAC = (196, 160, 220, 255)


def mint_leaf(d, x, y, ang, L, col):
    ca, sa = math.cos(ang), math.sin(ang)
    pts = []
    for k in range(13):
        t = k / 12
        w = math.sin(t * math.pi) * L * 0.38 * (1 + (0.12 if k % 2 else 0))
        pts.append((t * L, w))
    pts += [(t, -w) for (t, w) in reversed(pts)]
    P = [(x + px * ca - py * sa, y + px * sa + py * ca) for px, py in pts]
    d.polygon(sc(P), fill=col, outline=OL)
    d.line(sc([(x, y), (x + ca * L * 0.9, y + sa * L * 0.9)]), fill=(120, 80, 130, 255), width=lw(0.8))   # the purple midrib


def mint(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    tiles(d, TILE, TILED)
    for k in range(rnd.randint(5, 7)):
        x = rnd.uniform(84, 172); top = rnd.uniform(70, 130); lean = rnd.uniform(-14, 14)
        pts = [(x, 232), (x + lean * 0.4, (232 + top) / 2), (x + lean, top)]
        stalk(d, pts, MID, 2.4)
        for j in range(4):   # paired leaves up the square stem
            t = 0.25 + j * 0.2
            px, py = x + lean * t, 232 + (top - 232) * t
            Lf = 26 - j * 4
            mint_leaf(d, px, py, math.radians(-150 + rnd.uniform(-10, 10)), Lf, MI if j % 2 else MIL)
            mint_leaf(d, px, py, math.radians(-30 + rnd.uniform(-10, 10)), Lf, MIL if j % 2 else MI)
        tx, ty = x + lean, top
        for _ in range(16):   # the lilac pom-pom at the top
            a = rnd.uniform(0, 2 * math.pi); r = rnd.uniform(0, 8)
            d.ellipse(sc([(tx + math.cos(a) * r - 2.2, ty + math.sin(a) * r - 2.2), (tx + math.cos(a) * r + 2.2, ty + math.sin(a) * r + 2.2)]), fill=LILAC, outline=(140, 100, 160, 255), width=lw(0.5))
    return im


def mint_harvest():
    rnd = random.Random(5881)
    im = new(128); shadow(im, (16, 92, 114, 118), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(3):   # a bunch tied with string
        stalk(d, [(40 + k * 4, 104), (60 + k * 6, 60), (70 + k * 8, 30)], MID, 2)
    for k in range(10):
        x, y = rnd.uniform(44, 92), rnd.uniform(30, 80)
        mint_leaf(d, x, y, rnd.uniform(0, 2 * math.pi), rnd.uniform(14, 20), MI if k % 2 else MIL)
    d.line(sc([(40, 88), (58, 94)]), fill=(230, 220, 190, 255), width=lw(2))
    return im


# ---------------- velvet weed
VE, VED, VEL = (150, 20, 40, 255), (90, 10, 24, 255), (200, 50, 70, 255)
VGOLD = (230, 190, 90, 255)


def velvet(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(58, 222), (198, 246)]), fill=(90, 70, 60, 255), outline=OL)   # the old stage boards
    for x in range(70, 190, 14): d.line(sc([(x, 224), (x, 244)]), fill=(60, 44, 36, 255), width=lw(0.8))
    n = rnd.randint(4, 6)
    for k in range(n):   # fronds: a thin stipe flaring into a wide lobed blade, hanging in folds like a curtain
        x0 = 72 + k * (112 / max(1, n - 1)) + rnd.uniform(-6, 6)
        h = rnd.uniform(110, 160)
        w = rnd.uniform(30, 44)
        top = 232 - h
        left, right = [], []
        for j in range(13):
            t = j / 12
            half = 2 + (w / 2 - 2) * min(1.0, t * 1.6) * (1 - 0.15 * t)
            wob = math.sin(t * 14 + k) * 3 * t
            left.append((x0 - half + wob, 232 - h * t))
            right.append((x0 + half + wob, 232 - h * t))
        lobes = []
        for j in range(5):   # the lobed top edge
            t = j / 4
            lx = left[-1][0] + (right[-1][0] - left[-1][0]) * t
            lobes.append((lx, top - (8 if j % 2 else 2) + rnd.uniform(-2, 2)))
        pts = left + lobes + right[::-1]
        d.polygon(sc(pts), fill=VE if k % 2 else VEL, outline=OL)
        for f in range(4):   # the folds
            fx = (f + 1) / 5
            a = (left[-1][0] + (right[-1][0] - left[-1][0]) * fx, top + 2)
            d.line(sc([a, (x0 + (fx - 0.5) * 6, 232 - h * 0.35)]), fill=VED, width=lw(1.2))
        d.line(sc(left[5:] + lobes[:1]), fill=VGOLD, width=lw(0.8))   # gold where the light catches the edge
    return im


def velvet_harvest():
    rnd = random.Random(5882)
    im = new(128); shadow(im, (16, 92, 114, 118), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(4):   # folded fronds, like a folded curtain
        y = 40 + k * 14
        d.rounded_rectangle(sc([(26, y), (102, y + 16)]), radius=7 * S, fill=VE if k % 2 else VEL, outline=OL)
        d.line(sc([(30, y + 3), (98, y + 3)]), fill=VGOLD, width=lw(0.8))
    return im


# ---------------- straw eelgrass
EG, EGD = (80, 140, 70, 255), (44, 90, 40, 255)


def eelgrass(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(58, 222), (198, 246)]), fill=STRAWD, outline=OL)
    for _ in range(60):   # the old cage straw
        x, y = rnd.uniform(66, 190), rnd.uniform(224, 244); a = rnd.uniform(-0.5, 0.5)
        d.line(sc([(x - 8 * math.cos(a), y - 3 * math.sin(a)), (x + 8 * math.cos(a), y + 3 * math.sin(a))]), fill=STRAW, width=lw(1))
    for k in range(rnd.randint(14, 20)):   # long flat ribbons, gone straw-gold at the tips
        x = rnd.uniform(76, 180); h = rnd.uniform(110, 190); sway = rnd.uniform(-30, 30)
        pts = spline([(x, 232), (x + sway * 0.2, 232 - h * 0.4), (x + sway * 0.6, 232 - h * 0.75), (x + sway, 232 - h)], 10)
        half = len(pts) * 2 // 3
        d.line(sc(pts), fill=OL, width=lw(5)); d.line(sc(pts[:half + 1]), fill=EG, width=lw(3.4)); d.line(sc(pts[half:]), fill=STRAW, width=lw(3.4))
        d.line(sc(pts[:half + 1]), fill=EGD, width=lw(0.6))
    return im


def eelgrass_harvest():
    rnd = random.Random(5883)
    im = new(128); shadow(im, (16, 92, 114, 118), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(12):   # a sheaf, bound
        x = 50 + k * 2.4
        pts = [(x, 110), (x + rnd.uniform(-4, 4), 70), (x + rnd.uniform(-14, 14), 20)]
        d.line(sc(pts), fill=OL, width=lw(4)); d.line(sc(pts[:2]), fill=EG, width=lw(2.6)); d.line(sc(pts[1:]), fill=STRAW, width=lw(2.6))
    d.line(sc([(46, 82), (82, 82)]), fill=(150, 100, 60, 255), width=lw(3))
    return im


# ---------------- lido sea lettuce
SL, SLD, SLL = (110, 200, 90, 220), (60, 140, 50, 255), (170, 240, 140, 230)


def ruffle(d, cx, cy, r, rnd, col):
    pts = []
    for k in range(28):
        a = k * 2 * math.pi / 28
        rr = r * (0.75 + 0.25 * math.sin(a * 5 + rnd.uniform(0, 1))) + rnd.uniform(-2, 2)
        pts.append((cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.5))
    d.polygon(sc(pts), fill=col, outline=SLD)
    for k in range(5):
        a = rnd.uniform(0, 2 * math.pi)
        d.arc(sc([(cx - r * 0.6, cy - r * 0.3), (cx + r * 0.6, cy + r * 0.3)]), math.degrees(a), math.degrees(a) + 40, fill=SLL, width=lw(1))


def lettuce(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    tiles(d, POOL, POOLD, 40, 216, 200, 248)
    d.line(sc([(48, 228), (208, 220)]), fill=(30, 50, 90, 255), width=lw(4))   # the old lane line under it
    sheets = []
    for k in range(rnd.randint(7, 10)):   # sheets lying over the tiles in layers, the top ones lifting in the water
        sheets.append((rnd.uniform(74, 182), rnd.uniform(176, 230), rnd.uniform(26, 42)))
    sheets.sort(key=lambda q: -q[1])
    for k, (cx, cy, r) in enumerate(sheets):
        lift = (230 - cy) * 0.6
        ruffle(d, cx, cy - lift, r, rnd, SL if k % 2 else SLL)
    return im


def lettuce_harvest():
    rnd = random.Random(5884)
    im = new(128); shadow(im, (16, 92, 114, 118), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(5): ruffle(d, 64 + rnd.uniform(-14, 14), 64 + rnd.uniform(-14, 14) + k * 2, rnd.uniform(22, 30), rnd, SL if k % 2 else SLL)
    return im


for i, L in enumerate('ABC'):
    save_plant(mint(5930 + i), 'BathMint', L)
    save_plant(velvet(5940 + i), 'VelvetWeed', L)
    save_plant(eelgrass(5950 + i), 'StrawEelgrass', L)
    save_plant(lettuce(5960 + i), 'LidoSeaLettuce', L)
save_harvest(mint_harvest(), 'BathMint')
save_harvest(velvet_harvest(), 'VelvetWeed')
save_harvest(eelgrass_harvest(), 'StrawEelgrass')
save_harvest(lettuce_harvest(), 'LidoSeaLettuce')
print('ok')
