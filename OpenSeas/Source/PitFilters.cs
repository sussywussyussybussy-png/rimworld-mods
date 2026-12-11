using System;
using System.Collections.Generic;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

// THE CESSPIT'S WATER, SEEN (the user, 9 Dec: "i can't even tell im underwater"). Every place in the cesspit's layers
// has its own filter over the map: a wash of the water's colour, a dark edge closing in from the sides of the screen,
// and two moving things in the water that belong to that place (caustic light, rising bubbles, falling snow, embers,
// glints, god rays, murk, rings, a passing current, drifting flakes or sediment), each in its own colour, scale and
// drift. The surface has none: it is above the water.
//
// The textures are made at startup, in code, and tile seamlessly; the filters are drawn in the map's world space at the
// weather's altitude (above things, under the interface), the motifs anchored to the ground so they do not swim with
// the camera. The water moves while the game is paused, slowly.
//
// Not tested in the game. C# 5.

namespace OpenSeas
{
    public enum PitMotif { None, Caustic, Bubbles, Motes, Sparkle, Rays, Murk, Ripples, Streaks, Flakes, Specks }

    public class PitFilter
    {
        public string key;
        public Color tint, vig, aCol, bCol;
        public PitMotif a, b;
        public float aScale, bScale;
        public Vector2 aDrift, bDrift;
        public Material tintMat, vigMat, aMat, bMat;
        public Material[] patchMats;     // the place's own pattern, in patches (PitFilterPatches.cs)
        public int patchDepth = -1;
        public bool patched;
    }

    public class MapComponent_PitFilter : MapComponent
    {
        public MapComponent_PitFilter(Map map) : base(map) { }

        public override void MapComponentUpdate()
        {
            if (map != Find.CurrentMap || WorldRendererUtility.WorldRendered) return;
            try { PitFilters.Draw(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit's water filter: " + e, 81229101); }
        }
    }

    public static partial class PitFilters
    {
        const PitMotif No = PitMotif.None, Ca = PitMotif.Caustic, Bu = PitMotif.Bubbles, Mo = PitMotif.Motes, Sp = PitMotif.Sparkle,
            Ra = PitMotif.Rays, Mu = PitMotif.Murk, Ri = PitMotif.Ripples, St = PitMotif.Streaks, Fl = PitMotif.Flakes, Sk = PitMotif.Specks;

        const float DriftScale = 40f;       // the table's drift numbers, in cells a second
        static Dictionary<string, PitFilter> table;
        static Texture2D[] motifTex;
        static Texture2D vignetteTex;
        static float clock;
        static int lastFrame = -1;

        // key, water tint + strength, edge colour + strength,
        // first motif, colour, strength, size in cells, drift x/y; second motif, the same.
        static void Build()
        {
            table = new Dictionary<string, PitFilter>();
            // ---- layer 1, by season
            F("Garden", "2f7d5a", .16f, "0a2a1e", .45f, Ca, "e8ffd8", .20f, 10f, .010f, -.006f, Mo, "f6ffd0", .30f, 7f, 0f, .012f);
            F("Reef", "1aa0b8", .14f, "06344a", .40f, Ca, "fff6c8", .28f, 8f, .015f, .010f, Sp, "ffe08a", .30f, 9f, 0f, 0f);
            F("Kelp", "4a6b2a", .20f, "141c08", .60f, Ra, "d8e8a0", .18f, 14f, .004f, 0f, Mo, "c8b070", .25f, 6f, .002f, -.006f);
            F("Ice", "9fd6ff", .20f, "1a3550", .55f, Fl, "ffffff", .35f, 8f, .003f, -.012f, Ca, "e0f6ff", .14f, 12f, .006f, .004f);
            // ---- layer 2
            F("Glass", "7ab8c8", .16f, "1c3440", .55f, Ra, "e8fbff", .22f, 11f, .006f, 0f, Sp, "ffffff", .35f, 7f, 0f, 0f);
            F("City", "3d6e7a", .20f, "0e1e24", .60f, Mu, "5a7a80", .25f, 16f, .008f, .002f, Sk, "c0d0c8", .30f, 5f, .004f, -.004f);
            F("WhaleFall", "4a5f78", .22f, "10141e", .65f, Sk, "e8e0d0", .35f, 5f, 0f, -.010f, Mu, "30405a", .20f, 18f, .004f, 0f);
            F("Brinicle", "6fa8d8", .22f, "0c2238", .60f, Ra, "dff2ff", .20f, 9f, 0f, -.004f, Bu, "f0faff", .22f, 7f, 0f, .020f);
            // ---- layer 3
            F("Twilight", "2b3f86", .26f, "080c24", .65f, Mo, "7aa0ff", .25f, 7f, .004f, .004f, Mu, "1a2450", .22f, 20f, .003f, 0f);
            F("Bloom", "5a3c8a", .20f, "1a0c30", .60f, Fl, "e8a8ff", .28f, 10f, 0f, .008f, Mo, "ffc8f0", .30f, 6f, 0f, .004f);
            F("Amber", "b07a20", .22f, "2a1404", .60f, Mu, "e0a040", .22f, 14f, .004f, .002f, Sk, "ffd890", .35f, 6f, 0f, -.004f);
            F("Aurora", "2a6a6a", .22f, "061a20", .60f, Ra, "7fffb8", .24f, 12f, .012f, 0f, Ra, "c890ff", .16f, 17f, -.008f, 0f);
            // ---- layer 4
            F("Vents", "7a3520", .22f, "200804", .60f, Bu, "ffd0a0", .28f, 7f, 0f, .030f, Ri, "ff9060", .18f, 10f, .008f, .004f);
            F("Lava", "a03010", .24f, "2a0600", .65f, Mo, "ff8030", .40f, 6f, .004f, .020f, Ca, "ff5020", .18f, 9f, .006f, .006f);
            F("Tar", "2a2418", .32f, "000000", .70f, Mu, "0a0806", .35f, 14f, .002f, -.002f, Bu, "80705a", .20f, 9f, 0f, .006f);
            F("Sulphur", "9a9a20", .22f, "2a2a04", .60f, Bu, "f8f080", .26f, 6f, .003f, .025f, Mu, "d8d040", .18f, 15f, .006f, .004f);
            // ---- layer 5
            F("Dark", "05080f", .45f, "000000", .80f, Sk, "506080", .22f, 5f, 0f, -.004f, No, "000000", 0f, 1f, 0f, 0f);
            F("Curtain", "12204a", .35f, "02040e", .75f, Ra, "40ffd0", .26f, 8f, 0f, -.006f, Mo, "80ffe0", .30f, 6f, 0f, .006f);
            F("BrineLake", "284858", .30f, "040c12", .70f, Ri, "c0e0f0", .20f, 12f, .004f, 0f, St, "90b0c0", .18f, 10f, .015f, 0f);
            F("Sponges", "6a5a30", .26f, "140e04", .70f, Sk, "f0d890", .30f, 5f, .002f, .006f, Mu, "4a3a20", .20f, 16f, .003f, .002f);
            // ---- layer 6
            F("Bone", "c8c0a8", .14f, "1a1610", .65f, Ri, "f0ead8", .16f, 14f, 0f, 0f, Sk, "ffffff", .25f, 5f, 0f, -.006f);
            F("Graveyard", "3a4a40", .30f, "080c0a", .72f, Mu, "5a6a5a", .28f, 15f, .006f, 0f, Sk, "a09070", .30f, 5f, .002f, -.008f);
            F("Kraken", "3a1a40", .30f, "0c0210", .72f, Ca, "b060c0", .16f, 12f, .004f, .006f, Bu, "d0a0e0", .20f, 8f, 0f, .012f);
            F("Pearl", "6a7a88", .20f, "141820", .62f, Sp, "fff4f8", .38f, 8f, 0f, 0f, Ca, "f0f0ff", .14f, 11f, .004f, .004f);
            // ---- layer 7
            F("Mirror", "b8d0e0", .14f, "101820", .60f, Sp, "ffffff", .30f, 10f, 0f, 0f, Ri, "e8f4ff", .16f, 16f, 0f, 0f);
            F("Prism", "6a4aa0", .18f, "100820", .62f, Ra, "ff90c0", .18f, 10f, .008f, 0f, Ra, "90e0ff", .18f, 13f, -.006f, 0f);
            F("Fossil", "7a6448", .24f, "160e06", .66f, Sk, "d8c0a0", .32f, 5f, 0f, -.006f, Mu, "806848", .18f, 18f, .004f, 0f);
            F("Starfall", "101838", .36f, "000208", .75f, Sp, "fff0b0", .45f, 9f, 0f, -.004f, Mo, "c0d8ff", .25f, 7f, .002f, -.010f);
            // ---- layer 8, the unbottom
            F("Unbottom", "000208", .50f, "000000", .82f, Mu, "101420", .30f, 18f, 0f, .004f, Sk, "303850", .18f, 5f, 0f, .006f);
            F("Leviathan", "0a1a30", .44f, "000208", .80f, St, "4070a0", .22f, 14f, .030f, 0f, Bu, "6090c0", .16f, 9f, .004f, .010f);
            F("Hollow", "404858", .34f, "06080c", .78f, Ri, "d0d8e8", .16f, 18f, 0f, 0f, Sk, "e0e8ff", .22f, 6f, 0f, -.002f);
            F("Maw", "080000", .52f, "000000", .88f, St, "400a0a", .22f, 12f, 0f, -.020f, Mo, "801010", .18f, 6f, 0f, -.030f);
            // ---- below the unbottom: the drowned places
            F("DrownedSky", "4a70b0", .22f, "0a1430", .66f, Fl, "f0f6ff", .26f, 14f, .010f, 0f, Sp, "ffffff", .25f, 9f, 0f, 0f);
            F("Heart", "6a0a1a", .32f, "1a0004", .78f, Ri, "ff4060", .22f, 12f, 0f, 0f, Mo, "ff8090", .22f, 6f, 0f, .006f);
            F("Hall", "4a3a2a", .30f, "0e0804", .74f, Ra, "f0d8a0", .16f, 12f, .004f, 0f, Sk, "d0c0a0", .28f, 5f, 0f, -.004f);
            F("Library", "3a2a18", .32f, "0a0602", .76f, Fl, "e8dcc0", .22f, 9f, .002f, -.006f, Sk, "c0a880", .25f, 5f, 0f, .004f);
            F("GlassGarden", "4ab098", .18f, "0a2018", .64f, Sp, "e0fff0", .34f, 8f, 0f, 0f, Ca, "c0ffe8", .18f, 10f, .006f, .003f);
            F("BellField", "7a6020", .24f, "180e02", .70f, Ri, "ffe0a0", .22f, 11f, 0f, 0f, Sp, "ffd880", .26f, 9f, 0f, 0f);
            F("Orchard", "5a7a3a", .22f, "101a06", .70f, Fl, "f8f0c8", .26f, 9f, 0f, .004f, Mo, "e0ffb0", .22f, 6f, .003f, .006f);
            F("Underside", "2a5a8a", .26f, "06142a", .70f, Bu, "d0e8ff", .26f, 7f, 0f, -.025f, Ca, "b0d8ff", .16f, 11f, .004f, -.006f);
            F("Kitchen", "6a4a2a", .26f, "140a02", .72f, Bu, "ffe0b0", .22f, 6f, 0f, .020f, Mu, "a08060", .18f, 14f, .004f, .006f);
            F("Salt", "d8d8e0", .14f, "202028", .64f, Sk, "ffffff", .36f, 5f, .001f, -.008f, Sp, "f8faff", .26f, 9f, 0f, 0f);
            F("Wishes", "3a4a7a", .26f, "080a1c", .70f, Sp, "ffe890", .36f, 8f, 0f, 0f, Ri, "c0d0ff", .16f, 13f, 0f, 0f);
            F("Aquarium", "3aa0a0", .18f, "06282a", .64f, Bu, "e0ffff", .30f, 6f, 0f, .020f, Ra, "d0fff8", .14f, 12f, .004f, 0f);
            F("Lost", "5a5048", .30f, "0c0a08", .74f, Sk, "d8ccbc", .30f, 5f, .004f, .004f, Mu, "6a6058", .20f, 16f, .003f, 0f);
            F("Bath", "4a9a9a", .20f, "0a2424", .66f, Mu, "e0f8f0", .18f, 15f, 0f, .006f, Bu, "f0ffff", .22f, 7f, 0f, .015f);
            F("Stage", "5a1020", .30f, "0a0004", .78f, Ra, "ffe8b0", .22f, 14f, 0f, 0f, Sk, "ffd0d0", .20f, 5f, 0f, -.004f);
            F("Clock", "5a4a2a", .28f, "100a02", .72f, Ri, "e0c080", .18f, 12f, 0f, 0f, Sk, "d8c090", .26f, 5f, .004f, 0f);
            F("Stars", "0a1030", .40f, "000210", .78f, Sp, "e8f0ff", .42f, 10f, 0f, 0f, Mu, "202860", .18f, 18f, .002f, 0f);
            F("Nursery", "8a7aa0", .18f, "181428", .62f, Fl, "ffe8f4", .26f, 9f, 0f, .004f, Mo, "fff8d0", .24f, 6f, .002f, .004f);
            F("Post", "6a5a40", .26f, "120c04", .72f, Fl, "f4ecd8", .24f, 10f, .006f, -.006f, Sk, "c8b088", .22f, 5f, 0f, 0f);
            F("Fair", "6a2a5a", .24f, "140814", .70f, Mo, "ffd060", .30f, 7f, 0f, .006f, Sp, "ff90d0", .28f, 9f, 0f, 0f);
            F("Menagerie", "4a5a2a", .28f, "0e1206", .72f, Mu, "6a7040", .22f, 15f, .004f, .002f, Bu, "d0e0a0", .20f, 8f, 0f, .012f);
            F("Station", "3a3a3a", .34f, "060606", .76f, Mu, "909090", .24f, 16f, .012f, 0f, Sk, "b0a890", .22f, 5f, .006f, 0f);
            F("Lighthouse", "1a3048", .34f, "02060e", .76f, Ra, "fff4c0", .26f, 16f, .020f, 0f, Mo, "ffe8a0", .20f, 7f, 0f, .004f);
            F("Lido", "2a9ac0", .16f, "042030", .60f, Ca, "ffffff", .26f, 7f, .012f, .008f, Ri, "e0f8ff", .16f, 12f, 0f, 0f);
            F("Store", "5a4a5a", .26f, "100a10", .72f, Sk, "f0d8e8", .26f, 5f, 0f, -.004f, Sp, "fff0c0", .24f, 9f, 0f, 0f);
            F("Planetarium", "1a1440", .38f, "04020e", .78f, Sp, "d8c8ff", .38f, 8f, 0f, 0f, Ri, "6050c0", .16f, 20f, 0f, 0f);
            F("Ballroom", "5a2a10", .26f, "120600", .72f, Sp, "ffe0a0", .34f, 7f, 0f, 0f, Mo, "ffc890", .20f, 6f, .004f, .002f);
            F("Launderette", "6aa0c8", .18f, "102030", .62f, Bu, "ffffff", .34f, 5f, .004f, .020f, Ri, "e0f0ff", .14f, 10f, 0f, 0f);
            F("School", "4a5a40", .28f, "0c0e08", .72f, Sk, "f0f0e0", .30f, 4f, 0f, -.004f, Mu, "5a6a50", .16f, 16f, .003f, 0f);
            F("Greenhouse", "3a8a40", .22f, "08200a", .68f, Ra, "e8ffd0", .18f, 11f, .004f, 0f, Mo, "d0ff90", .24f, 6f, 0f, .006f);
            F("Cinema", "18101a", .42f, "000000", .80f, Ra, "e8e8f0", .20f, 18f, 0f, 0f, Sk, "ffffff", .22f, 4f, .008f, .004f);
            F("Toyshop", "7a3a3a", .22f, "180808", .70f, Mo, "ffb0b0", .26f, 7f, 0f, .004f, Sp, "b0d8ff", .26f, 9f, 0f, 0f);
            F("Bakery", "8a6a3a", .22f, "1a1004", .68f, Sk, "fff4e0", .34f, 5f, 0f, -.004f, Mu, "e0c8a0", .16f, 15f, 0f, .004f);
            F("Studio", "4a4038", .30f, "000000", .78f, Sp, "ffffff", .30f, 14f, 0f, 0f, Mu, "806a50", .20f, 16f, .003f, 0f);
            F("Hotel", "6a1a2a", .26f, "120408", .72f, Ra, "ffe8b0", .16f, 12f, .004f, 0f, Mo, "ffd8a0", .22f, 7f, .002f, .002f);
            F("Rink", "6a3a8a", .22f, "10081c", .70f, Sp, "ff80e0", .30f, 8f, 0f, 0f, St, "a0e0ff", .18f, 10f, .020f, 0f);
            F("Parlour", "c88aa0", .16f, "281420", .62f, Fl, "fff0f8", .26f, 8f, 0f, -.006f, Mo, "c0ffe0", .20f, 6f, .002f, .004f);
            F("Barber", "4a6a7a", .24f, "0a1418", .70f, St, "ff6070", .14f, 9f, 0f, .012f, Bu, "ffffff", .24f, 5f, 0f, .015f);
            F("Chemist", "2a7a5a", .24f, "041812", .70f, Bu, "a0ffc0", .26f, 6f, 0f, .018f, Mu, "60c0a0", .18f, 14f, .004f, .004f);
            F("Tailor", "5a4a60", .28f, "0e0a12", .72f, St, "e0d0f0", .18f, 9f, .008f, .004f, Sk, "f0e0d0", .24f, 4f, 0f, -.004f);
            F("Bandstand", "7a6a2a", .24f, "141004", .70f, Ri, "ffe080", .20f, 10f, 0f, 0f, Sp, "fff0a0", .26f, 9f, 0f, 0f);
            F("Exchange", "3a3a4a", .30f, "08080c", .74f, St, "ffd070", .20f, 11f, .030f, 0f, Sp, "fff0c0", .22f, 8f, 0f, 0f);
            F("Printworks", "2a2a2a", .36f, "000000", .78f, Sk, "101010", .40f, 4f, 0f, -.006f, Fl, "e8e0d0", .18f, 10f, .004f, -.004f);
            F("Waxworks", "8a6a50", .22f, "1a1008", .72f, Mu, "d0b090", .18f, 16f, .002f, .002f, Mo, "ffd8b0", .22f, 6f, 0f, .004f);
            F("FireStation", "7a1a0a", .28f, "1a0400", .74f, Mo, "ff6020", .32f, 6f, .004f, .018f, Ri, "ff3010", .16f, 14f, 0f, 0f);
            F("Pawnshop", "4a4020", .30f, "0a0802", .74f, Sp, "ffe070", .30f, 9f, 0f, 0f, Sk, "b0a070", .22f, 5f, 0f, 0f);
            F("Lanes", "3a2a4a", .30f, "08040c", .74f, St, "ff90ff", .16f, 12f, .025f, 0f, Ri, "80c0ff", .16f, 10f, 0f, 0f);
            F("Hospital", "b0d0c8", .16f, "18241e", .64f, Mu, "e8f4f0", .18f, 15f, .002f, .002f, Bu, "ffffff", .18f, 7f, 0f, .012f);
            F("Weather", "4a6070", .26f, "0a1218", .70f, St, "d0e0f0", .22f, 8f, .012f, -.020f, Fl, "e0e8f0", .18f, 14f, .015f, 0f);
            F("TownHall", "5a5a3a", .26f, "0e0e06", .72f, Ra, "f0e8c0", .16f, 13f, .003f, 0f, Fl, "f8f0e0", .18f, 11f, .002f, -.004f);
            F("Garage", "2a2a20", .34f, "040402", .76f, Ri, "c080ff", .16f, 12f, 0f, 0f, Sk, "908060", .24f, 5f, 0f, 0f);
            F("Boatyard", "4a3a28", .28f, "0c0804", .72f, Sk, "e0c890", .30f, 5f, .004f, -.004f, Ca, "c0d8c0", .14f, 12f, .004f, .004f);
            F("Mill", "3a5a48", .26f, "08120c", .70f, St, "d0f0e0", .24f, 9f, .035f, 0f, Bu, "e0fff0", .22f, 7f, .010f, .010f);
            F("Pottery", "8a5a3a", .26f, "1a0c04", .70f, Mu, "b07a50", .22f, 14f, .002f, .004f, Ri, "e0b090", .16f, 10f, 0f, 0f);
            F("Smithy", "5a2010", .30f, "100200", .76f, Mo, "ffa040", .36f, 6f, .006f, .020f, Mu, "403020", .20f, 16f, .002f, .004f);
            F("Brewery", "7a5a10", .26f, "180e00", .72f, Bu, "ffe080", .30f, 5f, 0f, .022f, Mu, "c09040", .16f, 14f, .002f, .004f);
            F("Dairy", "d8d8d0", .18f, "28281e", .62f, Mu, "ffffff", .20f, 14f, .002f, .002f, Bu, "fffff0", .18f, 8f, 0f, .008f);
            F("Ropewalk", "6a5a3a", .28f, "0e0a04", .72f, St, "e0c890", .20f, 10f, .010f, 0f, Sk, "d0b880", .24f, 4f, 0f, -.004f);
            F("Apiary", "9a7a10", .24f, "1a1200", .70f, Mo, "ffd030", .34f, 5f, .012f, .006f, Fl, "ffe8a0", .16f, 12f, 0f, .002f);
            F("Canal", "3a5040", .30f, "080e0a", .72f, Ri, "c0d8c8", .18f, 12f, 0f, 0f, St, "a0c0b0", .16f, 10f, .020f, 0f);
            F("Loft", "6a6a7a", .24f, "101018", .70f, Fl, "f0f0f8", .26f, 7f, .004f, -.008f, Sk, "d0d0e0", .22f, 4f, 0f, 0f);
            F("Eye", "2a0a3a", .36f, "000000", .84f, Ri, "d0a0ff", .22f, 20f, 0f, 0f, Sp, "ffffff", .30f, 12f, 0f, 0f);
        }

        static void F(string key, string tint, float tintA, string vig, float vigA, PitMotif a, string aCol, float aA, float aS, float adx, float ady,
            PitMotif b, string bCol, float bA, float bS, float bdx, float bdy)
        {
            PitFilter f = new PitFilter();
            f.key = key;
            f.tint = Hex(tint, tintA); f.vig = Hex(vig, vigA);
            f.a = a; f.aCol = Hex(aCol, aA); f.aScale = aS; f.aDrift = new Vector2(adx, ady) * DriftScale;
            f.b = b; f.bCol = Hex(bCol, bA); f.bScale = bS; f.bDrift = new Vector2(bdx, bdy) * DriftScale;
            table[key] = f;
        }

        static Color Hex(string hex, float alpha)
        {
            Color c;
            if (!ColorUtility.TryParseHtmlString("#" + hex, out c)) c = Color.white;
            c.a = alpha;
            return c;
        }

        // A place the table does not know (a later round's): one made up from its name, so it is still its own.
        static PitFilter Made(string key)
        {
            int h = 17;
            for (int i = 0; i < key.Length; i++) h = h * 31 + key[i];
            System.Random r = new System.Random(h);
            Color t = Color.HSVToRGB((float)r.NextDouble(), 0.35f + (float)r.NextDouble() * 0.3f, 0.3f + (float)r.NextDouble() * 0.3f);
            PitFilter f = new PitFilter();
            f.key = key;
            f.tint = new Color(t.r, t.g, t.b, 0.28f);
            f.vig = new Color(t.r * 0.15f, t.g * 0.15f, t.b * 0.15f, 0.72f);
            f.a = (PitMotif)(1 + r.Next(10)); f.aCol = new Color(0.9f, 0.95f, 1f, 0.26f); f.aScale = 6f + r.Next(8);
            f.aDrift = new Vector2((float)r.NextDouble() * 0.01f, 0.006f) * DriftScale;
            f.b = (PitMotif)(1 + r.Next(10)); f.bCol = new Color(t.r + 0.4f, t.g + 0.4f, t.b + 0.4f, 0.18f); f.bScale = 10f + r.Next(8);
            f.bDrift = new Vector2(0.004f, 0f) * DriftScale;
            table[key] = f;
            return f;
        }

        public static PitFilter For(string key)
        {
            if (table == null) Build();
            PitFilter f;
            if (key != null && table.TryGetValue(key, out f)) return f;
            return Made(key ?? "Unbottom");
        }

        // ---- drawing
        public static void Draw(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return;
            PitBiome biome = PitBiomes.Of(depth);
            PitFilter f = For(biome != null ? biome.key : "Unbottom");
            if (f.tintMat == null) MakeMaterials(f);

            if (Time.frameCount != lastFrame)
            {
                lastFrame = Time.frameCount;
                TickManager tm = Find.TickManager;
                float rate = tm == null || tm.Paused ? 0.25f : Mathf.Min(tm.TickRateMultiplier, 3f);
                clock += Mathf.Min(Time.deltaTime, 0.1f) * rate;
                if (clock > 100000f) clock = 0f;
            }

            Camera cam = Find.Camera;
            if (cam == null) return;
            float h = cam.orthographicSize * 2.1f, w = cam.orthographicSize * 2.1f * cam.aspect;
            Vector3 cc = cam.transform.position;
            float y = AltitudeLayer.Weather.AltitudeFor();

            // only over the map itself (the user, 9 Dec: the filters ran out past the map's edge): the camera's view cut
            // to the map's bounds
            float camL = cc.x - w / 2f, camB = cc.z - h / 2f;
            float L = Mathf.Max(camL, 0f), R = Mathf.Min(camL + w, map.Size.x), B = Mathf.Max(camB, 0f), T = Mathf.Min(camB + h, map.Size.z);
            if (R <= L || T <= B) return;
            Vector3 c = new Vector3((L + R) / 2f, 0f, (B + T) / 2f);
            float qw = R - L, qh = T - B;

            Quad(f.tintMat, c, qw, qh, y);
            if (f.b != PitMotif.None) Motif(f.bMat, f.b, f.bScale, f.bDrift, Lit(f.b, f.bCol, depth), c, qw, qh, y + 0.01f, 1.9f);
            if (f.patched) DrawPatches(map, f, depth, L, R, B, T, y + 0.02f);
            else if (f.a != PitMotif.None) Motif(f.aMat, f.a, f.aScale, f.aDrift, Lit(f.a, f.aCol, depth), c, qw, qh, y + 0.02f, 0f);
            // the dark edge stays the screen's: the part of it that falls on the map
            f.vigMat.mainTextureScale = new Vector2(qw / w, qh / h);
            f.vigMat.mainTextureOffset = new Vector2((L - camL) / w, (B - camB) / h);
            Quad(f.vigMat, c, qw, qh, y + 0.03f);
        }

        // Light in the water (caustics, rays, glints) fades the deeper the layer.
        static Color Lit(PitMotif kind, Color col, int depth)
        {
            if (kind == PitMotif.Caustic || kind == PitMotif.Rays || kind == PitMotif.Sparkle) col.a *= Mathf.Clamp(1.1f - depth * 0.08f, 0.3f, 1f);
            return col;
        }

        static void Quad(Material m, Vector3 c, float w, float h, float y)
        {
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(c.x, y, c.z), Quaternion.identity, new Vector3(w, 1f, h)), m, 0);
        }

        static void Motif(Material m, PitMotif kind, float scale, Vector2 drift, Color col, Vector3 c, float w, float h, float y, float phase)
        {
            float ox = c.x - w / 2f - drift.x * clock, oz = c.z - h / 2f - drift.y * clock;
            float alpha = col.a;
            if (kind == PitMotif.Caustic || kind == PitMotif.Rays)
            {
                ox += 0.5f * Mathf.Sin(clock * 0.45f + phase);
                oz += 0.4f * Mathf.Cos(clock * 0.37f + phase);
                if (kind == PitMotif.Rays) alpha *= 0.75f + 0.25f * Mathf.Sin(clock * 0.5f + phase);
            }
            else if (kind == PitMotif.Sparkle) alpha *= 0.55f + 0.45f * Mathf.Sin(clock * 1.3f + phase);
            else if (kind == PitMotif.Ripples) alpha *= 0.7f + 0.3f * Mathf.Sin(clock * 0.8f + phase);
            else if (kind == PitMotif.Murk) alpha *= 0.85f + 0.15f * Mathf.Sin(clock * 0.2f + phase);
            m.color = new Color(col.r, col.g, col.b, alpha);
            m.mainTextureScale = new Vector2(w / scale, h / scale);
            m.mainTextureOffset = new Vector2(ox / scale, oz / scale);
            Quad(m, c, w, h, y);
        }

        static void MakeMaterials(PitFilter f)
        {
            if (motifTex == null) MakeTextures();
            f.tintMat = new Material(ShaderDatabase.Transparent);
            f.tintMat.mainTexture = BaseContent.WhiteTex;
            f.tintMat.color = f.tint;
            f.vigMat = new Material(ShaderDatabase.Transparent);
            f.vigMat.mainTexture = vignetteTex;
            f.vigMat.color = f.vig;
            f.aMat = MotifMat(f.a, f.aCol);
            f.bMat = MotifMat(f.b, f.bCol);
            Texture2D vb = Variant(f.key, f.b);
            if (vb != null) f.bMat.mainTexture = vb;
            // the place's own pattern takes the first motif's place (PitFilterGlyphs.cs)
            Texture2D o = Own(f.key);
            if (o != null)
            {
                if (f.a == PitMotif.None) { f.a = PitMotif.Motes; f.aCol = new Color(0.9f, 0.95f, 1f, 0.3f); }
                f.aCol.a = Mathf.Max(f.aCol.a, 0.3f);
                f.aMat = MotifMat(f.a, f.aCol);
                f.aMat.mainTexture = o;
                f.aScale = Mathf.Max(f.aScale, 16f);
                f.patched = Patches(f.key, null) != null;          // laid in patches, not over every inch (PitFilterPatches.cs)
            }
        }

        // Light things glow on the water; dark things (tar, ink, soot) are laid over it.
        static Material MotifMat(PitMotif kind, Color col)
        {
            bool dark = col.r * 0.3f + col.g * 0.59f + col.b * 0.11f < 0.35f;
            Material m = new Material(dark ? ShaderDatabase.Transparent : ShaderDatabase.MoteGlow);
            m.mainTexture = motifTex[(int)kind];
            m.color = col;
            return m;
        }

        // ---- the textures, made once: white, the shape in the alpha, tiling seamlessly
        const int N = 256;
        const float Tau = Mathf.PI * 2f;

        static void MakeTextures()
        {
            motifTex = new Texture2D[11];
            motifTex[(int)PitMotif.None] = BaseContent.ClearTex;
            motifTex[(int)PitMotif.Caustic] = Field(Caustic);
            motifTex[(int)PitMotif.Rays] = Field(Rays);
            motifTex[(int)PitMotif.Murk] = Field(Murk);
            motifTex[(int)PitMotif.Bubbles] = Stamped(101, 14, 3f, 10f, Bubble);
            motifTex[(int)PitMotif.Motes] = Stamped(202, 40, 1.5f, 4f, Mote);
            motifTex[(int)PitMotif.Specks] = Stamped(303, 130, 0.8f, 1.7f, Speck);
            motifTex[(int)PitMotif.Sparkle] = Stamped(404, 16, 6f, 13f, Star);
            motifTex[(int)PitMotif.Ripples] = Stamped(505, 6, 18f, 40f, Rings);
            motifTex[(int)PitMotif.Streaks] = Stamped(606, 28, 12f, 32f, Streak);
            motifTex[(int)PitMotif.Flakes] = Stamped(707, 18, 5f, 12f, Flake);
            vignetteTex = Vignette();
        }

        delegate float FieldFn(float u, float v);
        delegate float ShapeFn(float dx, float dy, float r);
        static float murkSeedA, murkSeedB, murkSeedC;

        static Texture2D NewTex()
        {
            Texture2D t = new Texture2D(N, N, TextureFormat.RGBA32, false);
            t.wrapMode = TextureWrapMode.Repeat;
            t.filterMode = FilterMode.Bilinear;
            return t;
        }

        static Texture2D Field(FieldFn fn)
        {
            Texture2D t = NewTex();
            Color32[] px = new Color32[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                    px[y * N + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(fn((float)x / N, (float)y / N)) * 255f));
            lastPx = px;
            t.SetPixels32(px);
            t.Apply(false, true);
            return t;
        }

        // Sines with whole-number frequencies, so every field wraps at the texture's edge.
        static float Caustic(float u, float v)
        {
            float s = Mathf.Sin(Tau * (3f * u + v) + 1.7f * Mathf.Sin(Tau * (u - 2f * v)))
                + Mathf.Sin(Tau * (-2f * u + 3f * v) + 1.3f * Mathf.Sin(Tau * (2f * u + v) + 2f))
                + Mathf.Sin(Tau * (u + 4f * v) + 1.1f * Mathf.Sin(Tau * (-3f * u + v) + 4f));
            float r = 1f - Mathf.Clamp01(Mathf.Abs(s) / 1.1f);
            return Mathf.Pow(r, 5f);
        }

        static float Rays(float u, float v)
        {
            float band = 0.5f + 0.5f * Mathf.Sin(Tau * (3f * u + v) + 0.8f * Mathf.Sin(Tau * 5f * u));
            float fade = 0.6f + 0.4f * Mathf.Sin(Tau * 2f * v + 1f);
            return Mathf.Pow(band, 4f) * fade;
        }

        static float Murk(float u, float v)
        {
            if (murkSeedA == 0f) { murkSeedA = 1.3f; murkSeedB = 4.1f; murkSeedC = 2.7f; }
            float n = Mathf.Sin(Tau * (2f * u + v) + murkSeedA) + Mathf.Sin(Tau * (-u + 3f * v) + murkSeedB) * 0.8f
                + Mathf.Sin(Tau * (4f * u - 2f * v) + murkSeedC) * 0.5f + Mathf.Sin(Tau * (5f * u + 4f * v) + 0.6f) * 0.3f;
            float x = (n / 2.6f + 1f) * 0.5f;
            return Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((x - 0.4f) * 2.2f));
        }

        static Texture2D Stamped(int seed, int count, float rMin, float rMax, ShapeFn shape)
        {
            System.Random rnd = new System.Random(seed);
            float[] a = new float[N * N];
            for (int i = 0; i < count; i++)
            {
                float cx = (float)rnd.NextDouble() * N, cy = (float)rnd.NextDouble() * N;
                float r = rMin + (float)rnd.NextDouble() * (rMax - rMin);
                int reach = Mathf.CeilToInt(r * 1.6f) + 2;
                for (int dy = -reach; dy <= reach; dy++)
                    for (int dx = -reach; dx <= reach; dx++)
                    {
                        int x = ((int)cx + dx + N * 4) % N, y = ((int)cy + dy + N * 4) % N;
                        float fx = (int)cx + dx + 0.5f - cx, fy = (int)cy + dy + 0.5f - cy;
                        float val = shape(fx, fy, r);
                        if (val > a[y * N + x]) a[y * N + x] = val;
                    }
            }
            Texture2D t = NewTex();
            Color32[] px = new Color32[N * N];
            for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a[i]) * 255f));
            lastPx = px;
            t.SetPixels32(px);
            t.Apply(false, true);
            return t;
        }

        static float Bubble(float dx, float dy, float r)
        {
            float d = Mathf.Sqrt(dx * dx + dy * dy);
            float ring = Mathf.Exp(-(d - r) * (d - r) / 1.6f) * 0.9f;
            float fill = d < r ? 0.12f : 0f;
            float hx = dx + r * 0.4f, hy = dy - r * 0.4f;
            float shine = Mathf.Exp(-(hx * hx + hy * hy) / Mathf.Max(0.6f, r * r * 0.05f));
            return Mathf.Max(ring, Mathf.Max(fill, shine));
        }

        static float Mote(float dx, float dy, float r) { return Mathf.Exp(-(dx * dx + dy * dy) / (r * r)); }

        static float Speck(float dx, float dy, float r) { return Mathf.Clamp01(1.3f - Mathf.Sqrt(dx * dx + dy * dy) / r); }

        static float Star(float dx, float dy, float r)
        {
            float core = Mathf.Exp(-(dx * dx + dy * dy) / 2.5f);
            float armX = Mathf.Exp(-dy * dy / 0.7f) * Mathf.Max(0f, 1f - Mathf.Abs(dx) / r);
            float armY = Mathf.Exp(-dx * dx / 0.7f) * Mathf.Max(0f, 1f - Mathf.Abs(dy) / r);
            return Mathf.Max(core, Mathf.Max(armX, armY) * 0.85f);
        }

        static float Rings(float dx, float dy, float r)
        {
            float d = Mathf.Sqrt(dx * dx + dy * dy);
            float v = 0f;
            float[] at = { 1f, 0.66f, 0.36f };
            for (int i = 0; i < at.Length; i++)
            {
                float k = d - r * at[i];
                v = Mathf.Max(v, Mathf.Exp(-k * k / 2f) * (0.9f - i * 0.2f));
            }
            return d > r * 1.2f ? 0f : v;
        }

        static float Streak(float dx, float dy, float r)
        {
            if (Mathf.Abs(dx) > r) return 0f;
            float along = 1f - Mathf.Abs(dx) / r;
            return Mathf.Exp(-dy * dy / 0.9f) * Mathf.Sin(along * Mathf.PI * 0.5f);
        }

        static float Flake(float dx, float dy, float r)
        {
            float d = Mathf.Sqrt(dx * dx * 1.2f + dy * dy * 0.85f);
            return Mathf.Clamp01((r - d) / (r * 0.6f)) * 0.75f;
        }

        static Texture2D Vignette()
        {
            const int M = 128;
            Texture2D t = new Texture2D(M, M, TextureFormat.RGBA32, false);
            t.wrapMode = TextureWrapMode.Clamp;
            t.filterMode = FilterMode.Bilinear;
            Color32[] px = new Color32[M * M];
            for (int y = 0; y < M; y++)
                for (int x = 0; x < M; x++)
                {
                    float u = (x + 0.5f) / M * 2f - 1f, v = (y + 0.5f) / M * 2f - 1f;
                    float d = Mathf.Sqrt(u * u + v * v) / 1.414f;
                    float a = Mathf.Pow(Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((d - 0.3f) / 0.7f)), 1.3f);
                    px[y * M + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            lastPx = px;
            t.SetPixels32(px);
            t.Apply(false, true);
            return t;
        }
    }
}
