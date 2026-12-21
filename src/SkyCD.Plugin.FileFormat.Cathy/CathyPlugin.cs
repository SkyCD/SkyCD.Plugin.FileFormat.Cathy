using System.Threading.Tasks;
using SkyCD.SDK.Localization;
using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.Database.Catalog.Items;
using SkyCD.SDK.Database.Catalog.Properties;

using System.Runtime.CompilerServices;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using SkyCD.SDK.FileFormats;
using SkyCD.SDK.FileFormats.Detection;
using SkyCD.SDK.FileFormats.Reading;
using SkyCD.Plugin.FileFormat.Cathy.Exceptions;
using SkyCD.Plugin.FileFormat.Cathy.Import;
using SkyCD.Plugin.FileFormat.Cathy.Parsing;

namespace SkyCD.Plugin.FileFormat.Cathy;

/// <summary>
/// File format capability plugin for importing Cathy disk catalog (.caf) files.
/// </summary>
public sealed class CathyPlugin : IFileReaderCapability, IContentAwareFileFormatCapability
{
    public CathyPlugin(ITranslationService registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.RegisterCatalog(new EmbeddedTranslationCatalog(typeof(CathyPlugin).Assembly,
            "SkyCD.Plugin.FileFormat.Cathy.Translations."));
    }

    public FileFormatDescriptor SupportedFormat =>
        new(
            FormatId: "cathy-caf",
            DisplayName: "Cathy Catalog (.caf)",
            Extensions: [".caf"],
            MimeTypes: ["application/x-cathy-catalog"],
            CanRead: true,
            CanWrite: false);

    /// <summary>
    /// Inspects the stream content to verify if it represents a Cathy (.caf) catalog file.
    /// Preserves stream position.
    /// </summary>
    public bool CanHandleContent(Stream stream, string? fileName = null)
    {
        return CathyParser.IsCathyStream(stream);
    }

    public async Task ReadAsync(string sourcePath, ICatalog catalog, CancellationToken cancellationToken = default)
    {
        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal);
        await catalog.Items.ReplaceAsync(ReadRecordsAsync(sourcePath, metadata, cancellationToken), cancellationToken);
        foreach (var (name, value) in metadata)
        {
            catalog.Properties[name] = value;
        }
    }

    private static async IAsyncEnumerable<CatalogItem> ReadRecordsAsync(
        string sourcePath, Dictionary<string, object?> metadata, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await using var stream = File.OpenRead(sourcePath);

        var catalog = CathyParser.Parse(stream);
        var (nodes, summary) = CathyHierarchyBuilder.BuildHierarchy(catalog);
        if (nodes.Count == 0 || (nodes.Count == 1 && catalog.Entries.Count == 0))
            throw new CathyEmptyCatalogException();

        metadata["importSummary"] = summary;
        foreach (var node in nodes)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var properties = new Dictionary<string, object?>();
            if (node.ModifiedDate is { } modifiedDate)
                properties[KnownPropertyKeys.LastWriteTime] = modifiedDate;

            yield return new CatalogItem(node.Id, node.Name,
                node.ParentId is null ? CatalogItemKind.Media
                    : node.IsDirectory ? CatalogItemKind.Folder : CatalogItemKind.File)
            {
                ParentId = node.ParentId,
                Path = node.FullPath,
                Size = node.Size,
                Properties = new SkyCD.SDK.Database.Catalog.Properties.PropertiesCollection(properties)
            };
        }
    }
}
