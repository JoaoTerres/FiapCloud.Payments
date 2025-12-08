using FiapCloud.Payments.App.Features.Debit;
using FiapCloud.Payments.App.Features.Deposit;
using FiapCloud.Payments.App.Features.GetTransactionHistory;
using FiapCloud.Payments.App.Features.PurchaseGame;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FiapCloud.Payments.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PaymentController : BaseController
{
    private readonly IMediator _mediator;

    public PaymentController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("deposit")]
    public async Task<IActionResult> Deposit([FromBody] DepositCommand command)
    {
        return FromResult(await _mediator.Send(command));
    }

    [HttpPost("debit")]
    public async Task<IActionResult> Debit([FromBody] DebitCommand command)
    {
        return FromResult(await _mediator.Send(command));
    }

    [HttpGet("{userId:guid}/wallet")]
    public async Task<IActionResult> GetWalletByUserId(Guid userId)
    {
        return FromResult(await _mediator.Send(new GetTransactionHistoryQuery(userId)));
    }

    [HttpPost("purchase")]
    public async Task<IActionResult> Purchase([FromBody] PurchaseGameCommand command)
    {
        return FromResult(await _mediator.Send(command));
    }

}
