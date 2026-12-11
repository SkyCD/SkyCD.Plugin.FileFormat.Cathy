namespace SkyCD.Plugin.FileFormat.Cathy.Exceptions;

public sealed class CathyMissingFolderTableException()
    : CathyInvalidCatalogDataException("Unexpected end of file before folders table.");
