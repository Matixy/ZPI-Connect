using ZpiConnect.Domain.Entities.Projects;

namespace ZpiConnect.DataAccess.Repositories.Interfaces;

/// <summary>
/// Interfejs repozytorium obsługującego odczyt i zapis fiszek projektowych oraz słownika technologii.
/// </summary>
public interface IProjectSummaryRepository
{
    /// <summary>
    /// Pobiera fiszkę projektową wraz z przypisanymi do niej technologiami dla wskazanego projektu.
    /// </summary>
    /// <param name="projectId">Identyfikator projektu.</param>
    /// <param name="trackChanges">Określa, czy EF Core ma śledzić zmiany encji pod kątem późniejszego zapisu.</param>
    /// <returns>Fiszka projektowa lub wartość null, jeśli projekt nie ma jeszcze utworzonej fiszki.</returns>
    Task<ProjectSummary?> GetByProjectIdAsync(int projectId, bool trackChanges = false);

    /// <summary>
    /// Pobiera wszystkie dostępne technologie ze słownika, posortowane alfabetycznie.
    /// </summary>
    /// <returns>Lista wszystkich technologii dostępnych w systemie.</returns>
    Task<List<Technology>> GetAllTechnologiesAsync();

    /// <summary>
    /// Wyszukuje w bazie technologie pasujące do podanych nazw bez rozróżniania wielkości liter.
    /// </summary>
    /// <param name="names">Kolekcja nazw technologii do sprawdzenia.</param>
    /// <returns>Lista istniejących technologii znalezionych w bazie danych.</returns>
    Task<List<Technology>> FindTechnologiesByNamesAsync(IEnumerable<string> names);

    /// <summary>
    /// Dodaje nową fiszkę projektową do kontekstu bazy danych.
    /// </summary>
    /// <param name="summary">Nowa fiszka projektowa do zapisania.</param>
    Task AddSummaryAsync(ProjectSummary summary);

    /// <summary>
    /// Dodaje kolekcję nowych technologii do słownika w kontekście bazy danych.
    /// </summary>
    /// <param name="technologies">Kolekcja nowych technologii do dodania.</param>
    Task AddTechnologiesAsync(IEnumerable<Technology> technologies);

    /// <summary>
    /// Zapisuje wszystkie oczekujące zmiany w bazie danych w ramach jednej transakcji.
    /// </summary>
    Task SaveChangesAsync();
}
