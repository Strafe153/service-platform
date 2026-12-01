using MediatR;

namespace Users.Application.Commands.UpdateAddress;

public sealed record UpdateAddressCommand(
    string Country,
    string State,
    string City,
    string ZipCode,
    string? Street) : IRequest<Unit>;