using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//Facilitando acceso a configuración si cambios:
//1. Servicios MVC (controladores y vistas Razor)
builder.Services.AddControllersWithViews();

//2. DbContext con SQL Server (de appsettings.json)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//3. Autenticación por cookies (sesión expira en 10 min)
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Account/Login";          // redirección al no estar logueado
        options.AccessDeniedPath = "/Account/AccessDenied"; // página de acceso denegado
        options.ExpireTimeSpan = TimeSpan.FromMinutes(10);  // expira en 10 min
        options.SlidingExpiration = true;              // renueva si hay actividad
    });

builder.Services.AddAuthorization();

var app = builder.Build();

//4. Crea DB y tablas si no existen (prueba alternativa a migraciones para facilitar como una demo)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated(); // crea base y tabla Usuarios si no existen
}

//5. Configuración del pipeline HTTP
if (!app.Environment.IsDevelopment()) //PROBAR AMBIENTE PROD LUEGO CON TIEMPO
{
    app.UseExceptionHandler("/Home/Error"); // página de error
    app.UseHsts();                          // seguridad HSTS (HTTPS estricto)
}

app.UseHttpsRedirection(); // fuerza HTTPS
app.UseStaticFiles();      // uso CSS, JS, imágenes

app.UseRouting();

//6. Orden correcto, primero autenticación, luego autorización
app.UseAuthentication();
app.UseAuthorization();

//7. Ruta MVC (convención por defecto)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
