namespace Storage.Lambda.Responses;

public sealed record DeleteObjectsResponse(List<string> ErroredKeys);
