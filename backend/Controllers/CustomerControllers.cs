using Microsoft.AspNetCore.Mvc;
using backend.Models;
using backend.DTO;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]

public class CustomerController : ControllerBase
{

    private static readonly List<Customer> _customers = new List<Customer>
        {
        new Customer { Id = 1, FullName = "John Doe", Email = "", PhoneNumber = "123-456-7890" },
        new Customer { Id = 2, FullName = "Jane Smith"},
        new Customer { Id = 3, FullName = "Alice Johnson", Email = ""},
        };

    [HttpGet(Name = "GetCustomers")]
    public IEnumerable<Customer> Get()
    {
        return _customers.Where(c => !c.isDeleted);
    }

    [HttpGet("{id:int}", Name = "GetCustomerById")]
    //This allows our method to return both a customer object and different HTTP action results.
    public ActionResult<Customer> GetCustomerById([FromRoute] int id)
    {
        
            var customer = _customers.FirstOrDefault(c => c.Id == id && !c.isDeleted);
            
            if (customer == null)
            {
                return NotFound();
            }
            return Ok(customer);
        
    }

    [HttpPost(Name = "CreateCustomer")]
    public ActionResult<Customer> CreateCustomer([FromBody] CreateCustomerDTO customer)
    {
        var newCustomer = new Customer
        {
            Id = _customers.Any()? _customers.Max(c => c.Id) + 1: 1,
            FullName = customer.FullName,
            Email = customer.Email,
            PhoneNumber = customer.PhoneNumber
        };

        _customers.Add(newCustomer);

        return CreatedAtAction(
            nameof(GetCustomerById),
            new { id = newCustomer.Id },
            newCustomer
        );
    }

    [HttpPut("{id:int}", Name = "UpdateCustomer")]
    public IActionResult UpdateCustomer([FromRoute] int id, [FromBody] UpdateCustomerDTO updatedCustomer)
    {
        var existingCustomer = _customers.FirstOrDefault(c => c.Id == id && !c.isDeleted);
        if (existingCustomer == null)
        {
            return NotFound();
        }
        // if(existingCustomer.isDeleted)
        // {
        //     return BadRequest("Cannot update a deleted customer.");
        // }
        existingCustomer.FullName = updatedCustomer.FullName;
        existingCustomer.Email = updatedCustomer.Email;
        existingCustomer.PhoneNumber = updatedCustomer.PhoneNumber;
        return NoContent(); //204 No Content indicates that the request was successful, but there is no content to return in the response body.

        
    }

    [HttpDelete("{id:int}", Name = "DeleteCustomer")]
    public IActionResult DeleteCustomer([FromRoute] int id)
    {
        var existingCustomer = _customers.FirstOrDefault(c => c.Id == id && !c.isDeleted);
        if (existingCustomer == null)
        {
            return NotFound();
        }
        existingCustomer.Delete();
        return NoContent(); 
    }
}
