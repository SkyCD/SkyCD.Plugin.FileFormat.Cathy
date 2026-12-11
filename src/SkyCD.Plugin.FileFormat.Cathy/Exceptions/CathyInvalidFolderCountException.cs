namespace SkyCD.Plugin.FileFormat.Cathy.Exceptions;

public sealed class CathyInvalidFolderCountException(int folderCount)
    : CathyInvalidCatalogDataException($"Invalid folder count: {folderCount}.");
