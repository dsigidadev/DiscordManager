using HackerSpace.ServerManager.Core.Features.ViewModels;
using HackerSpace.ServerManager.Core.Features.Wallets.Commands.Add;
using HackerSpace.ServerManager.Core.Features.Wallets.Commands.Transfer;
using HackerSpace.ServerManager.Core.Features.Wallets.Commands.WriteOff;
using HackerSpace.ServerManager.Core.Features.Wallets.Query;
using HackerSpace.ServerManager.Web.Common.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HackerSpace.ServerManager.Web.Controllers;

[ApiController]
[Produces("application/json")]
[Route("api/wallet")]
public class WalletController : BaseController
{
    /// <summary>
    /// Get a wallet by id
    /// </summary>
    /// <remarks>   
    /// Sample request: GET /api/wallet?id=6565454654654ANDtransactionCount=5
    /// </remarks>
    /// <param name="id">Wallet id (Discord user id)</param>
    /// <param name="transactionCount">Last ransactions count</param>
    /// <returns>Wallet summary</returns>
    [HttpGet]
    [ApiKeyAuthEndpointFilter]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetById(ulong id, int transactionCount = 5)
        => Ok(await Mediator.Send(new GetWalletSummaryByIdQuery(id, transactionCount)));

    /// <summary>
    /// Create an add transaction
    /// </summary>
    /// <remarks>
    /// Sample request: POST /api/user
    /// {
    ///     sender: 12144232355435
    ///     receiver: "64565465465464"
    ///     amount: 15
    ///     description: "Test"
    /// }
    /// </remarks>
    /// <param name="parameters">Deal parameters</param>
    /// <returns>Deal result</returns>
    [HttpPost("add")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAdd(DealParameters parameters)
        => Ok(await Mediator.Send(new CreateAnAddTransactionCommand(parameters)));

    /// <summary>
    /// Create a write-off transaction
    /// </summary>
    /// <remarks>
    /// Sample request: POST /api/user
    /// {
    ///     sender: 12144232355435
    ///     receiver: "64565465465464"
    ///     amount: 15
    ///     description: "Test"
    /// }
    /// </remarks>
    /// <param name="parameters">Deal parameters</param>
    /// <returns>Deal result</returns>
    [HttpPost("write-off")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateWriteOff(DealParameters parameters)
        => Ok(await Mediator.Send(new CreateWriteOffTransactionCommand(parameters)));

    /// <summary>
    /// Create a transfer (from sender to reciver)
    /// </summary>
    /// <remarks>
    /// Sample request: POST /api/user
    /// {
    ///     sender: 12144232355435
    ///     receiver: "64565465465464"
    ///     amount: 15
    ///     description: "Test"
    /// }
    /// </remarks>
    /// <param name="parameters">Deal parameters</param>
    /// <returns>Deal result</returns>
    [HttpPost("transfer")]
    [ApiKeyAuthEndpointFilter]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateTransfer(DealParameters parameters)
        => Ok(await Mediator.Send(new CreateTransferTransactionCommand(parameters)));
}
