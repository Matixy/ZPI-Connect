namespace ZpiConnect.Domain.ValueObjects;

/// <summary>
/// Obiekt wartości przechowujący treść w dwóch wersjach językowych: polskiej i angielskiej.
/// </summary>
public class LocalizedText
{
    /// <summary>Treść w języku polskim.</summary>
    public required string Pl { get; set; }
    /// <summary>Treść w języku angielskim.</summary>
    public required string En { get; set; }
}
