namespace Users.Application.Models;

public sealed record UserRequest(
    string Email,
    string FirstName,
    string LastName);
