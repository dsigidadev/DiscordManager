using HackerSpace.ServerManager.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Domain.Entities;

public class Bot : Identity
{
    public ulong ExternalId { get; set; }
    public string Name { get; set; }
    public string Key { get; set; }
}
