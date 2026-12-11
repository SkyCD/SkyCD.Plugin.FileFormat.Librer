namespace SkyCD.Plugin.FileFormat.Librer.Exceptions;

public sealed class LibrerMissingFileStructureException()
    : LibrerEmptyCatalogException("Archive is missing filestructure entry.");
