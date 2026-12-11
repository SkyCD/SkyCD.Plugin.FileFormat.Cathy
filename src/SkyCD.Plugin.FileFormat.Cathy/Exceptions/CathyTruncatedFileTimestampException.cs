namespace SkyCD.Plugin.FileFormat.Cathy.Exceptions;

public sealed class CathyTruncatedFileTimestampException(int index)
    : CathyInvalidCatalogDataException($"Premature EOF reading file entry {index} timestamp.");
