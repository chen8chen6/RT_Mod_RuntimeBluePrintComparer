using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Area;
using Kingmaker.Cheats;

namespace RuntimeBlueprintComparer.BP_Collector
{
    internal class ScriptZoneCollector : AbstractCollector
    {
        public override void Print(ref BlueprintList bps)
        {
            Logger.Trace("---------  PrintAllScriptZones  ---------");
            Type szType = typeof(BlueprintScriptZone);

            foreach (var bp in bps.Entries)
            {
                if (szType != bp.Type)
                    continue;

                var sz = ResourcesLibrary.TryGetBlueprint<BlueprintScriptZone>(bp.Guid);
                PrintSZ(sz);
            }
        }

        private static void PrintSZ(BlueprintScriptZone sz)
        {
            if (null == sz) return;

            string desc = $"----------  {PadStr(sz.AssetName)}  ----------{EndLine}"
                + $"Guid: {sz.AssetGuid}";

            //TriggerConditions
            IncreseIndent();
            var checker = sz.TriggerConditions;
            if (null != checker && checker.HasConditions)
                desc += $"{EndLine}{m_indent}TriggerConditions:{EndLine}{Desc.ConditionCheckerDesc(ref checker)}";

            //EnterActions
            var onEnter = sz.EnterActions;
            if (null != onEnter && onEnter.HasActions)
                desc += $"{EndLine}{m_indent}EnterActions:{EndLine}{Desc.ActionListDesc(ref onEnter)}";

            //ExitActions
            var onExit = sz.ExitActions;
            if (null != onExit && onExit.HasActions)
                desc += $"{EndLine}{m_indent}ExitActions:{EndLine}{Desc.ActionListDesc(ref onExit)}";
            DecreseIndent();

            Logger.Trace(desc);
            return;
        }

    }
}
