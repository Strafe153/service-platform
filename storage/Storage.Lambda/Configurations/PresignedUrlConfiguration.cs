namespace Storage.Lambda.Configurations;

public sealed record PresignedUrlConfiguration
{
    public required int Duration { get; set; }
    public required bool UseHttps { get; set; }
}
