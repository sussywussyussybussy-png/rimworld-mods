# Round 601 of the perfect cesspit: the lava gardens' crust rafts, fumaroles and lavacicles (PitPlacesG.cs, the end of
# LavaLayout).
#   CrustRafts   from above: a slab of wrinkled black skin with curled glowing edges riding a glowing river, two little
#                rafts jostling behind it, the river's light all round
#   Fumaroles    from above: a black crack in bleached glass, crusted round its lips with lemon-yellow sulphur needles
#                and orange stains, a shimmer of bubbles coming up out of it
#   Lavacicles   from above: a cluster of little stacked drip mounds, knobbly and glazed black with a purple-bronze sheen
#   128x128 each, drawn at 4x and brought down.
#   python art_lava601.py Textures/OpenSeas/Cesspit/Features
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_dark574.py')).read()
exec(src[src.index("import sys"):src.index("def chalkline(")])
from PIL import ImageChops

GLOW, GLOWD, GLOWL = (255, 120, 30, 255), (200, 50, 20, 255), (255, 210, 110, 255)
CRUST, CRUSTL, CRUSTD = (34, 30, 32, 255), (70, 62, 62, 255), (16, 14, 16, 255)
SUL, SULL, SULD = (236, 214, 40, 255), (252, 246, 150, 255), (200, 140, 30, 255)


def blobpts(cx, cy, rx, ry, n, rnd, j=0.18):
    return [(cx + math.cos(a) * rx * (1 + rnd.uniform(-j, j)), cy + math.sin(a) * ry * (1 + rnd.uniform(-j, j)))
            for a in [k * 2 * math.pi / n for k in range(n)]]


def crust_rafts():
    rnd = random.Random(6011)
    im = new()
    # the river's light under everything, soft
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(14, 30), (114, 100)]), fill=(255, 120, 30, 110))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(7 * S)))
    d = ImageDraw.Draw(im)
    for cx, cy, rx, ry, big in ((60, 64, 34, 24, True), (104, 46, 12, 9, False), (100, 84, 10, 8, False), (20, 52, 9, 7, False)):
        pts = blobpts(cx, cy, rx, ry, 14, rnd)
        # the glowing curled edge underneath, a little bigger
        d.polygon(sc(blobpts(cx, cy, rx + 3, ry + 3, 14, rnd, 0.1)), fill=GLOW)
        d.polygon(sc(pts), fill=CRUST, outline=OL)
        if big:
            # wrinkles: ropy arcs across it, bowed downstream
            for k in range(5):
                xx = cx - rx * 0.6 + k * rx * 0.28
                d.arc(sc([(xx - 8, cy - ry * 0.75), (xx + 4, cy + ry * 0.75)]), 290, 70, fill=CRUSTL, width=lw(1.4))
            # cracks glowing through
            for k in range(3):
                x0, y0 = cx + rnd.uniform(-rx * 0.5, rx * 0.4), cy + rnd.uniform(-ry * 0.5, ry * 0.5)
                pts2 = [(x0, y0)]
                for j in range(4):
                    pts2.append((pts2[-1][0] + rnd.uniform(2, 6), pts2[-1][1] + rnd.uniform(-4, 4)))
                d.line(sc(pts2), fill=GLOWD, width=lw(1.6)); d.line(sc(pts2), fill=GLOWL, width=lw(0.6))
        d.line(sc(pts[3:9]), fill=GLOWL, width=lw(1.0))   # the lit lip on the downstream side
    save(im, 'CrustRafts')


def fumaroles():
    rnd = random.Random(6012)
    im = new()
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(14, 22), (114, 108)]), fill=(240, 236, 220, 60))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(6 * S)))         # the glass bleached by the fumes
    d = ImageDraw.Draw(im)
    # orange stains spreading from the crack
    st = new(); sd = ImageDraw.Draw(st)
    for _ in range(6):
        sd.polygon(sc(blobpts(64 + rnd.uniform(-22, 22), 66 + rnd.uniform(-14, 14), rnd.uniform(8, 16), rnd.uniform(5, 10), 10, rnd)), fill=(220, 120, 40, 120))
    im.alpha_composite(st.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    # the sulphur crust round the lips, yellow mounds
    crack = [(26, 70), (40, 62), (54, 66), (66, 58), (80, 62), (94, 54), (104, 58)]
    for x, y in crack:
        for _ in range(3):
            d.polygon(sc(blobpts(x + rnd.uniform(-4, 4), y + rnd.uniform(-5, 5), rnd.uniform(5, 8), rnd.uniform(4, 6), 9, rnd)), fill=SUL, outline=SULD)
    # the black crack itself
    top = [(x, y - 2.2) for x, y in crack]; bot = [(x, y + 2.2) for x, y in crack][::-1]
    d.polygon(sc(top + bot), fill=(14, 12, 12, 255), outline=OL)
    # needles of crystal along the lips
    for x, y in crack:
        for s in (-1, 1):
            for _ in range(4):
                a = math.radians(rnd.uniform(-70, 70) + (90 if s > 0 else -90))
                L = rnd.uniform(3, 7)
                bx, by = x + rnd.uniform(-4, 4), y + s * 3
                d.line(sc([(bx, by), (bx + math.cos(a) * L, by + math.sin(a) * L)]), fill=SULL, width=lw(0.8))
    # the shimmer of bubbles coming up
    for _ in range(14):
        x, y = rnd.uniform(40, 96), rnd.uniform(36, 62)
        r = rnd.uniform(1.0, 2.6)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=(230, 246, 255, 220), width=lw(0.6))
    save(im, 'Fumaroles')


def lavacicles():
    rnd = random.Random(6013)
    im = new()
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(18, 40), (114, 112)]), fill=(10, 8, 12, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(4 * S)))
    d = ImageDraw.Draw(im)
    mounds = [(44, 70, 16), (78, 62, 13), (66, 92, 11), (96, 84, 9), (30, 94, 8)]
    for cx, cy, r in mounds:
        # stacked drips: rings getting smaller to the top, glazed
        for k in range(4):
            rr = r * (1 - k * 0.22)
            yy = cy - k * r * 0.28
            pts = blobpts(cx, yy, rr, rr * 0.82, 12, rnd, 0.12)
            d.polygon(sc(pts), fill=(62 + k * 14, 48 + k * 10, 70 + k * 16, 255), outline=OL)
            # the purple-bronze sheen on the upper-left
            d.arc(sc([(cx - rr * 0.8, yy - rr * 0.7), (cx + rr * 0.4, yy + rr * 0.3)]), 190, 260, fill=(200, 160, 230, 255), width=lw(1.6))
            d.arc(sc([(cx - rr * 0.5, yy - rr * 0.6), (cx + rr * 0.6, yy + rr * 0.2)]), 250, 300, fill=(236, 196, 110, 255), width=lw(1.2))
        d.ellipse(sc([(cx - 1.8, cy - r * 0.84 - 1.8), (cx + 1.8, cy - r * 0.84 + 1.8)]), fill=(210, 190, 230, 255))  # the bright glaze on the tip
    save(im, 'Lavacicles')


crust_rafts(); fumaroles(); lavacicles()
