namespace SkyCD.Plugin.FileFormat.Cathy.Exceptions;

public sealed class CathyTruncatedWideParentIdException(int index)
    : CathyInvalidCatalogDataException($"Premature EOF reading file entry {index} parent folder ID (4 bytes).");
