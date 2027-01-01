namespace Mosaic.Core;

/// <summary>The phone could not read or save the logs.</summary>
public sealed class LogStoreException(string message, Exception cause) : Exception(message, cause);
