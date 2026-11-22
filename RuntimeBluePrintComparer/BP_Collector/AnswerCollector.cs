using Kingmaker.Blueprints;
using Kingmaker.Cheats;
using Kingmaker.Designers.EventConditionActionSystem.Actions;
using Kingmaker.DialogSystem;
using Kingmaker.DialogSystem.Blueprints;
using Kingmaker.ElementsSystem;
using System.Data;
using System.Security.Cryptography;
using UnityEngine.ProBuilder.Shapes;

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
            try { 
            foreach (var bp in bps.Entries)
            {
                if (ansType != bp.Type)
                    continue;
                var ans = ResourcesLibrary.TryGetBlueprint<BlueprintAnswer>(bp.Guid);
            Logger.Trace($"{ans.AssetGuid}");
                ExportAns(ans);
                }
            }
            catch (Exception e)
            {
                Logger.Error($"----- {this.GetType().Name}{EndLine}: {e}");
            }

            Logger.Trace("close file");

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

            bool hasShowCondition = HasShowCondition(ans);
            bool hasSelectCondition = HasSelectionCondition(ans);
            bool hasActions = HasActions(ans);
            bool hasNextCue = HasNextCue(ans);

            if (!hasActions && !hasNextCue)
                return;

            string showCondition = "";
            string selectCondition = "";
            string actionsOnSelect = "";
            string cueActions = cueAct(ans.NextCue);
            bool hasCueActions = !string.IsNullOrEmpty(cueActions);

            //Answers without actions no need to export
            if (!hasActions && !hasCueActions)
                return;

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
            if (hasCueActions)
                desc += $"{EndLine}{Indent}ChildCueActions:{cueActions}";

            //Export to file
            m_exporter.Write(desc);
        }

        private static string cueAct(CueSelection cues)
        {
            if (null == cues)
                return "";

            return DescActions(cues.Cues);
        }

        private static string DescActions(List<BlueprintCueBaseReference> cueList)
        {
            if (null == cueList || cueList.Count < 1) return "";

            string desc = "";
            foreach (var cueBaseRef in cueList)
            {
                var cueBase = cueBaseRef?.Get();
                if (null == cueBase) continue;

                if (cueBase is BlueprintCue cue)
                {
                    desc += DescActions(cue);
                }
                else if (cueBase is BlueprintCueSequence seq)
                {
                    desc += DescActions(seq?.Cues);
                }
                else if (cueBase is BlueprintBookPage page)
                {
                    desc += DescActions(page?.Cues);
                }
                else
                {  //if (debug) print specific unknown type
                }
            }
            return desc;
        }

        private static string DescActions(BlueprintCue cue)
        {
            if (null == cue) return null;

            string desc = "";
            if (null != cue.OnShow) desc += Desc.ActionList(cue.OnShow);
            if (null != cue.OnStop) desc += Desc.ActionList(cue.OnStop);

            bool hasContinue = (null != cue.Continue) && (null != cue.Continue.Cues) && (cue.Continue.Cues.Count > 1);
            if (hasContinue)
                desc += cueAct(cue.Continue);

            return desc;
        }

        private const int ANS_MAXLEN = 128;
        private readonly Exporter m_exporter = new("Answers.txt");

        private static bool HasShowCondition(BlueprintAnswer ans){ return (null != ans.ShowConditions) && ans.ShowConditions.HasConditions; }
        private static bool HasSelectionCondition(BlueprintAnswer ans) { return (null != ans.SelectConditions) && ans.SelectConditions.HasConditions; }
        private static bool HasActions(BlueprintAnswer ans) { return (null != ans.OnSelect) && ans.OnSelect.HasActions; }
        private static bool HasNextCue(BlueprintAnswer ans) { return (null != ans.NextCue) && (null != ans.NextCue.Cues) && (ans.NextCue.Cues.Count > 0); }
    }
}
