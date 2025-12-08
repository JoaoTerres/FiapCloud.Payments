using FiapCloud.Payments.App.Common;
using FiapCloud.Payments.App.Common.Exceptions;
using FiapCloud.Payments.App.Dtos;
using FiapCloud.Payments.Domain;
using FiapCloud.Payments.Domain.Entities;
using FiapCloud.Payments.Domain.Enum;
using FiapCloud.Payments.Infra.Repositories.Interfaces;
using MediatR;

namespace FiapCloud.Payments.App.Features.Debit;

public class DebitCommandHandler : IRequestHandler<DebitCommand, Result<WalletResult>>
{
    private readonly IWalletRepository _walletRepository;
    private readonly ITransactionHistoryRepository _historyRepository;

    public DebitCommandHandler(
        IWalletRepository walletRepository,
        ITransactionHistoryRepository historyRepository)
    {
        _walletRepository = walletRepository;
        _historyRepository = historyRepository;
    }

    public async Task<Result<WalletResult>> Handle(DebitCommand request, CancellationToken cancellationToken)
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

        var result = new WalletResult
        {
            UserId = wallet.UserId,
            Balance = wallet.Balance,
            UpdatedAt = wallet.UpdatedAt
        };

        return Result<WalletResult>.Ok(result, "Débito realizado com sucesso.");
    }
}
