using HackerSpace.ServerManager.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HackerSpace.ServerManager.Domain.Enums;
using HackerSpace.ServerManager.Domain.ValueObjects;

namespace HackerSpace.ServerManager.Core.Features.ViewModels;

public record ItemSummary 
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string Rarity { get; set; }
    
    public string Type { get; set; }
    public decimal? Price { get; set; }
    
    public string IconUrl { get; set; }
    
    public ItemProperties Properties { get; set; } = ItemProperties.None;
    public int Count { get; set; }

    public static ItemSummary Empty()
        => new ItemSummary();
}

