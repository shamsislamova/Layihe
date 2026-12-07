namespace Domain.Entities;

public abstract class BaseEntity
{
    public int Id { get; set; }

    public DateTime CreatedDate { get; private set; }

    protected BaseEntity()
    {
        CreatedDate = DateTime.Now;
    }
}