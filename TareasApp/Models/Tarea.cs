using System.ComponentModel.DataAnnotations;

namespace TareasApp.Models;

/// <summary>
/// Modelo que representa una tarea en el sistema.
/// EF Core usará esta clase para crear la tabla en la base de datos.
/// </summary>
public class Tarea
{
    /// <summary>
    /// Clave primaria. EF Core la auto-incrementa por convención.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Título descriptivo de la tarea.
    /// [Required] genera validación automática en el formulario.
    /// [StringLength] limita el tamaño para evitar datos inválidos.
    /// </summary>
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(200, MinimumLength = 3,
        ErrorMessage = "El título debe tener entre 3 y 200 caracteres.")]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    /// <summary>
    /// Indica si la tarea fue completada.
    /// Valor predeterminado: false (pendiente).
    /// </summary>
    [Display(Name = "¿Completada?")]
    public bool Completada { get; set; } = false;

    /// <summary>
    /// Fecha de creación. Se asigna automáticamente al crear.
    /// </summary>
    [Display(Name = "Creada el")]
    [DataType(DataType.Date)]
    public DateTime FechaCreacion { get; set; } = DateTime.Now;
}