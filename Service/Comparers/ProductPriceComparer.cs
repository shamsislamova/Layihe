using Domain.Entities;

namespace Service.Comparers;

public class ProductPriceComparer : IComparer<Product>
{
    public int Compare(Product? first, Product? second)
    {
        if (first == null && second == null)
        {
            return 0;
        }

        if (first == null)
        {
            return -1;
        }

        if (second == null)
        {
            return 1;
        }

        return first.Price.CompareTo(second.Price);
    }
}