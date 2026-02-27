using MediatR;
using PaymentSystem.Application.Payments.DataTransferObjects;
using PaymentSystem.Core.Common.Enums;
using PaymentSystem.Core.Payments;
using PaymentSystem.Infrastructure.EntityFrameWork.DbContexts;

namespace PaymentSystem.Application.Payments.Commands.CreatePayment
{
    public record CreatePaymentCommand(decimal Amount, int Currency) : IRequest<CreatePaymentResponseDto>;

    public class CreatePaymentCommandHandler(IPaymentSystemDbContext paymentSystemDbContext)
        : IRequestHandler<CreatePaymentCommand, CreatePaymentResponseDto>
    {
        private readonly IPaymentSystemDbContext _paymentSystemDbContext = paymentSystemDbContext;

        public async Task<CreatePaymentResponseDto> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
        {
            var payment = await AddPaymentToDbAsync(request);
            await _paymentSystemDbContext.SaveEntitiesAsync(cancellationToken);

            return new CreatePaymentResponseDto(payment.Id);
        }

        private async Task<Payment> AddPaymentToDbAsync(CreatePaymentCommand request)
        {
            var payment = new Payment
            {
                Amount = request.Amount,
                CurrencyId = request.Currency, //can be value object or entity but i used enum for simplicity
                StatusId = (int)PaymentStatus.InProgress //can be update from partner bank webhook
            };

            await _paymentSystemDbContext.Payments.AddAsync(payment);
            return payment;
        }
    }
}
