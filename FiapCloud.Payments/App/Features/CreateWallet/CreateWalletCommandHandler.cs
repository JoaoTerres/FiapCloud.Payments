using FiapCloud.Payments.Domain.Entities;
using FiapCloud.Payments.Infra.Repositories.Interfaces;
using MediatR;

namespace FiapCloud.Payments.App.Features.CreateWallet;

public class CreateWalletCommandHandler : IRequestHandler<CreateWalletCommand, bool>
{
    private readonly IWalletRepository _walletRepository;

    public CreateWalletCommandHandler(IWalletRepository walletRepository)
    {
        _walletRepository = walletRepository;
    }

    public async Task<bool> Handle(CreateWalletCommand request, CancellationToken cancellationToken)
    {
        var exists = await _walletRepository.GetByUserIdAsync(request.UserId);
        if (exists != null)
            return true;

        var wallet = new Wallet(request.UserId);

        await _walletRepository.AddAsync(wallet);
        await _walletRepository.SaveChangesAsync();

        return true;
    }
}