using Domain.Models;


namespace Repository.Repositories.Interfaces
{
    public interface  IBookRepository : IBaseRepository<Book>
    {

        Task<IEnumerable<Book>> GetAllAsync();
        Task CreateAsync(Book book);
        Task<Book> GetByIdAsync(int id);
        Task<Book> DeletedAsync();


    }
}
