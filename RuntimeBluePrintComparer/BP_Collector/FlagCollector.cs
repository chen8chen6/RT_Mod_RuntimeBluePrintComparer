using Kingmaker.Blueprints;
using Kingmaker.Cheats;

namespace RuntimeBlueprintComparer.BP_Collector
{
    internal class FlagCollector : AbstractCollector
    {
        public override void Export(ref BlueprintList bps)
        {
            Logger.Trace("---------  ExportAllFlags  ---------");
            if (!m_exporter.OpenFile())
                return;

            Type flagType = typeof(BlueprintUnlockableFlag);
            m_exporter.Write("=========  Flag List  =========");
            foreach (var bp in bps.Entries)
            {
                if (flagType != bp.Type)
                    continue;

                var flag = ResourcesLibrary.TryGetBlueprint<BlueprintUnlockableFlag>(bp.Guid);
                ExportFlag(flag);
            }
            m_exporter.CloseFile();
        }

        public void CacheFlags(ref BlueprintList bps)
        {
            Logger.Trace("---------  Cache Flags  ---------");
            m_cache = Snapshot(ref bps);
        }

        public string Diff(ref BlueprintList bps)
        {
            Logger.Trace("---------  Diff Flags  ---------");
            if (null == m_cache)
                return "Please Cache flags before comparing them";

            string res = "";
            var cache = Snapshot(ref bps);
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
                if (before.IsLocked == after.IsLocked
                    && before.Val == after.Val)
                    continue;

                //print diff
                string strName = PadStr(after.AssetName);

                string? strLockChanged = (before.IsLocked != after.IsLocked)
                    ? $" {before.StrLockSt()} -> {after.StrLockSt()}"
                    : null;

                string? strValChanged = (before.Val != after.Val)
                    ? $" {before.Val} -> {after.Val}"
                    : null;

                res += $"{EndLine}{guid}  {strName}: {strLockChanged} {strValChanged}";
                //Logger.Trace(diffDesc);
            }
            return string.IsNullOrEmpty(res) ? "No flag changed since last cached" : res;
        }

        //Example: DontTouchThisAchievement_Flag: ( Locked ) = 0       : a8f6441c52b546ad9b2600aeae9aa8a5
        private void ExportFlag(BlueprintUnlockableFlag flag)
        {
            if (null == flag) return;

            var md = new FlagModel(flag);
            string desc = $"{EndLine}{PadStr(md.AssetName)}: {md.StrLockSt()} = {md.Val,-4}: {md.Guid}";

            //Export to file
            m_exporter.Write(desc);
        }

        private static Dictionary<string, FlagModel> Snapshot(ref BlueprintList bps)
        {
            var cache = new Dictionary<string, FlagModel>();
            Type flagType = typeof(BlueprintUnlockableFlag);
            foreach (var bp in bps.Entries)
            {
                if (flagType != bp.Type) continue;

                var flag = ResourcesLibrary.TryGetBlueprint<BlueprintUnlockableFlag>(bp.Guid);
                if (null == flag) continue;

                cache[flag.AssetGuid] = new FlagModel(flag);
            }
            return cache;
        }

        private struct FlagModel
        {
            public string AssetName;
            public string Guid;
            public bool IsLocked;
            public int Val = int.MaxValue;

            public FlagModel(BlueprintUnlockableFlag flag)
            {
                AssetName = flag.AssetName;
                Guid = flag.AssetGuid;
                IsLocked = flag.IsLocked;
                Val = flag.Value;
            }

            public string StrLockSt()
            {
                return IsLocked ? "( Locked )" : "(Unlocked)";
            }
        }

        private Exporter m_exporter = new("Flags.txt");
        private Dictionary<string, FlagModel> m_cache = null;
    }
}
