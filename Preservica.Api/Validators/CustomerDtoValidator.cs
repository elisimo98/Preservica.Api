using FluentValidation;
using Preservica.Application.Models;

namespace Preservica.Api.Validators
{
    public class CustomerDtoValidator : AbstractValidator<CustomerDto>
    {
        public CustomerDtoValidator()
        {
            RuleFor(x => x.Name)
                .Cascade(CascadeMode.Continue)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.PhoneNumber)
                .Cascade(CascadeMode.Continue)
                .NotEmpty()
                .Matches(@"^\+?[1-9]\d{1,14}$") 
                .WithMessage("Phone number must be in valid E.164 format. (e.g. +44)");

            RuleFor(x => x.Email)
                .Cascade(CascadeMode.Continue)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.HouseNumber).Cascade(CascadeMode.Continue)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.AddressLine1)
                .Cascade(CascadeMode.Continue)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.City)
                .Cascade(CascadeMode.Continue)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.County)
                .Cascade(CascadeMode.Continue)
                .NotEmpty()
                .MaximumLength(50);

            RuleFor(x => x.PostalCode)
                .Cascade(CascadeMode.Continue)
                .NotEmpty()
                .MaximumLength(20);

            RuleFor(x => x.CountryCode)
                .Cascade(CascadeMode.Continue)
                .NotEmpty().
                Length(2);

            RuleFor(x => x.AddressLine2).MaximumLength(100);
            RuleFor(x => x.AddressLine3).MaximumLength(100);
        }

    }
}
