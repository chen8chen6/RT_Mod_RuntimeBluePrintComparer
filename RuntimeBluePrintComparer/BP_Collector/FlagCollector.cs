using Kingmaker.Blueprints;
using Kingmaker.Cheats;

namespace RuntimeBlueprintComparer.BP_Collector
{
    internal class FlagCollector : AbstractCollector
    {
        public override void Print(ref BlueprintList bps)
        {
            Logger.Trace("---------  PrintAllFlags  ---------");
            Type flagType = typeof(BlueprintUnlockableFlag);

            foreach (var bp in bps.Entries)
            {
                if (flagType != bp.Type)
                    continue;

                var flag = ResourcesLibrary.TryGetBlueprint<BlueprintUnlockableFlag>(bp.Guid);
                PrintFlag(flag);
            }
        }

        public void CacheFlags()
        {
            Logger.Trace("---------  CacheFlags  ---------");
            var bps = Kingmaker.Cheats.Utilities.GetAllBlueprints();
            CacheFlags(ref bps);
        }

        public string PrintDiff()
        {
            Logger.Trace("---------  Diff Flags  ---------");
            var bps = Kingmaker.Cheats.Utilities.GetAllBlueprints();
            return PrintDiff(ref bps);
        }

        //Example: DontTouchThisAchievement_Flag: ( Locked ) = 0       : a8f6441c52b546ad9b2600aeae9aa8a5
        private static void PrintFlag(BlueprintUnlockableFlag flag)
        {
            if (null == flag) return;

            var md = new FlagModel(flag);
            string desc = $"{PadStr(md.AssetName)}: {md.StrLockSt()} = {md.Val,-4}: {md.Guid}";

            Logger.Trace(desc);
        }

        private void CacheFlags(ref BlueprintList bps)
        {
            m_cache = Snapshot(ref bps);
        }

        private string PrintDiff(ref BlueprintList bps)
        {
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

        private Dictionary<string, FlagModel> m_cache = null;
    }
}
