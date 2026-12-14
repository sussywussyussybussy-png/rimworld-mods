# The Chaperone (leviathan 47, the ballroom, 14 Dec): a mandarin dragonet the size of a carriage, mother of the
# debutante mandarins. A stubby, broad-headed, scaleless fish in blue-green marbled with wavy orange lines edged in
# dark blue like brocade, a tall spiked first dorsal fin she raises like a fan, a long low second dorsal, round orange
# pectoral fans, the pelvic fins under her head set like little feet she walks the floor on, and big frog eyes on top
# of her head ringed in gold. Also her head mounted on the back of a gilt ballroom chair (OS_PitChaperoneHead), and
# her two dishes: chaperone, miso-grilled (a glazed fillet with a strip of her blue-and-orange skin on a long plate,
# pickled ginger shoot and lemon) and chaperone nigiri (two slices with the skin left on, blue with orange lines, a
# fleck of gold leaf on each, on a geta).
#   python art_chaperone.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

BL, BLD, BLL = (46, 120, 196, 255), (22, 48, 120, 255), (110, 186, 226, 255)
TE = (52, 160, 150, 255)
OR, ORD, ORL = (246, 132, 40, 255), (190, 78, 20, 255), (255, 196, 110, 255)
GOLD, GOLDD, GOLDL = (222, 178, 60, 255), (150, 108, 30, 255), (255, 232, 150, 255)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def brocade(im, pts, rnd, n, size, w=1.0, canvas=None):
    """The mandarin's pattern laid inside pts: wavy orange lines, each edged in dark blue, over the blue-green."""
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    sc_ = (lambda q: [(x * S, y * S) for x, y in q])
    lines = []
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        a = rnd.uniform(0, 2 * math.pi)
        ps = [(x, y)]
        for k in range(4):
            a += rnd.uniform(-1.3, 1.3)
            x += math.cos(a) * size; y += math.sin(a) * size
            ps.append((x, y))
        lines.append(spline(ps, 6))
    for ln in lines: gd.line(sc_(ln), fill=BLD, width=lw(3.4 * w), joint='curve')
    for ln in lines: gd.line(sc_(ln), fill=OR, width=lw(1.9 * w), joint='curve')
    for ln in lines: gd.line(sc_(ln[:len(ln) // 2]), fill=ORL, width=lw(0.7 * w))
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).polygon(sc_(pts), fill=255)
    g.putalpha(ImageChops.multiply(g.split()[3], m))
    im.alpha_composite(g)


def frog_eye(d, x, y, r):
    d.ellipse(sc([(x - r - 1.2, y - r - 1.2), (x + r + 1.2, y + r + 1.2)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=GOLD)
    d.ellipse(sc([(x - r * 0.78, y - r * 0.78), (x + r * 0.78, y + r * 0.78)]), fill=(30, 60, 70, 255))
    d.ellipse(sc([(x - r * 0.42, y - r * 0.42), (x + r * 0.42, y + r * 0.42)]), fill=(8, 10, 14, 255))
    d.arc(sc([(x - r * 0.9, y - r * 0.9), (x + r * 0.9, y + r * 0.9)]), 200, 300, fill=GOLDL, width=lw(1.0))
    d.ellipse(sc([(x - r * 0.5, y - r * 0.62), (x - r * 0.12, y - r * 0.26)]), fill=(255, 255, 255, 235))


def sail(d, x, y, h, lean, col, spot=True):
    """The tall spiked first dorsal: four long spines swept back, the first the tallest, webbed in deep scallops."""
    bases = [(x + 10 - k * 7, y + 1) for k in range(4)]
    tips = [(bx - h * 0.32 - k * 3, y - h * (1.0 - k * 0.17)) for k, (bx, _) in enumerate(bases)]
    pts = [(x + 13, y + 3), tips[0]]
    for k in range(1, 4):
        p0, p1 = tips[k - 1], tips[k]
        pts.append(((p0[0] + p1[0]) / 2 + 3, (p0[1] + p1[1]) / 2 + h * 0.28))
        pts.append(p1)
    pts.append((bases[3][0] - 6, y + 3))
    d.polygon(sc(pts), fill=col, outline=OL)
    for k in range(4):
        d.line(sc([bases[k], tips[k]]), fill=BLD, width=lw(1.6))
        d.line(sc([bases[k], tips[k]]), fill=ORL, width=lw(0.6))
        d.ellipse(sc([(tips[k][0] - 1.6, tips[k][1] - 1.6), (tips[k][0] + 1.6, tips[k][1] + 1.6)]), fill=OR, outline=OL)
    if spot:   # the dark eyespot ringed in orange
        cx, cy = (bases[1][0] + tips[1][0]) / 2 - 1, (bases[1][1] + tips[1][1]) / 2 - 2
        d.ellipse(sc([(cx - 5, cy - 4), (cx + 5, cy + 4)]), fill=OR, outline=OL)
        d.ellipse(sc([(cx - 3, cy - 2.4), (cx + 3, cy + 2.4)]), fill=BLD)


def roundfan(d, x, y, a0, a1, r, col, edge, ray):
    pts = [(x, y)] + [(x + r * math.cos(math.radians(a)), y + r * math.sin(math.radians(a))) for a in range(int(a0), int(a1) + 1, 3)]
    d.polygon(sc(pts), fill=col, outline=OL)
    inner = [(x, y)] + [(x + r * 0.78 * math.cos(math.radians(a)), y + r * 0.78 * math.sin(math.radians(a))) for a in range(int(a0), int(a1) + 1, 3)]
    d.polygon(sc(inner), fill=edge)
    a = a0 + 5
    while a < a1:
        d.line(sc([(x, y), (x + r * 0.95 * math.cos(math.radians(a)), y + r * 0.95 * math.sin(math.radians(a)))]), fill=ray, width=lw(0.7))
        a += 10


def foot(d, x, y, ang, L, col):
    """A pelvic fin set as a little splayed foot: a stout stalk and a fan of three toes on the floor."""
    ex, ey = x + math.cos(ang) * L, y + math.sin(ang) * L
    d.line(sc([(x, y), (ex, ey)]), fill=OL, width=lw(6.2)); d.line(sc([(x, y), (ex, ey)]), fill=col, width=lw(4.2))
    for k in (-1, 0, 1):
        a = ang + k * 0.55 - 0.3
        tx, ty = ex + math.cos(a) * 8, ey + math.sin(a) * 4 + 3
        d.polygon(sc([(ex - 2, ey), (tx, ty), (tx + 2, ty - 2.5), (ex + 2, ey - 1)]), fill=col, outline=OL)


def chaperone_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(170 - t * 4.0, 120 + 3 * math.sin(t / 8.0)) for t in range(28)]
    ws = [30, 42, 44, 40, 32, 22, 14, 10]
    top, bot, body = body_of(spine, ws, 0.2)
    tx, ty = spine[-1]
    # the far pectoral fan, behind
    roundfan(d, 136, 128, 120, 230, 28, (180, 90, 30, 255), (70, 110, 170, 255), ORD)
    # the round tail fan
    roundfan(d, tx + 3, ty, 140, 220, 34, BL, OR, BLD)
    # the long low second dorsal, along the back, and the anal fin under
    back = [p for p in top if tx + 6 < p[0] < 118]
    d2 = [(back[0][0], back[0][1] + 3)] + [(p[0] - 3, p[1] - 15 + 3 * (k % 2)) for k, p in enumerate(back[::2])] + [(back[-1][0], back[-1][1] + 3)]
    d.polygon(sc(d2), fill=BL, outline=OL)
    d2i = [(back[0][0], back[0][1] + 3)] + [(p[0] - 2, p[1] - 10 + 2 * (k % 2)) for k, p in enumerate(back[::2])] + [(back[-1][0], back[-1][1] + 3)]
    d.polygon(sc(d2i), fill=OR)
    for p in back[::3]: d.line(sc([(p[0], p[1] + 2), (p[0] - 3, p[1] - 15)]), fill=BLD, width=lw(1.1))
    belly = [p for p in bot if tx + 8 < p[0] < 128]
    an = [(belly[0][0], belly[0][1] - 3)] + [(p[0] - 2, p[1] + 10) for p in belly[::2]] + [(belly[-1][0], belly[-1][1] - 3)]
    d.polygon(sc(an), fill=BL, outline=OL)
    for p in belly[::3]: d.line(sc([(p[0], p[1] - 2), (p[0] - 3, p[1] + 9)]), fill=OR, width=lw(1.0))
    # the far foot
    foot(d, 144, 132, math.radians(112), 22, ORD)
    # the tall sail, raised
    sail(d, 132, top[[abs(p[0] - 132) for p in top].index(min(abs(p[0] - 132) for p in top))][1] + 3, 46, 0, BL)
    d = ImageDraw.Draw(im)
    # the body: blue-green with the brocade over it, darker beneath
    d.polygon(sc(body), fill=TE, outline=OL)
    soft(im, body, [([(120, 94), (176, 120)], BLL[:3] + (120,)), ([(70, 124), (170, 150)], BLD[:3] + (150,))], 6)
    brocade(im, body, rnd, 34, 6.5)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL)
    for k in range(len(top) - 1): d.line(sc([top[k], top[k + 1]]), fill=OL, width=lw(1.6))
    for k in range(len(bot) - 1): d.line(sc([bot[k], bot[k + 1]]), fill=OL, width=lw(1.6))
    # the near foot and the near pectoral fan
    foot(d, 150, 132, math.radians(98), 24, OR)
    roundfan(d, 138, 124, 70, 200, 26, OR, (60, 130, 200, 255), ORD)
    # the small down-turned mouth on the blunt snout, a gill line, and the frog eyes high on the head
    d.arc(sc([(162, 118), (174, 130)]), 20, 120, fill=OL, width=lw(1.6))
    d.ellipse(sc([(168, 124), (175, 129)]), fill=ORL, outline=OL)
    d.arc(sc([(132, 104), (156, 140)]), 300, 60, fill=BLD, width=lw(1.6))
    frog_eye(d, 154, 104, 7.5)
    return im


def chaperone_top(rnd):
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = [(cx + 2 * math.sin(t / 6.0), 52 + t * 4.4) for t in range(28)]
    ws = [44, 54, 52, 46, 38, 28, 16, 10]
    top, bot, body = body_of(spine, ws, 0.16)
    tx, ty = spine[-1]
    # the round tail fan, the pectoral fans spread wide, and the feet forward under the head
    roundfan(d, tx, ty, 50, 130, 32, BL, OR, BLD)
    for s in (-1, 1):
        a0, a1 = (150, 250) if s < 0 else (-70, 30)
        roundfan(d, cx + s * 20, 96, a0, a1, 34, OR, (60, 130, 200, 255), ORD)
        foot(d, cx + s * 16, 74, math.radians(-90 + s * 58), 20, ORD)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=TE, outline=OL)
    soft(im, body, [([(cx - 30, 50), (cx + 30, 110)], BLL[:3] + (110,))], 6)
    brocade(im, body, rnd, 36, 6.5)
    d = ImageDraw.Draw(im)
    for line in (top, bot):
        for k in range(len(line) - 1): d.line(sc([line[k], line[k + 1]]), fill=OL, width=lw(1.6))
    # the sail and the second dorsal seen edge-on down the back, spines splayed
    d.polygon(sc([(cx - 2, 92), (cx + 2, 92), (cx + 3, 160), (cx - 3, 160)]), fill=OR, outline=OL)
    for k in range(4):
        y = 84 + k * 5
        for s in (-1, 1):
            d.line(sc([(cx, y), (cx + s * (12 - k * 2), y - 6 + k)]), fill=OL, width=lw(2.4))
            d.line(sc([(cx, y), (cx + s * (12 - k * 2), y - 6 + k)]), fill=BL, width=lw(1.2))
    d.ellipse(sc([(cx - 6, 82), (cx + 6, 104)]), fill=BL, outline=OL)
    # the frog eyes on top of the head, and the snout
    for s in (-1, 1): frog_eye(d, cx + s * 11, 64, 7)
    d.arc(sc([(cx - 8, 44), (cx + 8, 56)]), 200, 340, fill=OL, width=lw(1.4))
    return im


def head_trophy():
    rnd = random.Random(4705)
    big = new(); d = ImageDraw.Draw(big)
    # the gilt ballroom chair: two legs and a seat, and an oval back of gilt frame with old rose velvet
    for x0, x1 in ((84, 78), (140, 146)):
        d.polygon(sc([(x0 - 4, 170), (x0 + 4, 170), (x1 + 3, 214), (x1 - 3, 214)]), fill=GOLD, outline=OL)
        d.ellipse(sc([(x1 - 5, 208), (x1 + 5, 216)]), fill=GOLDD, outline=OL)
    d.rounded_rectangle(sc([(70, 158), (154, 176)]), radius=6 * S, fill=(150, 40, 60, 255), outline=OL, width=lw(1.2))
    d.rectangle(sc([(70, 170), (154, 178)]), fill=GOLD, outline=OL)
    for x in (84, 140): d.rectangle(sc([(x - 4, 120), (x + 4, 162)]), fill=GOLD, outline=OL)
    d.ellipse(sc([(64, 34), (160, 136)]), fill=GOLD, outline=OL, width=lw(1.4))
    d.ellipse(sc([(72, 42), (152, 128)]), fill=(150, 40, 60, 255), outline=GOLDD, width=lw(1.2))
    for k in range(14):   # beading round the frame
        a = 2 * math.pi * k / 14
        bx, by = 112 + math.cos(a) * 44, 85 + math.sin(a) * 47
        d.ellipse(sc([(bx - 2, by - 2), (bx + 2, by + 2)]), fill=GOLDL, outline=GOLDD)
    d.polygon(sc([(98, 36), (112, 18), (126, 36), (112, 30)]), fill=GOLD, outline=OL)   # the crest
    d.ellipse(sc([(108, 20), (116, 28)]), fill=GOLDL, outline=OL)
    # her head, the front third of her, set on the velvet with the sail up over the frame
    fish = chaperone_side(random.Random(4701))
    crop = fish.crop((122 * S, 50 * S, 182 * S, 150 * S))
    cut = Image.new('L', crop.size, 0)
    ImageDraw.Draw(cut).polygon([(0, 0), (crop.size[0], 0), (crop.size[0], crop.size[1]), (10 * S, crop.size[1]), (0, 60 * S)], fill=255)
    crop.putalpha(ImageChops.multiply(crop.split()[3], cut))
    crop = crop.resize((int(crop.size[0] * 1.5), int(crop.size[1] * 1.5)), Image.LANCZOS)
    big.alpha_composite(crop, (int(70 * S), int(4 * S)))
    d = ImageDraw.Draw(big)
    d.rounded_rectangle(sc([(82, 136), (142, 146)]), radius=3 * S, fill=GOLD, outline=OL)   # the plaque
    d.line(sc([(92, 141), (132, 141)]), fill=GOLDD, width=lw(1.0))
    out = outlined(big, 0.6)
    return out.resize((256, 256), Image.LANCZOS)


def skin_strip(im, pts, rnd, w=0.55):
    d = ImageDraw.Draw(im)
    d.polygon(sc(pts), fill=TE, outline=OL)
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    for _ in range(16):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        a = rnd.uniform(0, 2 * math.pi); ps = [(x, y)]
        for k in range(3):
            a += rnd.uniform(-1.2, 1.2); x += math.cos(a) * 4; y += math.sin(a) * 4; ps.append((x, y))
        ln = spline(ps, 5)
        gd.line(sc(ln), fill=BLD, width=lw(2.4 * w * 2)); gd.line(sc(ln), fill=OR, width=lw(1.3 * w * 2))
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    g.putalpha(ImageChops.multiply(g.split()[3], m))
    im.alpha_composite(g)
    ImageDraw.Draw(im).polygon(sc(pts), outline=OL)


def grill_dish():
    rnd = random.Random(4703)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).rounded_rectangle(sc([(8, 34), (124, 100)]), radius=8 * S, fill=(20, 14, 10, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(4, 30), (120, 96)]), radius=8 * S, fill=(236, 228, 210, 255), outline=OL, width=lw(1.6))   # long plate
    d.rounded_rectangle(sc([(10, 36), (114, 90)]), radius=6 * S, outline=(200, 186, 160, 255), width=lw(1.0))
    # the fillet, thick, the skin side showing along its top edge
    fil = blob(60, 64, 38, 17, 60, lambda a: 1 + 0.08 * math.sin(a * 3) - 0.06 * math.cos(a * 2))
    skin = [p for p in fil if p[1] < 58]
    skin_strip(im, [(p[0], p[1] - 1) for p in skin] + [(p[0], p[1] + 7) for p in skin[::-1]], rnd)
    d = ImageDraw.Draw(im)
    body = [p for p in fil]
    d.polygon(sc(body), fill=(214, 150, 70, 255), outline=OL)
    g = dnew(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(30, 54), (92, 78)]), fill=(150, 76, 24, 200))
    g = g.filter(ImageFilter.GaussianBlur(4 * S))
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).polygon(sc(body), fill=255)
    g.putalpha(ImageChops.multiply(g.split()[3], m)); im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    for k in range(4):   # the grill bars, charred into the glaze
        x = 36 + k * 14
        d.line(sc([(x, 54), (x + 10, 76)]), fill=(70, 34, 14, 255), width=lw(2.2))
    for k in range(5): d.arc(sc([(34 + k * 9, 60), (48 + k * 9, 72)]), 200, 330, fill=(250, 214, 150, 255), width=lw(0.8))   # flakes
    skin_strip(im, [(p[0], p[1] - 1) for p in skin] + [(p[0], p[1] + 5) for p in skin[::-1]], random.Random(4706))
    d = ImageDraw.Draw(im)
    # the pickled ginger shoot and the lemon wedge
    d.line(sc([(96, 82), (116, 50)]), fill=OL, width=lw(4)); d.line(sc([(96, 82), (116, 50)]), fill=(244, 170, 180, 255), width=lw(2.4))
    d.line(sc([(112, 56), (118, 44)]), fill=(120, 170, 80, 255), width=lw(2))
    d.polygon(sc([(14, 80), (30, 68), (32, 86)]), fill=(250, 226, 80, 255), outline=OL)
    d.line(sc([(18, 79), (29, 72)]), fill=(255, 248, 200, 255), width=lw(1))
    return dsave(im, 'SignatureChaperone')


def nigiri_dish():
    rnd = random.Random(4704)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).rectangle(sc([(10, 40), (124, 104)]), fill=(20, 14, 10, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(6, 36), (122, 98)]), fill=(196, 156, 104, 255), outline=OL, width=lw(1.6))   # the geta
    for y in range(42, 96, 7): d.line(sc([(8, y), (120, y + rnd.uniform(-2, 2))]), fill=(172, 132, 84, 255), width=lw(0.8))
    d.rectangle(sc([(14, 98), (26, 106)]), fill=(150, 112, 70, 255), outline=OL); d.rectangle(sc([(102, 98), (114, 106)]), fill=(150, 112, 70, 255), outline=OL)
    for k in range(2):
        x = 38 + k * 44
        d.rounded_rectangle(sc([(x - 18, 58), (x + 18, 78)]), radius=9 * S, fill=(248, 246, 238, 255), outline=OL, width=lw(1.2))   # rice
        for _ in range(26):
            gx, gy = rnd.uniform(x - 15, x + 15), rnd.uniform(66, 76)
            d.ellipse(sc([(gx - 1.4, gy - 0.8), (gx + 1.4, gy + 0.8)]), outline=(214, 210, 198, 255))
        sl = [(x - 21, 64), (x - 16, 52), (x + 14, 48), (x + 22, 56), (x + 18, 66), (x - 12, 70)]
        d.polygon(sc(sl), fill=(246, 226, 214, 255), outline=OL)
        skin_strip(im, [(x - 17, 54), (x + 13, 49), (x + 21, 56), (x + 16, 62), (x - 14, 64)], rnd)
        d = ImageDraw.Draw(im)
        d.polygon(sc([(x - 2, 52), (x + 5, 50), (x + 6, 55), (x - 1, 57)]), fill=GOLDL, outline=GOLDD)   # gold leaf
    d.polygon(sc(blob(108, 90, 7, 4, 14)), fill=(250, 200, 190, 255), outline=OL)   # ginger
    d.polygon(sc(blob(16, 90, 5, 3.5, 12)), fill=(120, 170, 70, 255), outline=OL)  # wasabi
    return dsave(im, 'SignatureChaperoneNigiri')


if __name__ == '__main__' or True:
    save_all('Fish_Pit_Chaperone', outlined(chaperone_side(random.Random(4701)), 0.6), outlined(chaperone_top(random.Random(4702)), 0.6))
    head_trophy().save(os.path.join(T, 'Cesspit', 'PitChaperoneHead.png'))
    grill_dish(); nigiri_dish()
