using System;

namespace SkyCD.Plugin.FileFormat.Librer.Exceptions;

/// <summary>
/// Exception thrown when the Librer catalog contains no files or folders.
/// </summary>
public abstract class LibrerEmptyCatalogException : Exception
{
    private const string PredefinedMessage = "The Librer catalog contains no files or folders.";

    protected LibrerEmptyCatalogException()
        : base(PredefinedMessage)
    {
    }

    protected LibrerEmptyCatalogException(string details)
        : base($"{PredefinedMessage} Details: {details}")
    {
    }

    protected LibrerEmptyCatalogException(string details, Exception innerException)
        : base($"{PredefinedMessage} Details: {details}", innerException)
    {
    }
}
