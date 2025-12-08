namespace FiapCloud.Payments.Domain.Entities;

public class Wallet
{
    public Guid UserId { get; private set; }
    public decimal Balance { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private Wallet() { }

    public Wallet(Guid userId)
    {
        AssertValidation.IsTrue(userId != Guid.Empty, "UserId inválido.");

        UserId = userId;
        Balance = 0;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deposit(decimal amount)
    {
        AssertValidation.IsTrue(amount > 0, "O valor do depósito deve ser maior que zero.");

        Balance += amount;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Debit(decimal amount)
    {
        AssertValidation.IsTrue(amount > 0, "O valor do débito deve ser maior que zero.");
        AssertValidation.IsTrue(Balance >= amount, "Saldo insuficiente.");

        Balance -= amount;
        UpdatedAt = DateTime.UtcNow;
    }
}
