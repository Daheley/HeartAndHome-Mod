using HarmonyLib;
using HeartAndHome.Api;
using HeartAndHome.Framework;
using StardewModdingAPI;

namespace HeartAndHome;

// Debe ser pública: SMAPI no entrega a otros mods una API de tipo no público.
public sealed class HHApi : IHHApi
{
    private readonly IMonitor Monitor;
    private readonly HHModuleRegistry Modules;
    private HHData data;

    public HHApi(IModHelper helper, IMonitor monitor, HHModuleRegistry modules, HHContentEngine content, HHData data)
    {
        this.Monitor = monitor;
        this.Modules = modules;
        this.data = data;
        this.Events = new HHEvents();
        this.Flags = new HHFlags(() => this.data, monitor);
        this.Content = content;
        this.Harmony = new Harmony("HeartAndHome.Core");
    }

    public string ApiVersion => "0.10.0";
    public HHEvents Events { get; }
    public HHData Data => this.data;
    public IHHFlags Flags { get; }
    public HHContentEngine Content { get; }
    public Harmony Harmony { get; }

    public void Register(IHHModule module) => this.Modules.Add(module, this);

    public void SetMaxChildren(int value) => ModEntry.Config.MaxChildren = Math.Max(2, value);

    public void Log(string message, LogLevel level = LogLevel.Trace)
        => this.Monitor.Log($"[HH] {message}", level);

    /// <summary>El corredor entrega aquí los datos de la partida recién cargada.</summary>
    internal void ReplaceData(HHData loaded) => this.data = loaded;
}
