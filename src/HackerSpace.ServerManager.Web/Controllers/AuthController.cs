using HackerSpace.ServerManager.Web.Common.Interfaces;
using HackerSpace.ServerManager.Web.Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HackerSpace.ServerManager.Web.Controllers;

[ApiController]
[Produces("application/json")]
[Route("api/auth")]
public class AuthController : BaseController
{
    private readonly IUserService _userService;

    public AuthController(IUserService userService)
        => _userService = userService;

    /// <summary>
    /// Log in
    /// </summary>
    /// <remarks>
    /// Sample request: POST /api/auth
    /// {
    ///     username: someName123
    ///     password: password123
    /// }
    /// </remarks>
    /// <param name="request">Log in request</param>
    /// <returns>Token</returns>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login(LoginRequest request)
        => Ok(await _userService.LoginAsync(request));

    /// <summary>
    /// Sign-up
    /// </summary>
    /// Sample request: POST /api/auth
    /// {
    ///     id : "4532423"
    ///     username: someName123
    ///     password: password123
    /// }
    /// <param name="request">Register request</param>
    /// <returns>Account id</returns>
    [HttpPost("sign-up")]
    [AllowAnonymous]
    public async Task<IActionResult> SignUp(RegisterRequest request)
        => Ok(await _userService.RegisterAsync(request));
}
