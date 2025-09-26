using AppStore.Models.DTO;

namespace AppStore.Repositories.Interfaces
{
    public interface IUserAuthenticationService
    {
        Task<Status> LoginAsync(LoginModel login);
        Task LogoutAsync();
    }
}