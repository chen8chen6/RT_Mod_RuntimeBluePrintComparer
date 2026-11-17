using HarmonyLib;
using System.Reflection;
using UnityEngine;
using UnityModManagerNet;

namespace RuntimeBlueprintComparer
{
    static class Main
    {
        public static bool Enabled;

        private static PrintAllFlags flagPrinter;
        private static PrintAllEtudes etudePrinter;

        static bool Load(UnityModManager.ModEntry modEntry)
        {
            modEntry.OnToggle = OnToggle;
            modEntry.OnGUI = OnGUI;
            modEntry.OnSaveGUI = OnSaveGUI;

            Logger.SetLogger(modEntry.Logger);
            flagPrinter = new PrintAllFlags();
            etudePrinter = new PrintAllEtudes();

            var harmony = new Harmony(modEntry.Info.Id);
            harmony.PatchAll(Assembly.GetExecutingAssembly());

            return true;
        }

        static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
        {
            Enabled = value;
            return true;
        }

        static void OnGUI(UnityModManager.ModEntry modEntry)
        {
            GUILayout.BeginHorizontal();

            if (GUILayout.Button("Cache Flags", GUI.skin.button, [GUILayout.ExpandWidth(false)]))
            {
                //OnGui() called every a few millseconds, if a button is pressed, Button() return true;
                //On Pressed
                flagPrinter.CacheFlags();
                etudePrinter.CacheEtudes();
            }

            if (GUILayout.Button("Print Diff", GUI.skin.button, [GUILayout.ExpandWidth(false)]))
            {
                flagPrinter.PrintDiff();
                etudePrinter.PrintDiff();
            }

            GUILayout.EndHorizontal();
        }

        static void OnSaveGUI(UnityModManager.ModEntry modEntry)
        {
            Logger.Trace("----- OnSaveGUI -----");
            //flagPrinter.PrintDiff();
            //flagPrinter.CacheFlags();
        }
    }
}

