using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using ZpiConnect.FunctionalTests.Infrastructure;

namespace ZpiConnect.FunctionalTests;

/// <summary>
/// Automatyczne testy funkcjonalne E2E dla przypadku użycia R odczyt harmonogramu (TC-SCH-01..TC-SCH-05).
/// </summary>
[Collection("SeleniumE2E")]
public class ScheduleE2ETests : SeleniumTestBase
{
    private const string OrganizerEmail = "anna.nowak@pwr.edu.pl";
    private const string StudentEmail = "tomasz.kowalski@student.pwr.edu.pl";
    private const string CommissionMemberEmail = "adam.nowak@pwr.edu.pl";
    private const string CommissionChairEmail = "kamil.nowak@pwr.edu.pl";
    private const string SupervisorEmail = "marek.nowak@pwr.edu.pl";

    [Fact]
    public void TC_SCH_01_OrganizerSeesFiveColumnsThreeSlotsAndEditReturnFlow()
    {
        SignInAs(OrganizerEmail);
        NavigateTo("/Schedule");
        EnsureEditionSelected("2026/2027");

        Assert.Equal(5, Driver.FindElements(By.CssSelector("table.data-table thead th")).Count);
        Assert.Equal(3, Driver.FindElements(By.CssSelector("table.data-table tbody tr")).Count);
        Assert.NotEmpty(Driver.FindElements(By.CssSelector("a[href*='selectEdition=true']")));

        // Warunkowy przycisk Edytuj harmonogram -> HTTP 404 -> powrót na harmonogram 2026/2027
        var editScheduleBtn = WaitVisible(By.CssSelector("main.main-content a[href*='/Errors/NotFound']"));
        editScheduleBtn.Click();

        Assert.Contains("404", WaitVisible(By.CssSelector(".error-card__code")).Text);
        Driver.FindElement(By.CssSelector(".error-card a.m3-btn--filled")).Click();

        Assert.Contains("2026/2027", WaitVisible(By.CssSelector("h1.page-header__title")).Text);
        Assert.Contains("/Schedule", Driver.Url);
    }

    [Fact]
    public void TC_SCH_02_TeamMemberSeesThreeColumnsOneSlotAndNoEditButton()
    {
        SignInAs(StudentEmail);
        NavigateTo("/Schedule");
        EnsureEditionSelected("2026/2027");

        Assert.Equal(3, Driver.FindElements(By.CssSelector("table.data-table thead th")).Count);
        Assert.Single(Driver.FindElements(By.CssSelector("table.data-table tbody tr")));
        Assert.Empty(Driver.FindElements(By.CssSelector("main.main-content a[href*='/Errors/NotFound']")));
        Assert.Contains("C-13, S. 1.25", Driver.FindElement(By.CssSelector("table.data-table tbody")).Text);
    }

    [Theory]
    [InlineData(CommissionMemberEmail)]
    [InlineData(CommissionChairEmail)]
    public void TC_SCH_03_CommissionRolesSeeFiveColumnsTwoAssignedSlotsAndNoEditButton(string email)
    {
        SignInAs(email);
        NavigateTo("/Schedule");
        EnsureEditionSelected("2026/2027");

        Assert.Equal(5, Driver.FindElements(By.CssSelector("table.data-table thead th")).Count);
        Assert.Equal(2, Driver.FindElements(By.CssSelector("table.data-table tbody tr")).Count);
        Assert.Empty(Driver.FindElements(By.CssSelector("main.main-content a[href*='/Errors/NotFound']")));
    }

    [Fact]
    public void TC_SCH_04_ChangeEditionToArchivedShowsEmptyStateAndCancelPreservesView()
    {
        SignInAs(OrganizerEmail);
        NavigateTo("/Schedule");
        EnsureEditionSelected("2025/2026");

        Assert.Contains("2025/2026", WaitVisible(By.CssSelector("h1.page-header__title")).Text);
        Assert.Contains("Brak dostępnych terminów pokazów", WaitVisible(By.CssSelector(".empty-state")).Text);

        // Otwórz modal, zmień wybór w select, ale kliknij Anuluj
        Driver.FindElement(By.CssSelector("a[href*='selectEdition=true']")).Click();
        var select = new SelectElement(WaitVisible(By.Id("schedule-edition-select")));
        select.SelectByText("2026/2027");
        Driver.FindElement(By.CssSelector(".m3-modal__footer a.m3-btn--outlined")).Click();

        Assert.Contains("2025/2026", WaitVisible(By.CssSelector("h1.page-header__title")).Text);
    }

    [Fact]
    public void TC_SCH_05_SupervisorBlockedAndInvalidEditionShowsSnackbar()
    {
        // 1. Opiekun nie widzi Harmonogramu w menu i dostaje 403
        SignInAs(SupervisorEmail);
        Assert.Empty(Driver.FindElements(By.CssSelector("nav.nav-list a[href='/Schedule']")));

        NavigateTo("/Schedule");
        Assert.Contains("403", WaitVisible(By.CssSelector(".error-card__code")).Text);

        // 2. Błędne editionId dla Organizatora -> redirect + Snackbar błędu
        SignInAs(OrganizerEmail);
        NavigateTo("/Schedule?editionId=9999");
        Assert.Contains("Nie znaleziono", WaitVisible(By.CssSelector(".snackbar--error .snackbar__text")).Text);
    }

    private void EnsureEditionSelected(string academicYear)
    {
        var heading = WaitVisible(By.CssSelector("h1.page-header__title")).Text;
        if (heading.Contains(academicYear))
        {
            return;
        }

        Driver.FindElement(By.CssSelector("a[href*='selectEdition=true']")).Click();
        var select = new SelectElement(WaitVisible(By.Id("schedule-edition-select")));
        select.SelectByText(academicYear);
        Driver.FindElement(By.CssSelector(".m3-modal__footer button[type='submit']")).Click();
        Wait.Until(driver => driver.FindElement(By.CssSelector("h1.page-header__title")).Text.Contains(academicYear));
    }
}
