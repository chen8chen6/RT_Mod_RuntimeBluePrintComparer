using Kingmaker;
using Kingmaker.AreaLogic.Etudes;
using Kingmaker.Blueprints;
using Kingmaker.Cheats;
using Kingmaker.Designers.EventConditionActionSystem.Events;

namespace RuntimeBlueprintComparer.BP_Collector
{
    internal class EtudeCollector : AbstractCollector
    {
        public override void Export(ref BlueprintList bps)
        {
            Logger.Trace("---------  ExportAllEtudes  ---------");
            if (!m_exporter.OpenFile())
                return;

            Type etudeType = typeof(BlueprintEtude);
            m_exporter.Write("=========  Etude List  =========");
            foreach (var bp in bps.Entries)
            {
                if (etudeType != bp.Type)
                    continue;

                var etude = ResourcesLibrary.TryGetBlueprint<BlueprintEtude>(bp.Guid);
                ExportEtude(etude);
            }
            m_exporter.CloseFile();
        }

        public void CacheEtudes(ref BlueprintList bps)
        {
            Logger.Trace("---------  Cache Etudes  ---------");
            m_cache = Snapshot(ref bps);
        }

        public string Diff(ref BlueprintList bps)
        {
            Logger.Trace("---------  Diff etudes  ---------");
            if (null == m_cache)
                return "Please Cache etudes before comparing them";

            var cache = Snapshot(ref bps);
            string res = "";
            foreach (var kv in cache)
            {
                string guid = kv.Key;
                if (!m_cache.ContainsKey(guid))
                {
                    //Print "a new unlockflag added"
                    continue;
                }
                var before = m_cache[guid];
                var after = kv.Value;

                //check has diff
                if (before.StrUsage() == after.StrUsage())
                    continue;

                //print diff
                res += $"{EndLine}{guid}  {PadStr(after.AssetName)}: ({before.StrUsage()}) -> ({after.StrUsage()})";
                //Logger.Trace(diffDesc);
            }
            return string.IsNullOrEmpty(res) ? "No etude changed since last cached" : res;
        }

        private void ExportEtude(BlueprintEtude etude)
        {
            //TODO: export m_startsWith, m_linkedArea, etc...
            if (null == etude) return;

            var md = new EtudeModel(etude);
            string desc = $"{EndLine}{EndLine}----------  {PadStr(md.AssetName)}: ({md.StrUsage()})  ----------{EndLine}"
                + $"Guid: {etude.AssetGuid}";

            //print component
            if (null != etude.Components && etude.Components.Length > 0)
            {
                int i = 0;
                foreach (var component in etude.Components)
                {
                    IncreseIndent();
                    desc += $"{EndLine}{Indent}{i++}: ({ShortenType(component.GetType())})";
                    if (component is EtudePlayTrigger)
                    {
                        var trig = component as EtudePlayTrigger;
                        desc += $"{Desc.ActionList(trig?.Actions)}";
                    }
                    else if (component is EtudeCompleteTrigger)
                    {
                        var trig = component as EtudeCompleteTrigger;
                        desc += $"{Desc.ActionList(trig?.Actions)}";
                    }
                    else if (component is PartyInventoryTrigger)
                    {
                        var trig = component as PartyInventoryTrigger;

                        string onAdd = "";
                        string onRemove = "";
                        string itemName = trig.Item?.ToString();

                        IncreseIndent();
                        if (null != trig.OnAddActions && trig.OnAddActions.HasActions)  //TODO: BPHelper.HasEnoughActions()
                            onAdd = $"{EndLine}{Indent}OnAdd:{Desc.ActionList(trig.OnAddActions)}";

                        if (null != trig.OnRemoveActions && trig.OnRemoveActions.HasActions)
                            onRemove = $"{EndLine}{Indent}OnRemove:{Desc.ActionList(trig.OnRemoveActions)}";
                        DecreseIndent();

                        desc += $" For item: {itemName}{onAdd}{onRemove}";
                    }
                    else if (component is EtudeTriggerActionInWarpDelayed)
                    {
                        IncreseIndent();
                        var trig = component as EtudeTriggerActionInWarpDelayed;
                        desc += $"{EndLine}{Indent}Time to start: {trig.TimeToStart}";
                        desc += $"{EndLine}{Indent}Trigger Type: {trig.TriggerType}";
                        desc += $"{EndLine}{Indent}{Desc.ActionList(trig.ActionList)}";
                        DecreseIndent();
                    }
                    else
                    {
                        desc += $"{component.name}";
                    }
                    DecreseIndent();
                }
            }

            //Export to file
            m_exporter.Write(desc);
        }

        private static Dictionary<string, EtudeModel> Snapshot(ref BlueprintList bps)
        {
            var cache = new Dictionary<string, EtudeModel>();
            Type etudeType = typeof(BlueprintEtude);
            foreach (var bp in bps.Entries)
            {
                if (etudeType != bp.Type) continue;

                var etude = ResourcesLibrary.TryGetBlueprint<BlueprintEtude>(bp.Guid);
                if (null == etude) continue;

                cache[etude.AssetGuid] = new EtudeModel(etude);
            }
            return cache;
        }

        private struct EtudeModel
        {
            public string AssetName;
            public bool IsStarted;
            public bool IsCompleted;
            public bool IsPreCompleted;

            public EtudeModel(BlueprintEtude etude)
            {
                var etudeSys = Game.Instance.Player.EtudesSystem;
                AssetName = etude.AssetName;
                IsCompleted = etudeSys.EtudeIsCompleted(etude);
                IsStarted = !etudeSys.EtudeIsNotStarted(etude);
                IsPreCompleted = etudeSys.EtudeIsPreCompleted(etude);
            }

            public readonly string StrUsage()
            {
                string desc = IsStarted ? "Started" : "Not Started";
                if (IsCompleted)
                    desc += $" | Completed";
                if (IsPreCompleted)
                    desc += $" | Precompleted";
                return desc;
            }
        }

        private readonly Exporter m_exporter = new("Etudes.txt");
        private Dictionary<string, EtudeModel> m_cache = null;
    }
}
