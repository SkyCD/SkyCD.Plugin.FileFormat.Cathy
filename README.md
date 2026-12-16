[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.FileFormat.Cathy?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.FileFormat.Cathy?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.Cathy/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.FileFormat.Cathy/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.Cathy/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.FileFormat.Cathy/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.Cathy/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# Cathy

This plugin lets SkyCD open catalogs made by [Cathy](https://mtg.sk/rva/), a free
[Windows](https://www.microsoft.com/en-us/windows) program that lists the files on your discs and
drives inside one `.caf` file. With it installed, those catalogs open in SkyCD as an ordinary
catalog: you can browse the disc and its folders, search for entries, and see the names, sizes and
dates Cathy recorded. Importing is read-only: SkyCD never changes the original file and cannot write
this format back.

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "Cathy" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.FileFormat.Cathy.<version>.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.Cathy/releases).
2. A `.nupkg` file is a ZIP archive: extract it and copy the two files in `lib/net10.0/`, the plugin
   assembly `SkyCD.Plugin.FileFormat.Cathy.dll` and its `SkyCD.Plugin.FileFormat.Cathy.deps.json`,
   into a new folder under your SkyCD plugin folder (set under **Options → Plugins → Plugin folder**).
   The package carries no copy of the SkyCD SDK assembly, because SkyCD provides that one itself.
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

The same package is published to the SkyCD GitHub Packages feed, and the marketplace feed lists
every released version, so the marketplace route is the simplest one.

## Opening a catalog

Choose **File → Open…** (`Ctrl+O`), set the file type list to **Cathy Catalog (\*.caf)** or
**All supported files**, and pick a catalog file, for example `Backup.caf`. SkyCD loads it as a
catalog. The plugin adds no settings page and no window of its own.

## What this plugin supports

Imported from each Cathy catalog:

- **The disc**: one top level entry named after the disc, for example `Backup (DATA_CD)` when Cathy
  stored both an alias and a volume label, or `DATA_CD` when only the label is there.
- **Folders**: the folders Cathy recorded, with their names and nesting.
- **Files**: each file with the name Cathy recorded, the folder it sat in, and its size in bytes. A
  file whose folder is missing lands at the top level of the disc instead of failing the import.
- **Stored details** on Properties (`Alt+Enter`). A file entry carries `LastWriteTime` when Cathy
  recorded a date for it. The disc entry carries `LastWriteTime` set to the date the catalog was
  written, when the catalog stored one. Folders carry no date.

Not supported:

- **Saving back**: SkyCD cannot write or export this format; the original file is never changed.
- **Newer catalog versions**: only format versions up to 9 import; anything newer stops with an error
  message.
- **Files larger than 2 GiB**: an older catalog cannot store a size that large, so such an entry does
  not import as a file.
- **Very large catalogs**: a catalog that claims more than 10 million folders or 50 million files is
  rejected as invalid.
- **Header details**: the disc serial number, the free space and the comment Cathy stored in the
  catalog header are not shown anywhere in SkyCD.
- **Damaged files**: a catalog with an unknown signature, a missing folder or file table, an entry
  that ends early, or no usable entries produces an error message instead of a half imported catalog.

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.Cathy/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK, at the version pinned in `global.json`. The plugin and its
  tests build from the published `SkyCD.SDK` and `SkyCD.Testing` packages, so no SkyCD checkout is
  needed. Restore needs access to the SkyCD GitHub Packages feed configured in `NuGet.Config`.
- Build and test. The repository has no solution file, so build the projects directly:

      dotnet build src/SkyCD.Plugin.FileFormat.Cathy/SkyCD.Plugin.FileFormat.Cathy.csproj -c Release
      dotnet test tests/SkyCD.Plugin.FileFormat.Cathy.Tests/SkyCD.Plugin.FileFormat.Cathy.Tests.csproj -c Release

  The tests write their own synthetic `.caf` files, so running them needs no Cathy installation.

Licensed under [MIT](LICENSE). Bundled dependencies retain their own licenses.