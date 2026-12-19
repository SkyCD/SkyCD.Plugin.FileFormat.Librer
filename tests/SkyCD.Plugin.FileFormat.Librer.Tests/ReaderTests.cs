using SkyCD.Testing;
using System.IO;
using SkyCD.SDK.Models;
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
    private readonly LibrerPlugin reader = new(new RecordingTranslationService());

    [Fact]
    public async Task ImportsRecordsWithKnownParentsAndSummary()
    {
        using var workspace = new TestWorkspace();
        var path = workspace.GetPath("sample.librer_data");
        path = LibrerTestHelper.CreateSampleLibrerCatalog(workspace, "sample.librer_data");

        using var result = new InMemoryCatalogRepository();
        await reader.ReadAsync(path, result);
        var rows = await result.Items.GetAll().ToListAsync();
        var media = Assert.Single(rows, row => row.Kind == CatalogItemKind.Media);
        Assert.Equal(6, rows.Count);
        Assert.Contains(rows, row => row.Kind == CatalogItemKind.Folder && row.ParentId == media.Id);
        Assert.Contains(rows, row => row.Kind == CatalogItemKind.File && row.Size > 0);
        Assert.All(rows.Where(row => row != media),
            row => Assert.Contains(rows, parent => parent.Id == row.ParentId));
        Assert.IsType<LibrerImportSummary>(result.Properties["importSummary"]);
    }

    [Fact]
    public async Task PreservesTheParserExceptionDuringEnumeration()
    {
        using var workspace = new TestWorkspace();
        var path = workspace.GetPath("sample.librer_data");
        await File.WriteAllBytesAsync(path, [0]);

        using var result = new InMemoryCatalogRepository();
        await Assert.ThrowsAsync<LibrerInvalidArchiveException>(() => reader.ReadAsync(path, result));
    }
}
