namespace CustomerAPI.Repositories;
using System .Threading .Tasks;
using CustomerAPI.Repositories;
using CustomerAPI.Entities;
using CustomerAPI.Helpers;


public class CustomerRepository : ICustomerRepository
{
    private readonly string filePath =@"E:\TAP\dotnet\CustomerSolutions\CustomerAPI\Data\Customer.json";

    public async Task <List<Customer>> GetAllAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine("get all method invoked");
        return await PersistManager.LoadAsync(filePath,cancellationToken);
        
        
    }
      public async Task<Customer> GetByIdAsync(int id,CancellationToken cancellationToken)
    {
        List<Customer> allCustomers = await GetAllAsync (cancellationToken);
        Customer theCustomer = null;

        for (int i = 0; i < allCustomers.Count; i++)
        {
            if (allCustomers[i].Id == id)
            {
                theCustomer = allCustomers[i];
                return theCustomer;
            }
        }
        return theCustomer;
    }
        public async Task<bool> CreateAsync(Customer theCustomer,CancellationToken cancellationToken)
    {
        bool status = false;
        List<Customer> allCustomers =await GetAllAsync(cancellationToken);
        allCustomers.Add(theCustomer);
        return await PersistManager.DumpAsync(filePath, allCustomers,cancellationToken);
       
    }

    
    public async Task<bool> UpdateAsync(int id ,Customer customerToUpdate,CancellationToken cancellationToken)
    {
        bool status = false;

        List<Customer> allCustomers =await GetAllAsync(cancellationToken);

        for (int i = 0; i < allCustomers.Count; i++)
        {
            if (allCustomers[i].Id == customerToUpdate.Id)
            {
                allCustomers[i] = customerToUpdate;

             status =await  PersistManager.DumpAsync(filePath, allCustomers,cancellationToken);

                
                break;
            }
        }

    return status;
    }
   
   public async Task <bool> DeleteAsync(int id,CancellationToken cancellationToken)
    {
        bool status = false;
        List<Customer> allCustomers =await GetAllAsync(cancellationToken);
        Customer customer = await GetByIdAsync(id,cancellationToken);

        if (customer != null)
        {
            allCustomers.RemoveAll(c => c.Id == id);
        status=await  PersistManager.DumpAsync(filePath, allCustomers,cancellationToken);
            
        }
        return status;
    }

}