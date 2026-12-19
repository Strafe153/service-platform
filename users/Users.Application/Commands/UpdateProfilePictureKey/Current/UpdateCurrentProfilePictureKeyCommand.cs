using MediatR;

namespace Users.Application.Commands.UpdateProfilePictureKey.Current;

public sealed record UpdateCurrentProfilePictureKeyCommand(string Key) : IRequest<Unit>;
