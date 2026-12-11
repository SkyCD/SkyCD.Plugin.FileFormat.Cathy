namespace SkyCD.Plugin.FileFormat.Cathy.Exceptions;

public sealed class CathyTruncatedExtendedVersionException()
    : CathyCorruptHeaderException("Premature EOF while reading Cathy extended version.");
