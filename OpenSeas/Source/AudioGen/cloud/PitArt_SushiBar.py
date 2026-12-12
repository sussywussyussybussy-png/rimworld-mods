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


if __name__ == '__main__':
    for n in sys.argv[1:] or ['mopbucketwet']:
        globals()[n]()
