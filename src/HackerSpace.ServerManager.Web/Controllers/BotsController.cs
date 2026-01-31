using HackerSpace.ServerManager.Core.Features;
using HackerSpace.ServerManager.Core.Features.Bots.Query;
using HackerSpace.ServerManager.Core.Features.Commands;
using HackerSpace.ServerManager.Core.Features.Query;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HackerSpace.ServerManager.Web.Controllers;

[ApiController]
[Produces("application/json")]
[Route("api/bot")]
public class BotsController : BaseController
{

    /// <summary>
    /// Get all bots
    /// </summary>
    /// <remarks>
    /// Sample request: GET /api/bots
    /// </remarks>
    /// <returns>Bots info</returns>
    [HttpGet("/api/bots")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAll()
        => Ok(await Mediator.Send(new GetAllBotsQuery()));

    /// <summary>
    /// Get bot api-key by external id
    /// </summary>
    /// <remarks>
    /// Sample request: GET /api/bot/12425436363/key
    /// </remarks>
    /// <param name="externalId">External id</param>
    /// <returns>Api key</returns>
    [HttpGet("{externalId}/key")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetBotKey(ulong externalId)
        => Ok(await Mediator.Send(new GetBotKeyByExternalIdQuery(externalId)));

    /// <summary>
    /// Refresh bot api key
    /// </summary>
    /// <remarks>
    /// Sample request: PUT /api/bot/1/key/refresh
    /// </remarks>
    /// <param name="id">Bot id</param>
    /// <returns>Api key</returns>
    [HttpPut("{id}/key/refresh")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateBotKey(ulong id)
        => Ok(await Mediator.Send(new UpdateBotKeyCommand(id)));

    /// <summary>
    /// Add bot to the system
    /// </summary>
    /// <remarks>
    /// Sample request: POST /api/bot
    /// {
    ///     id: 12144232355435
    ///     name: Monica
    /// }
    /// </remarks>
    /// <param name="id">Bot id</param>
    /// <param name="name">Bot name</param>
    /// <returns>Api key</returns>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateBot(CreateBotCommand request)
        => Ok(await Mediator.Send(request));
}
