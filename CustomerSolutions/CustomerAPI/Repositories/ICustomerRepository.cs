namespace CustomerAPI.Repositories;
using CustomerAPI.Entities;
using CustomerAPI.Helpers;
using System.Threading.Tasks;
 
public interface ICustomerRepository
{
    Task<List<Customer>> GetAllAsync(CancellationToken cancellationToken);
    Task<Customer> GetByIdAsync(int id,CancellationToken cancellationToken);
    Task<bool> CreateAsync(Customer theCustomer,CancellationToken cancellationToken);
    Task<bool> UpdateAsync(Customer customertoUpdate , int id,CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id,CancellationToken cancellationToken); 
}