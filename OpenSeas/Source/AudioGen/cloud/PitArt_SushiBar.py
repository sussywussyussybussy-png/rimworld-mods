# Art for the sushi bar's own rounds in the cesspit loop (area SushiBar). Run from OpenSeas/:
#   python3 Source/AudioGen/cloud/PitArt_SushiBar.py mopbucketwet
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


if __name__ == '__main__':
    for n in sys.argv[1:] or ['mopbucketwet']:
        globals()[n]()
