using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Domain.Entities.Events;

public class UserGotNewRoleEvent : DomainEvent
{
    public UserGotNewRoleEvent(ulong roleId, ulong userId)
    {
        RoleId = roleId;
        UserId = userId;
    }
    public ulong UserId { get; set; }
    public ulong RoleId { get; set; }

}

