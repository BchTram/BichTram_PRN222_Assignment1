using Microsoft.EntityFrameworkCore;


namespace DataAccessObjects.Infrastructure;

public sealed class FUNewsManagementContextFactory
{
    private static readonly Lazy<FUNewsManagementContextFactory> _instance =
        new(() => new FUNewsManagementContextFactory());

    private DbContextOptions<FUNewsManagementContext>? _options;

    private FUNewsManagementContextFactory()
    {
    }

    public static FUNewsManagementContextFactory Instance => _instance.Value;

    public void Configure(DbContextOptions<FUNewsManagementContext> options)
    {
        _options = options;
    }

    public FUNewsManagementContext CreateDbContext()
    {
        if (_options is null)
        {
            throw new InvalidOperationException(
                "FUNewsManagementContextFactory is not configured. Call Configure() at application startup.");
        }

        return new FUNewsManagementContext(_options);
    }
}


