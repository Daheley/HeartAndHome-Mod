using HarmonyLib;
using HeartAndHome.Framework;
using StardewModdingAPI;
using StardewValley;

namespace HeartAndHome.Compatibility;

/// <summary>Las secciones propias en el mostrador de Robin:
/// Robin → sección del mod → categoría → tienda.</summary>
internal static class CatalogMenu
{
    private const string OptionKey = "HH_Catalog_";
    private const string ExitKey = "HH_Exit";

    private static ITranslationHelper Text = null!;
    private static HHContentEngine Content = null!;

    public static void Apply(string uniqueId, IModHelper helper, HHContentEngine content, IMonitor monitor)
    {
        Text = helper.Translation;
        Content = content;

        try
        {
            var harmony = new Harmony(uniqueId);
            harmony.Patch(
                AccessTools.Method(typeof(GameLocation), nameof(GameLocation.createQuestionDialogue),
                    new[] { typeof(string), typeof(Response[]), typeof(string) }),
                prefix: new HarmonyMethod(typeof(CatalogMenu), nameof(Before_Question)));
            harmony.Patch(
                AccessTools.Method(typeof(GameLocation), nameof(GameLocation.answerDialogueAction)),
                prefix: new HarmonyMethod(typeof(CatalogMenu), nameof(Before_Answer)));
        }
        catch (Exception ex)
        {
            monitor.Log($"No se pudo añadir las secciones al menú de Robin: {ex.Message}", LogLevel.Warn);
        }
    }

    /// <summary>Cuando Robin va a mostrar su menú, añade una opción por sección.</summary>
    private static void Before_Question(ref Response[] answerChoices, string dialogKey)
    {
        if (dialogKey != "carpenter" || Content.Catalogs.Count == 0) return;

        var choices = answerChoices.ToList();
        var leave = choices.FindIndex(c => c.responseKey == "Leave");
        var position = leave < 0 ? choices.Count : leave;

        for (var i = 0; i < Content.Catalogs.Count; i++)
            choices.Insert(position + i, new Response(OptionKey + i, Content.Catalogs[i].Label));

        answerChoices = choices.ToArray();
    }

    /// <summary>Atiende la elección de una sección; el resto lo sigue haciendo el juego.</summary>
    private static bool Before_Answer(string? questionAndAnswer, ref bool __result)
    {
        const string prefix = "carpenter_" + OptionKey;
        if (questionAndAnswer is null || !questionAndAnswer.StartsWith(prefix)) return true;

        if (int.TryParse(questionAndAnswer.Substring(prefix.Length), out var index) && index < Content.Catalogs.Count)
            ShowCategories(Content.Catalogs[index]);

        __result = true;
        return false;
    }

    private static void ShowCategories(HHCatalog catalog)
    {
        var choices = catalog.Categories
            .Select(c => new Response(c.Id, c.Label))
            .Append(new Response(ExitKey, Text.Get("hh.catalog.exit")))
            .ToArray();

        Game1.currentLocation.createQuestionDialogue(catalog.Label, choices, (_, answer) =>
        {
            if (answer == ExitKey) return;

            if (Content.HasItems(answer))
                Utility.TryOpenShopMenu(answer, "Robin", true);
            else
                Game1.drawObjectDialogue(Text.Get("hh.catalog.empty"));
        }, null);
    }
}
