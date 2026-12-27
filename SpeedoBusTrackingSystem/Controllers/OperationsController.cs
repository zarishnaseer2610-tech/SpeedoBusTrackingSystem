using Microsoft.AspNetCore.Mvc;

namespace SpeedoBusTrackingSystem.Controllers
{
    // Frontend only: these actions return static design screens.
    public class OperationsController : Controller
    {
        public IActionResult Index() => View();

        public IActionResult UpdateStatus() => View();

        public IActionResult Reports() => View();
    }
}
