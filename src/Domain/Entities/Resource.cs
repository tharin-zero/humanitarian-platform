using Domain.Enums;

namespace Domain.Entities;

public class Resource
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ResourceCategory Category { get; set; }
    public string Unit { get; set; } = string.Empty;
    public int QuantityAvailable { get; private set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string StorageLocation { get; set; } = string.Empty;
    public int ReorderLevel { get; set; }

    public bool CanFulfill(int quantity)
    {
        return quantity > 0 && quantity <= QuantityAvailable;
    }

    public void AddStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive.");

        QuantityAvailable = checked(QuantityAvailable + quantity);
    }

    public void Allocate(int quantity)
    {
        if (!CanFulfill(quantity))
            throw new InvalidOperationException("Not enough stock to allocate.");

        QuantityAvailable -= quantity;
    }

}