using HackerSpace.ServerManager.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Calabonga.PagedListCore;

namespace HackerSpace.ServerManager.Core.Features.ViewModels;

public record UserInventory
{
    public ulong InventoryId { get; set; }
    public uint NumberOfItems { get; set; }
    public byte Capacity => Inventory.Capacity;
    
    public bool IsLocked { get; set; }
    
    public IPagedList<ItemSummary> Slots { get; set; }
}
