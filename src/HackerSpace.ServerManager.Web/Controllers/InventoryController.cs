using Calabonga.PagedListCore;
using HackerSpace.ServerManager.Core.Features;
using HackerSpace.ServerManager.Core.Features.Commands;
using HackerSpace.ServerManager.Core.Features.Query;
using HackerSpace.ServerManager.Core.Features.ViewModels;
using HackerSpace.ServerManager.Web.Common.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HackerSpace.ServerManager.Web.Controllers;

[ApiController]
[Produces("application/json")]
[Route("api/inventory")]

public class InventoryController : BaseController
{

    ///// <summary>
    ///// Get all bots
    ///// </summary>
    ///// <remarks>
    ///// Sample request: GET /api/bots
    ///// </remarks>
    ///// <returns>Bots info</returns>
    //[HttpGet("{id}")]
    //[ProducesResponseType(StatusCodes.Status200OK)]
    //[ProducesResponseType(StatusCodes.Status401Unauthorized)]
    //[ProducesResponseType(StatusCodes.Status403Forbidden)]
    //public async Task<IActionResult> GetAll(ulong id)
    //=> Ok(await Mediator.Send(new GetInventoryByIdQuery(id)));

    /// <summary>
    /// Create a new item
    /// </summary>
    /// <param name="roleInfo"></param>
    /// <remarks>
    /// Sample request: POST /api/item
    /// {
    ///     id: 12144232355435
    ///     name: "Hacker"
    ///     level: 15
    /// }
    /// </remarks>
    /// <returns>New item id</returns>
    [HttpPost]
    [ApiKeyAuthEndpointFilter]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create(AddItemToInventoryCommand request)
        => Ok(Response<ItemSummary>.Success(await Mediator.Send(request)));
    
    [HttpPut("lock/{inventoryId}")]
    [ApiKeyAuthEndpointFilter]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Lock(ulong inventoryId, [FromQuery]bool state)
        => Ok(Response<ulong>.Success(await Mediator.Send(new LockInventoryCommand(inventoryId, state))));

    /// <summary>
    /// Delete an item
    /// </summary>
    /// <remarks>
    /// Sample request: DELETE /api/inventory/10043402340242/01010
    /// </remarks>
    /// <returns>Item summary</returns>
    [HttpDelete("{inventoryId}/{itemId}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(ulong inventoryId, ulong itemId, uint count = 1)
        => Ok(await Mediator.Send(new DeleteItemFromInventoryCommand(inventoryId, itemId, count)));

    //[HttpGet("{id}")]
    //[Authorize(Roles = "Admin")]
    //[ProducesResponseType(StatusCodes.Status200OK)]
    //[ProducesResponseType(StatusCodes.Status401Unauthorized)]
    //[ProducesResponseType(StatusCodes.Status403Forbidden)]
    //public async Task<IActionResult> GetPagedUserInventory(ulong id, PaginationParameters paginationParameters)
    //    => Ok(await Mediator.Send(new GetPagedInventoryItemsQuery(id, paginationParameters)));

    [HttpGet()]
   // [ApiKeyAuthEndpointFilter]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetUserInventory(
       ulong inventoryId, int pageSize, int pageIndex = 6, int indexFrom = 0, bool external = false)
        => Ok(Response<UserInventory>
            .Success(
                await Mediator.Send(new GetPagedInventoryItemsQuery(
                    inventoryId, pageSize, pageIndex, indexFrom, external))));
}
