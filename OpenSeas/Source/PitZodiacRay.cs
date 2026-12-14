// THE ZODIAC RAY (Design/PitLeviathans.md, the tenth leviathan and the first of THE SUMMONED; the drowned planetarium,
// 14 Dec). A manta as wide as the dome's aisle is long, black as the dome, and her back is a star chart: pale spots in
// lines that light one by one, the constellations of a sky that never was, and across her wings the four great stars of
// her own. She is not on the dome because, the lecturer's notes say, if her picture is ever made she comes down to look.
//
//  SHE IS SUMMONED, NOT PROVOKED. Nothing a diver does by accident brings her. Every 250 ticks on the planetarium, the
//    four starstones of the ambulatory are looked at: a stone is lit if the body of a creature of the dome (any of the
//    planetarium's own, day or night) lies within Lay cells of it. Each stone lit for the first time: a mote, "*a star
//    lights on the dome*", and at two and at three a message (she is half drawn). All four lit:
//      - by day: nothing comes ("the dome is empty by day"), once a visit, a message;
//      - at night (Night: 20:00 to 05:00): the four bodies are drawn up into the dark as light and are gone; the tenth
//        constellation lights on the dome, a message, and after ComeTicks she comes down out of the dark over the
//        projector (Terraria-fashion: no hour's grace, she has been called).
//  THE NOTES (PitLoreNotes, OS_PitFeature_LecturerNotes): four or five loose pages of the lecturer's notes are laid on the
//    planetarium's floor (PlanetariumLayout); each gives away a piece of it.
//  ON THE LAYER: she glides, keeping Hover cells off the diver she is watching (the nearest), and does not bite; she
//    fights with her stars. Every MoveGap ticks (MoveGap2 in her second phase) a pattern, every star of it warned on the
//    floor before it falls (PitLeviathanMap's marks), a bullet hell to walk through:
//      - STARFALL: Fall (Fall2) little stars rain in a spread round the diver, one after another, each burning (5-8).
//      - SPIRAL: Arms (Arms2) arms of stars wind out from her, each step out a few ticks after the last (4-7).
//      - CONSTELLATION: five or six stars round the diver, joined up by lanes of light that all burn at once (8-12, a
//        stun of 30): stand clear of the lines.
//      - HALO: rings of stars spread out from her one after another, each with a gap in it, the gaps never in the same
//        place twice: walk out through them (6-9).
//      - COMET (second phase only): a lane from her through the diver; she dashes down it (blunt 14-20, a stun of 60).
//  SECOND PHASE (below half, Enraged): her stars go out one by one and she is the dark between them; a message. Her
//    patterns come faster, the starfall is thicker, the spiral has more arms, and she begins to dash.
//  She is called only at night, but once she has come down she stays, day or night, and fights to the death (14 Dec:
//    nothing is driven off now; see PitLeviathans.cs). Summoned, she is stronger: SummonedHealth.
//  SLAIN: her back (OS_PitZodiacChart, a trophy: the star chart of a sky that never was, stretched and dried), dome glass
//    (OS_PitGlass 12-24) that was the lenses of her eyes, and her meat in her carcass.
//
// ErrorOnce 81241308 (the summoning), 81241309 (her stars). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class ZodiacRay : PitLeviathan
    {
        public const string Key_ = "ZodiacRay";
        public override string Key { get { return Key_; } }
        public override string Biome { get { return "Planetarium"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Zodiac Ray"; } }
        public override string BroodCall { get { return "names a constellation, and the dome's creatures come down out of the painted stars"; } }

        // METEOR SHOWER: big stars fall all over the dome, round every diver, one after another for a long while
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            List<Pawn> ds = m.Divers(p, 40f);
            int per = phase >= 3 ? 9 : phase >= 2 ? 7 : 5;
            for (int d = 0; d < ds.Count && d < 5; d++)
                for (int i = 0; i < per; i++)
                {
                    Vector3 at = ds[d].DrawPos + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, 7f);
                    m.Disc(p, at, 2.1f, 120 + i * 30 + d * 7, DamageDefOf.Burn, 10, 15, 30, new Color(1f, 0.7f, 0.35f));
                }
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*a meteor shower*", new Color(1f, 0.7f, 0.35f), 4f);
        }
        public override bool Summoned { get { return true; } }

        public const string FishDef = "Fish_Pit_ZodiacRay", ChartDef = "OS_PitZodiacChart", StoneDef = "OS_PitFeature_Starstone";
        public const float Lay = 1.6f, Hover = 10f;
        public const int ComeTicks = 600, MoveGap = 520, MoveGap2 = 340, Fall = 10, Fall2 = 16, Arms = 3, Arms2 = 5;
        const int MoveVolley = 1;
        static readonly Color Star = new Color(0.85f, 0.9f, 1f), Gold = new Color(1f, 0.85f, 0.45f), Violet = new Color(0.75f, 0.6f, 1f), Comet = new Color(0.6f, 0.85f, 1f);

        class Shot
        {
            public Vector3 a, b;
            public float r;
            public bool lane, dash;
            public int fire, dmin, dmax, stun;
            public DamageDef how;
        }
        static readonly List<Shot> volley = new List<Shot>();       // her stars in the air (not saved: a few seconds' worth)
        static int lit, dayTold;

        static bool Night(Map map)
        {
            int h = GenLocalDate.HourOfDay(map);
            return h >= 20 || h < 5;
        }

        // ---- the summoning
        static bool OfTheDome(Corpse c)
        {
            FishPawn f = c == null ? null : c.InnerPawn as FishPawn;
            if (f == null || f.Fish == null) return false;
            PitBiome b = PitBiomes.Named("Planetarium");
            if (b == null) return false;
            string d = f.Fish.defName;
            if (b.day != null) for (int i = 0; i < b.day.Length; i++) if (b.day[i] == d) return true;
            if (b.night != null) for (int i = 0; i < b.night.Length; i++) if (b.night[i] == d) return true;
            return false;
        }

        static Corpse LaidOn(Map map, Thing stone)
        {
            foreach (IntVec3 c in GenRadial.RadialCellsAround(stone.Position, Lay, true))
            {
                if (!c.InBounds(map)) continue;
                List<Thing> here = c.GetThingList(map);
                for (int i = 0; i < here.Count; i++)
                {
                    Corpse k = here[i] as Corpse;
                    if (k != null && OfTheDome(k)) return k;
                }
            }
            return null;
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            try
            {
                int now = Find.TickManager.TicksGame;
                if (r.state == PitLeviathanRecord.Asleep)
                {
                    ThingDef sd = DefDatabase<ThingDef>.GetNamedSilentFail(StoneDef);
                    if (sd == null) return;
                    List<Thing> stones = map.listerThings.ThingsOfDef(sd);
                    if (stones.Count < 4) return;
                    // the four of the great dome: the four nearest the middle
                    List<Thing> four = new List<Thing>(stones);
                    IntVec3 mid = map.Center;
                    four.Sort(delegate(Thing a, Thing b) { return a.Position.DistanceToSquared(mid).CompareTo(b.Position.DistanceToSquared(mid)); });
                    four.RemoveRange(4, four.Count - 4);
                    List<Corpse> laid = new List<Corpse>();
                    for (int i = 0; i < four.Count; i++)
                    {
                        Corpse k = LaidOn(map, four[i]);
                        if (k != null) laid.Add(k);
                        else if (i < 4) { }
                    }
                    int n = laid.Count;
                    if (n > lit)
                    {
                        for (int i = 0; i < four.Count; i++)
                            if (LaidOn(map, four[i]) != null) MoteMaker.ThrowText(four[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*a star lights on the dome*", Star, 3.5f);
                        if (n == 2) Messages.Message("Two stars of a constellation that is not on the dome have lit on it, high over the projector, where the starstones are offered to. Half a picture of something, wingtip and wingtip.", new LookTargets(four[0]), MessageTypeDefOf.NeutralEvent, false);
                        if (n == 3) Messages.Message("Three stars of it lit now, on the dark of the dome: a shape like a kite, or a ray, wanting only one more.", new LookTargets(four[0]), MessageTypeDefOf.NeutralEvent, false);
                    }
                    lit = n;
                    if (n < 4) return;
                    if (!Night(map))
                    {
                        if (now - dayTold > 30000)
                        {
                            dayTold = now;
                            Messages.Message("All four stars of her are lit on the dome, but it is day, and the projector shows nothing by day: the dome is empty, and nothing comes down to an empty sky. Wait for the dark.", new LookTargets(four[0]), MessageTypeDefOf.NeutralEvent, false);
                        }
                        return;
                    }
                    for (int i = 0; i < laid.Count; i++)
                    {
                        FleckMaker.ThrowLightningGlow(laid[i].DrawPos, map, 1.6f);
                        laid[i].Destroy(DestroyMode.Vanish);
                    }
                    lit = 0;
                    r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                    Messages.Message("The four bodies on the starstones are gone, drawn up into the dark as light, and the tenth constellation has lit on the dome of the drowned planetarium over the projector: the Ray, wingtip, wingtip, head and tail. Something in the dark up there is coming down to look at her picture.",
                        new LookTargets(map.Center, map), MessageTypeDefOf.ThreatBig, false);
                    return;
                }
                if (r.state == PitLeviathanRecord.Omen)
                {
                    if (now - r.omenTick < ComeTicks) return;
                    Pawn p = Spawn(map, r);
                    if (p == null) { r.state = PitLeviathanRecord.Asleep; r.build = 0f; return; }
                    IntVec3 to = IntVec3.Invalid;
                    foreach (IntVec3 c in GenRadial.RadialCellsAround(map.Center, 9f, true))
                        if (c.InBounds(map) && c.Standable(map) && c.InHorDistOf(map.Center, 4f) == false) { to = c; break; }
                    if (to.IsValid) { p.Position = to; p.Notify_Teleported(true, true); }
                    for (int i = 0; i < 10; i++) FleckMaker.ThrowLightningGlow(p.DrawPos + Vector3Utility.FromAngleFlat(i * 36f) * 2.5f, map, 1.2f);
                    r.provoked = true; r.build = 0f; r.warned = 0;
                    volley.Clear();
                    Find.LetterStack.ReceiveLetter(r.scarred ? "The Zodiac Ray comes down again" : "The Zodiac Ray has come down",
                        (r.scarred
                            ? "The Zodiac Ray has come down out of the dark of the dome again, to look at her picture: the great ray your divers drove off, two of the stars on her back put out where she was hurt.\n\n"
                            : "She has come down out of the dark of the dome over the projector, slowly, as wide as the aisle is long, black as the dome itself; and her back is a star chart, pale spots in lines lighting one by one, the constellations of the sky that never was, and across her wings the four great stars of her own picture. Your divers made it, and she has come to look.\n\n")
                        + "She does not bite. She fights with her stars, and every star marks the floor where it will fall before it falls: little stars raining round a diver, arms of stars winding out from her, the lines of a constellation drawn round a diver, rings of stars spreading out from her with a gap in each to walk out through. Watch the floor and keep moving.\n\n"
                        + "Hurt her badly and her stars go out, and she becomes the dark between them: faster, thicker, and she dashes down a lane at whoever she is watching. Morning will not save you: she has been called, and she stays until she or your divers are done. Below a quarter she makes her last stand.",
                        LetterDefOf.ThreatBig, new LookTargets(p));
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Zodiac Ray's summoning: " + e, 81241308); }
        }

        public override void Present(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            float hp = Hp(p);
            r.lastHp = hp;
            if (r.state == PitLeviathanRecord.Fleeing || r.state == PitLeviathanRecord.Leaving)
            {
                bool fled = r.state == PitLeviathanRecord.Fleeing;
                for (int i = 0; i < 10; i++) FleckMaker.ThrowLightningGlow(p.DrawPos + Vector3Utility.FromAngleFlat(i * 36f) * 2f, map, 1f);
                volley.Clear();
                p.Destroy();
                r.pawn = null; r.lastLeft = now; r.move = 0;
                r.state = PitLeviathanRecord.Asleep; r.build = 0f;
                if (fled)
                {
                    r.drivenOff++;
                    Find.LetterStack.ReceiveLetter("The Zodiac Ray is driven off", "The Zodiac Ray has gone up into the dark of the dome, fast, the way a ray goes up off the sand, and her picture has gone out on the dome with her; two of the stars on her back were put out. She is badly hurt and she is not dead, and if her picture is made again she will come down again.", LetterDefOf.PositiveEvent);
                }
                else Messages.Message("The night is over. The stars of her picture on the dome have gone out, and the Zodiac Ray has gone back up into the dark with them. To see her again, her picture must be made again, at night.", MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            if (Enraged(r) && r.warned == 0)
            {
                r.warned = 1;
                for (int i = 0; i < 6; i++) MoteMaker.ThrowText(p.DrawPos + Vector3Utility.FromAngleFlat(i * 60f) * 1.5f, map, "*a star goes out*", Violet, 3f);
                Messages.Message("The stars on the Zodiac Ray's back are going out one by one, and she is the dark between them now: quicker, and her stars come thicker, and she has begun to dash.", new LookTargets(p), MessageTypeDefOf.ThreatBig, false);
            }
            Pawn target = Watched(map, p);
            if (target == null) { if (p.jobs != null && p.CurJobDef != JobDefOf.Wait_Combat) p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, 120), JobCondition.InterruptForced); return; }
            if (r.move == 0 && now >= r.nextMove)
            {
                try { Pattern(map, r, target, m); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Zodiac Ray's stars: " + e, 81241309); }
                r.nextMove = now + (Enraged(r) ? MoveGap2 : MoveGap) + Rand.Range(0, 120);
            }
            Glide(map, p, target);
        }

        static Pawn Watched(Map map, Pawn self)
        {
            Pawn best = null; float bd = 99999f;
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn c = ours[i];
                if (!Ours(c) || c.Downed || c.Dead) continue;
                float d = (c.DrawPos - self.DrawPos).sqrMagnitude;
                if (d < bd) { bd = d; best = c; }
            }
            return best;
        }

        // she keeps Hover cells off the diver, circling
        static void Glide(Map map, Pawn p, Pawn target)
        {
            if (p.jobs == null || (p.pather != null && p.pather.Moving && Rand.Chance(0.85f))) return;
            float d = (p.DrawPos - target.DrawPos).magnitude;
            Vector3 away = p.DrawPos - target.DrawPos; away.y = 0f;
            float ang = away.sqrMagnitude < 0.01f ? Rand.Range(0f, 360f) : away.AngleFlat() + Rand.Range(-50f, 50f);
            Vector3 want = target.DrawPos + Vector3Utility.FromAngleFlat(ang) * Hover;
            IntVec3 c = want.ToIntVec3();
            if (Mathf.Abs(d - Hover) < 2.5f && Rand.Chance(0.6f)) return;
            if (!c.InBounds(map) || !c.Standable(map)) return;
            Job j = JobMaker.MakeJob(JobDefOf.Goto, c);
            j.locomotionUrgency = LocomotionUrgency.Jog;
            j.expiryInterval = 300;
            p.jobs.StartJob(j, JobCondition.InterruptForced);
        }

        // ---- her stars
        void Pattern(Map map, PitLeviathanRecord r, Pawn target, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            bool two = Enraged(r);
            int now = Find.TickManager.TicksGame;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 at = target.DrawPos; at.y = 0f;
            float pick = Rand.Value;
            if (two && pick < 0.22f)
            {
                // COMET: a lane through the diver, and she dashes down it
                Vector3 dir = at - me; if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward;
                Vector3 end = at + dir.normalized * 8f;
                Add(m, end, me, 1.4f, true, now + 90, 14, 20, 60, DamageDefOf.Blunt, Comet).dash = true;
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*she draws her wings back*", Comet, 3f);
            }
            else if (pick < 0.3f)
            {
                // STARFALL
                int n = two ? Fall2 : Fall;
                Add(m, at, at, 1.4f, false, now + 100, 5, 8, 0, DamageDefOf.Burn, Star);
                for (int i = 1; i < n; i++)
                {
                    Vector3 c = at + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(1.5f, 7f);
                    Add(m, c, c, 1.4f, false, now + 100 + i * (two ? 7 : 10), 5, 8, 0, DamageDefOf.Burn, Star);
                }
                MoteMaker.ThrowText(target.DrawPos + new Vector3(0f, 0f, 1.4f), map, "*the stars over them are falling*", Star, 3f);
            }
            else if (pick < 0.55f)
            {
                // SPIRAL
                int arms = two ? Arms2 : Arms;
                float a0 = Rand.Range(0f, 360f), turn = Rand.Chance(0.5f) ? 16f : -16f;
                for (int s = 0; s < 10; s++)
                    for (int k = 0; k < arms; k++)
                    {
                        Vector3 c = me + Vector3Utility.FromAngleFlat(a0 + s * turn + k * 360f / arms) * (3f + s * 2.4f);
                        Add(m, c, c, 1.3f, false, now + 90 + s * 9, 4, 7, 0, DamageDefOf.Burn, Gold);
                    }
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*her stars wind out from her*", Gold, 3f);
            }
            else if (pick < 0.78f)
            {
                // CONSTELLATION
                int n = Rand.RangeInclusive(5, 6);
                List<Vector3> pts = new List<Vector3>();
                float a0 = Rand.Range(0f, 360f);
                for (int i = 0; i < n; i++) pts.Add(at + Vector3Utility.FromAngleFlat(a0 + i * 360f / n + Rand.Range(-20f, 20f)) * Rand.Range(3f, 8f));
                int fire = now + (two ? 110 : 160);
                for (int i = 0; i < n; i++) Add(m, pts[i], pts[(i + 1) % n], 0.8f, true, fire, 8, 12, 30, DamageDefOf.Burn, Violet);
                if (Rand.Chance(0.5f)) Add(m, pts[0], pts[n / 2], 0.8f, true, fire, 8, 12, 30, DamageDefOf.Burn, Violet);
                MoteMaker.ThrowText(target.DrawPos + new Vector3(0f, 0f, 1.4f), map, "*a constellation is drawn round them*", Violet, 3f);
            }
            else
            {
                // HALO
                float gap = Rand.Range(0f, 360f);
                for (int ring = 0; ring < 4; ring++)
                {
                    float rad = 4f + ring * 4f;
                    int n = Mathf.CeilToInt(2f * Mathf.PI * rad / 2.2f);
                    for (int k = 0; k < n; k++)
                    {
                        float a = k * 360f / n;
                        if (Mathf.Abs(Mathf.DeltaAngle(a, gap)) < 2.6f / rad * Mathf.Rad2Deg * 1.4f) continue;     // the way out
                        Vector3 c = me + Vector3Utility.FromAngleFlat(a) * rad;
                        Add(m, c, c, 1.2f, false, now + 110 + ring * (two ? 22 : 30), 6, 9, 0, DamageDefOf.Burn, Star);
                    }
                    gap += Rand.Range(90f, 180f);
                }
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*rings of stars spread out from her*", Star, 3f);
            }
            r.move = MoveVolley;
            if (p.jobs != null && Rand.Chance(0.5f)) p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, 60), JobCondition.InterruptForced);
        }

        static Shot Add(PitLeviathanMap m, Vector3 a, Vector3 b, float rad, bool lane, int fire, int dmin, int dmax, int stun, DamageDef how, Color col)
        {
            Shot s = new Shot();
            s.a = a; s.b = b; s.r = rad; s.lane = lane; s.fire = fire; s.dmin = dmin; s.dmax = dmax; s.stun = stun; s.how = how;
            volley.Add(s);
            m.Warn(lane ? PitLeviathanMark.Lane : PitLeviathanMark.Disc, a, b, rad, fire, col);
            return s;
        }

        public override void EveryTick(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            if (r.move != MoveVolley) return;
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            try
            {
                for (int i = volley.Count - 1; i >= 0; i--)
                {
                    Shot s = volley[i];
                    if (now < s.fire) continue;
                    volley.RemoveAt(i);
                    List<Pawn> hit = new List<Pawn>();
                    if (s.lane)
                    {
                        Vector3 d = s.b - s.a; d.y = 0f;
                        float len = d.magnitude;
                        if (len > 0.01f)
                        {
                            d /= len;
                            for (float t = 0f; t <= len; t += 0.5f)
                                foreach (Pawn v in GrottoBull.Victims(map, s.a + d * t, s.r, p)) if (!hit.Contains(v)) hit.Add(v);
                        }
                        if (s.dash)
                        {
                            IntVec3 to = s.a.ToIntVec3();
                            if (to.InBounds(map) && to.Standable(map)) { p.Position = to; p.Notify_Teleported(true, true); }
                            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*she dashes*", Comet, 3f);
                        }
                    }
                    else
                    {
                        hit = GrottoBull.Victims(map, s.a, s.r, p);
                        if (s.a.ToIntVec3().InBounds(map)) FleckMaker.ThrowLightningGlow(s.a, map, 0.6f);
                    }
                    for (int k = 0; k < hit.Count; k++)
                        if (!m.Hit(hit[k].thingIDNumber, now))
                        {
                            if (PitLeviathanDishes.StarRead(hit[k]))      // they have eaten zodiac hoshi-zukuri: they saw it coming
                                GrottoBull.Knock(hit[k], p, s.how, Mathf.Max(1, Mathf.RoundToInt(s.dmin * PitLeviathanDishes.StarReadHurt)), Mathf.Max(1, Mathf.RoundToInt(s.dmax * PitLeviathanDishes.StarReadHurt)), s.stun / 2, 0f);
                            else GrottoBull.Knock(hit[k], p, s.how, s.dmin, s.dmax, s.stun, 0f);
                        }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Zodiac Ray's stars: " + e, 81241309); volley.Clear(); }
            if (volley.Count == 0) r.move = 0;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            volley.Clear();
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing chart = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(ChartDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                chart = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (chart == null || !GenPlace.TryPlaceThing(chart, at, map, ThingPlaceMode.Near)) chart = null;
            }
            ThingDef glass = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitGlass");
            if (glass != null && at.IsValid)
            {
                Thing g = ThingMaker.MakeThing(glass);
                g.stackCount = Mathf.Min(glass.stackLimit, Rand.RangeInclusive(12, 24));
                GenPlace.TryPlaceThing(g, at, map, ThingPlaceMode.Near);
            }
            Find.LetterStack.ReceiveLetter("The Zodiac Ray is dead",
                "She has come down on the floor of the drowned planetarium among the seats, her wings laid out over three rows of them, and the last stars on her back have gone out. Up on the dome her picture has gone out too, for good.\n\n"
                + "The lenses of her eyes were glass, as clear as the dome's, and they have come out whole."
                + (chart != null ? " Her back has come away like a hide, and the star chart on it can still be read: the sky that never was, every constellation of it, and her own four stars across the middle." : "")
                + "\n\nHer flesh is dark and fine-grained, like a skate's wing, and there is a great deal of it.",
                LetterDefOf.PositiveEvent, chart != null ? new LookTargets(chart) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
        }
    }
}
