namespace CustomerAPI.Services;
using CustomerAPI.Entities;
using System.Threading.Tasks;

public interface ICustomerServices
{
    Task<List<Customer>> GetAllAsync(CancellationToken cancellationToken);
    Task<Customer> GetByIdAsync(int id,CancellationToken cancellationToken);
    Task<bool> CreateAsync(Customer theCustomer,CancellationToken cancellationToken);
    Task<bool> UpdateAsync(Customer customer , int id,CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id,CancellationToken cancellationToken);
}