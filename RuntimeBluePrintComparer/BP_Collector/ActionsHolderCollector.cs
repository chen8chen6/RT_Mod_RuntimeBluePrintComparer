using Kingmaker.Blueprints;
using Kingmaker.Cheats;
using Kingmaker.ElementsSystem;

namespace RuntimeBlueprintComparer.BP_Collector
{
    internal class ActionsHolderCollector : AbstractCollector
    {
        public override void Export(ref BlueprintList bps)
        {
            Logger.Trace("---------  ExportAllAH  ---------");
            if (!m_exporter.OpenFile())
                return;

            Type ahType = typeof(ActionsHolder);
            m_exporter.Write("=========  ActionsHolder List  =========");
            foreach (var bp in bps.Entries)
            {
                if (ahType != bp.Type)
                    continue;
                var ah = ResourcesLibrary.TryGetBlueprint<ActionsHolder>(bp.Guid);
                ExportAH(ref ah);
            }
            m_exporter.CloseFile();
        }

        private void ExportAH(ref ActionsHolder ah)
        {
            if (null == ah) return;

            string title =
                $"{EndLine}{EndLine}----------  {PadStr(ah.AssetName)}  ----------{EndLine}"
                + $"Guid: {ah.AssetGuid}{EndLine}";

            string usage = ah.HasActions ? Desc.ActionList(ref ah.Actions) : "No actions";

            string desc = title + usage;

            //Export to file
            m_exporter.Write(desc);
        }

        private readonly Exporter m_exporter = new("ActionsHolders.txt");
    }
}
