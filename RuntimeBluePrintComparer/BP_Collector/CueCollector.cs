using Kingmaker.Blueprints;
using Kingmaker.Cheats;
using Kingmaker.DialogSystem.Blueprints;

namespace RuntimeBlueprintComparer.BP_Collector
{
    internal class CueCollector(string exportFile) : AbstractCollector(typeof(BlueprintCue), exportFile)
    {
        protected override void Export(BlueprintList.Entry bp)
        {
            var cue = ResourcesLibrary.TryGetBlueprint<BlueprintCue>(bp.Guid);
            ExportCue(cue);
        }

        private void ExportCue(BlueprintCue cue)
        {
            if (null == cue) return;

            bool hasConditions = (null != cue.Conditions) && cue.Conditions.HasConditions;
            bool hasOnShow = (null != cue.OnShow) && cue.OnShow.HasActions;
            bool hasOnStop = (null != cue.OnStop) && cue.OnStop.HasActions;
            if (!hasOnShow && !hasOnStop)
                return;

            string title = 
                $"{EndLine}{EndLine}----------  {PadStr(cue.AssetName)}  ----------{EndLine}"
                + $"Guid: {cue.AssetGuid}";

            string conditions = "";
            string onShow = "";
            string onStop = "";
            string txt = $"{EndLine}{Indent}Text: {Desc.GetRawText(cue.Text)}";
            if (txt.Length > CUE_MAXLEN)
                txt = txt.Substring(0, CUE_MAXLEN) + "...";

            IncreseIndent();
            if (hasConditions)
                conditions = $"{EndLine}{Indent}Condition: {Desc.ConditionsChecker(cue.Conditions)}";

            if (hasOnShow)
                onShow = $"{EndLine}{Indent}OnShow: {Desc.ActionList(cue.OnShow)}";

            if (hasOnStop)
                onStop = $"{EndLine}{Indent}OnStop: {Desc.ActionList(cue.OnStop)}";
            DecreseIndent();

            string desc = $"{title}{txt}{onShow}{onStop}";
            m_exporter.Write(desc);
        }

        private const int CUE_MAXLEN = 128;
    }
}
