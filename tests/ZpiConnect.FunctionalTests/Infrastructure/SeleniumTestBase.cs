using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace ZpiConnect.FunctionalTests.Infrastructure;

/// <summary>
/// Definicja kolekcji xUnit wymuszająca sekwencyjne uruchamianie testów E2E współdzielących jedną bazę danych.
/// </summary>
[CollectionDefinition("SeleniumE2E", DisableParallelization = true)]
public sealed class SeleniumE2ECollection;

/// <summary>
/// Bazowa klasa dla automatycznych testów przeglądarkowych Selenium (świeża sesja przeglądarki per test).
/// Obsługuje zmienne środowiskowe: ZPI_BASE_URL (domyślnie http://localhost:5070) oraz ZPI_HEADLESS (domyślnie true).
/// </summary>
public abstract class SeleniumTestBase : IDisposable
{
    protected readonly string BaseUrl;
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected SeleniumTestBase()
    {
        BaseUrl = (Environment.GetEnvironmentVariable("ZPI_BASE_URL") ?? "http://localhost:5070").TrimEnd('/');
        var headless = !string.Equals(
            Environment.GetEnvironmentVariable("ZPI_HEADLESS"),
            "false",
            StringComparison.OrdinalIgnoreCase);

        var options = new ChromeOptions();
        options.AddArgument("--window-size=1440,1024");
        options.AddArgument("--disable-gpu");
        options.AddArgument("--no-sandbox");
        if (headless)
        {
            options.AddArgument("--headless=new");
        }

        Driver = new ChromeDriver(options);
        Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        Wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
    }

    /// <summary>
    /// Nawiguje do względnej ścieżki aplikacji.
    /// </summary>
    protected void NavigateTo(string relativePath)
    {
        var path = relativePath.StartsWith('/') ? relativePath : $"/{relativePath}";
        Driver.Navigate().GoToUrl($"{BaseUrl}{path}");
    }

    /// <summary>
    /// Czeka, aż element będzie widoczny i zwraca go.
    /// </summary>
    protected IWebElement WaitVisible(By locator) =>
        Wait.Until(driver =>
        {
            var elements = driver.FindElements(locator);
            return elements.FirstOrDefault(e => e.Displayed);
        }) ?? throw new NoSuchElementException($"Nie znaleziono widocznego elementu: {locator}");

    /// <summary>
    /// Przełącza język interfejsu na wskazany kod ("pl" lub "en").
    /// </summary>
    protected void SwitchLanguage(string cultureCode)
    {
        var input = Wait.Until(driver =>
            driver.FindElements(By.CssSelector($"form[action*='SetLanguage'] input[name='culture'][value='{cultureCode}']"))
                .FirstOrDefault())
            ?? throw new NoSuchElementException($"Brak przycisku języka: {cultureCode}");

        var button = input.FindElement(By.XPath("./ancestor::form//button[@type='submit']"));
        button.Click();
        Wait.Until(driver => driver.FindElement(By.TagName("html")).GetAttribute("lang") == cultureCode);
    }

    /// <summary>
    /// Loguje użytkownika poprzez Mock SSO po adresie e-mail i wymusza język polski dla spójnych asercji.
    /// </summary>
    protected void SignInAs(string email, string language = "pl")
    {
        NavigateTo("/Auth/MockLogin");
        WaitVisible(By.CssSelector(".auth-card"));
        DismissSnackbarIfVisible();

        var accountCard = Driver.FindElements(By.CssSelector(".account-item"))
                              .FirstOrDefault(item => item.Text.Contains(email, StringComparison.OrdinalIgnoreCase))
                          ?? throw new InvalidOperationException($"Nie znaleziono konta Mock SSO dla adresu: {email}");

        var submitButton = accountCard.FindElement(By.CssSelector("button[type='submit']"));
        ((IJavaScriptExecutor)Driver).ExecuteScript(
            "arguments[0].scrollIntoView({ block: 'center', behavior: 'instant' });",
            submitButton);
        submitButton.Click();

        Wait.Until(driver => !driver.Url.Contains("/Auth/MockLogin", StringComparison.OrdinalIgnoreCase));

        var currentLang = Driver.FindElement(By.TagName("html")).GetAttribute("lang");
        if (!string.Equals(currentLang, language, StringComparison.OrdinalIgnoreCase))
        {
            SwitchLanguage(language);
        }

        DismissSnackbarIfVisible();
    }

    /// <summary>
    /// Ustawia wartość kontrolki datetime-local w sposób niezależny od lokalizacji systemu operacyjnego i przeglądarki.
    /// </summary>
    protected void SetDateTimeLocal(By locator, string isoDateTime)
    {
        var element = WaitVisible(locator);
        ((IJavaScriptExecutor)Driver).ExecuteScript(
            "arguments[0].value = arguments[1]; arguments[0].dispatchEvent(new Event('input', { bubbles: true })); arguments[0].dispatchEvent(new Event('change', { bubbles: true }));",
            element,
            isoDateTime);
    }

    /// <summary>
    /// Zamyka widoczny Snackbar przyciskiem akcji.
    /// </summary>
    protected void DismissSnackbarIfVisible()
    {
        var action = Driver.FindElements(By.CssSelector("label.snackbar__action")).FirstOrDefault(e => e.Displayed);
        action?.Click();
    }

    public void Dispose()
    {
        Driver.Quit();
        Driver.Dispose();
        GC.SuppressFinalize(this);
    }
}
