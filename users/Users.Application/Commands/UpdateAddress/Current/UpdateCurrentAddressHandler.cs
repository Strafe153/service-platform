using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;
using Users.Application.Abstractions;
using Users.Application.Exceptions;
using Users.Application.Telemetry;
using Users.Domain.Aggregates.User;

namespace Users.Application.Commands.UpdateAddress.Current;

public sealed class UpdateCurrentAddressHandler(
    ICurrentUserService currentuserService,
    IUsersRepository usersRepository,
    ILogger<UpdateCurrentAddressHandler> logger) : IRequestHandler<UpdateAddressCommand, Unit>
{
    public async Task<Unit> Handle(
        UpdateAddressCommand command,
        CancellationToken cancellationToken)
    {
        using var activity = UsersTelemetry.ActivitySource.StartActivity("users.address.update");

        var authProviderId = currentuserService.GetId();

        try
        {
            var user = await usersRepository.GetByAuthProviderIdAsync(authProviderId, cancellationToken)
                ?? throw new NullReferenceException($"User with auth provider id {authProviderId} not found.");

            user.UpdateAddress(
                command.Country,
                command.State,
                command.City,
                command.ZipCode,
                command.Street);

            usersRepository.Update(user);
            await usersRepository.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Successfully updated the address of the user with Id={Id}", user.Id);
            UsersTelemetry.UserAddressUpdated.Add(1);

            activity?
                .SetTag("user.id", user.Id)
                .SetTag("user.keycloak_id", user.AuthProviderId)
                .SetStatus(ActivityStatusCode.Ok);

            return Unit.Value;
        }
        catch (DatabaseException)
        {
            logger.LogError(
                "Failed to update the address of the user with Id={Id} due to a database failure",
                authProviderId);

            UsersTelemetry.UserAddressUpdateFailures.IncrementError();
            activity?.SetStatus(ActivityStatusCode.Error, "Database update failed");

            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(
                "Failed to update the address of user with Id={Id} due to the exception: {Exception}",
                authProviderId,
                ex.Message);

            UsersTelemetry.UserAddressUpdateFailures.IncrementError();
            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);

            throw;
        }
    }
}
