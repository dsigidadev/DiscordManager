using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Core.Common.Interfaces;

public interface IRoleManager
{
    ulong GiveSuitableRoleForTheLevel(int level);

    Task UpdateUserRoleAsync(ulong userId, ulong roleId);
}
