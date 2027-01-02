namespace Users.Api.Configurations.Messaging;

public sealed class RabbitMqOptions
{
    public required string Host { get; set; }

    public ushort Port { get; set; }

    public required string Username { get; set; }

    public required string Password { get; set; }
}
