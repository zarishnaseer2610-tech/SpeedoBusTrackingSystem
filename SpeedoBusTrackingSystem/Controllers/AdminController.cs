using Microsoft.AspNetCore.Mvc;

namespace SpeedoBusTrackingSystem.Controllers
{
    // Frontend only: these actions return static design screens.
    public class AdminController : Controller
    {
        public IActionResult Devices() => View();
    }
}
