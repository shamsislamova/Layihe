
using Domain.Entities;
using Repository.Data;

namespace Repository.Repositories;

public class CategoryRepository : BaseRepository<Category>
{
    public CategoryRepository(AppDbContext context)
        : base(context)
    {
    }

    protected override List<Category> Entities
    {
        get
        {
            return _context.Categories;
        }
    }

    protected override int GenerateId()
    {
        return _context.GenerateCategoryId();
    }
}
