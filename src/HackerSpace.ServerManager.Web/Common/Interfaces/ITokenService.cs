using HackerSpace.ServerManager.Domain.Entities;

namespace HackerSpace.ServerManager.Web.Common.Interfaces;

public interface ITokenService
{
    public string GetToken(Account account);
}
