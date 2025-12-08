using FiapCloud.Payments.App.Common;
using FiapCloud.Payments.App.Dtos;
using FiapCloud.Payments.Infra.Repositories.Interfaces;
using MediatR;

namespace FiapCloud.Payments.App.Features.GetTransactionHistory;

public class GetTransactionHistoryQueryHandler
    : IRequestHandler<GetTransactionHistoryQuery, Result<IEnumerable<TransactionHistoryResult>>>
{
    private readonly ITransactionHistoryRepository _historyRepository;

    public GetTransactionHistoryQueryHandler(ITransactionHistoryRepository historyRepository)
    {
        _historyRepository = historyRepository;
    }

    public async Task<Result<IEnumerable<TransactionHistoryResult>>> Handle(GetTransactionHistoryQuery request, CancellationToken cancellationToken)
    {
        var history = await _historyRepository.GetByUserIdAsync(request.UserId);

        var result = history.Select(h => new TransactionHistoryResult
        {
            Id = h.Id,
            Amount = h.Amount,
            Type = h.Type.ToString(),
            Timestamp = h.Timestamp
        });

        return Result<IEnumerable<TransactionHistoryResult>>.Ok(result, "Histórico encontrado.");
    }
}
