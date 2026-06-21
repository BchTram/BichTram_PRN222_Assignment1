using Repositories.Interfaces;
using Services.Interfaces;
using Services.Models;
using Microsoft.Extensions.Configuration;

namespace Services.Implementations;
public class AuthService : IAuthService
{
    private readonly IConfiguration _config;
    private readonly ISystemAccountRepository _accounts;

    public AuthService(IConfiguration config, ISystemAccountRepository accounts)
    {
        _config = config;
        _accounts = accounts;
    }

    public async Task<AppUser?> LoginAsync(string email, string password)
    {
        // Admin from config
        var adminEmail = _config["AdminAccount:Email"];
        var adminPassword = _config["AdminAccount:Password"];
        if (!string.IsNullOrWhiteSpace(adminEmail) &&
            !string.IsNullOrWhiteSpace(adminPassword) &&
            string.Equals(email, adminEmail, StringComparison.OrdinalIgnoreCase) &&
            password == adminPassword)
        {
            return new AppUser
            {
                Id = 0,
                Email = adminEmail,
                Name = "Admin",
                Role = "Admin"
            };
        }

        var account = await _accounts.FindByEmailPasswordAsync(email, password);
        if (account?.AccountEmail is null) return null;

        var role = account.AccountRole switch
        {
            1 => "Staff",
            2 => "Lecturer",
            _ => "Lecturer"
        };

        return new AppUser
        {
            Id = account.AccountID,
            Email = account.AccountEmail,
            Name = account.AccountName ?? account.AccountEmail,
            Role = role
        };
    }
}

