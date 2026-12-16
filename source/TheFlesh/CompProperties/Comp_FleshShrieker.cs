using RimWorld;
using Verse;

namespace TheFlesh.CompProperties
{
    public class Comp_FleshShrieker : ThingComp
    {
        private const int AFFLICT_RADIUS = 10;
        public override void CompTick()
        {
            base.CompTick();
            if (!parent.IsHashIntervalTick(60)) return;
            Map map = parent.Map;
            if (map == null) return;
            foreach (Pawn pawn in map.mapPawns.FreeColonists)
            {
                if (!pawn.Spawned || pawn.Position.DistanceTo(parent.Position) > AFFLICT_RADIUS || pawn.needs?.mood?.thoughts?.memories == null) continue;

                pawn.needs.mood.thoughts.memories.TryGainMemory(InternalDefOf.Thought_FleshShriekerHeard);
            }
        }
    }
}
