using Domain.Entities;
using Service.IServices;
using System.Globalization;

namespace MyProject.UI;

public class Menu
{
    public int ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("========== SHOP APPLICATION ==========");
        Console.WriteLine();

        Console.WriteLine("CATEGORY OPERATIONS");
        Console.WriteLine("1. Create Category");
        Console.WriteLine("2. Update Category");
        Console.WriteLine("3. Delete Category");
        Console.WriteLine("4. Get Category By ID");
        Console.WriteLine("5. Sort Categories By Name");
        Console.WriteLine("6. Search Categories By Name");
        Console.WriteLine("7. Get All Categories");

        Console.WriteLine();

        Console.WriteLine("PRODUCT OPERATIONS");
        Console.WriteLine("8. Create Product");
        Console.WriteLine("9. Update Product");
        Console.WriteLine("10. Delete Product");
        Console.WriteLine("11. Get Product By ID");
        Console.WriteLine("12. Search Products By Name");
        Console.WriteLine("13. Filter Products By Category");
        Console.WriteLine("14. Sort Products By Price");
        Console.WriteLine("15. Get All Products");

        Console.WriteLine();
        Console.WriteLine("0. Exit");

        Console.WriteLine();
        Console.Write("Select an option: ");

        string? input = Console.ReadLine();

        int choice;

        if (int.TryParse(input, out choice))
        {
            return choice;
        }

        return -1;
    }

    public void CreateCategory(ICategoryService categoryService)
    {
        Console.WriteLine();
        Console.WriteLine("========== CREATE CATEGORY ==========");

        Console.Write("Enter category name: ");
        string? name = Console.ReadLine();

        try
        {
            Category category = categoryService.CreateCategory(name!);

            Console.WriteLine();
            Console.WriteLine("Category created successfully!");
            Console.WriteLine($"ID: {category.Id}");
            Console.WriteLine($"Name: {category.Name}");
            Console.WriteLine($"Created Date: {category.CreatedDate}");
        }
        catch (Exception exception)
        {
            Console.WriteLine();
            Console.WriteLine($"Error: {exception.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to return to menu...");
        Console.ReadKey();
    }

    public void UpdateCategory(ICategoryService categoryService)
    {
        Console.WriteLine();
        Console.WriteLine("========== UPDATE CATEGORY ==========");

        Console.Write("Enter category ID: ");
        string? idInput = Console.ReadLine();

        if (!int.TryParse(idInput, out int id))
        {
            Console.WriteLine("Invalid category ID.");
            Console.ReadKey();
            return;
        }

        Console.Write("Enter new category name: ");
        string? name = Console.ReadLine();

        try
        {
            categoryService.UpdateCategory(id, name!);

            Console.WriteLine();
            Console.WriteLine("Category updated successfully!");
        }
        catch (Exception exception)
        {
            Console.WriteLine();
            Console.WriteLine($"Error: {exception.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to return to menu...");
        Console.ReadKey();
    }

    public void DeleteCategoryById(ICategoryService categoryService)
    {
        Console.WriteLine();
        Console.WriteLine("========== DELETE CATEGORY ==========");

        Console.Write("Enter category ID: ");
        string? idInput = Console.ReadLine();

        if (!int.TryParse(idInput, out int id))
        {
            Console.WriteLine("Invalid category ID.");
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
            return;
        }

        try
        {
            categoryService.DeleteCategoryById(id);

            Console.WriteLine();
            Console.WriteLine("Category deleted successfully!");
        }
        catch (Exception exception)
        {
            Console.WriteLine();
            Console.WriteLine($"Error: {exception.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to return to menu...");
        Console.ReadKey();
    }

    public void GetCategoryById(ICategoryService categoryService)
    {
        Console.WriteLine();
        Console.WriteLine("========== GET CATEGORY BY ID ==========");

        Console.Write("Enter category ID: ");
        string? idInput = Console.ReadLine();

        if (!int.TryParse(idInput, out int id))
        {
            Console.WriteLine("Invalid category ID.");
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
            return;
        }

        try
        {
            Category category = categoryService.GetCategoryById(id);

            Console.WriteLine();
            Console.WriteLine("Category found!");
            Console.WriteLine($"ID: {category.Id}");
            Console.WriteLine($"Name: {category.Name}");
            Console.WriteLine($"Created Date: {category.CreatedDate}");
        }
        catch (Exception exception)
        {
            Console.WriteLine();
            Console.WriteLine($"Error: {exception.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to return to menu...");
        Console.ReadKey();
    }

    public void SortCategoriesByName(ICategoryService categoryService)
    {
        Console.WriteLine();
        Console.WriteLine("========== SORT CATEGORIES BY NAME ==========");

        try
        {
            List<Category> categories =
                categoryService.SortCategoriesByName();

            Console.WriteLine();
            Console.WriteLine("Categories sorted by name (A-Z):");
            Console.WriteLine();

            foreach (Category category in categories)
            {
                Console.WriteLine(
                    $"ID: {category.Id} | Name: {category.Name} | Created Date: {category.CreatedDate}");
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine();
            Console.WriteLine($"Error: {exception.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to return to menu...");
        Console.ReadKey();
    }

    public void SearchCategoriesByName(ICategoryService categoryService)
    {
        Console.WriteLine();
        Console.WriteLine("========== SEARCH CATEGORIES BY NAME ==========");

        Console.Write("Enter search keyword: ");
        string? searchTerm = Console.ReadLine();

        try
        {
            List<Category> categories =
                categoryService.SearchCategoriesByName(searchTerm!);

            if (categories.Count == 0)
            {
                Console.WriteLine();
                Console.WriteLine("No categories found.");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Search results:");
                Console.WriteLine();

                foreach (Category category in categories)
                {
                    Console.WriteLine(
                        $"ID: {category.Id} | Name: {category.Name} | Created Date: {category.CreatedDate}");
                }
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine();
            Console.WriteLine($"Error: {exception.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to return to menu...");
        Console.ReadKey();
    }

    public void GetAllCategories(ICategoryService categoryService)
    {
        Console.WriteLine();
        Console.WriteLine("========== ALL CATEGORIES ==========");

        try
        {
            List<Category> categories =
                categoryService.GetAllCategories();

            Console.WriteLine();
            Console.WriteLine("Category list:");
            Console.WriteLine();

            if (categories.Count == 0)
            {
                Console.WriteLine();
                Console.WriteLine("No categories available.");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Category list:");
                Console.WriteLine();

                foreach (Category category in categories)
                {
                    Console.WriteLine(
                        $"ID: {category.Id} | Name: {category.Name} | Created Date: {category.CreatedDate}");
                }
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine();
            Console.WriteLine($"Error: {exception.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to return to menu...");
        Console.ReadKey();
    }

    public void CreateProduct(IProductService productService)
    {
        Console.WriteLine();
        Console.WriteLine("========== CREATE PRODUCT ==========");

        Console.Write("Enter product name: ");
        string? name = Console.ReadLine();

        Console.Write("Enter product count: ");
        string? countInput = Console.ReadLine();

        if (!int.TryParse(countInput, out int count))
        {
            Console.WriteLine("Invalid product count.");
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
            return;
        }

        Console.Write("Enter product price: ");
        string? priceInput = Console.ReadLine();

        if (!decimal.TryParse(priceInput, out decimal price))
        {
            Console.WriteLine("Invalid product price.");
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
            return;
        }

        Console.Write("Enter category ID: ");
        string? categoryIdInput = Console.ReadLine();

        if (!int.TryParse(categoryIdInput, out int categoryId))
        {
            Console.WriteLine("Invalid category ID.");
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
            return;
        }

        try
        {
            Product product = productService.CreateProduct(
                name!,
                count,
                price,
                categoryId);

            Console.WriteLine();
            Console.WriteLine("Product created successfully!");
            Console.WriteLine($"ID: {product.Id}");
            Console.WriteLine($"Name: {product.Name}");
            Console.WriteLine($"Count: {product.Count}");
            Console.WriteLine($"Price: {product.Price}");
            Console.WriteLine($"Category: {product.Category.Name}");
            Console.WriteLine($"Created Date: {product.CreatedDate}");
        }
        catch (Exception exception)
        {
            Console.WriteLine();
            Console.WriteLine($"Error: {exception.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to return to menu...");
        Console.ReadKey();
    }

    public void UpdateProduct(IProductService productService)
    {
        Console.WriteLine();
        Console.WriteLine("========== UPDATE PRODUCT ==========");

        Console.Write("Enter product ID: ");
        string? idInput = Console.ReadLine();

        if (!int.TryParse(idInput, out int id))
        {
            Console.WriteLine("Invalid product ID.");
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
            return;
        }

        // First, check whether the product exists.
        try
        {
            productService.GetProductById(id);
        }
        catch (Exception exception)
        {
            Console.WriteLine();
            Console.WriteLine($"Error: {exception.Message}");
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
            return;
        }

        // Ask for new information only if the product exists.
        Console.Write("Enter new product name: ");
        string? name = Console.ReadLine();

        Console.Write("Enter new product count: ");
        string? countInput = Console.ReadLine();

        if (!int.TryParse(countInput, out int count))
        {
            Console.WriteLine("Invalid product count.");
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
            return;
        }

        Console.Write("Enter new product price: ");
        string? priceInput = Console.ReadLine();

        if (!decimal.TryParse(priceInput, out decimal price))
        {
            Console.WriteLine("Invalid product price.");
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
            return;
        }

        Console.Write("Enter new category ID: ");
        string? categoryIdInput = Console.ReadLine();

        if (!int.TryParse(categoryIdInput, out int categoryId))
        {
            Console.WriteLine("Invalid category ID.");
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
            return;
        }

        try
        {
            productService.UpdateProduct(
                id,
                name!,
                count,
                price,
                categoryId);

            Console.WriteLine();
            Console.WriteLine("Product updated successfully!");
        }
        catch (Exception exception)
        {
            Console.WriteLine();
            Console.WriteLine($"Error: {exception.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to return to menu...");
        Console.ReadKey();
    }

    public void DeleteProductById(IProductService productService)
    {
        Console.WriteLine();
        Console.WriteLine("========== DELETE PRODUCT ==========");

        Console.Write("Enter product ID: ");
        string? idInput = Console.ReadLine();

        if (!int.TryParse(idInput, out int id))
        {
            Console.WriteLine("Invalid product ID.");
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
            return;
        }

        try
        {
            productService.DeleteProductById(id);

            Console.WriteLine();
            Console.WriteLine("Product deleted successfully!");
        }
        catch (Exception exception)
        {
            Console.WriteLine();
            Console.WriteLine($"Error: {exception.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to return to menu...");
        Console.ReadKey();
    }

    public void GetProductById(IProductService productService)
    {
        Console.WriteLine();
        Console.WriteLine("========== GET PRODUCT BY ID ==========");

        Console.Write("Enter product ID: ");
        string? idInput = Console.ReadLine();

        if (!int.TryParse(idInput, out int id))
        {
            Console.WriteLine("Invalid product ID.");
            Console.WriteLine("Press any key to return to menu...");
            Console.ReadKey();
            return;
        }

        try
        {
            Product product = productService.GetProductById(id);

            Console.WriteLine();
            Console.WriteLine("Product found!");
            Console.WriteLine($"ID: {product.Id}");
            Console.WriteLine($"Name: {product.Name}");
            Console.WriteLine($"Count: {product.Count}");
            Console.WriteLine($"Price: {product.Price}");
            Console.WriteLine($"Category: {product.Category.Name}");
            Console.WriteLine($"Created Date: {product.CreatedDate}");
        }
        catch (Exception exception)
        {
            Console.WriteLine();
            Console.WriteLine($"Error: {exception.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to return to menu...");
        Console.ReadKey();
    }

    public void SearchProductsByName(IProductService productService)
    {
        Console.WriteLine();
        Console.WriteLine("========== SEARCH PRODUCTS BY NAME ==========");

        Console.Write("Enter search keyword: ");
        string? searchTerm = Console.ReadLine();

        try
        {
            List<Product> products =
                productService.SearchProductsByName(searchTerm!);

            if (products.Count == 0)
            {
                Console.WriteLine();
                Console.WriteLine("No products found.");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Search results:");
                Console.WriteLine();

                foreach (Product product in products)
                {
                    Console.WriteLine(
                        $"ID: {product.Id} | " +
                        $"Name: {product.Name} | " +
                        $"Count: {product.Count} | " +
                        $"Price: {product.Price} | " +
                        $"Category: {product.Category.Name}");
                }
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine();
            Console.WriteLine($"Error: {exception.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to return to menu...");
        Console.ReadKey();
    }

    public void FilterProductsByCategoryName(IProductService productService)
    {
        Console.WriteLine();
        Console.WriteLine("========== FILTER PRODUCTS BY CATEGORY ==========");

        Console.Write("Enter category name: ");
        string? categoryName = Console.ReadLine();

        try
        {
            List<Product> products =
                productService.FilterProductsByCategoryName(categoryName!);

            if (products.Count == 0)
            {
                Console.WriteLine();
                Console.WriteLine("No products found for this category.");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Filtered products:");
                Console.WriteLine();

                foreach (Product product in products)
                {
                    Console.WriteLine(
                        $"ID: {product.Id} | " +
                        $"Name: {product.Name} | " +
                        $"Count: {product.Count} | " +
                        $"Price: {product.Price} | " +
                        $"Category: {product.Category.Name} | " +
                        $"Created Date: {product.CreatedDate}");
                }
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine();
            Console.WriteLine($"Error: {exception.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to return to menu...");
        Console.ReadKey();
    }

    public void SortProductsByPrice(IProductService productService)
    {
        Console.WriteLine();
        Console.WriteLine("========== SORT PRODUCTS BY PRICE ==========");

        try
        {
            List<Product> products = productService.SortProductsByPrice();

            if (products.Count == 0)
            {
                Console.WriteLine();
                Console.WriteLine("No products available to sort.");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Products sorted by price (lowest to highest):");
                Console.WriteLine();

                foreach (Product product in products)
                {
                    Console.WriteLine(
                        $"ID: {product.Id} | " +
                        $"Name: {product.Name} | " +
                        $"Count: {product.Count} | " +
                        $"Price: {product.Price} | " +
                        $"Category: {product.Category.Name} | " +
                        $"Created Date: {product.CreatedDate}");
                }
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine();
            Console.WriteLine($"Error: {exception.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to return to menu...");
        Console.ReadKey();
    }

    public void GetAllProducts(IProductService productService)
    {
        Console.WriteLine();
        Console.WriteLine("========== ALL PRODUCTS ==========");

        try
        {
            List<Product> products = productService.GetAllProducts();

            if (products.Count == 0)
            {
                Console.WriteLine();
                Console.WriteLine("No products available.");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Product list:");
                Console.WriteLine();

                foreach (Product product in products)
                {
                    Console.WriteLine(
                        $"ID: {product.Id} | " +
                        $"Name: {product.Name} | " +
                        $"Count: {product.Count} | " +
                        $"Price: {product.Price} | " +
                        $"Category: {product.Category.Name} | " +
                        $"Created Date: {product.CreatedDate}");
                }
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine();
            Console.WriteLine($"Error: {exception.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to return to menu...");
        Console.ReadKey();
    }
}