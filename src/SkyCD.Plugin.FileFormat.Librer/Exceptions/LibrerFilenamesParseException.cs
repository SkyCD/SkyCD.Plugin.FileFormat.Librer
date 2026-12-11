using System;

namespace SkyCD.Plugin.FileFormat.Librer.Exceptions;

public sealed class LibrerFilenamesParseException(Exception innerException)
    : LibrerCorruptFileException("Failed to parse filenames entry.", innerException);
