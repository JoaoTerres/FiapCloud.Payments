using FiapCloud.Payments.Domain.Entities;
using FiapCloud.Payments.Infra.Data;
using FiapCloud.Payments.Infra.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore; 

namespace FiapCloud.Payments.Infra.Repositories;

public class TransactionHistoryRepository : ITransactionHistoryRepository
{
    private readonly AppDbContext _context;

    public TransactionHistoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(TransactionHistory history)
    {
        await _context.TransactionHistories.AddAsync(history);
    }

    public async Task<IEnumerable<TransactionHistory>> GetByUserIdAsync(Guid userId)
    {
        return await _context.TransactionHistories
            .Where(h => h.UserId == userId)
            .OrderByDescending(h => h.Timestamp)
            .ToListAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
