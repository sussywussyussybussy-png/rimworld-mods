# The stratum's new life, LXXI (PitStratumLifeLXXI.cs): four night creatures for the sixth layer's natural places.
# The hum grunt of the bone choir (a deep little silver-blue grunt with yellow stripes along it, a spiny dorsal fin and a
# red mouth held open), the carpenter wrasse of the ship graveyard (a slim red wrasse with a violet head, blue-ringed
# eyes, pursed lips and a long violet sail of a dorsal fin edged in blue), the piglet squid of the kraken's garden (a
# round see-through squid freckled with red, its tuft of short arms sticking up off its head, a pink snout of a siphon
# and two glowing light organs under its eyes like a grin) and the noble pen shell of the pearl beds (a tall brown fan
# of a clam standing point-down, scaled with fluted ribs, its gape showing the orange mantle and a beard of long golden
# byssus threads trailing from the point).
#   python art_stratumlife71.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def glow(im, pts_cols, blur, clip=None):
    g = new(); gd = ImageDraw.Draw(g)
    for box, col in pts_cols: gd.ellipse(sc(box), fill=col)
    g = g.filter(ImageFilter.GaussianBlur(blur * S))
    im.alpha_composite(clip_to(g, clip) if clip else g)


def box_of(pts, pad=0):
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return [(min(xs) - pad, min(ys) - pad), (max(xs) + pad, max(ys) + pad)]


def stripes(out, body, lines, col, w):
    st = new(); sd = ImageDraw.Draw(st)
    for pts in lines: sd.line(sc(spline(pts, 8)), fill=col, width=lw(w))
    out.alpha_composite(clip_to(st, body))


# ---------------- the hum grunt
GB, GBD, GBL = (150, 170, 196, 255), (80, 96, 126, 255), (222, 230, 240, 255)
GY, GR, GRD = (246, 206, 70, 255), (214, 50, 50, 255), (130, 20, 24, 255)
GF = (170, 176, 150, 255)


def grunt_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(182 - t * 5.6, 112 + t * 0.1) for t in range(23)]
    top, bot, body = body_of(spine, [46, 62, 64, 56, 40, 20, 12], 0.22)
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    # the spiny dorsal fin, then the soft one behind it
    sp = [(x, at(top, x)[1]) for x in range(146, 96, -6)]
    d.polygon(sc([sp[0]] + [(x - 2, y - 20 + abs(k - 3) * 1.6) for k, (x, y) in enumerate(sp)] + sp[::-1]), fill=GF, outline=OL)
    for k, (x, y) in enumerate(sp): d.line(sc([(x, y), (x - 2, y - 20 + abs(k - 3) * 1.6)]), fill=GBD, width=lw(0.9))
    fan(d, 82, at(top, 82)[1] + 2, 200, 260, 22, GF, GBD, 7)
    fan(d, 86, at(bot, 86)[1] - 2, 100, 150, 18, GF, GBD, 7)   # the anal fin
    tailfan(d, tx + 4, ty, 22, 30, GF, GBD, 9)
    out = outlined(layer_poly(body, GB), 1.0)
    soft(out, body, [(box_of(top, 4), GBL[:3] + (170,)), (box_of(bot, 2), GBD[:3] + (90,))], 5)
    stripes(out, body, [[(hx - 20, hy - 24 + k * 10), (130, 88 + k * 11), (90, 98 + k * 8), (50, 108 + k * 3)] for k in range(6)], GY, 2.6)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    fan(d, hx - 40, hy + 8, 120, 175, 20, GF[:3] + (220,), GBD, 7)   # the pectoral fin
    d.arc(sc([(hx - 44, hy - 18), (hx - 24, hy + 14)]), 290, 70, fill=GBD, width=lw(1.4))   # the gill cover
    # the red mouth, held open to grunt
    d.polygon(sc([(hx + 2, hy + 2), (hx - 12, hy - 2), (hx - 12, hy + 8), (hx + 1, hy + 9)]), fill=GR, outline=OL)
    d.polygon(sc([(hx - 1, hy + 4), (hx - 10, hy + 2), (hx - 10, hy + 6)]), fill=GRD)
    eye(d, hx - 20, hy - 10, 5.4, iris=(30, 30, 40, 255))
    return im


def grunt_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 40 + t * 6.4) for t in range(23)]
    for s in (-1, 1):
        d.polygon(sc([(cx + s * 16, 72), (cx + s * 38, 96), (cx + s * 18, 90)]), fill=GF, outline=OL)
    d.polygon(sc([(cx, 176), (cx - 22, 206), (cx, 196), (cx + 22, 206)]), fill=GF, outline=OL)
    tp, bt = nosed(spine, [26, 34, 32, 26, 18, 10, 7], 0.2)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, GB), 1.0)
    soft(out, body, [([(cx - 6, 40), (cx + 6, 180)], GBD[:3] + (150,))], 5)
    stripes(out, body, [[(cx + s * k, 50), (cx + s * (k + 2), 110), (cx + s * k * 0.6, 170)] for s in (-1, 1) for k in (7, 13)], GY, 2.2)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - 5, 36), (cx + 5, 44)]), fill=GR, outline=OL)
    for s in (-1, 1): eye(d, cx + s * 10, 56, 3.4, iris=(30, 30, 40, 255))
    return im


# ---------------- the carpenter wrasse
WR, WRD, WRL = (214, 70, 60, 255), (140, 34, 34, 255), (250, 150, 120, 255)
WV, WVD, WBL = (150, 80, 200, 255), (90, 40, 140, 255), (90, 170, 255, 255)


def wrasse_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(186 - t * 6.4, 116) for t in range(23)]
    top, bot, body = body_of(spine, [28, 38, 38, 34, 26, 16, 11], 0.18)
    hx, hy = max(top + bot, key=lambda q: q[0])
    tx, ty = spine[-1]
    # the long sail of a dorsal fin, tallest at the front, its first rays loose as streamers
    xs = list(range(150, 60, -6))
    base = [(x, at(top, x)[1] + 1) for x in xs]
    edge = [(x - 4, y - 34 + k * 1.4 - (10 if k < 2 else 0)) for k, (x, y) in enumerate(base)]
    d.polygon(sc(base[:1] + spline(edge, 4) + base[::-1]), fill=WV, outline=OL)
    d.line(sc(spline(edge, 4)), fill=WBL, width=lw(1.6))
    for (x, y), (ex, ey) in zip(base, edge): d.line(sc([(x, y), (ex, ey)]), fill=WVD, width=lw(0.8))
    fan(d, 74, at(bot, 74)[1] - 2, 90, 160, 22, WV, WVD, 7)
    d.polygon(sc([(tx + 4, ty - 8), (tx - 22, ty - 16), (tx - 26, ty), (tx - 22, ty + 16), (tx + 4, ty + 8)]), fill=WV, outline=OL)   # the round tail
    for k in range(6): d.line(sc([(tx + 2, ty), (tx - 22, ty - 14 + k * 5.6)]), fill=WVD, width=lw(0.7))
    out = outlined(layer_poly(body, WR), 1.0)
    soft(out, body, [(box_of(top, 3), WRD[:3] + (120,)), (box_of(bot, 2), WRL[:3] + (150,)), ([(hx - 40, hy - 24), (hx + 10, hy + 24)], WV[:3] + (255,))], 5)
    sc_ = new(); sd = ImageDraw.Draw(sc_)
    for x in range(60, 150, 8):   # a row of scales
        for y in range(100, 136, 7):
            sd.arc(sc([(x - 4, y - 4), (x + 4, y + 4)]), 270, 90, fill=WRD[:3] + (110,), width=lw(0.7))
    out.alpha_composite(clip_to(sc_, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    fan(d, hx - 36, hy + 4, 120, 175, 18, WRL[:3] + (210,), WRD, 7)
    d.ellipse(sc([(hx - 3, hy - 1), (hx + 4, hy + 6)]), fill=(240, 150, 160, 255), outline=OL)   # the pursed lips
    d.arc(sc([(hx - 28, hy - 18), (hx - 4, hy + 14)]), 300, 60, fill=WVD, width=lw(1.2))
    d.ellipse(sc([(hx - 22, hy - 13), (hx - 8, hy + 1)]), fill=WBL, outline=OL)   # the blue ring
    eye(d, hx - 15, hy - 6, 4.2, iris=(200, 40, 40, 255))
    return im


def wrasse_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 40 + t * 6.6) for t in range(23)]
    for s in (-1, 1): d.polygon(sc([(cx + s * 12, 70), (cx + s * 32, 90), (cx + s * 14, 88)]), fill=WRL, outline=OL)
    d.polygon(sc([(cx - 4, 182), (cx - 18, 214), (cx + 18, 214), (cx + 4, 182)]), fill=WV, outline=OL)
    tp, bt = nosed(spine, [18, 24, 22, 18, 13, 9, 7], 0.2)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, WR), 1.0)
    soft(out, body, [([(cx - 20, 34), (cx + 20, 84)], WV[:3] + (255,))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc([(cx, 74), (cx, 176)]), fill=OL, width=lw(4.6)); d.line(sc([(cx, 74), (cx, 176)]), fill=WV, width=lw(3.0))   # the sail, seen edge-on
    d.line(sc([(cx, 74), (cx, 176)]), fill=WBL, width=lw(0.9))
    for s in (-1, 1):
        d.ellipse(sc([(cx + s * 8 - 4, 50), (cx + s * 8 + 4, 58)]), fill=WBL, outline=OL)
        eye(d, cx + s * 8, 54, 2.4, iris=(200, 40, 40, 255))
    return im


# ---------------- the piglet squid
PQ, PQD, PQL = (214, 232, 240, 120), (150, 190, 210, 150), (250, 255, 255, 220)
FR, SN, LITE = (200, 60, 60, 220), (240, 150, 160, 255), (180, 255, 240, 255)


def piglet(rnd, top_view):
    im = new(); d = ImageDraw.Draw(im)
    cx, cy, r = 104, 124, 50
    body = blob(cx, cy, r, r * (1.0 if top_view else 0.92))
    if not top_view:
        for s in (-1, 1):   # the little paddle fins at the bottom of the mantle
            d.polygon(sc([(cx - 20 * s - 6, cy + 40), (cx - 30 * s, cy + 56), (cx - 10 * s, cy + 48)]), fill=PQ, outline=OL)
    # the tuft of arms, sticking straight up off the head
    hx, hy = (cx, cy) if top_view else (cx + 22, cy - 40)
    arms = []
    for k in range(8):
        a = (k / 8.0) * 2 * math.pi if top_view else math.radians(-150 + k * 14)
        L = rnd.uniform(16, 24)
        if top_view: arms.append([(hx + math.cos(a) * 8, hy + math.sin(a) * 8), (hx + math.cos(a + 0.25) * (12 + L * 0.5), hy + math.sin(a + 0.25) * (12 + L * 0.5)), (hx + math.cos(a + 0.4) * (14 + L), hy + math.sin(a + 0.4) * (14 + L))])
        else: arms.append([(hx, hy), (hx + math.cos(a) * L * 0.5 + 4, hy + math.sin(a) * L * 0.6), (hx + math.cos(a + 0.3) * L, hy + math.sin(a + 0.3) * L - 6)])
    def draw_arms(d):
        for pts in arms:
            sp = spline(pts, 6)
            d.line(sc(sp), fill=OL, width=lw(4.4)); d.line(sc(sp), fill=SN, width=lw(2.8))
            for x, y in sp[3::3]: d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(255, 220, 220, 255))   # suckers
    if not top_view: draw_arms(d)
    out = outlined(layer_poly(body, PQ), 1.0)
    soft(out, body, [([(cx - r, cy - r), (cx, cy)], PQL[:3] + (180,)), ([(cx - r * 0.4, cy - r * 0.2), (cx + r * 0.6, cy + r * 0.8)], PQD[:3] + (140,))], 8)
    fr = new(); fd = ImageDraw.Draw(fr)
    for _ in range(46):   # the red freckles of chromatophores
        x, y = cx + rnd.uniform(-r, r), cy + rnd.uniform(-r, r); q = rnd.uniform(1.0, 2.6)
        fd.ellipse(sc([(x - q, y - q), (x + q, y + q)]), fill=FR)
    out.alpha_composite(clip_to(fr, body))
    # the gut and gills, faint through the glassy mantle
    gt = new(); gd = ImageDraw.Draw(gt)
    gd.ellipse(sc([(cx - 14, cy - 8), (cx + 16, cy + 30)]), fill=(230, 140, 80, 150))   # the digestive gland
    for s in (-1, 1): gd.ellipse(sc([(cx + s * 22 - 6, cy - 4), (cx + s * 22 + 6, cy + 24)]), fill=(240, 170, 190, 110))   # the gills
    out.alpha_composite(clip_to(gt.filter(ImageFilter.GaussianBlur(4 * S)), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    if top_view:
        draw_arms(d)
        d.ellipse(sc([(hx - 8, hy - 8), (hx + 8, hy + 8)]), fill=SN, outline=OL)
        for s in (-1, 1): eye(d, hx + s * 16, hy + 10, 5.0, iris=(20, 20, 30, 255))
        glow(im, [([(hx - 26, hy + 16), (hx + 26, hy + 30)], LITE[:3] + (200,))], 4)
        return im
    # head: two big eyes, the glowing grin of the light organs under them, and the pink snout of the siphon
    eye(d, hx + 6, hy + 14, 7.4, iris=(20, 20, 30, 255))
    glow(im, [([(hx - 8, hy + 22), (hx + 26, hy + 34)], LITE[:3] + (230,))], 3)
    d = ImageDraw.Draw(im)
    d.arc(sc([(hx - 10, hy + 12), (hx + 24, hy + 32)]), 20, 160, fill=(90, 230, 210, 255), width=lw(2.2))
    sip = [(hx + 14, hy + 34), (hx + 26, hy + 38), (hx + 34, hy + 36)]   # the siphon, a short pink funnel of a snout
    d.line(sc(sip), fill=OL, width=lw(8.0)); d.line(sc(sip), fill=SN, width=lw(6.0))
    d.ellipse(sc([(hx + 32, hy + 32), (hx + 38, hy + 40)]), fill=(200, 100, 110, 255), outline=OL)
    return im


# ---------------- the noble pen shell
PS, PSD, PSL = (130, 86, 56, 255), (70, 44, 26, 255), (190, 140, 96, 255)
MAN, GOLD = (236, 130, 70, 255), (240, 200, 90, 255)


def pen_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    tipx, tipy = 56, 200
    # the beard of golden byssus, trailing off the point into the sand
    for _ in range(40):
        a = math.radians(rnd.uniform(130, 230)); L = rnd.uniform(24, 56)
        pts = [(tipx, tipy), (tipx + math.cos(a) * L * 0.5, tipy + math.sin(a) * L * 0.3 + 6), (tipx + math.cos(a) * L, tipy + rnd.uniform(4, 16))]
        d.line(sc(spline(pts, 6)), fill=rnd.choice([GOLD, (210, 170, 70, 255), (255, 226, 140, 255)]), width=lw(1.0))
    # the fan: point down-left, flaring to a broad rounded edge up and to the right
    edge = [(tipx + math.cos(math.radians(a)) * (176 - abs(a + 50) * 1.1), tipy + math.sin(math.radians(a)) * (176 - abs(a + 50) * 1.1)) for a in range(-72, -27, 3)]
    shell = [(tipx, tipy)] + spline(edge, 3)
    d.polygon(sc(shell), fill=PS)
    # the gape along the upper edge, showing the orange mantle
    g = [(tipx + 6, tipy - 10)] + [(x - 6, y + 8) for x, y in spline(edge, 3)[:24:3]]
    d.line(sc(g), fill=MAN, width=lw(4.0))
    # the fluted ribs fanning out from the point, scaled with little upturned spines
    for a in range(-70, -28, 5):
        ca, sa = math.cos(math.radians(a)), math.sin(math.radians(a))
        L = 172 - abs(a + 50) * 1.1
        d.line(sc([(tipx + ca * 12, tipy + sa * 12), (tipx + ca * L, tipy + sa * L)]), fill=PSD, width=lw(1.2))
        for t in range(30, int(L), 14):
            x, y = tipx + ca * t, tipy + sa * t
            d.arc(sc([(x - 4, y - 4), (x + 4, y + 4)]), math.degrees(math.atan2(sa, ca)) + 90, math.degrees(math.atan2(sa, ca)) + 270, fill=PSL, width=lw(1.0))
    for t in range(40, 170, 22):   # growth lines
        d.arc(sc([(tipx - t, tipy - t), (tipx + t, tipy + t)]), -72 + max(0, t - 140) * 0.6, -28 - max(0, t - 140) * 0.6, fill=PSD[:3] + (150,), width=lw(0.9))
    d.polygon(sc(shell), outline=OL, width=lw(1.6))
    d.line(sc([(tipx, tipy)] + spline(edge, 3)[-1:]), fill=OL, width=lw(1.0))
    sh = new(); ImageDraw.Draw(sh).polygon(sc(shell), fill=(255, 255, 255, 0))
    glow(im, [([(tipx + 40, tipy - 140), (tipx + 110, tipy - 70)], PSL[:3] + (70,))], 10, shell)
    return im


def pen_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    # seen from above: a long narrow wedge, the two valves gaping a little along the seam to show the mantle
    for _ in range(16):
        y = rnd.uniform(196, 214)
        d.line(sc([(cx, 192), (cx + rnd.uniform(-30, 30), y)]), fill=GOLD, width=lw(0.7))
    out = [(cx, 196), (cx - 10, 150), (cx - 22, 80), (cx - 26, 34), (cx - 14, 20), (cx, 18), (cx + 14, 20), (cx + 26, 34), (cx + 22, 80), (cx + 10, 150)]
    sm = spline(out + out[:1], 4)
    d.polygon(sc(sm), fill=PS, outline=OL)
    for s in (-1, 1):
        for k in range(5):
            d.line(sc([(cx + s * 2, 190 - k * 2), (cx + s * (8 + k * 3.6), 28 + k * 4)]), fill=PSD, width=lw(1.0))
    d.polygon(sc([(cx, 186), (cx - 4, 120), (cx - 6, 40), (cx, 26), (cx + 6, 40), (cx + 4, 120)]), fill=MAN, outline=OL)
    d.line(sc([(cx, 180), (cx, 34)]), fill=(180, 80, 40, 255), width=lw(0.9))
    return im


save_all('Fish_Pit_HumGrunt', grunt_side(random.Random(7101)), grunt_top(random.Random(7101)))
save_all('Fish_Pit_CarpenterWrasse', wrasse_side(random.Random(7102)), wrasse_top(random.Random(7102)))
save_all('Fish_Pit_PigletSquid', piglet(random.Random(7103), False), piglet(random.Random(7103), True))
save_all('Fish_Pit_NoblePen', pen_side(random.Random(7104)), pen_top(random.Random(7104)))
