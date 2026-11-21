using System.Diagnostics;

namespace RuntimeBlueprintComparer.UI
{
    internal class UI_Actions
    {
        public static void On_BtnCache_Clicked()
        {
            SetDspStatus("Caching");
            //TODO: multiThread
            BPHelper.Cache();
            SetDspStatus("Runtime Blueprints cached. Press [Compare] to compare with cache at any time");
        }

        public static void On_BtnCompare_Clicked()
        {
            SetDspStatus("Comparison in processing");
            SetDspText(BPHelper.Diff());
            SetDspStatus("Comparison finished. Press [Export result] to export rusult");
        }

        public static void On_ExportAll_Clicked()
        {
            SetDspStatus("Exporting");
            BPHelper.ExportAll();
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

        public static readonly Exporter m_exporter = new("ComparisonResult.txt");

        public static void SetDspStatus(string str) => GUI.SetDspStatus(str);
        public static string GetDspStatus() => GUI.GetDspStatus();
        public static void SetDspText(string str) => GUI.SetDspText(str);
        public static string GetWholeDspText() => GUI.GetDspText(int.MaxValue);
    }
}
