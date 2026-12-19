namespace Users.Domain.Aggregates.DeleteProfilePictureMessage;

public class DeleteProfilePictureMessage : Entity<string>, IAggregateRoot
{
    public const byte IdLength = 32;

    public DateTime CreatedAt { get; set; }

    // This constructor is needed for EF to run migrations,
    // however the warnings appear due to properties not being set in here
#pragma warning disable CS8618
    private DeleteProfilePictureMessage() : base(string.Empty)
    {
    }
#pragma warning restore CS8618 

    public DeleteProfilePictureMessage(string key) : base(key)
    {
        CreatedAt = DateTime.UtcNow;
    }
}
