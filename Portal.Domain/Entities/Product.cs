namespace Portal.Domain.Entities;

public class Product
{
    public Guid Id { get; private set; }
  public string Name { get; private set; }
 public string Description { get; private set; }
    public decimal Price { get; private set; }
public int StockQuantity { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private Product() { }

    public Product(string name, string description, decimal price, int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(name))
        throw new ArgumentException("Product name cannot be empty.", nameof(name));
 
        if (price < 0)
            throw new ArgumentException("Price cannot be negative.", nameof(price));
 
      if (stockQuantity < 0)
    throw new ArgumentException("Stock quantity cannot be negative.", nameof(stockQuantity));

        Id = Guid.NewGuid();
        Name = name;
 Description = description ?? string.Empty;
    Price = price;
StockQuantity = stockQuantity;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(string name, string description, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
    throw new ArgumentException("Product name cannot be empty.", nameof(name));
        
    if (price < 0)
            throw new ArgumentException("Price cannot be negative.", nameof(price));

        Name = name;
        Description = description ?? string.Empty;
   Price = price;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AdjustStock(int quantity)
    {
     var newStock = StockQuantity + quantity;
        if (newStock < 0)
  throw new InvalidOperationException("Stock quantity cannot be negative.");

        StockQuantity = newStock;
        UpdatedAt = DateTime.UtcNow;
    }
}
