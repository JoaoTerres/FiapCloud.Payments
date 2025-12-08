using MediatR;

namespace FiapCloud.Payments.App.Features.CreateWallet;

public class CreateWalletCommand : IRequest<bool>
{
    public Guid UserId { get; }

    public CreateWalletCommand(Guid userId)
    {
        UserId = userId;
    }
}
