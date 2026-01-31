using HackerSpace.ServerManager.Core.Common.Interfaces;
using HackerSpace.ServerManager.Core.Features;
using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace HackerSpace.ServerManager.Core.Services;

public class RoleManager : IRoleManager
{
    private readonly IMemoryCache _memoryCache;
    private readonly IUnitOfWork  _unitOfWork;

    public RoleManager(IMemoryCache memoryCache, IUnitOfWork unitOfWork)
        =>(_memoryCache, _unitOfWork) = (memoryCache, unitOfWork);

    public ulong GiveSuitableRoleForTheLevel(int level)
    {
        var rolesExsisting = _memoryCache.TryGetValue(ServerRoleConstants.RolesKey, out IEnumerable<ServerRole> roles);
        if(!rolesExsisting) return 0;
        var suitableRole = GetSuitableRoleForLevel(level, roles);
        if (suitableRole is null) return 0;
        return suitableRole.Id;
    }

    public async Task UpdateUserRoleAsync(ulong userId, ulong roleId)
    {
        var userRepository = _unitOfWork.GetRepository<User>();
        try
        {
            await _unitOfWork.BeginTransactionAsync();

            var user = (await userRepository.FindAsync(u => u.Id == userId, r => r.Role))
                .SingleOrDefault();
            if (user is null) throw new NotFoundException("User", userId);

            user.UpdateRole(roleId);
            userRepository.Update(user);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransaction();
            throw new OperationException("Update user role", ex.Message);
        }       
    }

    private ServerRole GetSuitableRoleForLevel(int level, IEnumerable<ServerRole> roles)
        => roles.Where(r => r.Level == level).SingleOrDefault();
}
