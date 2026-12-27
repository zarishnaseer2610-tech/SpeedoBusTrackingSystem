using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace SpeedoBusTrackingSystem.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class StaffController : Controller
    {
        private const string ValidUsername = "Manager";
        private const string ValidPassword = "123...@";
        private const int MaxAttempts = 5;
        private static readonly TimeSpan LockPeriod = TimeSpan.FromMinutes(15);

        private static readonly object Gate = new();
        private static int _failedAttempts;
        private static DateTimeOffset? _lockedUntil;

        // GET: /Staff/Login
        public async Task<IActionResult> Login(string? state)
        {
            var minutesLeft = MinutesLeft();

            if (minutesLeft > 0)
            {
                ViewData["MinutesLeft"] = minutesLeft;
                return View(model: "locked");
            }

            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Operations");
            }

            if (state == "expired")
            {
                await HttpContext.SignOutAsync();
                return View(model: "expired");
            }

            return View(model: (string?)null);
        }

        // POST: /Staff/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string? username, string? password)
        {
            lock (Gate)
            {
                if (MinutesLeft() > 0)
                {
                    return RedirectToAction(nameof(Login));
                }

                var correct =
                    string.Equals(username, ValidUsername, StringComparison.Ordinal)
                    && string.Equals(password, ValidPassword, StringComparison.Ordinal);

                if (!correct)
                {
                    _failedAttempts++;

                    if (_failedAttempts >= MaxAttempts)
                    {
                        _lockedUntil = DateTimeOffset.UtcNow.Add(LockPeriod);
                    }
                    else
                    {
                        var left = MaxAttempts - _failedAttempts;

                        TempData["LoginError"] =
                            $"Incorrect username or password. {left} {(left == 1 ? "attempt" : "attempts")} remaining.";

                        TempData["Username"] = username;
                    }

                    return RedirectToAction(nameof(Login));
                }

                _failedAttempts = 0;
            }

            var identity = new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.Name, ValidUsername) },
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(new ClaimsPrincipal(identity));

            return RedirectToAction("Index", "Operations");
        }

        // GET: /Staff/Logout
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        private static int MinutesLeft()
        {
            lock (Gate)
            {
                if (_lockedUntil == null)
                {
                    return 0;
                }

                var remaining = _lockedUntil.Value - DateTimeOffset.UtcNow;

                if (remaining > TimeSpan.Zero)
                {
                    return (int)Math.Ceiling(remaining.TotalMinutes);
                }

                _lockedUntil = null;
                _failedAttempts = 0;
                return 0;
            }
        }
    }
}