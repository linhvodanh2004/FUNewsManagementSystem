using BusinessLogic.Services;
using BusinessLogic.Services.impl;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Attributes;

namespace Presentation.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly ISystemAccountService _systemAccountService;
        public AuthController(IAuthService authService, ISystemAccountService systemAccountService)
        {
            _authService = authService;
            _systemAccountService = systemAccountService;
        }
        [HttpGet]
        public IActionResult Login()
        {
            HttpContext.Session.Clear();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (_authService.isAdmin(email, password))
            {
                HttpContext.Session.SetString("Email", email);
                return RedirectToAction("Index", "Report");
            }

            var user = await _authService.handleLogin(email, password);
            if (user != null)
            {
                HttpContext.Session.SetString("Email", user.AccountEmail);
                HttpContext.Session.SetInt32("Role", user.AccountRole.Value);
                HttpContext.Session.SetInt32("UserId", user.AccountId);
                return user.AccountRole == 1 ? RedirectToAction("Index", "Category") : RedirectToAction("Index", "Home");
                //return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Error = "Invalid email or password.";
                return View();
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
        public IActionResult AccessDenied()
        {
            return View();
        }

        [SessionAuthorize]
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }
        [SessionAuthorize]
        [HttpPost]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            var email = HttpContext.Session.GetString("Email");
            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "New password and confirmation do not match.";
                return View();
            }
            try
            {
                await _systemAccountService.ChangePassword(email, oldPassword, newPassword);
                ViewBag.Success = "Password changed successfully.";
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message; 
                return View();
            }
        }

    }
}
