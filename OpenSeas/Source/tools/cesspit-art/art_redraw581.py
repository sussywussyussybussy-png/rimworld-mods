# Redraw 581: three more creatures that were land animals, or a land insect, with nothing of the sea in them.
#  - The archivist of the drowned library: was an orange orangutan, a blob with arms. Now a great shaggy orange
#    frogfish, the fish that walks on its pectoral fins as if they were arms: a round lumpy body furred all over with
#    the frogfish's skin filaments in orangutan red, the orangutan's cheek pads become two fleshy flanges framing a
#    wide sad upturned mouth, small deep-set eyes, its long elbowed pectoral "arms" walking it along the floor, one of
#    them hugging a swollen book to its chest, a lure on its snout that is a little rolled index card, and a round fan
#    of a tail.
#  - The prompt crab of the drowned theatre: was a slim plain grey songbird. Now a croaking gourami, the fish that
#    sings out loud: a slim, deep-flanked grey gourami with a dark stripe along it and the songbird's white wing
#    patches on its pectorals, a little pointed mouth open on a note, long thread-like ventral fins trailing like a
#    bird's long tail, a long anal fin and rising bubbles for the song.
#  - The plumb-line cuttle of the drowned boatyard: was a bagworm in a grit case on a silk line. Now a little lead-grey
#    cuttle hanging head-down on one fine thread from the tip of its mantle, its arms gathered together into a point
#    so that the whole of it is the shape of a plumb bob; the mantle crusted with grit and shavings the way the
#    bagworm's case was, a frill of fin round it, two gold eyes with the cuttle's W-shaped pupils.
#   python art_redraw581.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def bubble(d, x, y, r):
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=(220, 240, 250, 230), width=lw(0.9))
    d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x - r * 0.1, y - r * 0.2)]), fill=(255, 255, 255, 220))


def shag(d, pts, rnd, col, n=3, L=5):
    """Skin filaments standing out along an outline: short crooked tufts."""
    for i in range(0, len(pts) - 1, n):
        x, y = pts[i]; x2, y2 = pts[min(i + 1, len(pts) - 1)]
        tx, ty = x2 - x, y2 - y; l = math.hypot(tx, ty) or 1
        nx, ny = ty / l, -tx / l
        ln = L * rnd.uniform(0.6, 1.3)
        d.line(sc([(x, y), (x + nx * ln * 0.6 + tx / l * 1.5, y + ny * ln * 0.6 + ty / l * 1.5), (x + nx * ln, y + ny * ln + rnd.uniform(-1.5, 1.5))]), fill=col, width=lw(1.1))


# ---------------- the archivist frogfish
OR, ORD, ORL = (198, 92, 36, 255), (130, 52, 22, 255), (232, 138, 70, 255)
FACE = (96, 70, 58, 255)
BOOK, BOOKD, PAGE = (70, 92, 70, 255), (40, 56, 40, 255), (232, 222, 196, 255)
CARD = (240, 234, 214, 255)


def arm(d, base, elbow, hand, col, dark, w=8):
    for pts, ww in (([base, elbow, hand], w + 2.4), ([base, elbow, hand], w)):
        d.line(sc(pts), fill=OL if ww > w else col, width=lw(ww), joint='curve')
    d.line(sc([base, elbow]), fill=dark, width=lw(1))
    hx, hy = hand
    fan(d, hx, hy - 2, 20, 160, 9, col, dark, 14)                                          # the fan of a hand on the floor


def archivist_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 110, 108
    # the far arm, walking
    arm(d, (130, 124), (150, 150), (160, 170), ORD, OR, 7)
    # the tail fan, round, at the back
    fan(d, 52, 112, 140, 250, 30, OR, ORD, 9)
    # the body: round and lumpy, deepest just behind the head
    body = spline([(150, 78), (164, 96), (170, 120), (160, 142), (134, 154), (104, 152), (76, 140), (58, 120), (60, 96), (78, 74), (104, 62), (130, 64), (150, 78)], 10)
    out = outlined(layer_poly(body, OR), 1.0)
    soft(out, body, [([(80, 66), (150, 100)], ORL[:3] + (170,)), ([(66, 124), (160, 158)], ORD[:3] + (200,))], 6)
    sp = new(); sd = ImageDraw.Draw(sp)                                                    # the warty mottle
    for _ in range(70):
        x, y = rnd.uniform(60, 168), rnd.uniform(64, 154); r = rnd.uniform(1, 3)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([ORD, ORL, ORD])[:3] + (150,))
    out.alpha_composite(clip_to(sp.filter(ImageFilter.GaussianBlur(0.5 * S)), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    shag(d, body[::-1], rnd, ORD, 2, 6)
    # the soft dorsal fin along the back, low and furred
    dor = spline([(76, 76), (88, 58), (104, 52), (118, 56), (124, 64)], 8)
    d.polygon(sc(dor + [(110, 66), (88, 72)]), fill=OR, outline=OL)
    for k in range(1, len(dor) - 1, 3): d.line(sc([dor[k], (dor[k][0] + 2, dor[k][1] + 10)]), fill=ORD, width=lw(0.7))
    shag(d, dor, rnd, ORD, 2, 4)
    # the cheek flanges: fleshy discs framing the face, the orangutan's pads
    d.ellipse(sc([(136, 72), (170, 118)]), fill=ORD, outline=OL, width=lw(1.2))
    d.ellipse(sc([(140, 76), (166, 114)]), fill=OR)
    shag(d, spline([(150, 72), (168, 84), (172, 100), (166, 116), (152, 120)], 6), rnd, ORD, 2, 5)
    d.polygon(sc([(146, 82), (162, 88), (164, 106), (150, 112), (144, 98)]), fill=FACE, outline=OL)    # the bare face
    eye(d, 152, 92, 3.4, iris=(30, 18, 10, 255))
    d.arc(sc([(146, 86), (158, 92)]), 190, 340, fill=OL, width=lw(1.2))                   # the heavy brow
    # the wide sad upturned mouth
    d.line(sc(spline([(164, 100), (160, 108), (150, 110), (144, 106)], 6)), fill=OL, width=lw(1.8))
    # the lure: a thin rod off the snout with a rolled index card on the end
    d.line(sc(spline([(160, 84), (170, 66), (182, 58)], 6)), fill=OL, width=lw(1.4))
    d.polygon(sc([(178, 52), (192, 56), (190, 64), (176, 60)]), fill=CARD, outline=OL)
    for k in range(2): d.line(sc([(180 + k * 2, 56 + k * 2), (188 + k * 2, 58 + k * 2)]), fill=(150, 130, 120, 255), width=lw(0.6))
    # the near arm, hugging a book to the chest, and its elbow propped on the floor
    d.polygon(sc([(118, 112), (148, 104), (154, 140), (124, 148)]), fill=BOOK, outline=OL)
    d.polygon(sc([(148, 104), (152, 106), (158, 142), (154, 140)]), fill=PAGE, outline=OL)
    d.line(sc([(120, 116), (126, 146)]), fill=BOOKD, width=lw(2))
    d.line(sc([(130, 124), (148, 120)]), fill=(200, 170, 80, 255), width=lw(1.2))
    arm(d, (112, 128), (124, 158), (144, 172), OR, ORD, 9)
    d.line(sc(spline([(124, 158), (138, 140), (150, 126)], 6)), fill=OL, width=lw(8.8))   # the forearm round the book
    d.line(sc(spline([(124, 158), (138, 140), (150, 126)], 6)), fill=OR, width=lw(6.4))
    fan(d, 150, 124, 220, 330, 8, OR, ORD, 14)
    shag(d, spline([(112, 128), (124, 158), (138, 140), (150, 126)], 6), rnd, ORD, 2, 4)
    # the small pelvic "feet" under the throat
    fan(d, 140, 150, 60, 130, 10, ORD, OR, 14)
    return im


def archivist_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    fan(d, cx, 166, 50, 130, 30, OR, ORD, 9)
    for s in (-1, 1):                                                                      # the arms out to the sides, elbows bent
        arm(d, (cx + s * 24, 96), (cx + s * 50, 112), (cx + s * 58, 88), OR, ORD, 9)
    body = spline([(cx, 52), (cx + 34, 66), (cx + 40, 104), (cx + 28, 140), (cx, 154), (cx - 28, 140), (cx - 40, 104), (cx - 34, 66), (cx, 52)], 10)
    out = outlined(layer_poly(body, OR), 1.0)
    soft(out, body, [([(cx - 18, 60), (cx + 18, 130)], ORL[:3] + (150,))], 6)
    sp = new(); sd = ImageDraw.Draw(sp)
    for _ in range(60):
        x, y = rnd.uniform(cx - 40, cx + 40), rnd.uniform(52, 154); r = rnd.uniform(1, 3)
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([ORD, ORL])[:3] + (140,))
    out.alpha_composite(clip_to(sp, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    shag(d, body[::-1], rnd, ORD, 2, 6)
    for s in (-1, 1):                                                                      # the cheek flanges
        d.ellipse(sc([(cx + s * 26 - 12, 54), (cx + s * 26 + 12, 80)]), fill=ORD, outline=OL)
        eye(d, cx + s * 10, 62, 3.2, iris=(30, 18, 10, 255))
    d.polygon(sc([(cx - 14, 66), (cx + 14, 66), (cx + 8, 50), (cx - 8, 50)]), fill=FACE, outline=OL)
    d.line(sc([(cx - 12, 52), (cx + 12, 52)]), fill=OL, width=lw(1.6))
    d.line(sc([(cx, 52), (cx, 36)]), fill=OL, width=lw(1.4))                               # the lure and its card
    d.polygon(sc([(cx - 6, 28), (cx + 6, 28), (cx + 6, 36), (cx - 6, 36)]), fill=CARD, outline=OL)
    d.polygon(sc([(cx + 6, 100), (cx + 30, 96), (cx + 32, 124), (cx + 8, 128)]), fill=BOOK, outline=OL)    # the book under the arm
    d.line(sc([(cx + 8, 102), (cx + 10, 126)]), fill=BOOKD, width=lw(2))
    d.line(sc([(cx - 4, 70), (cx - 2, 150)]), fill=ORD, width=lw(1.6))
    return im


# ---------------- the croaking gourami
GG, GGD, GGL = (140, 146, 150, 255), (70, 76, 84, 255), (196, 202, 206, 255)
WP = (246, 246, 244, 255)


def gourami_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(178 - t * 4.6, 112 + math.sin(t / 25 * math.pi) * 2) for t in range(26)]
    top, bot, body = body_of(spine, [18, 36, 46, 44, 36, 24, 12], 0.22)
    tx, ty = spine[-1]
    # the tail, a rounded fan with a pointed middle
    d.polygon(sc([(tx + 6, ty - 6), (tx - 22, ty - 20), (tx - 34, ty), (tx - 22, ty + 20), (tx + 6, ty + 6)]), fill=GG, outline=OL)
    for k in range(7): d.line(sc([(tx + 4, ty), (tx - 30 + abs(k - 3) * 4, ty - 18 + k * 6)]), fill=GGD, width=lw(0.6))
    # the long anal fin, from the throat to the tail
    an = [(150, at(bot, 150)[1] - 2)] + [(146 - k * 5, at(bot, 146 - k * 5)[1] + 10 + k * 0.6) for k in range(17)] + [(tx + 4, ty + 4)]
    d.polygon(sc(an), fill=GGD, outline=OL)
    for k in range(1, 17, 2): d.line(sc([(an[k][0], at(bot, an[k][0])[1]), an[k]]), fill=GG, width=lw(0.6))
    # the short dorsal, set back
    dor = [(96, at(top, 96)[1] + 2), (90, at(top, 90)[1] - 12), (70, at(top, 70)[1] - 14), (62, at(top, 62)[1] + 2)]
    d.polygon(sc(dor), fill=GGD, outline=OL)
    out = outlined(layer_poly(body, GG), 1.0)
    soft(out, body, [([(70, 80), (180, 104)], GGL[:3] + (170,)), ([(60, 124), (170, 146)], GGD[:3] + (120,))], 5)
    st = new(); ImageDraw.Draw(st).line(sc([(172, 108), (130, 112), (90, 114), (60, 113)]), fill=GGD, width=lw(4))   # the dark stripe
    out.alpha_composite(clip_to(st.filter(ImageFilter.GaussianBlur(1.2 * S)), body))
    sp = new(); sd = ImageDraw.Draw(sp)                                                    # a fine dusting of darker scales
    for _ in range(50):
        x, y = rnd.uniform(70, 170), rnd.uniform(90, 132)
        sd.arc(sc([(x - 2, y - 1.5), (x + 2, y + 1.5)]), 0, 180, fill=GGD[:3] + (120,), width=lw(0.5))
    out.alpha_composite(clip_to(sp, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = max(top + bot, key=lambda q: q[0])
    # the little pointed mouth, open on a note
    d.polygon(sc([(hx - 2, hy - 2), (hx + 6, hy - 5), (hx + 1, hy), (hx + 6, hy + 4), (hx - 2, hy + 2)]), fill=GGD, outline=OL)
    eye(d, hx - 12, hy - 6, 4.4, iris=(170, 40, 30, 255))
    d.arc(sc([(hx - 30, hy - 14), (hx - 20, hy + 12)]), 300, 60, fill=GGD, width=lw(1.2))   # the gill cover
    # the pectoral, the songbird's white wing patch on it
    fan(d, 146, 118, 110, 200, 20, GGL, GGD, 10)
    wp = spline([(140, 116), (130, 112), (128, 122), (136, 126)], 6)
    d.polygon(sc(wp), fill=WP, outline=GGD)
    # the long thread-like ventral fins, trailing like a long bird's tail
    for k, c in ((0, GGD), (1, GG)):
        pts = spline([(150, at(bot, 150)[1] - 2), (130 - k * 4, 150 + k * 3), (90, 166 + k * 4), (50 - k * 6, 170 + k * 6)], 10)
        d.line(sc(pts), fill=OL, width=lw(2.2)); d.line(sc(pts), fill=c, width=lw(1.1))
    for k in range(5): bubble(d, hx + 10 + k * 4, hy - 10 - k * 9, 1.6 + k * 0.5)       # the song
    return im


def gourami_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1):
        fan(d, cx + s * 8, 78, 180 if s < 0 else -60, 240 if s < 0 else 0, 20, GGL, GGD, 10)
        d.ellipse(sc([(cx + s * 18 - 5, 80), (cx + s * 18 + 5, 90)]), fill=WP, outline=GGD)
        pts = spline([(cx + s * 4, 92), (cx + s * 14, 130), (cx + s * 16, 170), (cx + s * 12, 196)], 10)
        d.line(sc(pts), fill=OL, width=lw(2.2)); d.line(sc(pts), fill=GG, width=lw(1.1))
    d.polygon(sc([(cx - 6, 160), (cx - 18, 186), (cx, 194), (cx + 18, 186), (cx + 6, 160)]), fill=GG, outline=OL)
    spine = [(cx, 44 + t * 4.6) for t in range(26)]
    top, bot = nosed(spine, [8, 16, 18, 16, 12, 8, 5], 0.24)
    body = poly(top, bot)
    out = outlined(layer_poly(body, GG), 1.0)
    soft(out, body, [([(cx - 3, 50), (cx + 3, 150)], GGD[:3] + (200,))], 3)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): eye(d, cx + s * 7, 56, 3, iris=(170, 40, 30, 255))
    for k in range(4): bubble(d, cx + (k % 2) * 4 - 2, 36 - k * 8, 1.4 + k * 0.4)
    return im


# ---------------- the plumb-line cuttle
LD, LDD, LDL = (112, 118, 126, 255), (62, 66, 74, 255), (162, 168, 176, 255)
GRIT = [(150, 140, 120, 255), (96, 90, 80, 255), (190, 180, 160, 255), (80, 84, 90, 255)]
GOLD = (220, 180, 60, 255)


def cuttle_eye(d, x, y, r):
    d.ellipse(sc([(x - r - 0.8, y - r - 0.8), (x + r + 0.8, y + r + 0.8)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=GOLD)
    d.line(sc([(x - r * 0.7, y - r * 0.2), (x - r * 0.35, y + r * 0.35), (x, y - r * 0.1), (x + r * 0.35, y + r * 0.35), (x + r * 0.7, y - r * 0.2)]), fill=OL, width=lw(1.2))


def plumb_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.line(sc([(cx, 4), (cx, 44)]), fill=(220, 226, 232, 230), width=lw(0.8))              # the thread
    # the fin frill round the mantle
    frill = spline([(cx, 40), (cx + 22, 52), (cx + 30, 80), (cx + 26, 112), (cx + 16, 128)], 10)
    d.polygon(sc(frill + [(cx - p[0] + cx, p[1]) for p in frill[::-1]][::-1][::-1]), fill=LDL[:3] + (200,), outline=OL)
    for k in range(1, len(frill), 3):
        for s in (-1, 1): d.line(sc([(cx + s * (frill[k][0] - cx) * 0.7, frill[k][1]), (cx + s * (frill[k][0] - cx), frill[k][1])]), fill=LD, width=lw(0.6))
    # the mantle, a plumb bob's body: broad at the shoulder, narrowing to the head
    mantle = spline([(cx, 44), (cx + 20, 60), (cx + 22, 92), (cx + 14, 122), (cx, 128), (cx - 14, 122), (cx - 22, 92), (cx - 20, 60), (cx, 44)], 10)
    out = outlined(layer_poly(mantle, LD), 1.0)
    soft(out, mantle, [([(cx - 16, 50), (cx - 2, 120)], LDL[:3] + (170,)), ([(cx + 4, 60), (cx + 24, 126)], LDD[:3] + (180,))], 5)
    gr = new(); gd = ImageDraw.Draw(gr)                                                    # the grit and shavings crusted on it
    for _ in range(90):
        x, y = rnd.uniform(cx - 22, cx + 22), rnd.uniform(46, 124); r = rnd.uniform(0.8, 2.4)
        gd.ellipse(sc([(x - r, y - r), (x + r * rnd.uniform(0.8, 1.6), y + r)]), fill=rnd.choice(GRIT))
    for _ in range(8):
        x, y = rnd.uniform(cx - 16, cx + 16), rnd.uniform(52, 116); a = rnd.uniform(0, math.pi)
        gd.arc(sc([(x - 4, y - 2), (x + 4, y + 2)]), math.degrees(a), math.degrees(a) + 160, fill=(200, 170, 120, 255), width=lw(1))
    out.alpha_composite(clip_to(gr, mantle))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the head and its gold eyes
    head = spline([(cx - 14, 122), (cx - 16, 136), (cx - 10, 146), (cx + 10, 146), (cx + 16, 136), (cx + 14, 122)], 8)
    d.polygon(sc(head), fill=LD, outline=OL)
    for s in (-1, 1): cuttle_eye(d, cx + s * 9, 134, 4.2)
    # the arms gathered together into the point of the bob
    for k, s in enumerate((-1, -0.5, 0, 0.5, 1)):
        pts = spline([(cx + s * 10, 144), (cx + s * 6, 168), (cx + s * 2, 190), (cx, 206)], 8)
        d.line(sc(pts), fill=OL, width=lw(4.2 - abs(s) * 1.2)); d.line(sc(pts), fill=LDL if k % 2 else LD, width=lw(2.6 - abs(s) * 1.0))
    d.polygon(sc([(cx - 3, 200), (cx + 3, 200), (cx, 212)]), fill=LDD, outline=OL)
    return im


def plumb_top(rnd):
    cx, cy = 112, 112
    im = new(); d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - 40, cy - 40), (cx + 40, cy + 40)]), fill=LDL[:3] + (200,), outline=OL, width=lw(1))
    for k in range(24):
        a = k * math.pi / 12
        d.line(sc([(cx + math.cos(a) * 28, cy + math.sin(a) * 28), (cx + math.cos(a) * 38, cy + math.sin(a) * 38)]), fill=LD, width=lw(0.6))
    m = [(cx + math.cos(k * math.pi / 30) * 30, cy + math.sin(k * math.pi / 30) * 30) for k in range(60)]
    out = outlined(layer_poly(m, LD), 1.0)
    soft(out, m, [([(cx - 26, cy - 26), (cx + 6, cy + 6)], LDL[:3] + (170,))], 6)
    gr = new(); gd = ImageDraw.Draw(gr)
    for _ in range(90):
        x, y = rnd.uniform(cx - 30, cx + 30), rnd.uniform(cy - 30, cy + 30); r = rnd.uniform(0.8, 2.4)
        gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice(GRIT))
    out.alpha_composite(clip_to(gr, m))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - 3, cy - 3), (cx + 3, cy + 3)]), fill=(220, 226, 232, 255), outline=OL)   # where the thread goes up
    return im


save_all('Fish_Pit_Archivist', archivist_side(random.Random(5811)), archivist_top(random.Random(5811)))
save_all('Fish_Pit_PromptCrab', gourami_side(random.Random(5812)), gourami_top(random.Random(5812)))
save_all('Fish_Pit_PlumbLineCuttle', plumb_side(random.Random(5813)), plumb_top(random.Random(5813)))
