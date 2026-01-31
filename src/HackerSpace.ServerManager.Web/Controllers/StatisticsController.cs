using HackerSpace.ServerManager.Core.Features.Commands;
using HackerSpace.ServerManager.Core.Features.Query;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HackerSpace.ServerManager.Web.Controllers;

[ApiController]
[Produces("application/json")]
[Route("api/statistics")]
public class StatisticsController : BaseController
{
    /// <summary>
    /// Get all brief information about user statistics
    /// </summary>
    /// <remarks>   
    /// Sample request: GET /api/statistics
    /// </remarks>
    /// <returns>Statistics summary</returns>
    [HttpGet]
    [EnableRateLimiting("fixed")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
        => Ok(await Mediator.Send(new GetAllStatisticsQuery()));

    /// <summary>
    /// Get statistics by id
    /// </summary>
    /// <remarks>   
    /// Sample request: GET /api/statistics/6677345635434
    /// </remarks>
    /// <param name="id">Statistics id (Discrod user id)</param>
    /// <returns>Statistics summary</returns>
    [HttpGet("{id}")]
    [EnableRateLimiting("fixed")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(ulong id)
        => Ok(await Mediator.Send(new GetStatisticsByIdQuery(id)));

    /// <summary>
    /// Give the user experience
    /// </summary>
    /// <remarks>
    /// Sample request: PUT /api/statistics
    /// {
    ///     id: 12144232355435
    ///     countOfXp: 15
    /// }
    /// </remarks>
    /// <param name="statisticsId">Statistics id (Discrod user id)</param>
    /// <param name="countOfExp">XP Count</param>
    /// <returns>The success of the operation (true or false)</returns>
    [HttpPut]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateExp(ulong statisticsId, uint countOfExp)
       => Ok(await Mediator.Send(new UpdateTheExperienceCommand(statisticsId, countOfExp)));

}
