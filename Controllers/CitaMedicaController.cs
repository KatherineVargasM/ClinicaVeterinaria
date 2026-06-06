using ClinicaVeterinaria.Data;
using ClinicaVeterinaria.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class CitaMedicaController : Controller
{
    private readonly ClinicaDBContext _context;

    public CitaMedicaController(ClinicaDBContext context)
    {
        _context = context;
    }

    // GET: CitaMedica
    public async Task<IActionResult> Index()
    {
        var citas = _context.CitasMedicas.Include(c => c.MascotaModel).Include(c => c.VeterinarioModel);
        return View(await citas.ToListAsync());
    }

    // GET: CitaMedica/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var cita = await _context.CitasMedicas
            .Include(c => c.MascotaModel)
            .Include(c => c.VeterinarioModel)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (cita == null) return NotFound();

        return View(cita);
    }

    // GET: CitaMedica/Create
    public IActionResult Create()
    {
        ViewData["MascotaModelId"] = new SelectList(_context.Mascotas, "Id", "NombreMascota");
        ViewData["VeterinarioModelId"] = new SelectList(_context.Veterinarios, "Id", "NombreCompleto");
        return View();
    }

    // POST: CitaMedica/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,FechaHora,MotivoConsulta,MascotaModelId,VeterinarioModelId,Tratamientos")] CitaMedicaModel cita)
    {
        if (ModelState.IsValid)
        {
            _context.Add(cita);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["MascotaModelId"] = new SelectList(_context.Mascotas, "Id", "NombreMascota", cita.MascotaModelId);
        ViewData["VeterinarioModelId"] = new SelectList(_context.Veterinarios, "Id", "NombreCompleto", cita.VeterinarioModelId);
        return View(cita);
    }

    // GET: CitaMedica/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var cita = await _context.CitasMedicas.FindAsync(id);
        if (cita == null) return NotFound();

        ViewData["MascotaModelId"] = new SelectList(_context.Mascotas, "Id", "NombreMascota", cita.MascotaModelId);
        ViewData["VeterinarioModelId"] = new SelectList(_context.Veterinarios, "Id", "NombreCompleto", cita.VeterinarioModelId);
        return View(cita);
    }

    // POST: CitaMedica/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,FechaHora,MotivoConsulta,MascotaModelId,VeterinarioModelId,Tratamientos")] CitaMedicaModel cita)
    {
        if (id != cita.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(cita);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CitaMedicaModelExists(cita.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["MascotaModelId"] = new SelectList(_context.Mascotas, "Id", "NombreMascota", cita.MascotaModelId);
        ViewData["VeterinarioModelId"] = new SelectList(_context.Veterinarios, "Id", "NombreCompleto", cita.VeterinarioModelId);
        return View(cita);
    }

    // GET: CitaMedica/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var cita = await _context.CitasMedicas
            .Include(c => c.MascotaModel)
            .Include(c => c.VeterinarioModel)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (cita == null) return NotFound();

        return View(cita);
    }

    // POST: CitaMedica/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cita = await _context.CitasMedicas.FindAsync(id);
        if (cita != null)
        {
            _context.CitasMedicas.Remove(cita);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CitaMedicaModelExists(int id)
    {
        return _context.CitasMedicas.Any(e => e.Id == id);
    }
}