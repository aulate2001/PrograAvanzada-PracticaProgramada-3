using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PracticaProgramada3.Data;
using PracticaProgramada3.Filters;
using PracticaProgramada3.Repositorios;
using PracticaProgramada3.Repositorios.Interfaces;
using PracticaProgramada3.Services;
using PracticaProgramada3.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// controladores, filtros globales y json
builder.Services.AddControllersWithViews(options =>
{
    // token antiforgery en post, put y delete (en ajax va por header)
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    // errores de la api a json sin datos internos
    options.Filters.Add<ManejoExcepcionesFilter>();
})
.AddJsonOptions(options =>
    // los estados viajan como texto, ej "EnReparacion"
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");

// base de datos
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// autenticacion y roles de la plantilla
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
    options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

// repositorios
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IOrdenRepository, OrdenRepository>();
builder.Services.AddScoped<ITipoServicioRepository, TipoServicioRepository>();

// servicios
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IOrdenService, OrdenService>();
builder.Services.AddScoped<ITipoServicioService, TipoServicioService>();

// la api responde 401 y 403 en vez de redirigir al login
builder.Services.ConfigureApplicationCookie(options =>
{
    options.AccessDeniedPath = "/Acceso/Denegado";

    options.Events.OnRedirectToLogin = contexto =>
    {
        if (contexto.Request.Path.StartsWithSegments("/api"))
        {
            contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        }

        contexto.Response.Redirect(contexto.RedirectUri);
        return Task.CompletedTask;
    };

    options.Events.OnRedirectToAccessDenied = contexto =>
    {
        if (contexto.Request.Path.StartsWithSegments("/api"))
        {
            contexto.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        }

        contexto.Response.Redirect(contexto.RedirectUri);
        return Task.CompletedTask;
    };
});

var app = builder.Build();

// roles, usuarios y datos de ejemplo
await InicializadorRoles.InicializarAsync(app.Services);
await DatosIniciales.InicializarAsync(app.Services);

if (!app.Environment.IsDevelopment())
{
    // 500 en vistas mvc
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// 404 y otros codigos en vistas, la api responde sin html
app.UseWhen(
    contexto => !contexto.Request.Path.StartsWithSegments("/api"),
    rama => rama.UseStatusCodePagesWithReExecute("/Home/Estado/{0}"));

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// paginas de login de identity
app.MapRazorPages();

app.Run();
