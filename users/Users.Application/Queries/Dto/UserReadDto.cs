namespace Users.Application.Queries.Dto;

public sealed record UserReadDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string PhoneNumber,
    DateOnly BirthDate,
    AddressReadDto Address,
    string? ProfilePictureKey);
