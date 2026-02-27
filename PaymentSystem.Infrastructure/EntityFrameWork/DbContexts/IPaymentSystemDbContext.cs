using PaymentSystem.Core.Payments;
using Microsoft.EntityFrameworkCore;

namespace PaymentSystem.Infrastructure.EntityFrameWork.DbContexts
{
    public interface IPaymentSystemDbContext
    {
        DbSet<Payment> Payments { get; set; }
        Task<bool> SaveEntitiesAsync(CancellationToken cancellationToken = default);
    }
}
