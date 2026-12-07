using StardewModdingAPI;

namespace HeartAndHome.Framework;

public interface IHHFlags
{
    bool Has(string flag);
    void Set(string flag);
    void Clear(string flag);
}

public sealed class HHFlags : IHHFlags
{
    private readonly Func<HHData> GetData;
    private readonly IMonitor Monitor;

    // Se pasa una función, no los datos: así los flags siguen apuntando
    // a la partida correcta después de cargar otra.
    public HHFlags(Func<HHData> getData, IMonitor monitor)
    {
        this.GetData = getData;
        this.Monitor = monitor;
    }

    public bool Has(string flag) => this.GetData().Flags.Contains(flag);

    public void Set(string flag)
    {
        if (this.GetData().Flags.Add(flag))
            this.Monitor.Log($"Flag activado: {flag}", LogLevel.Trace);
    }

    public void Clear(string flag) => this.GetData().Flags.Remove(flag);
}
