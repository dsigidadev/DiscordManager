using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Core.Features.ViewModels;

public record ItemInTheStore
{
    public ulong ItemId { get; set; }
    public ulong LimitationId { get; set; }
    public string? Descriptions { get; set; }
    public decimal Price { get; set; }
    public uint QuantityToBuy { get; set; }
    public string Limitation { get; set; }
}
