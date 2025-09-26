using AppStore.Models.DTO;
using AppStore.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AppStore.Controllers
{
    public class UserAuthenticationController : Controller
    {
        private readonly IUserAuthenticationService _authService;

        public UserAuthenticationController(IUserAuthenticationService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel login)
        {
            if (!ModelState.IsValid)
            {
                return View(login);
            }
            Status response = await _authService.LoginAsync(login);
            if (response.StatusCode == 1)
            {
                return RedirectToAction("Index", "Home");
            }
            TempData["Message"] = response.Message;
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();
            return RedirectToAction(nameof(Login));
        }
    }
}