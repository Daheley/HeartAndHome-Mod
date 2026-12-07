namespace HeartAndHome.Framework;

/// <summary>Todo lo que se guarda en la partida, en un solo archivo.</summary>
public sealed class HHData
{
    /// <summary>Súbelo cuando cambies la forma de los datos, para poder migrar.</summary>
    public int SchemaVersion { get; set; } = 1;

    /// <summary>Familias: el Farmer ("farmer") y las parejas del pueblo.</summary>
    public List<HHFamily> Families { get; set; } = new();

    /// <summary>Embarazos activos, del Farmer o de un NPC.</summary>
    public List<HHPregnancy> Pregnancies { get; set; } = new();

    /// <summary>Bodas y aniversarios.</summary>
    public List<HHWedding> Weddings { get; set; } = new();

    /// <summary>Flags de la partida. El motor los lee en "when": { "flag": ... }.</summary>
    public HashSet<string> Flags { get; set; } = new();

    /// <summary>Una entrada por mod, con su propio JSON dentro.
    /// Así un mod guarda lo suyo sin tocar el archivo de los demás.</summary>
    public Dictionary<string, string> ModuleState { get; set; } = new();
}

public sealed class HHFamily
{
    public string Id { get; set; } = "farmer";
    public List<string> Parents { get; set; } = new();
    public List<HHChild> Children { get; set; } = new();
}

public sealed class HHChild
{
    public string Name { get; set; } = "";
    public string FamilyId { get; set; } = "farmer";
    public int BirthOrder { get; set; }
    public bool Adopted { get; set; }
}

public sealed class HHPregnancy
{
    public string FamilyId { get; set; } = "farmer";
    public string Carrier { get; set; } = "farmer";
    public string OtherParent { get; set; } = "";
    public int DaysTotal { get; set; } = 14;
    public int DaysPassed { get; set; }
    public int Babies { get; set; } = 1;
    public bool Adopted { get; set; }
}

public sealed class HHWedding
{
    public string Npc { get; set; } = "";
    public int Day { get; set; } = 1;
    public string Season { get; set; } = "spring";
    public int Year { get; set; } = 1;
}
