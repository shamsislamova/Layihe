using Domain.Entities;

namespace Service.IServices;

public interface ICategoryService
{
    Category CreateCategory(string name);

    void UpdateCategory(int id, string name);

    bool HasProducts(int categoryId);

    void DeleteCategoryById(int id);

    Category GetCategoryById(int id);

    List<Category> SortCategoriesByName();

    List<Category> SearchCategoriesByName(string name);

    List<Category> GetAllCategories();
}