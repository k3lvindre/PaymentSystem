using FluentValidation;
using PaymentSystem.Core.Common.Enums;

namespace PaymentSystem.Application.Payments.Commands.CreatePayment
{
    public class CreatePaymentCommandValidator : AbstractValidator<CreatePaymentCommand>
    {
        public CreatePaymentCommandValidator()
        {
            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Amount must be greater than zero.");

            RuleFor(x => x.Currency)
                .Must(BeAValidCurrency)
                .WithMessage("Currency must be a valid value from the Currency enum.");
        }

        private bool BeAValidCurrency(int currencyValue)
        {
            return Enum.IsDefined(typeof(Currency), currencyValue);
        }
    }
}
