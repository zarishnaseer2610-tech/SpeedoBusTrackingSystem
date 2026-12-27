using Microsoft.AspNetCore.Mvc;

namespace SpeedoBusTrackingSystem.Controllers
{
    // Frontend only: these actions return static design screens.
    public class StaffController : Controller
    {
        // /Staff/Login, /Staff/Login?state=locked, /Staff/Login?state=expired
        public IActionResult Login(string? state) => View(model: state);
    }
}
