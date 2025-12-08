namespace FiapCloud.Payments.App.Dtos; 

public class TransactionHistoryResult
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
    public string Type { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}
