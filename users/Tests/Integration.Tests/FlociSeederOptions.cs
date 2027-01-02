namespace Integration.Tests;

public class FlociSeederOptions
{
    public required string DbConnectionString { get; set; }
    public required ushort FlociPort { get; set; }
    public required ushort RabbitMqPort { get; set; }
    public required ushort StoragePort { get; set; }
    public required ushort KeycloakPort { get; set; }
}
