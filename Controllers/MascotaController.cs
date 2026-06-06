
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicaVeterinaria.Models;
using ClinicaVeterinaria.Data;

public class MascotaController : Controller
{
    private readonly ClinicaDBContext _context;

    public MascotaController(ClinicaDBContext context)
    {
        _context = context;
    }

    // GET: MASCOTAMODELS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Mascotas.ToListAsync());
    }

    // GET: MASCOTAMODELS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var mascotamodel = await _context.Mascotas
            .FirstOrDefaultAsync(m => m.Id == id);
        if (mascotamodel == null)
        {
            return NotFound();
        }

        return View(mascotamodel);
    }

    // GET: MASCOTAMODELS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: MASCOTAMODELS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,NombreMascota,Raza,EdadMeses,PropietarioModelId,PropietarioModel,CitasMedicas")] MascotaModel mascotamodel)
    {
        if (ModelState.IsValid)
        {
            _context.Add(mascotamodel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(mascotamodel);
    }

    // GET: MASCOTAMODELS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var mascotamodel = await _context.Mascotas.FindAsync(id);
        if (mascotamodel == null)
        {
            return NotFound();
        }
        return View(mascotamodel);
    }

    // POST: MASCOTAMODELS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,NombreMascota,Raza,EdadMeses,PropietarioModelId,PropietarioModel,CitasMedicas")] MascotaModel mascotamodel)
    {
        if (id != mascotamodel.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(mascotamodel);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MascotaModelExists(mascotamodel.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(mascotamodel);
    }

    // GET: MASCOTAMODELS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var mascotamodel = await _context.Mascotas
            .FirstOrDefaultAsync(m => m.Id == id);
        if (mascotamodel == null)
        {
            return NotFound();
        }

        return View(mascotamodel);
    }

    // POST: MASCOTAMODELS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var mascotamodel = await _context.Mascotas.FindAsync(id);
        if (mascotamodel != null)
        {
            _context.Mascotas.Remove(mascotamodel);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MascotaModelExists(int? id)
    {
        return _context.Mascotas.Any(e => e.Id == id);
    }
}
