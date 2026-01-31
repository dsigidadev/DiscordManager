using HackerSpace.ServerManager.Core.Features.Commands;
using HackerSpace.ServerManager.Core.Features.Query;
using HackerSpace.ServerManager.Core.Features.ViewModels;
using HackerSpace.ServerManager.Core.Features.Wallets.Commands.Add;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HackerSpace.ServerManager.Web.Controllers;

[ApiController]
[Produces("application/json")]
[Route("api/role")]
public class ServerRolesController : BaseController
{
    /// <summary>
    /// Get all roles
    /// </summary>
    /// <remarks>   
    /// Sample request: GET /api/roles
    /// </remarks>
    /// <param name="fromCache">Get from cache (true) or database (false), default from cache</param>
    /// <returns>Role list</returns>
    [HttpGet("/api/roles")]
    [EnableRateLimiting("fixed")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAll(bool fromCache = true)
        => Ok(await Mediator.Send(new GetAllServerRolesQuery(fromCache)));

    /// <summary>
    /// Create a new role
    /// </summary>
    /// <param name="roleInfo"></param>
    /// <remarks>
    /// Sample request: POST /api/role
    /// {
    ///     id: 12144232355435
    ///     name: "Hacker"
    ///     level: 15
    /// }
    /// </remarks>
    /// <returns>New role id</returns>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create(ServerRoleInfo roleInfo)
        => Ok(await Mediator.Send(new CreateNewRoleCommand(roleInfo.Id, roleInfo.Name, roleInfo.Level)));

    /// <summary>
    /// Delete a role
    /// </summary>
    /// <remarks>
    /// Sample request: DELETE /api/role/2353245345342
    /// </remarks>
    /// <param name="id">Role id</param>
    /// <returns>Role id</returns>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(ulong id)
        => Ok(await Mediator.Send(new DeleteRoleCommand(id)));
}
