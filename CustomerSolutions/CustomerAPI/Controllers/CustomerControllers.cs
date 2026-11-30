using Microsoft.AspNetCore.Mvc;
using CustomerAPI.Entities;
using CustomerAPI.Repositories;
using CustomerAPI.Services;
using System.Threading.Tasks;
namespace CustomerAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private ICustomerServices _service;

     public CustomersController(ICustomerServices svc)
    {
        this._service=svc;
    }

    [HttpGet]
    public async Task<List<Customer>> GetAll(CancellationToken cancellationToken)
    {
        List<Customer> customers = new List<Customer>();
    
        customers = await this._service.GetAllAsync( cancellationToken);
        return customers;
    }

    [HttpGet("{id}")]
        public async Task<ActionResult<Customer>> GetById(int id,CancellationToken cancellationToken)
        {

            Customer customer = await _service.GetByIdAsync(id, cancellationToken);

            if (customer == null)
            {
                return NotFound("Customer not found");
            }

            return Ok(customer);
        }
    [HttpPost]
    public async Task<ActionResult<Customer>> Add(Customer customer,CancellationToken cancellationToken)
    {
       

        await this._service.CreateAsync(customer, cancellationToken);

        return customer;
    }

     [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Customer customer,CancellationToken cancellationToken)
    {
        if (id != customer.Id)
        {
            return BadRequest("Customer ID mismatch");
        }

        bool result = await _service.UpdateAsync(customer , id, cancellationToken);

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
        

        bool result = await _service.DeleteAsync(id, cancellationToken);

        if (!result)
        {
            return NotFound("Customer not found");
        }

        return Ok("Customer deleted successfully");
    }

}
