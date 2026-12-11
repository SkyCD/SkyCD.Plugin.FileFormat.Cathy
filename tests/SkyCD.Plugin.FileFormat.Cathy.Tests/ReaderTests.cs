using System.IO;
using System.Linq;
using System.Threading.Tasks;
using SkyCD.Plugin.FileFormat.Cathy.Exceptions;
using SkyCD.Plugin.FileFormat.Cathy.Models;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.TestSupport;
using Xunit;

namespace SkyCD.Plugin.FileFormat.Cathy.Tests;

public sealed class ReaderTests
{
    private readonly CathyPlugin reader = new(new RecordingTranslationRegistry());

    [Fact]
    public async Task ImportsRecordsWithKnownParentsAndSummary()
    {
        using var workspace = new TestWorkspace();
        var path = workspace.GetPath("sample.caf");
        await File.WriteAllBytesAsync(path, CathyTestHelper.CreateSampleCaf());

        var result = reader.ReadAsync(path);
        var rows = await result.Records.ToListAsync();
        var media = Assert.Single(rows, row => row.Kind == CatalogRecordKind.Media);
        Assert.Equal(4, rows.Count);
        Assert.Contains(rows, row => row.Kind == CatalogRecordKind.Folder && row.ParentId == media.Id);
        Assert.Contains(rows, row => row.Kind == CatalogRecordKind.File && row.Size > 0);
        Assert.All(rows.Where(row => row != media),
            row => Assert.Contains(rows, parent => parent.Id == row.ParentId));
        Assert.IsType<CathyImportSummary>(result.Metadata["importSummary"]);
    }

    [Fact]
    public async Task PreservesTheParserExceptionDuringEnumeration()
    {
        using var workspace = new TestWorkspace();
        var path = workspace.GetPath("sample.caf");
        await File.WriteAllBytesAsync(path, [0]);

        var result = reader.ReadAsync(path);
        await Assert.ThrowsAsync<CathyShortHeaderException>(async () => await result.Records.ToListAsync());
    }
}
