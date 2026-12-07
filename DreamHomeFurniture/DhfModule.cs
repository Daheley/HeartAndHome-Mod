using HeartAndHome.Api;

namespace DreamHomeFurniture;

/// <summary>La ficha del mod ante el corredor. Los muebles no necesitan código:
/// están en content.json. Estos métodos quedan listos para cuando haga falta.</summary>
public sealed class DhfModule : IHHModule
{
    public string Id => "HH.DHF";
    public string Version => "0.1.0";

    public void OnRegistered(IHHApi api) { }
    public void OnSaveLoaded() { }
    public void OnDayStarted() { }
    public void OnDayEnding() { }
    public void OnReturnedToTitle() { }
}
