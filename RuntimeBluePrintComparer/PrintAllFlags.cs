using Kingmaker.Blueprints;
using Kingmaker.Cheats;

namespace RuntimeBlueprintComparer
{
    internal class PrintAllFlags : Printer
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
            var bps = Kingmaker.Cheats.Utilities.GetAllBlueprints();
            CacheFlags(ref bps);
        }

        public void PrintDiff()
        {
            var bps = Kingmaker.Cheats.Utilities.GetAllBlueprints();
            PrintDiff(ref bps);
        }

        //Example: InsaneAcolyte_Confession: ( Locked ) = 0       : 4d4611c4317449ff9d3f5c8d22fbccf3
        private static void PrintFlag(BlueprintUnlockableFlag flag)
        {
            if (null == flag) return;

            var md = new FlagModel(flag);
            string desc = $"{md.AssetName,64}: {md.StrIsLocked()} = {md.Val,-8}: {md.Guid}";

            Logger.Trace(desc);
        }

        private void CacheFlags(ref BlueprintList bps)
        {
            m_cache = Snapshot(ref bps);
        }

        private void PrintDiff(ref BlueprintList bps)
        {
            if (null == m_cache) return;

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
                string diffDesc = $"{after.AssetName,64}:";
                if (before.IsLocked != after.IsLocked)
                    diffDesc += $" {before.StrIsLocked()} -> {after.StrIsLocked()}";
                if (before.Val != after.Val)
                    diffDesc += $" {before.Val} -> {after.Val}";

                Logger.Trace(diffDesc);
            }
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

        struct FlagModel
        {
            public string AssetName = null;
            public string Guid = null;
            public bool IsLocked = false;
            public int Val = int.MaxValue;

            public FlagModel(BlueprintUnlockableFlag flag)
            {
                AssetName = flag.AssetName;
                Guid = flag.AssetGuid;
                IsLocked = flag.IsLocked;
                Val = flag.Value;
            }

            public string StrIsLocked()
            {
                return IsLocked ? "( Locked )" : "(Unlocked)";
            }
        }

        private Dictionary<string, FlagModel> m_cache = null;
    }
}
