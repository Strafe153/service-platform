using FluentValidation;
using MediatR;
using Users.Application.Helpers;

namespace Users.Application.Commands.Update.ById;

public class UpdateUserByIdValidator
    : AbstractValidator<IdentifiedCommand<Guid, UpdateUserCommand, Unit>>
{
    public UpdateUserByIdValidator()
    {
        RuleFor(c => c.Command.FirstName)
            .NotEmpty()
            .MaximumLength(25);

        RuleFor(c => c.Command.LastName)
            .NotEmpty()
            .MaximumLength(25);

        RuleFor(c => c.Command.PhoneNumber)
            .NotEmpty()
            .MinimumLength(10)
            .MaximumLength(15)
            .Matches(ValidationHelper.PhoneNumber());

        RuleFor(c => c.Command.BirthDate)
            .NotEmpty()
            .Must(ValidationHelper.BeValidBirthDate);
    }
}