using Domain.Entities;

namespace Service.IRepositories;

public interface IBaseRepository<T> where T : BaseEntity
{
    void Add(T Entity);

    void Update(T Entity);

    void Delete(T Entity);

    T? GetById(int id);

    List<T> GetAll();
}