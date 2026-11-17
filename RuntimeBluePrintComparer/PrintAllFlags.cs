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
            Logger.Trace("---------  CacheFlags  ---------");
            var bps = Kingmaker.Cheats.Utilities.GetAllBlueprints();
            CacheFlags(ref bps);
        }

        public void PrintDiff()
        {
            Logger.Trace("---------  PrintDiff  ---------");
            var bps = Kingmaker.Cheats.Utilities.GetAllBlueprints();
            PrintDiff(ref bps);
        }

        //Example: DontTouchThisAchievement_Flag: ( Locked ) = 0       : a8f6441c52b546ad9b2600aeae9aa8a5
        private static void PrintFlag(BlueprintUnlockableFlag flag)
        {
            if (null == flag) return;

            var md = new FlagModel(flag);
            int nameLen = md.AssetName.Length;
            string paddpedName = md.AssetName.PadRight(64);
            if (32 < nameLen && nameLen <= 48)
                paddpedName = paddpedName.Substring(0, 48);
            else if (nameLen <= 32)
                paddpedName = paddpedName.Substring(0, 32);
            string desc = $"{paddpedName}: {md.StrIsLocked()} = {md.Val,-4}: {md.Guid}";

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
