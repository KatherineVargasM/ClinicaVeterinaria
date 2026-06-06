using ClinicaVeterinaria.Data;
using ClinicaVeterinaria.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class TratamientoController : Controller
{
    private readonly ClinicaDBContext _context;

    public TratamientoController(ClinicaDBContext context)
    {
        _context = context;
    }

    // GET: Tratamiento
    public async Task<IActionResult> Index()
    {
        var clinicaContext = _context.Tratamientos
            .Include(t => t.CitaMedicaModel)
            .ThenInclude(c => c.MascotaModel);

        return View(await clinicaContext.ToListAsync());
    }

    // GET: Tratamiento/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var tratamiento = await _context.Tratamientos
            .Include(t => t.CitaMedicaModel)
            .ThenInclude(c => c.MascotaModel)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (tratamiento == null) return NotFound();

        return View(tratamiento);
    }

    // GET: Tratamiento/Create
    public IActionResult Create()
    {
        ViewData["CitaMedicaModelId"] = new SelectList(_context.CitasMedicas, "Id", "FechaHora");
        return View();
    }

    // POST: Tratamiento/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,MedicamentoRecetado,DosisDiaria,Costo,CitaMedicaModelId")] TratamientoModel tratamiento)
    {
        if (ModelState.IsValid)
        {
            _context.Add(tratamiento);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["CitaMedicaModelId"] = new SelectList(_context.CitasMedicas, "Id", "FechaHora", tratamiento.CitaMedicaModelId);
        return View(tratamiento);
    }

    // GET: Tratamiento/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var tratamiento = await _context.Tratamientos.FindAsync(id);
        if (tratamiento == null) return NotFound();

        ViewData["CitaMedicaModelId"] = new SelectList(_context.CitasMedicas, "Id", "FechaHora", tratamiento.CitaMedicaModelId);
        return View(tratamiento);
    }

    // POST: Tratamiento/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,MedicamentoRecetado,DosisDiaria,Costo,CitaMedicaModelId")] TratamientoModel tratamiento)
    {
        if (id != tratamiento.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(tratamiento);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TratamientoModelExists(tratamiento.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["CitaMedicaModelId"] = new SelectList(_context.CitasMedicas, "Id", "FechaHora", tratamiento.CitaMedicaModelId);
        return View(tratamiento);
    }

    // GET: Tratamiento/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var tratamiento = await _context.Tratamientos
            .Include(t => t.CitaMedicaModel)
            .ThenInclude(c => c.MascotaModel)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (tratamiento == null) return NotFound();

        return View(tratamiento);
    }

    // POST: Tratamiento/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var tratamiento = await _context.Tratamientos.FindAsync(id);
        if (tratamiento != null)
        {
            _context.Tratamientos.Remove(tratamiento);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool TratamientoModelExists(int id)
    {
        return _context.Tratamientos.Any(e => e.Id == id);
    }
}