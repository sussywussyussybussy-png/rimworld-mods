# The Swallow (leviathan 51, the upside-down sea, 14 Dec): a sea swallow, the blue dragon Glaucus, as long as a lifeboat,
# floating belly-up, silver-blue and deep blue in bands, three pairs of great fans of finger-like cerata spread from its
# sides like wings, every finger tipped with stolen stings. Flat, so drawn from above facing east for both views. Also
# its wings spread in a driftwood frame (OS_PitSwallowWings) and its two dishes: sea swallow tempura (crisp battered
# fingers fanned like a wing on a dark plate, lime) and swallow somen (pale blue noodles in a glass bowl of iced water,
# a cup of dipping broth).
#   python art_swallow.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

DB, DBD, DBL = (40, 80, 190, 255), (18, 36, 110, 255), (110, 160, 240, 255)
SB, SBL = (170, 196, 230, 255), (232, 242, 255, 255)
VIO = (170, 110, 240, 255)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def clipped(im, layer, pts):
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    layer.putalpha(ImageChops.multiply(layer.split()[3], m))
    im.alpha_composite(layer)


def finger(d, x, y, ang, L, w, col=DB, tip=VIO):
    """One ceras: a tapering finger, dark blue, with a pale stripe and a violet sting-tip."""
    ca, sa = math.cos(ang), math.sin(ang)
    nx, ny = -sa, ca
    pts = [(x + nx * w, y + ny * w), (x + ca * L * 0.85 + nx * w * 0.6, y + sa * L * 0.85 + ny * w * 0.6), (x + ca * L, y + sa * L),
           (x + ca * L * 0.85 - nx * w * 0.6, y + sa * L * 0.85 - ny * w * 0.6), (x - nx * w, y - ny * w)]
    d.polygon(sc(pts), fill=col, outline=OL)
    d.line(sc([(x + ca * 2, y + sa * 2), (x + ca * L * 0.8, y + sa * L * 0.8)]), fill=DBL, width=lw(0.8))
    d.ellipse(sc([(x + ca * L - 1.6, y + sa * L - 1.6), (x + ca * L + 1.6, y + sa * L + 1.6)]), fill=tip, outline=OL)


def fan(d, x, y, base, spread, n, L, w, rnd):
    for k in range(n):
        a = base + (k / float(n - 1) - 0.5) * spread
        finger(d, x, y, a, L * rnd.uniform(0.8, 1.05), w)


def swallow_top(rnd):
    """Facing east: the long body down the middle tapering to a point behind, the blunt head with its little horns,
    and three pairs of fans of cerata out on stalks, the first pair the biggest."""
    im = new(); d = ImageDraw.Draw(im)
    cy = 112
    spine = [(196 - t * 8.6, cy) for t in range(21)]
    # the fans first, under the body; each on a short stalk
    for k, (x, L, n, spread) in enumerate(((150, 44, 9, 1.3), (110, 36, 8, 1.2), (78, 26, 7, 1.1))):
        for s in (-1, 1):
            sx, sy = x, cy + s * 18
            d.line(sc([(x, cy + s * 6), (sx, sy)]), fill=OL, width=lw(5.4)); d.line(sc([(x, cy + s * 6), (sx, sy)]), fill=SB, width=lw(3.6))
            fan(d, sx, sy, math.radians(90 * s + 20 * s * -1 + 18), spread, n, L, 2.6, rnd) if s > 0 else fan(d, sx, sy, math.radians(-90 + 18), spread, n, L, 2.6, rnd)
    tp, bt = nosed(spine, [24, 26, 22, 16, 10, 5, 1], 0.08)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, DB), 1.0)
    st = new(); sd = ImageDraw.Draw(st)
    sd.line(sc(spine[1:-2]), fill=SB, width=lw(10))           # the silver-blue band down the belly
    sd.line(sc(spine[1:-2]), fill=SBL, width=lw(3))
    for s in (-1, 1): sd.line(sc([(p[0], p[1] + s * 8) for p in spine[1:-3]]), fill=DBD, width=lw(2.4))
    out.alpha_composite(clip_to(st.filter(ImageFilter.GaussianBlur(0.8 * S)), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the head: two little rhinophores and the oral tentacles, and a pair of tiny eyes
    hx = spine[0][0]
    for s in (-1, 1):
        d.polygon(sc([(hx - 6, cy + s * 4), (hx + 6, cy + s * 12), (hx - 2, cy + s * 6)]), fill=DB, outline=OL)
        d.polygon(sc([(hx - 14, cy + s * 6), (hx - 8, cy + s * 16), (hx - 12, cy + s * 7)]), fill=DBL, outline=OL)
        d.ellipse(sc([(hx - 13, cy + s * 4 - 1.2), (hx - 10.6, cy + s * 4 + 1.2)]), fill=(10, 10, 20, 255))
    return im


def wings_trophy():
    big = new(); d = ImageDraw.Draw(big)
    # a long driftwood frame, grey and silvered, a pale backing
    d.rectangle(sc([(14, 52), (210, 172)]), fill=(150, 136, 116, 255), outline=OL, width=lw(1.4))
    d.rectangle(sc([(24, 62), (200, 162)]), fill=(232, 228, 214, 255), outline=OL, width=lw(1.0))
    for k in range(8):
        d.line(sc([(16, 56 + k * 15), (24, 58 + k * 15)]), fill=(110, 96, 80, 255), width=lw(0.8))
        d.line(sc([(202, 56 + k * 15), (208, 58 + k * 15)]), fill=(110, 96, 80, 255), width=lw(0.8))
    rnd = random.Random(5101)
    # three pairs of fans spread out symmetrically, pinned
    for k, (y, L, n) in enumerate(((84, 34, 9), (112, 30, 8), (140, 24, 7))):
        for s in (-1, 1):
            x = 112 + s * 12
            fan(d, x, y, math.radians(0 if s > 0 else 180), 1.3, n, L + 20, 2.8, rnd)
            d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 2)]), fill=(200, 60, 60, 255), outline=OL)   # the pin
    d.line(sc([(112, 70), (112, 156)]), fill=SB, width=lw(3))
    # a card under it
    d.rectangle(sc([(84, 176), (140, 190)]), fill=(240, 232, 210, 255), outline=OL)
    for k in range(3): d.line(sc([(90, 180 + k * 3.4), (134 - k * 6, 180 + k * 3.4)]), fill=(90, 80, 70, 255), width=lw(0.7))
    out = outlined(big, 0.6)
    return out.resize((256, 256), Image.LANCZOS)


def tempura_dish():
    rnd = random.Random(5103)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 26), (126, 120)]), fill=(20, 14, 10, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(4, 18), (122, 114)]), fill=(46, 52, 70, 255), outline=OL, width=lw(1.6))
    d.ellipse(sc([(12, 26), (114, 106)]), outline=(80, 90, 120, 255), width=lw(1.2))
    # a paper under the fan
    d.polygon(sc([(26, 40), (98, 34), (104, 96), (30, 100)]), fill=(240, 236, 222, 255), outline=(180, 170, 150, 255))
    # the battered fingers fanned like a wing from one point
    for k in range(11):
        a = math.radians(-172 + k * 11)
        x0, y0 = 86, 90
        L = 46 + rnd.uniform(-5, 3)
        ca, sa = math.cos(a), math.sin(a)
        nx, ny = -sa, ca
        pts = []
        for j in range(9):
            t = j / 8.0
            w = 3.6 * (1 - t * 0.6) + rnd.uniform(-0.7, 0.7)
            pts.append((x0 + ca * L * t + nx * w, y0 + sa * L * t + ny * w))
        pts2 = []
        for j in range(8, -1, -1):
            t = j / 8.0
            w = 3.6 * (1 - t * 0.6) + rnd.uniform(-0.7, 0.7)
            pts2.append((x0 + ca * L * t - nx * w, y0 + sa * L * t - ny * w))
        d.polygon(sc(pts + pts2), fill=(226, 186, 110, 255), outline=(140, 100, 40, 255))
        d.line(sc([(x0 + ca * 4, y0 + sa * 4), (x0 + ca * L * 0.9, y0 + sa * L * 0.9)]), fill=(250, 222, 160, 255), width=lw(0.8))
        d.ellipse(sc([(x0 + ca * L - 1.4, y0 + sa * L - 1.4), (x0 + ca * L + 1.4, y0 + sa * L + 1.4)]), fill=(80, 110, 200, 255))   # the blue showing at the tip
    for _ in range(30):
        x, y = rnd.uniform(30, 98), rnd.uniform(38, 96)
        d.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=(250, 236, 200, 255))
    d.pieslice(sc([(92, 82), (116, 106)]), 180, 360, fill=(140, 200, 70, 255), outline=OL)
    d.pieslice(sc([(95, 85), (113, 103)]), 180, 360, fill=(200, 236, 140, 255))
    return dsave(im, 'SignatureSwallow')


def somen_dish():
    rnd = random.Random(5104)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(10, 30), (124, 118)]), fill=(20, 14, 10, 90))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # a glass bowl of iced water
    g = dnew(); ImageDraw.Draw(g).ellipse(sc([(8, 22), (98, 104)]), fill=(200, 230, 245, 150))
    im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(8, 22), (98, 104)]), outline=(140, 180, 200, 255), width=lw(1.6))
    d.ellipse(sc([(14, 28), (92, 98)]), outline=(230, 246, 255, 255), width=lw(1.0))
    # the noodles, pale blue, in loose loops
    for k in range(26):
        cx, cy = 53 + rnd.uniform(-14, 14), 63 + rnd.uniform(-12, 12)
        r = rnd.uniform(8, 22)
        a0 = rnd.uniform(0, 360)
        d.arc(sc([(cx - r, cy - r * 0.7), (cx + r, cy + r * 0.7)]), a0, a0 + rnd.uniform(90, 220), fill=rnd.choice([(190, 214, 246, 255), (160, 190, 236, 255), (220, 234, 252, 255)]), width=lw(1.4))
    # ice cubes, a leaf, a cherry blossom of carrot
    for x, y in ((28, 42), (74, 82), (80, 40)):
        d.polygon(sc([(x - 6, y - 4), (x + 4, y - 6), (x + 6, y + 4), (x - 4, y + 6)]), fill=(236, 248, 255, 200), outline=(150, 190, 210, 255))
        d.line(sc([(x - 3, y - 3), (x + 2, y - 4)]), fill=(255, 255, 255, 255), width=lw(1))
    d.polygon(sc([(40, 82), (54, 74), (48, 88)]), fill=(90, 160, 80, 255), outline=OL)
    # the cup of dipping broth and a dab of ginger
    d.ellipse(sc([(94, 70), (124, 100)]), fill=(70, 50, 40, 255), outline=OL, width=lw(1.4))
    d.ellipse(sc([(98, 74), (120, 96)]), fill=(120, 76, 40, 255))
    d.ellipse(sc([(100, 76), (110, 82)]), fill=(170, 120, 70, 255))
    d.polygon(sc(blob(110, 56, 6, 4, 12)), fill=(236, 210, 140, 255), outline=OL)
    return dsave(im, 'SignatureSwallowSomen')


if __name__ == '__main__' or True:
    b = outlined(swallow_top(random.Random(5100)), 0.6)
    save_all('Fish_Pit_Swallow', b, b.rotate(90))
    wings_trophy().save(os.path.join(T, 'Cesspit', 'PitSwallowWings.png'))
    tempura_dish(); somen_dish()
