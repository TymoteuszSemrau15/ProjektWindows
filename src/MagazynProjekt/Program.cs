using MagazynProjekt.Data;
using MagazynProjekt.Exceptions;
using MagazynProjekt.Repositories.Implementations;
using MagazynProjekt.Repositories.Interfaces;
using MagazynProjekt.Services.Implementations;
using MagazynProjekt.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---- DbContext ---------------------------------------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("MagazynDb")));

// ---- Auth (cookie, role = Magazynier/Kierownik) ------------------------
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

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Kierownik", p => p.RequireClaim("rola", "KIEROWNIK"));
    options.AddPolicy("Magazynier", p => p.RequireClaim("rola", "MAGAZYNIER", "KIEROWNIK"));
});

// ---- Repositories --------------------------------------------------------
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IPracownikRepository, PracownikRepository>();
builder.Services.AddScoped<ITowarRepository, TowarRepository>();
builder.Services.AddScoped<IPartiaRepository, PartiaRepository>();
builder.Services.AddScoped<IDostawaRepository, DostawaRepository>();
builder.Services.AddScoped<ISprzedazRepository, SprzedazRepository>();
builder.Services.AddScoped<IBlokadaRepository, BlokadaRepository>();
builder.Services.AddScoped<IDziennikOperacjiRepository, DziennikOperacjiRepository>();

// ---- Services ------------------------------------------------------------
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPracownikService, PracownikService>();
builder.Services.AddScoped<ITowarService, TowarService>();
builder.Services.AddScoped<IDostawaService, DostawaService>();
builder.Services.AddScoped<ISprzedazService, SprzedazService>();
builder.Services.AddScoped<IBlokadaService, BlokadaService>();
builder.Services.AddScoped<IRaportService, RaportService>();

builder.Services.AddControllersWithViews();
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
else
{
    app.UseExceptionHandler("/Blad");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Konto}/{action=Logowanie}/{id?}");
app.MapControllers(); // api controllers z [Route("api/...")]

app.Run();