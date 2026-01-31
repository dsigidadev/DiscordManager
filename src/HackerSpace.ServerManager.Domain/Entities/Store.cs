using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Domain.Entities;

public class Store : Identity
{
    public Item? Item { get; set; }
    public ulong ItemId { get; set; }
    public string? AdditionalDescription { get; set; }
    public decimal Price { get; set; } = 0;
    public uint QuantityToBuy { get; set; } = 1;
    public Limitations? Limitations { get; set; }
    public ulong? LimitationsId { get; set; }
}
