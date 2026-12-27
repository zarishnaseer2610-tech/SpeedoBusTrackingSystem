using System.Data.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpeedoBusTrackingSystem.Data;
using SpeedoBusTrackingSystem.Models;

namespace SpeedoBusTrackingSystem.Controllers
{
    public class PassengerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PassengerController> _logger;

        public PassengerController(ApplicationDbContext context, ILogger<PassengerController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /Passenger  or  /Passenger?busNumber=SP-024
        public async Task<IActionResult> Index(string? busNumber)
        {
            var term = busNumber?.Trim();
            var matches = new List<Bus>();

            if (!string.IsNullOrEmpty(term))
            {
                ViewData["Search"] = term;

                try
                {
                    matches = await _context.Buses
                        .AsNoTracking()
                        .Where(b => b.BusNumber.Contains(term))
                        .OrderBy(b => b.BusNumber)
                        .Take(20)
                        .ToListAsync();
                }
                catch (Exception ex) when (ex is DbException or InvalidOperationException)
                {
                    _logger.LogError(ex, "Bus search failed.");
                    ViewData["Error"] = "Search is unavailable right now. Please try again.";
                }
            }

            return View(matches);
        }

        // These two screens are still design only.
        public IActionResult Track() => View();

        public IActionResult Unavailable() => View();
    }
}