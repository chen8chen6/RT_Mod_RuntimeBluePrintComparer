using Kingmaker.Blueprints;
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
        private static void Cache()
        {
            var bps = Kingmaker.Cheats.Utilities.GetAllBlueprints();
            FlagCollector.CacheFlags(ref bps);
            EtudeCollector.CacheEtudes(ref bps);
        }

        private static string Diff()
        {
            var bps = Kingmaker.Cheats.Utilities.GetAllBlueprints();
            return $"\n----- Flag Changed -----{FlagCollector.Diff(ref bps)}"
                + $"\n\n----- Etude Changed -----{EtudeCollector.Diff(ref bps)}";
        }

        private static void ExportAll()
        {
            var bps = Kingmaker.Cheats.Utilities.GetAllBlueprints();

            foreach (var collector in m_collectors)
            {
                try
                {
                    collector.Export(ref bps);
                }
                catch (Exception e)
                {
                    Logger.Error($"Exception: {e}");
                }
            }
        }

        //BP
        private static AbstractCollector[] m_collectors =
        {
            new FlagCollector("Flags.txt"),
            new EtudeCollector("Etudes.txt"),
            new ScriptZoneCollector("ScriptZones.txt"),
            new ActionsHolderCollector("ActionsHolders.txt"),
            new CueCollector("Cues.txt"),
            new AnswerCollector("Answers.txt"),
        };

        private static FlagCollector FlagCollector => m_collectors[0] as FlagCollector;
        private static EtudeCollector EtudeCollector => m_collectors[1] as EtudeCollector;

        private static readonly Exporter m_exporter = new("ComparisonResult.txt");

        private static void SetDspStatus(string str) => GUI.SetDspStatus(str);
        private static string GetDspStatus() => GUI.GetDspStatus();
        private static void SetDspText(string str) => GUI.SetDspText(str);
        private static string GetWholeDspText() => GUI.GetDspText(int.MaxValue);
    }
}
