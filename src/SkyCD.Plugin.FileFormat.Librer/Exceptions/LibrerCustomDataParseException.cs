using System;

namespace SkyCD.Plugin.FileFormat.Librer.Exceptions;

public sealed class LibrerCustomDataParseException(Exception innerException)
    : LibrerCorruptFileException("Failed to parse customdata entry.", innerException);
