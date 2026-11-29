namespace Users.Infrastructure.Storage;

public sealed class StorageConfiguration
{
    public required string Url { get; set; }
    public required string Bucket { get; set; }
}