namespace SkyCD.Plugin.FileFormat.Cathy.Exceptions;

public sealed class CathyTruncatedWideFileSizeException(int index)
    : CathyInvalidCatalogDataException($"Premature EOF reading file entry {index} size (8 bytes).");
