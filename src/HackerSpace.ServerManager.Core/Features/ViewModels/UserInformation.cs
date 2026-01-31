using HackerSpace.ServerManager.Domain.Entities;

namespace HackerSpace.ServerManager.Core.Features.ViewModels;

public record UserInformation(ulong UserId, string GlobalName, string GuildName, string AvatarUrl, ulong UserRoleId)
{
    public User AsUser()
    {
        return new User()
        {
            AvatarUrl = AvatarUrl,
            GlobalName = GlobalName,
            GuildName = GuildName,
            Id = UserId,
            StatisticsId = UserId,
            WalletId = UserId,
            RoleId = UserRoleId
        };
    }
}