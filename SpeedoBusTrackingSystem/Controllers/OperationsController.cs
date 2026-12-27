using System.Data.Common;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpeedoBusTrackingSystem.Data;
using SpeedoBusTrackingSystem.Models;

namespace SpeedoBusTrackingSystem.Controllers
{
    // NoStore: going back to a page reloads it, so it never shows an old status.
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class OperationsController : Controller
    {
        private const int PageSize = 6;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<OperationsController> _logger;

        public OperationsController(ApplicationDbContext context, ILogger<OperationsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /Operations  (Fleet Overview)
        public async Task<IActionResult> Index()
        {
            return View(await LoadBusesAsync());
        }

        // GET: /Operations/Reports?route=R07&status=Delayed&page=1
        public async Task<IActionResult> Reports(string? route, BusStatus? status, int page = 1)
        {
            var all = await LoadBusesAsync();
            var filtered = Filter(all, route, status);
            var pages = Math.Max(1, (int)Math.Ceiling(filtered.Count / (double)PageSize));
            page = Math.Clamp(page, 1, pages);

            ViewData["Routes"] = all.Select(b => b.Route).Distinct().OrderBy(r => r).ToList();
            ViewData["Route"] = route;
            ViewData["Status"] = status;
            ViewData["Page"] = page;
            ViewData["Pages"] = pages;
            ViewData["Total"] = filtered.Count;

            return View(filtered.Skip((page - 1) * PageSize).Take(PageSize).ToList());
        }

        // GET: /Operations/ExportCsv
        public async Task<IActionResult> ExportCsv(string? route, BusStatus? status)
        {
            var all = await LoadBusesAsync();

            if (ViewData["Error"] != null)
            {
                TempData["Message"] = "The report could not be exported because the database is unavailable.";
                return RedirectToAction(nameof(Reports));
            }

            var csv = new StringBuilder("Bus number,Route,Driver name,Capacity,Status\r\n");

            foreach (var bus in Filter(all, route, status))
            {
                csv.Append(string.Join(",",
                    Csv(bus.BusNumber), Csv(bus.Route), Csv(bus.DriverName),
                    bus.Capacity, Csv(bus.Status.Label()))).Append("\r\n");
            }

            var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
            return File(bytes, "text/csv", $"bus-status-{DateTime.Now:yyyyMMdd-HHmm}.csv");
        }

        // GET: /Operations/UpdateStatus/5
        public async Task<IActionResult> UpdateStatus(int id)
        {
            var bus = (await LoadBusesAsync()).FirstOrDefault(b => b.Id == id);

            if (bus == null)
            {
                TempData["Message"] = "Choose a bus from the list below to update its status.";
                return RedirectToAction(nameof(Index));
            }

            return View(bus);
        }

        // POST: /Operations/UpdateStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, BusStatus? status)
        {
            if (status == null || !Enum.IsDefined(status.Value))
            {
                TempData["Message"] = "Select a valid status.";
                return RedirectToAction(nameof(UpdateStatus), new { id });
            }

            try
            {
                var bus = await _context.Buses.FindAsync(id);

                if (bus == null)
                {
                    TempData["Message"] = "That bus no longer exists.";
                    return RedirectToAction(nameof(Index));
                }

                bus.Status = status;
                await _context.SaveChangesAsync();
                TempData["Message"] = $"{bus.BusNumber} is now {status.Label()}.";
            }
            catch (Exception ex) when (ex is DbException or DbUpdateException or InvalidOperationException)
            {
                _logger.LogError(ex, "Could not update the status of bus {Id}.", id);
                TempData["Message"] = "The status could not be saved. Please try again.";
            }

            return RedirectToAction(nameof(UpdateStatus), new { id });
        }

        private async Task<List<Bus>> LoadBusesAsync()
        {
            try
            {
                return await _context.Buses.AsNoTracking().OrderBy(b => b.BusNumber).ToListAsync();
            }
            catch (Exception ex) when (ex is DbException or InvalidOperationException)
            {
                _logger.LogError(ex, "Could not load buses.");
                ViewData["Error"] = "Bus data could not be loaded. Check that MySQL is running.";
                return new List<Bus>();
            }
        }

        private static List<Bus> Filter(List<Bus> buses, string? route, BusStatus? status) =>
            buses.Where(b => string.IsNullOrEmpty(route) || b.Route == route)
                 .Where(b => status == null || b.Status == status)
                 .ToList();

        // Quotes a value and stops spreadsheets treating it as a formula.
        private static string Csv(string value)
        {
            if (value.Length > 0 && "=+-@\t\r".Contains(value[0]))
            {
                value = "'" + value;
            }

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
