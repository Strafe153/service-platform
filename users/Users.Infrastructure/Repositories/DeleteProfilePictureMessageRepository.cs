using Microsoft.EntityFrameworkCore;
using Users.Domain.Aggregates.DeleteProfilePictureMessage;

namespace Users.Infrastructure.Repositories;

public class DeleteProfilePictureMessageRepository(DatabaseContext context)
    : IDeleteProfilePictureMessageRepository
{
    private const int MaxConcurrentDeleteCount = 1000;

    public Task<List<string>> GetKeysAsync(CancellationToken cancellationToken)
    {
        var keys = context.DeleteProfilePictureMessages
            .AsNoTracking()
            .OrderBy(m => m.CreatedAt)
            .Select(m => m.Id)
            .Take(MaxConcurrentDeleteCount)
            .ToListAsync(cancellationToken);

        return keys;
    }
            
    public void Add(DeleteProfilePictureMessage message) =>
        context.DeleteProfilePictureMessages.Add(message);

    public Task RemoveAsync(List<string> erroredKeys) =>
        context.DeleteProfilePictureMessages
            .Where(m => !erroredKeys.Contains(m.Id))
            .ExecuteDeleteAsync();
}
