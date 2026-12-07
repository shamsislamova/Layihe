using Domain.Entities;

namespace Service.IServices;

public interface IProductService
{
    Product CreateProduct(
        string name,
        int count,
        decimal price,
        int categoryId);

    void UpdateProduct(
        int id,
        string name,
        int count,
        decimal price,
        int categoryId);

    void DeleteProductById(int id);

    Product GetProductById(int id);

    List<Product> SearchProductsByName(string name);

    List<Product> FilterProductsByCategoryName(string categoryName);

    List<Product> SortProductsByPrice();

    List<Product> GetAllProducts();
}