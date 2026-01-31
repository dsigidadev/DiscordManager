using HackerSpace.ServerManager.Core.Features.Accounts.Command;
using HackerSpace.ServerManager.Core.Features.Accounts.Command.UpdateRole;
using HackerSpace.ServerManager.Core.Features.Accounts.Query;
using HackerSpace.ServerManager.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HackerSpace.ServerManager.Web.Controllers;

[ApiController]
[Produces("application/json")]
[Route("api/account")]
public class AccountsController : BaseController
{
    /// <summary>
    /// Get all accounts
    /// </summary>
    /// <remarks>
    /// Sample request: GET /api/accounts
    /// </remarks>
    /// <returns>List all accounts</returns>
    [HttpGet("/api/accounts")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll()
        => Ok(await Mediator.Send(new GetAccountsQuery()));

    /// <summary>
    /// Delete account
    /// </summary>
    /// <remarks>
    /// Sample request: DELETE /api/account/1
    /// </remarks>
    /// <param name="id">Account id</param>
    /// <returns>Identifier of the deleted account</returns>
    [HttpDelete]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Delete(ulong id)
        => Ok(await Mediator.Send(new DeleteAccountCommand(id)));

    /// <summary>
    /// Update the account role
    /// </summary>
    /// <remarks>
    /// Sample request: PUT /api/account
    /// {
    ///     id: 1
    ///     role: 1-4
    /// }
    /// </remarks>
    /// <param name="id">Account id</param>
    /// <param name="role">Role</param>
    /// <returns>Identifier of the account</returns>
    [HttpPut]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateRole(ulong id, Roles role)
        => Ok(await Mediator.Send(new UpdateAccountRoleCommand(id, role)));
}
