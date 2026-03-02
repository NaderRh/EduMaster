using Core.Repository;
 
using Microsoft.EntityFrameworkCore;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Specefications;
using Repository.Specefication;


namespace RepositoryProject.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly EduMasterDbContext _dbContext;

        public GenericRepository(EduMasterDbContext dbContext)
        {
           _dbContext = dbContext;
        }
        public async Task AddAsync(T entity)
        {
             await _dbContext.Set<T>().AddAsync(entity);
        }

        public async Task<int> CountAsync(ISpecefications<T> Spec)=>
        
          await ApplySpecefication(Spec).CountAsync();


        public void Delete(T entity)
        {
            
            _dbContext.Set<T>().Attach(entity);
            
            _dbContext.Set<T>().Remove(entity);
        }

        public async Task<T> FristOrDefaultAsync(ISpecefications<T> Spec)
        {
            return await ApplySpecefication(Spec).FirstAsync();
        }

        public Task<IEnumerable<T>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<T>> GetAllWithSpecAsync(ISpecefications<T> Spec)
        {
            return await ApplySpecefication(Spec).ToListAsync();
        }

        public async Task<T> GetByIdAsync(object id)
        {
            return await _dbContext.Set<T>().FindAsync(id);
        }

        public async Task<T> GetByIdWithSpecAsync(ISpecefications<T> Spec)
        {
            return await ApplySpecefication(Spec).FirstOrDefaultAsync();
        }

         

        public void Update(T entity)
        {
            
            _dbContext.Set<T>().Attach(entity);
            
            _dbContext.Entry(entity).State = EntityState.Modified;
        }
        private IQueryable<T> ApplySpecefication(ISpecefications<T> Spec)
        {
            return SpeceficationEvaluator<T>.GetQuery(_dbContext.Set<T>(), Spec);
        }

        
    }
}
