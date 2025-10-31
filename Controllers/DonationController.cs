using DonationAPI.Data;
using DonationAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient; // Required for specific exception handling

namespace DonationAPI.Controllers
{
    public class DonationController : Controller
    {
        private readonly AppDbContext _context;

        public DonationController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Donation/
        public async Task<IActionResult> Index()
        {
            var donations = _context.Donations.Include(d => d.Donor);
            // TempData is automatically read by the Index.cshtml view
            return View(await donations.ToListAsync());
        }

        // GET: Donation/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var donation = await _context.Donations
                .Include(d => d.Donor)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (donation == null) return NotFound();

            return View(donation);
        }

        // GET: Donation/Create
        public IActionResult Create()
        {
            ViewData["DonorId"] = new SelectList(_context.Donors.OrderBy(d => d.Name), "Id", "Name");
            return View();
        }

        // POST: Donation/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Amount,Date,DonorId")] DonationRecord donation)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(donation);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = $"Donation of RM {donation.Amount:N2} recorded successfully!";
                    
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    // Check for the specific Foreign Key violation (SQL Error 547)
                    if (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
                    {
                        // The selected DonorId is invalid (e.g., 0, null, or non-existent)
                        ModelState.AddModelError("DonorId", "The selected Donor is required or does not exist. Please select a valid Donor.");
                        TempData["ErrorMessage"] = "Failed to record donation: Invalid Donor selected.";
                    }
                    else
                    {
                        // Handle other unexpected database errors
                        TempData["ErrorMessage"] = "An unexpected database error occurred.";
                        ModelState.AddModelError("", "An unexpected error occurred while saving the record.");
                    }
                }
            }
            
            // If validation fails or exception occurs, re-populate dropdown and return to view
            ViewData["DonorId"] = new SelectList(_context.Donors.OrderBy(d => d.Name), "Id", "Name", donation.DonorId);
            return View(donation);
        }

        // GET: Donation/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var donation = await _context.Donations.FindAsync(id);
            if (donation == null) return NotFound();
            
            ViewData["DonorId"] = new SelectList(_context.Donors.OrderBy(d => d.Name), "Id", "Name", donation.DonorId);
            return View(donation);
        }

        // POST: Donation/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Amount,Date,DonorId")] DonationRecord donation)
        {
            if (id != donation.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(donation);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = $"Donation record ID #{donation.Id} was updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Donations.Any(e => e.Id == donation.Id))
                    {
                        TempData["ErrorMessage"] = "The donation record could not be found for update.";
                        return NotFound();
                    }
                    else throw;
                }
                catch (DbUpdateException ex)
                {
                    // Handle Foreign Key violation on Edit (less common, but possible if DonorId is changed to an invalid ID)
                    if (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
                    {
                        ModelState.AddModelError("DonorId", "The selected Donor is required or does not exist. Please select a valid Donor.");
                        TempData["ErrorMessage"] = "Failed to update donation: Invalid Donor selected.";
                    }
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            
            ViewData["DonorId"] = new SelectList(_context.Donors.OrderBy(d => d.Name), "Id", "Name", donation.DonorId);
            return View(donation);
        }

        // GET: Donation/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var donation = await _context.Donations
                .Include(d => d.Donor)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (donation == null) return NotFound();

            return View(donation);
        }

        // POST: Donation/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var donation = await _context.Donations.FindAsync(id);
            if (donation != null)
            {
                try
                {
                    _context.Donations.Remove(donation);
                    await _context.SaveChangesAsync();
                    
                    TempData["SuccessMessage"] = $"Donation record ID #{id} has been permanently deleted.";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"An error occurred while deleting donation ID #{id}. Error: {ex.Message}";
                }
            }
            else
            {
                TempData["ErrorMessage"] = $"Donation record ID #{id} was not found and could not be deleted.";
            }
            
            return RedirectToAction(nameof(Index));
        }
    }
}