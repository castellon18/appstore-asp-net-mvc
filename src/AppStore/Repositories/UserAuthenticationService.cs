using AppStore.Models.Domain;
using AppStore.Models.DTO;
using AppStore.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace AppStore.Repositories
{
    public class UserAuthenticationService : IUserAuthenticationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public UserAuthenticationService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<Status> LoginAsync(LoginModel login)
        {
            Status status = new();
            var user = await _userManager.FindByNameAsync(login.UserName);
            if (user is null)
            {
                status.StatusCode = 0;
                status.Message = "El Usuario es invalido";
                return status;
            }
            bool checkPassword = await _userManager.CheckPasswordAsync(user, login.Password);
            if (checkPassword is false)
            {
                status.StatusCode = 0;
                status.Message = "El password es invalido";
                return status;
            }
            var result = await _signInManager.PasswordSignInAsync(user, login.Password, true, false);
            if (!result.Succeeded)
            {
                status.StatusCode = 0;
                status.Message = "Las credenciales son incorrectas";
            }
            status.StatusCode = 1;
            status.Message = "Login exitoso";
            return status;
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }
    }
}