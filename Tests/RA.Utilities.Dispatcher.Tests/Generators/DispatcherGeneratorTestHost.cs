using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using RA.Utilities.Dispatcher.Generators;
using VB = Microsoft.CodeAnalysis.VisualBasic;

namespace RA.Utilities.Dispatcher.Tests.Generators;

/// <summary>
/// Shared host for running the dispatcher and handler registration source generators over
/// in-memory compilations that reference the real <c>RA.Utilities.Dispatcher</c> runtime assembly,
/// so the generated code is compiled and validated against the actual contracts.
/// </summary>
internal static class DispatcherGeneratorTestHost
{
    /// <summary>
    /// The preprocessor symbol that disables the generated module initializers (the test seam
    /// honored by both generators), so loading a generated assembly does not pollute the
    /// process-wide registration queues.
    /// </summary>
    public const string DisableModuleInitializerDefine = "RA_UTILITIES_DISPATCHER_DISABLE_MODULE_INITIALIZER";

    /// <summary>
    /// The hint name of the generated dispatcher implementation.
    /// </summary>
    public const string DispatcherHintName = "RA.Utilities.Dispatcher.Dispatcher.g.cs";

    /// <summary>
    /// The hint name of the generated handler registration initializer.
    /// </summary>
    public const string HandlerRegistrationsHintName = "RA.Utilities.Dispatcher.HandlerRegistrations.g.cs";

    /// <summary>
    /// The default parse options (latest language version, module initializers enabled).
    /// </summary>
    public static readonly CSharpParseOptions DefaultParseOptions = new(LanguageVersion.Latest);

    /// <summary>
    /// Parse options with the module-initializer test seam enabled.
    /// </summary>
    public static readonly CSharpParseOptions InitializerDisabledParseOptions =
        new(LanguageVersion.Latest, preprocessorSymbols: [DisableModuleInitializerDefine]);

    private static readonly Lazy<ImmutableArray<MetadataReference>> FullReferences = new(
        static () => CreateReferences(includeRuntime: true));

    private static readonly Lazy<ImmutableArray<MetadataReference>> ReferencesWithoutRuntime = new(
        static () => CreateReferences(includeRuntime: false));

    private static readonly Lazy<ImmutableArray<MetadataReference>> ReferencesWithoutModuleInitializer = new(
        static () => CreateReferencesWithoutModuleInitializer());

    /// <summary>
    /// Runs the dispatcher implementation generator over the given sources.
    /// </summary>
    /// <param name="sources">The input sources (messages and handlers only).</param>
    /// <param name="parseOptions">Optional parse options (for example the module-initializer test seam).</param>
    /// <param name="additionalReferences">Optional extra metadata references (for example a message class library).</param>
    /// <param name="includeRuntime">Whether to reference the real <c>RA.Utilities.Dispatcher</c> assembly.</param>
    /// <param name="allowUnsafe">Whether the compilation allows unsafe code (needed for pointer-typed test sources).</param>
    /// <returns>The output compilation and the driver run result.</returns>
    public static (Compilation OutputCompilation, GeneratorDriverRunResult RunResult) RunDispatcherGenerator(
        string[] sources,
        CSharpParseOptions? parseOptions = null,
        IEnumerable<MetadataReference>? additionalReferences = null,
        bool includeRuntime = true,
        bool allowUnsafe = false) =>
        RunGenerator(
            new DispatcherImplementationGenerator(),
            sources,
            parseOptions,
            additionalReferences,
            includeRuntime ? FullReferences.Value : ReferencesWithoutRuntime.Value,
            allowUnsafe);

    /// <summary>
    /// Runs the handler registration generator over the given sources.
    /// </summary>
    /// <param name="sources">The input sources (messages and handlers only).</param>
    /// <param name="parseOptions">Optional parse options (for example the module-initializer test seam).</param>
    /// <param name="additionalReferences">Optional extra metadata references.</param>
    /// <param name="includeRuntime">Whether to reference the real <c>RA.Utilities.Dispatcher</c> assembly.</param>
    /// <returns>The output compilation and the driver run result.</returns>
    public static (Compilation OutputCompilation, GeneratorDriverRunResult RunResult) RunHandlerRegistrationGenerator(
        string[] sources,
        CSharpParseOptions? parseOptions = null,
        IEnumerable<MetadataReference>? additionalReferences = null,
        bool includeRuntime = true) =>
        RunGenerator(
            new HandlerRegistrationGenerator(),
            sources,
            parseOptions,
            additionalReferences,
            includeRuntime ? FullReferences.Value : ReferencesWithoutRuntime.Value);

    /// <summary>
    /// Runs the dispatcher implementation generator over the given sources, compiled against
    /// reference assemblies that do not declare <c>System.Runtime.CompilerServices.ModuleInitializerAttribute</c>
    /// (modeling a target framework without module initializer support).
    /// </summary>
    /// <param name="sources">The input sources (messages and handlers only).</param>
    /// <returns>The output compilation and the driver run result.</returns>
    public static (Compilation OutputCompilation, GeneratorDriverRunResult RunResult) RunDispatcherGeneratorWithoutModuleInitializer(
        string[] sources) =>
        RunGenerator(
            new DispatcherImplementationGenerator(),
            sources,
            DefaultParseOptions,
            additionalReferences: null,
            ReferencesWithoutModuleInitializer.Value);

    /// <summary>
    /// Runs the handler registration generator over the given sources, compiled against reference
    /// assemblies that do not declare <c>System.Runtime.CompilerServices.ModuleInitializerAttribute</c>
    /// (modeling a target framework without module initializer support).
    /// </summary>
    /// <param name="sources">The input sources (messages and handlers only).</param>
    /// <returns>The output compilation and the driver run result.</returns>
    public static (Compilation OutputCompilation, GeneratorDriverRunResult RunResult) RunHandlerRegistrationGeneratorWithoutModuleInitializer(
        string[] sources) =>
        RunGenerator(
            new HandlerRegistrationGenerator(),
            sources,
            DefaultParseOptions,
            additionalReferences: null,
            ReferencesWithoutModuleInitializer.Value);

    /// <summary>
    /// Runs the given generator over a Visual Basic compilation, modeling a VB project that
    /// references the package: the parse options supplied to the generator are then
    /// <see cref="VB.VisualBasicParseOptions"/> rather than <see cref="CSharpParseOptions"/>.
    /// </summary>
    /// <param name="generator">The generator to run.</param>
    /// <param name="sources">The Visual Basic input sources.</param>
    /// <returns>The output compilation and the driver run result.</returns>
    public static (Compilation OutputCompilation, GeneratorDriverRunResult RunResult) RunGeneratorWithVisualBasic(
        IIncrementalGenerator generator,
        string[] sources)
    {
        var compilation = VB.VisualBasicCompilation.Create(
            "RA.Utilities.Dispatcher.Generators.VisualBasicAssembly",
            sources.Select(static source => VB.VisualBasicSyntaxTree.ParseText(source)),
            FullReferences.Value,
            new VB.VisualBasicCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        GeneratorDriver driver = VB.VisualBasicGeneratorDriver.Create(
            generators: [generator.AsSourceGenerator()],
            parseOptions: VB.VisualBasicParseOptions.Default);

        driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out Compilation outputCompilation, out _);

        return (outputCompilation, driver.GetRunResult());
    }

    /// <summary>
    /// Emits a reference assembly that declares a public message class implementing
    /// <c>IRequest&lt;int*&gt;</c>. No C# compiler accepts a pointer type argument (and
    /// <c>Reflection.Emit</c> rejects it too), so the metadata is built by hand to model a
    /// pointer-response message arriving from a referenced (IL-built) library.
    /// </summary>
    /// <param name="namespaceName">The namespace of the message class.</param>
    /// <param name="typeName">The name of the message class.</param>
    /// <returns>The metadata reference of the emitted assembly.</returns>
    public static MetadataReference CreatePointerResponseMessageReference(string namespaceName, string typeName)
    {
        var metadata = new System.Reflection.Metadata.Ecma335.MetadataBuilder();

        System.Reflection.Metadata.AssemblyReferenceHandle coreLibraryReference =
            AddAssemblyReference(metadata, typeof(object).Assembly.GetName());
        System.Reflection.Metadata.AssemblyReferenceHandle dispatcherReference =
            AddAssemblyReference(metadata, typeof(global::RA.Utilities.Dispatcher.Abstractions.IDispatcher).Assembly.GetName());

        System.Reflection.Metadata.TypeReferenceHandle objectType = metadata.AddTypeReference(
            coreLibraryReference,
            metadata.GetOrAddString("System"),
            metadata.GetOrAddString("Object"));

        System.Reflection.Metadata.TypeReferenceHandle requestOfT = metadata.AddTypeReference(
            dispatcherReference,
            metadata.GetOrAddString("RA.Utilities.Dispatcher.Abstractions"),
            metadata.GetOrAddString("IRequest`1"));

        // IRequest<int*>
        var specification = new System.Reflection.Metadata.BlobBuilder();
        new System.Reflection.Metadata.Ecma335.BlobEncoder(specification)
            .TypeSpecificationSignature()
            .GenericInstantiation(requestOfT, genericArgumentCount: 1, isValueType: false)
            .AddArgument()
            .Pointer()
            .Int32();

        metadata.AddModule(
            0,
            metadata.GetOrAddString("PointerMessages.dll"),
            metadata.GetOrAddGuid(new Guid("0E5C4A63-5D2B-4A1C-9C0E-6E4B7A3F2D11")),
            default,
            default);
        metadata.AddAssembly(
            metadata.GetOrAddString($"RA.Utilities.Dispatcher.Tests.{namespaceName}.PointerMessages"),
            new Version(1, 0, 0, 0),
            default,
            default,
            default,
            default);

        // TypeDef row 1 is always the <Module> pseudo-type.
        metadata.AddTypeDefinition(
            default,
            default,
            metadata.GetOrAddString("<Module>"),
            default,
            default,
            default);

        System.Reflection.Metadata.TypeDefinitionHandle messageType = metadata.AddTypeDefinition(
            System.Reflection.TypeAttributes.Public | System.Reflection.TypeAttributes.Sealed,
            metadata.GetOrAddString(namespaceName),
            metadata.GetOrAddString(typeName),
            objectType,
            fieldList: default,
            methodList: default);
        metadata.AddInterfaceImplementation(messageType, metadata.AddTypeSpecification(metadata.GetOrAddBlob(specification)));

        var metadataRoot = new System.Reflection.Metadata.Ecma335.MetadataRootBuilder(metadata);
        var peBuilder = new System.Reflection.PortableExecutable.ManagedPEBuilder(
            System.Reflection.PortableExecutable.PEHeaderBuilder.CreateLibraryHeader(),
            metadataRoot,
            ilStream: new System.Reflection.Metadata.BlobBuilder(),
            flags: System.Reflection.PortableExecutable.CorFlags.ILOnly);

        var image = new System.Reflection.Metadata.BlobBuilder();
        peBuilder.Serialize(image);

        return MetadataReference.CreateFromImage(image.ToArray());
    }

    private static System.Reflection.Metadata.AssemblyReferenceHandle AddAssemblyReference(
        System.Reflection.Metadata.Ecma335.MetadataBuilder metadata,
        System.Reflection.AssemblyName assemblyName)
    {
        byte[]? publicKeyToken = assemblyName.GetPublicKeyToken();
        System.Reflection.Metadata.BlobHandle token = publicKeyToken is { Length: > 0 }
            ? metadata.GetOrAddBlob(publicKeyToken)
            : default;

        return metadata.AddAssemblyReference(
            metadata.GetOrAddString(assemblyName.Name!),
            assemblyName.Version ?? new Version(1, 0, 0, 0),
            default,
            token,
            default,
            default);
    }

    /// <summary>
    /// Creates an in-memory compilation with the given sources, referencing the trusted platform
    /// assemblies and (by default) the real <c>RA.Utilities.Dispatcher</c> runtime assembly.
    /// </summary>
    /// <param name="sources">The input sources.</param>
    /// <param name="parseOptions">Optional parse options.</param>
    /// <param name="additionalReferences">Optional extra metadata references.</param>
    /// <param name="includeRuntime">Whether to reference the real <c>RA.Utilities.Dispatcher</c> assembly.</param>
    /// <param name="assemblyName">The assembly name of the compilation.</param>
    /// <param name="outputKind">The output kind of the compilation.</param>
    /// <param name="allowUnsafe">Whether the compilation allows unsafe code.</param>
    /// <returns>The compilation.</returns>
    public static CSharpCompilation CreateCompilation(
        string[] sources,
        CSharpParseOptions? parseOptions = null,
        IEnumerable<MetadataReference>? additionalReferences = null,
        bool includeRuntime = true,
        string assemblyName = "RA.Utilities.Dispatcher.Generators.TestAssembly",
        OutputKind outputKind = OutputKind.DynamicallyLinkedLibrary,
        bool allowUnsafe = false) =>
        CreateCompilation(
            sources,
            includeRuntime ? FullReferences.Value : ReferencesWithoutRuntime.Value,
            parseOptions,
            additionalReferences,
            assemblyName,
            outputKind,
            allowUnsafe);

    private static CSharpCompilation CreateCompilation(
        string[] sources,
        ImmutableArray<MetadataReference> references,
        CSharpParseOptions? parseOptions,
        IEnumerable<MetadataReference>? additionalReferences,
        string assemblyName = "RA.Utilities.Dispatcher.Generators.TestAssembly",
        OutputKind outputKind = OutputKind.DynamicallyLinkedLibrary,
        bool allowUnsafe = false)
    {
        SyntaxTree[] syntaxTrees = sources
            .Select(source => CSharpSyntaxTree.ParseText(source, parseOptions ?? DefaultParseOptions))
            .ToArray();

        if (additionalReferences is not null)
        {
            references = references.AddRange(additionalReferences);
        }

        return CSharpCompilation.Create(
            assemblyName,
            syntaxTrees,
            references,
            new CSharpCompilationOptions(outputKind, allowUnsafe: allowUnsafe));
    }

    /// <summary>
    /// Compiles the given sources into an in-memory assembly and returns it as a metadata reference.
    /// Used to model messages and handlers declared in a referenced class library.
    /// </summary>
    /// <param name="sources">The sources of the referenced library.</param>
    /// <param name="assemblyName">The assembly name of the referenced library.</param>
    /// <param name="additionalReferences">Optional extra metadata references.</param>
    /// <param name="includeRuntime">Whether to reference the real <c>RA.Utilities.Dispatcher</c> assembly.</param>
    /// <returns>The metadata reference of the compiled library.</returns>
    public static MetadataReference CompileToReference(
        string[] sources,
        string assemblyName,
        IEnumerable<MetadataReference>? additionalReferences = null,
        bool includeRuntime = true)
    {
        CSharpCompilation compilation = CreateCompilation(
            sources,
            parseOptions: null,
            additionalReferences,
            includeRuntime,
            assemblyName);

        using var stream = new MemoryStream();
        EmitResult emitResult = compilation.Emit(stream);

        if (!emitResult.Success)
        {
            throw new InvalidOperationException($"Compilation failed:{Environment.NewLine}{DescribeErrors(compilation)}");
        }

        return MetadataReference.CreateFromImage(stream.ToArray());
    }

    /// <summary>
    /// Compiles the given sources into a netmodule and returns its metadata. The caller owns the
    /// metadata and must keep it alive while references derived from it are in use.
    /// </summary>
    /// <param name="sources">The sources of the module.</param>
    /// <param name="moduleName">The name of the module.</param>
    /// <returns>The module metadata.</returns>
    public static ModuleMetadata EmitModule(string[] sources, string moduleName)
    {
        CSharpCompilation compilation = CreateCompilation(
            sources,
            parseOptions: null,
            additionalReferences: null,
            includeRuntime: false,
            assemblyName: moduleName,
            outputKind: OutputKind.NetModule);

        using var stream = new MemoryStream();
        EmitResult emitResult = compilation.Emit(stream);

        if (!emitResult.Success)
        {
            throw new InvalidOperationException($"Compilation failed:{Environment.NewLine}{DescribeErrors(compilation)}");
        }

        return ModuleMetadata.CreateFromImage(ImmutableArray.Create(stream.ToArray()));
    }

    /// <summary>
    /// Gets the generated source with the specified hint name, or <see langword="null"/> when the
    /// generator did not produce it.
    /// </summary>
    /// <param name="runResult">The driver run result.</param>
    /// <param name="hintName">The hint name of the generated source.</param>
    /// <returns>The generated source text, or <see langword="null"/>.</returns>
    public static string? TryGetGeneratedSource(GeneratorDriverRunResult runResult, string hintName)
    {
        foreach (GeneratedSourceResult source in runResult.Results.SelectMany(static result => result.GeneratedSources))
        {
            if (string.Equals(source.HintName, hintName, StringComparison.Ordinal))
            {
                return source.SourceText.ToString();
            }
        }

        return null;
    }

    /// <summary>
    /// Gets the generated sources produced by the run.
    /// </summary>
    /// <param name="runResult">The driver run result.</param>
    /// <returns>The generated sources.</returns>
    public static ImmutableArray<GeneratedSourceResult> GetGeneratedSources(GeneratorDriverRunResult runResult) =>
        runResult.Results.SelectMany(static result => result.GeneratedSources).ToImmutableArray();

    /// <summary>
    /// Gets the errors reported by the compilation (compilation diagnostics only, not generator diagnostics).
    /// </summary>
    /// <param name="compilation">The compilation.</param>
    /// <returns>The error diagnostics.</returns>
    public static ImmutableArray<Diagnostic> GetCompilationErrors(Compilation compilation) =>
        compilation.GetDiagnostics().Where(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error).ToImmutableArray();

    /// <summary>
    /// Describes the errors reported by the compilation.
    /// </summary>
    /// <param name="compilation">The compilation.</param>
    /// <returns>The error text, or an empty string when there are no errors.</returns>
    public static string DescribeErrors(Compilation compilation) =>
        string.Join(Environment.NewLine, GetCompilationErrors(compilation).Select(static diagnostic => diagnostic.ToString()));

    private static (Compilation OutputCompilation, GeneratorDriverRunResult RunResult) RunGenerator(
        IIncrementalGenerator generator,
        string[] sources,
        CSharpParseOptions? parseOptions,
        IEnumerable<MetadataReference>? additionalReferences,
        ImmutableArray<MetadataReference> references,
        bool allowUnsafe = false)
    {
        CSharpParseOptions effectiveParseOptions = parseOptions ?? DefaultParseOptions;
        CSharpCompilation compilation = CreateCompilation(
            sources,
            references,
            effectiveParseOptions,
            additionalReferences,
            allowUnsafe: allowUnsafe);

        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            generators: [generator.AsSourceGenerator()],
            parseOptions: effectiveParseOptions);

        driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out Compilation outputCompilation, out _);

        return (outputCompilation, driver.GetRunResult());
    }

    private static ImmutableArray<MetadataReference> CreateReferencesWithoutModuleInitializer()
    {
        string referenceDirectory = GetCoreReferenceDirectory();

        ImmutableArray<MetadataReference>.Builder references = ImmutableArray.CreateBuilder<MetadataReference>();
        foreach (string path in Directory.EnumerateFiles(referenceDirectory, "*.dll").OrderBy(static path => path, StringComparer.OrdinalIgnoreCase))
        {
            // System.Runtime is the only reference assembly that declares
            // System.Runtime.CompilerServices.ModuleInitializerAttribute, so leaving it out models
            // a target framework without module initializer support.
            if (string.Equals(Path.GetFileName(path), "System.Runtime.dll", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            PortableExecutableReference? reference = TryCreateReference(path);
            if (reference is not null)
            {
                references.Add(reference);
            }
        }

        references.Add(MetadataReference.CreateFromFile(
            typeof(global::RA.Utilities.Dispatcher.Abstractions.IDispatcher).Assembly.Location));

        return references.ToImmutable();
    }

    /// <summary>
    /// Locates the reference assemblies of the Microsoft.NETCore.App.Ref pack matching the running
    /// framework version, so that a compilation can be built without <c>System.Runtime.dll</c>.
    /// </summary>
    /// <returns>The reference assembly directory.</returns>
    private static string GetCoreReferenceDirectory()
    {
        // typeof(object).Assembly.Location is
        // <dotnet>/shared/Microsoft.NETCore.App/<version>/System.Private.CoreLib.dll.
        string runtimeDirectory = Path.GetDirectoryName(typeof(object).Assembly.Location)!;
        string dotnetRoot = Path.GetFullPath(Path.Combine(runtimeDirectory, "..", "..", ".."));
        string packRoot = Path.Combine(dotnetRoot, "packs", "Microsoft.NETCore.App.Ref");

        string? directory = Directory.Exists(packRoot)
            ? Directory.EnumerateDirectories(packRoot)
                .Select(static path => new { Path = path, Version = TryParseVersion(Path.GetFileName(path)) })
                .Where(static candidate => candidate.Version is not null
                    && candidate.Version.Major == Environment.Version.Major)
                .OrderByDescending(static candidate => candidate.Version)
                .Select(static candidate => Path.Combine(candidate.Path, "ref", $"net{candidate.Version!.Major}.0"))
                .FirstOrDefault(Directory.Exists)
            : null;

        return directory
            ?? throw new InvalidOperationException(
                "Could not locate the Microsoft.NETCore.App.Ref reference assemblies matching the running test framework.");
    }

    private static Version? TryParseVersion(string version) =>
        Version.TryParse(version, out Version? parsed) ? parsed : null;

    private static ImmutableArray<MetadataReference> CreateReferences(bool includeRuntime)
    {
        var byName = new Dictionary<string, MetadataReference>(StringComparer.OrdinalIgnoreCase);

        string trustedPlatformAssemblies = (string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!;
        foreach (string path in trustedPlatformAssemblies.Split(Path.PathSeparator))
        {
            // Reference packs would conflict with the implementation assemblies (CS1703), and the
            // list can contain non-managed files.
            if (path.Contains("Microsoft.NETCore.App.Ref", StringComparison.Ordinal)
                || path.Contains("Microsoft.AspNetCore.App.Ref", StringComparison.Ordinal))
            {
                continue;
            }

            // Test assemblies carry their own messages and handlers; referencing them would leak
            // their models into the generated dispatch and make the assertions non-deterministic.
            if (Path.GetFileNameWithoutExtension(path).EndsWith(".Tests", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            PortableExecutableReference? reference = TryCreateReference(path);
            if (reference is not null)
            {
                byName[Path.GetFileNameWithoutExtension(path)] = reference;
            }
        }

        foreach (MetadataReference reference in CreateRuntimeReferences())
        {
            byName[Path.GetFileNameWithoutExtension(((PortableExecutableReference)reference).FilePath!)] = reference;
        }

        if (!includeRuntime)
        {
            byName.Remove("RA.Utilities.Dispatcher");
        }

        return [.. byName.Values];
    }

    private static ImmutableArray<MetadataReference> CreateRuntimeReferences()
    {
        Type[] requiredTypes =
        [
            typeof(global::RA.Utilities.Dispatcher.Abstractions.IDispatcher),
            typeof(global::RA.Utilities.Dispatcher.Generated.HandlerRegistrations),
            typeof(global::RA.Utilities.Dispatcher.Generated.DispatcherRegistrations),
            typeof(global::RA.Utilities.Dispatcher.Models.PipelineContext<>),
            typeof(global::RA.Utilities.Dispatcher.Exceptions.HandlerNotFoundException),
            typeof(global::RA.Utilities.Dispatcher.Attributes.PipelineBehaviorOrderAttribute),
            typeof(global::RA.Utilities.Core.Results.Result),
            typeof(Microsoft.Extensions.DependencyInjection.IServiceCollection),
            typeof(Microsoft.Extensions.Logging.ILogger<>),
        ];

        return requiredTypes
            .Select(static type => type.Assembly.Location)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(static location => (MetadataReference)MetadataReference.CreateFromFile(location))
            .ToImmutableArray();
    }

    private static PortableExecutableReference? TryCreateReference(string path)
    {
        try
        {
            return MetadataReference.CreateFromFile(path);
        }
        catch (BadImageFormatException)
        {
            return null;
        }
    }
}
