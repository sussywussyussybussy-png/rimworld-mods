# The drowned school's furniture (round 1 of the perfect cesspit), into staged/files/Defs/CesspitSchool.xml:
#   python make_feature_defs.py ... via:  python defs_school.py
import runpy
ITEMS = [
    ("TeachersDesk", "teacher's desk", "A high oak desk at the front of a classroom in the drowned school, with a sloping lid. The register is open on it at a day in a week long gone, every name marked present in red ink. A cane lies across it, and an inkwell, and a little brass hand bell nobody has rung for a long time.", 0.5, None, None),
    ("CoatPegs", "coat pegs", "A board of iron pegs along a wall of the drowned school, low down, at a child's height. The coats are still on them, and a satchel, and a cap. Every one of them has a name sewn into the collar in a mother's careful stitches.", 0.3, None, None),
    ("SchoolPiano", "school piano", "An upright piano at the side of the stage in the drowned school's hall, its lid up, a hymn book open on the rest at the morning hymn. Some of the keys go down by themselves now and then, very softly, as if somebody small were practising.", 0.6, None, None),
    ("HonoursBoard", "honours board", "A varnished board on the wall of the drowned school, the names of its best pupils lettered on it in gilt, year after year. The last few lines are blank. The gilt for them was bought, and is in the head's drawer still.", 0.3, None, None),
    ("SchoolGlobe", "school globe", "A globe on a turned wooden stand in the drowned school. The seas on it are a faded blue, and somebody has drawn, very small, in pencil, a cross in the middle of one of them, and written beside it: HERE.", 0.4, None, None),
    ("DinnerTable", "dinner table", "A long trestle table in the drowned school, set for dinner: tin plates, tin beakers, a spoon for each, one place after another. The dinner bell rang and nobody came, and the places are still laid.", 0.5, None, None),
    ("DrinkingFountain", "drinking fountain", "A stone drinking fountain by the wall of the drowned school's playground, a brass push-tap at the top and a tin cup on a chain. Press the tap and it still runs, cold and clean, out of the deep.", 0.5, None, None),
    ("NatureTable", "nature table", "A little table under a window of a classroom in the drowned school: birds' eggs in a nest of moss, shells, a jam jar of something that was tadpoles, a pressed leaf with a label in round careful writing. Things the children brought in, one autumn.", 0.4, None, None),
]
LAYERS_TO_ZERO = []
runpy.run_path('make_feature_defs.py', init_globals={'ITEMS': ITEMS, 'LAYERS_TO_ZERO': LAYERS_TO_ZERO})
