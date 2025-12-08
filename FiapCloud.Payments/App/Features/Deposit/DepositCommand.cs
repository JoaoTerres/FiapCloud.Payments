using FiapCloud.Payments.App.Common;
using FiapCloud.Payments.App.Dtos;
using MediatR;

namespace FiapCloud.Payments.App.Features.Deposit;

public class DepositCommand : IRequest<Result<WalletResult>>
{
    public DepositCommand(Guid userId, decimal amount)
    {
        UserId = userId;
        Amount = amount;
    }

    public Guid UserId { get; }
    public decimal Amount { get; }
}
