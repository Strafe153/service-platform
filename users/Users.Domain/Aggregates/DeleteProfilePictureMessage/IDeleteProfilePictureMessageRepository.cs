namespace Users.Domain.Aggregates.DeleteProfilePictureMessage;

public interface IDeleteProfilePictureMessageRepository
{
    Task<List<string>> GetKeysAsync(CancellationToken cancellationToken);
    void Add(DeleteProfilePictureMessage message);
    Task RemoveAsync(List<string> erroredKeys);
}
