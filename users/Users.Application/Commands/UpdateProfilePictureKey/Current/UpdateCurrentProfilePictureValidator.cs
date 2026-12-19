using FluentValidation;
using Users.Domain.Aggregates.User;

namespace Users.Application.Commands.UpdateProfilePictureKey.Current;

public sealed class UpdateCurrentProfilePictureKeyValidator
    : AbstractValidator<UpdateCurrentProfilePictureKeyCommand>
{
    public UpdateCurrentProfilePictureKeyValidator()
    {
        RuleFor(c => c.Key)
            .NotEmpty()
            .Length(User.ProfilePictureKeyLength);
    }
}
