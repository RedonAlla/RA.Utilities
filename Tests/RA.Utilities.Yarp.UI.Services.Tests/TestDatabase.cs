using System;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace RA.Utilities.Yarp.UI.Services.Tests;

public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<TestYarpDataStore> _options;

    public TestDatabase()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
        _options = new DbContextOptionsBuilder<TestYarpDataStore>()
            .UseSqlite(_connection)
            .Options;

        using TestYarpDataStore context = CreateContext();
        context.Database.EnsureCreated();
    }

    public TestYarpDataStore CreateContext() => new(_options);

    public void Dispose() => _connection.Dispose();
}
