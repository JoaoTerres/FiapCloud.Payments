using FiapCloud.Payments.App.Common;
using FiapCloud.Payments.App.Dtos;
using FiapCloud.Payments.Domain.Entities;
using FiapCloud.Payments.Domain.Enum;
using FiapCloud.Payments.Infra.Repositories.Interfaces;
using MediatR;

namespace FiapCloud.Payments.App.Features.Deposit;

public class DepositCommandHandler : IRequestHandler<DepositCommand, Result<WalletResult>>
{
    private readonly IWalletRepository _walletRepository;
    private readonly ITransactionHistoryRepository _historyRepository;

    public DepositCommandHandler(
        IWalletRepository walletRepository,
        ITransactionHistoryRepository historyRepository)
    {
        _walletRepository = walletRepository;
        _historyRepository = historyRepository;
    }

    public async Task<Result<WalletResult>> Handle(DepositCommand request, CancellationToken cancellationToken)
    {
        var wallet = await _walletRepository.GetByUserIdAsync(request.UserId);
        if (wallet == null)
        {
            wallet = new Wallet(request.UserId);
            await _walletRepository.AddAsync(wallet);
        }

        wallet.Deposit(request.Amount);

        var history = new TransactionHistory(request.UserId, request.Amount, TransactionType.Deposit);
        await _historyRepository.AddAsync(history);

        await _walletRepository.SaveChangesAsync();
        await _historyRepository.SaveChangesAsync();

        var result = new WalletResult
        {
            UserId = wallet.UserId,
            Balance = wallet.Balance,
            UpdatedAt = wallet.UpdatedAt
        };

        return Result<WalletResult>.Ok(result, "Depósito realizado com sucesso.");
    }
}
