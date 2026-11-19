using Kingmaker;
using Kingmaker.AreaLogic.Etudes;
using Kingmaker.Blueprints;
using Kingmaker.Cheats;
using Kingmaker.Designers.EventConditionActionSystem.Events;

namespace RuntimeBlueprintComparer.BP_Collector
{
    internal class EtudeCollector : AbstractCollector
    {
        public override void Print(ref BlueprintList bps)
        {
            Logger.Trace("---------  PrintAllEtudes  ---------");
            Type etudeType = typeof(BlueprintEtude);

            foreach (var bp in bps.Entries)
            {
                if (etudeType != bp.Type)
                    continue;

                var etude = ResourcesLibrary.TryGetBlueprint<BlueprintEtude>(bp.Guid);
                PrintEtude(etude);
            }
        }

        public void CacheEtudes()
        {
            Logger.Trace("---------  CacheEtudes  ---------");
            var bps = Kingmaker.Cheats.Utilities.GetAllBlueprints();
            m_cache = Snapshot(ref bps);
        }

        public string PrintDiff()
        {
            Logger.Trace("---------  Diff etudes  ---------");
            if (null == m_cache)
                return "Please Cache etudes before comparing them";

            var bps = Kingmaker.Cheats.Utilities.GetAllBlueprints();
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

        private static void PrintEtude(BlueprintEtude etude)
        {
            if (null == etude) return;

            var md = new EtudeModel(etude);
            string desc = $"----------  {PadStr(md.AssetName)}: ({md.StrUsage()})  ----------{EndLine}"
                + $"Guid: {etude.AssetGuid}";

            //print component
            if (null != etude.Components && etude.Components.Length > 0)
            {
                int i = 0;
                foreach (var component in etude.Components)
                {
                    IncreseIndent();
                    desc += $"{EndLine}{m_indent}{i++}: ({ShortenType(component.GetType())})";
                    if (component is EtudePlayTrigger)
                    {
                        var trig = component as EtudePlayTrigger;
                        var acts = trig?.Actions;
                        desc += $"{EndLine}{Desc.ActionListDesc(ref acts)}";
                    }
                    else
                    {
                        desc += $"{component.name}";
                    }
                    DecreseIndent();
                }
            }

            Logger.Trace(desc);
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

        Dictionary<string, EtudeModel> m_cache = null;
    }
}
