using HackerSpace.ServerManager.Core.Features;
using HackerSpace.ServerManager.Core.Features.Accounts.Command;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HackerSpace.ServerManager.Web.Controllers;

[ApiController]
[Produces("application/json")]
[Route("api/store")]
public class StoreController : BaseController
{  
    [HttpPost("add-item")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAdd(AddItemToTheStoreCommand request)
        => Ok(await Mediator.Send(request));


    [HttpDelete("delete-item/{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Delete(ulong id)
        => Ok(await Mediator.Send(new DeleteItemFromTheStoreCommand(id)));
}
