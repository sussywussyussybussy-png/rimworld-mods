# Round 572 of the perfect cesspit: the glass forest's oldest spire, cutters' cairns, light splinters and glow-worms
# (PitPlacesG.cs, the end of GlassLayout; the glow-worms are the splinters' night twin in PitNightShift.cs).
#   OldestSpire      the hollow stump of the oldest spire, wide as a well, broken off jagged at head height, the
#                    break showing thousands of hair-fine growth rings
#   CuttersCairn     a knee-high cairn of stacked glass offcuts, a strip of red rag tied round the top one
#   LightSplinters   sharp-edged splinters of white light lying on the floor, rainbow at their edges
#   GlowwormThreads  the same clearing at night: threads let down from the spires, beaded with blue-lit silk
#   128x128 each, drawn at 4x and brought down.
#   python art_glass572.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (22, 26, 30, 255)


def save(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, name + '.png'))


def sc(pts): return [(x * S, y * S) for x, y in pts]
def new(): return Image.new('RGBA', (W, W), (0, 0, 0, 0))
def lw(w): return max(1, int(w * S))


def shadow(im, box, a=110):
    l = new(); ImageDraw.Draw(l).ellipse(sc([box[:2], box[2:]]), fill=(10, 16, 20, a))
    im.alpha_composite(l.filter(ImageFilter.GaussianBlur(3 * S)))


GL, GLD, GLL = (196, 226, 214, 255), (120, 168, 156, 255), (238, 250, 246, 255)


def oldest():
    rnd = random.Random(5721)
    im = new()
    shadow(im, (10, 88, 118, 124), 130)
    d = ImageDraw.Draw(im)
    cx, top, bot, rx, ry = 64, 40, 104, 44, 15
    # the trunk: a wide cylinder of old pale glass, faceted in long vertical bands
    body = [(cx - rx, top)] + [(cx + rx * math.cos(math.pi - t * math.pi / 24), bot + ry * math.sin(math.pi - t * math.pi / 24) * -1 * -1) for t in range(25)] + [(cx + rx, top)]
    d.polygon(sc(body), fill=GL, outline=OL)
    for k in range(1, 8):                                                          # facet bands, lit left, dark right
        x = cx - rx + k * (2 * rx / 8)
        f = k / 8
        c = GLL if f < 0.35 else (GLD if f > 0.7 else (170, 206, 194, 255))
        d.line(sc([(x, top + ry * math.sin(math.acos((x - cx) / rx))), (x, bot + ry * math.sin(math.acos((x - cx) / rx)) - 1)]), fill=c, width=lw(1.6))
    d.polygon(sc([(cx + rx * 0.55, top + 10), (cx + rx, top), (cx + rx, bot), (cx + rx * 0.55, bot + 12)]), fill=(140, 184, 172, 150))
    # the jagged broken rim, then the break: a ring of glass round the hollow, the growth rings in it
    rim = []
    for t in range(48):
        a = t / 48 * 2 * math.pi
        j = rnd.uniform(-5, 2) if t % 2 else rnd.uniform(-1, 3)
        rim.append((cx + rx * math.cos(a), top + ry * math.sin(a) + j))
    d.polygon(sc(rim), fill=(214, 238, 230, 255), outline=OL)
    for k in range(10):                                                            # hair-fine rings in the break
        f = 1 - k * 0.04
        d.ellipse(sc([(cx - rx * f, top - ry * f), (cx + rx * f, top + ry * f)]), outline=(150, 190, 178, 255) if k % 2 else (250, 255, 252, 255), width=lw(0.5))
    d.ellipse(sc([(cx - rx * 0.6, top - ry * 0.6), (cx + rx * 0.6, top + ry * 0.6)]), fill=(28, 52, 58, 255), outline=OL, width=lw(1.2))
    d.ellipse(sc([(cx - rx * 0.6, top - ry * 0.6), (cx + rx * 0.6, top - ry * 0.1)]), fill=(48, 84, 92, 255))
    # chips and a crack down the side
    x, y = cx - 14, top + 14
    for _ in range(8):
        nx, ny = x + rnd.uniform(-3, 3), y + rnd.uniform(5, 8)
        d.line(sc([(x, y), (nx, ny)]), fill=OL, width=lw(1)); x, y = nx, ny
    for _ in range(5):                                                             # fallen shards at the foot
        x, y = rnd.uniform(18, 110), rnd.uniform(112, 120)
        d.polygon(sc([(x, y), (x + 4, y - 3), (x + 7, y + 1)]), fill=GLL, outline=OL)
    return im


def cairn():
    rnd = random.Random(5722)
    im = new()
    shadow(im, (26, 96, 104, 118), 120)
    d = ImageDraw.Draw(im)
    layers = [(28, 104, 100, 6), (34, 90, 94, 6), (40, 76, 88, 5), (48, 62, 80, 4)]
    for (x0, y0, x1, n) in layers:                                                  # offcuts stacked flat, wedged
        w = (x1 - x0) / n
        for k in range(n):
            xa = x0 + k * w + rnd.uniform(-1, 1)
            xb = xa + w + rnd.uniform(0, 3)
            ya, yb = y0 - rnd.uniform(9, 13), y0 + rnd.uniform(-1, 1)
            tint = rnd.choice([GL, (184, 220, 226, 255), (206, 228, 200, 255), (176, 206, 222, 255)])
            sk = rnd.uniform(-3, 3)
            pts = [(xa, yb), (xb, yb + rnd.uniform(-1, 1)), (xb + sk, ya), (xa + sk + rnd.uniform(0, 3), ya + rnd.uniform(-2, 2))]
            d.polygon(sc(pts), fill=tint, outline=OL)
            d.line(sc([(xa + 1.5 + sk * 0.5, ya + 2), (xa + 3, yb - 2)]), fill=GLL, width=lw(1.2))
    # the top one, stood on end, with the red rag tied round it
    d.polygon(sc([(58, 64), (72, 64), (70, 34), (61, 30)]), fill=(204, 232, 222, 255), outline=OL)
    d.line(sc([(62, 36), (62, 60)]), fill=GLL, width=lw(1.6))
    d.polygon(sc([(58, 50), (71, 50), (71, 55), (58, 55)]), fill=(196, 50, 44, 255), outline=OL)
    d.polygon(sc([(71, 51), (84, 58), (82, 62), (71, 55)]), fill=(176, 40, 36, 255), outline=OL)   # tails in the current
    d.polygon(sc([(71, 53), (80, 66), (77, 67), (71, 55)]), fill=(160, 36, 34, 255), outline=OL)
    return im


def splinters():
    rnd = random.Random(5723)
    im = new()
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(12, 24), (116, 104)]), fill=(220, 236, 255, 90))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(10 * S)))
    spec = [(255, 120, 120), (255, 210, 110), (140, 240, 140), (120, 190, 255), (200, 140, 255)]
    shards = []
    for _ in range(9):
        x, y = rnd.uniform(26, 102), rnd.uniform(34, 94)
        a = rnd.uniform(-0.5, 0.5) + 2.2                                             # the light all comes down one way
        L, w = rnd.uniform(16, 34), rnd.uniform(4, 8)
        ca, sa = math.cos(a), math.sin(a)
        pts = [(x - ca * L / 2, y - sa * L / 2), (x - sa * w, y + ca * w), (x + ca * L / 2, y + sa * L / 2), (x + sa * w * 0.6, y - ca * w * 0.6)]
        shards.append((pts, ca, sa))
    for pts, ca, sa in shards:                                                      # rainbow fringes first, offset
        for k, c in enumerate(spec):
            o = (k - 2) * 1.6
            l = new(); ImageDraw.Draw(l).polygon(sc([(px + sa * o, py - ca * o) for px, py in pts]), fill=c + (150,))
            im.alpha_composite(l.filter(ImageFilter.GaussianBlur(0.6 * S)))
    for pts, ca, sa in shards:
        l = new(); ImageDraw.Draw(l).polygon(sc(pts), fill=(255, 255, 255, 235))
        im.alpha_composite(l.filter(ImageFilter.GaussianBlur(0.4 * S)))
    return im


def threads():
    rnd = random.Random(5724)
    im = new()
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(14, 22), (114, 108)]), fill=(70, 140, 255, 80))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(10 * S)))
    d = ImageDraw.Draw(im)
    for _ in range(26):
        x = rnd.uniform(22, 106)
        y0 = rnd.uniform(14, 30)
        y1 = y0 + rnd.uniform(40, 84)
        sway = rnd.uniform(-2, 2)
        d.line(sc([(x, y0), (x + sway, y1)]), fill=(150, 200, 255, 120), width=lw(0.5))
        d.ellipse(sc([(x - 1.6, y0 - 1.6), (x + 1.6, y0 + 1.6)]), fill=(120, 210, 255, 255))   # the worm at its top
        n = int((y1 - y0) / 6)
        for k in range(1, n + 1):                                                   # beads of lit silk
            t = k / n
            bx, by = x + sway * t, y0 + (y1 - y0) * t
            r = 0.6 + 0.6 * rnd.random()
            gl = new(); ImageDraw.Draw(gl).ellipse(sc([(bx - r * 2.4, by - r * 2.4), (bx + r * 2.4, by + r * 2.4)]), fill=(90, 170, 255, 90))
            im.alpha_composite(gl.filter(ImageFilter.GaussianBlur(1.2 * S)))
            ImageDraw.Draw(im).ellipse(sc([(bx - r, by - r), (bx + r, by + r)]), fill=(210, 240, 255, 255))
    # one small catch: a shrimp hanging in a thread
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(70, 70), (78, 74)]), fill=(220, 150, 120, 255), outline=OL)
    return im


save(oldest(), 'OldestSpire')
save(cairn(), 'CuttersCairn')
save(splinters(), 'LightSplinters')
save(threads(), 'GlowwormThreads')
print('ok')
