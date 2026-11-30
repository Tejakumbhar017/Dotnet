namespace CustomerAPI.Services;
using System.Threading.Tasks;
using CustomerAPI.Entities;
using CustomerAPI.Repositories;


public class CustomerServices : ICustomerServices
{
    private ICustomerRepository _repository;

    public CustomerServices(ICustomerRepository repo)
    {
        this._repository = repo;
    }

    public async Task<List<Customer>> GetAllAsync(CancellationToken cancellationToken)
    {
        List<Customer> customer = new List<Customer>();
        customer =await _repository.GetAllAsync( cancellationToken);
        return customer;
    }

    public async Task<Customer> GetByIdAsync(int id,CancellationToken cancellationToken)
    {
        Customer customer = new Customer();
        customer = await this._repository.GetByIdAsync(id, cancellationToken);
        return customer;
    }

    public async Task<bool> CreateAsync(Customer customer,CancellationToken cancellationToken)
    {
        bool status = await this._repository.CreateAsync(customer, cancellationToken);
        return false;
    }

    public async Task<bool> UpdateAsync(Customer theCustomer, int id,CancellationToken cancellationToken)
    {
        if (id != theCustomer.Id)
        {
            return false;
        }
        bool status= await this._repository.UpdateAsync(theCustomer , id, cancellationToken);
        return status;
    }
    public async Task<bool> DeleteAsync(int id,CancellationToken cancellationToken)
    {

        return await this._repository.DeleteAsync(id, cancellationToken);
    }

}