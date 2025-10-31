using DonationAPI.Data;
using DonationAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DonationAPI.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class DonorApiController : ControllerBase // Use ControllerBase for APIs
    {
        private readonly AppDbContext _context;

        public DonorApiController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/DonorApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Donor>>> GetAllDonors()
        {
            var donors = await _context.Donors.Include(d => d.Donations).ToListAsync();
            return Ok(donors);
        }

        // GET: api/DonorApi/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Donor>> GetDonorById(int id)
        {
            var donor = await _context.Donors
                .Include(d => d.Donations)
                .FirstOrDefaultAsync(d => d.Id == id);
            
            if (donor == null) return NotFound();
            
            return Ok(donor);
        }

        // POST: api/DonorApi
        [HttpPost]
        public async Task<ActionResult<Donor>> AddDonor(Donor donor)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Donors.Add(donor);
            await _context.SaveChangesAsync();
            
            return CreatedAtAction(nameof(GetDonorById), new { id = donor.Id }, donor);
        }

        // PUT: api/DonorApi/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDonor(int id, Donor donor)
        {
            if (id != donor.Id)
                return BadRequest("ID mismatch");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Entry(donor).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Donors.Any(e => e.Id == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/DonorApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDonor(int id)
        {
            var donor = await _context.Donors.FindAsync(id);
            if (donor == null)
                return NotFound();

            _context.Donors.Remove(donor);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}