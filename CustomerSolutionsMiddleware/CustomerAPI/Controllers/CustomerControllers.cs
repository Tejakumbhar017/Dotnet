using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using CustomerAPI.Entities;
using CustomerAPI.Repositories;
using CustomerAPI.Services;
namespace CustomerAPI.Controllers;


[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private ICustomerServices _services;
    public CustomersController(ICustomerServices svc)
    {
        _services=svc;
    }

    [HttpGet]
    public async Task<List<Customer>> GetAll(CancellationToken cancellationToken)
    {
        List<Customer> customers = new List<Customer>();
        
        customers= await this._services.GetAllAsync(cancellationToken); 
        Console.WriteLine("Customers Count =" + customers.Count);
        return customers; 
    }

    [HttpGet("{id}")]
    public async Task <ActionResult<Customer>> GetById(int id,CancellationToken cancellationToken)
        {
        
            Customer customer = await _services.GetByIdAsync(id,cancellationToken);
            
                if (customer == null)
                {
                    return NotFound("Customer not found");
                }

                if(customer.Id <= 0)
                {
                    throw new ArgumentException("Customer Id must be greater than zero");
                }
            return Ok(customer);
        }
    [HttpPost]
    public async Task<ActionResult<Customer>> Add(Customer customer,CancellationToken cancellationToken)
    {
        
      if(customer == null)
        {
            throw new ArgumentException("Customer can not be null ");

        }
      await this._services.CreateAsync (customer,cancellationToken);
      return customer;

    
    }

     [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Customer customer,CancellationToken cancellationToken)
    {
        if (id != customer.Id)
        {
            return BadRequest("Customer ID mismatch");
        }

        
        bool result = await _services.UpdateAsync(id,customer,cancellationToken);

        if (!result)
        {
            return NotFound("Customer not found");
        }

        return Ok("Customer updated successfully");
    }

    // DELETE: api/customers/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id,CancellationToken cancellationToken)
    {
    

        bool result =await  _services.DeleteAsync(id,cancellationToken);

        if (!result)
        {
            return NotFound("Customer not found");
        }

        return Ok("Customer deleted successfully");
    }

}