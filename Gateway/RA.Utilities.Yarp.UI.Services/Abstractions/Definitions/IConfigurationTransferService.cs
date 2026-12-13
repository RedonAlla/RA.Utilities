using System.IO;
using System.Threading;
using System.Threading.Tasks;
using RA.Utilities.Yarp.Api.Contracts.Definitions;

namespace RA.Utilities.Yarp.UI.Services.Abstractions.Definitions;

/// <summary>
/// Provides operations for importing and exporting configuration data.
/// </summary>
public interface IConfigurationTransferService
{
    /// <summary>
    /// Imports configuration data from the provided stream.
    /// </summary>
    /// <param name="stream">The stream containing the configuration data to import.</param>
    /// <param name="cancellationToken">A token to cancel the import operation.</param>
    /// <returns>The result of the import operation.</returns>
    Task<Result<ImportResultContract>> ImportAsync(Stream stream, CancellationToken cancellationToken);

    /// <summary>
    /// Exports configuration data.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the export operation.</param>
    /// <returns>The exported configuration data.</returns>
    Task<Result<byte[]>> ExportAsync(CancellationToken cancellationToken);
}