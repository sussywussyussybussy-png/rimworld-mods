// LORE NOTES (14 Dec): how a layer tells a diver that something can be called up on it. Some leviathans do not come by
// themselves: they are summoned, by a ritual done on their layer (THE SUMMONED, Design/PitLeviathans.md), and the layer
// gives it away a page at a time. A lore note is a floor feature (one def to a summoning, Graphic_Random); the first
// time a colonist comes within Reach of one on a map, the next page of that summoning's text is read out to them in a
// letter, in order: the first note found is page one, wherever it lies, so whoever finds all of them has read the whole.
// Pages read are kept (PitLeviathans.loreRead, "key:count", saved), so a later dive goes on where the last left off,
// and a page found after the last is the last again. Every 90 ticks on a cesspit layer, from PitLeviathanMap (Slow).
// ErrorOnce 81241307. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class PitLoreBook
    {
        public string key, noteDef, title, finds;     // finds: "{0} picks up ..." (the diver's name)
        public string[] pages;
        public PitLoreBook(string key, string noteDef, string title, string finds, string[] pages)
        { this.key = key; this.noteDef = noteDef; this.title = title; this.finds = finds; this.pages = pages; }
    }

    public static class PitLoreNotes
    {
        public const float Reach = 1.9f;
        static readonly List<PitLoreBook> books = new List<PitLoreBook>();
        static readonly HashSet<int> read = new HashSet<int>();      // note thing ids read already (this session)

        static PitLoreNotes()
        {
            books.Add(new PitLoreBook(ZodiacRay.Key_, "OS_PitFeature_LecturerNotes", "The lecturer's notes",
                "{0} picked a loose page of the lecturer's notes up off the floor of the drowned planetarium, the ink run but readable, in a small careful hand:",
                new[]
                {
                    "\"...and the tenth constellation, which the projector was never given: the Ray. Every sky has her, the old astronomers said, even a sky that never was. She is not drawn on the dome because if her picture is ever made she comes down to look at it.\"",
                    "\"Her picture is four stars only. Wingtip, wingtip, head and tail: and the four starstones of the ambulatory stand exactly where they fall. I have measured. Whoever laid this floor knew her.\"",
                    "\"To make a star of her you lay something of the dome on the stone, something that lived under it, dead: the way the old people laid an offering on a cairn. One on each of the four. Any creature of this place will do; they are all hers.\"",
                    "\"Only at night. By day the dome is empty and the projector shows nothing, and she will not come down to an empty sky; and if she is still here when the day comes, she goes back up into the dark with her stars.\"",
                    "\"Do not make her picture unless you mean to be seen by her. When she comes, her stars come with her, and they fall. Watch the floor. Every one of them marks where it will land.\""
                }));
            books.Add(new PitLoreBook(TheOther.Key_, "OS_PitFeature_CuttersLedger", "The cutter's ledger",
                "{0} picked a page of a mirror cutter's ledger up off the glass sand, the columns of slabs and weights ruled in a firm hand, and under them, in the same hand but smaller, a note:",
                new[]
                {
                    "\"Two men to a slab, one each side of the seam, the way it has always been done here. Nobody cuts this floor alone. The old cutters said the floor is a pair, and a pair of you keeps it honest.\"",
                    "\"The mats are for the looking. At the end of a day the old ones would kneel, two at a time, one each side of the seam, level, facing, and look down each at their own face, and keep still. They said it settled the glass. I have done it. It is very quiet.\"",
                    "\"Kneeling with Aled tonight, facing across the seam, both of us still a good while: there were three faces in the floor. His, mine, and one between us on the seam where nobody was kneeling. We got up. I have not told the others.\"",
                    "\"It has no side. That is what I keep coming back to. Everything on this floor is on one side of the seam or the other, and it is on both. Whatever it threw at us, it threw twice: once where it meant, and once at the reflection of where it meant.\"",
                    "\"If it comes up, watch both sides of the floor. And the floor under your own feet: it shatters wherever you stand, and then wherever you stand then. Do not stand.\""
                }));
        }

        public static void Tick(Map map)
        {
            if (map == null || Find.TickManager.TicksGame % 90 != 13) return;
            try
            {
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                if (ours.Count == 0) return;
                for (int b = 0; b < books.Count; b++)
                {
                    ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(books[b].noteDef);
                    if (def == null) continue;
                    List<Thing> notes = map.listerThings.ThingsOfDef(def);
                    for (int n = 0; n < notes.Count; n++)
                    {
                        Thing t = notes[n];
                        if (t == null || !t.Spawned || read.Contains(t.thingIDNumber)) continue;
                        for (int i = 0; i < ours.Count; i++)
                        {
                            Pawn c = ours[i];
                            if (c.Dead || c.Downed || !c.Position.InHorDistOf(t.Position, Reach)) continue;
                            read.Add(t.thingIDNumber);
                            Read(books[b], c, t);
                            break;
                        }
                    }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a page of lore notes: " + e, 81241307); }
        }

        static void Read(PitLoreBook book, Pawn by, Thing note)
        {
            int k = Count(book.key);
            int page = Mathf.Min(k, book.pages.Length - 1);
            Set(book.key, k + 1);
            MoteMaker.ThrowText(note.DrawPos + new Vector3(0f, 0f, 0.8f), note.Map, "*a page of notes*", new Color(0.95f, 0.92f, 0.8f), 3f);
            string head = string.Format(book.finds, by.LabelShort);
            string tail = k + 1 >= book.pages.Length ? "\n\n(" + (k + 1 == book.pages.Length ? "That is the last page; they have all been found." : "A page they have read before.") + ")"
                : "\n\n(Page " + (page + 1) + " of " + book.pages.Length + ". The rest must be somewhere on the layer.)";
            Find.LetterStack.ReceiveLetter(book.title + (k + 1 > book.pages.Length ? "" : ", page " + (page + 1)), head + "\n\n" + book.pages[page] + tail, LetterDefOf.NeutralEvent, new LookTargets(note));
        }

        public static int Count(string key)
        {
            PitLeviathans g = PitLeviathans.Get;
            if (g == null) return 0;
            if (g.loreRead == null) g.loreRead = new List<string>();
            for (int i = 0; i < g.loreRead.Count; i++)
            {
                string s = g.loreRead[i];
                int c;
                if (s != null && s.StartsWith(key + ":") && int.TryParse(s.Substring(key.Length + 1), out c)) return c;
            }
            return 0;
        }

        static void Set(string key, int n)
        {
            PitLeviathans g = PitLeviathans.Get;
            if (g == null) return;
            if (g.loreRead == null) g.loreRead = new List<string>();
            for (int i = 0; i < g.loreRead.Count; i++)
                if (g.loreRead[i] != null && g.loreRead[i].StartsWith(key + ":")) { g.loreRead[i] = key + ":" + n; return; }
            g.loreRead.Add(key + ":" + n);
        }
    }
}
