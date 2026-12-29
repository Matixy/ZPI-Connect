namespace ZpiConnect.Web.Infrastructure.Navigation;

/// <summary>
/// Pojedyncza pozycja menu bocznego (Navigation Drawer) opisana kluczami lokalizacji i trasą MVC.
/// </summary>
/// <param name="TitleKey">Klucz zasobu PL/EN dla etykiety pozycji menu.</param>
/// <param name="Icon">Nazwa ikony Material Symbols Outlined.</param>
/// <param name="Controller">Nazwa kontrolera docelowego.</param>
/// <param name="Action">Nazwa akcji docelowej.</param>
/// <param name="IsPlaceholder">Czy pozycja kieruje do widoku niezaimplementowanego (404).</param>
public sealed record NavigationItem(
    string TitleKey,
    string Icon,
    string Controller,
    string Action = "Index",
    bool IsPlaceholder = false);
