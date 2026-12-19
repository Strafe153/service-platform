using Users.Application.Abstractions;
using Users.Domain.Aggregates.DeleteProfilePictureMessage;

namespace Users.Application.Services;

public class DeleteProfilePictureMessageService(IDeleteProfilePictureMessageRepository repository)
    : IDeleteProfilePictureMessageService
{
    public void Add(string? key)
    {
        if (!string.IsNullOrEmpty(key))
        {
            DeleteProfilePictureMessage message = new(key);
            repository.Add(message);
        }
    }
}
