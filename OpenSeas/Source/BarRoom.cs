// THE SUSHI BAR ROOM: whatever room has a sushi bar in it is a sushi bar (RoomRoleDef OS_SushiBarRoom in
// Defs/Cooking.xml), above a dining room or anything else it might be. How it is to sit in is judged in every
// review (Building_SushiBar.RoomStars). C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public class RoomRoleWorker_SushiBar : RoomRoleWorker
    {
        public override float GetScore(Room room)
        {
            List<Thing> things = room.ContainedAndAdjacentThings;
            for (int i = 0; i < things.Count; i++)
            {
                Building_SushiBar bar = things[i] as Building_SushiBar;
                if (bar != null && bar.Spawned && (bar.InteractionCell.GetRoom(bar.Map) == room || bar.Position.GetRoom(bar.Map) == room)) return 100000f;
            }
            return 0f;
        }
    }
}
