namespace SkyCD.Plugin.FileFormat.Cathy.Exceptions;

public sealed class CathyInvalidFileCountException(int fileCount)
    : CathyInvalidCatalogDataException($"Invalid file count: {fileCount}.");
