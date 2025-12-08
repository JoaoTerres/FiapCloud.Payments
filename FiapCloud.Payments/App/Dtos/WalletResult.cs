namespace FiapCloud.Payments.App.Dtos;

public class WalletResult
{
    public Guid UserId { get; set; }
    public decimal Balance { get; set; }
    public DateTime UpdatedAt { get; set; }
}
