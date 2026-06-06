
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicaVeterinaria.Models;
using ClinicaVeterinaria.Data;

public class CitaMedicaController : Controller
{
    private readonly ClinicaDBContext _context;

    public CitaMedicaController(ClinicaDBContext context)
    {
        _context = context;
    }

    // GET: CITAMEDICAMODELS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.CitasMedicas.ToListAsync());
    }

    // GET: CITAMEDICAMODELS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var citamedicamodel = await _context.CitasMedicas
            .FirstOrDefaultAsync(m => m.Id == id);
        if (citamedicamodel == null)
        {
            return NotFound();
        }

        return View(citamedicamodel);
    }

    // GET: CITAMEDICAMODELS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CITAMEDICAMODELS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,FechaHora,MotivoConsulta,MascotaModelId,VeterinarioModelId,MascotaModel,VeterinarioModel,Tratamientos")] CitaMedicaModel citamedicamodel)
    {
        if (ModelState.IsValid)
        {
            _context.Add(citamedicamodel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(citamedicamodel);
    }

    // GET: CITAMEDICAMODELS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var citamedicamodel = await _context.CitasMedicas.FindAsync(id);
        if (citamedicamodel == null)
        {
            return NotFound();
        }
        return View(citamedicamodel);
    }

    // POST: CITAMEDICAMODELS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,FechaHora,MotivoConsulta,MascotaModelId,VeterinarioModelId,MascotaModel,VeterinarioModel,Tratamientos")] CitaMedicaModel citamedicamodel)
    {
        if (id != citamedicamodel.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(citamedicamodel);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CitaMedicaModelExists(citamedicamodel.Id))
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
        return View(citamedicamodel);
    }

    // GET: CITAMEDICAMODELS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var citamedicamodel = await _context.CitasMedicas
            .FirstOrDefaultAsync(m => m.Id == id);
        if (citamedicamodel == null)
        {
            return NotFound();
        }

        return View(citamedicamodel);
    }

    // POST: CITAMEDICAMODELS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var citamedicamodel = await _context.CitasMedicas.FindAsync(id);
        if (citamedicamodel != null)
        {
            _context.CitasMedicas.Remove(citamedicamodel);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CitaMedicaModelExists(int? id)
    {
        return _context.CitasMedicas.Any(e => e.Id == id);
    }
}
