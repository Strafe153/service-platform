using MediatR;
using Users.Application.Abstractions;

namespace Users.Application.Commands.CreateUploadPresignedUrl;

public sealed class CreateUploadPresignedUrlCommandHandler(IStorageClient client)
    : IRequestHandler<CreateUploadPresignedUrlCommand, CreateUploadPresignedUrlResponse>
{
    public async Task<CreateUploadPresignedUrlResponse> Handle(
        CreateUploadPresignedUrlCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await client.UploadAsync(command.Type, cancellationToken);
            return new(response.Key, response.Url);
        }
        catch
        {
            throw new InvalidOperationException("Failed to generate an upload presigned URL.");
        }
    }
}