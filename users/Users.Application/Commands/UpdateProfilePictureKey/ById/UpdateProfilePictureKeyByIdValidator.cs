using FluentValidation;
using Users.Domain.Aggregates.User;

namespace Users.Application.Commands.UpdateProfilePictureKey.ById;

public sealed class UpdateProfilePictureKeyByIdValidator
    : AbstractValidator<UpdateProfilePictureKeyByIdCommand>
{
    public UpdateProfilePictureKeyByIdValidator()
    {
        RuleFor(c => c.Key)
            .NotEmpty()
            .Length(User.ProfilePictureKeyLength);
    }
}
