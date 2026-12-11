using System;

namespace SkyCD.Plugin.FileFormat.Librer.Exceptions;

/// <summary>
/// Exception thrown when a Librer catalog file is corrupt or cannot be read.
/// </summary>
public abstract class LibrerCorruptFileException : Exception
{
    private const string PredefinedMessage = "The Librer catalog file is corrupt or incomplete.";

    protected LibrerCorruptFileException()
        : base(PredefinedMessage)
    {
    }

    protected LibrerCorruptFileException(string details)
        : base($"{PredefinedMessage} Details: {details}")
    {
    }

    protected LibrerCorruptFileException(string details, Exception innerException)
        : base($"{PredefinedMessage} Details: {details}", innerException)
    {
    }
}
