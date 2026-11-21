using UnityModManagerNet;

namespace RuntimeBlueprintComparer
{
#if DEBUG
    [EnableReloading]
#endif
    static class Main
    {
        public static bool Enabled;

        static bool Load(UnityModManager.ModEntry modEntry)
        {
            modEntry.OnToggle = OnToggle;
            modEntry.OnGUI = OnGUI;
            modEntry.OnSaveGUI = OnSaveGUI;
            modEntry.OnUnload = Unload;

            Logger.SetLogger(modEntry.Logger);
            Exporter.DIR = Path.Combine(modEntry.Path, "Exports/");

            Logger.Trace($"Load");

            return true;
        }

        static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
        {
            Logger.Trace($"OnToggle: {Enabled} -> {value}");
            Enabled = value;
            return true;
        }

        static void OnGUI(UnityModManager.ModEntry modEntry)
        {
            UI.GUI.Draw();
        }

        static void OnSaveGUI(UnityModManager.ModEntry modEntry)
        {
        }

        static bool Unload(UnityModManager.ModEntry modEntry)
        {
            Logger.Trace("Unload");
            // If you have created any dependent objects, they also need to be deleted.

            return true;
        }
    }
}

