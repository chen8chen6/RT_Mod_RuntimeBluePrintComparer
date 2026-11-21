using Kingmaker.Designers.EventConditionActionSystem.Actions;
using Kingmaker.Designers.EventConditionActionSystem.Conditions;
using Kingmaker.ElementsSystem;
using Kingmaker.Localization;

namespace RuntimeBlueprintComparer.BP_Collector
{
    internal class Desc
    {
        public const string EndLine = "\n";

        public static string Indent { get; private set; } = "";
        public static void IncreseIndent() { Indent += "".PadLeft(2); }
        public static void DecreseIndent() { Indent = Indent.Substring(0, Indent.Length - 2); }

        public static string GetRawText(ref LocalizedString lcStr)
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
            return t.Name;
            //string res = t.ToString();
            //int idxLastComma = res.LastIndexOf('.');
            //return -1 == idxLastComma ? res : res.Substring(idxLastComma + 1);
        }

        public class KM_GameAction
        {
            public static string Get(ref GameAction act)
            {
                if (null == act) return "Null GameAction";

                string desc = "";
                if (act is Conditional)
                {
                    var conditional = act as Conditional;
                    desc = ConditionalDesc(ref conditional);
                }
                else if (act is ShowBark)
                {
                    var showBark = act as ShowBark;
                    desc = ShowBarkDesc(ref showBark);
                }
                else if (act is RunActionHolder)
                {
                    var runAh = act as RunActionHolder;
                    desc = RunActionHolderDesc(ref runAh);
                }
                else if (act is ShowMessageBox)
                {
                    var showMsgBox = act as ShowMessageBox;
                    desc = ShowMessageBoxDesc(ref showMsgBox);
                }
                else
                {
                    desc = act.GetCaption();
                }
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
            private static string ConditionalDesc(ref Conditional conditional)
            {

                if (null == conditional) return "Null Conditional";

                //checker
                string checker = ConditionsChecker(ref conditional.ConditionsChecker);

                IncreseIndent();
                //if True
                string ifTrue = (null != conditional.IfTrue && conditional.IfTrue.HasActions)
                    ? $"{Indent}ifTrue:{EndLine}{ActionList(ref conditional.IfTrue)}"
                    : $"{Indent}ifTrue: Do Nothing";

                //if false
                string ifFalse = (null != conditional.IfFalse && conditional.IfFalse.HasActions)
                    ? $"{Indent}ifFalse:{EndLine}{ActionList(ref conditional.IfFalse)}"
                    : "";
                DecreseIndent();

                return $"{checker},"
                    + $"{EndLine}{ifTrue}"
                    + $"{(string.IsNullOrEmpty(ifFalse) ? "" : EndLine)}{ifFalse}";
            }

            private static string ShowBarkDesc(ref ShowBark showBark)
            {
                if (null == showBark) return "Null ShowBark";

                //Call GetText() will cause null exception, since {name} can not be processed before savedata loaded.
                var barkTxt = showBark.WhatToBark;
                return $"{showBark.GetCaption()} with \"{GetRawText(ref barkTxt)}\"";
            }

            private static string RunActionHolderDesc(ref RunActionHolder runAh)
            {
                if (null == runAh) return "Null RunActionHolder";

                var ah = runAh.Holder?.Get();
                return $"Run Action Holder ({(null == ah ? "Null" : ah.name)})";
            }

            private static string ShowMessageBoxDesc(ref ShowMessageBox showMsgBox)
            {
                if (null == showMsgBox) return "Null ShowMessageBox";

                var msgTxt = showMsgBox.Text;
                var desc = $"{showMsgBox.GetCaption()} \"{GetRawText(ref msgTxt)}\"";

                var ActOnClose = showMsgBox.OnClose;
                if (null != ActOnClose && ActOnClose.HasActions)
                {
                    IncreseIndent();
                    desc += $"{EndLine}{Indent}OnClose:{EndLine}{ActionList(ref ActOnClose)}";
                    DecreseIndent();
                }

                return desc;
            }
        }
        public class KM_Condition
        {
            public static string Get(ref Condition condition)
            {
                if (null == condition) return "Null Condition";

                string desc = "";
                if (condition is OrAndLogic)
                {
                    var logic = condition as OrAndLogic;
                    desc = OrAndLogicDesc(ref logic);
                }
                else if (condition is EqualTo)
                {
                    var eq = condition as EqualTo;
                    desc = eq.GetCaption().Replace("Сравнивает два числа на равенство, например:\n", "");
                }
                else
                {
                    desc = condition.GetCaption();
                }

                return desc;
            }

            private static string OrAndLogicDesc(ref OrAndLogic obj)
            {
                if (null == obj) return "Null OrAndLogic";
                return ConditionsChecker(ref obj.ConditionsChecker);
            }

        }

        /**
         * Example:
         * 0: (CompleteEtude) Complete etude (7RoundsTrigger)
         * 1: (IncrementFlagValue) Increment unlocked flag value (ColumnsActive)(-1)
         **/
        public static string ActionList(ref ActionList al)
        {
            if (null == al) return "Null ActionList";

            string desc = "";
            int i = 0;
            IncreseIndent();
            foreach (GameAction? act in al.Actions)
            {
                //TODO: always endline inside, not ouside, this func
                GameAction act2 = act;
                desc += $"{(0 == i ? "" : EndLine)}{Indent}{i++}: ({act.GetType().Name}) {Desc.KM_GameAction.Get(ref act2)}";
            }
            DecreseIndent();
            return desc;
        }

        public static string ConditionsChecker(ref ConditionsChecker checker)
        {
            if (null == checker) return "Null Checker";

            if (!checker.HasConditions) return "Awlays True";

            string oper = (Operation.And == checker.Operation) ? " and " : " or ";
            string desc = "";
            foreach (var c in checker.Conditions)
            {
                var c2 = c;
                desc += $"{(string.IsNullOrEmpty(desc) ? "Check " : oper)}({Desc.KM_Condition.Get(ref c2)})";
            }
            return desc;
        }
    }


}
