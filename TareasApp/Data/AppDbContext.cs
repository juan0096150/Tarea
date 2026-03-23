using Microsoft.EntityFrameworkCore;
using TareasApp.Models;

namespace TareasApp.Data;

/// <summary>
/// DbContext es el puente entre las clases C# y la base de datos.
/// Hereda de DbContext (Entity Framework Core).
/// </summary>
public class AppDbContext : DbContext
{
    // Inyección de opciones desde Program.cs (InMemory o SQL Server)
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    /// <summary>
    /// DbSet representa la tabla "Tareas" en la base de datos.
    /// Permite hacer consultas LINQ y operaciones CRUD sobre ella.
    /// </summary>
    public DbSet<Tarea> Tareas { get; set; }

    /// <summary>
    /// Seed de datos iniciales para facilitar las pruebas.
    /// Solo se ejecuta cuando se crea la base de datos por primera vez.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Tarea>().HasData(
            new Tarea { Id = 1, Titulo = "Aprender ASP.NET Core MVC",    Completada = true,  FechaCreacion = DateTime.Now.AddDays(-5) },
            new Tarea { Id = 2, Titulo = "Implementar Entity Framework",  Completada = true,  FechaCreacion = DateTime.Now.AddDays(-3) },
            new Tarea { Id = 3, Titulo = "Crear vistas con Razor",        Completada = false, FechaCreacion = DateTime.Now.AddDays(-1) },
            new Tarea { Id = 4, Titulo = "Publicar el proyecto en Azure", Completada = false, FechaCreacion = DateTime.Now         }
        );
    }
}