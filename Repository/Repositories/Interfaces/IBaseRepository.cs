using Domain.Models;


namespace Repository.Repositories.Interfaces
{
    public interface IBaseRepository<T> where T:BaseEntity
    {
        Task<T> GetAll();
        Task Create(T entiy);
        Task Deleted(T entity);
        T GetById(int id);
    }
}
