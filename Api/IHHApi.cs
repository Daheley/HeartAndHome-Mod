using HarmonyLib;
using HeartAndHome.Framework;
using StardewModdingAPI;

namespace HeartAndHome.Api;

/// <summary>Lo que cualquier mod de HH puede usar. No cambies una firma:
/// si lo haces, los mods ya publicados dejan de funcionar.</summary>
public interface IHHApi
{
    /// <summary>Versión de la API, por ejemplo "0.10.0".</summary>
    string ApiVersion { get; }

    /// <summary>Avisos entre mods, sin que se conozcan entre ellos.</summary>
    HHEvents Events { get; }

    /// <summary>Datos compartidos de la partida (familias, bodas, embarazos…).</summary>
    HHData Data { get; }

    /// <summary>Flags de la partida: las condiciones when.flag del contenido.</summary>
    IHHFlags Flags { get; }

    /// <summary>El motor de contenido. Un mod lo usa para publicar datos de la
    /// partida ({{HH:nombre}}) y para pedir que se recargue un asset.</summary>
    HHContentEngine Content { get; }

    /// <summary>Un solo Harmony para toda la familia de mods.</summary>
    Harmony Harmony { get; }

    /// <summary>Cada mod llama a esto una vez, en el evento GameLaunched.</summary>
    void Register(IHHModule module);

    /// <summary>Ajusta el máximo de hijos. Lo usa More Than Two.</summary>
    void SetMaxChildren(int value);

    void Log(string message, LogLevel level = LogLevel.Trace);
}
