namespace Users.Infrastructure.Storage;

public sealed class StorageOptions
{
    public required string Url { get; set; }
    public required string Bucket { get; set; }
}
