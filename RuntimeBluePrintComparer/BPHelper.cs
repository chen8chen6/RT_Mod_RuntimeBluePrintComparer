using Kingmaker.Cheats;

namespace RuntimeBlueprintComparer
{
    internal class BPHelper
    {
        public static void Statistic()
        {
            return;
            BlueprintList bps = Kingmaker.Cheats.Utilities.GetAllBlueprints();
            Logger.Trace($"Bp num: {bps.Entries.Count}");

            //CntByType(ref bps);
            //new PrintAllAH().Print(ref bps);
            //new PrintAllFlags().Print(ref bps);
            //new PrintAllEtudes().Print(ref bps);    //TODO: 不需要传入bps
            //new PrintAllScriptZones().Print(ref bps);

        }

        private static void CntByType(ref BlueprintList bps)
        {
            Logger.Trace("---------  CntByType  ---------");
            var typeCal = new Dictionary<Type, int>();
            foreach (var bp in bps.Entries)
            {
                if (typeCal.ContainsKey(bp.Type))
                    ++typeCal[bp.Type];
                else
                    typeCal[bp.Type] = 1;
            }
            foreach (var pair in typeCal)
                Logger.Trace($"{pair.Value}".PadRight(10) + $": {pair.Key}");
        }
    }
}
