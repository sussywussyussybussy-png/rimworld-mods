# The Firmament (leviathan 53, the drowned observatory, 14 Dec): a basket star as wide as the dome, a brittle star whose
# five arms fork and fork again into thousands of fine curled tips, every tip lit faintly like a star. East: from the
# side, the arms raised round it in a basket, forking up and curling in at the tips, the little banded disc beneath.
# North: from above, the whole five-fold net spread out, a sky. Also its trophy, the disc dried with five arms coiled
# round it into a sphere like an armillary on a brass stand (OS_PitFirmamentSphere), and its two dishes: star roe
# gunkan (five gunkan of gold roe in a star on a slate) and firmament tempura (fried curled arm tips over a black plate).
#   python art_firmament.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

ARM, ARMD, ARML = (198, 146, 92, 255), (120, 80, 46, 255), (232, 196, 140, 255)
DISC, DISCD = (172, 112, 70, 255), (100, 60, 34, 255)
STAR = (220, 232, 255)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def branch(d, x, y, ang, L, w, depth, tips, spread=0.42, bend=0.0, curl=1):
    """One arm, forking: a tapered segment, then two children turned either way; at the last fork a curled tip."""
    x2, y2 = x + math.cos(ang) * L, y + math.sin(ang) * L
    d.line(sc([(x, y), (x2, y2)]), fill=ARMD, width=lw(w + 0.9))
    d.line(sc([(x, y), (x2, y2)]), fill=ARM, width=lw(w))
    if w > 1.6:   # the banding of the arm plates
        for t in (0.35, 0.7):
            bx, by = x + (x2 - x) * t, y + (y2 - y) * t
            r = w * 0.32
            d.ellipse(sc([(bx - r, by - r), (bx + r, by + r)]), fill=ARML)
    if depth == 0:
        # the curl: a little hook turned in
        r = max(1.4, L * 0.35)
        a0 = math.degrees(ang) + (90 if curl > 0 else -90)
        cx, cy = x2 + math.cos(ang + curl * math.pi / 2) * r, y2 + math.sin(ang + curl * math.pi / 2) * r
        d.arc(sc([(cx - r, cy - r), (cx + r, cy + r)]), a0 - 200 if curl > 0 else a0 - 20, a0 + 20 if curl > 0 else a0 + 200, fill=ARMD, width=lw(max(0.8, w)))
        tips.append((x2, y2))
        return
    for s in (-1, 1):
        branch(d, x2, y2, ang + s * spread + bend, L * 0.74, w * 0.72, depth - 1, tips, spread * 0.95, bend, s)


def glow_layer(size, tips, r=2.6, a=200, core=1.0):
    g = Image.new('RGBA', (size * S, size * S), (0, 0, 0, 0))
    gd = ImageDraw.Draw(g)
    for x, y in tips:
        gd.ellipse(sc([(x - r * 2.2, y - r * 2.2), (x + r * 2.2, y + r * 2.2)]), fill=STAR + (90,))
    g = g.filter(ImageFilter.GaussianBlur(2 * S))
    gd = ImageDraw.Draw(g)
    for x, y in tips:
        gd.ellipse(sc([(x - core, y - core), (x + core, y + core)]), fill=(255, 255, 255, 255))
    return g


def east_view():
    im = new(); d = ImageDraw.Draw(im)
    tips = []
    cx, cy = 128, 176
    # the far arms first, behind, darker
    for k, ang in enumerate((-2.1, -1.05)):
        branch(d, cx + (k * 2 - 1) * 10, cy - 6, ang, 22, 3.6, 4, tips, 0.4, 0.0)
    # the disc, seen edge-on: a low banded dome
    d.chord(sc([(cx - 30, cy - 18), (cx + 30, cy + 16)]), 180, 360, fill=DISC, outline=OL)
    d.rectangle(sc([(cx - 30, cy - 1), (cx + 30, cy + 6)]), fill=DISCD, outline=OL)
    for k in range(5):
        d.arc(sc([(cx - 26 + k * 2, cy - 15 + k * 3), (cx + 26 - k * 2, cy + 12 - k * 2)]), 200, 340, fill=ARML, width=lw(0.8))
    # the near arms: rising off the disc in a basket and forking up and in
    for x0, ang in ((cx - 26, -2.4), (cx + 26, -0.74), (cx - 4, -1.62)):
        branch(d, x0, cy - 4, ang, 25, 4.6, 4, tips, 0.42, 0.0)
    # arm roots hanging over the rim, the feet it walks on
    for x0 in (cx - 22, cx + 18):
        d.line(sc(spline([(x0, cy + 4), (x0 + 4, cy + 18), (x0 - 2, cy + 26)])), fill=ARMD, width=lw(4.2))
        d.line(sc(spline([(x0, cy + 4), (x0 + 4, cy + 18), (x0 - 2, cy + 26)])), fill=ARM, width=lw(3.0))
    return im, tips


def north_view():
    im = new(); d = ImageDraw.Draw(im)
    tips = []
    cx, cy = 128, 128
    for k in range(5):
        ang = -math.pi / 2 + k * 2 * math.pi / 5
        branch(d, cx + math.cos(ang) * 12, cy + math.sin(ang) * 12, ang, 24, 5.0, 4, tips, 0.48)
    # the disc: a five-lobed pentagon, ribbed toward each arm, a pale star on it
    pts = []
    for k in range(10):
        a = -math.pi / 2 + k * math.pi / 5
        r = 20 if k % 2 == 0 else 14
        pts.append((cx + math.cos(a) * r, cy + math.sin(a) * r))
    d.polygon(sc(pts), fill=DISC, outline=OL)
    for k in range(5):
        a = -math.pi / 2 + k * 2 * math.pi / 5
        d.line(sc([(cx, cy), (cx + math.cos(a) * 18, cy + math.sin(a) * 18)]), fill=ARML, width=lw(2.2))
        d.line(sc([(cx + math.cos(a + 0.5) * 9, cy + math.sin(a + 0.5) * 9), (cx + math.cos(a) * 16, cy + math.sin(a) * 16)]), fill=DISCD, width=lw(0.8))
    d.ellipse(sc([(cx - 4, cy - 4), (cx + 4, cy + 4)]), fill=DISCD, outline=OL)
    return im, tips


def sphere_trophy():
    big = new(); d = ImageDraw.Draw(big)
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(70, 196), (186, 216)]), fill=(20, 14, 10, 110))
    big.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(big)
    # a brass stand
    d.polygon(sc([(104, 206), (152, 206), (140, 190), (116, 190)]), fill=(200, 160, 70, 255), outline=OL)
    d.rectangle(sc([(124, 160), (132, 192)]), fill=(214, 172, 70, 255), outline=OL)
    cx, cy = 128, 108
    # the arms coiled into rings, like an armillary: three tilted ellipses, knobbled
    for k, (rx, ry, tilt) in enumerate(((62, 62, 0), (62, 22, 0.5), (62, 22, -0.5), (22, 62, 0))):
        pts = []
        for i in range(64):
            t = i * 2 * math.pi / 64
            px, py = math.cos(t) * rx, math.sin(t) * ry
            pts.append((cx + px * math.cos(tilt) - py * math.sin(tilt), cy + px * math.sin(tilt) + py * math.cos(tilt)))
        pts.append(pts[0])
        d.line(sc(pts), fill=ARMD, width=lw(5.2))
        d.line(sc(pts), fill=ARM, width=lw(3.6))
        for i in range(0, 64, 4):
            x, y = pts[i]
            d.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=ARML)
    # the disc in the middle, the curled tips hooked over the rings
    pts = []
    for k in range(10):
        a = -math.pi / 2 + k * math.pi / 5
        r = 18 if k % 2 == 0 else 12
        pts.append((cx + math.cos(a) * r, cy + math.sin(a) * r))
    d.polygon(sc(pts), fill=DISC, outline=OL)
    for k in range(5):
        a = -math.pi / 2 + k * 2 * math.pi / 5
        d.line(sc([(cx, cy), (cx + math.cos(a) * 16, cy + math.sin(a) * 16)]), fill=ARML, width=lw(2.0))
    out = outlined(big, 0.6)
    tips = [(cx + math.cos(a) * 62, cy + math.sin(a) * 62) for a in [i * 2 * math.pi / 10 for i in range(10)]]
    out.alpha_composite(glow_layer(256, tips, 2.0, core=0.9))
    return out.resize((256, 256), Image.LANCZOS)


def gunkan_dish():
    rnd = random.Random(5313)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 20), (124, 124)]), fill=(20, 14, 10, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # a round slate, dark blue-grey, with tiny white specks like stars
    d.ellipse(sc([(6, 10), (122, 118)]), fill=(46, 52, 70, 255), outline=OL, width=lw(1.4))
    for _ in range(40):
        x, y = rnd.uniform(14, 114), rnd.uniform(18, 110)
        if (x - 64) ** 2 / 58 ** 2 + (y - 64) ** 2 / 54 ** 2 < 0.85:
            d.ellipse(sc([(x - 0.5, y - 0.5), (x + 0.5, y + 0.5)]), fill=(220, 230, 255, 255))
    # five gunkan in a star
    for k in range(5):
        a = -math.pi / 2 + k * 2 * math.pi / 5
        x, y = 64 + math.cos(a) * 32, 62 + math.sin(a) * 30
        d.rounded_rectangle(sc([(x - 11, y - 4), (x + 11, y + 12)]), radius=4 * S, fill=(28, 46, 34, 255), outline=OL)
        d.ellipse(sc([(x - 11, y - 9), (x + 11, y + 1)]), fill=(28, 46, 34, 255), outline=OL)
        d.ellipse(sc([(x - 9, y - 8), (x + 9, y)]), fill=(240, 236, 226, 255))
        for _ in range(26):
            px, py = x + rnd.uniform(-7.5, 7.5), y - 4 + rnd.uniform(-3, 3)
            if ((px - x) / 8.5) ** 2 + ((py - y + 4) / 3.6) ** 2 > 1: continue
            d.ellipse(sc([(px - 1.3, py - 1.3), (px + 1.3, py + 1.3)]), fill=rnd.choice([(250, 190, 60, 255), (240, 160, 40, 255), (255, 214, 110, 255)]), outline=(170, 100, 20, 255))
    # a little gold star of yuzu zest in the middle
    pts = []
    for k in range(10):
        a = -math.pi / 2 + k * math.pi / 5
        r = 6 if k % 2 == 0 else 2.6
        pts.append((64 + math.cos(a) * r, 62 + math.sin(a) * r))
    d.polygon(sc(pts), fill=(250, 220, 90, 255), outline=OL)
    return dsave(im, 'SignatureFirmamentGunkan')


def tempura_dish():
    rnd = random.Random(5314)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 20), (124, 124)]), fill=(20, 14, 10, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(6, 10), (122, 118)]), fill=(22, 22, 30, 255), outline=OL, width=lw(1.4))
    d.ellipse(sc([(14, 18), (114, 110)]), fill=(14, 14, 22, 255))
    # the fried curls of its arm tips, scattered like a sky
    for _ in range(26):
        x, y = rnd.uniform(24, 104), rnd.uniform(28, 100)
        if ((x - 64) / 46) ** 2 + ((y - 64) / 42) ** 2 > 1: continue
        r = rnd.uniform(3, 6)
        a0 = rnd.uniform(0, 360)
        d.arc(sc([(x - r, y - r), (x + r, y + r)]), a0, a0 + 250, fill=(150, 96, 30, 255), width=lw(3.0))
        d.arc(sc([(x - r, y - r), (x + r, y + r)]), a0, a0 + 250, fill=(236, 186, 90, 255), width=lw(1.8))
        d.arc(sc([(x - r, y - r), (x + r, y + r)]), a0 + 30, a0 + 120, fill=(255, 230, 160, 255), width=lw(0.7))
    # salt flakes like stars and a dish of tentsuyu
    for _ in range(30):
        x, y = rnd.uniform(20, 108), rnd.uniform(24, 104)
        if ((x - 64) / 48) ** 2 + ((y - 64) / 44) ** 2 > 1: continue
        d.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=(240, 244, 255, 255))
    d.ellipse(sc([(94, 86), (118, 104)]), fill=(200, 190, 170, 255), outline=OL)
    d.ellipse(sc([(97, 88), (115, 101)]), fill=(110, 60, 30, 255))
    return dsave(im, 'SignatureFirmament')


if __name__ == '__main__' or True:
    ei, et = east_view()
    ni, nt = north_view()
    e = outlined(ei, 0.6); e.alpha_composite(glow_layer(256, et))
    n = outlined(ni, 0.6); n.alpha_composite(glow_layer(256, nt))
    save_all('Fish_Pit_Firmament', e, n)
    sphere_trophy().save(os.path.join(T, 'Cesspit', 'PitFirmamentSphere.png'))
    gunkan_dish(); tempura_dish()
