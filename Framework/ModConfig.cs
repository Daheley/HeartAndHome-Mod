namespace HeartAndHome.Framework;

/// <summary>Lo que el jugador puede ajustar en config.json.</summary>
public sealed class ModConfig
{
    /// <summary>Máximo de hijos por familia. El juego base usa 2.</summary>
    public int MaxChildren { get; set; } = 2;
}
