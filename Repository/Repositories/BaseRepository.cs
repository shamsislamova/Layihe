using Domain.Entities;
using Repository.Data;
using Service.IRepositories;

namespace Repository.Repositories;

public abstract class BaseRepository<T> : IBaseRepository<T>
    where T : BaseEntity
{
    protected readonly AppDbContext _context;

    protected abstract List<T> Entities { get; }

    protected abstract int GenerateId();

    protected BaseRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Add(T entity)
    {
        entity.Id = GenerateId();
        Entities.Add(entity);
    }

    public void Update(T entity)
    {
        int index = -1;

        for (int i = 0; i < Entities.Count; i++)
        {
            if (Entities[i].Id == entity.Id)
            {
                index = i;
                break;
            }
        }

        if (index == -1)
        {
            throw new KeyNotFoundException(
                $"Entity with ID {entity.Id} was not found.");
        }

        Entities[index] = entity;
    }

    public void Delete(T entity)
    {
        Entities.Remove(entity);
    }

    public T? GetById(int id)
    {
        foreach (T entity in Entities)
        {
            if (entity.Id == id)
            {
                return entity;
            }
        }

        return null;
    }

    public List<T> GetAll()
    {
        return Entities.ToList();
    }
}
