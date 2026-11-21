using RuntimeBlueprintComparer.BP_Collector;
using System.Diagnostics;

namespace RuntimeBlueprintComparer.UI
{
    internal class UI_Actions
    {
        public static void On_BtnCache_Clicked()
        {
            SetDspStatus("Caching");
            //TODO: multiThread
            Cache();
            SetDspStatus("Runtime Blueprints cached. Press [Compare] to compare with cache at any time");
        }

        public static void On_BtnCompare_Clicked()
        {
            SetDspStatus("Comparison in processing");
            SetDspText(Diff());
            SetDspStatus("Comparison finished. Press [Export result] to export rusult");
        }

        public static void On_ExportAll_Clicked()
        {
            SetDspStatus("Exporting");
            ExportAll();
            SetDspStatus($"Exported to path: {Exporter.DIR}");
        }

        public static void On_ExportResult_Clicked()
        {
            SetDspStatus("Exporting");
            if (!m_exporter.OpenFile())
                return;
            m_exporter.Write(GetWholeDspText());
            m_exporter.CloseFile();
            SetDspStatus($"Exported to path: {Exporter.DIR}");
        }

        public static void On_OpenDir_Clicked()
        {
            var processInfo = new ProcessStartInfo
            {
                FileName = Exporter.DIR,
                UseShellExecute = true,
            };

            Process.Start(processInfo);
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
            m_cueCollector.Export(ref bps);
        }

        //BP
        private static FlagCollector m_flagCollector = new();
        private static EtudeCollector m_etudeCollector = new();
        private static ScriptZoneCollector m_szCollector = new();
        private static ActionsHolderCollector m_ahCollector = new();
        private static CueCollector m_cueCollector = new();


        public static readonly Exporter m_exporter = new("ComparisonResult.txt");

        public static void SetDspStatus(string str) => GUI.SetDspStatus(str);
        public static string GetDspStatus() => GUI.GetDspStatus();
        public static void SetDspText(string str) => GUI.SetDspText(str);
        public static string GetWholeDspText() => GUI.GetDspText(int.MaxValue);
    }
}
