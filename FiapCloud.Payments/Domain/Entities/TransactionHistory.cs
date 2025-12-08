using FiapCloud.Payments.Domain.Enum;

namespace FiapCloud.Payments.Domain.Entities;

public class TransactionHistory
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public decimal Amount { get; private set; }
    public TransactionType Type { get; private set; }
    public DateTime Timestamp { get; private set; }

    private TransactionHistory() { }

    public TransactionHistory(Guid userId, decimal amount, TransactionType type)
    {
        AssertValidation.IsTrue(userId != Guid.Empty, "UserId inválido.");
        AssertValidation.IsTrue(amount > 0, "Valor deve ser maior que zero.");

        Id = Guid.NewGuid();
        UserId = userId;
        Amount = amount;
        Type = type;
        Timestamp = DateTime.UtcNow;
    }
}
