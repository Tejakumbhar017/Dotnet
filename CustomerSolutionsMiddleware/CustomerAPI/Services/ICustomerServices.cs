namespace CustomerAPI.Services;
using System.Threading.Tasks;
using CustomerAPI.Entities;

public interface ICustomerServices
{
    Task <List<Customer>> GetAllAsync(CancellationToken cancellationToken);
    Task <Customer> GetByIdAsync(int id ,CancellationToken  cancellationToken);
    Task<bool> CreateAsync(Customer theCustomer,CancellationToken cancellationToken);
    Task<bool> UpdateAsync(int id ,Customer customer,CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id,CancellationToken  cancellationToken);
}