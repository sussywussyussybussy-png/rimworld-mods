# The Bishop (leviathan 49, the salt cathedral, 14 Dec): the sea bishop of the old bestiaries, an angel shark, flat and
# broad-winged, white as rock salt and blushed rose at every edge, his back crusted with salt crystals like a cope sewn
# with pearls, a fringe of skin round his head that streams like vestments, and a tall cleft crest between his eyes
# like a mitre. Flat, so drawn from above for both views. Also his head on a block of rose salt (OS_PitBishopHead) and
# his two dishes: salt-baked bishop (a cracked rose salt crust on a board, the white flesh steaming under it) and
# bishop kobujime (rose-tinged slices laid in rows like pews on a kelp sheet, salt and wasabi).
#   python art_bishop.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

WH, WHD, WHL = (236, 232, 226, 255), (186, 176, 172, 255), (252, 251, 248, 255)
RO, ROD, ROL = (232, 160, 166, 255), (176, 96, 110, 255), (248, 206, 208, 255)
GOLD = (220, 182, 90, 255)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def clipped(im, layer, pts):
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    layer.putalpha(ImageChops.multiply(layer.split()[3], m))
    im.alpha_composite(layer)


def salt_crust(im, pts, rnd, n=70, scale=1.0):
    """Salt crystals crusted on him: little cubes, lit on top, with a pearly glint, thicker down the middle."""
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    cy = (min(ys) + max(ys)) / 2.0
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    for _ in range(n):
        x = rnd.uniform(min(xs), max(xs))
        y = cy + rnd.gauss(0, (max(ys) - min(ys)) * 0.2)
        r = rnd.uniform(1.2, 2.8) * scale
        a = rnd.uniform(0, math.pi / 2)
        sq = [(x + r * math.cos(a + k * math.pi / 2), y + r * math.sin(a + k * math.pi / 2)) for k in range(4)]
        gd.polygon(sc(sq), fill=WHL, outline=WHD)
        gd.polygon(sc([sq[0], sq[1], (x, y)]), fill=(255, 255, 255, 255))
        if rnd.random() < 0.3:
            gd.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=(230, 240, 255, 255))
    clipped(im, g, pts)


def rose_edge(im, pts, w=7):
    """The rose blush at every edge of him."""
    g = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(g).line(sc(pts + [pts[0]]), fill=RO, width=lw(w), joint='curve')
    g = g.filter(ImageFilter.GaussianBlur(2.4 * S))
    clipped(im, g, pts)


def bishop_top(rnd):
    """Facing east. The broad flat head and wings forward, the body tapering to two small dorsals and a tail whose
    lower lobe is the longer."""
    im = new(); d = ImageDraw.Draw(im)
    cy = 112
    # the outline of head, wings and trunk, one shape, then the pelvic fins and tail behind it
    wing = []
    for t in range(0, 101):
        u = t / 100.0
        x = 188 - u * 128
        # half-width: the round head, the wings out wide, a notch where the wing ends, then the slim trunk
        if u < 0.12: hw = 20 + 70 * u                       # the blunt rounded snout
        elif u < 0.42: hw = 28 + 38 * math.sin(math.pi * (u - 0.12) / 0.6)   # the wings
        elif u < 0.5: hw = 60 - (u - 0.42) * 420            # the wing's trailing corner
        else: hw = 26 - (u - 0.5) * 26
        wing.append((x, hw))
    up = [(x, cy - hw) for x, hw in wing]; dn = [(x, cy + hw) for x, hw in wing]
    body = up + dn[::-1]
    # the pelvic fins
    for s in (-1, 1):
        pf = [(124, cy + s * 18), (104, cy + s * 40), (92, cy + s * 38), (96, cy + s * 14)]
        d.polygon(sc(pf), fill=WH, outline=OL)
        g = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(g).line(sc([(104, cy + s * 40), (92, cy + s * 38)]), fill=RO, width=lw(5))
        clipped(im, g.filter(ImageFilter.GaussianBlur(1.6 * S)), pf)
        d = ImageDraw.Draw(im)
    # the tail stalk and tail, the lower lobe longer (seen from above, a little offset)
    stalk = [(66, cy - 9), (30, cy - 5), (30, cy + 5), (66, cy + 9)]
    d.polygon(sc(stalk), fill=WH, outline=OL)
    tail = [(36, cy - 4), (14, cy - 18), (8, cy - 16), (22, cy), (4, cy + 24), (12, cy + 26), (36, cy + 5)]
    d.polygon(sc(tail), fill=WH, outline=OL)
    rose_edge(im, tail, 6)
    d = ImageDraw.Draw(im)
    # the body
    d.polygon(sc(body), fill=WH, outline=OL)
    soft(im, body, [([(90, cy - 20), (186, cy + 20)], WHL[:3] + (150,)), ([(60, cy - 60), (150, cy - 30)], WHD[:3] + (90,)), ([(60, cy + 30), (150, cy + 60)], WHD[:3] + (90,))], 6)
    rose_edge(im, body, 9)
    # wing rays, faint, fanning back from the shoulders
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    for s in (-1, 1):
        for k in range(9):
            a = math.radians(95 + k * 11)
            gd.line(sc([(150, cy + s * 12), (150 + math.cos(a) * 66, cy + s * math.sin(a) * 66)]), fill=WHD[:3] + (90,), width=lw(0.9))
    clipped(im, g, body)
    salt_crust(im, [(p[0], cy + (p[1] - cy) * 0.55) for p in body if p[0] < 176], rnd, 90)
    d = ImageDraw.Draw(im)
    # the two small dorsal fins on the trunk, rose-tipped
    for x0 in (64, 48):
        df = [(x0 + 12, cy - 2), (x0 - 4, cy - 10), (x0 - 2, cy + 2)]
        d.polygon(sc(df), fill=WHL, outline=OL)
        d.line(sc([(x0 - 4, cy - 10), (x0 + 2, cy - 6)]), fill=ROD, width=lw(1.4))
    # the cope: a fringe of skin lobes round the front of the head, streaming back along the sides
    for k in range(15):
        a = math.radians(-80 + k * (160 / 14.0))
        hx, hy = 168 + math.cos(a) * 20, cy + math.sin(a) * 30
        ox, oy = math.cos(a) * 7, math.sin(a) * 7
        lobe = [(hx - oy * 0.4, hy + ox * 0.4), (hx + ox, hy + oy), (hx + oy * 0.4, hy - ox * 0.4)]
        d.polygon(sc(lobe), fill=ROL, outline=OL)
    # the mitre: a tall cleft crest on the crown, between and behind the eyes, two peaks with a cleft, gold-banded
    mx = 160
    mit = [(mx - 18, cy - 11), (mx + 4, cy - 10), (mx + 16, cy - 5), (mx + 6, cy), (mx + 16, cy + 5), (mx + 4, cy + 10), (mx - 18, cy + 11), (mx - 14, cy)]
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).polygon(sc([(p[0] - 3, p[1] + 3) for p in mit]), fill=(60, 30, 40, 150))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(1.5 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc(mit), fill=RO, outline=OL)
    d.polygon(sc([(mx - 16, cy - 9), (mx + 3, cy - 8), (mx + 12, cy - 4.5), (mx + 4, cy - 1), (mx - 13, cy - 1)]), fill=ROL)   # its lit side
    d.line(sc([(mx - 16, cy - 10), (mx + 4, cy - 9), (mx + 15, cy - 5)]), fill=GOLD, width=lw(1.8))
    d.line(sc([(mx - 16, cy + 10), (mx + 4, cy + 9), (mx + 15, cy + 5)]), fill=GOLD, width=lw(1.8))
    d.line(sc([(mx - 14, cy), (mx + 5, cy)]), fill=GOLD, width=lw(1.8))
    d.line(sc([(mx - 6, cy - 6), (mx - 6, cy + 6)]), fill=GOLD, width=lw(1.8))   # the cross on it
    d.line(sc([(mx - 10, cy - 3), (mx - 2, cy - 3)]), fill=GOLD, width=lw(1.4))
    # the eyes, on top of the head, ahead of the spiracles
    for s in (-1, 1):
        ex, ey = 174, cy + s * 13
        d.ellipse(sc([(ex - 4.5, ey - 3.5), (ex + 4.5, ey + 3.5)]), fill=ROD, outline=OL)
        d.ellipse(sc([(ex - 3, ey - 2.4), (ex + 3, ey + 2.4)]), fill=(60, 140, 160, 255))
        d.ellipse(sc([(ex - 1.2, ey - 2), (ex + 1.6, ey + 2)]), fill=(10, 10, 14, 255))
        d.ellipse(sc([(ex + 0.6, ey - 2), (ex + 1.8, ey - 0.8)]), fill=(255, 255, 255, 230))
        d.ellipse(sc([(ex - 13, ey + s * 2 - 2), (ex - 8, ey + s * 2 + 2)]), fill=ROD, outline=OL)   # spiracle
    # the gill slits, a row along each side behind the head
    for s in (-1, 1):
        for k in range(5):
            gx = 142 - k * 4
            d.line(sc([(gx, cy + s * 24), (gx - 1.5, cy + s * 31)]), fill=ROD, width=lw(1.2))
    return im


def head_trophy():
    big = new(); d = ImageDraw.Draw(big)
    # the block of rose salt, a crystal cube cut square, translucent, with fracture planes
    d.polygon(sc([(48, 150), (176, 150), (192, 170), (64, 170)]), fill=ROL, outline=OL)          # top face
    d.polygon(sc([(48, 150), (64, 170), (64, 214), (48, 194)]), fill=ROD, outline=OL)            # left face
    d.polygon(sc([(64, 170), (192, 170), (192, 214), (64, 214)]), fill=RO, outline=OL)           # front face
    g = Image.new('RGBA', big.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    for k in range(6):
        x = 74 + k * 20
        gd.line(sc([(x, 172), (x + 10, 212)]), fill=(255, 236, 236, 110), width=lw(1.2))
    gd.line(sc([(66, 190), (190, 184)]), fill=(150, 70, 84, 120), width=lw(1.0))
    big.alpha_composite(g)
    d = ImageDraw.Draw(big)
    # the head on it, seen from above and a little in front: the front of the body crop, turned to face us
    fish = bishop_top(random.Random(4901))
    crop = fish.crop((120 * S, 40 * S, 224 * S, 184 * S)).rotate(90, expand=True)
    crop = crop.resize((int(crop.size[0] * 1.3), int(crop.size[1] * 1.0)), Image.LANCZOS)
    cut = Image.new('L', crop.size, 0)
    ImageDraw.Draw(cut).rectangle([0, 0, crop.size[0], crop.size[1]], fill=255)
    bb = crop.getbbox()
    crop = crop.crop(bb)
    big.alpha_composite(crop, (int((120 - crop.size[0] / S / 2) * S), int((164 - crop.size[1] / S) * S)))
    d = ImageDraw.Draw(big)
    # a gold cord hanging off the front of the block, the way a mitre's lappets hang
    for x in (98, 140):
        d.line(sc([(x, 168), (x - 2, 196), (x + 1, 206)]), fill=GOLD, width=lw(2.4))
        d.polygon(sc([(x - 4, 204), (x + 5, 204), (x + 3, 212), (x - 2, 212)]), fill=GOLD, outline=OL)
    out = outlined(big, 0.6)
    return out.resize((256, 256), Image.LANCZOS)


def baked_dish():
    rnd = random.Random(4903)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 24), (126, 118)]), fill=(20, 14, 10, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # an oval board of pale wood
    d.ellipse(sc([(4, 18), (122, 112)]), fill=(196, 150, 100, 255), outline=OL, width=lw(1.6))
    for k in range(5):
        d.arc(sc([(10 + k * 4, 24 + k * 5), (116 - k * 4, 106 - k * 5)]), 200, 330, fill=(170, 124, 80, 255), width=lw(0.8))
    # the salt crust, rose-white, shaped over the fish, cracked open in the middle
    crust = blob(64, 62, 50, 30, 60)
    d.polygon(sc(crust), fill=(240, 220, 216, 255), outline=OL)
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    for _ in range(180):
        x, y = rnd.uniform(14, 114), rnd.uniform(32, 92)
        r = rnd.uniform(0.6, 1.6)
        gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([WHL, ROL, (220, 196, 192, 255), (255, 255, 255, 255)]))
    clipped(im, g, crust)
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(22, 36), (80, 60)]), fill=(255, 255, 255, 120))
    gd.ellipse(sc([(50, 74), (120, 100)]), fill=(150, 96, 100, 110))
    clipped(im, g.filter(ImageFilter.GaussianBlur(5 * S)), crust)
    d = ImageDraw.Draw(im)
    for _ in range(9):   # cracks running out from the opening
        a = rnd.uniform(0, 2 * math.pi); x, y = 66 + math.cos(a) * 26, 62 + math.sin(a) * 14; ps = [(x, y)]
        for k in range(3):
            a += rnd.uniform(-0.5, 0.5); x += math.cos(a) * 6; y += math.sin(a) * 4; ps.append((x, y))
        d.line(sc(ps), fill=(150, 110, 110, 255), width=lw(0.9))
    # the opening: crust lifted back, white flesh flaking, steam
    hole = blob(66, 62, 26, 14, 30)
    d.polygon(sc(hole), fill=(248, 244, 236, 255), outline=(150, 120, 110, 255))
    for k in range(6):
        x = 46 + k * 7.5
        d.arc(sc([(x - 4, 52), (x + 4, 72)]), 250, 290, fill=(210, 196, 180, 255), width=lw(1.0))
    d.polygon(sc(blob(54, 58, 6, 3, 12)), fill=(238, 200, 196, 255), outline=(170, 120, 120, 255))   # a rose edge of skin
    for k, (x, y) in enumerate([(40, 48), (92, 50), (88, 76), (42, 76)]):   # broken crust shards, lifted
        sh2 = [(x - 9, y - 1), (x - 2, y - 6), (x + 8, y - 4), (x + 4, y + 1), (x + 9, y + 5), (x - 5, y + 4)]
        d.polygon(sc(sh2), fill=(236, 214, 210, 255), outline=OL)
        d.line(sc([(x - 7, y - 2), (x + 7, y - 4)]), fill=(255, 255, 255, 255), width=lw(1.0))
    # a lemon wedge, a sprig of rosemary
    d.pieslice(sc([(96, 86), (118, 108)]), 180, 360, fill=(250, 220, 80, 255), outline=OL)
    d.line(sc([(16, 92), (36, 84)]), fill=(70, 110, 60, 255), width=lw(1.2))
    for k in range(6):
        x, y = 18 + k * 3.2, 91 - k * 1.3
        d.line(sc([(x, y), (x + 1, y - 4)]), fill=(90, 140, 70, 255), width=lw(1.0))
        d.line(sc([(x, y), (x + 1, y + 4)]), fill=(90, 140, 70, 255), width=lw(1.0))
    g = dnew(); gd = ImageDraw.Draw(g)   # steam
    for x in (56, 68, 78):
        gd.line(sc(spline([(x, 56), (x - 4, 44), (x + 3, 32), (x - 2, 18)], 8)), fill=(255, 255, 255, 120), width=lw(2.4))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(1.2 * S)))
    return dsave(im, 'SignatureBishop')


def kobujime_dish():
    rnd = random.Random(4904)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).rounded_rectangle(sc([(12, 20), (124, 116)]), radius=6 * S, fill=(20, 14, 10, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # a long black slate
    d.rounded_rectangle(sc([(6, 14), (120, 110)]), radius=5 * S, fill=(44, 44, 48, 255), outline=OL, width=lw(1.4))
    # a sheet of kelp, dark olive and glossy, crinkled
    kelp = [(16, 26), (108, 24), (110, 98), (18, 100)]
    d.polygon(sc(kelp), fill=(70, 80, 40, 255), outline=(30, 36, 18, 255))
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    for k in range(8):
        y = 30 + k * 9
        gd.line(sc([(18, y), (60, y + 2), (108, y - 1)]), fill=(120, 130, 70, 100), width=lw(1.2))
    clipped(im, g, kelp)
    d = ImageDraw.Draw(im)
    # three rows of slices, laid like pews, each slice white blushed rose with a grain
    for row in range(3):
        y = 38 + row * 21
        for k in range(6):
            x = 24 + k * 13.5
            sl = [(x, y - 7), (x + 12, y - 8), (x + 14, y + 6), (x + 2, y + 7)]
            d.polygon(sc(sl), fill=(250, 232, 230, 255), outline=(170, 130, 130, 255))
            gg = Image.new('RGBA', im.size, (0, 0, 0, 0)); ggd = ImageDraw.Draw(gg)
            ggd.line(sc([(x + 1, y + 6), (x + 13, y + 5)]), fill=RO, width=lw(3))
            clipped(im, gg.filter(ImageFilter.GaussianBlur(1.2 * S)), sl)
            d = ImageDraw.Draw(im)
            for j in range(3):
                d.line(sc([(x + 3 + j * 3.5, y - 6), (x + 4 + j * 3.5, y + 5)]), fill=(230, 206, 204, 255), width=lw(0.6))
    # flakes of the cathedral's rose salt scattered on them, wasabi and a curl of kelp at the end
    for _ in range(22):
        x, y = rnd.uniform(24, 104), rnd.uniform(30, 92)
        r = rnd.uniform(0.7, 1.4)
        d.rectangle(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([ROL, WHL, RO]))
    d.polygon(sc(blob(110, 104, 7, 5, 12)), fill=(150, 190, 80, 255), outline=OL)
    d.ellipse(sc([(106, 100), (110, 103)]), fill=(200, 230, 140, 255))
    return dsave(im, 'SignatureBishopKobujime')


if __name__ == '__main__' or True:
    b = outlined(bishop_top(random.Random(4901)), 0.6)
    save_all('Fish_Pit_Bishop', b, b.rotate(90))
    head_trophy().save(os.path.join(T, 'Cesspit', 'PitBishopHead.png'))
    baked_dish(); kobujime_dish()
