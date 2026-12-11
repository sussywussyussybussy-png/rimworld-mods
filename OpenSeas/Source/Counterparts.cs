// COUNTERPARTS: what is odd about a sea creature, ON TOP OF its rarity.
//
// Rarity (FishGrade.cs) says how rare a creature is and makes it bigger, tougher, meatier and worth more. A
// counterpart is a second thing about it: another colour, another size, something malformed, something strange.
// Each changes its stats and most change how it behaves. Both are in its name: "rare spined tuna", "legendary
// phantom seal". (Inside, a counterpart is the creature's "look", saved with its rarity.)
//
// Who has one: one common creature in eight, two uncommon in three, most rare ones, every epic and legendary
// one. Each counterpart belongs to a rarity (below); a creature rolls among those of its own rarity (three
// times as likely) and the one below.
//
// What they do is in the table (All). The stats go onto the creature's rarity hediff (Hediff_FishGrade.CurStage
// merges the two), so they show on its stat card. The behaviours are done here:
//   ferocious   turns on whatever hurts it, most of the time
//   skittish    flees whatever hurts it, and never turns on it
//   docile      never turns on anything, whatever is done to it
//   elusive     slips away from your people when they come close
//   frenzied    goes for your people on its own when they come near
//   venomous    its bite poisons (toxic buildup)
//   burning     its bite burns
//   freezing    its bite chills (hypothermia)
//   shocking    whoever strikes it in melee is stunned
//   spined      whoever strikes it in melee is stabbed by its spines
//   volatile    bursts when it dies, hurting what is next to it
//   regenerates its wounds close by themselves
//   glows       gives off a light now and then
//   stormy      now and then discharges, stunning everything round it
//   leader      when it is hurt, every one of its kind nearby comes to its defence
// The flesh: a counterpart's value carries over to the fish cut from a fish animal (CompFishGrade).
//
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Counterpart
    {
        public int id;
        public string name;
        public int min;                     // the rarity it belongs to
        public float weight = 1f;
        // stats: factors (1 = no change) and offsets (0 = no change)
        public float scale = 1f, speed = 1f, meat = 1f, value = 1f, incoming = 1f, melee = 1f, hunger = 1f, pain = 1f, bleed = 1f, heal = 1f, bullet = 1f, fire = 1f;
        public float dodge, armorSharp, armorBlunt, coldOffset, heatOffset, moving, sight;
        public int flags;
        public string about;
    }

    public static class Counterparts
    {
        public const int Ferocious = 1, Skittish = 2, Elusive = 4, Venomous = 8, Burning = 16, Freezing = 32, Shocking = 64, Spined = 128,
            Volatile = 256, Regenerates = 512, Frenzied = 1024, Stormy = 2048, Glows = 4096, Leader = 8192, Docile = 16384;

        const int C = FishGrade.Common, U = FishGrade.Uncommon, R = FishGrade.Rare, E = FishGrade.Epic, L = FishGrade.Legendary;

        static Counterpart[] table;

        static Counterpart K(int id, string name, int min, string about) { return new Counterpart { id = id, name = name, min = min, about = about }; }

        public static Counterpart[] All
        {
            get
            {
                if (table != null) return table;
                var t = new Counterpart[FishGrade.Looks];
                Counterpart k;
                // ---- common
                k = K(FishGrade.Scarred, "scarred", C, "an old fighter, covered in healed wounds"); k.armorSharp = 0.12f; k.incoming = 0.9f; k.value = 0.9f; k.flags = Ferocious; t[k.id] = k;
                k = K(FishGrade.Sickly, "sickly", C, "pale and blotched with sickness"); k.speed = 0.85f; k.incoming = 1.15f; k.meat = 0.8f; k.value = 0.7f; k.melee = 0.8f; k.flags = Docile; t[k.id] = k;
                k = K(FishGrade.Nicked, "nicked", C, "has escaped a hook or two and is wary of people"); k.dodge = 0.08f; k.flags = Skittish; t[k.id] = k;
                k = K(FishGrade.Dull, "sluggish", C, "dull-coloured and slow, but well fed"); k.speed = 0.8f; k.hunger = 0.8f; k.meat = 1.15f; k.dodge = -0.05f; t[k.id] = k;
                k = K(FishGrade.Runt, "runt", C, "undersized and quick"); k.scale = 0.75f; k.speed = 1.2f; k.meat = 0.6f; k.dodge = 0.15f; k.incoming = 1.1f; k.flags = Skittish; t[k.id] = k;
                k = K(FishGrade.Spotted, "spotted", C, "dappled to match the sea floor"); k.dodge = 0.1f; k.value = 1.1f; k.flags = Elusive; t[k.id] = k;
                // ---- uncommon
                k = K(FishGrade.Glossy, "glossy", U, "slick, hard to hold or hit square"); k.dodge = 0.2f; k.armorBlunt = 0.1f; k.value = 1.15f; t[k.id] = k;
                k = K(FishGrade.Vivid, "vivid", U, "bright warning colours: its bite is venomous"); k.value = 1.2f; k.flags = Venomous; t[k.id] = k;
                k = K(FishGrade.Hefty, "hefty", U, "big for its kind"); k.scale = 1.25f; k.speed = 0.9f; k.meat = 1.4f; k.incoming = 0.85f; k.melee = 1.15f; k.hunger = 1.25f; t[k.id] = k;
                k = K(FishGrade.Swift, "swift", U, "lean and very fast"); k.speed = 1.4f; k.dodge = 0.1f; k.hunger = 1.2f; k.meat = 0.9f; t[k.id] = k;
                k = K(FishGrade.Striped, "striped", U, "territorial, and bites hard"); k.melee = 1.2f; k.value = 1.1f; k.flags = Ferocious; t[k.id] = k;
                k = K(FishGrade.Spined, "spined", U, "grown a ridge of sharp spines"); k.armorSharp = 0.1f; k.value = 1.15f; k.flags = Spined; t[k.id] = k;
                k = K(FishGrade.Bloated, "bloated", U, "swollen with gas; it bursts when it dies"); k.scale = 1.15f; k.speed = 0.7f; k.meat = 1.6f; k.incoming = 1.1f; k.flags = Volatile | Docile; t[k.id] = k;
                // ---- rare
                k = K(FishGrade.Gilded, "gilded", R, "scales like beaten gold, as hard as they look"); k.value = 2f; k.armorSharp = 0.2f; k.speed = 0.95f; t[k.id] = k;
                k = K(FishGrade.Sapphire, "sapphire", R, "a blue-silver creature of cold water; its bite chills"); k.value = 1.8f; k.coldOffset = -20f; k.flags = Freezing; t[k.id] = k;
                k = K(FishGrade.Crooked, "crooked", R, "its spine is bent; it swims badly and never fights"); k.moving = -0.25f; k.dodge = -0.1f; k.value = 1.1f; k.flags = Docile; t[k.id] = k;
                k = K(FishGrade.Mutant, "mutant", R, "lumpy and wrong, and it heals as fast as it is hurt"); k.scale = 1.1f; k.melee = 1.3f; k.incoming = 0.9f; k.pain = 0.5f; k.value = 0.9f; k.flags = Regenerates | Ferocious; t[k.id] = k;
                k = K(FishGrade.Electric, "electric", R, "charged: strike it and the shock stuns you"); k.value = 1.4f; k.flags = Shocking; t[k.id] = k;
                k = K(FishGrade.Serrated, "serrated", R, "a mouth of saw teeth and a temper to match"); k.melee = 1.5f; k.bleed = 0.7f; k.flags = Ferocious; t[k.id] = k;
                k = K(FishGrade.Hardy, "hardy", R, "shrugs off wounds and closes them by itself"); k.pain = 0.6f; k.heal = 3f; k.incoming = 0.9f; k.flags = Regenerates; t[k.id] = k;
                k = K(FishGrade.Luminous, "luminous", R, "lit from within: easy to see, hard to miss"); k.sight = 0.2f; k.dodge = -0.1f; k.value = 1.6f; k.flags = Glows; t[k.id] = k;
                // ---- epic
                k = K(FishGrade.Giant, "giant", E, "far bigger than any of its kind should be"); k.scale = 1.4f; k.meat = 1.8f; k.incoming = 0.75f; k.melee = 1.4f; k.speed = 0.85f; k.hunger = 1.6f; k.flags = Ferocious; t[k.id] = k;
                k = K(FishGrade.Ember, "ember", E, "hot to the touch; fire hardly hurts it and its bite burns"); k.heatOffset = 30f; k.fire = 0.2f; k.value = 1.5f; k.flags = Burning; t[k.id] = k;
                k = K(FishGrade.Abyssal, "abyssal", E, "risen from the deep: dark-eyed, armoured, hungry"); k.sight = 0.3f; k.armorSharp = 0.2f; k.armorBlunt = 0.15f; k.dodge = 0.1f; k.melee = 1.3f; k.coldOffset = -20f; k.flags = Ferocious; t[k.id] = k;
                k = K(FishGrade.Ironclad, "ironclad", E, "plated like a ship's hull"); k.armorSharp = 0.5f; k.armorBlunt = 0.3f; k.speed = 0.75f; k.value = 1.4f; t[k.id] = k;
                k = K(FishGrade.Frenzied, "frenzied", E, "in a constant rage; it goes for people on its own"); k.melee = 1.3f; k.speed = 1.15f; k.pain = 0.4f; k.flags = Frenzied | Ferocious; t[k.id] = k;
                k = K(FishGrade.Ancient, "ancient", E, "barnacled and very old; slow, tough, and it heals"); k.scale = 1.3f; k.value = 2.5f; k.incoming = 0.7f; k.speed = 0.8f; k.pain = 0.5f; k.meat = 1.3f; k.flags = Regenerates; t[k.id] = k;
                // ---- legendary
                k = K(FishGrade.Pale, "albino", L, "white as bone; half blind and very shy"); k.value = 2.5f; k.sight = -0.2f; k.flags = Skittish | Elusive; t[k.id] = k;
                k = K(FishGrade.Rainbow, "rainbow", L, "every colour at once: dazzling to strike at"); k.dodge = 0.35f; k.value = 2f; k.flags = Glows; t[k.id] = k;
                k = K(FishGrade.Blackened, "black", L, "black as deep water; bullets find it hard to hit"); k.bullet = 0.5f; k.dodge = 0.2f; k.sight = 0.2f; k.flags = Ferocious; t[k.id] = k;
                k = K(FishGrade.Colossal, "colossal", L, "a monster of its kind"); k.scale = 1.7f; k.meat = 2.5f; k.incoming = 0.6f; k.melee = 1.6f; k.speed = 0.75f; k.hunger = 2f; k.flags = Ferocious; t[k.id] = k;
                k = K(FishGrade.Phantom, "phantom", L, "pale and half there; blows pass through it"); k.incoming = 0.6f; k.dodge = 0.4f; k.value = 1.8f; k.flags = Elusive | Skittish; t[k.id] = k;
                k = K(FishGrade.Stormborn, "stormborn", L, "crackling with the storm; it shocks all round it"); k.value = 1.8f; k.armorBlunt = 0.2f; k.flags = Shocking | Stormy | Glows; t[k.id] = k;
                k = K(FishGrade.Crowned, "crowned", L, "a king of its kind: hurt it and its kin come"); k.value = 3f; k.incoming = 0.8f; k.melee = 1.2f; k.flags = Leader | Ferocious; t[k.id] = k;
                table = t;
                return t;
            }
        }

        public static Counterpart Get(int look)
        {
            if (look <= FishGrade.Plain || look >= FishGrade.Looks) return null;
            return All[look];
        }

        public static bool Has(int look, int flag) { Counterpart c = Get(look); return c != null && (c.flags & flag) != 0; }

        static readonly float[] chance = { 0.12f, 0.12f, 0.12f, 0.65f, 0.85f, 1f, 1f };

        public static int Roll(int grade)
        {
            grade = FishGrade.Clamp(grade);
            if (!Rand.Chance(chance[grade])) return FishGrade.Plain;
            var pick = new List<Counterpart>();
            var w = new List<float>();
            foreach (Counterpart c in All)
            {
                if (c == null) continue;
                if (c.min == grade) { pick.Add(c); w.Add(c.weight * 3f); }
                else if (c.min == grade - 1) { pick.Add(c); w.Add(c.weight); }
            }
            if (pick.Count == 0) return FishGrade.Plain;
            float total = 0f;
            for (int i = 0; i < w.Count; i++) total += w[i];
            float r = Rand.Value * total;
            for (int i = 0; i < pick.Count; i++) { r -= w[i]; if (r <= 0f) return pick[i].id; }
            return pick[pick.Count - 1].id;
        }

        // A counterpart above what this rarity can have (left from an older version) is dropped.
        public static int Fit(int grade, int look)
        {
            Counterpart c = Get(look);
            return c != null && c.min <= FishGrade.Clamp(grade) ? look : FishGrade.Plain;
        }

        // What it does, in a few words, for the inspect pane.
        public static string Summary(int look)
        {
            Counterpart c = Get(look);
            if (c == null) return null;
            var bits = new List<string>();
            Pct(bits, "size", c.scale); Pct(bits, "speed", c.speed); Pct(bits, "meat", c.meat); Pct(bits, "value", c.value);
            Pct(bits, "bite", c.melee); if (c.incoming != 1f) bits.Add("damage taken " + Signed(c.incoming - 1f));
            if (c.dodge != 0f) bits.Add("dodge " + Signed(c.dodge));
            if (c.armorSharp != 0f || c.armorBlunt != 0f) bits.Add("armour +" + Mathf.RoundToInt(Mathf.Max(c.armorSharp, c.armorBlunt) * 100f) + "%");
            if (c.bullet != 1f) bits.Add("bullets " + Signed(c.bullet - 1f));
            if (c.fire != 1f) bits.Add("fire " + Signed(c.fire - 1f));
            if (c.pain != 1f) bits.Add("pain " + Signed(c.pain - 1f));
            if (c.coldOffset != 0f) bits.Add("bears cold");
            if (c.heatOffset != 0f) bits.Add("bears heat");
            if (c.moving != 0f) bits.Add("moving " + Signed(c.moving));
            if (c.sight != 0f) bits.Add("sight " + Signed(c.sight));
            string[] fl = { "ferocious", "skittish", "elusive", "venomous bite", "burning bite", "freezing bite", "shocks attackers", "spines", "bursts on death", "regenerates", "frenzied", "storm discharges", "glows", "its kin defend it", "never fights" };
            for (int i = 0; i < fl.Length; i++) if ((c.flags & (1 << i)) != 0) bits.Add(fl[i]);
            return c.name + ": " + c.about + " (" + string.Join(", ", bits.ToArray()) + ")";
        }

        static void Pct(List<string> bits, string what, float f) { if (f != 1f) bits.Add(what + " " + Signed(f - 1f)); }
        static string Signed(float f) { int p = Mathf.RoundToInt(f * 100f); return (p > 0 ? "+" : "") + p + "%"; }

        // ---- its stats, merged with its rarity's stage
        static readonly Dictionary<int, HediffStage> stages = new Dictionary<int, HediffStage>();

        public static HediffStage Stage(HediffStage rarity, int grade, int look)
        {
            Counterpart c = Get(look);
            if (c == null || rarity == null) return rarity;
            int key = FishGrade.Clamp(grade) * 64 + look;
            HediffStage s;
            if (stages.TryGetValue(key, out s)) return s;
            s = new HediffStage();
            s.label = rarity.label;
            s.becomeVisible = true;
            s.statFactors = new List<StatModifier>();
            if (rarity.statFactors != null) foreach (StatModifier m in rarity.statFactors) s.statFactors.Add(new StatModifier { stat = m.stat, value = m.value });
            Factor(s, StatDefOf.MoveSpeed, c.speed);
            Factor(s, StatDefOf.MeatAmount, c.meat);
            Factor(s, StatDefOf.MarketValue, c.value);
            Factor(s, StatDefOf.IncomingDamageFactor, c.incoming);
            Factor(s, StatDefOf.MeleeDamageFactor, c.melee);
            s.statOffsets = new List<StatModifier>();
            if (rarity.statOffsets != null) foreach (StatModifier m in rarity.statOffsets) s.statOffsets.Add(new StatModifier { stat = m.stat, value = m.value });
            Offset(s, StatDefOf.MeleeDodgeChance, c.dodge);
            Offset(s, StatDefOf.ArmorRating_Sharp, c.armorSharp);
            Offset(s, StatDefOf.ArmorRating_Blunt, c.armorBlunt);
            Offset(s, StatDefOf.ComfyTemperatureMin, c.coldOffset);
            Offset(s, StatDefOf.ComfyTemperatureMax, c.heatOffset);
            s.hungerRateFactor = rarity.hungerRateFactor * c.hunger;
            s.painFactor = rarity.painFactor * c.pain;
            s.totalBleedFactor = rarity.totalBleedFactor * c.bleed;
            s.naturalHealingFactor = (rarity.naturalHealingFactor < 0f ? 1f : rarity.naturalHealingFactor) * c.heal;
            s.capMods = new List<PawnCapacityModifier>();
            if (rarity.capMods != null) s.capMods.AddRange(rarity.capMods);
            if (c.moving != 0f) s.capMods.Add(new PawnCapacityModifier { capacity = PawnCapacityDefOf.Moving, offset = c.moving });
            if (c.sight != 0f) s.capMods.Add(new PawnCapacityModifier { capacity = PawnCapacityDefOf.Sight, offset = c.sight });
            s.damageFactors = new List<DamageFactor>();
            if (rarity.damageFactors != null) s.damageFactors.AddRange(rarity.damageFactors);
            if (c.bullet != 1f) s.damageFactors.Add(new DamageFactor { damageDef = DamageDefOf.Bullet, factor = c.bullet });
            if (c.fire != 1f) { s.damageFactors.Add(new DamageFactor { damageDef = DamageDefOf.Flame, factor = c.fire }); s.damageFactors.Add(new DamageFactor { damageDef = DamageDefOf.Burn, factor = c.fire }); }
            stages[key] = s;
            return s;
        }

        static void Factor(HediffStage s, StatDef stat, float f)
        {
            if (f == 1f || stat == null) return;
            for (int i = 0; i < s.statFactors.Count; i++) if (s.statFactors[i].stat == stat) { s.statFactors[i].value *= f; return; }
            s.statFactors.Add(new StatModifier { stat = stat, value = f });
        }

        static void Offset(HediffStage s, StatDef stat, float f)
        {
            if (f == 0f || stat == null) return;
            for (int i = 0; i < s.statOffsets.Count; i++) if (s.statOffsets[i].stat == stat) { s.statOffsets[i].value += f; return; }
            s.statOffsets.Add(new StatModifier { stat = stat, value = f });
        }

        // ---- behaviour

        static bool busy;       // a counterpart's own harm (spines, a burning bite) does not set off another

        static bool Melee(DamageInfo d, Pawn by, Pawn victim)
        {
            return d.Def != null && !d.Def.isRanged && !d.Def.isExplosive && by != null && by.Spawned && victim.Spawned && by.Map == victim.Map && by.Position.InHorDistOf(victim.Position, 2.1f);
        }

        // A creature with a counterpart has been hurt.
        public static void OnHurt(Pawn victim, int look, DamageInfo d)
        {
            Counterpart c = Get(look);
            if (c == null || busy || victim == null || victim.Dead || !victim.Spawned) return;
            Pawn by = d.Instigator as Pawn;
            if (by == null || by == victim) return;
            busy = true;
            try
            {
                bool melee = Melee(d, by, victim);
                if ((c.flags & Shocking) != 0 && melee && by.stances != null && by.stances.stunner != null)
                {
                    by.stances.stunner.StunFor(120, victim, false, true);
                    FleckMaker.ThrowMicroSparks(by.DrawPos, by.Map);
                }
                if ((c.flags & Spined) != 0 && melee && !by.Dead)
                    by.TakeDamage(new DamageInfo(DamageDefOf.Stab, 4f, 0.2f, -1f, victim));
                if (victim.Dead || victim.Downed) return;
                MentalStateHandler mh = victim.mindState == null ? null : victim.mindState.mentalStateHandler;
                if ((c.flags & (Skittish | Docile)) != 0)
                {
                    if (victim.InMentalState && victim.MentalStateDef == MentalStateDefOf.Manhunter) victim.MentalState.RecoverFromState();
                    if ((c.flags & Skittish) != 0) Flee(victim, by);
                }
                else if ((c.flags & Ferocious) != 0 && mh != null && !victim.InMentalState && Rand.Chance(0.7f))
                    mh.TryStartMentalState(MentalStateDefOf.Manhunter, null, true);
                if ((c.flags & Leader) != 0)
                {
                    int came = 0;
                    IReadOnlyList<Pawn> all = victim.Map.mapPawns.AllPawnsSpawned;
                    for (int i = 0; i < all.Count; i++)
                    {
                        Pawn k = all[i];
                        if (k == victim || k.def != victim.def || k.Dead || k.Downed || k.InMentalState || k.Faction != victim.Faction) continue;
                        if (!k.Position.InHorDistOf(victim.Position, 18f) || k.mindState == null) continue;
                        if (k.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.Manhunter, null, true)) came++;
                    }
                    if (came > 0) Messages.Message("The " + victim.LabelNoCount + " is hurt, and " + came + " of its kind come to its defence.", new LookTargets(victim), MessageTypeDefOf.ThreatSmall, false);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a counterpart's reaction: " + e, 81223730); }
            finally { busy = false; }
        }

        // A creature with a counterpart has hurt something.
        public static void OnHit(Pawn attacker, int look, Pawn victim, DamageInfo d)
        {
            Counterpart c = Get(look);
            if (c == null || busy || victim == null || victim.Dead || attacker == victim || !Melee(d, attacker, victim)) return;
            busy = true;
            try
            {
                if ((c.flags & Venomous) != 0) HealthUtility.AdjustSeverity(victim, HediffDefOf.ToxicBuildup, 0.06f);
                if ((c.flags & Freezing) != 0) HealthUtility.AdjustSeverity(victim, HediffDefOf.Hypothermia, 0.05f);
                if ((c.flags & Burning) != 0 && !victim.Dead) victim.TakeDamage(new DamageInfo(DamageDefOf.Burn, 4f, 0f, -1f, attacker));
                if ((c.flags & Stormy) != 0 && !victim.Dead && victim.stances != null && victim.stances.stunner != null) victim.stances.stunner.StunFor(60, attacker, false, true);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a counterpart's bite: " + e, 81223731); }
            finally { busy = false; }
        }

        // It is dying: a bloated one bursts.
        public static void OnDeath(Pawn p, int look)
        {
            if (!Has(look, Volatile) || p == null || !p.Spawned) return;
            try
            {
                GenExplosion.DoExplosion(p.Position, p.Map, 2.2f, DamageDefOf.Blunt, p, damAmount: 8, explosionSound: DamageDefOf.Bomb.soundExplosion, ignoredThings: new List<Thing> { p });      // Blunt has no sound of its own
                Messages.Message("The " + p.LabelNoCount + " bursts.", new LookTargets(p.Position, p.Map), MessageTypeDefOf.NeutralEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a bloated creature bursting: " + e, 81223732); }
        }

        static void Flee(Pawn p, Thing from)
        {
            if (p.jobs == null || p.Downed || from == null) return;
            if (p.CurJobDef == JobDefOf.Flee) return;
            IntVec3 to = CellFinderLoose.GetFleeDest(p, new List<Thing> { from }, 14f);
            if (to.IsValid && to != p.Position) p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Flee, to, from), JobCondition.InterruptForced);
        }

        // Every 250 ticks, from FishSwimMap.
        public static void Tick(Map map)
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            List<Pawn> ours = null;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || p.Dead || p.RaceProps == null || !p.RaceProps.Animal) continue;
                int look = FishGrade.CounterpartOf(p);
                Counterpart c = Get(look);
                if (c == null) continue;
                const int Active = Elusive | Frenzied | Regenerates | Stormy | Glows;
                if ((c.flags & Active) == 0) continue;
                try
                {
                    if ((c.flags & Regenerates) != 0)
                    {
                        List<Hediff> hs = p.health.hediffSet.hediffs;
                        bool healed = false;
                        for (int k = hs.Count - 1; k >= 0; k--)
                        {
                            Hediff_Injury inj = hs[k] as Hediff_Injury;
                            if (inj == null || inj.IsPermanent()) continue;
                            inj.Heal(2f);
                            healed = true;
                        }
                        if (healed) p.health.Notify_HediffChanged(null);
                    }
                    if (p.Downed) continue;
                    bool seen = p.Position.ShouldSpawnMotesAt(map);
                    if ((c.flags & Glows) != 0 && seen) FleckMaker.ThrowLightningGlow(p.DrawPos, map, Mathf.Clamp(p.BodySize, 0.6f, 3f));
                    if ((c.flags & (Elusive | Frenzied)) != 0)
                    {
                        if (ours == null) ours = Ours(map);
                        Pawn near = null;
                        for (int k = 0; k < ours.Count; k++)
                            if (ours[k].Position.InHorDistOf(p.Position, (c.flags & Frenzied) != 0 ? 9f : 6f)) { near = ours[k]; break; }
                        if (near != null && !p.InMentalState)
                        {
                            if ((c.flags & Frenzied) != 0) { if (Rand.Chance(0.25f)) p.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.Manhunter, null, true); }
                            else if (Rand.Chance(0.6f)) Flee(p, near);
                        }
                    }
                    if ((c.flags & Stormy) != 0 && Rand.Chance(0.12f))
                    {
                        int hit = 0;
                        for (int k = 0; k < all.Count; k++)
                        {
                            Pawn o = all[k];
                            if (o == p || o.Dead || o.def == p.def || !o.Position.InHorDistOf(p.Position, 3.2f) || o.stances == null || o.stances.stunner == null) continue;
                            o.stances.stunner.StunFor(150, p, false, true);
                            hit++;
                        }
                        if (seen) { FleckMaker.ThrowLightningGlow(p.DrawPos, map, 3.5f); FleckMaker.ThrowMicroSparks(p.DrawPos, map); }
                    }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a counterpart's ways: " + e, 81223733); }
            }
        }

        static List<Pawn> Ours(Map map)
        {
            var list = new List<Pawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p != null && !p.Dead && !p.Downed && p.Faction == Faction.OfPlayer && (p.RaceProps.Humanlike || Mover.IsVehicle(p))) list.Add(p);
            }
            return list;
        }
    }
}
