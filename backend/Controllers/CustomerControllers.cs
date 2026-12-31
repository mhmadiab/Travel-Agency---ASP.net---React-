using Microsoft.AspNetCore.Mvc;
using backend.Models;
using backend.DTO;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]

public class CustomerController : ControllerBase
{

    private readonly ICustomerService _customerService;

    public CustomerController(ICustomerService customerService)
    {
        _customerService = customerService;
    }
    [HttpGet(Name = "GetAllCustomers")]
    public IEnumerable<Customer> Get()
    {
        return _customerService.GetAllCustomers();
    }

    [HttpGet("{id:int}", Name = "GetCustomerById")]
    //This allows our method to return both a customer object and different HTTP action results.
    public ActionResult<Customer> GetCustomerById([FromRoute] int id)
    {
        
            var customer = _customerService.GetCustomerById(id);
            
            if (customer == null)
            {
                return NotFound();
            }
            return Ok(customer);
        
    }

    [HttpPost(Name = "CreateCustomer")]
    public ActionResult<Customer> CreateCustomer([FromBody] CreateCustomerDTO customer)
    {
        var newCustomer = _customerService.CreateCustomer(customer);

        return CreatedAtAction(
            nameof(GetCustomerById),
            new { id = newCustomer.Id },
            newCustomer
        );
    }

    [HttpPut("{id:int}", Name = "UpdateCustomer")]
    public IActionResult UpdateCustomer([FromRoute] int id, [FromBody] UpdateCustomerDTO updatedCustomer)
    {
        var existingCustomer = _customerService.UpdateCustomer(id, updatedCustomer);
        if (!existingCustomer)
        {
            return NotFound();
        }
        return NoContent(); //204 No Content indicates that the request was successful, but there is no content to return in the response body.

        
    }

    [HttpDelete("{id:int}", Name = "DeleteCustomer")]
    public IActionResult DeleteCustomer([FromRoute] int id)
    {
        var existingCustomer = _customerService.DeleteCustomer(id);
        if (!existingCustomer)
        {
            return NotFound();
        }
        return NoContent(); 
    }
}
