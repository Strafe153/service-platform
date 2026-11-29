using MediatR;

namespace Users.Application.Commands.CreateUploadPresignedUrl;

public sealed record CreateUploadPresignedUrlCommand(string Type)
    : IRequest<CreateUploadPresignedUrlResponse>;