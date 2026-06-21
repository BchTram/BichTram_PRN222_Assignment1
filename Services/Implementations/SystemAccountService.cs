using BusinessObjects.Models;
using Repositories.Interfaces;
using Services.Interfaces;

namespace Services.Implementations;

public class SystemAccountService : ISystemAccountService
{
    private readonly ISystemAccountRepository _repo;

    public SystemAccountService(ISystemAccountRepository repo)
    {
        _repo = repo;
    }

    public Task<List<SystemAccount>> SearchAsync(string? q) => _repo.SearchAsync(q);
    public Task<SystemAccount?> GetByIdAsync(short id) => _repo.GetByIdAsync(id);
    public Task CreateAsync(SystemAccount account) => _repo.CreateAsync(account);
    public Task UpdateAsync(SystemAccount account) => _repo.UpdateAsync(account);
    public Task DeleteAsync(short id) => _repo.DeleteAsync(id);
}

