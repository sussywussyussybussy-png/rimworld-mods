# Art for the sushi bar's own rounds in the cesspit loop (area SushiBar). Run from OpenSeas/:
#   python3 Source/AudioGen/cloud/PitArt_SushiBar.py mopbucketwet snackbowlempty
import sys, os; sys.path.insert(0, os.path.dirname(__file__)); from CesspitArt import *

COOKING = 'Textures/OpenSeas/Cooking/'


def mopbucketwet():
    # round 1500, WET FLOOR: the mop and bucket as it is (MopBucket.png, a little smaller and to the right), standing
    # in a pale puddle, with a yellow folding wet-floor sign beside it on the left and a little black figure on the
    # board going over backwards
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    # the puddle, spread out from under the bucket
    d.ellipse([96, 404, 506, 494], fill=(150, 190, 214, 170), outline=(90, 132, 162, 220), width=6)
    d.ellipse([300, 470, 380, 486], fill=(226, 240, 250, 190))
    d.ellipse([150, 430, 230, 446], fill=(226, 240, 250, 170))
    # the bucket, the same picture as the dry one, smaller
    src = Image.open(COOKING + 'MopBucket.png').convert('RGBA').resize((340, 340), Image.LANCZOS)
    im.alpha_composite(src, (166, 136))
    d = ImageDraw.Draw(im)
    # the wet-floor sign: a yellow folding board seen three-quarter on, the back leg showing behind
    back = [(84, 112), (160, 112), (214, 462), (166, 462)]
    d.polygon(back, fill=(198, 156, 26, 255), outline=OUTLINE)
    d.line(back + [back[0]], fill=OUTLINE, width=12)
    front = [(84, 112), (160, 112), (150, 472), (14, 472)]
    d.polygon(front, fill=(248, 208, 44, 255), outline=OUTLINE)
    d.line(front + [front[0]], fill=OUTLINE, width=12)
    d.line([(88, 132), (34, 452)], fill=(255, 240, 150, 255), width=9)             # light, upper left
    d.rounded_rectangle([72, 96, 172, 124], 6, fill=(64, 64, 70, 255), outline=OUTLINE, width=6)   # the hinge cap
    # a little figure going over backwards on the board, in black, big enough to read
    fig = (22, 20, 24, 255)
    d.ellipse([96, 190, 136, 230], fill=fig)                                       # the head, thrown back
    d.line([(108, 228), (78, 318)], fill=fig, width=18)                            # the body, tipping
    d.line([(100, 252), (136, 262)], fill=fig, width=13)                           # an arm flung out
    d.line([(94, 260), (58, 226)], fill=fig, width=13)                             # the other, up
    d.line([(78, 318), (128, 330)], fill=fig, width=15)                            # a leg kicked up
    d.line([(128, 330), (138, 300)], fill=fig, width=13)
    d.line([(78, 318), (60, 384)], fill=fig, width=15)                             # the other leg, sliding
    d.line([(30, 398), (140, 398)], fill=fig, width=9)                             # the floor
    for (x, y) in ((44, 420), (82, 426), (120, 420)):                              # drops
        d.ellipse([x - 8, y - 8, x + 8, y + 8], fill=fig)
    im.resize((128, 128), Image.LANCZOS).save(COOKING + 'MopBucket_Wet.png')


def snackbowlempty():
    # round 1515, THE BOWL SAYS HOW FULL: the snack bowl as it is (SnackBowl.png), with the snacks gone: the red
    # lacquer inside shows, darker on the back wall, paler on the bottom, a shine at the upper left, a few crumbs
    S = 512
    lay = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(lay)
    box = [66, 158, 446, 308]                                                      # the opening, inside the rim
    d.ellipse(box, fill=(70, 20, 20, 255))                                         # the back wall, in shadow
    d.ellipse([84, 180, 428, 308], fill=(104, 32, 28, 255))                        # the wall coming down
    d.ellipse([132, 220, 380, 304], fill=(150, 50, 42, 255))                       # the bottom of the bowl
    d.ellipse([170, 236, 330, 290], fill=(172, 66, 52, 255))                       # catching the light
    d.arc([92, 170, 300, 300], 196, 250, fill=(214, 116, 100, 255), width=10)      # a shine on the wall, upper left
    d.ellipse(box, outline=OUTLINE, width=9)                                       # the rim's inner edge
    rnd = random.Random(1515)
    # what is left: one pale cracker, one green pea, a crumb or two, and dust
    for (x, y, r, c) in ((296, 262, 17, (236, 226, 200)), (218, 278, 13, (226, 190, 120)), (338, 282, 10, (130, 158, 88)),
                         (250, 252, 7, (214, 176, 112))):
        d.ellipse([x - r, y - r * 0.72, x + r, y + r * 0.72], fill=c + (255,), outline=OUTLINE, width=5)
        d.ellipse([x - r * 0.55, y - r * 0.5, x - r * 0.05, y - r * 0.15], fill=(255, 250, 235, 200))
    for k in range(12):
        x = rnd.uniform(170, 360); y = rnd.uniform(246, 296)
        d.ellipse([x - 3, y - 2.5, x + 3, y + 2.5], fill=(214, 176, 112, 255))
    im = Image.open(COOKING + 'SnackBowl.png').convert('RGBA')
    im.alpha_composite(lay.resize((128, 128), Image.LANCZOS))
    im.save(COOKING + 'SnackBowl_Empty.png')


def _shutters(W, x0, x1, wood, dark, light, iron, out):
    # round 1567, THE SHUTTERS: wooden storm shutters drawn over a bar's counter, the same size as the bar's own
    # picture (W x 200) so they lie on it: horizontal boards between the two lanterns, from the back edge to the
    # cupboards (left showing), two battens nailed across, an iron hasp and padlock at the middle, and a paper
    # slip pinned to the left board saying the house is shut
    S = 4
    im = Image.new('RGBA', (W * S, 200 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    y0, y1 = 14, 152
    rows = 5
    h = (y1 - y0) / float(rows)
    rnd = random.Random(1567 + W)
    d.rectangle([x0 * S, y0 * S, x1 * S, y1 * S], fill=dark, outline=OUTLINE, width=4 * S)
    for k in range(rows):
        top = y0 + k * h + 1.5; bot = y0 + (k + 1) * h - 1.5
        shade = rnd.randint(-10, 10)
        col = tuple(max(0, min(255, c + shade)) for c in wood[:3]) + (255,)
        d.rectangle([(x0 + 3) * S, top * S, (x1 - 3) * S, bot * S], fill=col, outline=OUTLINE, width=2 * S)
        d.line([((x0 + 6) * S, (top + 2.5) * S), ((x1 - 8) * S, (top + 2.5) * S)], fill=light, width=2 * S)   # light, upper edge
        for g in range(int((x1 - x0) / 34)):                                                        # the grain
            gx = rnd.uniform(x0 + 12, x1 - 40); gy = rnd.uniform(top + 7, bot - 4); gl = rnd.uniform(16, 40)
            d.line([(gx * S, gy * S), ((gx + gl) * S, (gy + rnd.uniform(-1, 1)) * S)], fill=dark, width=S)
        if rnd.random() < 0.6:                                                                      # a knot
            kx = rnd.uniform(x0 + 30, x1 - 30); ky = (top + bot) / 2
            d.ellipse([(kx - 4) * S, (ky - 2.5) * S, (kx + 4) * S, (ky + 2.5) * S], outline=dark, width=S)
    span = x1 - x0
    for bx in (x0 + span * 0.2, x1 - span * 0.2):                                                    # the battens
        d.rectangle([(bx - 9) * S, (y0 + 2) * S, (bx + 9) * S, (y1 - 2) * S], fill=tuple(max(0, c - 18) for c in wood[:3]) + (255,), outline=OUTLINE, width=3 * S)
        d.line([((bx - 6) * S, (y0 + 6) * S), ((bx - 6) * S, (y1 - 6) * S)], fill=light, width=2 * S)
        for k in range(rows):
            ny = y0 + (k + 0.5) * h
            d.ellipse([(bx - 2.5) * S, (ny - 2.5) * S, (bx + 2.5) * S, (ny + 2.5) * S], fill=iron, outline=OUTLINE, width=S)
    mx = (x0 + x1) / 2.0; my = (y0 + y1) / 2.0                                                      # the hasp and padlock
    d.rounded_rectangle([(mx - 22) * S, (my - 7) * S, (mx + 22) * S, (my + 7) * S], 3 * S, fill=iron, outline=OUTLINE, width=3 * S)
    d.line([((mx - 18) * S, (my - 4) * S), ((mx + 14) * S, (my - 4) * S)], fill=(150, 150, 156, 255), width=S * 2)
    d.arc([(mx - 9) * S, (my - 4) * S, (mx + 9) * S, (my + 16) * S], 180, 360, fill=OUTLINE, width=6 * S)
    d.arc([(mx - 9) * S, (my - 4) * S, (mx + 9) * S, (my + 16) * S], 180, 360, fill=(170, 170, 176, 255), width=3 * S)
    d.rounded_rectangle([(mx - 12) * S, (my + 6) * S, (mx + 12) * S, (my + 28) * S], 4 * S, fill=(200, 160, 70, 255), outline=OUTLINE, width=3 * S)
    d.line([((mx - 8) * S, (my + 10) * S), ((mx - 8) * S, (my + 22) * S)], fill=(250, 220, 140, 255), width=2 * S)
    d.ellipse([(mx - 2.5) * S, (my + 13) * S, (mx + 2.5) * S, (my + 18) * S], fill=OUTLINE)
    d.line([(mx * S, (my + 17) * S), (mx * S, (my + 23) * S)], fill=OUTLINE, width=2 * S)
    px = x0 + span * 0.2 + 26; py = y0 + 18                                                         # the paper slip
    slip = [(px * S, py * S), ((px + 30) * S, (py - 2) * S), ((px + 32) * S, (py + 50) * S), ((px + 2) * S, (py + 52) * S)]
    d.polygon(slip, fill=(240, 232, 210, 255), outline=OUTLINE)
    d.line(slip + [slip[0]], fill=OUTLINE, width=3 * S)
    d.ellipse([(px + 12) * S, (py + 1) * S, (px + 18) * S, (py + 7) * S], fill=(160, 40, 34, 255), outline=OUTLINE, width=S)   # the pin
    ink = (30, 26, 28, 255)
    for (ax, ay, bx2, by2) in ((px + 9, py + 14, px + 24, py + 13), (px + 16, py + 10, px + 17, py + 44), (px + 16, py + 22, px + 8, py + 36), (px + 17, py + 22, px + 26, py + 34)):
        d.line([(ax * S, ay * S), (bx2 * S, by2 * S)], fill=ink, width=3 * S)
    return im.resize((W, 200), Image.LANCZOS)


def shutters():
    wood, dark, light, iron = (138, 96, 60, 255), (74, 50, 34, 255), (190, 150, 108, 255), (70, 70, 78, 255)
    _shutters(480, 52, 428, wood, dark, light, iron, OUTLINE).save(COOKING + 'Shutters.png')
    _shutters(800, 52, 748, wood, dark, light, iron, OUTLINE).save(COOKING + 'ShuttersLong.png')
    # the pit bar's: driftwood bleached grey-green by the cesspit's air
    _shutters(480, 52, 428, (132, 150, 140, 255), (72, 88, 84, 255), (188, 206, 196, 255), (60, 76, 78, 255), OUTLINE).save(COOKING + 'ShuttersPit.png')


def certribbon():
    # round 1662, THE SPOTLESS YEAR: a blue silk ribbon tied across the top-left corner of the certificate's frame,
    # drawn over Certificate.png (and the gilt frame) at the same size: a diagonal band with a pale stripe down it,
    # swallowtail ends standing a little past the frame's edges, and a small silver star where it crosses the corner
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    blue, dark, light, stripe = (52, 94, 168, 255), (30, 56, 110, 255), (120, 162, 222, 255), (226, 232, 244, 255)
    import math
    ax, ay, bx, by = 40, 226, 254, 12            # the band's centre line, end to end
    ux, uy = bx - ax, by - ay
    L = math.hypot(ux, uy); ux, uy = ux / L, uy / L
    nx, ny = -uy, ux                              # across the band
    w = 30
    def pt(t, k): return (ax + ux * t + nx * k, ay + uy * t + ny * k)
    band = [pt(0, -w), pt(L, -w), pt(L, w), pt(0, w)]
    d.polygon([pt(10, w), pt(L - 10, w), pt(L - 10, w + 8), pt(10, w + 8)], fill=(0, 0, 0, 70))      # its shadow on the frame
    d.polygon(band, fill=blue)
    d.polygon([pt(0, w), pt(L, w), pt(L, w - 12), pt(0, w - 12)], fill=dark)                          # the shaded fold, lower right
    d.polygon([pt(0, -w), pt(L, -w), pt(L, -w + 9), pt(0, -w + 9)], fill=light)                      # light, upper left
    d.polygon([pt(0, -5), pt(L, -5), pt(L, 5), pt(0, 5)], fill=stripe)                               # the pale stripe
    # swallowtail notches cut into both ends
    for (t0, t1) in ((0, 26), (L, L - 26)):
        d.polygon([pt(t0, -w - 2), pt(t1, 0), pt(t0, w + 2), pt(t0 - (t1 - t0) * 0.1, w + 2), pt(t0 - (t1 - t0) * 0.1, -w - 2)], fill=(0, 0, 0, 0))
    outline = [pt(0, -w), pt(L, -w), pt(L - 26, 0), pt(L, w), pt(0, w), pt(26, 0), pt(0, -w)]
    d.line(outline, fill=OUTLINE, width=10, joint='curve')
    # the star where it crosses the corner
    cx, cy = pt(L * 0.5, 0)
    star = []
    for i in range(10):
        a = -math.pi / 2 + i * math.pi / 5
        r = 30 if i % 2 == 0 else 13
        star.append((cx + math.cos(a) * r, cy + math.sin(a) * r))
    d.polygon(star, fill=(222, 226, 232, 255), outline=OUTLINE)
    d.line(star + [star[0]], fill=OUTLINE, width=7, joint='curve')
    d.line([star[8], star[9], star[0]], fill=(255, 255, 255, 255), width=4)                          # light on the upper-left points
    im.resize((128, 128), Image.LANCZOS).save(COOKING + 'CertificateRibbon.png')


def _housebottle_shape():
    # the bottle's outline on a 256x512 canvas: straight sides from y 200 to 452, the shoulder, the neck to y 64
    pts = [(56, 452), (56, 214)]
    for i in range(13):                                   # the shoulder, a quarter ellipse each side
        a = math.pi / 2 * i / 12
        pts.append((104 - 48 * math.cos(a), 214 - 94 * math.sin(a)))
    pts += [(104, 64), (152, 64)]
    for i in range(13):
        a = math.pi / 2 * (12 - i) / 12
        pts.append((152 + 48 * math.cos(a), 214 - 94 * math.sin(a)))
    pts += [(200, 214), (200, 452)]
    return pts


def housebottle():
    # THE HOUSE BOTTLE ON THE SHELF: a big clear bottle of sake in three layers, drawn one over another by
    # BarMap.DrawShelves - the glass behind (HouseBottleGlass), the sake (HouseBottleSake, a plain block stretched to
    # its level) and the front (HouseBottleFront: outline, paper seal over the stopper, the label, the shine).
    W, H = 256, 512
    shape = _housebottle_shape()
    glass = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    g = ImageDraw.Draw(glass)
    g.polygon(shape, fill=(214, 230, 236, 120))
    g.rounded_rectangle([56, 380, 200, 466], 16, fill=(214, 230, 236, 120))
    glass.resize((64, 128), Image.LANCZOS).save(COOKING + 'HouseBottleGlass.png')
    sake = Image.new('RGBA', (64, 64), (238, 208, 122, 235))
    sd = ImageDraw.Draw(sake)
    sd.rectangle([6, 0, 11, 63], fill=(252, 234, 170, 235))         # light through the sake, upper left
    sd.rectangle([52, 0, 63, 63], fill=(214, 178, 92, 235))          # the shaded side
    sake.save(COOKING + 'HouseBottleSake.png')
    im = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    # the shine down the left of the glass
    d.rectangle([72, 224, 84, 432], fill=(255, 255, 255, 150))
    d.ellipse([84, 150, 98, 186], fill=(255, 255, 255, 120))
    # the outline, the base rounded
    body = shape[:-1] + [(200, 452)]
    d.line(shape[1:-1], fill=OUTLINE, width=12, joint='curve')
    d.rounded_rectangle([50, 360, 206, 470], 22, outline=OUTLINE, width=12)
    d.rectangle([62, 356, 194, 440], fill=(0, 0, 0, 0))
    # the label: a long white paper with brush strokes and a red seal
    d.rectangle([96, 236, 160, 410], fill=(250, 244, 226, 255), outline=OUTLINE, width=7)
    ink = (34, 30, 32, 255)
    for (x0, y0, x1, y1, w) in ((112, 256, 146, 262, 9), (128, 252, 124, 300, 9), (110, 284, 146, 296, 8), (114, 318, 142, 316, 8),
                                (128, 308, 122, 352, 9), (112, 352, 144, 344, 8)):
        d.line([(x0, y0), (x1, y1)], fill=ink, width=w)
    d.rectangle([118, 368, 140, 392], fill=(200, 40, 36, 255), outline=(120, 20, 20, 255), width=3)
    # the paper seal over the stopper: washi folded down over the neck, frilled at the edge, tied with red cord
    d.polygon([(92, 30), (164, 30), (176, 104), (80, 104)], fill=(246, 240, 224, 255), outline=OUTLINE)
    d.line([(92, 30), (164, 30), (176, 104), (80, 104), (92, 30)], fill=OUTLINE, width=8, joint='curve')
    for x in range(86, 176, 12):
        d.polygon([(x, 102), (x + 12, 102), (x + 6, 114)], fill=(246, 240, 224, 255), outline=OUTLINE)
    d.line([(88, 80), (168, 80)], fill=(206, 44, 40, 255), width=10)
    d.line([(160, 80), (176, 128), (170, 150)], fill=(206, 44, 40, 255), width=7)
    d.line([(160, 80), (186, 118), (190, 140)], fill=(206, 44, 40, 255), width=7)
    d.ellipse([152, 72, 168, 88], fill=(170, 30, 28, 255))
    im.resize((64, 128), Image.LANCZOS).save(COOKING + 'HouseBottleFront.png')


def scrapstaker():
    # WHAT COMES FOR THE SCRAPS (PitScraps.cs): the thing under the crystal water seen from above, a long blunt dark
    # head coming up out of the deep (to the right), the body going down and away into the dark (to the left), mottled,
    # two pale eyes set wide at the front. Soft-edged: it is under the water. 512x256, drawn at about 4.5 x 2.3 cells.
    W, H = 1024, 512
    import numpy as np
    yy, xx = np.mgrid[0:H, 0:W].astype(float)
    # the outline: a long teardrop, blunt at the head (x ~ 900), narrowing to the left
    cx = xx / W
    half = np.where(cx > 0.78, 0.36 * np.sqrt(np.clip(1 - ((cx - 0.78) / 0.12) ** 2, 0, 1)), 0.36 * (0.35 + 0.65 * (cx / 0.78) ** 0.7))
    inside = np.abs(yy / H - 0.5) < half
    a = np.zeros((H, W))
    a[inside] = 1.0
    a *= np.clip(cx / 0.55, 0, 1) ** 1.6                       # the body goes down into the dark
    rng = np.random.RandomState(7)
    blot = rng.rand(H // 32, W // 32)
    blot = np.array(Image.fromarray((blot * 255).astype('uint8')).resize((W, H), Image.BICUBIC)) / 255.0
    col = np.zeros((H, W, 3))
    base = np.array([18, 40, 52]); light = np.array([40, 74, 84])
    t = np.clip((blot - 0.35) * 2.2, 0, 1)[:, :, None]
    col[:] = base * (1 - t) + light * t
    # paler along the back, the ridge down the middle
    ridge = np.exp(-((yy / H - 0.5) / 0.06) ** 2)[:, :, None] * np.clip((cx - 0.3) / 0.6, 0, 1)[:, :, None]
    col = col + ridge * np.array([22, 30, 28])
    # two broad fins spread from the sides, behind the head, fainter than the body
    fins = np.zeros((H, W))
    for side in (-1, 1):
        fy = 0.5 + side * 0.3
        fins += np.clip(1 - (((cx - 0.6) / 0.11) ** 2 + ((yy / H - fy) / 0.16) ** 2), 0, 1) ** 0.5
    a = np.maximum(a, np.clip(fins, 0, 1) * 0.55)
    rgba = np.dstack([col, a * 235]).clip(0, 255).astype('uint8')
    im = Image.fromarray(rgba, 'RGBA').filter(ImageFilter.GaussianBlur(10))
    d = ImageDraw.Draw(im)
    # the eyes, pale and round, wide on the head
    for ey in (176, 336):
        d.ellipse([786, ey - 15, 816, ey + 15], fill=(170, 200, 190, 170))
        d.ellipse([798, ey - 8, 812, ey + 8], fill=(14, 24, 28, 210))
    im = im.filter(ImageFilter.GaussianBlur(3))
    arr = np.array(im).astype(float)
    edge = np.minimum(np.minimum(xx, W - 1 - xx), np.minimum(yy, H - 1 - yy))
    arr[:, :, 3] *= np.clip(edge / 24.0, 0, 1)
    Image.fromarray(arr.astype('uint8'), 'RGBA').resize((512, 256), Image.LANCZOS).save('Textures/OpenSeas/Cesspit/PitScrapsTaker.png')


def waterlantern():
    # LANTERNS ON THE WATER (PitWaterLanterns.cs): a round paper lantern on a little wooden float, seen from above, lit
    # from inside: the float's rim, the paper glowing warm in rings where the ribs are, the dark wire hoop on top. 256 -> 64.
    W = 256
    im = Image.new('RGBA', (W, W), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse([46, 52, 230, 236], fill=(0, 0, 0, 60))                                    # its shadow on the water
    d.rounded_rectangle([34, 34, 222, 222], 40, fill=(132, 92, 54, 255), outline=OUTLINE, width=10)   # the float
    d.arc([46, 46, 210, 210], 200, 290, fill=(176, 130, 82, 255), width=8)
    d.ellipse([58, 58, 198, 198], fill=(255, 200, 120, 255), outline=OUTLINE, width=9)  # the paper, lit
    glow = Image.new('RGBA', (W, W), (0, 0, 0, 0))
    ImageDraw.Draw(glow).ellipse([86, 86, 170, 170], fill=(255, 250, 220, 255))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(16)))
    d = ImageDraw.Draw(im)
    for r in (52, 34):
        d.ellipse([128 - r, 128 - r, 128 + r, 128 + r], outline=(214, 140, 70, 200), width=5)   # the ribs
    d.ellipse([110, 110, 146, 146], outline=OUTLINE, width=7)                             # the wire hoop on top
    d.ellipse([58, 58, 198, 198], outline=OUTLINE, width=9)
    d.ellipse([150, 74, 176, 100], fill=(200, 50, 40, 230))                              # a red seal painted on it
    im.resize((64, 64), Image.LANCZOS).save('Textures/OpenSeas/Cesspit/PitWaterLantern.png')

if __name__ == '__main__':
    for n in sys.argv[1:] or ['mopbucketwet']:
        globals()[n]()
