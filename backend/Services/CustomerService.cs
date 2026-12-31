using backend.Models;
using backend.DTO;
// using backend.Services;
class CustomerService : ICustomerService
{

    private readonly List<Customer> _customers = [

        new Customer { Id = 1, FullName = "John Doe", Email = "", PhoneNumber = "123-456-7890" },
        new Customer { Id = 2, FullName = "Jane Smith"},
        new Customer { Id = 3, FullName = "Alice Johnson", Email = ""},
    ];
    public Customer CreateCustomer(CreateCustomerDTO customer)
    {
        var newCustomer = new Customer
        {
            Id = _customers.Any()? _customers.Max(c => c.Id) + 1: 1,
            FullName = customer.FullName,
            Email = customer.Email,
            PhoneNumber = customer.PhoneNumber
        };

        _customers.Add(newCustomer);

        return newCustomer;
    }

    public bool DeleteCustomer(int id)
    {
         var existingCustomer = GetCustomerById(id);
        if (existingCustomer == null)
        {
            return false;
        }
        existingCustomer.Delete();
        return true;
    
    }

    public IEnumerable<Customer> GetAllCustomers()
    {
        return _customers.Where(c => !c.isDeleted);
    }

    public Customer? GetCustomerById(int id)
    {
        var customer = _customers.FirstOrDefault(c => c.Id == id && !c.isDeleted);
        if (customer == null)
        {
            return null;
        }
        return customer;
    }

    public bool UpdateCustomer(int id, UpdateCustomerDTO updatedCustomer)
    {
        var existingCustomer = GetCustomerById(id);
        if (existingCustomer == null)
        {
            return false;
        }
        
        existingCustomer.FullName = updatedCustomer.FullName;
        existingCustomer.Email = updatedCustomer.Email;
        existingCustomer.PhoneNumber = updatedCustomer.PhoneNumber;
        return true;
    }
}