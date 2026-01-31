using HackerSpace.ServerManager.Core.Features;
using HackerSpace.ServerManager.Core.Features.Query;
using HackerSpace.ServerManager.Core.Features.Users.Commands.CreateUser;
using HackerSpace.ServerManager.Core.Features.ViewModels;
using HackerSpace.ServerManager.Web.Common.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HackerSpace.ServerManager.Web.Controllers;


[ApiController]
[Produces("application/json")]
[Route("api/user")]
public class UserController : BaseController
{
    /// <summary>
    /// Get all users
    /// </summary>
    /// <remarks>   
    /// Sample request: GET /api/users
    /// </remarks>
    /// <returns>User summary</returns>
    [HttpGet("/api/users")]
    [EnableRateLimiting("fixed")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAll()
        => Ok(await Mediator.Send(new GetAllUsersQuery()));

    /// <summary>
    /// Get all users
    /// </summary>
    /// <remarks>   
    /// Sample request: GET /api/users
    /// </remarks>
    /// <returns>User summary</returns>
    [HttpGet]
    [EnableRateLimiting("fixed")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAll(int pageNumber,int pageSize)
        => Ok(await Mediator.Send(new GetPagedStatisticsQuery(new PaginationParameters()
        {
            PageSize = pageSize,
            PageNumber = pageNumber
        })));

    /// <summary>
    /// Create a new user of the system
    /// </summary>
    /// <remarks>
    /// Sample request: POST /api/user
    /// {
    ///     userId: 12144232355435
    ///     globalName: "myGlobalName"
    ///     guildName: "serverName"
    ///     avatarUrl: "https://discrod/avatar/12144232355435"
    ///     roleId: 764576576565
    /// }
    /// </remarks>
    /// <param name="user">User info</param>
    /// <returns>User id</returns>
    [HttpPost]
    [ApiKeyAuthEndpointFilter]
    public async Task<IActionResult> Create(UserInformation user)
        => Ok(await Mediator.Send(new CreateUserCommand(user)));

}
