using Calabonga.PagedListCore;
using HackerSpace.ServerManager.Core.Features;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HackerSpace.ServerManager.Web.Controllers;

[ApiController]
[Produces("application/json")]
[Route("api/item")]
public class ItemsController : BaseController
{
    /// <summary>
    /// Get all items
    /// </summary>
    /// <remarks>
    /// Sample request: GET /api/items
    /// </remarks>
    /// <returns>Items info</returns>
    [HttpGet("/api/items")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetAll()
        => Ok(Response<IPagedList<ItemDetails>>.Success(await Mediator.Send(new GetPagedItemsQuery())));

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
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create(ItemDetails item)
        => Ok(Response<ulong>.Success(await Mediator.Send(new CreateItemCommand(item))));

    /// <summary>
    /// Delete a item
    /// </summary>
    /// <remarks>
    /// Sample request: DELETE /api/item/2353245345342
    /// </remarks>
    /// <param name="id">item id</param>
    /// <returns>item id</returns>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(ulong id)
        => Ok(Response<ulong>.Success(await Mediator.Send(new DeleteItemByIdCommand(id))));
}
