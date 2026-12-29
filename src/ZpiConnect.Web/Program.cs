using System.Globalization;
using Microsoft.AspNetCore.Localization;
using ZpiConnect.BusinessLogic;

var builder = WebApplication.CreateBuilder(args);

// Lokalizacja PL / EN (zasoby w Resources/SharedResource*.resx)
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

// Rejestracja MVC wraz ze wsparciem lokalizacji widoków i adnotacji
builder.Services
    .AddControllersWithViews()
    .AddViewLocalization()
    .AddDataAnnotationsLocalization();

// Sesja HTTP na potrzeby Mock SSO
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Odczyt ciągu połączenia i rejestracja warstw BusinessLogic + DataAccess
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Brak ciągu połączenia DefaultConnection w konfiguracji.");
builder.Services.AddBusinessLogic(connectionString);

var app = builder.Build();

// Automatyczne wykonanie migracji EF Core oraz seedera przy uruchomieniu
await app.Services.InitializeApplicationDatabaseAsync();

// Konfiguracja kultur PL (domyślna) oraz EN z cookie jako pierwszym źródłem
var supportedCultures = new[] { new CultureInfo("pl"), new CultureInfo("en") };
var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("pl"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures,
    RequestCultureProviders = [new CookieRequestCultureProvider()]
};

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStatusCodePagesWithReExecute("/Errors/HttpError", "?code={0}"); // podpiecie oblugi błędów 404 i 403
app.UseRequestLocalization(localizationOptions);
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
