using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TareasApp.Data;
using TareasApp.Models;

namespace TareasApp.Controllers;

/// <summary>
/// TareasController maneja todas las solicitudes HTTP relacionadas con las tareas.
/// Hereda de Controller para tener acceso a las vistas Razor y al modelo.
/// </summary>
public class TareasController : Controller
{
    // ─── Inyección de dependencias ────────────────────────────────────────────
    // El DbContext se inyecta automáticamente desde Program.cs.
    // Esto permite cambiar la base de datos sin tocar el controlador.
    private readonly AppDbContext _context;

    public TareasController(AppDbContext context)
    {
        _context = context;
    }

    // ─────────────────────────────────────────────────────────────────────────
    // GET /Tareas  o  GET /Tareas?filtro=pendientes|completadas
    // Lista todas las tareas con filtro opcional.
    // ─────────────────────────────────────────────────────────────────────────
    public async Task<IActionResult> Index(string? filtro)
    {
        // Guardamos el filtro activo para resaltarlo en la vista
        ViewBag.FiltroActual = filtro;

        // Consulta base: todas las tareas, ordenadas por fecha de creación
        IQueryable<Tarea> query = _context.Tareas.OrderByDescending(t => t.FechaCreacion);

        // Aplicar filtro si viene en la URL
        query = filtro switch
        {
            "completadas" => query.Where(t => t.Completada),
            "pendientes"  => query.Where(t => !t.Completada),
            _             => query   // "todas" o sin filtro
        };

        var tareas = await query.ToListAsync();

        // Contadores para el resumen superior
        ViewBag.TotalTareas      = await _context.Tareas.CountAsync();
        ViewBag.TotalCompletadas = await _context.Tareas.CountAsync(t => t.Completada);
        ViewBag.TotalPendientes  = await _context.Tareas.CountAsync(t => !t.Completada);

        return View(tareas);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // GET /Tareas/Create
    // Muestra el formulario vacío para crear una nueva tarea.
    // ─────────────────────────────────────────────────────────────────────────
    public IActionResult Create()
    {
        return View();
    }

    // ─────────────────────────────────────────────────────────────────────────
    // POST /Tareas/Create
    // Recibe el formulario, valida y guarda la nueva tarea.
    // [ValidateAntiForgeryToken] protege contra ataques CSRF.
    // [Bind] limita qué campos se pueden recibir del formulario (seguridad).
    // ─────────────────────────────────────────────────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Titulo,Completada")] Tarea tarea)
    {
        if (ModelState.IsValid)
        {
            tarea.FechaCreacion = DateTime.Now;
            _context.Add(tarea);
            await _context.SaveChangesAsync();

            TempData["Exito"] = $"✅ La tarea \"{tarea.Titulo}\" fue creada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // Si hay errores de validación, regresamos el formulario con los errores
        return View(tarea);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // GET /Tareas/Edit/5
    // Busca la tarea por ID y muestra el formulario de edición.
    // ─────────────────────────────────────────────────────────────────────────
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var tarea = await _context.Tareas.FindAsync(id);

        if (tarea == null)
            return NotFound();

        return View(tarea);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // POST /Tareas/Edit/5
    // Recibe el formulario editado, valida y actualiza la tarea.
    // ─────────────────────────────────────────────────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Titulo,Completada,FechaCreacion")] Tarea tarea)
    {
        if (id != tarea.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(tarea);
                await _context.SaveChangesAsync();

                TempData["Exito"] = $"✅ La tarea \"{tarea.Titulo}\" fue actualizada correctamente.";
            }
            catch (DbUpdateConcurrencyException)
            {
                // Manejo de concurrencia: si otro usuario eliminó la tarea mientras editabas
                if (!await _context.Tareas.AnyAsync(t => t.Id == id))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(tarea);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // GET /Tareas/Delete/5
    // Muestra la pantalla de confirmación antes de eliminar.
    // ─────────────────────────────────────────────────────────────────────────
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var tarea = await _context.Tareas.FirstOrDefaultAsync(t => t.Id == id);

        if (tarea == null)
            return NotFound();

        return View(tarea);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // POST /Tareas/Delete/5
    // Confirma y ejecuta la eliminación definitiva.
    // ─────────────────────────────────────────────────────────────────────────
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var tarea = await _context.Tareas.FindAsync(id);

        if (tarea != null)
        {
            _context.Tareas.Remove(tarea);
            await _context.SaveChangesAsync();
            TempData["Exito"] = $"🗑️ La tarea \"{tarea.Titulo}\" fue eliminada correctamente.";
        }

        return RedirectToAction(nameof(Index));
    }

    // ─────────────────────────────────────────────────────────────────────────
    // POST /Tareas/ToggleCompletada/5  (acción rápida desde la lista)
    // Cambia el estado completada/pendiente sin abrir el formulario de edición.
    // ─────────────────────────────────────────────────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleCompletada(int id)
    {
        var tarea = await _context.Tareas.FindAsync(id);

        if (tarea == null)
            return NotFound();

        tarea.Completada = !tarea.Completada;
        await _context.SaveChangesAsync();

        string estado = tarea.Completada ? "completada" : "pendiente";
        TempData["Exito"] = $"✅ Tarea marcada como {estado}.";

        return RedirectToAction(nameof(Index));
    }
}
