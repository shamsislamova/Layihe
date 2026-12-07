using Domain.Entities;
using Service.IRepositories;
using Service.IServices;

namespace Service.Services;

public class ProductService : IProductService
{
    private readonly IBaseRepository<Product> _productRepository;
    private readonly IBaseRepository<Category> _categoryRepository;

    public ProductService(
        IBaseRepository<Product> productRepository,
        IBaseRepository<Category> categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public Product CreateProduct(
        string name,
        int count,
        decimal price,
        int categoryId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Product name cannot be empty.");
        }

        if (count < 0)
        {
            throw new ArgumentException(
                "Product count cannot be negative.");
        }

        if (price < 0)
        {
            throw new ArgumentException(
                "Product price cannot be negative.");
        }

        Category? category = _categoryRepository.GetById(categoryId);

        if (category == null)
        {
            throw new KeyNotFoundException(
                $"Category with ID {categoryId} was not found.");
        }

        Product product = new Product();

        product.Name = name.Trim();
        product.Count = count;
        product.Price = price;
        product.Category = category;

        _productRepository.Add(product);

        return product;
    }

    public void UpdateProduct(
    int id,
    string name,
    int count,
    decimal price,
    int categoryId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Product name cannot be empty.");
        }

        if (count < 0)
        {
            throw new ArgumentException(
                "Product count cannot be negative.");
        }

        if (price < 0)
        {
            throw new ArgumentException(
                "Product price cannot be negative.");
        }

        Product? product = _productRepository.GetById(id);

        if (product == null)
        {
            throw new KeyNotFoundException(
                $"Product with ID {id} was not found.");
        }

        Category? category = _categoryRepository.GetById(categoryId);

        if (category == null)
        {
            throw new KeyNotFoundException(
                $"Category with ID {categoryId} was not found.");
        }

        product.Name = name.Trim();
        product.Count = count;
        product.Price = price;
        product.Category = category;

        _productRepository.Update(product);
    }

    public void DeleteProductById(int id)
    {
        Product? product = _productRepository.GetById(id);

        if (product == null)
        {
            throw new KeyNotFoundException(
                $"Product with ID {id} was not found.");
        }

        _productRepository.Delete(product);
    }

    public Product GetProductById(int id)
    {
        Product? product = _productRepository.GetById(id);

        if (product == null)
        {
            throw new KeyNotFoundException(
                $"Product with ID {id} was not found.");
        }

        return product;
    }

    public List<Product> SearchProductsByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Search name cannot be empty.");
        }

        List<Product> products = _productRepository.GetAll();

        List<Product> searchResults = new List<Product>();

        foreach (Product product in products)
        {
            if (product.Name.Contains(
                name.Trim(),
                StringComparison.OrdinalIgnoreCase))
            {
                searchResults.Add(product);
            }
        }

        return searchResults;
    }

    public List<Product> FilterProductsByCategoryName(string categoryName)
    {
        if (string.IsNullOrWhiteSpace(categoryName))
        {
            throw new ArgumentException(
                "Category name cannot be empty.");
        }

        List<Product> products = _productRepository.GetAll();

        List<Product> filteredProducts = new List<Product>();

        foreach (Product product in products)
        {
            if (string.Equals(
                product.Category.Name,
                categoryName.Trim(),
                StringComparison.OrdinalIgnoreCase))
            {
                filteredProducts.Add(product);
            }
        }

        return filteredProducts;
    }

    public List<Product> SortProductsByPrice()
    {
        List<Product> products = _productRepository.GetAll();

        products.Sort(
            delegate (Product first, Product second)
            {
                return first.Price.CompareTo(second.Price);
            });

        return products;
    }

    public List<Product> GetAllProducts()
    {
        List<Product> products = _productRepository.GetAll();

        if (products.Count == 0)
        {
            throw new InvalidOperationException(
                "There are no products available.");
        }

        return products;
    }
}