using DataAccessObjects.DAO;
using BusinessObjects.Models;
using Repositories.Interfaces;

namespace Repositories.Implementations;

public class SystemAccountRepository : ISystemAccountRepository
{
    public Task<SystemAccount?> FindByEmailPasswordAsync(string email, string password) =>
        SystemAccountDao.Instance.FindByEmailPasswordAsync(email, password);

    public Task<SystemAccount?> GetByIdAsync(short id) =>
        SystemAccountDao.Instance.GetByIdAsync(id);

    public Task<List<SystemAccount>> SearchAsync(string? q) =>
        SystemAccountDao.Instance.SearchAsync(q);

    public Task CreateAsync(SystemAccount account) =>
        SystemAccountDao.Instance.CreateAsync(account);

    public Task UpdateAsync(SystemAccount account) =>
        SystemAccountDao.Instance.UpdateAsync(account);

    public Task DeleteAsync(short id) =>
        SystemAccountDao.Instance.DeleteAsync(id);
}


