using HackerSpace.ServerManager.Domain;
using HackerSpace.ServerManager.Domain.Enums;
using HackerSpace.ServerManager.Domain.ValueObjects;

namespace HackerSpace.ServerManager.Core.Features;

public record ItemDetails
{
    public ulong Id { get; init; }
    public string Title { get; init; }
    public string Description { get; init; }
    public string IconUrl { get; init; }
    public string Type { get; init; }
    public string Rare { get; init; }
    public decimal SellingPrice { get; init; }
    public ItemProperties Properties { get; set; } = ItemProperties.None;
    public TimeSpan? Duration { get; set; }
    
    public DateTime? ExpirationTime { get; set; }
   
    public bool IsUnique => (Properties & ItemProperties.IsUnique) == ItemProperties.IsUnique;
    public bool IsSellable => (Properties & ItemProperties.IsSellable) == ItemProperties.IsSellable;
    public bool IsTradeable => (Properties & ItemProperties.IsTradeable) == ItemProperties.IsTradeable;

    public Item AsItem()
    {
        var type = ItemType.Create(Type);
        var rarity = Rarity.Create(Rare);
        return new Item()
        {
            Id = Id,
            Title = Title,
            Description = Description,
            Type = type.IsFailure ? throw new ArgumentException("Item type could not be set") : type.Value,
            Rarity = rarity.IsFailure ? throw new ArgumentException("Item type could not be set") : rarity.Value,
            Price = SellingPrice,
            Properties = Properties,
            IconUrl = IconUrl,
            Duration = Duration
        };
    }

    public static ItemDetails FromItem(Item item)
        => new ItemDetails()
        {
            Id = item.Id,
            IconUrl = item.IconUrl,
            Description = item.Description,
            SellingPrice = item.Price.Value,
            Properties = item.Properties,
            Rare = item.Rarity.Value,
            Title = item.Title,
            Type = item.Type.Value,
            Duration = item.Duration,
            ExpirationTime = item.ExpirationTime
        };
}

