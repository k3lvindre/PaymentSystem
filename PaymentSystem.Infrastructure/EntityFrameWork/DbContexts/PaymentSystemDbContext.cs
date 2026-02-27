using Microsoft.EntityFrameworkCore;
using PaymentSystem.Core.Payments;

namespace PaymentSystem.Infrastructure.EntityFrameWork.DbContexts
{
    public class PaymentSystemDbContext(DbContextOptions options) :
        DbContext(options),
        IPaymentSystemDbContext
    {
        public DbSet<Payment> Payments { get; set; }

        public async Task<bool> SaveEntitiesAsync(CancellationToken cancellationToken = default)
        {
            await base.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
