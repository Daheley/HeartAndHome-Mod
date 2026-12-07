using HarmonyLib;
using StardewModdingAPI;

namespace HeartAndHome.Compatibility;

public static class HarmonyPatches
{
    public static void ApplyAll(string uniqueId, IMonitor monitor)
    {
        var harmony = new Harmony(uniqueId);

        // Ejemplo: el juego devuelve 2 como máximo de hijos. Si la configuración
        // pide más, este parche lo cambia. Lo usan MTT y BF.
        var target = AccessTools.Method(typeof(Farmer), nameof(Farmer.getMaxChildren));
        if (target is null)
        {
            monitor.Log("No se encontró Farmer.getMaxChildren en esta versión del juego.", LogLevel.Warn);
            return;
        }

        harmony.Patch(target, postfix: new HarmonyMethod(typeof(HarmonyPatches), nameof(Postfix_MaxChildren)));
        monitor.Log("Parche de límite de hijos aplicado.", LogLevel.Trace);
    }

    private static void Postfix_MaxChildren(ref int __result)
    {
        if (ModEntry.Config.MaxChildren > 2)
            __result = ModEntry.Config.MaxChildren;
    }
}
