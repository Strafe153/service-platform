namespace Storage.Lambda.Configurations;

public sealed record StorageConfiguration
{
    public const string Public = "public";
    public const string Internal = "internal";

    public required string PublicUrl { get; init; }
    public required string InternalUrl { get; init; }
    public required string Region { get; init; }
}
