# The stratum's new life, LXVI (PitStratumLifeLXVI.cs): four night creatures for the first layer's four natural places,
# which had only four by night. The moonflower nudibranch of the drowned garden (a pale cream sea slug with two curled
# rhinophores and a crown of cerata opened like moonflowers, white trumpets with a faint green throat, glowing), the veil
# parrotfish of the blazing reef (a blue-green parrotfish with a beak of fused teeth and pink scale edges, asleep inside
# the clear mucus bubble it blows round itself at night), the cradle wrasse of the kelp cathedral (a slim bronze wrasse
# with a blue-lined face, rolled up loose in a golden kelp blade the way it sleeps) and the rimecoat snailfish of the ice
# grotto (a pink, clear, tadpole-shaped snailfish whose antifreeze slime has frozen into a glittering rime on its back).
#   python art_stratumlife66.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def glow(im, pts, r, col):
    g = new(); gd = ImageDraw.Draw(g)
    for x, y in pts: gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col)
    g = g.filter(ImageFilter.GaussianBlur(r * 0.6 * S))
    im.alpha_composite(g)


def trumpet(d, x, y, ang, ln, r):
    # a moonflower: a white trumpet opening out at the tip, a green throat
    ca, sa = math.cos(ang), math.sin(ang)
    tx, ty = x + ca * ln, y + sa * ln
    px, py = -sa, ca
    d.polygon(sc([(x + px * 2, y + py * 2), (tx + px * r, ty + py * r), (tx - px * r, ty - py * r), (x - px * 2, y - py * 2)]), fill=(236, 240, 226, 255), outline=OL)
    d.ellipse(sc([(tx - r, ty - r), (tx + r, ty + r)]), fill=(250, 252, 244, 255), outline=OL, width=lw(0.8))
    for k in range(5):
        a = k * 2 * math.pi / 5
        d.line(sc([(tx, ty), (tx + math.cos(a) * r, ty + math.sin(a) * r)]), fill=(200, 210, 190, 255), width=lw(0.6))
    d.ellipse(sc([(tx - r * 0.35, ty - r * 0.35), (tx + r * 0.35, ty + r * 0.35)]), fill=(170, 220, 140, 255))


# ---------------- the moonflower nudibranch
NU, NUD, NUL = (226, 214, 190, 255), (160, 146, 120, 255), (248, 242, 228, 255)


def nudi_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    glow(im, [(110, 100), (80, 104), (140, 102)], 26, (200, 255, 210, 60))
    d = ImageDraw.Draw(im)
    body = spline([(36, 148), (56, 128), (100, 112), (150, 112), (186, 126), (198, 146), (160, 154), (80, 156), (36, 148)], 10)
    out = outlined(layer_poly(body, NU), 1.0)
    soft(out, body, [([(70, 118), (180, 132)], NUL[:3] + (200,)), ([(50, 142), (190, 156)], NUD[:3] + (150,))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (0, 1):   # the curled rhinophores
        x0 = 176 + s * 8
        pts = spline([(x0, 124), (x0 + 2, 108), (x0 + 8, 100), (x0 + 4, 96)], 6)
        d.line(sc(pts), fill=OL, width=lw(3.2)); d.line(sc(pts), fill=NUL, width=lw(2))
    for k in range(11):   # the crown of cerata, opened like moonflowers, the far row first, then the near
        x = 60 + k * 11 + rnd.uniform(-3, 3)
        far = k % 2 == 0
        ang = -math.pi / 2 + (k - 5) * 0.2 + rnd.uniform(-0.15, 0.15)
        mid = 1 - abs(k - 5) / 6.0
        trumpet(d, x, 118 if far else 124, ang, 14 + mid * 22 + rnd.uniform(-3, 3), 6 + mid * 4)
    d.line(sc([(196, 146), (204, 150)]), fill=OL, width=lw(1.6))   # an oral tentacle
    return im


def nudi_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    glow(im, [(cx, 90), (cx, 130)], 34, (200, 255, 210, 60))
    d = ImageDraw.Draw(im)
    body = [(cx + math.cos(k * math.pi / 30) * 26, 112 + math.sin(k * math.pi / 30) * 74) for k in range(60)]
    out = outlined(layer_poly(body, NU), 1.0)
    soft(out, body, [([(cx - 8, 44), (cx + 8, 180)], NUL[:3] + (200,))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        pts = spline([(cx + s * 6, 44), (cx + s * 12, 30), (cx + s * 8, 24)], 6)
        d.line(sc(pts), fill=OL, width=lw(3.2)); d.line(sc(pts), fill=NUL, width=lw(2))
    for k in range(7):
        y = 66 + k * 16 + rnd.uniform(-3, 3)
        for s in (-1, 1):
            for j in range(2):   # two to a cluster, splayed
                a = (0 if s > 0 else math.pi) + (j - 0.5) * 0.7 * s + (y - 112) / 160.0 * s + rnd.uniform(-0.15, 0.15)
                trumpet(d, cx + s * 5, y + j * 4, a, 18 + (1 - abs(k - 3) / 4.0) * 12, 7 + (1 - abs(k - 3) / 4.0) * 3)
    return im


# ---------------- the veil parrotfish
PA, PAD, PAL = (60, 170, 160, 255), (24, 100, 100, 255), (130, 220, 200, 255)
PINK = (240, 130, 160, 255)
BEAK = (236, 236, 220, 255)


def veil(im, cx, cy, rx, ry):
    v = new(); vd = ImageDraw.Draw(v)
    vd.ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), fill=(220, 240, 255, 50), outline=(230, 245, 255, 170), width=lw(1.6))
    vd.arc(sc([(cx - rx + 8, cy - ry + 6), (cx + rx - 8, cy + ry - 6)]), 200, 260, fill=(255, 255, 255, 200), width=lw(2.2))
    for k in range(6):   # strands of the slime where the bubble's wall has thickened
        a = k * math.pi / 3 + 0.4
        vd.line(sc([(cx + math.cos(a) * rx * 0.9, cy + math.sin(a) * ry * 0.9), (cx + math.cos(a + 0.3) * rx * 0.96, cy + math.sin(a + 0.3) * ry * 0.96)]), fill=(240, 250, 255, 120), width=lw(1))
    im.alpha_composite(v)


def parrot_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(178 - t * 5.4, 116 + (t / 25) ** 2 * 3) for t in range(26)]
    top, bot, body = body_of(spine, [38, 46, 44, 36, 26, 16, 10], 0.18)
    tx, ty = spine[-1]
    tailfan(d, tx + 4, ty, 20, 28, PA, PAD, 8)
    dor = [(160, at(top, 160)[1] + 2)] + [(156 - k * 9, at(top, 156 - k * 9)[1] - 8) for k in range(10)] + [(66, at(top, 66)[1] + 2)]
    d.polygon(sc(dor), fill=PINK, outline=OL)
    out = outlined(layer_poly(body, PA), 1.0)
    sc_ = new(); sd = ImageDraw.Draw(sc_)
    for row in range(6):   # big scales, each edged pink
        for col in range(10):
            x, y = 70 + col * 11 + (row % 2) * 5, 90 + row * 9
            sd.arc(sc([(x - 6, y - 5), (x + 6, y + 5)]), 90, 270, fill=PINK[:3] + (200,), width=lw(1))
    out.alpha_composite(clip_to(sc_, body))
    soft(out, body, [([(70, 88), (170, 106)], PAL[:3] + (150,)), ([(70, 132), (170, 150)], PAD[:3] + (120,))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = max(top + bot, key=lambda q: q[0])
    d.pieslice(sc([(hx - 14, hy - 10), (hx + 4, hy + 10)]), -70, 70, fill=BEAK, outline=OL)   # the beak of fused teeth
    d.line(sc([(hx - 6, hy), (hx + 4, hy)]), fill=OL, width=lw(1))
    eye(d, hx - 22, hy - 10, 4.6, iris=(20, 30, 30, 255))
    d.line(sc([(hx - 28, hy - 4), (hx - 14, hy + 8)]), fill=PINK, width=lw(1.6))   # the face stripes
    fan(d, 144, 126, 130, 210, 22, PAL, PAD, 9)
    veil(im, 118, 118, 92, 62)
    return im


def parrot_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1): fan(d, cx + s * 14, 82, 180 if s < 0 else -40, 220 if s < 0 else 0, 26, PAL, PAD, 8)
    fan(d, cx, 170, 60, 120, 26, PA, PAD, 8)
    spine = [(cx, 42 + t * 5.0) for t in range(26)]
    tp, bt = nosed(spine, [24, 30, 28, 22, 16, 10, 6], 0.18)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, PA), 1.0)
    soft(out, body, [([(cx - 6, 50), (cx + 6, 150)], PAL[:3] + (150,))], 4)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc([(cx, 60), (cx, 150)]), fill=PINK, width=lw(2))
    d.pieslice(sc([(cx - 8, 30), (cx + 8, 50)]), 180, 360, fill=BEAK, outline=OL)
    for s in (-1, 1): eye(d, cx + s * 11, 54, 4, iris=(20, 30, 30, 255))
    veil(im, cx, 110, 58, 92)
    return im


# ---------------- the cradle wrasse
WR, WRD, WRL = (196, 120, 60, 255), (120, 66, 30, 255), (236, 176, 110, 255)
LINE = (70, 140, 220, 255)
KELP, KELPD = (190, 150, 60, 255), (120, 90, 30, 255)


def wrasse_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    # the far half of the kelp blade it lies rolled in
    d.polygon(sc(spline([(40, 150), (90, 134), (150, 132), (196, 146), (190, 156), (140, 150), (80, 158), (40, 150)], 8)), fill=KELPD, outline=OL)
    spine = [(180 - t * 5.6, 112 + math.sin(t / 25 * math.pi) * 6) for t in range(26)]
    top, bot, body = body_of(spine, [24, 28, 26, 22, 16, 11, 8], 0.16)
    tx, ty = spine[-1]
    tailfan(d, tx + 4, ty, 14, 20, WR, WRD, 8)
    dor = [(150, at(top, 150)[1] + 2)] + [(146 - k * 9, at(top, 146 - k * 9)[1] - 6) for k in range(9)] + [(64, at(top, 64)[1] + 2)]
    d.polygon(sc(dor), fill=WRD, outline=OL)
    out = outlined(layer_poly(body, WR), 1.0)
    soft(out, body, [([(70, 92), (176, 104)], WRL[:3] + (170,))], 5)
    st = new(); stdw = ImageDraw.Draw(st)
    for k in range(3):   # blue lines along the face and flank
        stdw.line(sc([(184, 104 + k * 6), (150, 108 + k * 6), (110, 112 + k * 7)]), fill=LINE[:3] + (200,), width=lw(1.2))
    out.alpha_composite(clip_to(st, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = max(top + bot, key=lambda q: q[0])
    eye(d, hx - 12, hy - 6, 3.6, iris=(30, 20, 14, 255))
    d.line(sc([(hx, hy + 2), (hx - 6, hy + 3)]), fill=OL, width=lw(1.2))
    # the near turn of the blade, wound diagonally over its middle, a ruffled gold band
    for x0 in (96, 132):
        bl = [(x0 - 8, 152), (x0 + 6, 152), (x0 + 22, 92), (x0 + 8, 92)]
        edge_a = spline([bl[0], ((bl[0][0] + bl[3][0]) / 2 - 3, 122), bl[3]], 8)
        edge_b = spline([bl[2], ((bl[1][0] + bl[2][0]) / 2 + 3, 122), bl[1]], 8)
        rf = []
        for i, (x, y) in enumerate(edge_b): rf.append((x + (2.2 if i % 2 else -1), y))
        d.polygon(sc(edge_a + rf), fill=KELP, outline=OL)
        d.line(sc(spline([(x0 - 1, 150), (x0 + 15, 94)], 4)), fill=KELPD, width=lw(1))
    d.ellipse(sc([(150, 146), (162, 156)]), fill=(220, 190, 90, 255), outline=OL)   # a gas float on the blade
    return im


def wrasse_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(cx - 30, 30), (cx + 34, 40), (cx + 30, 190), (cx - 32, 180), (cx - 30, 30)], 8)), fill=KELPD, outline=OL)
    fan(d, cx, 170, 60, 120, 22, WR, WRD, 8)
    spine = [(cx, 40 + t * 5.0) for t in range(26)]
    tp, bt = nosed(spine, [16, 20, 18, 14, 10, 7, 4], 0.16)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, WR), 1.0)
    soft(out, body, [([(cx - 4, 50), (cx + 4, 150)], WRL[:3] + (160,))], 4)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): eye(d, cx + s * 7, 50, 3.2, iris=(30, 20, 14, 255))
    for y0 in (78, 112):   # the blade's turns over its back, diagonal and ruffled
        band = [(cx - 32, y0 + 14), (cx + 34, y0), (cx + 34, y0 + 12), (cx - 32, y0 + 26)]
        rf = [(cx - 32 + k * 6.6, y0 + 14 - k * 1.4 + (1.6 if k % 2 else -1.2)) for k in range(11)]
        d.polygon(sc(rf + [band[2], band[3]]), fill=KELP, outline=OL)
        d.line(sc([(cx - 30, y0 + 20), (cx + 32, y0 + 6)]), fill=KELPD, width=lw(0.8))
    return im


# ---------------- the rimecoat snailfish
SN, SND, SNL = (236, 170, 180, 200), (180, 110, 124, 230), (255, 220, 226, 210)


def rime(im, body, area, rnd, n):
    r = new(); rd = ImageDraw.Draw(r)
    (x0, y0), (x1, y1) = area
    for _ in range(n):   # little six-rayed frost stars, glittering
        x, y = rnd.uniform(x0, x1), rnd.uniform(y0, y1); s = rnd.uniform(1.6, 3.6)
        for k in range(3):
            a = k * math.pi / 3
            rd.line(sc([(x - math.cos(a) * s, y - math.sin(a) * s), (x + math.cos(a) * s, y + math.sin(a) * s)]), fill=(250, 254, 255, 255), width=lw(0.7))
    im.alpha_composite(clip_to(r, body))


def snail_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(180 - t * 5.2, 118 + (t / 25) ** 1.5 * 8) for t in range(26)]
    top, bot, body = body_of(spine, [44, 46, 40, 30, 20, 12, 6], 0.3)
    fin = top[6:] + [(spine[-1][0] - 8, spine[-1][1])] + bot[6:][::-1]
    d.polygon(sc(fin), fill=SN[:3] + (120,))   # the long soft fin skirt all round the tail
    out = outlined(layer_poly(body, SN), 1.0)
    soft(out, body, [([(90, 84), (176, 104)], SNL[:3] + (180,)), ([(60, 136), (176, 156)], SND[:3] + (120,))], 6)
    rime(out, body, ((70, 76), (176, 110)), rnd, 46)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = max(top + bot, key=lambda q: q[0])
    d.ellipse(sc([(hx - 30, hy + 12), (hx - 14, hy + 24)]), fill=SND, outline=OL)   # the sucker disc under the chin
    eye(d, hx - 16, hy - 8, 4.4, iris=(20, 20, 30, 255))
    d.arc(sc([(hx - 10, hy - 2), (hx + 2, hy + 10)]), 280, 60, fill=OL, width=lw(1.2))
    fan(d, hx - 26, hy + 10, 120, 190, 18, SNL, SND, 9)
    return im


def snail_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1): fan(d, cx + s * 18, 70, 180 if s < 0 else -40, 230 if s < 0 else 0, 24, SNL, SND, 9)
    spine = [(cx, 36 + t * 5.6) for t in range(26)]
    tp, bt = nosed(spine, [30, 34, 28, 20, 13, 8, 4], 0.3)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, SN), 1.0)
    soft(out, body, [([(cx - 12, 46), (cx + 8, 130)], SNL[:3] + (170,))], 6)
    rime(out, body, ((cx - 30, 40), (cx + 30, 140)), rnd, 60)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): eye(d, cx + s * 14, 50, 4, iris=(20, 20, 30, 255))
    return im


save_all('Fish_Pit_MoonflowerNudibranch', nudi_side(random.Random(6601)), nudi_top(random.Random(6601)))
save_all('Fish_Pit_VeilParrotfish', parrot_side(random.Random(6602)), parrot_top(random.Random(6602)))
save_all('Fish_Pit_CradleWrasse', wrasse_side(random.Random(6603)), wrasse_top(random.Random(6603)))
save_all('Fish_Pit_RimecoatSnailfish', snail_side(random.Random(6604)), snail_top(random.Random(6604)))
