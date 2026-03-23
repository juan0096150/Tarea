using Microsoft.EntityFrameworkCore;
using TareasApp.Data;

// ─── Configuración de servicios ───────────────────────────────────────────────
var builder = WebApplication.CreateBuilder(args);

// Registrar MVC (Controllers + Views + Razor Pages)
builder.Services.AddControllersWithViews();

// ── Base de datos InMemory (ideal para desarrollo y pruebas) ──────────────────
// No requiere SQL Server instalado. Los datos se pierden al reiniciar la app.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("TareasDB"));

// ── Para usar SQL Server en producción, reemplaza las líneas anteriores con: ──
// builder.Services.AddDbContext<AppDbContext>(options =>
//     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// Y agrega en appsettings.json:
// "ConnectionStrings": {
//   "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TareasDB;Trusted_Connection=True;"
// }
// ─────────────────────────────────────────────────────────────────────────────

var app = builder.Build();

// ─── Seed de datos iniciales ─────────────────────────────────────────────────
// Solo necesario en InMemory: creamos la BD y la poblamos con datos de prueba.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated(); // Ejecuta OnModelCreating → HasData()
}

// ─── Pipeline de middleware ───────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();   // wwwroot: CSS, JS, imágenes
app.UseRouting();
app.UseAuthorization();

// Ruta por defecto: /Tareas/Index al entrar a la app
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Tareas}/{action=Index}/{id?}");

app.Run();