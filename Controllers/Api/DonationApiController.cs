using DonationAPI.Data;
using DonationAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DonationAPI.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class DonationApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DonationApiController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/DonationApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DonationRecord>>> GetAllDonations()
        {
            var donations = await _context.Donations.Include(d => d.Donor).ToListAsync();
            return Ok(donations);
        }

        // GET: api/DonationApi/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DonationRecord>> GetDonationById(int id)
        {
            var donation = await _context.Donations
                .Include(d => d.Donor)
                .FirstOrDefaultAsync(d => d.Id == id);
            
            if (donation == null) return NotFound();
            
            return Ok(donation);
        }

        // POST: api/DonationApi
        [HttpPost]
        public async Task<ActionResult<DonationRecord>> AddDonation(DonationRecord donation)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Donations.Add(donation);
            await _context.SaveChangesAsync();
            
            return CreatedAtAction(nameof(GetDonationById), new { id = donation.Id }, donation);
        }

        // PUT: api/DonationApi/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDonation(int id, DonationRecord donation)
        {
            if (id != donation.Id)
                return BadRequest("ID mismatch");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Entry(donation).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Donations.Any(e => e.Id == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/DonationApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDonation(int id)
        {
            var donation = await _context.Donations.FindAsync(id);
            if (donation == null)
                return NotFound();

            _context.Donations.Remove(donation);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}