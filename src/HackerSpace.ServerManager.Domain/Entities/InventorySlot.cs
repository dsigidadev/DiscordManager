using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Domain.Entities;

public class InventorySlot
{
    public ulong InventoryId { get; set; }
    public Inventory? Inventory { get; set; }
    public ulong ItemId { get; set; }
    public Item? Item { get; set; }
    public int Quantity { get; set; }
}
