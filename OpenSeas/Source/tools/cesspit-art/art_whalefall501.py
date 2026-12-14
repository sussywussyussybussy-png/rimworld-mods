# Round 501 of the perfect cesspit: the whale fall's far silt (PitPlacesG.cs, the end of WhaleFallLayout).
#   BlubberScraps A/B/C  30 to 50 out from the ribs: rags of blubber the sleeper sharks tore off and dropped, white
#                        and ragged, greying at the edges, a pink-grey underside of flesh, and crawling with tiny pale
#                        amphipods
#   FeedingPits A/B/C    beyond 50: shallow pits dug where a scrap fell and was buried and dug up again, a rim of
#                        thrown-up mud round each, the bottoms darker
#   128x128 each, drawn at 4x and brought down.
#   python art_whalefall501.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops
ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (28, 26, 24, 255)
def save(im, folder, name):
    os.makedirs(os.path.join(ROOT, folder), exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, folder, name + '.png'))


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (W, W), (0, 0, 0, 0))


def lerp(a, b, t):
    t = max(0.0, min(1.0, t))
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(len(a)))


def blurred(im, fn, r):
    lay = new(); fn(ImageDraw.Draw(lay)); im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(r * S)))


def shadow(im, cx, cy, rx, ry, a=110):
    blurred(im, lambda d: d.ellipse(sc([(cx - rx + 2, cy - ry + 3), (cx + rx + 2, cy + ry + 3)]), fill=(30, 26, 18, a)), 2)


def spline(ps, n=10):
    out = []
    P = [ps[0]] + list(ps) + [ps[-1]]
    for i in range(1, len(P) - 2):
        p0, p1, p2, p3 = P[i - 1], P[i], P[i + 1], P[i + 2]
        for k in range(n):
            t = k / n; t2, t3 = t * t, t * t * t
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t2 + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t3) for j in (0, 1)))
    out.append(ps[-1])
    return out


def ribbon(pts, w0, w1):
    top, bot = [], []
    n = len(pts)
    for i in range(n):
        x0, y0 = pts[max(0, i - 1)]; x1, y1 = pts[min(n - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        t = i / max(1, n - 1); w = (w0 + (w1 - w0) * t) / 2
        top.append((pts[i][0] - nx * w, pts[i][1] - ny * w)); bot.append((pts[i][0] + nx * w, pts[i][1] + ny * w))
    return top + bot[::-1]





def blurred_on(im, fn, r, bg):
    lay = Image.new('RGBA', (W, W), bg + (0,)); fn(ImageDraw.Draw(lay)); im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(r * S)))



INK = (30, 24, 24, 255)


def drop_shadow(im, lay, a=80, dx=1, dy=1.5, blur=1.2):
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(blur * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * a // 255))
    sh = ImageChops.offset(sh, int(dx * S), int(dy * S))
    im.alpha_composite(sh); im.alpha_composite(lay)




def blob(rng, x, y, rx, ry, n=11, jag=0.3):
    return [(x + math.cos(t) * rx * rng.uniform(1 - jag, 1 + jag * 0.5), y + math.sin(t) * ry * rng.uniform(1 - jag, 1 + jag * 0.5)) for t in [i * 6.283 / n for i in range(n)]]


def blubber(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    n = rng.randint(2, 3)
    pieces = []
    for k in range(n):
        x, y = 64 + rng.uniform(-18, 18), 64 + rng.uniform(-16, 16)
        rx, ry = rng.uniform(13, 19), rng.uniform(8, 13)
        pts = blob(rng, x, y, rx, ry, 12, 0.35)
        under = [(px + 1.2, py + 2.2) for px, py in pts]                       # the pink-grey flesh side showing under it
        d.polygon(sc(under), fill=(176, 128, 126, 255), outline=OL)
        d.polygon(sc(pts), fill=(232, 228, 214, 255), outline=OL)
        inner = [(x + (px - x) * 0.62, y + (py - y) * 0.62) for px, py in pts]
        d.polygon(sc(inner), fill=(244, 242, 232, 255))
        for j in range(5):                                                    # the grey gone into its torn edges
            t = rng.uniform(0, 6.28)
            ex, ey = x + math.cos(t) * rx * 0.85, y + math.sin(t) * ry * 0.85
            d.ellipse(sc([(ex - 2.2, ey - 1.6), (ex + 2.2, ey + 1.6)]), fill=(176, 172, 160, 255))
        d.arc(sc([(x - rx * 0.6, y - ry * 0.6), (x + rx * 0.3, y + ry * 0.2)]), 200, 300, fill=(255, 255, 255, 220), width=max(1, int(1.0 * S)))
        pieces.append((x, y, rx, ry))
    drop_shadow(im, lay)
    top = new(); t = ImageDraw.Draw(top)
    for k in range(rng.randint(18, 28)):                                      # the amphipods, tiny curled pale bodies
        x, y, rx, ry = rng.choice(pieces)
        a = rng.uniform(0, 6.28); r = rng.uniform(0, 1.2)
        ax, ay = x + math.cos(a) * rx * r, y + math.sin(a) * ry * r
        b = rng.uniform(0, 6.28)
        t.arc(sc([(ax - 1.6, ay - 1.2), (ax + 1.6, ay + 1.2)]), math.degrees(b), math.degrees(b) + 200, fill=(214, 200, 170, 255), width=max(1, int(0.9 * S)))
        t.point((ax * S, ay * S), fill=(40, 30, 26, 255))
    im.alpha_composite(top)
    return im


def pits(seed):
    rng = random.Random(seed)
    im = new()
    n = rng.randint(2, 3)
    spots = []
    for k in range(60):
        if len(spots) >= n: break
        x, y = 64 + rng.uniform(-24, 24), 64 + rng.uniform(-24, 24)
        r = rng.uniform(9, 13)
        if all(math.hypot(x - a, y - b) > r + c + 4 for a, b, c in spots): spots.append((x, y, r))
    for x, y, r in spots:
        def rim(dd, x=x, y=y, r=r):                                            # the thrown-up mud, banked unevenly round
            for j in range(14):
                t = rng.uniform(0, 6.28); rr = r * rng.uniform(1.0, 1.35)
                ex, ey = x + math.cos(t) * rr, y + math.sin(t) * rr * 0.75
                q = rng.uniform(2.5, 5)
                dd.ellipse(sc([(ex - q, ey - q * 0.7), (ex + q, ey + q * 0.7)]), fill=(150, 138, 116, 200))
        blurred(im, rim, 2)
        lay = new(); d = ImageDraw.Draw(lay)
        pts = blob(rng, x, y, r, r * 0.72, 14, 0.18)
        d.polygon(sc(pts), fill=(112, 102, 86, 255))
        dig = rng.uniform(0, 6.28)                                                # dug deeper on one side, where it was scraped out
        ox, oy = math.cos(dig) * r * 0.25, math.sin(dig) * r * 0.2
        inner = blob(rng, x + ox, y + oy, r * 0.62, r * 0.42, 10, 0.3)
        d.polygon(sc(inner), fill=(92, 84, 70, 255))
        d.arc(sc([(x - r, y - r * 0.72), (x + r, y + r * 0.72)]), 20, 160, fill=(196, 184, 158, 255), width=max(1, int(1.4 * S)))   # the lit lip
        d.arc(sc([(x - r, y - r * 0.72), (x + r, y + r * 0.72)]), 200, 340, fill=(60, 54, 46, 255), width=max(1, int(1.2 * S)))     # the shadowed lip
        for j in range(rng.randint(0, 1)):                                     # a dug-up scrap left at the bottom: a bone chip
            bx, by = x + ox + rng.uniform(-4, 4) + 4, y + oy + rng.uniform(-1, 2)
            d.line(sc([(bx - 2.5, by), (bx + 2.5, by - 0.8)]), fill=(226, 218, 196, 255), width=max(1, int(1.4 * S)))
        im.alpha_composite(lay)
        sp = new(); s2 = ImageDraw.Draw(sp)
        t = dig + math.pi + rng.uniform(-0.5, 0.5)                              # one set of claw scrapes, three side by side, where it dug
        for j in (-1, 0, 1):
            px_, py_ = -math.sin(t) * j * 2.2, math.cos(t) * j * 2.2
            sx, sy = x + math.cos(t) * r * 1.05 + px_, y + math.sin(t) * r * 0.8 + py_
            ex, ey = x + math.cos(t) * r * 1.75 + px_, y + math.sin(t) * r * 1.3 + py_
            s2.line(sc([(sx, sy), (ex, ey)]), fill=(96, 86, 72, 170), width=max(1, int(0.9 * S)))
        im.alpha_composite(sp)
    return im


for n, sd in zip('ABC', (5011, 5012, 5013)):
    save(blubber(sd), 'BlubberScraps', 'BlubberScraps' + n)
    save(pits(sd + 10), 'FeedingPits', 'FeedingPits' + n)
print('ok')
