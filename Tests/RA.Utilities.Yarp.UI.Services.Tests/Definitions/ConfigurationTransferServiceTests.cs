using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using FluentValidation;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RA.Utilities.Yarp.Api.Contracts.Cluster;
using RA.Utilities.Yarp.Api.Contracts.Definitions;
using RA.Utilities.Yarp.Api.Contracts.Route;
using RA.Utilities.Yarp.UI.Services.Definitions;

namespace RA.Utilities.Yarp.UI.Services.Tests.Definitions;

public sealed class ConfigurationTransferServiceTests
{
    [Fact]
    public async Task ImportAsync_UnknownClusterReference_DoesNotTrackOrSavePartialConfiguration()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        DbContextOptions<TestYarpDataStore> options = new DbContextOptionsBuilder<TestYarpDataStore>()
            .UseSqlite(connection)
            .Options;

        await using var store = new TestYarpDataStore(options);
        await store.Database.EnsureCreatedAsync();

        var service = new ConfigurationTransferService(
            store,
            new InlineValidator<ClusterContract>(),
            new InlineValidator<RouteContract>(),
            Options.Create(new JsonOptions()));

        const string json = """
        {
          "ReverseProxy": {
            "Clusters": {
              "orders-cluster": {
                "Destinations": {
                  "orders-a": { "Address": "https://orders-a.internal/" }
                }
              }
            },
            "Routes": {
              "orders-api": {
                "ClusterId": "missing-cluster",
                "Match": { "Path": "/api/orders/{**catch-all}" }
              }
            }
          }
        }
        """;

        await using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));

        Result<ImportResultContract> result = await service.ImportAsync(stream, CancellationToken.None);

        result.Succeeded.Should().BeFalse();
        result.Error!.Kind.Should().Be(ErrorKind.Validation);
        result.Error.Errors.Should().ContainKey("Routes['orders-api'].ClusterId");

        store.ChangeTracker.Entries().Should().BeEmpty();
        (await store.Clusters.CountAsync()).Should().Be(0);
    }
}
