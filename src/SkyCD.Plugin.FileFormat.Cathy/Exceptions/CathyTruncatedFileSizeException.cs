namespace SkyCD.Plugin.FileFormat.Cathy.Exceptions;

public sealed class CathyTruncatedFileSizeException(int index)
    : CathyInvalidCatalogDataException($"Premature EOF reading file entry {index} size (4 bytes).");
