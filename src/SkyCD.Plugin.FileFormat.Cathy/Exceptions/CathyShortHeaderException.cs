namespace SkyCD.Plugin.FileFormat.Cathy.Exceptions;

public sealed class CathyShortHeaderException()
    : CathyCorruptHeaderException("File is too small to contain a valid Cathy header.");
