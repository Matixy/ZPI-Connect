using ZpiConnect.BusinessLogic;

var builder = WebApplication.CreateBuilder(args);

// Rejestracja MVC
builder.Services.AddControllersWithViews();

// Odczyt ciągu połączenia i rejestracja warstw BusinessLogic + DataAccess
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Brak ciągu połączenia DefaultConnection w konfiguracji.");
builder.Services.AddBusinessLogic(connectionString);

var app = builder.Build();

// Automatyczne wykonanie migracji EF Core oraz seedera przy uruchomieniu
await app.Services.InitializeApplicationDatabaseAsync();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
