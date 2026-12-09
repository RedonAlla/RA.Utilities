using Microsoft.AspNetCore.OpenApi;
using System;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using FluentAssertions;
using Microsoft.OpenApi;
using RA.Utilities.OpenApi.SchemaTransformers;

namespace RA.Utilities.Tests.RA.Utilities.OpenApi.SchemaTransformers;

/// <summary>
/// Contains unit tests for the <see cref="EnumXmlSchemaTransformer"/> class.
/// </summary>
public class EnumXmlSchemaTransformerTests
{
    private const string PaymentStatusId = "RA.Utilities.Tests.RA.Utilities.OpenApi.SchemaTransformers.PaymentStatus";

    [Fact]
    public async Task TransformAsync_WithNonEnumType_ShouldDoNothing()
    {
        // Arrange
        var transformer = new EnumXmlSchemaTransformer("does-not-exist.xml");
        var schema = new OpenApiSchema();

        // Act
        await transformer.TransformAsync(schema, OpenApiTestHelpers.CreateSchemaContext(typeof(string)), default);

        // Assert
        schema.Description.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WithMissingXmlFile_ShouldDoNothing()
    {
        // Arrange
        var transformer = new EnumXmlSchemaTransformer(Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".xml"));
        var schema = new OpenApiSchema();

        // Act
        await transformer.TransformAsync(schema, OpenApiTestHelpers.CreateSchemaContext(typeof(PaymentStatus)), default);

        // Assert
        schema.Description.Should().BeNull();
    }

    [Fact]
    public async Task TransformAsync_WithDocumentedEnum_ShouldAppendMarkdownTable()
    {
        // Arrange
        string xmlPath = CreateXmlFile($"""
            <?xml version="1.0" encoding="utf-8"?>
            <doc>
              <members>
                <member name="F:{PaymentStatusId}.Pending"><summary>Awaiting payment.</summary></member>
                <member name="F:{PaymentStatusId}.Completed"><summary>Payment completed.</summary><remarks>Funds captured.</remarks></member>
                <member name="F:{PaymentStatusId}.Failed"><remarks>No summary.</remarks></member>
              </members>
            </doc>
            """);

        try
        {
            var transformer = new EnumXmlSchemaTransformer(xmlPath);
            var schema = new OpenApiSchema { Description = "Payment status." };

            // Act
            await transformer.TransformAsync(schema, OpenApiTestHelpers.CreateSchemaContext(typeof(PaymentStatus)), default);

            // Assert
            schema.Description.Should().StartWith("Payment status.");
            schema.Description.Should().Contain("| Value | Description |");
            schema.Description.Should().Contain("| Pending | Awaiting payment. |");
            schema.Description.Should().Contain("| Completed | Payment completed. Funds captured. |");
            schema.Description.Should().NotContain("| Failed |");
        }
        finally
        {
            File.Delete(xmlPath);
        }
    }

    [Fact]
    public async Task TransformAsync_WithoutDocumentedMembers_ShouldAppendTableHeader()
    {
        // Arrange
        string xmlPath = CreateXmlFile($"""
            <?xml version="1.0" encoding="utf-8"?>
            <doc>
              <members>
                <member name="T:SomeOtherType"><summary>Unrelated.</summary></member>
              </members>
            </doc>
            """);

        try
        {
            var transformer = new EnumXmlSchemaTransformer(xmlPath);
            var schema = new OpenApiSchema();

            // Act
            await transformer.TransformAsync(schema, OpenApiTestHelpers.CreateSchemaContext(typeof(PaymentStatus)), default);

            // Assert
            schema.Description.Should().Contain("| Value | Description |");
            schema.Description.Should().NotContain("| Pending |");
        }
        finally
        {
            File.Delete(xmlPath);
        }
    }

    [Fact]
    public async Task TransformAsync_CalledTwice_ShouldReuseCachedXmlDocument()
    {
        // Arrange
        string xmlPath = CreateXmlFile($"""
            <?xml version="1.0" encoding="utf-8"?>
            <doc>
              <members>
                <member name="F:{PaymentStatusId}.Pending"><summary>Awaiting payment.</summary></member>
              </members>
            </doc>
            """);

        try
        {
            var transformer = new EnumXmlSchemaTransformer(xmlPath);
            OpenApiSchemaTransformerContext context = OpenApiTestHelpers.CreateSchemaContext(typeof(PaymentStatus));
            var schema = new OpenApiSchema();

            // Act
            await transformer.TransformAsync(schema, context, default);
            string descriptionAfterFirstCall = schema.Description!;
            await transformer.TransformAsync(schema, context, default);

            // Assert
            descriptionAfterFirstCall.Should().Contain("| Pending | Awaiting payment. |");
            schema.Description.Should().Contain("| Pending | Awaiting payment. |");
        }
        finally
        {
            File.Delete(xmlPath);
        }
    }

    [Fact]
    public async Task TransformAsync_WithMemberWithoutNameAttribute_ShouldSkipIt()
    {
        // Arrange
        string xmlPath = CreateXmlFile($"""
            <?xml version="1.0" encoding="utf-8"?>
            <doc>
              <members>
                <member><summary>Nameless member.</summary></member>
                <member name="F:{PaymentStatusId}.Pending"><summary>Awaiting payment.</summary></member>
              </members>
            </doc>
            """);

        try
        {
            var transformer = new EnumXmlSchemaTransformer(xmlPath);
            var schema = new OpenApiSchema();

            // Act
            await transformer.TransformAsync(schema, OpenApiTestHelpers.CreateSchemaContext(typeof(PaymentStatus)), default);

            // Assert
            schema.Description.Should().Contain("| Pending | Awaiting payment. |");
            schema.Description.Should().NotContain("Nameless member.");
        }
        finally
        {
            File.Delete(xmlPath);
        }
    }

    [Fact]
    public async Task TransformAsync_WhenCacheIsFilledBeforeLock_ShouldReturnTheCachedDocument()
    {
        // Arrange
        string xmlPath = CreateXmlFile($"""
            <?xml version="1.0" encoding="utf-8"?>
            <doc>
              <members>
                <member name="F:{PaymentStatusId}.Pending"><summary>Awaiting payment.</summary></member>
              </members>
            </doc>
            """);

        try
        {
            var transformer = new EnumXmlSchemaTransformer(xmlPath);
            FieldInfo cacheField = typeof(EnumXmlSchemaTransformer)
                .GetField("_xmlDocCache", BindingFlags.NonPublic | BindingFlags.Instance)!;
            var xmlLock = (Lock)typeof(EnumXmlSchemaTransformer)
                .GetField("_xmlDocLock", BindingFlags.NonPublic | BindingFlags.Instance)!
                .GetValue(transformer)!;

            OpenApiSchemaTransformerContext context = OpenApiTestHelpers.CreateSchemaContext(typeof(PaymentStatus));
            var schema = new OpenApiSchema();
            Task? transformTask = null;

            // The worker reads an empty cache, then blocks on the lock; the cache is
            // populated while it is blocked so the double-checked read must hit.
            var worker = new Thread(() => transformTask = transformer.TransformAsync(schema, context, default));

            xmlLock.Enter();
            try
            {
                worker.Start();
                SpinWait.SpinUntil(() => (worker.ThreadState & ThreadState.WaitSleepJoin) != 0, TimeSpan.FromSeconds(5));
                cacheField.SetValue(transformer, XDocument.Parse("<doc><members /></doc>"));
            }
            finally
            {
                xmlLock.Exit();
            }

            worker.Join();
            await transformTask!;

            // Assert
            schema.Description.Should().Contain("| Value | Description |");
        }
        finally
        {
            File.Delete(xmlPath);
        }
    }

    private static string CreateXmlFile(string content)
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".xml");
        File.WriteAllText(path, content);
        return path;
    }
}

/// <summary>
/// A sample enum used by the <see cref="EnumXmlSchemaTransformerTests"/>.
/// </summary>
public enum PaymentStatus
{
    /// <summary>Awaiting payment.</summary>
    Pending,

    /// <summary>Payment completed.</summary>
    Completed,

    /// <summary>Payment failed.</summary>
    Failed,
}
