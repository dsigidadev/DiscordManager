using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Enums;
using HackerSpace.ServerManager.Domain.ValueObjects;

namespace HackerSpace.ServerManager.Domain;

public class Item : Identity
{
    public string Title { get; set; }
    public string Description { get; set; }
    public ItemType Type { get; set; }    
    public Rarity Rarity { get; set; }
    
    public decimal? Price { get; set; }
    public string? IconUrl { get; set; }
    public ItemProperties Properties { get; set; } = ItemProperties.None;
   
    public bool IsUnique => (Properties & ItemProperties.IsUnique) == ItemProperties.IsUnique;
    public bool IsSellable => (Properties & ItemProperties.IsSellable) == ItemProperties.IsSellable;
    public bool IsTradeable => (Properties & ItemProperties.IsTradeable) == ItemProperties.IsTradeable;
    
    public TimeSpan? Duration { get; set; }
    public DateTime? ExpirationTime { get; private set; }
    
    public void Activate()
    {
        if (Duration.HasValue)
        {
            ExpirationTime = DateTime.UtcNow.Add(Duration.Value);
        }
        else
        {
            ExpirationTime = null; 
        }
    }
    
    public bool IsExpired()
    {
        if (ExpirationTime.HasValue)
        {
            return DateTime.UtcNow >= ExpirationTime.Value;
        }
        return false;
    }

    public static short MaximumQuantity => 999;
}
