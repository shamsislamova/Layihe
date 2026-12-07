
using Domain.Entities;
using Repository.Data;

namespace Repository.Repositories;

public class ProductRepository : BaseRepository<Product>
{
    public ProductRepository(AppDbContext context)
        : base(context)
    {
    }

    protected override List<Product> Entities
    {
        get
        {
            return _context.Products;
        }
    }

    protected override int GenerateId()
    {
        return _context.GenerateProductId();
    }
}
