using System.Data.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpeedoBusTrackingSystem.Data;
using SpeedoBusTrackingSystem.Models;

namespace SpeedoBusTrackingSystem.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class PassengerController : Controller
    {
        private const string RecentCookie = "recentBus";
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

            try
            {
                if (!string.IsNullOrEmpty(term))
                {
                    ViewData["Search"] = term;

                    matches = await _context.Buses
                        .AsNoTracking()
                        .Where(b => b.BusNumber.Contains(term))
                        .OrderBy(b => b.BusNumber)
                        .Take(20)
                        .ToListAsync();
                }
                else if (int.TryParse(Request.Cookies[RecentCookie], out var recentId))
                {
                    ViewData["Recent"] = await _context.Buses.FindAsync(recentId);
                }
            }
            catch (Exception ex) when (ex is DbException or InvalidOperationException)
            {
                _logger.LogError(ex, "Bus search failed.");
                ViewData["Error"] = "Search is unavailable right now. Please try again.";
            }

            return View(matches);
        }

        // Shows the latest saved status of one bus. There is no GPS tracking.
        // GET: /Passenger/Unavailable/5
        public async Task<IActionResult> Unavailable(int id)
        {
            Bus? bus = null;

            try
            {
                bus = await _context.Buses.FindAsync(id);
            }
            catch (Exception ex) when (ex is DbException or InvalidOperationException)
            {
                _logger.LogError(ex, "Could not load bus {Id}.", id);
            }

            if (bus == null)
            {
                return RedirectToAction(nameof(Index));
            }

            Response.Cookies.Append(RecentCookie, bus.Id.ToString(), new CookieOptions
            {
                HttpOnly = true,
                IsEssential = true,
                SameSite = SameSiteMode.Lax,
                MaxAge = TimeSpan.FromDays(30)
            });

            return View(bus);
        }

        // The tracking design holds sample values, so it is not shown.
        public IActionResult Track() => RedirectToAction(nameof(Index));
    }
}
