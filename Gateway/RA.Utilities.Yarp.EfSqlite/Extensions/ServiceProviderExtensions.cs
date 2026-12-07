using System;
using Microsoft.Extensions.DependencyInjection;

namespace RA.Utilities.Yarp.EfSqlite.Extensions;

/// <summary>
/// Provides extension methods for initializing and seeding the YARP proxy configuration database.
/// </summary>
public static class ServiceProviderExtensions
{
    extension(IServiceProvider services)
    {
        /// <summary>
        /// Ensures that the YARP proxy configuration SQLite database exists.
        /// </summary>
        /// <remarks>
        /// Resolves a scoped <see cref="YarpSqliteDbContext"/> from a new scope; the database is created
        /// when it does not exist and left untouched otherwise.
        /// </remarks>
        public void EnsureProxyConfigDatabaseCreated()
        {
            using IServiceScope scope = services.CreateScope();
            YarpSqliteDbContext db = scope.ServiceProvider.GetRequiredService<YarpSqliteDbContext>();

            db.Database.EnsureCreated();
        }

        /// <summary>
        /// Seeds the YARP proxy configuration SQLite database with sample clusters and routes
        /// when the database is empty.
        /// </summary>
        /// <remarks>
        /// Resolves a scoped <see cref="YarpSqliteDbContext"/> from a new scope. Seeding is skipped
        /// when the database already contains clusters or routes. Create the schema first with
        /// <see cref="EnsureProxyConfigDatabaseCreated"/>.
        /// </remarks>
        public void SeedProxyConfigDatabase()
        {
            using IServiceScope scope = services.CreateScope();
            YarpSqliteDbContext db = scope.ServiceProvider.GetRequiredService<YarpSqliteDbContext>();

            DatabaseSeeder.Seed(db);
        }
    }
}
