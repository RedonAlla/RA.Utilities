using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace RA.Utilities.Yarp.UI.Services.Tests;

public abstract class YarpServiceTestBase : IDisposable
{
    protected YarpServiceTestBase()
    {
        Database = new TestDatabase();
        Store = Database.CreateContext();
    }

    protected TestDatabase Database { get; }

    protected TestYarpDataStore Store { get; }

    protected async Task SeedAsync(Action<TestYarpDataStore> seed)
    {
        using TestYarpDataStore context = Database.CreateContext();
        seed(context);
        await context.SaveChangesAsync();
    }

    protected TestYarpDataStore CreateVerificationContext() => Database.CreateContext();

    public void Dispose()
    {
        Store.Dispose();
        Database.Dispose();
    }
}
