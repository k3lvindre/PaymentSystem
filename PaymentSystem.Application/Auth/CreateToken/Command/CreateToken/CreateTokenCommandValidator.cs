using FluentValidation;

namespace PaymentSystem.Application.Auth.CreateToken.Command.CreateToken
{
    public class CreateTokenCommandValidator : AbstractValidator<CreateTokenCommand>
    {
        public CreateTokenCommandValidator()
        {
            RuleFor(x => x.ApiKey)
                .Must(x => !string.IsNullOrEmpty(x))
                .WithMessage("ApiKey shoud not be empty!");
        }

    }
}
