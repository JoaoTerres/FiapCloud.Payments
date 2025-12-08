using FiapCloud.Payments.App.Common;
using FiapCloud.Payments.App.Common.Exceptions;
using FiapCloud.Payments.App.Dtos;
using FiapCloud.Payments.App.Dtos.Events;
using FiapCloud.Payments.Domain;
using FiapCloud.Payments.Domain.Entities;
using FiapCloud.Payments.Domain.Enum;
using FiapCloud.Payments.Infra.Messaging;
using FiapCloud.Payments.Infra.Repositories.Interfaces;
using MediatR;

namespace FiapCloud.Payments.App.Features.PurchaseGame;

public class PurchaseGameCommandHandler : IRequestHandler<PurchaseGameCommand, Result<WalletResult>>
{
    private readonly IWalletRepository _walletRepository;
    private readonly ITransactionHistoryRepository _historyRepository;
    private readonly RabbitMqPublisher _publisher;

    public PurchaseGameCommandHandler(
        IWalletRepository walletRepository,
        ITransactionHistoryRepository historyRepository,
        RabbitMqPublisher publisher)
    {
        _walletRepository = walletRepository;
        _historyRepository = historyRepository;
        _publisher = publisher;
    }

    public async Task<Result<WalletResult>> Handle(PurchaseGameCommand request, CancellationToken cancellationToken)
    {
        var wallet = await _walletRepository.GetByUserIdAsync(request.UserId)
            ?? throw new NotFoundException("Carteira", request.UserId.ToString());

        try
        {
            wallet.Debit(request.Amount);
        }
        catch (DomainException ex)
        {
            throw new ValidationException(ex.Message);
        }

        var history = new TransactionHistory(request.UserId, request.Amount, TransactionType.Debit);

        await _historyRepository.AddAsync(history);
        await _walletRepository.SaveChangesAsync();
        await _historyRepository.SaveChangesAsync();

        PublishPaymentSucceededEvent(request);

        var result = new WalletResult
        {
            UserId = wallet.UserId,
            Balance = wallet.Balance,
            UpdatedAt = wallet.UpdatedAt
        };

        return Result<WalletResult>.Ok(result, "Compra realizada com sucesso.");
    }

    private void PublishPaymentSucceededEvent(PurchaseGameCommand request)
    {
        var evt = new PaymentSucceededEvent
        {
            UserId = request.UserId,
            GameId = request.GameId,
            Amount = request.Amount,
            PurchasedAt = DateTime.UtcNow
        };

        _publisher.Publish("payment.succeeded", evt);
    }
}
