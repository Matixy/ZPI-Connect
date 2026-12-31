namespace ZpiConnect.Web.Infrastructure.Navigation;

/// <summary>
/// Definicja pojedynczej karty informacyjnej wyświetlanej na Pulpicie dla danej roli.
/// </summary>
/// <param name="TitleKey">Klucz zasobu PL/EN dla tytułu karty.</param>
/// <param name="DescriptionKey">Opcjonalny klucz zasobu PL/EN dla opisu pod tytułem.</param>
/// <param name="ButtonKey">Klucz zasobu PL/EN dla etykiety przycisku.</param>
/// <param name="Controller">Nazwa kontrolera docelowego.</param>
/// <param name="Action">Nazwa akcji docelowej.</param>
/// <param name="IsPrimary">Czy przycisk ma styl główny (Filled) — maksymalnie 1 karta na ekranie.</param>
/// <param name="DynamicDescription">Czy karta posiada dynamicznie tworzony opis (null jezeli opis na karcie jest statyczny).</param>
public sealed record DashboardCardModel(
    string TitleKey,
    string? DescriptionKey,
    string ButtonKey,
    string Controller,
    string Action = "Index",
    bool IsPrimary = false,
    string? DynamicDescription = null);
