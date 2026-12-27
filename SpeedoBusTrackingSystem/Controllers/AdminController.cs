using System.Data.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpeedoBusTrackingSystem.Data;
using SpeedoBusTrackingSystem.Models;

namespace SpeedoBusTrackingSystem.Controllers
{
    // Read only: buses are added and changed on the Manage Buses page.
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AdminController> _logger;

        public AdminController(ApplicationDbContext context, ILogger<AdminController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /Admin/Devices
        public async Task<IActionResult> Devices()
        {
            try
            {
                return View(await _context.Buses.AsNoTracking().OrderBy(b => b.BusNumber).ToListAsync());
            }
            catch (Exception ex) when (ex is DbException or InvalidOperationException)
            {
                _logger.LogError(ex, "Could not load buses.");
                ViewData["Error"] = "Bus data could not be loaded. Check that MySQL is running.";
                return View(new List<Bus>());
            }
        }
    }
}
