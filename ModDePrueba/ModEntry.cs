using HeartAndHome.Api;
using StardewModdingAPI;

namespace ModDePrueba;

public sealed class ModEntry : Mod
{
    public override void Entry(IModHelper helper)
    {
        // Las API de otros mods solo se pueden pedir cuando todos han cargado.
        helper.Events.GameLoop.GameLaunched += (_, _) => this.Connect();
    }

    private void Connect()
    {
        var hh = Helper.ModRegistry.GetApi<IHHApi>("HeartAndHome.Core");
        if (hh is null)
        {
            Monitor.Log("Falta Heart & Home.", LogLevel.Error);
            return;
        }

        hh.Register(new TestModule(Monitor, hh));
        Monitor.Log("Mod de prueba conectado.", LogLevel.Info);
    }
}

public sealed class TestModule : IHHModule
{
    private readonly IMonitor Monitor;
    private readonly IHHApi Api;

    public TestModule(IMonitor monitor, IHHApi api)
    {
        this.Monitor = monitor;
        this.Api = api;
    }

    public string Id => "HH.Test";
    public string Version => "0.1.0";

    public void OnRegistered(IHHApi api) { }

    public void OnSaveLoaded()
    {
        // Si aparece esta línea, el corredor está funcionando.
        this.Monitor.Log($"Datos del corredor: {this.Api.Data.Families.Count} familias.", LogLevel.Info);
    }

    public void OnDayStarted()
    {
        this.Api.Flags.Set("heartandhome.test");
    }

    public void OnDayEnding() { }
    public void OnReturnedToTitle() { }
}
