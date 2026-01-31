using HackerSpace.ServerManager.Core;
using HackerSpace.ServerManager.Core.Common;
using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;
using HackerSpace.ServerManager.Web.Common.Exceptions;
using HackerSpace.ServerManager.Web.Common.Interfaces;
using HackerSpace.ServerManager.Web.Common.Models;
using MediatR;
using System.Security.Claims;

namespace HackerSpace.ServerManager.Web.Services;

public class UserService : IUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<UserService> _logger;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public UserService
        (IHttpContextAccessor httpContextAccessor,
        IUnitOfWork unitOfWork,
        ILogger<UserService> logger,
        IPasswordHasher passwordHasher,
        ITokenService tokenService)
    {
        _httpContextAccessor = httpContextAccessor;
        _unitOfWork = unitOfWork;
        _logger = logger;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public ulong UserId
    {
        get
        {
            var id = _httpContextAccessor.HttpContext?.User?
                .FindFirstValue(ClaimTypes.NameIdentifier);
            return string.IsNullOrEmpty(id) ? 0 : ulong.Parse(id);
        }
    }

    public async Task<string> LoginAsync(LoginRequest request)
    {
        _logger.LogInformation($"Request to login from a user {request.Username}");
        var accountRepository = _unitOfWork.GetRepository<Account>();
        var account = await accountRepository
            .FindAsync(a => a.Name.ToLower().Equals(request.Username.ToLower()));
        var userAccount = account.FirstOrDefault();
        if (userAccount == null)
            throw new NotFoundException("Account", request.Username);

        var passwordValid = _passwordHasher.Verify(userAccount.Password, request.Password);
        if (!passwordValid)
            throw new IncorrectPasswordException($"{request.Username}");

        var token = _tokenService.GetToken(userAccount);
        return token;
    }

    public async Task<ulong> RegisterAsync(RegisterRequest request)
    {
        _logger.LogInformation($"Request to register from a user {request.Id}");
        var accountRepository = _unitOfWork.GetRepository<Account>();
        var passwordHash = _passwordHasher.Hash(request.Password);

        var account = new Account()
        {
            Id = request.Id,
            Name = request.UserName,
            Password = passwordHash,
            Roles = Domain.Enums.Roles.User
        };

        await accountRepository.InsertAsync(account);
        await _unitOfWork.SaveChangesAsync();
        return account.Id;
    }
}
