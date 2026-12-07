using Microsoft.Xna.Framework;
using Newtonsoft.Json;

namespace HeartAndHome.Framework;

/// <summary>Todo lo que un mod puede declarar en su content.json.</summary>
public sealed class HHContentFile
{
    public List<HHContentPatch>? Changes { get; set; }
    public List<HHShopItem>? ShopItems { get; set; }
    public List<HHFestival>? Festivals { get; set; }

    /// <summary>Secciones propias en el mostrador de Robin.</summary>
    public List<HHCatalog>? Catalogs { get; set; }

    /// <summary>Carpeta con más content.json dentro (paquetes de diseños).</summary>
    public string? Include { get; set; }
}

/// <summary>Todo lo que llega de un mod sabe quién lo escribió y desde
/// qué carpeta, para encontrar sus imágenes y sus textos.</summary>
public abstract class HHOwned
{
    [JsonIgnore] public string Owner { get; set; } = "HeartAndHome.Core";
    [JsonIgnore] public string OwnerDir { get; set; } = "";

    /// <summary>Condiciones: si no se cumplen, el cambio no se aplica.</summary>
    public HHConditions? When { get; set; }
}

public sealed class HHContentPatch : HHOwned
{
    /// <summary>"Edit", "Load" o "EditImage".</summary>
    public string Action { get; set; } = "Edit";

    /// <summary>El asset del juego que se toca, ej. "Data/Furniture".</summary>
    public string Target { get; set; } = "";

    /// <summary>Archivo del mod, relativo a su content.json.</summary>
    public string? FromFile { get; set; }

    /// <summary>Entradas escritas aquí mismo. En Edit es opcional: también vale fromFile.</summary>
    public Dictionary<string, string>? Entries { get; set; }

    /// <summary>Zona de la imagen que se sustituye. Solo para EditImage.</summary>
    public HHArea? ToArea { get; set; }
}

public sealed class HHConditions
{
    public string? Flag { get; set; }     // un flag del corredor
    public string? Mod { get; set; }      // otro mod instalado
    public string? Season { get; set; }   // "spring", "summer"…
    public int? Day { get; set; }         // día del mes
}

public sealed class HHArea
{
    public int X { get; set; }
    public int Y { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }

    public Rectangle ToRectangle() => new(this.X, this.Y, this.Width, this.Height);
}

public sealed class HHShopItem : HHOwned
{
    public string Shop { get; set; } = "Carpenter";
    public string Item { get; set; } = "";
    public int Price { get; set; }
}

/// <summary>Una sección en el mostrador de Robin, dividida en categorías.</summary>
public sealed class HHCatalog : HHOwned
{
    public string Label { get; set; } = "";
    public List<HHCategory> Categories { get; set; } = new();
}

public sealed class HHCategory
{
    /// <summary>Id de la tienda de esta categoría: se usa en "shopItems".</summary>
    public string Id { get; set; } = "";
    public string Label { get; set; } = "";
}

public sealed class HHFestival : HHOwned
{
    public string Id { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string Season { get; set; } = "spring";
    public string Day { get; set; } = "1";
    public int StartTime { get; set; } = 600;
    public int EndTime { get; set; } = 2600;
}
