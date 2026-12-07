using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Characters;
using StardewValley.Locations;

namespace HeartAndHome.Compatibility;

public static class HarmonyPatches
{
    public static void ApplyAll(string uniqueId, IMonitor monitor)
    {
        var harmony = new Harmony(uniqueId);

        // El juego no tiene un método con el máximo de hijos: el 2 está escrito
        // dentro de estas dos comprobaciones. Lo usan MTT y BF.
        var targets = new MethodInfo?[]
        {
            AccessTools.Method(typeof(NPC), nameof(NPC.canGetPregnant)),                  // pareja NPC
            AccessTools.Method(typeof(Utility), nameof(Utility.playersCanGetPregnantHere)) // pareja de jugadores
        };

        foreach (var target in targets)
        {
            if (target is null)
            {
                monitor.Log("No se encontró una comprobación de embarazo en esta versión del juego.", LogLevel.Warn);
                continue;
            }

            try
            {
                harmony.Patch(target, transpiler: new HarmonyMethod(typeof(HarmonyPatches), nameof(Transpiler_MaxChildren)));
                monitor.Log($"Parche de límite de hijos aplicado a {target.Name}.", LogLevel.Trace);
            }
            catch (Exception ex)
            {
                monitor.Log($"No se pudo cambiar el límite de hijos en {target.Name}: {ex.Message}", LogLevel.Warn);
            }
        }
    }

    /// <summary>Cambia el 2 que se compara con el número de hijos por el máximo configurado.
    /// Los demás 2 (nivel de la casa, edad del hijo) no se tocan.</summary>
    private static IEnumerable<CodeInstruction> Transpiler_MaxChildren(IEnumerable<CodeInstruction> instructions)
    {
        var listCount = AccessTools.PropertyGetter(typeof(List<Child>), nameof(List<Child>.Count));
        var houseCount = AccessTools.Method(typeof(FarmHouse), nameof(FarmHouse.getChildrenCount));
        var maxChildren = AccessTools.Method(typeof(HarmonyPatches), nameof(GetMaxChildren));

        var codes = instructions.ToList();
        var replaced = 0;

        for (var i = 1; i < codes.Count; i++)
        {
            if (codes[i].opcode != OpCodes.Ldc_I4_2) continue;
            if (!codes[i - 1].Calls(listCount) && !codes[i - 1].Calls(houseCount)) continue;

            // Se modifica la instrucción en su sitio para conservar sus etiquetas.
            codes[i].opcode = OpCodes.Call;
            codes[i].operand = maxChildren;
            replaced++;
        }

        if (replaced == 0)
            throw new InvalidOperationException("no se encontró el límite en el código del juego");

        return codes;
    }

    private static int GetMaxChildren() => Math.Max(2, ModEntry.Config.MaxChildren);
}
