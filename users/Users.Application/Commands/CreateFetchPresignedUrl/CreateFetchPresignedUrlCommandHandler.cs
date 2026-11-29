using MediatR;
using Users.Application.Abstractions;

namespace Users.Application.Commands.CreateFetchPresignedUrl;

public sealed class CreateFetchPresignedUrlCommandHandler(IStorageClient client)
    : IRequestHandler<CreateFetchPresignedUrlCommand, CreateFetchPresignedUrlResponse>
{
    public async Task<CreateFetchPresignedUrlResponse> Handle(
        CreateFetchPresignedUrlCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await client.GetPresignedUrl(request.Key, cancellationToken);
            return new(response.Url);
        }
        catch
        {
            throw new InvalidOperationException("Failed to generate a fetch presigned URL.");
        }
    }
}