using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.Intarface.Reposetory
{
    public interface IGenarcReposetory<T> where T : class
    {

        Task AddAsync(T entity);
        Task<bool> UpdateAsync(T entity);
        Task DeleteAssync(T entity);
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetAsync(Guid id);
        Task<T> GetAsync(int id);

    }
}
