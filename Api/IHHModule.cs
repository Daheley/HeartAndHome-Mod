namespace HeartAndHome.Api;

/// <summary>Un mod. El corredor guarda la lista y llama a estos métodos
/// en el momento del día que corresponde.</summary>
public interface IHHModule
{
    /// <summary>Identificador único, igual que el del manifest. Ej: "HH.DHF".</summary>
    string Id { get; }

    string Version { get; }

    void OnRegistered(IHHApi api);
    void OnSaveLoaded();
    void OnDayStarted();
    void OnDayEnding();
    void OnReturnedToTitle();
}
