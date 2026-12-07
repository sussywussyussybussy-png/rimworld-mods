# ART POLISH, THE SMALL THINGS. The lighting pass of DishPolishRest.py (its shade() is used as it is), for the
# ingredients, bottles and small goods of the kitchen and the bar: soy, aged soy, two-year soy, sake, the tea
# pot, pickles, fish stock, trimmings, the fish frame, the staff meal, pickled fish, miso, bar snacks, the pressed
# cake, perfume and ambergris. As there, the pictures as they were before the pass are kept in unlit/ beside this
# file: the first run copies each one there, and every run lights from that copy, so running it twice does not
# light anything twice. To change one of these paintings, paint it, copy the new picture into unlit/, and run this.
# Run from the mod's root:  python3 Source/AudioGen/cloud/DishPolishSmall.py
import os
import shutil
import sys
from PIL import Image

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from DishPolishRest import shade, HERE, OUT

SMALL = ['SoySauce', 'AgedSoy', 'VintageSoy', 'Sake', 'TeaPot', 'Pickles', 'FishStock', 'FishScraps', 'FishFrame',
         'StaffMeal', 'PickledFish', 'Miso', 'BarSnacks', 'PressedCake', 'Perfume', 'Ambergris']

if __name__ == '__main__':
    for name in SMALL:
        src = HERE + name + '.png'
        if not os.path.exists(src):
            if not os.path.exists(OUT + name + '.png'):
                print('no picture of ' + name + ', skipped')
                continue
            shutil.copyfile(OUT + name + '.png', src)
        shade(Image.open(src), shadow=True, strength=0.9).save(OUT + name + '.png')
        print('lit ' + name)
