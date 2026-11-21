using Kingmaker.Blueprints;
using Kingmaker.Cheats;
using Kingmaker.DialogSystem.Blueprints;

namespace RuntimeBlueprintComparer.BP_Collector
{
    internal class CueCollector : AbstractCollector
    {
        public override void Export(ref BlueprintList bps)
        {
            Logger.Trace("---------  ExportAllCues  ---------");
            if (!m_exporter.OpenFile())
                return;

            Type cueType = typeof(BlueprintCue);
            m_exporter.Write("=========  Cue List  =========");
            foreach (var bp in bps.Entries)
            {
                if (cueType != bp.Type)
                    continue;

                var cue = ResourcesLibrary.TryGetBlueprint<BlueprintCue>(bp.Guid);
                ExportCue(cue);
            }
            m_exporter.CloseFile();
        }

        private void ExportCue(BlueprintCue cue)
        {
            if (null == cue) return;

            bool hasConditions = (null != cue.Conditions) && cue.Conditions.HasConditions;
            bool hasOnShow = (null != cue.OnShow) && cue.OnShow.HasActions;
            bool hasOnStop = (null != cue.OnStop) && cue.OnStop.HasActions;
            if (!hasOnStop && !hasOnStop)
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
        private readonly Exporter m_exporter = new("Cues.txt");
    }
}
