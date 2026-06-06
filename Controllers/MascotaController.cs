using ClinicaVeterinaria.Data;
using ClinicaVeterinaria.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class MascotaController : Controller
{
    private readonly ClinicaDBContext _context;

    public MascotaController(ClinicaDBContext context)
    {
        _context = context;
    }

    // GET: Mascota
    public async Task<IActionResult> Index()
    {
        var mascotas = _context.Mascotas.Include(m => m.PropietarioModel);
        return View(await mascotas.ToListAsync());
    }

    // GET: Mascota/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var mascota = await _context.Mascotas
            .Include(m => m.PropietarioModel)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (mascota == null) return NotFound();

        return View(mascota);
    }

    // GET: Mascota/Create
    public IActionResult Create()
    {
        ViewData["PropietarioModelId"] = new SelectList(_context.Propietarios, "Id", "Nombre");
        return View();
    }

    // POST: Mascota/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,NombreMascota,Raza,EdadMeses,PropietarioModelId")] MascotaModel mascota)
    {
        if (ModelState.IsValid)
        {
            _context.Add(mascota);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewData["PropietarioModelId"] = new SelectList(_context.Propietarios, "Id", "Nombre", mascota.PropietarioModelId);
        return View(mascota);
    }

    // GET: Mascota/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var mascota = await _context.Mascotas.FindAsync(id);
        if (mascota == null) return NotFound();

        ViewData["PropietarioModelId"] = new SelectList(_context.Propietarios, "Id", "Nombre", mascota.PropietarioModelId);
        return View(mascota);
    }

    // POST: Mascota/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,NombreMascota,Raza,EdadMeses,PropietarioModelId")] MascotaModel mascota)
    {
        if (id != mascota.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(mascota);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MascotaModelExists(mascota.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["PropietarioModelId"] = new SelectList(_context.Propietarios, "Id", "Nombre", mascota.PropietarioModelId);
        return View(mascota);
    }

    // GET: Mascota/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var mascota = await _context.Mascotas
            .Include(m => m.PropietarioModel)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (mascota == null) return NotFound();

        return View(mascota);
    }

    // POST: Mascota/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var mascota = await _context.Mascotas.FindAsync(id);
        if (mascota != null)
        {
            _context.Mascotas.Remove(mascota);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MascotaModelExists(int id)
    {
        return _context.Mascotas.Any(e => e.Id == id);
    }
}