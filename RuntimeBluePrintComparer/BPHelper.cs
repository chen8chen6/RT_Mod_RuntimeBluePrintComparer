using Kingmaker.Cheats;
using RuntimeBlueprintComparer.BP_Collector;

namespace RuntimeBlueprintComparer
{
    internal class BPHelper
    {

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

        public static void Cache()
        {
            var bps = Kingmaker.Cheats.Utilities.GetAllBlueprints();
            m_flagCollector.CacheFlags(ref bps);
            m_etudeCollector.CacheEtudes(ref bps);
        }

        public static string Diff()
        {
            var bps = Kingmaker.Cheats.Utilities.GetAllBlueprints();
            return $"\n----- Flag Changed -----{m_flagCollector.Diff(ref bps)}"
                + $"\n\n----- Etude Changed -----{m_etudeCollector.Diff(ref bps)}";
        }

        public static void ExportAll()
        {
            var bps = Kingmaker.Cheats.Utilities.GetAllBlueprints();
            m_flagCollector.Export(ref bps);
            m_etudeCollector.Export(ref bps);
            m_ahCollector.Export(ref bps);
            m_szCollector.Export(ref bps);
        }

        //BP
        private static FlagCollector m_flagCollector = new();
        private static EtudeCollector m_etudeCollector = new();
        private static ScriptZoneCollector m_szCollector = new();
        private static ActionsHolderCollector m_ahCollector = new();
    }
}
