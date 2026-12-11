namespace SkyCD.Plugin.FileFormat.Cathy.Exceptions;

public sealed class CathyTruncatedFolderRecordException(int index)
    : CathyInvalidCatalogDataException($"Premature EOF reading folder record {index}.");
