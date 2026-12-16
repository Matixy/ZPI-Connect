# ZPI Connect — Architektura Systemu i Struktura Projektu

## 1. Cel i zakres implementacji
**ZPI Connect** to aplikacja webowa wspierająca organizację kursu *Zespołowe Przedsięwzięcie Inżynierskie (ZPI)* oraz wydarzenia *ZPI-Day* na Politechnice Wrocławskiej.

Elementy przekrojowe:
- **Mock SSO:** brak haseł i formularza rejestracji; logowanie polega na wyborze predefiniowanego konta testowego w sesji.
- **Lokalizacja PL/EN:** pełne wsparcie wersji polskiej i angielskiej interfejsu.
- **Interfejs Material Design 3 + WCAG 2.1 AA:** układ Navigation Drawer, Top App Bar, Outlined Cards, modale formularzy, walidacja inline oraz powiadomienia Snackbar.

---

## 2. Architektura logiczna (4-warstwowa)
Projekt realizuje architekturę warstwową rozbitą na **4 osobne projekty**, co gwarantuje wymuszenie kierunku zależności na poziomie kompilatora oraz bezpośrednie odwzorowanie na diagram pakietów UML i partycje diagramów aktywności:

```text
ZpiConnect.Web (Prezentacja: Razor Pages, sesja, zasoby PL/EN)
       │
       ▼
ZpiConnect.BusinessLogic (Logika biznesowa: serwisy, DTO, walidacja reguł)
       │
       ▼
ZpiConnect.DataAccess (Dostęp do danych: ZpiDbContext, EF Core, repozytoria)
       │
       ▼
ZpiConnect.Domain (Domena: encje, typy wartościowe, wyliczenia)
```
---

## 3. Rola poszczególnych warstw i wzorce projektowe

1. **`ZpiConnect.Web` (Warstwa Prezentacji):**
   - Wzorzec Razor Pages (`.cshtml` + `PageModel`) odwzorowujący klasy `«ServerPage»` i `«MainMenu»` z map nawigacyjnych.
   - Wzorzec PRG (Post-Redirect-Get) oraz `TempData` do jednokrotnych powiadomień Snackbar.
   - Brak logiki biznesowej i brak bezpośredniej referencji do `ZpiDbContext`.
   - Akcje spoza zakresu 4 zaimplementowanych przypadków użycia (w tym przycisk *Edytuj harmonogram* lub pozycje menu niezaimplementowanych modułów) kierują do standardowej strony błędu HTTP 404 (`Pages/Errors/NotFound`) w stylu aplikacji z akcją powrotu.

2. **`ZpiConnect.BusinessLogic` (Warstwa Logiki Biznesowej):**
   - Wzorzec Service Layer (`I...Service`) + Dependency Injection oraz DTO (`*InputDto`, `*ViewDto`, `OperationResultDto`).
   - Zawiera wszystkie walidacje (`«Validate»`), filtrowanie danych per rola oraz logikę dziedzinową.

3. **`ZpiConnect.DataAccess` (Warstwa Dostępu do Danych):**
   - EF Core (`Npgsql.EntityFrameworkCore.PostgreSQL`) w podejściu Database-First / Schema-First (bez migracji EF Core).
   - Wzorzec Repository (`I...Repository`) izolujący zapytania LINQ od serwisów i umożliwiający ich mockowanie w testach jednostkowych.

4. **`ZpiConnect.Domain` (Warstwa Domeny):**
   - Czyste encje domenowe, wyliczenia (`InterfaceLanguage`, `MaterialType`) oraz obiekt wartości (`LocalizedText`) bez zależności od frameworków zewnętrznych.

---

## 4. Struktura projektu

```text
ZpiConnect/
├── .github/
│   ├── workflows/
│   │   └── ci.yml                              # Build + UnitTests (wymagane na PR) + opcjonalny job E2E
│   ├── PULL_REQUEST_TEMPLATE.md                # Checklista przed mergem do main
│   └── CODEOWNERS                              # Oznaczenie właścicieli modułów (opcjonalne)
├── .gitignore                                  # .NET, IDE, .env, appsettings.Development.json, DocFX _site
├── .gitattributes                              # Spójne LF/CRLF (szczególnie ważne dla .sql i .sh)
├── .editorconfig                               # UTF-8, styl C#, wcięcia
├── .env.example                                # Szablon zmiennych środowiskowych Dockera
├── Directory.Build.props                       # Wspólne ustawienia: net10.0, Nullable, GenerateDocumentationFile
├── global.json                                 # Przypięta wersja .NET 10 SDK
├── docker-compose.yml                          # Kontener PostgreSQL + wolumen + init skrypty
├── README.md                                   # Szybki start projektu
├── ZpiConnect.slnx                             # Solucja .NET 10 (format XML)
│
├── database/                                   # Baza danych w Dockerze (Wariant 1: DDL + Seed)
│   ├── README.md                               # Komendy startu i resetu kontenera
│   └── init/
│       ├── 01_schema.sql                       # DDL wygenerowany z modelu bazy (tabele, enumy, indeksy, klucze)
│       └── 02_seed.sql                         # Dane testowe (konta Mock SSO, edycje, zespoły, harmonogram, materiały)
│
├── docs/                                       # Dokumentacja projektowa i jakościowa
│   ├── architecture.md                         # Opis architektury, decyzji projektowych i podziału modułów
│   ├── docfx/
│   │   ├── docfx.json                          # Konfiguracja generatora dokumentacji z komentarzy XML
│   │   ├── index.md
│   │   └── toc.yml
│   ├── diagrams/                               # Diagramy UML (Etap III: pakietów, rozmieszczenia, klas, sekwencji)
│   └── testing/                                # Przypadki testowe (P14) i raport metryk jakości kodu
│
├── src/
│   ├── ZpiConnect.Domain/                      # Warstwa 4: Encje, Enumy, ValueObjects (zero zależności NuGet)
│   │   ├── ZpiConnect.Domain.csproj
│   │   ├── Enums/
│   │   │   ├── InterfaceLanguage.cs
│   │   │   ├── MaterialType.cs
│   │   │   └── RoleName.cs
│   │   ├── ValueObjects/
│   │   │   └── LocalizedText.cs
│   │   ├── Users/
│   │   │   ├── AuthenticatedUser.cs
│   │   │   ├── Role.cs
│   │   │   ├── UserRole.cs
│   │   │   └── TeamMember.cs
│   │   ├── Events/
│   │   │   ├── ZpiEdition.cs
│   │   │   ├── EventSchedule.cs
│   │   │   ├── PresentationRoom.cs
│   │   │   ├── PresentationSlot.cs
│   │   │   ├── PresentationSlotCommitteeMember.cs
│   │   │   ├── EvaluationCommittee.cs          # wg docelowego zakresu tabel
│   │   │   └── CommitteeMember.cs              # wg docelowego zakresu tabel
│   │   └── Projects/
│   │       ├── ProjectTeam.cs
│   │       ├── Project.cs
│   │       ├── FileFormat.cs
│   │       ├── ProjectMaterial.cs
│   │       ├── ProjectFlashcard.cs
│   │       ├── Technology.cs
│   │       ├── FlashcardTechnology.cs
│   │       ├── ProjectFile.cs
│   │       └── MultimediaPresentation.cs
│   │
│   ├── ZpiConnect.DataAccess/                  # Warstwa 3: EF Core + PostgreSQL + Repozytoria (bez Migrations/)
│   │   ├── ZpiConnect.DataAccess.csproj        # Zależy od: ZpiConnect.Domain
│   │   ├── DependencyInjection.cs              # AddDataAccess(...)
│   │   ├── ZpiDbContext.cs                     # Konfiguracja mapowania do tabel Postgresa
│   │   ├── Configurations/                     # IEntityTypeConfiguration<T> per encja (czysty kod)
│   │   └── Repositories/
│   │       ├── Interfaces/
│   │       │   ├── IUserRepository.cs
│   │       │   ├── IZpiEditionRepository.cs
│   │       │   ├── IScheduleRepository.cs
│   │       │   ├── IProjectRepository.cs
│   │       │   └── IFlashcardRepository.cs
│   │       ├── UserRepository.cs
│   │       ├── ZpiEditionRepository.cs
│   │       ├── ScheduleRepository.cs
│   │       ├── ProjectRepository.cs
│   │       └── FlashcardRepository.cs
│   │
│   ├── ZpiConnect.BusinessLogic/               # Warstwa 2: Serwisy + DTO + Walidacje + Generator dokumentów
│   │   ├── ZpiConnect.BusinessLogic.csproj     # Zależy od: ZpiConnect.DataAccess, ZpiConnect.Domain
│   │   ├── DependencyInjection.cs              # AddBusinessLogic(...)
│   │   ├── DTOs/
│   │   │   ├── Common/                         # OperationResultDto, UserSessionDto
│   │   │   ├── ZpiEditions/
│   │   │   ├── Schedule/
│   │   │   └── Materials/                      # DTO listy projektów, szczegółów materiałów i fiszki
│   │   └── Services/
│   │       ├── Interfaces/
│   │       │   ├── IMockAuthService.cs
│   │       │   ├── IZpiEditionService.cs
│   │       │   ├── IScheduleService.cs
│   │       │   ├── IMaterialsService.cs
│   │       │   ├── IFlashcardService.cs
│   │       │   └── IFlashcardDocumentService.cs # Opcjonalny generator pliku fiszki do pobrania (PDF/HTML/TXT)
│   │       ├── MockAuthService.cs
│   │       ├── ZpiEditionService.cs
│   │       ├── ScheduleService.cs
│   │       ├── MaterialsService.cs
│   │       ├── FlashcardService.cs
│   │       └── FlashcardDocumentService.cs
│   │
│   └── ZpiConnect.Web/                         # Warstwa 1: ASP.NET Core Razor Pages (UI + Sesja + Zasoby)
│       ├── ZpiConnect.Web.csproj               # Zależy od: ZpiConnect.BusinessLogic (+ Domain dla DTO/enumów)
│       ├── Program.cs                          # Pipeline, sesja, lokalizacja PL/EN, obsługa statusów HTTP (404)
│       ├── appsettings.json
│       ├── appsettings.Development.json        # [Lokalne - w .gitignore] ConnectionString do Dockera
│       ├── Infrastructure/                     # SessionExtensions, filtry autoryzacji Mock SSO
│       ├── Resources/                          # [Wspólne / Podzielone per moduł] Pliki .resx (PL / EN)
│       ├── Storage/                            # Wzorcowe pliki binarne materiałów do pobierania/streamowania
│       │   └── samples/                        # (poza wwwroot, serwowane bezpiecznie przez kontroler/PageModel)
│       ├── wwwroot/
│       │   ├── css/site.css                    # Tokeny i komponenty Material Design 3
│       │   ├── js/site.js                      # Minimalny JS (modale, snackbar, chipy technologii)
│       │   └── samples/                        # Opcjonalne statyczne zasoby podglądu (np. obrazy/PDF/slajdy)
│       └── Pages/
│           ├── Shared/                         # _Layout.cshtml, _ViewImports.cshtml
│           ├── Errors/                         # NotFound.cshtml(.cs) (404 / poza zakresem prototypu)
│           ├── Index.cshtml(.cs)               # Pulpit («MainMenu»)
│           ├── MockLogin.cshtml(.cs)           # Wybór konta testowego
│           ├── ZpiEditions/                    # CRU edycja ZPI
│           ├── Schedule/                       # R odczyt harmonogramu
│           └── Materials/                      # R odczyt materiałów + CU fiszka projektowa
│
└── tests/
    ├── ZpiConnect.UnitTests/                   # Testy jednostkowe logiki biznesowej (xUnit + Moq/NSubstitute)
    │   ├── ZpiConnect.UnitTests.csproj         # Zależy od: ZpiConnect.BusinessLogic, ZpiConnect.Domain
    │   ├── ZpiEditions/
    │   ├── Schedule/
    │   └── Materials/
    │
    └── ZpiConnect.FunctionalTests/             # Testy E2E przeglądarkowe (xUnit + Selenium.WebDriver)
        ├── ZpiConnect.FunctionalTests.csproj
        ├── Infrastructure/                     # Fixture WebDrivera + mechanizm niezależności kolejności testów
        ├── ZpiEditionTests.cs
        ├── ScheduleTests.cs
        ├── MaterialsTests.cs
        └── FlashcardTests.cs                   
```

---

## 5. Rola poszczególnych warstw i wzorce projektowe

1. **`ZpiConnect.Web` (Warstwa Prezentacji):**
   - Wzorzec Razor Pages (`.cshtml` + `PageModel`) odwzorowujący klasy `«ServerPage»` i `«MainMenu»` z map nawigacyjnych.
   - Wzorzec PRG (Post-Redirect-Get) oraz `TempData` do jednokrotnych powiadomień Snackbar.
   - Brak logiki biznesowej i brak bezpośredniej referencji do `ZpiDbContext`.
   - Akcje spoza zakresu 4 zaimplementowanych przypadków użycia (w tym przycisk *Edytuj harmonogram* lub pozycje menu niezaimplementowanych modułów) kierują do standardowej strony błędu HTTP 404 (`Pages/Errors/NotFound`) w stylu aplikacji z akcją powrotu.

2. **`ZpiConnect.BusinessLogic` (Warstwa Logiki Biznesowej):**
   - Wzorzec Service Layer (`I...Service`) + Dependency Injection oraz DTO (`*InputDto`, `*ViewDto`, `OperationResultDto`).
   - Zawiera wszystkie walidacje (`«Validate»`), filtrowanie danych per rola oraz logikę dziedzinową.

3. **`ZpiConnect.DataAccess` (Warstwa Dostępu do Danych):**
   - EF Core (`Npgsql.EntityFrameworkCore.PostgreSQL`) w podejściu Database-First / Schema-First (bez migracji EF Core).
   - Wzorzec Repository (`I...Repository`) izolujący zapytania LINQ od serwisów i umożliwiający ich mockowanie w testach jednostkowych.

4. **`ZpiConnect.Domain` (Warstwa Domeny):**
   - Czyste encje domenowe, wyliczenia (`InterfaceLanguage`, `MaterialType`) oraz obiekt wartości (`LocalizedText`) bez zależności od frameworków zewnętrznych.

---

## 6. Baza danych (Docker + PostgreSQL)

- Baza danych uruchamiana jest lokalnie w kontenerze Docker (`docker-compose.yml`).
- Schemat bazy danych (`database/init/01_schema.sql`) generowany jest bezpośrednio z relacyjnego modelu bazy danych i wykonywany automatycznie przy starcie czystego kontenera wraz z danymi testowymi (`database/init/02_seed.sql`).
- Struktura użytkowników i ról oparta jest na słowniku `rola` oraz tabeli łączącej `role_uzytkownikow` (bez osobnych tabel szczegółowych dla ról pracowniczych; jedyną tabelą szczegółową jest `czlonek_zespolu` / encja `TeamMember`).
- Strategia dziedziczenia materiałów (`material_projektowy` / `fiszka_projektowa` / `plik_projektowy` / `prezentacja_multimedialna`) jest mapowana w `ZpiDbContext` zgodnie z docelowym schematem SQL (bez nadmiarowych tabel dla `ProjectPoster`).
- Wszystkie tabele stosują klucze surogatowe INT IDENTITY i nie przechowują zewnętrznych ID importowych.
- Nazwy obiektów i komentarze w bazie SQL są w języku angielskim w formacie `snake_case`.
---

## 7. Struktura testów i dokumentacji kodu

- `tests/ZpiConnect.UnitTests`: testy logiki biznesowej (xUnit + mockowanie repozytoriów), obejmujące przypadki typowe i brzegowe, uruchamiane automatycznie przy każdym Pull Requeście.
- `tests/ZpiConnect.FunctionalTests`: automatyczne testy funkcjonalne E2E (xUnit + `Selenium.WebDriver`) zaprojektowane tak, aby można było je uruchamiać w dowolnej kolejności.
- `docs/docfx/`: konfiguracja DocFX generująca dokumentację techniczną na podstawie komentarzy XML w kodzie C#.