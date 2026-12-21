using System.Threading.Tasks;
using SkyCD.SDK.Localization;
using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.Database.Catalog.Items;

using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System;
using System.IO;
using System.IO.Compression;
using System.Threading;
using SkyCD.SDK.FileFormats;
using SkyCD.SDK.FileFormats.Detection;
using SkyCD.SDK.FileFormats.Reading;
using SkyCD.Plugin.FileFormat.Librer.Parsing;

namespace SkyCD.Plugin.FileFormat.Librer;

/// <summary>
/// File format capability plugin for importing Librer disk database files (*.librer_data, *.librer_data_compr, *.dat).
/// </summary>
public sealed class LibrerPlugin : IFileReaderCapability, IContentAwareFileFormatCapability
{
    public LibrerPlugin(ITranslationService registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.RegisterCatalog(new EmbeddedTranslationCatalog(typeof(LibrerPlugin).Assembly,
            "SkyCD.Plugin.FileFormat.Librer.Translations."));
    }

    private static readonly byte[] ZipLocalHeader = [0x50, 0x4B, 0x03, 0x04];
    private static readonly byte[] ZipEmptyHeader = [0x50, 0x4B, 0x05, 0x06];
    private static readonly byte[] ZipSpannedHeader = [0x50, 0x4B, 0x07, 0x08];

    private readonly LibrerParser _parser = new();

    public FileFormatDescriptor SupportedFormat =>
        new(
            FormatId: "librer",
            DisplayName: "Librer Catalog (*.librer_data, *.librer_data_compr, *.dat)",
            Extensions: [".librer_data", ".librer_data_compr", ".dat"],
            MimeTypes: ["application/x-librer", "application/zip", "application/octet-stream"],
            CanRead: true,
            CanWrite: false);

    /// <summary>
    /// Inspects the stream content to verify if it represents a Librer catalog archive.
    /// Preserves the stream position.
    /// </summary>
    public bool CanHandleContent(Stream stream, string? fileName = null)
    {
        if (!stream.CanRead)
        {
            return false;
        }

        var initialPosition = stream.CanSeek ? stream.Position : -1;
        try
        {
            var header = new byte[4];
            var bytesRead = stream.Read(header, 0, header.Length);
            if (bytesRead < 4)
            {
                return false;
            }

            var isZip = IsZipHeader(header);
            if (!isZip)
            {
                return false;
            }

            if (stream.CanSeek)
            {
                stream.Position = 0;
                try
                {
                    using var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);
                    var hasHeader = archive.GetEntry("HEADER") is not null || archive.GetEntry("header") is not null;
                    var hasFilestructure = archive.GetEntry("filestructure") is not null;
                    var hasFilenames = archive.GetEntry("filenames") is not null;

                    return hasHeader && hasFilestructure && hasFilenames;
                }
                catch
                {
                    return false;
                }
            }

            return false;
        }
        catch
        {
            return false;
        }
        finally
        {
            if (initialPosition >= 0 && stream.CanSeek)
            {
                stream.Position = initialPosition;
            }
        }
    }

    private static bool IsZipHeader(byte[] header)
    {
        return Matches(header, ZipLocalHeader) || Matches(header, ZipEmptyHeader) || Matches(header, ZipSpannedHeader);
    }

    private static bool Matches(byte[] buffer, byte[] pattern)
    {
        if (buffer.Length < pattern.Length) return false;
        for (var i = 0; i < pattern.Length; i++)
        {
            if (buffer[i] != pattern[i]) return false;
        }
        return true;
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

    private async IAsyncEnumerable<CatalogItem> ReadRecordsAsync(
        string sourcePath, Dictionary<string, object?> metadata, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await using var stream = File.OpenRead(sourcePath);

        var document = _parser.Parse(stream, cancellationToken: cancellationToken);
        metadata["importSummary"] = document.Summary;
        foreach (var row in document.Rows)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return new CatalogItem((string)row["Id"]!, (string)row["Name"]!,
                Enum.Parse<CatalogItemKind>((string)row["Type"]!))
            {
                ParentId = (string?)row["ParentId"],
                Size = Convert.ToInt64(row["Size"], System.Globalization.CultureInfo.InvariantCulture),
                Properties = new SkyCD.SDK.Database.Catalog.Properties.PropertiesCollection((IReadOnlyDictionary<string, object?>)row["Properties"]!)
            };
        }
    }
}
