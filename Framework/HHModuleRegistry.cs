using HeartAndHome.Api;
using StardewModdingAPI;

namespace HeartAndHome.Framework;

public sealed class HHModuleRegistry
{
    private readonly IMonitor Monitor;
    private readonly List<IHHModule> Registered = new();

    public HHModuleRegistry(IMonitor monitor) => this.Monitor = monitor;

    public IReadOnlyList<IHHModule> All => this.Registered;

    public void Add(IHHModule module, IHHApi api)
    {
        if (this.Registered.Any(m => m.Id == module.Id))
        {
            this.Monitor.Log($"El módulo {module.Id} ya estaba registrado.", LogLevel.Warn);
            return;
        }

        module.OnRegistered(api);
        this.Registered.Add(module);
        this.Monitor.Log($"Módulo de HH conectado: {module.Id} {module.Version}", LogLevel.Info);
    }

    public void OnSaveLoaded() { foreach (var m in this.Registered) this.Safe(m.Id, m.OnSaveLoaded); }
    public void OnDayStarted() { foreach (var m in this.Registered) this.Safe(m.Id, m.OnDayStarted); }
    public void OnDayEnding() { foreach (var m in this.Registered) this.Safe(m.Id, m.OnDayEnding); }
    public void OnReturnedToTitle() { foreach (var m in this.Registered) this.Safe(m.Id, m.OnReturnedToTitle); }

    // La idea más importante del corredor: si un mod falla,
    // se apunta en el log y los demás siguen funcionando.
    private void Safe(string id, Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            this.Monitor.Log($"El módulo {id} falló y se ha saltado: {ex}", LogLevel.Error);
        }
    }
}
