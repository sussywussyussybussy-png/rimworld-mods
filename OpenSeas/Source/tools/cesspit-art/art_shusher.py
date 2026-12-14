# The Shusher (PitShusher.cs), the drowned library's leviathan: a silverfish the length of a tram, seen from above as a
# silverfish is best known, flat and tapering like a carrot, scaled all over in overlapping silver plates with a sheen,
# two long bristled feelers sweeping ahead of it, three long ringed tail filaments trailing behind, and where a
# silverfish has legs, three pairs of little fan fins, with a translucent fringe of fin all down both flanks and gill
# slits behind the head. Its trophy, the three tail filaments set like quills in a brass inkstand (OS_PitShusherQuills);
# and its two dishes, shusher silver tempura (battered strips glittering with silver scales on a folded paper, a dipping
# sauce) and shusher sashimi (grey translucent slices in rows like books on a shelf, on a dark slate, grated radish).
#   python art_shusher.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

SV, SVD, SVL = (192, 198, 210, 255), (112, 118, 134, 255), (240, 244, 250, 255)
FINC = (150, 170, 200, 150)
BRASS, BRASSD = (190, 150, 70, 255), (120, 88, 36, 255)


def lw(w): return max(1, int(w * S))


def bristled(d, pts, col, w=1.4, every=3, L=2.6, ring=True):
    """A long thin feeler or filament along pts, ringed and bristled."""
    d.line(sc(pts), fill=OL, width=lw(w + 1.2), joint='curve')
    d.line(sc(pts), fill=col, width=lw(w), joint='curve')
    for i in range(1, len(pts) - 1, every):
        x, y = pts[i]; px, py = pts[i - 1]
        nx, ny = -(y - py), (x - px); n = math.hypot(nx, ny) or 1
        f = 1 - i / len(pts) * 0.6
        for s in (-1, 1): d.line(sc([(x, y), (x + s * nx / n * L * f + (x - px) * 0.4, y + s * ny / n * L * f + (y - py) * 0.4)]), fill=SVD, width=lw(0.5))
        if ring and i % (every * 2) == 1: d.line(sc([(x - nx / n * w, y - ny / n * w), (x + nx / n * w, y + ny / n * w)]), fill=SVD, width=lw(0.6))


def silverfish(rnd):
    """Head at the top."""
    cx = 112
    spine = [(cx, 46 + t * 4.4) for t in range(31)]
    ws = [26, 48, 54, 52, 48, 40, 31, 22, 13, 6]
    im = new(); d = ImageDraw.Draw(im)
    # the feelers, long, sweeping ahead and out
    for s in (-1, 1):
        pts = spline([(cx + s * 8, 44), (cx + s * 18, 30), (cx + s * 34, 20), (cx + s * 52, 18), (cx + s * 66, 26)], 10)
        bristled(d, pts, SVL, 1.4)
    # the three tail filaments
    tx, ty = spine[-1]
    for a in (-28, 0, 28):
        ca, sa = math.sin(math.radians(a)), math.cos(math.radians(a))
        pts = spline([(tx, ty - 2), (tx + ca * 14, ty + sa * 14), (tx + ca * 28 + a * 0.1, ty + sa * 28), (tx + ca * 40 + a * 0.2, ty + sa * 38)], 10)
        bristled(d, pts, SVL, 1.6)
    # the fin fringe down both flanks, translucent, rayed
    top, bot = tubei(spine, [w + 7 for w in ws])
    fr = new(); fd = ImageDraw.Draw(fr)
    fd.polygon(sc(poly(top, bot)), fill=FINC)
    for i in range(3, len(top) - 2, 2):
        for line, other in ((top, spine), (bot, spine)):
            fd.line(sc([other[i], line[i]]), fill=(120, 140, 176, 170), width=lw(0.6))
    im.alpha_composite(outlined(fr, 0.8))
    # three pairs of little fan fins where a silverfish has legs
    d = ImageDraw.Draw(im)
    for k, y in enumerate((66, 80, 94)):
        for s in (-1, 1):
            x = cx + s * (52 - k * 2)
            a0 = 180 if s < 0 else 0
            pts = [(cx + s * 34, y)] + [(x + s * 14 * math.cos(math.radians(a)), y + 12 * math.sin(math.radians(a))) for a in range(-40 + (0 if s > 0 else 0), 41, 8)]
            if s < 0: pts = [(cx + s * 34, y)] + [(x - 14 * math.cos(math.radians(a)), y + 14 * math.sin(math.radians(a))) for a in range(-40, 41, 8)]
            d.polygon(sc(pts), fill=(170, 186, 212, 230), outline=OL)
            for a in range(-32, 33, 12):
                d.line(sc([(cx + s * 34, y), (x + s * 13 * math.cos(math.radians(a)), y + 11 * math.sin(math.radians(a)))]), fill=SVD, width=lw(0.5))
    # the body
    top, bot = tubei(spine, ws)
    body = poly(top, bot)
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=SV)
    # overlapping plates, convex to the tail, each darker at its back edge
    pl = new(); pd = ImageDraw.Draw(pl)
    for k in range(13):
        y = 54 + k * 10
        w = 60
        pd.arc(sc([(cx - w, y - 8), (cx + w, y + 8)]), 10, 170, fill=SVD, width=lw(1.6))
        pd.arc(sc([(cx - w, y - 6), (cx + w, y + 10)]), 15, 165, fill=SVL, width=lw(0.8))
    for _ in range(220):                                                     # scale scallops
        x, y = rnd.uniform(cx - 54, cx + 54), rnd.uniform(48, 176)
        pd.arc(sc([(x - 2.2, y - 1.6), (x + 2.2, y + 1.6)]), 20, 160, fill=(170, 176, 190, 255), width=lw(0.5))
    b.alpha_composite(clip_to(pl, body))
    # the sheen: a bright stripe off the middle, darker edges
    sh = new(); shd = ImageDraw.Draw(sh)
    shd.ellipse(sc([(cx - 24, 50), (cx - 4, 170)]), fill=(255, 255, 255, 120))
    shd.ellipse(sc([(cx + 22, 56), (cx + 64, 170)]), fill=(80, 90, 110, 90))
    shd.ellipse(sc([(cx - 64, 56), (cx - 34, 170)]), fill=(80, 90, 110, 70))
    b.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(4 * S)), body))
    im.alpha_composite(outlined(b, 1.2))
    d = ImageDraw.Draw(im)
    # the head: compound eyes, gill slits, short palps and jaws
    for s in (-1, 1):
        ex, ey = cx + s * 15, 54
        d.ellipse(sc([(ex - 4, ey - 3), (ex + 4, ey + 3)]), fill=(24, 24, 30, 255), outline=OL)
        for k in range(4): d.ellipse(sc([(ex - 3 + k * 1.8 - 0.6, ey - 1.2), (ex - 3 + k * 1.8 + 0.6, ey)]), fill=(120, 130, 160, 255))
        for k in range(3): d.line(sc(spline([(cx + s * 16, 64 + k * 4), (cx + s * 24, 65 + k * 4), (cx + s * 30, 63 + k * 4)], 5)), fill=SVD, width=lw(0.9))
        d.line(sc([(cx + s * 4, 46), (cx + s * 9, 38), (cx + s * 7, 34)]), fill=OL, width=lw(2.4))
        d.line(sc([(cx + s * 4, 46), (cx + s * 9, 38), (cx + s * 7, 34)]), fill=SVD, width=lw(1.2))
    d.polygon(sc([(cx - 4, 44), (cx, 38), (cx + 4, 44)]), fill=(230, 220, 190, 255), outline=OL)
    return im


def quills_trophy():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(22, 104), (106, 122)]), fill=(0, 0, 0, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    for (bx, a) in ((50, -16), (64, 0), (78, 16)):                            # the three filaments, standing like quills
        ca, sa = math.sin(math.radians(a)), -math.cos(math.radians(a))
        pts = spline([(bx, 92), (bx + ca * 30, 92 + sa * 30), (bx + ca * 62 + a * 0.3, 92 + sa * 64), (bx + ca * 80 + a * 0.6, 92 + sa * 84)], 10)
        bristled(d, pts, SVL, 2.2, 3, 3.6)
    # the inkstand: a brass tray, the well with the filaments in it, a little pot of ink
    d.polygon(sc([(20, 116), (108, 116), (100, 102), (28, 102)]), fill=BRASS, outline=OL)
    d.line(sc([(30, 104), (98, 104)]), fill=(236, 206, 130, 255), width=lw(1))
    d.rectangle(sc([(56, 106), (72, 112)]), fill=(224, 196, 120, 255), outline=OL)
    d.ellipse(sc([(44, 82), (86, 104)]), fill=BRASSD, outline=OL)
    d.ellipse(sc([(48, 84), (82, 96)]), fill=(20, 22, 34, 255), outline=OL)
    d.ellipse(sc([(86, 92), (100, 104)]), fill=(30, 34, 60, 255), outline=OL)
    d.ellipse(sc([(89, 92), (97, 96)]), fill=(70, 80, 130, 255))
    return im.resize((256, 256), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def plate(im, box):
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(box[0] + 2, box[1] + 6), (box[2] + 2, box[3] + 6)]), fill=(20, 16, 14, 90))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([box[:2], box[2:]]), fill=(240, 238, 232, 255), outline=OL)
    d.ellipse(sc([(box[0] + 8, box[1] + 7), (box[2] - 8, box[3] - 7)]), outline=(210, 206, 196, 255), width=lw(1))
    return d


def tempura():
    rnd = random.Random(9352)
    im = dnew()
    d = plate(im, (6, 24, 122, 118))
    d.polygon(sc([(26, 52), (92, 40), (102, 92), (34, 104)]), fill=(246, 242, 228, 255), outline=OL)          # the folded paper
    d.line(sc([(30, 78), (97, 66)]), fill=(210, 204, 186, 255), width=lw(1))
    for k in range(5):                                                       # battered strips, crisp, curled, silver glinting
        x0, y0 = 36 + k * 4, 54 + k * 9
        pts = spline([(x0, y0), (x0 + 20, y0 - 6 + (k % 2) * 4), (x0 + 44, y0 + 2), (x0 + 56, y0 - 4)], 6)
        d.line(sc(pts), fill=OL, width=lw(9))
        d.line(sc(pts), fill=(226, 184, 96, 255), width=lw(7))
        for _ in range(10):
            q = pts[rnd.randrange(len(pts))]
            d.polygon(sc([(q[0] - 1.6, q[1] - 1), (q[0] + 1.6, q[1] - 2), (q[0] + 0.8, q[1] + 1.6)]), fill=rnd.choice([(235, 240, 250, 255), (190, 198, 214, 255)]))
        for _ in range(6):
            q = pts[rnd.randrange(len(pts))]
            d.ellipse(sc([(q[0] - 1, q[1] - 1), (q[0] + 1, q[1] + 1)]), fill=(250, 220, 150, 255))
    d.ellipse(sc([(92, 86), (114, 104)]), fill=(250, 248, 242, 255), outline=OL)                            # the dipping sauce
    d.ellipse(sc([(95, 89), (111, 101)]), fill=(110, 60, 30, 255))
    d.ellipse(sc([(99, 91), (104, 94)]), fill=(170, 110, 60, 255))
    for _ in range(14):                                                      # salt
        x, y = rnd.uniform(30, 96), rnd.uniform(46, 100)
        d.rectangle(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=(255, 255, 255, 255))
    dsave(im, 'SignatureShusher')


def sashimi():
    rnd = random.Random(9353)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).rectangle(sc([(12, 40), (120, 110)]), fill=(10, 10, 14, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(8, 34), (116, 104)]), 4 * S, fill=(52, 56, 64, 255), outline=OL, width=lw(1.4))   # the chilled slate
    for _ in range(30):
        x, y = rnd.uniform(14, 110), rnd.uniform(40, 98)
        d.line(sc([(x, y), (x + rnd.uniform(3, 8), y + rnd.uniform(-1, 1))]), fill=(66, 70, 80, 255), width=lw(0.6))
    for row, y in enumerate((48, 72)):                                       # slices in rows, like books on a shelf
        for k in range(7):
            x = 18 + k * 11 + row * 4
            l = dnew(); ld = ImageDraw.Draw(l)
            ld.rounded_rectangle(sc([(x, y), (x + 9, y + 20)]), 2 * S, fill=(196, 200, 206, 200), outline=(120, 124, 136, 230), width=lw(0.8))
            ld.line(sc([(x + 2, y + 3), (x + 2, y + 17)]), fill=(236, 240, 246, 180), width=lw(1))
            im.alpha_composite(l)
    d = ImageDraw.Draw(im)
    pts = [(94, 86), (100, 78), (108, 80), (110, 90), (100, 94)]               # the grated radish
    d.polygon(sc(spline(pts + [pts[0]], 6)), fill=(246, 246, 240, 255), outline=OL)
    for _ in range(12):
        x, y = rnd.uniform(96, 108), rnd.uniform(80, 92)
        d.line(sc([(x, y), (x + 2, y + 1)]), fill=(220, 220, 212, 255), width=lw(0.5))
    dsave(im, 'SignatureShusherSashimi')


n = silverfish(random.Random(9350))
e = n.rotate(-90, resample=Image.BICUBIC)
save_all('Fish_Pit_Shusher', e, n)
quills_trophy().save(os.path.join(T, 'Cesspit', 'PitShusherQuills.png'))
tempura()
sashimi()
print('ok')
