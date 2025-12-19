namespace BuildingBlocks.Exceptions;

public class NotFoundException : Exception
{
    public string? ResourceName { get; }
    public object? Key { get; }

    public NotFoundException() : base("Resource was not found.") { }
    public NotFoundException(string message) : base(message) { }
    public NotFoundException(string resourceName, object key)
        : base($"{resourceName} with key '{key}' was not found.")
    {
        ResourceName = resourceName;
        Key = key;
    }
}
