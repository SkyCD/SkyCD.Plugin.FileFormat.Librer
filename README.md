[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.FileFormat.Librer?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.FileFormat.Librer?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.Librer/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.FileFormat.Librer/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.Librer/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.FileFormat.Librer/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.Librer/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# Librer

This plugin lets SkyCD open the record files saved by [Librer](https://github.com/PJDude/librer),
a free program that lists the files on your drives and discs and keeps that list so you can search
it later. With the plugin installed, such a record opens as an ordinary SkyCD catalog: browse the
folders and files Librer found, search for entries, and see the sizes, dates and notes it stored.
Importing is read-only: SkyCD never changes the record file and cannot save this format back.

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "Librer" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.FileFormat.Librer.<version>.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.Librer/releases).
2. A `.nupkg` file is a ZIP archive: extract it and copy the files from `lib/net10.0/` (the plugin
   assembly, its `.deps.json`, and the record reading libraries it needs) into a new folder under
   your SkyCD plugin folder (set under **Options → Plugins → Plugin folder**). The package carries
   no copy of the SkyCD SDK assembly, because SkyCD provides that one itself.
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

The same package is published to the SkyCD GitHub Packages feed, and the marketplace feed lists
every released version, so the marketplace route is the simplest one.

## Opening a catalog

Choose **File → Open…** (`Ctrl+O`), set the file type list to **Librer Catalog
(\*.librer_data, \*.librer_data_compr, \*.dat)** or **All supported files**, and pick a record, for
example `Backup.dat`. SkyCD loads it as a catalog, and the stored details show on Properties
(`Alt+Enter`). The plugin adds no settings page and no window of its own.

## What this plugin supports

Imported from each Librer record:

- **The record itself**: one top level entry named after the label Librer stored in it, for example
  `ArchiveDisk2024`, or after the scanned folder when the record has no label. On Properties it
  carries `ScanPath`, the folder Librer scanned, `CreationHost` and `CreationOS` naming the machine
  and the system that made the record, `FilesCount`, `FoldersCount` and `SumSize` with the recorded
  counts and total size, and `Comment` with the note stored for the record. It also carries
  `CreationTime`, `FreeSpace` and `DataFormatVersion` when the record has them.
- **Folders and files**: the tree Librer scanned, at any depth, with the names and sizes it
  recorded. Every one of them carries `MTime`, the date and time Librer stored, plus `IsSymlink` or
  `IsBind` when Librer recorded the entry as a link rather than a normal file.
- **Collected notes**: extra text Librer stored about a file, such as camera details or the
  contents of an archive, arrives as a `CustomData` property on that entry.

Not supported:

- **Saving back**: SkyCD cannot write or export this format; the original record file is never
  changed.
- **How the notes were collected**: only the collected text imports, not the commands or rules
  Librer used to collect it.
- **Files that hold no Librer record**: SkyCD offers this format only for a file that holds one, so
  a `.dat` file saved by another program is not imported as a catalog.
- **Damaged records**: a record with a missing or empty part, or one whose contents cannot be read,
  produces an error message instead of a half imported catalog.

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.Librer/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK, at the version pinned in `global.json`. The plugin and
  its tests build from the published `SkyCD.SDK` and `SkyCD.Testing` packages, so no SkyCD checkout
  is needed. Restore needs access to the SkyCD GitHub Packages feed configured in `NuGet.Config`.
- Build and test. The repository has no solution file, so build the projects directly:

      dotnet build src/SkyCD.Plugin.FileFormat.Librer/SkyCD.Plugin.FileFormat.Librer.csproj -c Release
      dotnet test tests/SkyCD.Plugin.FileFormat.Librer.Tests/SkyCD.Plugin.FileFormat.Librer.Tests.csproj -c Release

  The tests build their own synthetic record files, so running them needs no Librer installation.

Licensed under [MIT](LICENSE). Bundled dependencies keep their own licenses.