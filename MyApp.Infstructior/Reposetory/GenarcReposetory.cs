using Hotel.Application.Intarface.Reposetory;
using Hotel.Infstructior.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Infstructior.Reposetory
{
    public class GenarcReposetory<T> : IGenarcReposetory<T> where T : class
    {
        protected readonly ApplicationDBContext _context;
        protected readonly DbSet<T> _dbSet;
        public GenarcReposetory(ApplicationDBContext context)
        {
            _context = context;
            _dbSet=context.Set<T>();
        }

        public async Task AddAsync(T entity)
        => await _dbSet.AddAsync(entity);
        


        public async Task DeleteAssync(T entity)
        {
            _dbSet.Remove(entity);
        }


        public async Task<IEnumerable<T>> GetAllAsync()
        {
           var Emploees= await _dbSet.AsNoTracking().ToListAsync();
            return Emploees;
        }

        public async Task<T> GetAsync(Guid id)
        {
            var Employees=  await _dbSet.FindAsync(id);
            if(Employees == null)return null;
            return Employees;
        }

        public async Task<T> GetAsync(int id)
        {
            var Employees = await _dbSet.FindAsync(id);
            if (Employees == null) return null;
            return Employees;
        }

        public async Task<bool> UpdateAsync(T entity)
        {
            var Employee = _dbSet.Update(entity);
            if (Employee != null)
            {
                return true;
            }
            return false;
        } 
    }
}
