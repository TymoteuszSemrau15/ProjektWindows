using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using MagazynProjekt.Data;
using MagazynProjekt.Exceptions;
using MagazynProjekt.Models.Entities;
using MagazynProjekt.Models.Enums;
using MagazynProjekt.Repositories.Implementations;
using MagazynProjekt.Repositories.Interfaces;
using MagazynProjekt.Services.Implementations;
using MagazynProjekt.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = projectRoot,
    WebRootPath = Path.Combine(projectRoot, "src", "MagazynProjekt", "wwwroot")
});

builder.Configuration.AddJsonFile(
    Path.Combine(projectRoot, "src", "MagazynProjekt", "appsettings.json"),
    optional: false,
    reloadOnChange: true);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("MagazynDb")));

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Konto/Logowanie";
        options.AccessDeniedPath = "/Konto/BrakDostepu";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Events.OnRedirectToLogin = context =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            }
            context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        };
    });

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("MagazynDb")));

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Kierownik", p => p.RequireClaim("rola", "KIEROWNIK", "ADMIN"));
    options.AddPolicy("Magazynier", p => p.RequireClaim("rola", "MAGAZYNIER", "KIEROWNIK", "ADMIN"));
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Kierownik", p => p.RequireClaim("rola", "KIEROWNIK", "ADMIN"));
    options.AddPolicy("Magazynier", p => p.RequireClaim("rola", "MAGAZYNIER", "KIEROWNIK", "ADMIN"));
});

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IPracownikRepository, PracownikRepository>();
builder.Services.AddScoped<ITowarRepository, TowarRepository>();
builder.Services.AddScoped<IPartiaRepository, PartiaRepository>();
builder.Services.AddScoped<IDostawaRepository, DostawaRepository>();
builder.Services.AddScoped<ISprzedazRepository, SprzedazRepository>();
builder.Services.AddScoped<IBlokadaRepository, BlokadaRepository>();
builder.Services.AddScoped<IDziennikOperacjiRepository, DziennikOperacjiRepository>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPracownikService, PracownikService>();
builder.Services.AddScoped<ITowarService, TowarService>();
builder.Services.AddScoped<IDostawaService, DostawaService>();
builder.Services.AddScoped<IMiejsceMagazynoweService, MiejsceMagazynoweService>();
builder.Services.AddScoped<ISprzedazService, SprzedazService>();
builder.Services.AddScoped<IBlokadaService, BlokadaService>();
builder.Services.AddScoped<IRaportService, RaportService>();

builder.Services.AddControllersWithViews()
    .AddRazorOptions(options =>
    {
        options.ViewLocationFormats.Insert(0, "/src/MagazynProjekt/Views/{1}/{0}.cshtml");
        options.ViewLocationFormats.Insert(1, "/src/MagazynProjekt/Views/Shared/{0}.cshtml");
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();


app.MapControllerRoute(
    name: "root",
    pattern: "",
    defaults: new { controller = "Konto", action = "Logowanie" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller}/{action=Index}/{id?}");

app.MapControllers();

try
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.ExecuteSqlRaw("ALTER TABLE pracownik DROP CONSTRAINT IF EXISTS pracownik_rola_check");
    db.Database.ExecuteSqlRaw("ALTER TABLE pracownik ADD CONSTRAINT pracownik_rola_check CHECK (rola IN ('MAGAZYNIER', 'KIEROWNIK', 'ADMIN'))");

    db.Database.ExecuteSqlRaw("ALTER TABLE towar ADD COLUMN IF NOT EXISTS dlugosc_cm NUMERIC NOT NULL DEFAULT 0");
    db.Database.ExecuteSqlRaw("ALTER TABLE towar ADD COLUMN IF NOT EXISTS szerokosc_cm NUMERIC NOT NULL DEFAULT 0");
    db.Database.ExecuteSqlRaw("ALTER TABLE towar ADD COLUMN IF NOT EXISTS wysokosc_cm NUMERIC NOT NULL DEFAULT 0");
    db.Database.ExecuteSqlRaw("ALTER TABLE miejsce_magazynowe DROP COLUMN IF EXISTS pojemnosc");
    db.Database.ExecuteSqlRaw("ALTER TABLE miejsce_magazynowe ADD COLUMN IF NOT EXISTS dlugosc_cm NUMERIC NOT NULL DEFAULT 0");
    db.Database.ExecuteSqlRaw("ALTER TABLE miejsce_magazynowe ADD COLUMN IF NOT EXISTS szerokosc_cm NUMERIC NOT NULL DEFAULT 0");
    db.Database.ExecuteSqlRaw("ALTER TABLE miejsce_magazynowe ADD COLUMN IF NOT EXISTS wysokosc_cm NUMERIC NOT NULL DEFAULT 0");

    if (!db.Pracownicy.Any(p => p.Login == "admin"))
    {
        var hasher = new PasswordHasher<Pracownik>();
        var admin = new Pracownik
        {
            Imie = "Admin",
            Nazwisko = "System",
            Stanowisko = "Administrator",
            Rola = RolaPracownika.ADMIN,
            Login = "admin",
            WymaganaZmianaHasla = false,
            Aktywne = true,
            DataUtworzenia = DateTimeOffset.UtcNow
        };
        admin.HasloHash = hasher.HashPassword(admin, "admin");
        db.Pracownicy.Add(admin);
        db.SaveChanges();
    }
}
catch (Exception ex)
{
    app.Logger.LogError(ex, "Nie udało się utworzyć konta admin.");
}

app.Run();