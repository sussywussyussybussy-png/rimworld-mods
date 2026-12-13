// A CARD FOR THE JAR (13 Dec, backlog 333). Every diner a bar serves a leviathan moriawase is remembered by the bar
// (boardEaters, saved, the last BoardEatersKept of them), since their name went on the board's stick card in the cook's
// hand. When the jar of stick cards stands on the festival stall (PitLeviathanDishes.JarAtFestival), a visitor on the map
// who once ate a board there may find their own name on a card (FindChance each, FindMost a night), and comes in to the
// bar to eat again: the next plate they are served there within FoundTicks (PitLeviathanDishes.FoundName) has a seat
// kept for them and FoundStars more, the review saying so. ErrorOnce 81241202, 81241203. Not tested in the game. C# 5.
using System.Collections.Generic;
using Verse;

namespace OpenSeas
{
    public partial class Building_SushiBar
    {
        public List<Pawn> boardEaters = new List<Pawn>();     // A CARD FOR THE JAR (backlog 333)
    }
}
