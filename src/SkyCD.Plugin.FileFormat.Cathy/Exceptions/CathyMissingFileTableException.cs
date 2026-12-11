namespace SkyCD.Plugin.FileFormat.Cathy.Exceptions;

public sealed class CathyMissingFileTableException()
    : CathyInvalidCatalogDataException("Unexpected end of file before files table.");
