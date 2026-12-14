# The Glazier (leviathan 50, the glass garden, 14 Dec): a glass octopus as big as a petal bed, so clear the sand shows
# through her; all that shows is her two long lantern eyes, the dark spindle of her gut and the silver threads of her
# nerves, and a glass flower lit in the curl of one arm. Side view swimming east, the mantle behind and the arms
# trailing under it; top view with the arms splayed in a star round her. Also her eyes under a bell jar
# (OS_PitGlazierHead) and her two dishes: glazed glazier (lacquered arms on a dark plate, the glaze glassy) and glazier
# sashimi (clear slices on a sheet of glass, yuzu).
#   python art_glazier.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

GL, GLD, GLL = (190, 236, 248, 120), (120, 190, 214, 200), (236, 252, 255, 210)   # the glass of her, its edge, its glint
NERVE = (214, 220, 236, 255)
GUT, GUTD = (176, 104, 54, 255), (100, 54, 26, 255)
LAMP, LAMPL = (255, 214, 110, 255), (255, 246, 200, 255)
EYE, EYED = (60, 74, 96, 255), (20, 24, 34, 255)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def clipped(im, layer, pts):
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    layer.putalpha(ImageChops.multiply(layer.split()[3], m))
    im.alpha_composite(layer)


def glass(im, pts, edge=1.4, glint=None):
    """A shape of clear glass: a pale see-through fill, a brighter rim, a soft glint along one side."""
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    gd.polygon(sc(pts), fill=GL)
    im.alpha_composite(g)
    r = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(r).line(sc(pts + [pts[0]]), fill=GLL, width=lw(3.5), joint='curve')
    clipped(im, r.filter(ImageFilter.GaussianBlur(1.4 * S)), pts)
    ImageDraw.Draw(im).line(sc(pts + [pts[0]]), fill=GLD, width=lw(edge), joint='curve')
    if glint:
        h = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(h).line(sc(glint), fill=(255, 255, 255, 220), width=lw(2.2), joint='curve')
        im.alpha_composite(h.filter(ImageFilter.GaussianBlur(0.6 * S)))


def arm(base, ang, L, w0, curl, n=18):
    """An arm as a tapering polygon along a curling path, plus its path."""
    path = []; x, y = base; a = ang
    for k in range(n + 1):
        path.append((x, y))
        t = k / float(n)
        a += curl * (0.3 + 1.6 * t * t) / n
        x += math.cos(a) * L / n; y += math.sin(a) * L / n
    left, right = [], []
    for k, (px, py) in enumerate(path):
        t = k / float(n)
        q = path[min(k + 1, n)]; p0 = path[max(k - 1, 0)]
        dx, dy = q[0] - p0[0], q[1] - p0[1]; m = math.hypot(dx, dy) or 1
        nx, ny = -dy / m, dx / m
        w = w0 * (1 - t) + 0.6
        left.append((px + nx * w, py + ny * w)); right.append((px - nx * w, py - ny * w))
    return left + right[::-1], path


def suckers(d, path, every=2, r=1.2, side=1):
    for k in range(1, len(path) - 2, every):
        (x0, y0), (x1, y1) = path[k], path[k + 1]
        m = math.hypot(x1 - x0, y1 - y0) or 1
        nx, ny = -(y1 - y0) / m, (x1 - x0) / m
        rr = r * (1 - k / float(len(path)))
        cx, cy = x0 + nx * side * rr * 1.6, y0 + ny * side * rr * 1.6
        d.ellipse(sc([(cx - rr, cy - rr), (cx + rr, cy + rr)]), outline=GLL, width=lw(0.7))


def flower(im, x, y, r=7, rot=0, glow=True):
    """A glass flower with its light lit in the cup."""
    if glow:
        g = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(g).ellipse(sc([(x - r * 2.2, y - r * 2.2), (x + r * 2.2, y + r * 2.2)]), fill=(255, 220, 120, 110))
        im.alpha_composite(g.filter(ImageFilter.GaussianBlur(4 * S)))
    for k in range(5):
        a = math.radians(rot + k * 72)
        px, py = x + math.cos(a) * r * 0.9, y + math.sin(a) * r * 0.9
        pet = [(x + math.cos(a + 0.5) * r * 0.3, y + math.sin(a + 0.5) * r * 0.3), (px + math.cos(a + 0.6) * r * 0.5, py + math.sin(a + 0.6) * r * 0.5),
               (x + math.cos(a) * r * 1.4, y + math.sin(a) * r * 1.4), (px + math.cos(a - 0.6) * r * 0.5, py + math.sin(a - 0.6) * r * 0.5), (x + math.cos(a - 0.5) * r * 0.3, y + math.sin(a - 0.5) * r * 0.3)]
        glass(im, pet, 1.0)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(x - r * 0.4, y - r * 0.4), (x + r * 0.4, y + r * 0.4)]), fill=LAMP, outline=(180, 120, 40, 255))
    d.ellipse(sc([(x - r * 0.18, y - r * 0.22), (x + r * 0.1, y + r * 0.05)]), fill=LAMPL)


def lantern_eye(d, cx, cy, w, h, ang=0):
    """Her long eye standing up off the head like a lantern pane: a tall dark rectangle with rounded ends and a silver rim."""
    ca, sa = math.cos(ang), math.sin(ang)
    def R(px, py): return (cx + px * ca - py * sa, cy + px * sa + py * ca)
    box = [R(-w, -h), R(w, -h), R(w, h), R(-w, h)]
    d.polygon(sc(box), fill=EYE, outline=EYED)
    d.polygon(sc([R(-w * 0.6, -h * 0.85), R(w * 0.2, -h * 0.85), R(w * 0.2, h * 0.3), R(-w * 0.6, h * 0.3)]), fill=(96, 116, 146, 255))
    d.line(sc([R(-w * 0.4, -h * 0.7), R(-w * 0.4, -h * 0.1)]), fill=(230, 240, 255, 255), width=lw(1.2))
    d.line(sc(box + [box[0]]), fill=NERVE, width=lw(1.0))


def glazier_side(rnd):
    """Facing east: the clear bag of the mantle behind and above, the head with the lantern eyes, the arms trailing
    back under her with webbing between, one arm curled forward round a lit flower."""
    im = new(); d = ImageDraw.Draw(im)
    hx, hy = 150, 100
    # the arms: seven trailing back and down, one curled forward holding a flower
    arms = []
    for k in range(7):
        a = math.radians(138 + k * 9)
        poly, path = arm((hx - 4 + k * 1.5, hy + 14 + k * 1.2), a, 70 + rnd.uniform(-8, 22), 6.5, (2.6 if k % 2 else -2.2) + rnd.uniform(-0.8, 0.8))
        arms.append((poly, path))
    # the web between the arms' roots
    web = [(hx + 8, hy + 12)] + [a[1][7] for a in arms] + [(hx - 20, hy + 6)]
    glass(im, web, 0.8)
    for poly, path in arms:
        glass(im, poly, 1.0)
    d = ImageDraw.Draw(im)
    for poly, path in arms[::2]:
        suckers(d, path, 2, 1.6, 1)
    poly, path = arm((hx + 10, hy + 16), math.radians(40), 46, 6, -4.2)
    glass(im, poly, 1.0)
    d = ImageDraw.Draw(im)
    suckers(d, path, 2, 1.6, -1)
    flower(im, path[-4][0] + 2, path[-4][1] - 6, 7, 20, False)
    # the mantle: a long clear bag up and back
    mant = []
    for t in range(0, 61):
        a = math.radians(t * 6)
        rx, ry = 46, 34
        x = 98 + math.cos(a) * rx; y = 80 + math.sin(a) * ry
        mant.append((x, y))
    head = blob(hx, hy, 22, 20, 24)
    glass(im, mant, 1.4, [(70, 58), (98, 48), (126, 54)])
    glass(im, head, 1.4, [(140, 84), (156, 82)])
    d = ImageDraw.Draw(im)
    # the gut: a dark spindle standing slantwise in the middle of her, with its glint
    gut = [(96, 64), (106, 72), (112, 90), (106, 104), (98, 108), (92, 96), (90, 78)]
    d.polygon(sc(gut), fill=GUT, outline=GUTD)
    soft(im, gut, [([(92, 66), (102, 86)], (230, 160, 100, 200))], 3)
    d = ImageDraw.Draw(im)
    d.line(sc([(98, 70), (101, 84)]), fill=(255, 220, 180, 255), width=lw(1.2))
    # the nerves: silver threads from the eyes back to the gut and down into the arms
    for k, (tx, ty) in enumerate([(108, 88), (112, 76), (128, 116), (118, 120), (140, 122)]):
        d.line(sc(spline([(hx + 2, hy - 4), ((hx + tx) / 2, (hy + ty) / 2 + (k - 2) * 3), (tx, ty)], 6)), fill=NERVE, width=lw(0.9))
    # the lantern eyes: two tall dark panes standing up off the head, one behind the other
    lantern_eye(d, hx + 4, hy - 18, 4.2, 11, math.radians(8))
    lantern_eye(d, hx + 12, hy - 15, 4.6, 12, math.radians(12))
    return im


def glazier_top(rnd):
    """Facing north, from above: eight arms splayed in a star with the web between, the mantle a long clear oval behind
    the head, the two eyes standing either side at the front, the gut dark in the middle, a flower held out in front."""
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 104
    arms = []
    for k in range(8):
        a = math.radians(-112 + k * 32 + rnd.uniform(-6, 6))
        if k == 0 or k == 7: a = math.radians(-112 + k * 32)
        poly, path = arm((cx + math.cos(a) * 10, cy + math.sin(a) * 10), a, 78 + rnd.uniform(-8, 8), 6.5, rnd.uniform(-1.6, 1.6))
        arms.append((poly, path))
    web = [a[1][6] for a in arms]
    glass(im, web, 0.8)
    for poly, path in arms:
        glass(im, poly, 1.0)
    d = ImageDraw.Draw(im)
    for poly, path in arms:
        suckers(d, path, 3, 1.4, 1)
    flower(im, arms[3][1][-3][0], arms[3][1][-3][1], 7, 0, False)
    mant = blob(cx, cy + 32, 26, 40, 30)
    head = blob(cx, cy, 20, 16, 24)
    glass(im, mant, 1.4, [(cx - 18, cy + 18), (cx - 16, cy + 46)])
    glass(im, head, 1.4)
    d = ImageDraw.Draw(im)
    gut = [(cx, cy + 14), (cx + 7, cy + 28), (cx + 5, cy + 44), (cx, cy + 50), (cx - 5, cy + 44), (cx - 7, cy + 28)]
    d.polygon(sc(gut), fill=GUT, outline=GUTD)
    soft(im, gut, [([(cx - 6, cy + 18), (cx + 1, cy + 36)], (230, 160, 100, 200))], 3)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        for tx, ty in [(cx + s * 4, cy + 22), (cx + s * 22, cy - 22), (cx + s * 26, cy + 8)]:
            d.line(sc(spline([(cx + s * 12, cy - 2), ((cx + s * 12 + tx) / 2, (cy + ty) / 2 + 3), (tx, ty)], 6)), fill=NERVE, width=lw(0.9))
        lantern_eye(d, cx + s * 13, cy - 4, 3.4, 9, math.radians(s * 10))
    return im


def head_trophy():
    big = new(); d = ImageDraw.Draw(big)
    # a plinth of glass sand, a round dark base
    d.ellipse(sc([(52, 186), (172, 214)]), fill=(70, 60, 54, 255), outline=OL)
    d.rectangle(sc([(52, 178), (172, 200)]), fill=(90, 78, 68, 255))
    d.ellipse(sc([(52, 166), (172, 192)]), fill=(214, 206, 186, 255), outline=OL)
    for _ in range(60):
        x, y = random.uniform(62, 162), random.uniform(170, 188)
        d.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=(255, 255, 255, 255))
    # the two eyes standing on it, the silver knot of nerve between
    for s in (-1, 1):
        d.line(sc(spline([(112, 168), (112 + s * 8, 150), (112 + s * 18, 136)], 6)), fill=NERVE, width=lw(1.8))
        lantern_eye(d, 112 + s * 20, 116, 9, 24, math.radians(s * 8))
    d.ellipse(sc([(104, 152), (120, 168)]), fill=NERVE, outline=(140, 146, 170, 255))
    d.line(sc([(106, 160), (118, 158)]), fill=(150, 156, 180, 255), width=lw(1))
    # the bell jar over all of it, with a knob on top and glints
    jar = []
    for t in range(0, 41):
        a = math.radians(180 + t * 4.5)
        jar.append((112 + math.cos(a) * 54, 92 + math.sin(a) * 54))
    jar = [(58, 180)] + jar + [(166, 180)]
    g = Image.new('RGBA', big.size, (0, 0, 0, 0)); ImageDraw.Draw(g).polygon(sc(jar), fill=(200, 236, 250, 70))
    big.alpha_composite(g)
    d = ImageDraw.Draw(big)
    d.line(sc(jar), fill=GLD, width=lw(1.8))
    d.ellipse(sc([(104, 28), (120, 42)]), fill=GL[:3] + (200,), outline=GLD, width=lw(1.4))
    h = Image.new('RGBA', big.size, (0, 0, 0, 0)); hd = ImageDraw.Draw(h)
    hd.line(sc(spline([(70, 160), (66, 110), (84, 66)], 8)), fill=(255, 255, 255, 220), width=lw(3))
    hd.line(sc(spline([(152, 90), (158, 120)], 4)), fill=(255, 255, 255, 160), width=lw(2))
    big.alpha_composite(h.filter(ImageFilter.GaussianBlur(0.8 * S)))
    # the light the eyes hold
    g = Image.new('RGBA', big.size, (0, 0, 0, 0)); ImageDraw.Draw(g).ellipse(sc([(80, 90), (144, 150)]), fill=(255, 220, 130, 60))
    big.alpha_composite(g.filter(ImageFilter.GaussianBlur(8 * S)))
    out = outlined(big, 0.6)
    return out.resize((256, 256), Image.LANCZOS)


def glazed_dish():
    rnd = random.Random(5003)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 26), (126, 120)]), fill=(20, 14, 10, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # a round black lacquer plate with a red rim
    d.ellipse(sc([(4, 18), (122, 114)]), fill=(150, 34, 30, 255), outline=OL, width=lw(1.6))
    d.ellipse(sc([(10, 24), (116, 108)]), fill=(28, 24, 26, 255))
    # three arms curled on it, lacquered amber-brown with a glassy glaze, grill marks, suckers along the edge
    for k, (x, y, a, c) in enumerate([(24, 70, -0.4, 3.2), (34, 44, 0.2, -3.0), (36, 88, -0.2, 2.6)]):
        poly, path = arm((x, y), a, 50, 7, c, 16)
        d.polygon(sc(poly), fill=(150, 70, 30, 255), outline=(70, 30, 14, 255))
        g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
        gd.line(sc(path), fill=(220, 130, 60, 200), width=lw(4))
        clipped(im, g.filter(ImageFilter.GaussianBlur(1.6 * S)), poly)
        d = ImageDraw.Draw(im)
        for j in range(2, len(path) - 3, 4):
            px, py = path[j]
            d.line(sc([(px - 3, py - 3), (px + 3, py + 3)]), fill=(60, 26, 12, 255), width=lw(1.2))
        for j in range(1, len(path) - 3, 2):
            px, py = poly[len(poly) - 1 - j]
            d.ellipse(sc([(px - 1.3, py - 1.3), (px + 1.3, py + 1.3)]), fill=(240, 200, 170, 255), outline=(120, 60, 30, 255))
        h = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(h).line(sc(path[2:-4]), fill=(255, 250, 230, 230), width=lw(1.0))
        im.alpha_composite(h)
        d = ImageDraw.Draw(im)
    # glaze pooled on the plate, sesame, a glass flower of sugar on the side
    d.polygon(sc(blob(86, 86, 14, 6, 14)), fill=(120, 54, 20, 255))
    d.line(sc([(78, 84), (90, 83)]), fill=(240, 170, 110, 255), width=lw(1.0))
    for _ in range(18):
        x, y = rnd.uniform(26, 98), rnd.uniform(36, 96)
        d.ellipse(sc([(x - 0.8, y - 0.5), (x + 0.8, y + 0.5)]), fill=(246, 236, 210, 255))
    flower(im, 98, 46, 7, 10)
    return dsave(im, 'SignatureGlazier')


def sashimi_dish():
    rnd = random.Random(5004)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).rounded_rectangle(sc([(12, 22), (124, 116)]), radius=6 * S, fill=(20, 14, 10, 90))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # a dark slate, a sheet of glass laid on it
    d.rounded_rectangle(sc([(6, 14), (120, 110)]), radius=5 * S, fill=(40, 44, 52, 255), outline=OL, width=lw(1.4))
    sheet = [(16, 22), (112, 20), (110, 102), (14, 100)]
    glass(im, sheet, 1.2, [(20, 30), (40, 24)])
    d = ImageDraw.Draw(im)
    # the slices in a fan, clear, seen only by their rims and the glint
    for k in range(11):
        a = math.radians(200 + k * 14)
        x, y = 60 + math.cos(a) * 24, 64 + math.sin(a) * 22
        sl = [(60 + math.cos(a - 0.12) * 8, 64 + math.sin(a - 0.12) * 8), (x + math.cos(a - 0.16) * 12, y + math.sin(a - 0.16) * 12),
              (x + math.cos(a + 0.16) * 12, y + math.sin(a + 0.16) * 12), (60 + math.cos(a + 0.12) * 8, 64 + math.sin(a + 0.12) * 8)]
        g = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(g).polygon(sc(sl), fill=(230, 240, 246, 120))
        im.alpha_composite(g)
        d = ImageDraw.Draw(im)
        d.line(sc(sl + [sl[0]]), fill=(170, 200, 220, 255), width=lw(0.8))
        d.line(sc([sl[1], sl[2]]), fill=(214, 150, 160, 255), width=lw(1.4))      # the faint pink of the skin's edge
        h = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(h).line(sc([sl[0], sl[1]]), fill=(255, 255, 255, 220), width=lw(0.9))
        im.alpha_composite(h)
    # yuzu half, a curl of its zest, a dot of the lights' oil, a little glass flower
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(84, 76), (104, 96)]), fill=(250, 210, 60, 255), outline=OL)
    d.ellipse(sc([(87, 79), (101, 93)]), fill=(252, 234, 150, 255))
    for k in range(6):
        a = math.radians(k * 60)
        d.line(sc([(94, 86), (94 + math.cos(a) * 6, 86 + math.sin(a) * 6)]), fill=(236, 196, 80, 255), width=lw(0.8))
    d.line(sc(spline([(22, 88), (30, 84), (34, 92), (42, 88)], 6)), fill=(240, 200, 40, 255), width=lw(1.6))
    for x, y in [(52, 58), (70, 72), (60, 46)]:
        d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=LAMP)
    flower(im, 100, 34, 6, 30)
    return dsave(im, 'SignatureGlazierSashimi')


if __name__ == '__main__' or True:
    side = outlined(glazier_side(random.Random(5001)), 0.6)
    top = outlined(glazier_top(random.Random(5002)), 0.6)
    save_all('Fish_Pit_Glazier', side, top)
    head_trophy().save(os.path.join(T, 'Cesspit', 'PitGlazierHead.png'))
    glazed_dish(); sashimi_dish()
