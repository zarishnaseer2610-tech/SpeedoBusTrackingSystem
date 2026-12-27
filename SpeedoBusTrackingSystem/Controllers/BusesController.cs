using System.Data.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpeedoBusTrackingSystem.Data;
using SpeedoBusTrackingSystem.Models;

namespace SpeedoBusTrackingSystem.Controllers
{
    public class BusesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<BusesController> _logger;

        public BusesController(ApplicationDbContext context, ILogger<BusesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /Buses
        public async Task<IActionResult> Index()
        {
            try
            {
                var buses = await _context.Buses
                    .AsNoTracking()
                    .OrderBy(b => b.BusNumber)
                    .ToListAsync();

                return View(buses);
            }
            catch (Exception ex) when (ex is DbException or InvalidOperationException)
            {
                _logger.LogError(ex, "Could not load the bus list.");
                ViewData["Error"] = "The bus list could not be loaded. Check that MySQL is running and try again.";
                return View(new List<Bus>());
            }
        }

        // GET: /Buses/Create
        public IActionResult Create()
        {
            return View(new Bus());
        }

        // POST: /Buses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("BusNumber,Route,DriverName,Capacity,Status")] Bus bus)
        {
            Trim(bus);

            if (!ModelState.IsValid)
            {
                return View(bus);
            }

            try
            {
                if (await _context.Buses.AnyAsync(b => b.BusNumber == bus.BusNumber))
                {
                    ModelState.AddModelError(nameof(Bus.BusNumber), "This bus number already exists.");
                    return View(bus);
                }

                _context.Buses.Add(bus);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex) when (ex is DbException or DbUpdateException or InvalidOperationException)
            {
                _logger.LogError(ex, "Could not add bus {BusNumber}.", bus.BusNumber);
                ModelState.AddModelError(string.Empty,
                    "The bus could not be saved. Check the bus number and the database connection.");
                return View(bus);
            }

            TempData["Message"] = $"Bus {bus.BusNumber} added.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Buses/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var bus = await _context.Buses.FindAsync(id);

                if (bus == null)
                {
                    TempData["Message"] = "That bus no longer exists.";
                    return RedirectToAction(nameof(Index));
                }

                // The Add Bus form is shared with editing.
                return View("Create", bus);
            }
            catch (Exception ex) when (ex is DbException or InvalidOperationException)
            {
                _logger.LogError(ex, "Could not load bus {Id}.", id);
                TempData["Message"] = "The bus could not be loaded. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Buses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,BusNumber,Route,DriverName,Capacity,Status")] Bus bus)
        {
            if (id != bus.Id)
            {
                return BadRequest();
            }

            Trim(bus);

            if (!ModelState.IsValid)
            {
                return View("Create", bus);
            }

            try
            {
                var existing = await _context.Buses.FindAsync(id);

                if (existing == null)
                {
                    TempData["Message"] = "That bus no longer exists.";
                    return RedirectToAction(nameof(Index));
                }

                if (await _context.Buses.AnyAsync(b => b.BusNumber == bus.BusNumber && b.Id != id))
                {
                    ModelState.AddModelError(nameof(Bus.BusNumber), "This bus number already exists.");
                    return View("Create", bus);
                }

                existing.BusNumber = bus.BusNumber;
                existing.Route = bus.Route;
                existing.DriverName = bus.DriverName;
                existing.Capacity = bus.Capacity;
                existing.Status = bus.Status;

                await _context.SaveChangesAsync();
            }
            catch (Exception ex) when (ex is DbException or DbUpdateException or InvalidOperationException)
            {
                _logger.LogError(ex, "Could not update bus {Id}.", id);
                ModelState.AddModelError(string.Empty,
                    "The changes could not be saved. Check the bus number and the database connection.");
                return View("Create", bus);
            }

            TempData["Message"] = $"Bus {bus.BusNumber} updated.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Buses/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var bus = await _context.Buses.FindAsync(id);

                if (bus == null)
                {
                    TempData["Message"] = "That bus no longer exists.";
                }
                else
                {
                    _context.Buses.Remove(bus);
                    await _context.SaveChangesAsync();
                    TempData["Message"] = $"Bus {bus.BusNumber} deleted.";
                }
            }
            catch (Exception ex) when (ex is DbException or DbUpdateException or InvalidOperationException)
            {
                _logger.LogError(ex, "Could not delete bus {Id}.", id);
                TempData["Message"] = "The bus could not be deleted. Please try again.";
            }

            return RedirectToAction(nameof(Index));
        }

        private static void Trim(Bus bus)
        {
            bus.BusNumber = bus.BusNumber?.Trim() ?? string.Empty;
            bus.Route = bus.Route?.Trim() ?? string.Empty;
            bus.DriverName = bus.DriverName?.Trim() ?? string.Empty;
        }
    }
}
