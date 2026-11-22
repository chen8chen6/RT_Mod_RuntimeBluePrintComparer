using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Area;
using Kingmaker.Cheats;

namespace RuntimeBlueprintComparer.BP_Collector
{
    internal class ScriptZoneCollector(string exportFile) : AbstractCollector(typeof(BlueprintScriptZone), exportFile)
    {
        protected override void Export(BlueprintList.Entry bp)
        {
            var sz = ResourcesLibrary.TryGetBlueprint<BlueprintScriptZone>(bp.Guid);
            ExportSZ(sz);
        }

        private void ExportSZ(BlueprintScriptZone sz)
        {
            if (null == sz) return;

            string desc = $"{EndLine}{EndLine}----------  {PadStr(sz.AssetName)}  ----------{EndLine}"
                + $"Guid: {sz.AssetGuid}";

            //TriggerConditions
            IncreseIndent();
            var checker = sz.TriggerConditions;
            if (null != checker && checker.HasConditions)
                desc += $"{EndLine}{Indent}TriggerConditions: {Desc.ConditionsChecker(checker)}";

            //EnterActions
            var onEnter = sz.EnterActions;
            if (null != onEnter && onEnter.HasActions)
                desc += $"{EndLine}{Indent}EnterActions:{Desc.ActionList(onEnter)}";

            //ExitActions
            var onExit = sz.ExitActions;
            if (null != onExit && onExit.HasActions)
                desc += $"{EndLine}{Indent}ExitActions:{Desc.ActionList(onExit)}";
            DecreseIndent();

            //Export to file
            m_exporter.Write(desc);
        }
    }
}
