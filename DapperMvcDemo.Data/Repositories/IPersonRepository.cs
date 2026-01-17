using DapperMvcDemo.Data.Models;

namespace DapperMvcDemo.Data.Repositories
{
    public interface IPersonRepository
    {
        Task<IEnumerable<Person>> GetAllAsync();
        Task<Person?> GetByIdAsync(int id);
        Task<int> CreateAsync(Person person);
        Task<int> UpdateAsync(Person person);
        Task<int> DeleteAsync(int id);
    }
}



