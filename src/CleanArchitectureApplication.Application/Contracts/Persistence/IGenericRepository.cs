using System.Linq.Expressions;
using CleanArchitectureApplication.Domain;

namespace CleanArchitectureApplication.Application.Contracts.Persistence;

public interface IGenericRepository<T> where T: class
{
    Task<List<T>> GetAllAsync();

    Task<T> GetByIdAsync(int id);
    
    Task<T> CreateAsync(T entity);
    
    Task<T> UpdateAsync(T entity);
    
    Task<T> DeleteAsync(T entity);
}

