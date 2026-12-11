using System;

namespace SkyCD.Plugin.FileFormat.Librer.Exceptions;

public sealed class LibrerFileStructureParseException(Exception innerException)
    : LibrerCorruptFileException("Failed to parse filestructure entry.", innerException);
