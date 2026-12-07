using Domain.Entities;

namespace Repository.Data;

public class AppDbContext
{
    public List<Category> Categories { get; } = new();
    public List<Product> Products { get; } = new();

    private int _categoryIdCounter = 1;

    private int _productIdCounter = 1;

    public int GenerateCategoryId()
    {
        return _categoryIdCounter++;
    }

    public int GenerateProductId()
    {
        return _productIdCounter++;
    }
}