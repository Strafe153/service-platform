using FluentValidation;

namespace Users.Application.Commands.UpdateAddress.Current;

public class UpdateAddressByIdValidator : AbstractValidator<UpdateAddressCommand>
{
    public UpdateAddressByIdValidator()
    {
        RuleFor(c => c.Country)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(60);

        RuleFor(c => c.State)
            .NotEmpty()
            .MinimumLength(1)
            .MaximumLength(100);

        RuleFor(c => c.City).NotEmpty()
            .MinimumLength(1)
            .MaximumLength(100);

        RuleFor(c => c.ZipCode)
            .NotEmpty()
            .MinimumLength(1)
            .MaximumLength(10);

        RuleFor(c => c.Street)
            .MinimumLength(1)
            .MaximumLength(100);
    }
}