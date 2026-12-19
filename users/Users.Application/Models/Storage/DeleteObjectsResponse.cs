namespace Users.Application.Models.Storage;

public sealed record DeleteObjectsResponse(List<string> ErroredKeys);
