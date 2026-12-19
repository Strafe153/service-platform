using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;
using Users.Application.Abstractions;
using Users.Application.Exceptions;
using Users.Application.Telemetry;
using Users.Domain.Aggregates.User;

namespace Users.Application.Commands.UpdateProfilePictureKey.Current;

public sealed class UpdateCurrentProfilePictureKeyHandler(
    ICurrentUserService currentUserService,
    IUsersRepository usersRepository,
    IDeleteProfilePictureMessageService deleteProfilePictureMessageService,
    ILogger<UpdateCurrentProfilePictureKeyHandler> logger)
        : IRequestHandler<UpdateCurrentProfilePictureKeyCommand, Unit>
{
    public async Task<Unit> Handle(UpdateCurrentProfilePictureKeyCommand command, CancellationToken cancellationToken)
    {
        using var activity = UsersTelemetry.ActivitySource.StartActivity("users.update-picture-key");

        var authProviderId = currentUserService.GetId();

        try
        {
            var user = await usersRepository.GetByAuthProviderIdAsync(authProviderId, cancellationToken)
                ?? throw new NullReferenceException($"User with auth provider id {authProviderId} not found.");

            deleteProfilePictureMessageService.Add(user.ProfilePictureKey);
            user.UpdateProfilePictureKey(command.Key);

            await usersRepository.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Successfully updated the profile picture key of the user with Id={Id}", user.Id);
            UsersTelemetry.UserProfilePictureKeyUpdated.Add(1);

            activity?
                .SetTag("user.id", user.Id)
                .SetTag("user.keycloak_id", user.AuthProviderId)
                .SetStatus(ActivityStatusCode.Ok);

            return Unit.Value;
        }
        catch (DatabaseException)
        {
            logger.LogError(
                "Failed to update the profile picture key of the user with Id={Id} due to a database failure",
                authProviderId);

            UsersTelemetry.UserProfilePictureKeyUpdateFailures.IncrementError();
            activity?.SetStatus(ActivityStatusCode.Error, "Database update failed");

            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(
                "Failed to update the profile picture key of user with Id={Id} due to the exception: {Exception}",
                authProviderId,
                ex.Message);

            UsersTelemetry.UserProfilePictureKeyUpdateFailures.IncrementError();
            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);

            throw;
        }
    }
}
