namespace SkyCD.Plugin.FileFormat.Cathy.Exceptions;

public sealed class CathyTruncatedParentIdException(int index)
    : CathyInvalidCatalogDataException($"Premature EOF reading file entry {index} parent folder ID (2 bytes).");
