using Kingmaker.AreaLogic.Etudes;
using Kingmaker.Blueprints;
using Kingmaker.Designers.EventConditionActionSystem.Actions;
using Kingmaker.Designers.EventConditionActionSystem.Conditions;
using Kingmaker.Designers.EventConditionActionSystem.Events;
using Kingmaker.ElementsSystem;
using Kingmaker.Localization;
using Kingmaker.UnitLogic.FactLogic;
using System.Security.Cryptography;

namespace RuntimeBlueprintComparer.BP_Collector
{
    internal class Desc
    {
        public const string EndLine = "\n";

        public static string Indent { get; private set; } = "";
        public static void IncreseIndent() { Indent += "".PadLeft(2); }
        public static void DecreseIndent() { Indent = Indent.Substring(0, Indent.Length - 2); }

        public static string GetRawText(LocalizedString lcStr)
        {
            if (null == lcStr) return "Null LocalizedString";
            //if (string.IsNullOrEmpty(lcStr.m_Key)) return "Invalid LocalizedString Key";

            //LoadImpl() returns "[unknown key: " + key + "]" when failed
            if (!lcStr.LoadImpl(out string txt))
            {
                //Try lscStr.Shared
                var sharedStr = lcStr.Shared?.String;
                if (null != sharedStr && !string.IsNullOrEmpty(sharedStr.m_Key))
                    sharedStr.LoadImpl(out txt);
            }
            return txt.Replace("\n", "\\n");
        }

        public static string PadStr(string str)
        {
            string txt = str.PadRight(64);
            if (str.Length <= 32)
                txt = txt.Substring(0, 32);
            else if (32 < str.Length && str.Length <= 48)
                txt = txt.Substring(0, 48);

            return txt;
        }

        public static string ShortenType(Type t)
        {
            return t?.Name;
            //string res = t.ToString();
            //int idxLastComma = res.LastIndexOf('.');
            //return -1 == idxLastComma ? res : res.Substring(idxLastComma + 1);
        }

        public class KM_GameAction
        {
            public static string Get(GameAction act)
            {
                if (null == act) return "Null GameAction";

                string desc = "";
                if (act is Conditional)
                    desc = ConditionalDesc(act as Conditional);
                else if (act is ShowBark)
                    desc = ShowBarkDesc(act as ShowBark);
                else if (act is RunActionHolder)
                    desc = RunActionHolderDesc(act as RunActionHolder);
                else if (act is ShowMessageBox)
                    desc = ShowMessageBoxDesc(act as ShowMessageBox);
                else
                    desc = GetCaption(act);

                return desc;
            }

            /**
             * Example: 
             *   Check (HasBuff: CrippledArm), 
             *     ifTrue:
             *       0: (RemoveBuff: CrippledArm)
             *     ifFalse:
             *       0: (AddBuff: CrippledArm)
             *       1: (AddBuff: CrippledLeg)
             **/
            private static string ConditionalDesc(Conditional conditional)
            {

                if (null == conditional) return "Null Conditional";

                //checker
                string checker = ConditionsChecker(conditional.ConditionsChecker);

                IncreseIndent();
                //if True
                string ifTrue = (null != conditional.IfTrue && conditional.IfTrue.HasActions)
                    ? $"{Indent}ifTrue:{ActionList(conditional.IfTrue)}"
                    : $"{Indent}ifTrue: Do Nothing";

                //if false
                string ifFalse = (null != conditional.IfFalse && conditional.IfFalse.HasActions)
                    ? $"{Indent}ifFalse:{ActionList(conditional.IfFalse)}"
                    : "";
                DecreseIndent();

                return $"{checker},"
                    + $"{EndLine}{ifTrue}"
                    + $"{(string.IsNullOrEmpty(ifFalse) ? "" : EndLine)}{ifFalse}";
            }

            private static string ShowBarkDesc(ShowBark showBark)
            {
                if (null == showBark) return "Null ShowBark";

                //Call GetText() will cause null exception, since {name} can not be processed before savedata loaded.
                return $"{GetCaption(showBark)} with \"{GetRawText(showBark.WhatToBark)}\"";
            }

            private static string RunActionHolderDesc(RunActionHolder runAh)
            {
                if (null == runAh) return "Null RunActionHolder";

                var ah = runAh.Holder?.Get();
                return $"Run Action Holder ({(null == ah ? "Null" : ah.name)})";
            }

            private static string ShowMessageBoxDesc(ShowMessageBox showMsgBox)
            {
                if (null == showMsgBox) return "Null ShowMessageBox";

                var desc = $"{GetCaption(showMsgBox)} \"{GetRawText(showMsgBox.Text)}\"";

                var ActOnClose = showMsgBox.OnClose;
                if (null != ActOnClose && ActOnClose.HasActions)
                {
                    IncreseIndent();
                    desc += $"{EndLine}{Indent}OnClose:{ActionList(ActOnClose)}";
                    DecreseIndent();
                }

                return desc;
            }

            private static string GetCaption(GameAction act)
            {
                //e.g. For FW_True_Governor_Rejected(Guid: 214a74803ace4fba9646028e17a63a0f), its command - ControllableActionAnimatorSetState.GetCaption() causes a NullReferenceException
                string desc = "(Get Caption Failed!)";
                try
                {
                    desc = act.GetCaption();
                }
                catch (Exception e)
                {
                    Logger.Error($"Get Caption Failed: {e}");
                }
                return desc;
            }
        }

        public class KM_Condition
        {
            public static string Get(Condition condition)
            {
                if (null == condition) return "Null Condition";

                string desc = "";
                if (condition is OrAndLogic)
                    desc = OrAndLogicDesc(condition as OrAndLogic);
                else if (condition is EqualTo)
                    desc = condition.GetCaption().Replace("Сравнивает два числа на равенство, например:\n", "");
                else if (condition is CheckConditionsHolder)
                    desc = CheckConditionsHolder(condition as CheckConditionsHolder);
                else
                    desc = condition.GetCaption();

                return desc;
            }

            private static string OrAndLogicDesc(OrAndLogic obj)
            {
                if (null == obj) return "Null OrAndLogic";
                return ConditionsChecker(obj.ConditionsChecker);
            }

            private static string CheckConditionsHolder(CheckConditionsHolder obj)
            {
                if (null == obj) return "Null CheckConditionsHolder";

                ConditionsHolder holder = obj.ConditionsHolder?.Get();
                return ConditionsChecker(holder?.Conditions);
            }
        }

        public class KM_Component
        {
            public static string Get(BlueprintComponent component)
            {
                if (null == component) return "Null Component";

                string desc = "";
                if (component is EtudePlayTrigger)
                    desc += EtudePlayTrigger(component as EtudePlayTrigger);
                else if (component is EtudeCompleteTrigger)
                    desc += EtudeCompleteTrigger(component as EtudeCompleteTrigger);
                else if (component is PartyInventoryTrigger)
                    desc += PartyInventoryTrigger(component as PartyInventoryTrigger);
                else if (component is EtudeTriggerActionInWarpDelayed)
                    desc += EtudeTriggerActionInWarpDelayed(component as EtudeTriggerActionInWarpDelayed);
                else if (component is EtudeBracketUnlockableFlagTrigger)
                    desc += EtudeBracketUnlockableFlagTrigger(component as EtudeBracketUnlockableFlagTrigger);
                else if (component is DeactivateTrigger deactiveTrig)
                    desc += DeactivateTrigger(component as DeactivateTrigger);
                else
                    desc += $"{component.name}";

                return desc;
            }

            private static string EtudePlayTrigger(EtudePlayTrigger trig)
            {
                if (null == trig) return "Null EtudePlayTrigger";

                string desc = "";
                if (null != trig?.Conditions && trig.Conditions.HasConditions)
                    desc += $": {Desc.ConditionsChecker(trig?.Conditions)}";
                desc += $"{Desc.ActionList(trig?.Actions)}";

                return desc;
            }

            private static string EtudeCompleteTrigger(EtudeCompleteTrigger trig)
            {
                return null == trig
                    ? "Null EtudeCompleteTrigger"
                    : $"{Desc.ActionList(trig?.Actions)}";
            }

            private static string PartyInventoryTrigger(PartyInventoryTrigger trig)
            {
                if (null == trig) return "Null PartyInventoryTrigger";

                string onAdd = "";
                string onRemove = "";
                string itemName = trig.Item?.ToString();

                IncreseIndent();
                if (null != trig.OnAddActions && trig.OnAddActions.HasActions)  //TODO: BPHelper.HasEnoughActions()
                    onAdd = $"{EndLine}{Indent}OnAdd:{Desc.ActionList(trig.OnAddActions)}";

                if (null != trig.OnRemoveActions && trig.OnRemoveActions.HasActions)
                    onRemove = $"{EndLine}{Indent}OnRemove:{Desc.ActionList(trig.OnRemoveActions)}";
                DecreseIndent();

                return $" For item: {itemName}{onAdd}{onRemove}";
            }

            private static string EtudeTriggerActionInWarpDelayed(EtudeTriggerActionInWarpDelayed trig)
            {
                if (null == trig) return "Null EtudeTriggerActionInWarpDelayed";

                string desc = "";
                IncreseIndent();
                desc += $"{EndLine}{Indent}Time to start: {trig.TimeToStart}";
                desc += $"{EndLine}{Indent}Trigger Type: {trig.TriggerType}";
                desc += $"{EndLine}{Indent}{Desc.ActionList(trig.ActionList)}";
                DecreseIndent();
                return desc;
            }

            private static string EtudeBracketUnlockableFlagTrigger(EtudeBracketUnlockableFlagTrigger trig)
            {
                if (null == trig) return "Null EtudeBracketUnlockableFlagTrigger";

                string desc = "";
                IncreseIndent();

                string flagName = trig.m_Flag.NameSafe();
                desc += $" For Flag: {flagName}";

                if (null != trig?.OnUnlocked && trig.OnUnlocked.HasActions)
                    desc += $"{EndLine}{Indent}OnUnlocked:{Desc.ActionList(trig.OnUnlocked)}";
                if (null != trig?.OnLocked && trig.OnLocked.HasActions)
                    desc += $"{EndLine}{Indent}OnLocked:{Desc.ActionList(trig.OnLocked)}";
                if (null != trig?.OnChanged && trig.OnChanged.HasActions)
                    desc += $"{EndLine}{Indent}OnChanged:{Desc.ActionList(trig.OnChanged)}";

                DecreseIndent();
                return desc;
            }

            private static string DeactivateTrigger(DeactivateTrigger trig)
            {
                if (null == trig) return "Null DeactivateTrigger";

                string desc = "";
                if (null != trig?.Conditions && trig.Conditions.HasConditions)
                    desc += $": {Desc.ConditionsChecker(trig?.Conditions)}";
                desc += $"{Desc.ActionList(trig?.Actions)}";
                return desc;
            }
        }

        /**
         * Example:
         * 0: (CompleteEtude) Complete etude (7RoundsTrigger)
         * 1: (IncrementFlagValue) Increment unlocked flag value (ColumnsActive)(-1)
         **/
        public static string ActionList(ActionList al)
        {
            if (null == al) return "Null ActionList";

            string desc = "";
            int i = 0;
            IncreseIndent();
            foreach (GameAction? act in al.Actions)
            {
                desc += $"{EndLine}{Indent}{i++}: ({ShortenType(act?.GetType())}) {Desc.KM_GameAction.Get(act)}";
            }
            DecreseIndent();
            return desc;
        }

        public static string ConditionsChecker(ConditionsChecker checker)
        {
            if (null == checker) return "Null Checker";

            if (!checker.HasConditions) return "Awlays True";

            string oper = (Operation.And == checker.Operation) ? " and " : " or ";
            string desc = "";
            foreach (var c in checker.Conditions)
            {
                desc += $"{(string.IsNullOrEmpty(desc) ? "Check " : oper)}({Desc.KM_Condition.Get(c)})";
            }
            return desc;
        }
    }


}
