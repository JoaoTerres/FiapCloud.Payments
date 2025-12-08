using FiapCloud.Payments.App.Common;
using FiapCloud.Payments.App.Dtos;
using MediatR;

namespace FiapCloud.Payments.App.Features.GetTransactionHistory;

public class GetTransactionHistoryQuery : IRequest<Result<IEnumerable<TransactionHistoryResult>>>
{
    public GetTransactionHistoryQuery(Guid userId)
    {
        UserId = userId;
    }

    public Guid UserId { get; }
}
