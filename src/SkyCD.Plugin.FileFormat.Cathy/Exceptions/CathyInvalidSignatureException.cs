namespace SkyCD.Plugin.FileFormat.Cathy.Exceptions;

public sealed class CathyInvalidSignatureException(uint magic)
    : CathyCorruptHeaderException($"Invalid magic number: {magic}. Expected Cathy catalog signature.");
