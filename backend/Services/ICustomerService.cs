using backend.Models;
using backend.DTO;

public interface ICustomerService
{
    IEnumerable<Customer> GetAllCustomers();
    Customer? GetCustomerById(int id);
    Customer CreateCustomer(CreateCustomerDTO customer);
    bool UpdateCustomer(int id, UpdateCustomerDTO updatedCustomer);
    bool DeleteCustomer(int id);
}