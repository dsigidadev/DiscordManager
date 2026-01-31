using HackerSpace.ServerManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Domain;

public class Inventory : Identity
{
    public List<InventorySlot>? Items { get; set; } = new();

    public bool IsLocked { get; set; }
    public static byte Capacity => 64;
}
