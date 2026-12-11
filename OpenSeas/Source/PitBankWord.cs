// BANK'S WORD ON IT (round 1229). When a colonist eats one of Bank's imagined dishes (OS_PitDish_<tier>_<creature>)
// and Bank is awake on the same map within twenty cells, Bank says something short about it (a line over Bank's head,
// by the dish's tier and the creature's name) and the eater is pleased to have had it from the cook (OS_PitBankWord,
// +3 for a day). Bank tasting Bank's own dish only frowns at it. At most once an hour. From PitFeast.Ate. C# 5.
using System;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitBankWord
    {
        public const float Reach = 20f;
        static int last = -99999;

        static readonly string[][] Lines =
        {
            null,
            new[] { "Cut right, the {0}. Leave it alone.", "That is the {0} as it is. Good.", "Eat it slowly. The {0} took a long way up.", "Nothing in the way of the {0}. Good." },
            new[] { "The {0} likes the floor it came from.", "Taste the pit's own plants with the {0}? Yes.", "Second thought on the {0}. Better than the first.", "The {0} and its neighbour. They get on." },
            new[] { "That is all the {0} can be.", "The {0}. My last word on it.", "Do not ask me for more of the {0}. That was it.", "I saw that plate in the {0} the day it came up." },
        };

        public static void Ate(Pawn p, Thing eaten)
        {
            if (p == null || eaten == null || p.Map == null || p.Faction != Faction.OfPlayer) return;
            string n = eaten.def.defName;
            if (n == null || !n.StartsWith(PitImagine.DishPrefix) || n.Length <= PitImagine.DishPrefix.Length) return;
            int tier = n[PitImagine.DishPrefix.Length] - '0';
            if (tier < 1 || tier > 3) return;
            ThingDef c = PitFeast.CreatureOf(eaten.def);
            if (c == null) return;
            PitImagine g = PitImagine.Get;
            Pawn bank = g == null ? null : g.bank;
            if (bank == null || bank.Dead || bank.Downed || !bank.Spawned || bank.Map != p.Map || !bank.Awake() || bank.InMentalState) return;
            if (!bank.Position.InHorDistOf(p.Position, Reach)) return;
            int now = Find.TickManager.TicksGame;
            if (now - last < 2500) return;
            last = now;
            if (bank == p)
            {
                MoteMaker.ThrowText(bank.DrawPos, bank.Map, Rand.Element("Hm.", "Could be better.", "Not yet.", "Close."), new Color(0.85f, 0.9f, 1f), 4f);
                return;
            }
            string line = string.Format(Lines[tier].RandomElement(), c.label);
            MoteMaker.ThrowText(bank.DrawPos, bank.Map, "Bank: " + line, new Color(0.85f, 0.9f, 1f), 5f);
            PitThoughts.Give(p, "OS_PitBankWord");
        }
    }
}
