using HackerSpace.ServerManager.Web.Common.Models;

namespace HackerSpace.ServerManager.Web.Common.Interfaces
{
    public interface IUserService
    {
        ulong UserId { get; }

        Task<string> LoginAsync(LoginRequest request);
        Task<ulong> RegisterAsync(RegisterRequest request);
    }
}
