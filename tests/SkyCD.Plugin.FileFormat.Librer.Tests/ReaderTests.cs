using System.IO;
using System.Linq;
using System.Threading.Tasks;
using SkyCD.Plugin.FileFormat.Librer.Exceptions;
using SkyCD.Plugin.FileFormat.Librer.Models;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.TestSupport;
using Xunit;

namespace SkyCD.Plugin.FileFormat.Librer.Tests;

public sealed class ReaderTests
{
    private readonly LibrerPlugin reader = new(new RecordingTranslationRegistry());

    [Fact]
    public async Task ImportsRecordsWithKnownParentsAndSummary()
    {
        using var workspace = new TestWorkspace();
        var path = workspace.GetPath("sample.librer_data");
        path = LibrerTestHelper.CreateSampleLibrerCatalog(workspace, "sample.librer_data");

        var result = reader.ReadAsync(path);
        var rows = await result.Records.ToListAsync();
        var media = Assert.Single(rows, row => row.Kind == CatalogRecordKind.Media);
        Assert.Equal(6, rows.Count);
        Assert.Contains(rows, row => row.Kind == CatalogRecordKind.Folder && row.ParentId == media.Id);
        Assert.Contains(rows, row => row.Kind == CatalogRecordKind.File && row.Size > 0);
        Assert.All(rows.Where(row => row != media),
            row => Assert.Contains(rows, parent => parent.Id == row.ParentId));
        Assert.IsType<LibrerImportSummary>(result.Metadata["importSummary"]);
    }

    [Fact]
    public async Task PreservesTheParserExceptionDuringEnumeration()
    {
        using var workspace = new TestWorkspace();
        var path = workspace.GetPath("sample.librer_data");
        await File.WriteAllBytesAsync(path, [0]);

        var result = reader.ReadAsync(path);
        await Assert.ThrowsAsync<LibrerInvalidArchiveException>(async () => await result.Records.ToListAsync());
    }
}
