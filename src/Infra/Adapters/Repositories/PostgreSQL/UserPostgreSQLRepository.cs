using Microsoft.EntityFrameworkCore;
using Payment.Application.Shared.Interfaces;
using Payment.Domain.Entities;
using Payment.Infra.Databases;

namespace Payment.Infra.Adapters.Repositories
{
    public class PaymentPostgreSQLRepository(PostgreSQLDbContext context) : IPaymentRepository
    {
        private readonly PostgreSQLDbContext _context = context;

        public async Task AddAsync(PaymentEntity payment, CancellationToken cancellationToken = default)
        {
            await _context.Payments.AddAsync(payment, cancellationToken);
        }

        public async Task<PaymentEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Payments
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public async Task<PaymentEntity?> GetByReferenceAsync(string reference, CancellationToken cancellationToken = default)
        {
            return await _context.Payments
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Reference == reference, cancellationToken);
        }

        public async Task<PaymentEntity?> GetByExternalPaymentIdAsync(string externalPaymentId, CancellationToken cancellationToken = default)
        {
            return await _context.Payments
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ExternalPaymentId == externalPaymentId, cancellationToken);
        }

        public async Task Update(PaymentEntity payment)
        {
            _context.Payments.Update(payment);

            await Task.CompletedTask;
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            PaymentEntity? payment = await _context.Payments.FindAsync([id], cancellationToken);
            if (payment != null)
            {
                _context.Payments.Remove(payment);
            }
        }

        public async Task<bool> ExistsByReferenceAsync(string reference, CancellationToken cancellationToken = default)
        {
            return await _context.Payments
                .AnyAsync(p => p.Reference == reference, cancellationToken);
        }

        public async Task<IEnumerable<PaymentEntity>> ListAsync(
            int page = 1,
            int pageSize = 20,
            PaymentStatus? status = null,
            PaymentMethod? method = null,
            DateTime? createdFrom = null,
            DateTime? createdTo = null,
            CancellationToken cancellationToken = default)
        {
            IQueryable<PaymentEntity>? query = _context.Payments.AsQueryable();

            if (status.HasValue)
                query = query.Where(p => p.Status == status.Value);

            if (method.HasValue)
                query = query.Where(p => p.Method == method.Value);

            if (createdFrom.HasValue)
                query = query.Where(p => p.CreatedAt >= createdFrom.Value);

            if (createdTo.HasValue)
                query = query.Where(p => p.CreatedAt <= createdTo.Value);

            return await query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<PaymentEntity>> ListByClientIdAsync(string clientId, int page, int pageSize, CancellationToken cancellationToken = default)
        {
            return await _context.Payments
                .Where(p => p.ExternalClientId == clientId)
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<PaymentEntity>> ListFailedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
        {
            return await _context.Payments
                .Where(p => p.Status == PaymentStatus.Failed)
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<(int totalPayments, decimal totalAmount, int totalRefunds, decimal totalRefundedAmount, Dictionary<string, int> paymentsByStatus)> GetReportDataAsync(DateTime? createdFrom, DateTime? createdTo, CancellationToken cancellationToken = default)
        {
            IQueryable<PaymentEntity>? query = _context.Payments.AsQueryable();

            if (createdFrom.HasValue)
                query = query.Where(p => p.CreatedAt >= createdFrom.Value);

            if (createdTo.HasValue)
                query = query.Where(p => p.CreatedAt <= createdTo.Value);

            int totalPayments = await query.CountAsync(cancellationToken);
            decimal totalAmount = await query.SumAsync(p => p.Amount, cancellationToken);
            int totalRefunds = await query.SelectMany(p => p.Refunds).CountAsync(cancellationToken);
            decimal totalRefundedAmount = await query.SumAsync(p => p.RefundedAmount, cancellationToken);

            Dictionary<string, int>? paymentsByStatus = await query
                .GroupBy(p => p.Status)
                .Select(g => new { Status = g.Key.ToString(), Count = g.Count() })
                .ToDictionaryAsync(x => x.Status, x => x.Count, cancellationToken);

            return (totalPayments, totalAmount, totalRefunds, totalRefundedAmount, paymentsByStatus);
        }

        public async Task AddRefundAsync(RefundEntity refund, CancellationToken cancellationToken = default)
        {
            await _context.Refunds.AddAsync(refund, cancellationToken);
        }

        public async Task<IEnumerable<PaymentEntity?>> ListServicePaymentByClientIdAsync(string clientId, string serviceId, int page, int pageSize, CancellationToken cancellationToken = default)
        {
            return await _context.Payments
                .Where(p => p.ExternalClientId == clientId && p.ExternalServiceId == serviceId)
                .OrderByDescending(p => p.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }
    }
}
