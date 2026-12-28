using ZpiConnect.Domain.Entities.Events;

namespace ZpiConnect.DataAccess.Repositories.Interfaces;

/// <summary>
/// Interfejs repozytorium zapewniający dostęp do edycji kursu ZPI.
/// </summary>
public interface IZpiEditionRepository
{
    /// <summary>
    /// Pobiera wszystkie edycje ZPI posortowane malejąco według roku akademickiego.
    /// </summary>
    /// <returns>Lista wszystkich zarejestrowanych edycji ZPI.</returns>
    Task<List<ZpiEdition>> GetAllAsync();

    /// <summary>
    /// Pobiera pojedynczą edycję ZPI po jej identyfikatorze (obiekt śledzony pod ewentualną edycję).
    /// </summary>
    /// <param name="id">Identyfikator edycji ZPI.</param>
    /// <returns>Edycja ZPI lub wartość null, jeśli edycja nie istnieje.</returns>
    Task<ZpiEdition?> GetByIdAsync(int id);

    /// <summary>
    /// Pobiera najnowszą (aktywną) edycję kursu ZPI.
    /// </summary>
    /// <returns>Aktywna edycja ZPI lub wartość null, jeśli w bazie nie ma żadnej edycji.</returns>
    Task<ZpiEdition?> GetActiveEditionAsync();

    /// <summary>
    /// Sprawdza, czy w bazie istnieje już edycja ZPI o podanym roku akademickim.
    /// </summary>
    /// <param name="academicYear">Nazwa roku akademickiego do sprawdzenia.</param>
    /// <returns>True, jeśli edycja o takim roku akademickim już istnieje; w przeciwnym razie false.</returns>
    Task<bool> ExistsByAcademicYearAsync(string academicYear);

    /// <summary>
    /// Dodaje nową edycję ZPI do kontekstu bazy danych (wymaga wywołania SaveChangesAsync).
    /// </summary>
    /// <param name="edition">Nowa edycja ZPI do zapisania.</param>
    Task AddAsync(ZpiEdition edition);

    /// <summary>
    /// Oznacza istniejącą edycję ZPI jako zmodyfikowaną (wymaga wywołania SaveChangesAsync).
    /// </summary>
    /// <param name="edition">Zmodyfikowana edycja ZPI.</param>
    void Update(ZpiEdition edition);

    /// <summary>
    /// Zapisuje wszystkie oczekujące zmiany dotyczące edycji ZPI w bazie danych.
    /// </summary>
    Task SaveChangesAsync();
}
