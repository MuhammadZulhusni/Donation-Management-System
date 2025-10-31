using DonationAPI.Data;
using DonationAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DonationAPI.Controllers
{
    // The route name is "Donor" (singular) by convention
    public class DonorController : Controller 
    {
        private readonly AppDbContext _context;

        public DonorController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Donor/
        public async Task<IActionResult> Index()
        {
            var donors = await _context.Donors.Include(d => d.Donations).ToListAsync();
            return View(donors); 
        }

        // GET: Donor/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var donor = await _context.Donors
                .Include(d => d.Donations)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (donor == null) return NotFound();

            return View(donor); 
        }

        // GET: Donor/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Donor/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Email,Phone")] Donor donor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(donor);
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = $"New donor '{donor.Name}' has been successfully registered.";
                
                return RedirectToAction(nameof(Index)); 
            }
            return View(donor);
        }

        // GET: Donor/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var donor = await _context.Donors.FindAsync(id);
            if (donor == null) return NotFound();
            
            return View(donor);
        }

        // POST: Donor/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Email,Phone")] Donor donor)
        {
            if (id != donor.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(donor);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = $"Donor '{donor.Name}' details were successfully updated.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Donors.Any(e => e.Id == donor.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "A conflict occurred. Donor data may have been modified by another user.";
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index)); 
            }
            return View(donor);
        }

        // GET: Donor/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var donor = await _context.Donors.FirstOrDefaultAsync(m => m.Id == id);
            if (donor == null) 
            {
                TempData["ErrorMessage"] = "The donor record requested for deletion was not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(donor); 
        }

        // POST: Donor/Delete/5 
        // Handles the POST submission from the modal in Index.cshtml
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var donor = await _context.Donors.FindAsync(id);
            if (donor != null)
            {
                string donorName = donor.Name; 
                
                _context.Donors.Remove(donor);
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = $"Donor '{donorName}' was successfully deleted.";
            }
            else
            {
                 TempData["ErrorMessage"] = "Deletion failed: The donor record could not be found.";
            }
            
            return RedirectToAction(nameof(Index)); 
        }
    }
}