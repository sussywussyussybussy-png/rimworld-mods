# Old Fourlegs (PitFourlegs.cs), the brine lake's leviathan: a coelacanth the size of a boat, steel-blue flecked with
# white, armoured in heavy cosmoid scales, four fleshy lobed fins under it like legs that it walks the lake floor on,
# a three-lobed tail, a great green-gold eye that shines back, and a crust of the lake's salt grown thick on its head and
# back like a crown; the salt crown cut off its head (OS_PitFourlegsCrown), and its two dishes, fourlegs rollmops
# (fillets cured in the lake's brine and rolled round onion, on picks, with a little jar of the brine) and potted
# fourlegs (a pickler's stoneware crock sealed with golden oil, dark bread spread thick with the flakes, a knife).
#   python art_fourlegs.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

FB, FBD, FBL = (64, 92, 128, 255), (34, 52, 80, 255), (120, 146, 170, 255)     # steel blue, its back, its belly
FIN = (54, 80, 114, 245)
SALT, SALTD = (238, 240, 236, 255), (190, 200, 206, 255)


def sidebody(spine, ws, nose):
    top, bot = nosed(spine, ws, nose)
    if sum(p[1] for p in top) > sum(p[1] for p in bot): top, bot = bot, top
    return top, bot


def at(line, x): return min(line, key=lambda q: abs(q[0] - x))


def lobe(fd, base, ang, L, w, col, ray):
    """A lobed fin: a fleshy scaled stalk out from base at ang (radians), and a fringe of rays fanned at its end."""
    ux, uy = math.cos(ang), math.sin(ang)
    nx, ny = -uy, ux
    bx, by = base
    end = (bx + ux * L, by + uy * L)
    stalk = [(bx + nx * w, by + ny * w), (end[0] + nx * w * 0.55, end[1] + ny * w * 0.55), (end[0] - nx * w * 0.55, end[1] - ny * w * 0.55), (bx - nx * w, by - ny * w)]
    fan = []
    for k in range(9):
        a = ang + (k - 4) * 0.2
        fan.append((end[0] + math.cos(a) * L * 0.75, end[1] + math.sin(a) * L * 0.75))
    fd.polygon(sc([(end[0] + nx * w * 0.5, end[1] + ny * w * 0.5)] + fan + [(end[0] - nx * w * 0.5, end[1] - ny * w * 0.5)]), fill=ray)
    fd.polygon(sc(stalk), fill=col)
    return stalk, end, fan


def scales(im, body, x0, x1, y0, y1, col, step=7):
    s = new(); sd = ImageDraw.Draw(s)
    row = 0
    y = y0
    while y < y1:
        off = (step / 2) if row % 2 else 0
        x = x0 + off
        while x < x1:
            sd.arc(sc([(x - step / 2, y - step / 2), (x + step / 2, y + step / 2)]), 200, 340, fill=col, width=max(1, int(0.7 * S)))
            x += step
        y += step * 0.7
        row += 1
    im.alpha_composite(clip_to(s, body))


def flecks(im, body, rnd, n, box):
    f = new(); fd = ImageDraw.Draw(f)
    x0, y0, x1, y1 = box
    for _ in range(n):
        x, y = rnd.uniform(x0, x1), rnd.uniform(y0, y1)
        r = rnd.uniform(1.4, 3.2)
        pts = [(x + math.cos(a) * r * rnd.uniform(0.6, 1.3), y + math.sin(a) * r * rnd.uniform(0.6, 1.3)) for a in [k * math.pi / 3 for k in range(6)]]
        fd.polygon(sc(pts), fill=(226, 234, 238, 230))
    im.alpha_composite(clip_to(f, body))


def salt_crust(d, rnd, cx, cy, rx, ry, n):
    """A crust of salt crystals: little white cubes and points heaped over a patch."""
    for _ in range(n):
        a = rnd.uniform(0, math.pi * 2); r = math.sqrt(rnd.uniform(0, 1))
        x, y = cx + math.cos(a) * rx * r, cy + math.sin(a) * ry * r
        s = rnd.uniform(2.2, 4.4)
        if rnd.random() < 0.6:
            d.polygon(sc([(x, y - s), (x + s, y - s * 0.4), (x + s * 0.6, y + s * 0.6), (x - s * 0.6, y + s * 0.6), (x - s, y - s * 0.4)]), fill=SALT, outline=OL)
            d.line(sc([(x, y - s), (x, y + s * 0.4)]), fill=SALTD, width=max(1, int(0.6 * S)))
        else:
            d.polygon(sc([(x - s * 0.5, y + s * 0.5), (x, y - s * 1.6), (x + s * 0.5, y + s * 0.5)]), fill=SALT, outline=OL)


def fourlegs_side(rnd):
    spine = [(204 - t * 6.0, 118) for t in range(30)]                     # head first (at the right), so the snout is rounded
    ws = [36, 54, 62, 62, 56, 44, 30, 18]
    top, bot = sidebody(spine, ws, 0.16)
    body = poly(top, bot)
    fl = new(); fd = ImageDraw.Draw(fl)
    # the three-lobed tail: an upper and a lower lobe, and the little middle lobe sticking out between
    tx, ty = spine[-1]
    fd.polygon(sc([(tx + 6, ty - 8), (tx - 22, ty - 40), (tx - 30, ty - 34), (tx - 14, ty - 4)]), fill=FIN)
    fd.polygon(sc([(tx + 6, ty + 8), (tx - 22, ty + 40), (tx - 30, ty + 34), (tx - 14, ty + 4)]), fill=FIN)
    fd.polygon(sc([(tx + 2, ty - 5), (tx - 30, ty - 6), (tx - 38, ty), (tx - 30, ty + 6), (tx + 2, ty + 5)]), fill=FIN)
    # the first dorsal, a fan, and the second dorsal and the anal fin, lobed like the legs
    d1, d2 = at(top, 112), at(top, 132)
    fd.polygon(sc([(d1[0] - 2, d1[1] + 6), (d2[0], d2[1] + 6), (d2[0] - 8, d2[1] - 22), (d1[0] - 14, d1[1] - 14)]), fill=FIN)
    stalks = []
    stalks.append(lobe(fd, (at(top, 68)[0], at(top, 68)[1] + 4), -math.pi * 0.82, 14, 5, FB, FIN))
    stalks.append(lobe(fd, (at(bot, 68)[0], at(bot, 68)[1] - 4), math.pi * 0.82, 14, 5, FB, FIN))
    # the four legs: the pelvic pair and the pectoral pair, fleshy and scaled, reaching down and forward to walk on
    for (x, ang, L) in ((100, math.pi * 0.66, 22), (86, math.pi * 0.76, 18), (158, math.pi * 0.4, 26), (144, math.pi * 0.5, 21)):
        b = at(bot, x)
        stalks.append(lobe(fd, (b[0], b[1] - 7), ang, L, 6.5, FB, FIN))
    im = new()
    im.alpha_composite(outlined(fl, 0.9))
    sd = ImageDraw.Draw(im)
    for (stalk, end, fan) in stalks:                                      # the rays in each fringe
        for p in fan[1:-1]:
            sd.line(sc([end, p]), fill=FBD, width=max(1, int(0.6 * S)))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=FB)
    im.alpha_composite(outlined(b, 1.0))
    sh = new(); shd = ImageDraw.Draw(sh)
    shd.line(sc(top), fill=FBD, width=int(12 * S)); shd.line(sc(bot), fill=FBL, width=int(12 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(5 * S)), body))
    scales(im, body, 20, 200, 70, 170, (40, 62, 94, 200))
    flecks(im, body, rnd, 46, (24, 76, 190, 160))
    d = ImageDraw.Draw(im)
    # its mouth, the gill cover's edge, and the great eye that shines back green-gold
    d.line(sc(spline([(206, 126), (194, 130), (182, 128)], 6)), fill=OL, width=int(1.8 * S))
    d.line(sc(spline([(170, 96), (164, 116), (170, 138)], 6)), fill=FBD, width=int(1.6 * S))
    glowdot(im, 186, 108, 9, (190, 255, 140, 120), 4)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(179, 101), (193, 115)]), fill=(150, 210, 96, 255), outline=OL, width=int(1 * S))
    d.ellipse(sc([(183, 105), (189, 111)]), fill=(20, 26, 20, 255))
    d.ellipse(sc([(181, 103), (184, 106)]), fill=(240, 255, 220, 255))
    # the salt grown over its head like a crown, and in patches down its back
    salt_crust(d, rnd, 176, 86, 16, 6, 30)
    salt_crust(d, rnd, 150, 84, 8, 4, 10)
    salt_crust(d, rnd, 80, 92, 8, 3, 8)
    return im


def fourlegs_top(rnd):
    L = 184
    cx = 112
    y0 = 112 - L / 2
    fins = []
    # the tail's three lobes at the bottom
    fins.append([(cx - 6, 196), (cx - 26, 218), (cx - 16, 222), (cx, 204)])
    fins.append([(cx + 6, 196), (cx + 26, 218), (cx + 16, 222), (cx, 204)])
    fins.append([(cx - 4, 198), (cx - 3, 222), (cx, 226), (cx + 3, 222), (cx + 4, 198)])
    im = top_fish(L, [30, 40, 38, 30, 18, 8], FB, FIN, fins, rnd)
    # the four legs, out from its sides like a lizard's, the front pair forward and the back pair back
    fl = new(); fd = ImageDraw.Draw(fl)
    stalks = []
    for (y, side, ang) in ((70, -1, -0.45), (70, 1, -0.45), (128, -1, 0.5), (128, 1, 0.5)):
        base = (cx + side * 14, y)
        a = math.pi + ang if side < 0 else -ang
        a = (math.pi - ang) if side < 0 else ang
        stalks.append(lobe(fd, base, a if side > 0 else a, 24, 6, FB, FIN))
    leg = outlined(fl, 0.9)
    out = Image.new('RGBA', im.size, (0, 0, 0, 0))
    out.alpha_composite(leg)
    out.alpha_composite(im)
    d = ImageDraw.Draw(out)
    for (stalk, end, fan) in stalks:
        for p in fan[1:-1]:
            d.line(sc([end, p]), fill=FBD, width=max(1, int(0.6 * S)))
    body = poly(*nosed([(cx, y0 + t * L / 30) for t in range(31)], [30, 40, 38, 30, 18, 8], 0.1))
    flecks(out, body, rnd, 34, (cx - 36, y0 + 20, cx + 36, y0 + L - 20))
    d = ImageDraw.Draw(out)
    for ex in (cx - 22, cx + 22):                                         # the eyes, shining back
        glowdot(out, ex, 40, 5, (190, 255, 140, 120), 3)
        d = ImageDraw.Draw(out)
        d.ellipse(sc([(ex - 4, 36), (ex + 4, 44)]), fill=(150, 210, 96, 255), outline=OL)
        d.ellipse(sc([(ex - 1.6, 38.4), (ex + 1.6, 41.6)]), fill=(20, 26, 20, 255))
    salt_crust(d, rnd, cx, 44, 14, 10, 30)                                 # the crown, on top of its head
    salt_crust(d, rnd, cx, 100, 5, 22, 14)                                 # and a ridge down its back
    return out


def crown_trophy():
    rnd = random.Random(8101)
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(12, 98), (116, 122)]), fill=(0, 0, 0, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(20, 98), (108, 98), (114, 112), (14, 112)]), fill=(70, 46, 30, 255), outline=OL)       # a dark wooden block
    d.polygon(sc([(14, 112), (114, 112), (114, 118), (14, 118)]), fill=(52, 34, 22, 255), outline=OL)
    # the crown: a curved shell of scaled blue hide, cut from its head, crusted thick with salt, tall crystals round the rim
    d.chord(sc([(24, 62), (104, 134)]), 180, 360, fill=FB, outline=OL, width=int(1.2 * S))
    for k in range(6):
        d.arc(sc([(30 + k * 12, 80), (42 + k * 12, 92)]), 200, 340, fill=FBD, width=max(1, int(0.8 * S)))
    for k in range(7):                                                    # the tall crystals round the rim, like points of a crown
        x = 30 + k * 11.4
        h = 26 + (8 if k % 2 == 0 else 0) + rnd.uniform(-3, 3)
        d.polygon(sc([(x - 5, 96), (x - 3, 96 - h * 0.7), (x, 96 - h), (x + 3, 96 - h * 0.7), (x + 5, 96)]), fill=SALT, outline=OL)
        d.line(sc([(x, 96 - h), (x, 94)]), fill=SALTD, width=max(1, int(0.7 * S)))
    salt_crust(d, rnd, 64, 88, 34, 7, 40)
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(g).ellipse(sc([(40, 40), (88, 80)]), fill=(220, 240, 255, 60))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(8 * S)))
    return im.resize((256, 256), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def rollmops():
    rnd = random.Random(8102)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 36), (120, 124)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(8, 30), (112, 118)]), fill=(232, 236, 238, 255), outline=OL, width=int(1.2 * S))     # a white plate
    d.ellipse(sc([(18, 38), (102, 110)]), fill=(244, 246, 246, 255))
    for (x, y) in ((40, 60), (66, 54), (50, 84), (78, 80)):              # the rolls: blue-silver skin out, white flesh in, onion in the middle
        d.ellipse(sc([(x - 12, y - 10), (x + 12, y + 10)]), fill=(96, 120, 150, 255), outline=OL)
        d.ellipse(sc([(x - 9, y - 7.5), (x + 9, y + 7.5)]), fill=(240, 236, 226, 255))
        d.arc(sc([(x - 6, y - 5), (x + 6, y + 5)]), 0, 300, fill=(214, 206, 192, 255), width=max(1, int(0.8 * S)))
        d.ellipse(sc([(x - 3, y - 2.5), (x + 3, y + 2.5)]), fill=(230, 220, 240, 255), outline=(170, 140, 180, 255))
        d.line(sc([(x - 14, y + 8), (x + 14, y - 10)]), fill=OL, width=int(1.8 * S))                  # the pick through it
        d.line(sc([(x - 14, y + 8), (x + 14, y - 10)]), fill=(214, 186, 130, 255), width=max(1, int(0.9 * S)))
    for k in range(5):                                                    # loose onion rings
        x, y = rnd.uniform(30, 90), rnd.uniform(44, 100)
        d.ellipse(sc([(x - 5, y - 3), (x + 5, y + 3)]), outline=(200, 160, 200, 255), width=max(1, int(1 * S)))
    d.rounded_rectangle(sc([(96, 18), (120, 52)]), radius=3 * S, fill=(200, 226, 236, 170), outline=OL)  # a little jar of the lake's brine
    d.rectangle(sc([(94, 14), (122, 20)]), fill=(150, 160, 170, 255), outline=OL)
    d.line(sc([(100, 26), (100, 46)]), fill=(255, 255, 255, 200), width=max(1, int(0.8 * S)))
    for k in range(5): d.ellipse(sc([(104 + k * 2.4, 40 - k * 3), (106 + k * 2.4, 42 - k * 3)]), fill=SALT)
    dsave(im, 'SignatureFourlegs')


def potted():
    rnd = random.Random(8103)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(4, 70), (124, 124)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(4, 84), (96, 64), (124, 100), (30, 122)]), fill=(132, 92, 58, 255), outline=OL)      # a board
    for k in range(3):
        d.line(sc([(12 + k * 4, 90 + k * 9), (100 + k * 4, 70 + k * 9)]), fill=(112, 76, 46, 255), width=max(1, int(0.8 * S)))
    for (x, y) in ((70, 88), (88, 82)):                                    # slices of dark bread, spread thick with the white flakes
        d.polygon(sc([(x - 12, y + 4), (x + 8, y - 4), (x + 16, y + 8), (x - 4, y + 16)]), fill=(84, 54, 36, 255), outline=OL)
        d.polygon(sc([(x - 9, y + 4), (x + 7, y - 2), (x + 13, y + 8), (x - 3, y + 13)]), fill=(240, 232, 214, 255))
        for _ in range(8):
            fx, fy = x + rnd.uniform(-6, 9), y + rnd.uniform(0, 10)
            d.arc(sc([(fx - 2, fy - 1.4), (fx + 2, fy + 1.4)]), 180, 360, fill=(214, 200, 176, 255), width=max(1, int(0.6 * S)))
    d.line(sc([(96, 106), (122, 92)]), fill=OL, width=int(2.6 * S))                                     # the spreading knife
    d.line(sc([(96, 106), (110, 98)]), fill=(196, 202, 208, 255), width=int(1.6 * S))
    d.line(sc([(110, 98), (122, 92)]), fill=(120, 80, 50, 255), width=int(1.6 * S))
    # the picklers' stoneware crock, opened, the golden seal of oil on top
    d.rectangle(sc([(14, 30), (58, 92)]), fill=(150, 130, 104, 255), outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(14, 84), (58, 100)]), fill=(150, 130, 104, 255), outline=OL, width=int(1.2 * S))
    d.rectangle(sc([(15.4, 30), (56.6, 92)]), fill=(150, 130, 104, 255))
    d.rectangle(sc([(14, 46), (58, 52)]), fill=(96, 110, 136, 255))                                    # a blue band round it
    sh2 = dnew(); ImageDraw.Draw(sh2).rectangle(sc([(40, 30), (54, 96)]), fill=(80, 64, 48, 110)); sh2 = sh2.filter(ImageFilter.GaussianBlur(3 * S))
    mk = Image.new('L', sh2.size, 0); ImageDraw.Draw(mk).rectangle(sc([(15.4, 30), (56.6, 92)]), fill=255); ImageDraw.Draw(mk).ellipse(sc([(15.4, 85), (56.6, 99)]), fill=255)
    sh2.putalpha(ImageChops.multiply(sh2.split()[3], mk)); im.alpha_composite(sh2)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(12, 22), (60, 38)]), fill=(170, 150, 122, 255), outline=OL, width=int(1.2 * S))     # the rim
    d.ellipse(sc([(17, 25), (55, 35)]), fill=(222, 178, 70, 255))                                      # the oil
    d.ellipse(sc([(24, 27), (40, 31)]), fill=(250, 220, 130, 255))
    d.ellipse(sc([(40, 28), (52, 33)]), fill=(240, 232, 214, 255), outline=(200, 160, 80, 255))         # where a knife has broken the seal: the flakes under it
    d.line(sc([(18, 58), (18, 86)]), fill=(196, 180, 150, 255), width=max(1, int(0.8 * S)))
    dsave(im, 'SignatureFourlegsPotted')


save_all('Fish_Pit_OldFourlegs', fourlegs_side(random.Random(8100)), fourlegs_top(random.Random(8100)))
crown_trophy().save(os.path.join(T, 'Cesspit', 'PitFourlegsCrown.png'))
rollmops()
potted()
print('ok')
