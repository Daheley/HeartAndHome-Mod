using HeartAndHome.Api;
using HeartAndHome.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;

namespace HeartAndHome;

public sealed class ModEntry : Mod
{
    internal static ModConfig Config = null!;
    internal static HHData Data = null!;
    internal static HHModuleRegistry Modules = null!;
    internal static HHContentEngine Content = null!;
    private HHApi Api = null!;

    public override void Entry(IModHelper helper)
    {
        // 1. Configuración del corredor (config.json se crea solo).
        Config = helper.ReadConfig<ModConfig>();

        // 2. Piezas compartidas.
        Modules = new HHModuleRegistry(Monitor);
        Data = new HHData();
        Content = new HHContentEngine(helper, Monitor, () => Data);
        Api = new HHApi(helper, Monitor, Modules, Content, Data);

        // 3. El corredor reparte el ciclo del día a todos los módulos.
        helper.Events.GameLoop.SaveLoaded += this.OnSaveLoaded;
        helper.Events.GameLoop.DayStarted += (_, _) => Modules.OnDayStarted();
        helper.Events.GameLoop.DayEnding += this.OnDayEnding;
        helper.Events.GameLoop.ReturnedToTitle += (_, _) => Modules.OnReturnedToTitle();

        // 4. El motor de contenido: aplica el JSON de todos los mods de HH.
        helper.Events.Content.AssetRequested += Content.OnAssetRequested;
        helper.Events.GameLoop.GameLaunched += (_, _) => Content.LoadAll();

        // 5. Un solo Harmony para todos los parches de la familia HH.
        HarmonyPatches.ApplyAll(this.ModManifest.UniqueID, Monitor);

        Monitor.Log($"Heart & Home {this.ModManifest.Version} arrancado.", LogLevel.Info);
    }

        Monitor.Log($"Heart & Home {this.ModManifest.Version} arrancado.", LogLevel.Info);
    }

    // Los mods piden la API con:
    //   Helper.ModRegistry.GetApi<IHHApi>("HeartAndHome.Core")
    public override object GetApi() => this.Api;

    private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
    {
        // Un único archivo de guardado para toda la familia de mods.
        Data = this.Helper.Data.ReadSaveData<HHData>("heartandhome") ?? new HHData();
        Api.ReplaceData(Data);
        Modules.OnSaveLoaded();
    }

    private void OnDayEnding(object? sender, DayEndingEventArgs e)
    {
        Modules.OnDayEnding();
        this.Helper.Data.WriteSaveData("heartandhome", Data);
    }
}
