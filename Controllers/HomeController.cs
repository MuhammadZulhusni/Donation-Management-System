using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DonationAPI.Models;
using DonationAPI.Data;

namespace DonationAPI.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        // Action for the root URL: http://localhost:5260/
        public async Task<IActionResult> Index()
        {
            // Fetch real-time statistics from database
            var stats = new
            {
                ActiveDonors = await _context.Donors.CountAsync(),
                TotalDonations = await _context.Donations.CountAsync(),
                TotalAmount = await _context.Donations.SumAsync(d => (decimal?)d.Amount) ?? 0,
                RecentDonations = await _context.Donations
                    .CountAsync(d => d.Date >= DateTime.Now.AddMonths(-1))
            };

            ViewBag.Stats = stats;
            
            // Renders Views/Home/Index.cshtml
            return View(); 
        }

        // Action for: http://localhost:5260/Home/About
        public IActionResult About()
        {
            // Renders Views/Home/About.cshtml
            return View(); 
        }

        // Action for: http://localhost:5260/Home/FAQ
        public IActionResult FAQ()
        {
            // Renders Views/Home/FAQ.cshtml
            return View(); 
        }
        
        // Error action, typically mapped in Program.cs
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}