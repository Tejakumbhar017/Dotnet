namespace CustomerAPI.Repositories;
using System.Threading.Tasks;
using CustomerAPI.Entities;
//using CustomerAPI.Helpers;
 
public interface ICustomerRepository
{
    Task <List<Customer>> GetAllAsync(CancellationToken cancellationToken);
    Task<Customer> GetByIdAsync(int id,CancellationToken cancellationToken);
    Task<bool> CreateAsync(Customer theCustomer,CancellationToken cancellationToken);
    Task<bool> UpdateAsync(int id,Customer customerToUpdate,CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id,CancellationToken cancellationToken); 
}