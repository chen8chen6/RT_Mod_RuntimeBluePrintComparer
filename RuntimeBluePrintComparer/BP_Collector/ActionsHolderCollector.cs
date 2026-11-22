using Kingmaker.Blueprints;
using Kingmaker.Cheats;
using Kingmaker.ElementsSystem;

namespace RuntimeBlueprintComparer.BP_Collector
{
    internal class ActionsHolderCollector(string exportFile) : AbstractCollector(typeof(ActionsHolder), exportFile)
    {
        protected override void Export(BlueprintList.Entry bp)
        {
            var ah = ResourcesLibrary.TryGetBlueprint<ActionsHolder>(bp.Guid);
            ExportAH(ref ah);
        }

        private void ExportAH(ref ActionsHolder ah)
        {
            if (null == ah) return;

            string title =
                $"{EndLine}{EndLine}----------  {PadStr(ah.AssetName)}  ----------{EndLine}"
                + $"Guid: {ah.AssetGuid}";

            string usage = ah.HasActions ? Desc.ActionList(ah.Actions) : $"{EndLine}No actions";

            string desc = title + usage;

            //Export to file
            m_exporter.Write(desc);
        }
    }
}
