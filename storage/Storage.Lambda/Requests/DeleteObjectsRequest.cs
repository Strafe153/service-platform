namespace Storage.Lambda.Requests;

public sealed record DeleteObjectsRequest(List<string> Keys);
