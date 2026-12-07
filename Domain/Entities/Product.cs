namespace Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public int Count { get; set; }

    public decimal Price { get; set; }

    public Category Category { get; set; } = null!;
}