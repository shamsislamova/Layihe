using Domain.Entities;
using Service.IRepositories;
using Service.IServices;

namespace Service.Services;

public class CategoryService : ICategoryService
{
    private readonly IBaseRepository<Category> _categoryRepository;
    private readonly IBaseRepository<Product> _productRepository;

    public CategoryService(
        IBaseRepository<Category> categoryRepository,
        IBaseRepository<Product> productRepository)
    {
        _categoryRepository = categoryRepository;
        _productRepository = productRepository;
    }

    public Category CreateCategory(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Category name cannot be empty.");
        }

        Category category = new Category();

        category.Name = name.Trim();

        _categoryRepository.Add(category);

        return category;
    }

    public void UpdateCategory(int id, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Category name cannot be empty.");
        }

        Category? category = _categoryRepository.GetById(id);

        if (category == null)
        {
            throw new KeyNotFoundException(
                $"Category with ID {id} was not found.");
        }

        category.Name = name.Trim();

        _categoryRepository.Update(category);
    }

    public void DeleteCategoryById(int id)
    {
        Category? category = _categoryRepository.GetById(id);

        if (category == null)
        {
            throw new KeyNotFoundException(
                $"Category with ID {id} was not found.");
        }

        List<Product> products = _productRepository.GetAll();

        foreach (Product product in products)
        {
            if (product.Category.Id == id)
            {
                throw new InvalidOperationException(
                    $"Category '{category.Name}' cannot be deleted because it contains products.");
            }
        }

        _categoryRepository.Delete(category);
    }

    public Category GetCategoryById(int id)
    {
        Category? category = _categoryRepository.GetById(id);

        if (category == null)
        {
            throw new KeyNotFoundException(
                $"Category with ID {id} was not found.");
        }

        return category;
    }

    public List<Category> SortCategoriesByName()
    {
        List<Category> categories = _categoryRepository.GetAll();

        categories.Sort(
            delegate (Category first, Category second)
            {
                return StringComparer.OrdinalIgnoreCase.Compare(
                    first.Name,
                    second.Name);
            });

        return categories;
    }

    public List<Category> SearchCategoriesByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Search name cannot be empty.");
        }

        List<Category> categories = _categoryRepository.GetAll();

        List<Category> searchResults = new List<Category>();

        foreach (Category category in categories)
        {
            if (category.Name.Contains(
                name.Trim(),
                StringComparison.OrdinalIgnoreCase))
            {
                searchResults.Add(category);
            }
        }

        return searchResults;
    }

    public List<Category> GetAllCategories()
    {
        List<Category> categories = _categoryRepository.GetAll();

        if (categories.Count == 0)
        {
            throw new InvalidOperationException(
                "There are no categories available.");
        }

        return categories;
    }
}