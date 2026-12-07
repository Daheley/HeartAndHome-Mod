using StardewModdingAPI;

namespace HeartAndHome.Framework;

/// <summary>El bus interno. Un mod avisa y los demás escuchan,
/// sin que ninguno tenga que conocer al otro.</summary>
public sealed class HHEvents
{
    public event Action<string>? BirthCompleted;      // id de familia
    public event Action<string>? WeddingHeld;         // nombre del NPC
    public event Action<string>? PregnancyStarted;    // id de familia
    public event Action? SpouseListChanged;           // cambió el número de cónyuges
    public event Action<int>? DayOfYear;              // día del año, cada mañana

    public void RaiseBirth(string familyId) => this.BirthCompleted?.Invoke(familyId);
    public void RaiseWedding(string npc) => this.WeddingHeld?.Invoke(npc);
    public void RaisePregnancy(string familyId) => this.PregnancyStarted?.Invoke(familyId);
    public void RaiseSpouses() => this.SpouseListChanged?.Invoke();
    public void RaiseDay(int day) => this.DayOfYear?.Invoke(day);
}
