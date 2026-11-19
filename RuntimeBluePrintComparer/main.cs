using HarmonyLib;
using System.Reflection;
using UnityModManagerNet;

namespace RuntimeBlueprintComparer
{
    static class Main
    {
        public static bool Enabled;

        static bool Load(UnityModManager.ModEntry modEntry)
        {
            modEntry.OnToggle = OnToggle;
            modEntry.OnGUI = OnGUI;
            modEntry.OnSaveGUI = OnSaveGUI;

            Logger.SetLogger(modEntry.Logger);
            Exporter.DIR = Path.Combine(modEntry.Path, "Exports/");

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
            Mod_GUI.Draw();
        }

        static void OnSaveGUI(UnityModManager.ModEntry modEntry)
        {
        }
    }
}

