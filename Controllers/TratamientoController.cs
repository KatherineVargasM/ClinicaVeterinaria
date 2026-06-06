
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicaVeterinaria.Models;
using ClinicaVeterinaria.Data;

public class TratamientoController : Controller
{
    private readonly ClinicaDBContext _context;

    public TratamientoController(ClinicaDBContext context)
    {
        _context = context;
    }

    // GET: TRATAMIENTOMODELS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Tratamientos.ToListAsync());
    }

    // GET: TRATAMIENTOMODELS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tratamientomodel = await _context.Tratamientos
            .FirstOrDefaultAsync(m => m.Id == id);
        if (tratamientomodel == null)
        {
            return NotFound();
        }

        return View(tratamientomodel);
    }

    // GET: TRATAMIENTOMODELS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: TRATAMIENTOMODELS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,MedicamentoRecetado,DosisDiaria,Costo,CitaMedicaModelId,CitaMedicaModel")] TratamientoModel tratamientomodel)
    {
        if (ModelState.IsValid)
        {
            _context.Add(tratamientomodel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(tratamientomodel);
    }

    // GET: TRATAMIENTOMODELS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tratamientomodel = await _context.Tratamientos.FindAsync(id);
        if (tratamientomodel == null)
        {
            return NotFound();
        }
        return View(tratamientomodel);
    }

    // POST: TRATAMIENTOMODELS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,MedicamentoRecetado,DosisDiaria,Costo,CitaMedicaModelId,CitaMedicaModel")] TratamientoModel tratamientomodel)
    {
        if (id != tratamientomodel.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(tratamientomodel);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TratamientoModelExists(tratamientomodel.Id))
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
        return View(tratamientomodel);
    }

    // GET: TRATAMIENTOMODELS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tratamientomodel = await _context.Tratamientos
            .FirstOrDefaultAsync(m => m.Id == id);
        if (tratamientomodel == null)
        {
            return NotFound();
        }

        return View(tratamientomodel);
    }

    // POST: TRATAMIENTOMODELS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var tratamientomodel = await _context.Tratamientos.FindAsync(id);
        if (tratamientomodel != null)
        {
            _context.Tratamientos.Remove(tratamientomodel);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool TratamientoModelExists(int? id)
    {
        return _context.Tratamientos.Any(e => e.Id == id);
    }
}
