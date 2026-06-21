using BusinessObjects.Models;

namespace Services.Interfaces;
public interface ISystemAccountService
{
    Task<List<SystemAccount>> SearchAsync(string? q);
    Task<SystemAccount?> GetByIdAsync(short id);
    Task CreateAsync(SystemAccount account);
    Task UpdateAsync(SystemAccount account);
    Task DeleteAsync(short id);
}

