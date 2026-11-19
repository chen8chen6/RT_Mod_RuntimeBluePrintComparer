using Kingmaker.Blueprints;
using Kingmaker.Cheats;
using Kingmaker.ElementsSystem;

namespace RuntimeBlueprintComparer.BP_Collector
{
    internal class ActionsHolderCollector : AbstractCollector
    {
        public override void Print(ref BlueprintList bps)
        {
            Logger.Trace("---------  PrintAllAH  ---------");
            Type ahType = typeof(ActionsHolder);
            foreach (var bp in bps.Entries)
            {
                if (ahType != bp.Type)
                    continue;
                var ah = ResourcesLibrary.TryGetBlueprint<ActionsHolder>(bp.Guid);
                PrintAH(ref ah);
            }
        }

        private static void PrintAH(ref ActionsHolder ah)
        {
            if (null == ah) return;

            string title =
                $"----------  {ah.AssetName}  ----------{EndLine}"
                + $"Guid: {ah.AssetGuid}{EndLine}";

            string usage = ah.HasActions ? Desc.ActionListDesc(ref ah.Actions) : "No actions";

            Logger.Trace(title + usage);
        }
    }
}
