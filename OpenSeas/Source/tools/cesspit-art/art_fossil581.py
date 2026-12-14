# Round 581 (14 Dec): the fossil bed's stuck skull sledge (a timber sledge with the great skeleton's skull on it, dug out
# whole, jacketed in plaster and sacking and roped down, the tow ropes slack in front), the diggers' tent (a ridge tent
# gone green and soft, its door flap tied back) and the diggers' hearth (a ring of stones, three of them ammonites, a
# kettle on a tripod over the ash). 128px.
#   python art_fossil581.py <OpenSeas Textures>/Cesspit/Features
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (22, 20, 18, 255)
WOOD, WOODD, WOODL = (124, 92, 60, 255), (78, 56, 36, 255), (160, 124, 84, 255)
PLAS, PLASD, PLASL = (226, 220, 204, 255), (178, 170, 150, 255), (246, 242, 230, 255)
SACK = (176, 150, 110, 255)
BONE, BONED = (140, 96, 60, 255), (86, 56, 34, 255)
ROPE, ROPED = (196, 172, 120, 255), (130, 108, 70, 255)
CAN, CAND, CANL = (128, 140, 96, 255), (84, 96, 62, 255), (164, 174, 124, 255)
STONE, STONED, STONEL = (150, 140, 124, 255), (100, 92, 80, 255), (186, 176, 160, 255)


def save(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, name + '.png'))


def sc(pts): return [(x * S, y * S) for x, y in pts]
def new(): return Image.new('RGBA', (W, W), (0, 0, 0, 0))
def lw(w): return max(1, int(w * S))


def poly(d, pts, fill, w=1.4):
    d.polygon(sc(pts), fill=OL); d.line(sc(pts + [pts[0]]), fill=OL, width=lw(w * 2))
    d.polygon(sc(pts), fill=fill)


def shadow(im, box, blur=3, a=110):
    s = new(); ImageDraw.Draw(s).ellipse(sc([box[:2], box[2:]]), fill=(0, 0, 0, a))
    im.alpha_composite(s.filter(ImageFilter.GaussianBlur(blur * S)))


def line(d, pts, col, w):
    d.line(sc(pts), fill=OL, width=lw(w + 1.4), joint='curve'); d.line(sc(pts), fill=col, width=lw(w), joint='curve')


def spline(ps, n=8):
    out = []
    for i in range(len(ps) - 1):
        p0 = ps[max(i - 1, 0)]; p1 = ps[i]; p2 = ps[i + 1]; p3 = ps[min(i + 2, len(ps) - 1)]
        for k in range(n):
            t = k / n; t2, t3 = t * t, t * t * t
            out.append(tuple(0.5 * (2 * p1[j] + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t2 + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t3) for j in range(2)))
    out.append(ps[-1])
    return out


def ammonite(d, x, y, r, col=STONE, dk=STONED):
    d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=col, outline=OL, width=lw(0.9))
    pts = [(x + math.cos(a) * r * 0.85 * math.exp(-a * 0.11) , y + math.sin(a) * r * 0.68 * math.exp(-a * 0.11)) for a in [i * 0.3 for i in range(40)]]
    d.line(sc(pts), fill=dk, width=lw(0.8))
    for i in range(0, 36, 3):
        a = i * 0.3; k = math.exp(-a * 0.11)
        d.line(sc([(x + math.cos(a) * r * 0.85 * k, y + math.sin(a) * r * 0.68 * k), (x + math.cos(a) * r * 0.6 * k, y + math.sin(a) * r * 0.48 * k)]), fill=dk, width=lw(0.5))


def sledge():
    rnd = random.Random(5811)
    im = new()
    shadow(im, (14, 30, 114, 112), 4, 120)
    d = ImageDraw.Draw(im)
    # the tow ropes, slack on the stone in front (up), dropped where the haulers let go
    for sx in (40, 88):
        pts = spline([(sx, 34), (sx + rnd.uniform(-8, 8), 22), (sx + rnd.uniform(-14, 14), 12), (sx + rnd.uniform(-10, 10), 6)])
        line(d, pts, ROPE, 1.6)
    # runners, curled up at the front
    for rx in (30, 98):
        pts = spline([(rx, 110), (rx, 50), (rx + 1, 38), (rx - 3 if rx < 64 else rx + 3, 30), (rx, 26)])
        line(d, pts, WOODD, 4.6)
        d.line(sc(pts), fill=WOOD, width=lw(2.4))
    for y in range(44, 108, 10):   # crossboards
        poly(d, [(24, y), (104, y), (104, y + 6), (24, y + 6)], WOOD if (y // 10) % 2 else WOODL, 0.8)
        d.line(sc([(26, y + 3), (102, y + 3.4)]), fill=WOODD, width=lw(0.5))
    # the jacketed skull: a long plaster lump, the snout towards the front, sacking showing in the plaster
    jacket = spline([(64, 12), (68, 20), (71, 36), (80, 54), (90, 76), (88, 96), (76, 106), (52, 106), (40, 96), (38, 76), (48, 54), (57, 36), (60, 20), (64, 12)], 10)   # the long beak forward
    poly(d, jacket, PLAS, 1.2)
    for _ in range(26):
        x, y = rnd.uniform(46, 82), rnd.uniform(44, 100)
        d.line(sc([(x, y), (x + 4, y + rnd.uniform(-1, 1))]), fill=PLASD, width=lw(0.6))
    for _ in range(8):   # sacking weave where the plaster is thin
        x, y = rnd.uniform(48, 80), rnd.uniform(50, 96)
        d.rectangle(sc([(x, y), (x + 3, y + 3)]), fill=SACK)
    d.line(sc([(62, 18), (61, 36), (56, 50)]), fill=PLASL, width=lw(1.2))
    # the cracked place where the bone shows: an eye socket and a row of teeth
    crack = [(58, 70), (66, 64), (78, 68), (80, 80), (70, 86), (60, 82)]
    poly(d, crack, BONE, 0.9)
    d.ellipse(sc([(66, 70), (74, 78)]), fill=BONED, outline=OL, width=lw(0.6))
    for k in range(4): d.polygon(sc([(61 + k * 4, 82), (63 + k * 4, 86), (65 + k * 4, 82)]), fill=PLASL, outline=OL)
    for (x0, y0, x1, y1) in [(26, 54, 102, 58), (26, 92, 102, 88)]:   # roped down at the corners
        line(d, [(x0, y0), (64, (y0 + y1) / 2 - 2), (x1, y1)], ROPE, 1.4)
        for xx in range(30, 100, 5): d.line(sc([(xx, (y0 + y1) / 2 - 1.5), (xx + 2, (y0 + y1) / 2 + 0.5)]), fill=ROPED, width=lw(0.5))
    # the careful tag tied on
    d.line(sc([(84, 60), (92, 64)]), fill=OL, width=lw(0.6))
    poly(d, [(90, 62), (98, 62), (98, 68), (90, 68)], (236, 226, 190, 255), 0.6)
    for k in range(2): d.line(sc([(91.5, 64 + k * 2), (96.5, 64 + k * 2)]), fill=(90, 70, 60, 255), width=lw(0.4))
    # scree heaped against the runners' front
    for _ in range(14):
        x, y, r = rnd.uniform(24, 104), rnd.uniform(18, 30), rnd.uniform(1.6, 3.4)
        d.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=STONE, outline=OL, width=lw(0.6))
    return im


def tent():
    rnd = random.Random(5812)
    im = new()
    shadow(im, (10, 64, 118, 118), 4, 120)
    d = ImageDraw.Draw(im)
    # guy ropes and pegs
    for (a, b) in [((26, 42), (8, 34)), ((26, 90), (8, 104)), ((100, 42), (120, 32)), ((100, 90), (120, 104))]:
        d.line(sc([a, b]), fill=ROPED, width=lw(0.8))
        d.rectangle(sc([(b[0] - 1.2, b[1] - 1.2), (b[0] + 1.2, b[1] + 1.2)]), fill=WOODD, outline=OL)
    # the side of the roof, sagging between the poles; ridge from the front pole (bottom) to the back (top)
    roofL = [(64, 22), (64, 82), (18, 108), (22, 42)]
    roofR = [(64, 22), (106, 42), (110, 108), (64, 82)]
    poly(d, roofL, CAN, 1.2); poly(d, roofR, CAND, 1.2)
    for k in range(1, 5):
        t = k / 5.0
        d.line(sc([(64, 22 + 60 * t), (22 - 4 * t + 0, 42 + 66 * t)]), fill=CAND, width=lw(0.6))
        d.line(sc([(64, 22 + 60 * t), (106 + 4 * t, 42 + 66 * t)]), fill=(70, 80, 52, 255), width=lw(0.6))
    # the front: the door triangle, its flap tied back, the dark inside with a lamp and the end of a camp bed
    front = [(64, 74), (92, 116), (36, 116)]
    poly(d, front, CANL, 1.2)
    door = [(64, 80), (78, 116), (52, 116)]
    poly(d, door, (36, 40, 30, 255), 0.8)
    d.ellipse(sc([(60, 98), (66, 104)]), fill=(250, 200, 110, 255))
    d.rectangle(sc([(54, 110), (66, 114)]), fill=(120, 104, 80, 255))
    poly(d, [(64, 80), (52, 116), (44, 112), (56, 96)], CAN, 0.8)                    # the flap, tied back
    line(d, [(46, 104), (52, 102)], ROPE, 0.8)
    d.line(sc([(64, 74), (64, 120)]), fill=WOODD, width=lw(1.4))                      # the front pole
    # gone green and soft: weed on the canvas and a few streamers swaying off the ridge
    for _ in range(18):
        x, y = rnd.uniform(26, 104), rnd.uniform(34, 100)
        d.ellipse(sc([(x - 1.6, y - 1.1), (x + 1.6, y + 1.1)]), fill=(92, 126, 70, 200))
    for x in (40, 64, 88):
        pts = spline([(x, 30 + abs(64 - x) * 0.3), (x + 4, 20), (x - 2, 12), (x + 3, 4)])
        line(d, pts, (96, 136, 70, 255), 1.2)
    return im


def hearth():
    rnd = random.Random(5813)
    im = new()
    shadow(im, (18, 60, 110, 112), 3, 110)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(34, 62), (94, 100)]), fill=(70, 70, 70, 255), outline=OL, width=lw(1))   # ash gone to silt
    d.ellipse(sc([(44, 70), (84, 94)]), fill=(110, 108, 104, 255))
    for _ in range(10):
        x, y = rnd.uniform(48, 80), rnd.uniform(74, 90)
        d.line(sc([(x, y), (x + 6, y + rnd.uniform(-2, 2))]), fill=(40, 34, 30, 255), width=lw(1.6))
    stones = []
    for k in range(11):
        a = k / 11.0 * 2 * math.pi
        stones.append((64 + math.cos(a) * 34, 81 + math.sin(a) * 22, rnd.uniform(6, 8), k in (1, 5, 8)))
    stones.sort(key=lambda s: s[1])
    for (x, y, r, amm) in stones:
        if amm: ammonite(d, x, y, r, (196, 170, 130, 255), (128, 100, 70, 255))
        else:
            poly(d, [(x - r, y), (x - r * 0.6, y - r * 0.7), (x + r * 0.5, y - r * 0.8), (x + r, y - r * 0.1), (x + r * 0.6, y + r * 0.7), (x - r * 0.5, y + r * 0.7)], rnd.choice([STONE, STONEL, (136, 128, 116, 255)]), 0.9)
    # the tripod and the kettle on its hook
    for (fx, fy) in [(40, 96), (88, 96), (64, 60)]:
        line(d, [(fx, fy), (64, 26)], WOODD, 1.6)
    d.line(sc([(64, 26), (64, 52)]), fill=OL, width=lw(0.8))
    k = [(52, 60), (76, 60), (80, 72), (74, 80), (54, 80), (48, 72)]
    poly(d, k, (60, 58, 56, 255), 1.0)
    d.arc(sc([(52, 46), (76, 66)]), 180, 360, fill=OL, width=lw(1))
    poly(d, [(76, 66), (88, 60), (90, 62), (80, 70)], (60, 58, 56, 255), 0.8)        # the spout
    d.line(sc([(54, 64), (60, 62)]), fill=(140, 136, 130, 255), width=lw(1.2))
    return im


save(sledge(), 'SkullSledge')
save(tent(), 'DiggersTent')
save(hearth(), 'DiggersHearth')
print('ok')
