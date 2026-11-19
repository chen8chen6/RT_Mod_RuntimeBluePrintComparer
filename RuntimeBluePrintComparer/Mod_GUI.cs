using UnityEngine;
using System.Diagnostics;

namespace RuntimeBlueprintComparer
{
    internal class Mod_GUI
    {
        public static void Draw()
        {
            DrawBtns();
            DrawStatusBar();
            DrawTxtArea();
        }

        private static void DrawBtns()
        {
            //Buttons
            //OnGui() called every a few millseconds, if a button is pressed, Button() return true;
            DrawBtnGroup_RuntimeBP();
            DrawBtnGroup_Export();
        }

        private static void DrawBtnGroup_RuntimeBP()
        {
            //Runtime BP
            GUILayout.BeginHorizontal();
            GUILayout.Label("Runtime BP: ", GUILayout.Width(LABEL_WIDTH));

            DrawButton("Cache", On_BtnCache_Clicked);
            GUILayout.Space(SPACE_WIDTH);

            DrawButton("Compare", On_BtnCompare_Clicked);
            GUILayout.EndHorizontal();
        }

        private static void DrawBtnGroup_Export()
        {
            //Export
            GUILayout.BeginHorizontal();
            GUILayout.Label("Export: ", GUILayout.Width(LABEL_WIDTH));

            DrawButton("All", On_ExportAll_Clicked);
            GUILayout.Space(SPACE_WIDTH);

            DrawButton("Result", On_ExportResult_Clicked);
            GUILayout.Space(SPACE_WIDTH);

            DrawButton("Open Dir", On_OpenDir_Clicked);
            GUILayout.EndHorizontal();
        }

        private static void DrawButton(string txt, Action onClicked)
        {
            if (GUILayout.Button(txt, GUILayout.Width(BUTTON_WIDTH))
                && null != onClicked)
                onClicked();
        }

        private static void DrawStatusBar()
        {
            //Status bar
            GUILayout.BeginHorizontal();

            GUILayout.Label("Status: ", GUILayout.Width(LABEL_WIDTH));
            GUILayout.Space(SPACE_WIDTH);
            GUILayout.TextField(GetDspStatus(), [GUILayout.ExpandWidth(true)]);
            GUILayout.EndHorizontal();
        }

        private static void DrawTxtArea()
        {
            //Label
            GUILayout.BeginHorizontal();
            GUILayout.Label("Result: ", GUILayout.Width(LABEL_WIDTH));
            GUILayout.EndHorizontal();

            //TextArea
            m_scollPos = GUILayout.BeginScrollView(m_scollPos, [GUILayout.ExpandWidth(true)/*, GUILayout.MaxHeight(600)*/]);
            GUILayout.TextArea(GetDspText(), [GUILayout.ExpandWidth(true)]);
            GUILayout.EndScrollView();
        }

        private static void On_BtnCache_Clicked()
        {
            SetDspStatus("Caching");
            //TODO: multiThread
            BPHelper.Cache();
            SetDspStatus("Runtime Blueprints cached. Press \"Compare\" to compare with cache at any time");
        }

        private static void On_BtnCompare_Clicked()
        {
            SetDspStatus("Comparison in processing");
            SetDspText(BPHelper.Diff());
            SetDspStatus("Comparison finished. Press \"Export result\" to export rusult");
        }

        private static void On_ExportAll_Clicked()
        {
            SetDspStatus("Exporting");
            BPHelper.ExportAll();
            SetDspStatus($"Exported to path: {Exporter.DIR}");
        }

        private static void On_ExportResult_Clicked()
        {
            SetDspStatus("Exporting");
            if (!m_exporter.OpenFile())
                return;
            m_exporter.Write(m_dspText);
            m_exporter.CloseFile();
            SetDspStatus($"Exported to path: {Exporter.DIR}");
        }

        private static void On_OpenDir_Clicked()
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = Exporter.DIR,
                UseShellExecute = true,
            });
        }

        private static void SetDspStatus(string str)
        {
            m_displayStatus = str;
        }

        private static string GetDspStatus()
        {
            //TODO: Lock here
            return m_displayStatus;
        }

        private static void SetDspText(string str)
        {
            m_dspText = str;
        }

        private static string GetDspText()
        {
            if (!string.IsNullOrEmpty(m_dspText) && m_dspText.Length > RESULT_MAXLEN)
                return $"----- Comparison result over {RESULT_MAXLEN} bytes. Click \"Export Result\" to read full report\n" + m_dspText.Substring(0, RESULT_MAXLEN);
            else
                return m_dspText;
        }

        //Gui
        private const int LABEL_WIDTH = 100;
        private const int SPACE_WIDTH = 10;
        private const int BUTTON_WIDTH = 100;
        private const int RESULT_MAXLEN = 1024 * 2;
        private static string m_displayStatus = "Ready. Press \"Cache\" to cache runtime blueprints";
        private static string m_dspText = "";
        private static Vector2 m_scollPos;

        private static Exporter m_exporter = new("ComparisonResult.txt");
    }
}
