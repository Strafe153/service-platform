using MediatR;

namespace Users.Application.Commands.CreateFetchPresignedUrl;

public sealed record CreateFetchPresignedUrlCommand(string Key)
    : IRequest<CreateFetchPresignedUrlResponse>;