using FiapCloud.Payments.Domain.Entities;

namespace FiapCloud.Payments.Infra.Repositories.Interfaces;

public interface ITransactionHistoryRepository
{
    Task AddAsync(TransactionHistory history);
    Task<IEnumerable<TransactionHistory>> GetByUserIdAsync(Guid userId);
    Task SaveChangesAsync();
}
