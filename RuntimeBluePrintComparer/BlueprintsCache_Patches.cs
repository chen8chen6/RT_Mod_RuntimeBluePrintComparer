using HarmonyLib;
using Kingmaker.Blueprints.JsonSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RuntimeBlueprintComparer
{
    [HarmonyPatch(typeof(BlueprintsCache))]
    static class BlueprintsCache_Patches
    {
        public static bool loaded = false;

        [HarmonyPatch(nameof(BlueprintsCache.Init)), HarmonyPostfix]
        public static void Postfix(ref BlueprintsCache __instance)
        {
            if (loaded) return;
            loaded = true;

            BPHelper.Statistic();
        }
    }
}
