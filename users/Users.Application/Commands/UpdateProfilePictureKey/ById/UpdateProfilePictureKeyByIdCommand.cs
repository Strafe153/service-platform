using MediatR;

namespace Users.Application.Commands.UpdateProfilePictureKey.ById;

public sealed record UpdateProfilePictureKeyByIdCommand(Guid Id, string Key) : IRequest<Unit>;
