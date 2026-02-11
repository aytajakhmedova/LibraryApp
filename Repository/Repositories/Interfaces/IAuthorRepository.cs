using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories.Interfaces
{
    public interface IAuthorRepository:IBaseRepository<Author>
    {
        Task<IEnumerable<Author>> GetAllAsync();
        Task CreateAsync(Author author);
        Task<Author> GetByIdAsync(int id);
        Task<Author> DeletedAsync();
    }
}
