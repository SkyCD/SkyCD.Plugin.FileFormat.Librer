using System;

namespace SkyCD.Plugin.FileFormat.Librer.Exceptions;

public sealed class LibrerHeaderParseException(Exception innerException)
    : LibrerCorruptFileException("Failed to parse HEADER MessagePack dictionary.", innerException);
