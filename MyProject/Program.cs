using Microsoft.Extensions.DependencyInjection;
using Repository.Data;
using Repository.Repositories;
using Service.IRepositories;
using Service.IServices;
using Service.Services;
using Domain.Entities;
using MyProject.UI;

ServiceCollection services = new ServiceCollection();

services.AddSingleton<AppDbContext>();

services.AddSingleton<IBaseRepository<Category>, CategoryRepository>();
services.AddSingleton<IBaseRepository<Product>, ProductRepository>();

services.AddSingleton<ICategoryService, CategoryService>();
services.AddSingleton<IProductService, ProductService>();

using ServiceProvider serviceProvider = services.BuildServiceProvider();

ICategoryService categoryService =
    serviceProvider.GetRequiredService<ICategoryService>();

IProductService productService =
    serviceProvider.GetRequiredService<IProductService>();

Menu menu = new Menu();

bool isRunning = true;

while (isRunning)
{
    int choice = menu.ShowMenu();

    if (choice == 0)
    {
        isRunning = false;
        Console.WriteLine("Application closed.");
    }
    else if (choice == 1)
    {
        menu.CreateCategory(categoryService);
    }
    else if (choice == 2)
    {
        menu.UpdateCategory(categoryService);
    }
    else if (choice == 3)
    {
        menu.DeleteCategoryById(categoryService);
    }
    else if (choice == 4)
    {
        menu.GetCategoryById(categoryService);
    }
    else if (choice == 5)
    {
        menu.SortCategoriesByName(categoryService);
    }
    else if (choice == 6)
    {
        menu.SearchCategoriesByName(categoryService);
    }
    else if (choice == 7)
    {
        menu.GetAllCategories(categoryService);
    }
    else if (choice == 8)
    {
        menu.CreateProduct(productService);
    }
    else if (choice == 9)
    {
        menu.UpdateProduct(productService);
    }
    else if (choice == 10)
    {
        menu.DeleteProductById(productService);
    }
    else if (choice == 11)
    {
        menu.GetProductById(productService);
    }
    else if (choice == 12)
    {
        menu.SearchProductsByName(productService);
    }
    else if (choice == 13)
    {
        menu.FilterProductsByCategoryName(productService);
    }
    else if (choice == 14)
    {
        menu.SortProductsByPrice(productService);
    }
    else if (choice == 15)
    {
        menu.GetAllProducts(productService);
    }
    else
    {
        Console.WriteLine();
        Console.WriteLine("Invalid selection. Please try again.");
        Console.ReadKey();
    }
}