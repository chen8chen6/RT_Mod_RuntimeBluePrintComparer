using UnityEngine;

namespace RuntimeBlueprintComparer.UI
{
    internal class GUI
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

            DrawButton("Cache", UI_Actions.On_BtnCache_Clicked);
            GUILayout.Space(SPACE_WIDTH);

            DrawButton("Compare", UI_Actions.On_BtnCompare_Clicked);
            GUILayout.EndHorizontal();
        }

        private static void DrawBtnGroup_Export()
        {
            //Export
            GUILayout.BeginHorizontal();
            GUILayout.Label("Export: ", GUILayout.Width(LABEL_WIDTH));

            DrawButton("All", UI_Actions.On_ExportAll_Clicked);
            GUILayout.Space(SPACE_WIDTH);

            DrawButton("Result", UI_Actions.On_ExportResult_Clicked);
            GUILayout.Space(SPACE_WIDTH);

            DrawButton("Open Dir", UI_Actions.On_OpenDir_Clicked);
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
            m_scollPos = GUILayout.BeginScrollView(m_scollPos, [GUILayout.ExpandWidth(true), GUILayout.Height(SCOLL_AREA_HEIGHT)]);
            GUILayout.TextArea(GetDspText(), [GUILayout.ExpandWidth(true)]);
            GUILayout.EndScrollView();
        }

        //Gui
        private const int LABEL_WIDTH = 100;
        private const int SPACE_WIDTH = 10;
        private const int BUTTON_WIDTH = 100;
        private const int SCOLL_AREA_HEIGHT = 200;
        private const int RESULT_MAXLEN = 1024 * 2;
        private static string m_displayStatus = "Ready. Press [Cache] to cache runtime blueprints";
        private static string m_dspText = "";
        private static Vector2 m_scollPos;

        public static void SetDspStatus(string str)
        {
            m_displayStatus = str;
        }

        public static string GetDspStatus()
        {
            //TODO: Lock here
            return m_displayStatus;
        }

        public static void SetDspText(string str)
        {
            m_dspText = str;
        }

        public static string GetDspText(int maxLen = RESULT_MAXLEN)
        {
            if (!string.IsNullOrEmpty(m_dspText) && m_dspText.Length > maxLen)
                return $"----- Comparison result over {maxLen} bytes. Click [Export Result] to export full report\n" + m_dspText.Substring(0, maxLen);
            else
                return m_dspText;
        }

    }
}
