
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using NexaPOS.Application.Interfaces;
using NexaPOS.Infrastructure.Services;
using System.IO;

namespace NexaPOS.Infrastructure.Persistence;

public class ApplicationDbContextFactory
    : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var basePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "../NexaPOS.Web");

        IConfigurationRoot configuration =
            new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile(
                    "appsettings.json",
                    optional: false,
                    reloadOnChange: false)
                .Build();

        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "DefaultConnection was not found.");

        var builder =
            new DbContextOptionsBuilder<ApplicationDbContext>();

        builder.UseSqlServer(
            connectionString,
            sql =>
            {
                sql.MigrationsAssembly(
                    typeof(ApplicationDbContext).Assembly.FullName);
            });

        // Design-Time: no authenticated user exists.
        ICurrentUserService currentUserService =
            new DesignTimeCurrentUserService();

        return new ApplicationDbContext(
            builder.Options,
            currentUserService);
    }

    private class DesignTimeCurrentUserService : ICurrentUserService
    {
        public string? UserId => null;

        public string? UserName => null;

        public Task<Guid?> GetDefaultCashBoxIdAsync(
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<Guid?>(null);
        }

        public Task<string?> GetDefaultCashBoxNameAsync(
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<string?>(null);
        }
    }
}
