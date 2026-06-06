
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicaVeterinaria.Models;
using ClinicaVeterinaria.Data;

public class VeterinarioController : Controller
{
    private readonly ClinicaDBContext _context;

    public VeterinarioController(ClinicaDBContext context)
    {
        _context = context;
    }

    // GET: VETERINARIOMODELS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Veterinarios.ToListAsync());
    }

    // GET: VETERINARIOMODELS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var veterinariomodel = await _context.Veterinarios
            .FirstOrDefaultAsync(m => m.Id == id);
        if (veterinariomodel == null)
        {
            return NotFound();
        }

        return View(veterinariomodel);
    }

    // GET: VETERINARIOMODELS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: VETERINARIOMODELS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,NombreCompleto,Especialidad,Telefono,Turno,CitasMedicas")] VeterinarioModel veterinariomodel)
    {
        if (ModelState.IsValid)
        {
            _context.Add(veterinariomodel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(veterinariomodel);
    }

    // GET: VETERINARIOMODELS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var veterinariomodel = await _context.Veterinarios.FindAsync(id);
        if (veterinariomodel == null)
        {
            return NotFound();
        }
        return View(veterinariomodel);
    }

    // POST: VETERINARIOMODELS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,NombreCompleto,Especialidad,Telefono,Turno,CitasMedicas")] VeterinarioModel veterinariomodel)
    {
        if (id != veterinariomodel.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(veterinariomodel);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VeterinarioModelExists(veterinariomodel.Id))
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
        return View(veterinariomodel);
    }

    // GET: VETERINARIOMODELS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var veterinariomodel = await _context.Veterinarios
            .FirstOrDefaultAsync(m => m.Id == id);
        if (veterinariomodel == null)
        {
            return NotFound();
        }

        return View(veterinariomodel);
    }

    // POST: VETERINARIOMODELS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var veterinariomodel = await _context.Veterinarios.FindAsync(id);
        if (veterinariomodel != null)
        {
            _context.Veterinarios.Remove(veterinariomodel);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool VeterinarioModelExists(int? id)
    {
        return _context.Veterinarios.Any(e => e.Id == id);
    }
}
