using HackerSpace.ServerManager.Domain.Utils;

namespace HackerSpace.ServerManager.Core.Features.ViewModels;

public record StoreItem
{
    public ulong StoreId { get; set; }
    public ItemDetails ItemDetails { get; set; }
    public string? AdditionalDescription { get; set; }
    public decimal Price { get; set; }
    public uint PurchaseQuantity { get; set; }
    public uint Quantity { get; set; }
    public bool CanBeSold => Price > 0;
    public bool SingleItem { get; set; }
    public bool RequiresActivation { get; set; }
    public Period? Period { get; set; }
    public string Limitation { get; set; }
}