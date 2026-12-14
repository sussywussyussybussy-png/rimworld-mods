# The High Diver (leviathan 43, the drowned lido, 14 Dec): a devil ray wider than the lido's top diving board is long,
# deep sea blue above with the black T of a lane marking down its back, chlorine white beneath (showing at the wing
# edges), two horn fins curled forward either side of its mouth, a whip of a tail. Seen from above, as rays are.
# Also its horn fins mounted on the end of the top board's plank with the 10 METRES plate (OS_PitHighDiverHorns), and
# its two dishes: high diver ei-hire (grilled curls of dried wing on a paper boat, mayonnaise, shichimi) and high diver
# sashimi (fan-grained slices on crushed ice, ponzu, yuzu).
#   python art_highdiver.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter

def lw(w): return max(1, int(w * S))


def layer_poly(pts, col):
    l = new(); ImageDraw.Draw(l).polygon(sc(pts), fill=col); return l


def shadeov(out, shape, ellipses, blur):
    sh = new(); sd = ImageDraw.Draw(sh)
    for box, col in ellipses: sd.ellipse(sc(box), fill=col)
    out.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(blur * S)), shape))


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


BACK, BACKD, BACKL = (40, 70, 140, 255), (22, 38, 84, 255), (84, 120, 190, 255)
BELLY = (228, 246, 240, 255)
LANE = (16, 18, 26, 255)
HORN, HORND = (52, 86, 160, 255), (26, 44, 96, 255)


def ray(cx, cy, ang, span, length):
    """the ray's outline, head toward ang (degrees, 0 = east), wings out across it"""
    a = math.radians(ang)
    fx, fy = math.cos(a), math.sin(a)          # forward
    sx, sy = -fy, fx                           # to the side
    def P(f, s): return (cx + fx * f + sx * s, cy + fy * f + sy * s)
    h = length / 2.0; w = span / 2.0
    pts = [P(h * 0.62, 0), P(h * 0.66, w * 0.16),
           P(h * 0.30, w * 0.55), P(h * 0.02, w * 0.96), P(-h * 0.12, w * 1.0),      # the wing's leading edge, out to the tip
           P(-h * 0.22, w * 0.80), P(-h * 0.40, w * 0.42), P(-h * 0.56, w * 0.14),   # the trailing edge, back to the root
           P(-h * 0.62, 0),
           P(-h * 0.56, -w * 0.14), P(-h * 0.40, -w * 0.42), P(-h * 0.22, -w * 0.80),
           P(-h * 0.12, -w * 1.0), P(h * 0.02, -w * 0.96), P(h * 0.30, -w * 0.55),
           P(h * 0.66, -w * 0.16), P(h * 0.62, 0)]
    return spline(pts, 8), P


def draw_ray(cx, cy, ang, span, length, seed):
    rnd = random.Random(seed)
    im = new(); d = ImageDraw.Draw(im)
    body, P = ray(cx, cy, ang, span, length)
    h = length / 2.0; w = span / 2.0
    # the whip of a tail
    tail = [P(-h * 0.6, 0), P(-h * 0.9, w * 0.03), P(-h * 1.2, -w * 0.02), P(-h * 1.42, w * 0.05)]
    d.line(sc(spline(tail, 8)), fill=OL, width=lw(3.2))
    d.line(sc(spline(tail, 8)), fill=BACKD, width=lw(1.8))
    # the pelvic fins tucked at the root of the tail
    for s in (-1, 1):
        d.polygon(sc([P(-h * 0.5, s * w * 0.08), P(-h * 0.72, s * w * 0.16), P(-h * 0.62, s * w * 0.04)]), fill=BACKD, outline=OL)
    # the white underside showing round the wing edges
    under = outlined(layer_poly(body, BELLY), 1.2)
    im.alpha_composite(under)
    top, _ = ray(cx - math.cos(math.radians(ang)) * 1.5, cy - math.sin(math.radians(ang)) * 1.5, ang, span * 0.96, length * 0.95)
    out = layer_poly(top, BACK)
    sh = new(); sd = ImageDraw.Draw(sh)
    for s in (-1, 1):   # light along the wing's leading edges, dark on the trailing
        sd.line(sc([P(h * 0.5, s * w * 0.2), P(h * 0.1, s * w * 0.75), P(-h * 0.08, s * w * 0.95)]), fill=BACKL[:3] + (200,), width=lw(9))
        sd.line(sc([P(-h * 0.2, s * w * 0.75), P(-h * 0.45, s * w * 0.3)]), fill=BACKD[:3] + (200,), width=lw(10))
    out.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(4 * S)), top))
    mottle(out, top, rnd, 24, [BACKD[:3] + (60,), BACKL[:3] + (50,)], 2, 5)
    # the lane marking: a black stripe down the back and the T across the shoulders
    ln = new(); lnd = ImageDraw.Draw(ln)
    lnd.line(sc([P(h * 0.35, 0), P(-h * 0.55, 0)]), fill=LANE, width=lw(5))
    lnd.line(sc([P(h * 0.32, -w * 0.3), P(h * 0.32, w * 0.3)]), fill=LANE, width=lw(5))
    out.alpha_composite(clip_to(ln, top))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # gill slits (just showing at the wing roots)
    for s in (-1, 1):
        for k in range(4):
            d.line(sc([P(h * (0.42 - k * 0.07), s * w * 0.13), P(h * (0.40 - k * 0.07), s * w * 0.2)]), fill=BACKD, width=lw(1))
    # the horn fins, curled forward either side of the mouth
    for s in (-1, 1):
        base = P(h * 0.62, s * w * 0.11)
        pts = [P(h * 0.60, s * w * 0.06), P(h * 0.90, s * w * 0.11), P(h * 1.02, s * w * 0.06), P(h * 0.97, s * w * 0.00),
               P(h * 0.86, s * w * 0.02), P(h * 0.90, s * w * 0.06), P(h * 0.78, s * w * 0.19), P(h * 0.58, s * w * 0.18)]
        d.polygon(sc(spline(pts, 6)), fill=HORN, outline=OL)
        d.line(sc([P(h * 0.66, s * w * 0.11), P(h * 0.84, s * w * 0.08)]), fill=HORND, width=lw(1))
    # the eyes, out at the sides of the head
    for s in (-1, 1):
        ex, ey = P(h * 0.56, s * w * 0.17)
        eye(d, ex, ey, 2.4)
    return im


def side_view():
    return draw_ray(108, 112, 0, 196, 150, 4301)


def top_view():
    return draw_ray(112, 116, -90, 200, 150, 4302)


def horns_trophy():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).rounded_rectangle(sc([(10, 48), (122, 104)]), radius=6 * S, fill=(0, 0, 0, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # the end of the top board's plank, worn
    d.rounded_rectangle(sc([(6, 44), (120, 96)]), radius=8 * S, fill=(232, 228, 214, 255), outline=OL, width=lw(1.4))
    for k in range(5): d.line(sc([(12, 52 + k * 9), (114, 51 + k * 9)]), fill=(206, 200, 184, 255), width=lw(0.8))
    d.ellipse(sc([(70, 56), (100, 80)]), fill=(214, 208, 192, 255))      # worn smooth where the feet went
    for s in (-1, 1):   # the two horn fins, curled
        cx = 64 + s * 24
        pts = [(cx - s * 10, 86), (cx - s * 6, 52), (cx + s * 6, 26), (cx + s * 18, 22), (cx + s * 22, 32), (cx + s * 14, 38),
               (cx + s * 10, 32), (cx + s * 4, 40), (cx + s * 4, 64), (cx + s * 8, 86)]
        d.polygon(sc(spline(pts, 6)), fill=HORN, outline=OL)
        d.line(sc(spline([(cx, 82), (cx + s * 2, 50), (cx + s * 10, 30)], 6)), fill=HORND, width=lw(1.2))
        d.line(sc(spline([(cx - s * 4, 80), (cx - s * 1, 54)], 4)), fill=BACKL, width=lw(1.2))
    d.rounded_rectangle(sc([(34, 98), (94, 112)]), radius=1 * S, fill=(236, 210, 140, 255), outline=OL)   # 10 METRES
    for k in range(9): d.line(sc([(40 + k * 6, 102), (40 + k * 6, 108)]), fill=(120, 96, 50, 255), width=lw(1))
    return im.resize((256, 256), Image.LANCZOS)


def eihire():
    rnd = random.Random(4303)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).polygon(sc([(10, 54), (118, 54), (106, 116), (22, 116)]), fill=(20, 16, 14, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(6, 44), (122, 44), (108, 110), (20, 110)]), fill=(246, 242, 230, 255), outline=OL)      # the paper boat
    d.polygon(sc([(6, 44), (20, 110), (12, 76)]), fill=(222, 216, 200, 255), outline=OL)
    d.polygon(sc([(122, 44), (108, 110), (116, 76)]), fill=(222, 216, 200, 255), outline=OL)
    for _ in range(9):   # the curls of grilled wing, amber at the edges
        x, y = rnd.uniform(26, 100), rnd.uniform(28, 84)
        a = rnd.uniform(0, 360); L = rnd.uniform(18, 30)
        pts = []
        for k in range(8):
            t = k / 7.0
            pts.append((x + math.cos(math.radians(a)) * L * (t - 0.5) + math.sin(t * 5) * 3, y + math.sin(math.radians(a)) * L * (t - 0.5) + math.cos(t * 5) * 3))
        d.line(sc(pts), fill=OL, width=lw(9.4))
        d.line(sc(pts), fill=(150, 92, 40, 255), width=lw(7.6))
        d.line(sc(pts), fill=(214, 160, 90, 255), width=lw(5))
        d.line(sc(pts), fill=(240, 206, 140, 255), width=lw(1.8))
    d.ellipse(sc([(82, 72), (108, 92)]), fill=(250, 240, 200, 255), outline=OL)      # mayonnaise
    for _ in range(26):   # shichimi
        x, y = rnd.uniform(84, 106), rnd.uniform(74, 90)
        d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(200, 40, 30, 255))
    dsave(im, 'SignatureHighDiver')


def sashimi():
    rnd = random.Random(4304)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(10, 22), (124, 124)]), fill=(20, 20, 30, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(6, 14), (120, 118)]), fill=(150, 190, 210, 255), outline=OL, width=lw(1.6))      # a pale blue plate
    ice = dnew(); idr = ImageDraw.Draw(ice)
    for _ in range(140):   # crushed ice
        x, y = rnd.uniform(18, 108), rnd.uniform(26, 106)
        if (x - 63) ** 2 / 46 ** 2 + (y - 66) ** 2 / 40 ** 2 > 1: continue
        r = rnd.uniform(2, 4.5)
        idr.polygon(sc([(x - r, y), (x, y - r), (x + r, y + r * 0.4), (x - r * 0.3, y + r)]), fill=(236, 248, 252, 230), outline=(180, 210, 225, 255))
    im.alpha_composite(ice)
    d = ImageDraw.Draw(im)
    for k in range(6):   # the slices, each showing its fan of rays
        a = math.radians(150 + k * 24)
        x, y = 62 + math.cos(a) * 24, 64 + math.sin(a) * 20
        d.pieslice(sc([(x - 14, y - 14), (x + 14, y + 14)]), math.degrees(a) - 40, math.degrees(a) + 40, fill=(244, 224, 220, 255), outline=OL)
        for j in range(5):
            b = a + math.radians(-30 + j * 15)
            d.line(sc([(x, y), (x + math.cos(b) * 12, y + math.sin(b) * 12)]), fill=(214, 176, 170, 255), width=lw(0.8))
    d.ellipse(sc([(84, 76), (106, 96)]), fill=(120, 70, 30, 255), outline=OL)     # ponzu
    d.arc(sc([(60, 52), (74, 66)]), 30, 300, fill=(250, 210, 40, 255), width=lw(2.4))   # a curl of yuzu peel
    dsave(im, 'SignatureHighDiverSashimi')


if __name__ == '__main__' or True:
    save_all('Fish_Pit_HighDiver', side_view(), top_view())
    horns_trophy().save(os.path.join(T, 'Cesspit', 'PitHighDiverHorns.png'))
    eihire()
    sashimi()
    print('ok')
