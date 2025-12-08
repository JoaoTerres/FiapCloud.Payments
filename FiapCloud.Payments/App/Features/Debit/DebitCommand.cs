using FiapCloud.Payments.App.Common;
using FiapCloud.Payments.App.Dtos;
using MediatR;

namespace FiapCloud.Payments.App.Features.Debit;

public class DebitCommand : IRequest<Result<WalletResult>>
{
    public DebitCommand(Guid userId, decimal amount)
    {
        UserId = userId;
        Amount = amount;
    }

    public Guid UserId { get; }
    public decimal Amount { get; }
}
