using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RA.Utilities.Yarp.Entities;

namespace RA.Utilities.Yarp.EfSqlite.Extensions;

/// <summary>
/// Provides extension methods for registering the YARP SQLite data store.
/// </summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers <see cref="YarpSqliteDbContext"/> with the SQLite provider as a scoped service,
        /// along with its <see cref="IYarpDataStore"/> abstraction.
        /// </summary>
        /// <remarks>
        /// The context and the data store resolve to the same scoped instance, so changes saved through
        /// either are tracked by the same <see cref="DbContext"/>.
        /// </remarks>
        /// <param name="connectionString">The SQLite connection string.</param>
        /// <returns>The <see cref="IServiceCollection"/> for chaining.</returns>
        public IServiceCollection AddYarpSqliteDbContext(string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

            services.AddDbContext<YarpSqliteDbContext>(options => options.UseSqlite(connectionString));
            services.AddScoped<IYarpDataStore>(provider => provider.GetRequiredService<YarpSqliteDbContext>());

            return services;
        }
    }
}
