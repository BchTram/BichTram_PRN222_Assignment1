using BusinessObjects.Models;
using DataAccessObjects.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace DataAccessObjects.DAO;

public sealed class SystemAccountDao
{
    private static readonly Lazy<SystemAccountDao> _instance = new(() => new SystemAccountDao());

    private SystemAccountDao()
    {
    }

    public static SystemAccountDao Instance => _instance.Value;

    public async Task<SystemAccount?> FindByEmailPasswordAsync(string email, string password)
    {
        await using var db = FUNewsManagementContextFactory.Instance.CreateDbContext();
        return await db.SystemAccounts.AsNoTracking()
            .FirstOrDefaultAsync(a => a.AccountEmail == email && a.AccountPassword == password);
    }

    public async Task<SystemAccount?> GetByIdAsync(short id)
    {
        await using var db = FUNewsManagementContextFactory.Instance.CreateDbContext();
        return await db.SystemAccounts.AsNoTracking().FirstOrDefaultAsync(a => a.AccountID == id);
    }

    public async Task<List<SystemAccount>> SearchAsync(string? q)
    {
        await using var db = FUNewsManagementContextFactory.Instance.CreateDbContext();
        var query = db.SystemAccounts.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            query = query.Where(a =>
                (a.AccountName ?? "").Contains(q) ||
                (a.AccountEmail ?? "").Contains(q));
        }

        return await query.OrderBy(a => a.AccountID).ToListAsync();
    }

    public async Task CreateAsync(SystemAccount account)
    {
        await using var db = FUNewsManagementContextFactory.Instance.CreateDbContext();
        db.SystemAccounts.Add(account);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(SystemAccount account)
    {
        await using var db = FUNewsManagementContextFactory.Instance.CreateDbContext();
        db.SystemAccounts.Update(account);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(short id)
    {
        await using var db = FUNewsManagementContextFactory.Instance.CreateDbContext();
        var entity = await db.SystemAccounts.FirstOrDefaultAsync(a => a.AccountID == id);
        if (entity is null) return;
        db.SystemAccounts.Remove(entity);
        await db.SaveChangesAsync();
    }
}

