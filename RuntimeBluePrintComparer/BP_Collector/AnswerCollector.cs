using Kingmaker.Blueprints;
using Kingmaker.Cheats;
using Kingmaker.DialogSystem.Blueprints;

namespace RuntimeBlueprintComparer.BP_Collector
{
    internal class AnswerCollector : AbstractCollector
    {
        public override void Export(ref BlueprintList bps)
        {
            Logger.Trace("---------  ExportAllAns  ---------");
            if (!m_exporter.OpenFile())
                return;

            Type ansType = typeof(BlueprintAnswer);
            m_exporter.Write("=========  Answer List  =========");
            foreach (var bp in bps.Entries)
            {
                if (ansType != bp.Type)
                    continue;
                var ans = ResourcesLibrary.TryGetBlueprint<BlueprintAnswer>(bp.Guid);
                ExportAns(ans);
            }
            m_exporter.CloseFile();
        }

        /*
         * Example:
         * ----------  Answer_0009                       ----------
         * Guid: fab6ec54481144c2928dbd339d8d2226
         * Text: A quick brown fox jump over a lazy dog.
         * ShowConditions: Check (Cue Seen (Cue_0009)) and (Not Etude HL_TrazynOfferAncestor_Yes_etude status is:   Playing;   )
         * SelectConditions: Check (Cue Seen (Cue_0009)) and (Not Etude HL_TrazynOfferAncestor_Yes_etude status is:   Playing;   )
         * OnSelected:
         *   0: (SetObjectiveStatus) Set Objective Status (Complete to Obj2_ReturnWarrant [StolenWarrant_quest])
         */
        private void ExportAns(BlueprintAnswer ans)
        {
            //Export only on ans or its cues has actions
            if (null == ans) return;

            string title =
                $"{EndLine}{EndLine}----------  {PadStr(ans.AssetName)}  ----------{EndLine}"
                + $"Guid: {ans.AssetGuid}";

            bool hasShowCondition = (null != ans.ShowConditions) && ans.ShowConditions.HasConditions;
            bool hasSelectCondition = (null != ans.SelectConditions) && ans.SelectConditions.HasConditions;
            bool hasActions = (null != ans.OnSelect) && ans.OnSelect.HasActions;

            string showCondition = "";
            string selectCondition = "";
            string actionsOnSelect = "";

            string txt = $"{EndLine}{Indent}Text: {Desc.GetRawText(ans.Text)}";
            if (txt.Length > ANS_MAXLEN)
                txt = txt.Substring(0, ANS_MAXLEN) + "...";

            if (hasShowCondition)
                showCondition = $"{EndLine}{Indent}ShowConditions: {Desc.ConditionsChecker(ans.ShowConditions)}";

            if (hasSelectCondition)
                selectCondition = $"{EndLine}{Indent}SelectConditions: {Desc.ConditionsChecker(ans.SelectConditions)}";

            if (hasActions)
                actionsOnSelect = $"{EndLine}{Indent}OnSelected:{Desc.ActionList(ans.OnSelect)}";

            string desc = $"{title}{txt}{showCondition}{selectCondition}{actionsOnSelect}";

            //Export to file
            m_exporter.Write(desc);

        }

        private const int ANS_MAXLEN = 128;
        private readonly Exporter m_exporter = new("Answers.txt");
    }
}
