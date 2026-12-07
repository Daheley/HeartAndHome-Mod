using HeartAndHome.Api;
using StardewModdingAPI;

namespace DreamHomeFurniture;

public sealed class ModEntry : Mod
{
    public override void Entry(IModHelper helper)
    {
        // Las API de otros mods solo se pueden pedir cuando todos han cargado.
        helper.Events.GameLoop.GameLaunched += (_, _) => this.Connect();
    }

    private void Connect()
    {
        var hh = this.Helper.ModRegistry.GetApi<IHHApi>("HeartAndHome.Core");
        if (hh is null)
        {
            this.Monitor.Log("Dream Home Furniture necesita Heart & Home 0.10 o superior.", LogLevel.Error);
            return;
        }

        hh.Register(new DhfModule());
    }
}
