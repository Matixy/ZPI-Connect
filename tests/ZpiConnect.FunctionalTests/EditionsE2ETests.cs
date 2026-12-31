using System.Text.RegularExpressions;
using OpenQA.Selenium;
using ZpiConnect.FunctionalTests.Infrastructure;

namespace ZpiConnect.FunctionalTests;

/// <summary>
/// Automatyczne testy funkcjonalne E2E dla przypadku użycia CRU edycja ZPI (TC-ED-01..TC-ED-06).
/// </summary>
[Collection("SeleniumE2E")]
public class EditionsE2ETests : SeleniumTestBase
{
    private const string OrganizerEmail = "anna.nowak@pwr.edu.pl";
    private const string StudentEmail = "tomasz.kowalski@student.pwr.edu.pl";

    [Fact]
    public void TC_ED_01_ListDisplaysActiveEditionWithEditButtonAndArchivedWithout()
    {
        SignInAs(OrganizerEmail);
        NavigateTo("/Editions");

        var rows = Driver.FindElements(By.CssSelector("table.data-table tbody tr"));
        var activeRow = rows.FirstOrDefault(r => r.Text.Contains("2026/2027"));
        var archivedRow = rows.FirstOrDefault(r => r.Text.Contains("2025/2026"));

        Assert.NotNull(activeRow);
        Assert.NotNull(archivedRow);
        Assert.NotEmpty(activeRow.FindElements(By.CssSelector("a[href*='editId=']")));
        Assert.Empty(archivedRow.FindElements(By.CssSelector("a[href*='editId=']")));
    }

    [Fact]
    public void TC_ED_02_CreateNewEditionDisplaysSnackbarAndAddsRow()
    {
        SignInAs(OrganizerEmail);
        NavigateTo("/Editions");

        // Dynamiczny wybór pierwszego wolnego roku akademickiego (powtarzalność testu)
        var maxStartYear = Driver.FindElements(By.CssSelector("table.data-table tbody tr td:first-child"))
            .Select(td => Regex.Match(td.Text, @"^(\d{4})/(\d{4})$"))
            .Where(m => m.Success)
            .Select(m => int.Parse(m.Groups[1].Value))
            .DefaultIfEmpty(2026)
            .Max();

        var newStartYear = maxStartYear + 1;
        var newAcademicYear = $"{newStartYear}/{newStartYear + 1}";

        WaitVisible(By.CssSelector("a[href*='modal=create']")).Click();
        WaitVisible(By.CssSelector(".m3-modal[role='dialog']"));

        Driver.FindElement(By.Id("edition-academic-year")).SendKeys(newAcademicYear);
        SetDateTimeLocal(By.Id("edition-materials-deadline"), $"{newStartYear + 1}-06-04T23:59");
        SetDateTimeLocal(By.Id("edition-grades-deadline"), $"{newStartYear + 1}-06-18T18:00");
        Driver.FindElement(By.CssSelector(".m3-modal__footer button[type='submit']")).Click();

        var snackbar = WaitVisible(By.CssSelector(".snackbar__text"));
        Assert.Contains(newAcademicYear, snackbar.Text);
        Assert.Contains("pomyślnie zapisana", snackbar.Text);

        DismissSnackbarIfVisible();
        var tableText = Driver.FindElement(By.CssSelector("table.data-table tbody")).Text;
        Assert.Contains(newAcademicYear, tableText);
    }

    [Fact]
    public void TC_ED_03_CreateValidationErrorsKeepModalOpen()
    {
        SignInAs(OrganizerEmail);
        NavigateTo("/Editions");

        // 1. Puste pola
        WaitVisible(By.CssSelector("a[href*='modal=create']")).Click();
        WaitVisible(By.CssSelector(".m3-modal__footer button[type='submit']")).Click();

        WaitVisible(By.CssSelector("#edition-academic-year-msg .field__error-inline"));
        Assert.NotEmpty(Driver.FindElements(By.CssSelector("#edition-materials-msg .field__error-inline")));
        Assert.NotEmpty(Driver.FindElements(By.CssSelector("#edition-grades-msg .field__error-inline")));

        // 2. Zły format RRRR/(RRRR+1)
        Driver.FindElement(By.Id("edition-academic-year")).SendKeys("2026/2028");
        SetDateTimeLocal(By.Id("edition-materials-deadline"), "2028-06-04T23:59");
        SetDateTimeLocal(By.Id("edition-grades-deadline"), "2028-06-18T18:00");
        Driver.FindElement(By.CssSelector(".m3-modal__footer button[type='submit']")).Click();

        Wait.Until(driver =>
            driver.FindElements(By.CssSelector("#edition-academic-year-msg .field__error-inline"))
                .Any(e => e.Text.Contains("RRRR/RRRR")));

        // 3. Duplikat istniejącej edycji
        var yearInput = Driver.FindElement(By.Id("edition-academic-year"));
        yearInput.Clear();
        yearInput.SendKeys("2026/2027");
        Driver.FindElement(By.CssSelector(".m3-modal__footer button[type='submit']")).Click();

        Wait.Until(driver =>
            driver.FindElements(By.CssSelector("#edition-academic-year-msg .field__error-inline"))
                .Any(e => e.Text.Contains("już istnieje")));    }

    [Fact]
    public void TC_ED_04_EditActiveEditionValidatesAndSavesThenRestoresOriginal()
    {
        SignInAs(OrganizerEmail);
        NavigateTo("/Editions");

        var editLink = Driver.FindElements(By.CssSelector("table.data-table tbody tr"))
            .First(r => r.Text.Contains("2026/2027"))
            .FindElement(By.CssSelector("a[href*='editId=']"));
        var editHref = editLink.GetAttribute("href")!;
        editLink.Click();

        WaitVisible(By.CssSelector(".m3-modal[role='dialog']"));
        Assert.NotNull(Driver.FindElement(By.Id("edition-academic-year")).GetAttribute("readonly"));

        var originalMaterials = Driver.FindElement(By.Id("edition-materials-deadline")).GetAttribute("value")!;
        var originalGrades = Driver.FindElement(By.Id("edition-grades-deadline")).GetAttribute("value")!;

        try
        {
            // Błędna kolejność dat -> modal zostaje otwarty z błędem inline
            SetDateTimeLocal(By.Id("edition-materials-deadline"), "2027-06-04T23:59");
            SetDateTimeLocal(By.Id("edition-grades-deadline"), "2027-06-04T18:00");
            Driver.FindElement(By.CssSelector(".m3-modal__footer button[type='submit']")).Click();

            var error = WaitVisible(By.CssSelector("#edition-grades-msg .field__error-inline"));
            Assert.Contains("późniejszy", error.Text);

            // Poprawny zapis
            SetDateTimeLocal(By.Id("edition-grades-deadline"), "2027-06-21T18:00");
            Driver.FindElement(By.CssSelector(".m3-modal__footer button[type='submit']")).Click();

            Assert.Contains("2026/2027", WaitVisible(By.CssSelector(".snackbar__text")).Text);
            Assert.Contains("2027-06-21 18:00", Driver.FindElement(By.CssSelector("table.data-table tbody")).Text);
        }
        finally
        {
            // Sprzątanie stanu: przywrócenie pierwotnych terminów edycji 2026/2027
            Driver.Navigate().GoToUrl(editHref);
            WaitVisible(By.CssSelector(".m3-modal[role='dialog']"));
            SetDateTimeLocal(By.Id("edition-materials-deadline"), originalMaterials);
            SetDateTimeLocal(By.Id("edition-grades-deadline"), originalGrades);
            Driver.FindElement(By.CssSelector(".m3-modal__footer button[type='submit']")).Click();
            WaitVisible(By.CssSelector(".snackbar__text"));
        }
    }

    [Fact]
    public void TC_ED_05_CancelArchivedEditAndUnauthorizedAccessAreHandled()
    {
        // 1. Anulowanie bez zapisu
        SignInAs(OrganizerEmail);
        NavigateTo("/Editions");
        var originalRowText = Driver.FindElements(By.CssSelector("table.data-table tbody tr"))
            .First(r => r.Text.Contains("2026/2027")).Text;

        Driver.FindElements(By.CssSelector("table.data-table tbody tr"))
            .First(r => r.Text.Contains("2026/2027"))
            .FindElement(By.CssSelector("a[href*='editId=']")).Click();
        WaitVisible(By.CssSelector(".m3-modal[role='dialog']"));
        SetDateTimeLocal(By.Id("edition-grades-deadline"), "2027-09-01T18:00");
        Driver.FindElement(By.CssSelector(".m3-modal__footer a.m3-btn--outlined")).Click();

        var afterCancelText = Driver.FindElements(By.CssSelector("table.data-table tbody tr"))
            .First(r => r.Text.Contains("2026/2027")).Text;
        Assert.Equal(originalRowText, afterCancelText);

        // 2. Próba edycji archiwalnej edycji (2025/2026 ma Id = 1 w seedzie)
        NavigateTo("/Editions?editId=1");
        Assert.Contains("tylko do odczytu", WaitVisible(By.CssSelector(".snackbar--error .snackbar__text")).Text);

        // 3. Próba dostępu przez studenta -> HTTP 403
        SignInAs(StudentEmail);
        NavigateTo("/Editions");
        Assert.Contains("403", WaitVisible(By.CssSelector(".error-card__code")).Text);
    }

    [Fact]
    public void TC_ED_06_LanguageSwitchTranslatesEditionsViewAndModal()
    {
        SignInAs(OrganizerEmail);
        NavigateTo("/Editions");

        try
        {
            SwitchLanguage("en");
            Assert.Contains("ZPI Editions", WaitVisible(By.CssSelector("h1.page-header__title")).Text);
            Assert.Contains("Add new edition", Driver.FindElement(By.CssSelector("a[href*='modal=create']")).Text);

            Driver.FindElement(By.CssSelector("a[href*='modal=create']")).Click();
            Assert.Contains("Add new ZPI edition", WaitVisible(By.Id("edition-modal-title")).Text);
            Driver.FindElement(By.CssSelector(".m3-modal__footer button[type='submit']")).Click();
            Assert.Contains("required", WaitVisible(By.CssSelector("#edition-academic-year-msg .field__error-inline")).Text);
        }
        finally
        {
            // Zamkniecie modala i przywrócenie języka PL w bazie dla konta Organizatora
            NavigateTo("/Editions");
            SwitchLanguage("pl");
        }
    }
}
