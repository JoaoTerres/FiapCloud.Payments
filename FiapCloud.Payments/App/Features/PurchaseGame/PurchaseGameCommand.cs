using FiapCloud.Payments.App.Common;
using FiapCloud.Payments.App.Dtos;
using MediatR;

namespace FiapCloud.Payments.App.Features.PurchaseGame;

public class PurchaseGameCommand : IRequest<Result<WalletResult>>
{
    public Guid UserId { get; }
    public Guid GameId { get; }
    public decimal Amount { get; }

    public PurchaseGameCommand(Guid userId, Guid gameId, decimal amount)
    {
        UserId = userId;
        GameId = gameId;
        Amount = amount;
    }
}
