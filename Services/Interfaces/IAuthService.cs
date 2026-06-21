using Services.Models;

namespace Services.Interfaces;

public interface IAuthService
{
    Task<AppUser?> LoginAsync(string email, string password);
}
