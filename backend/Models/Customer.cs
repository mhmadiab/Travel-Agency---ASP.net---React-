

namespace backend.Models;

public class Customer
{
    public int Id { get; set; }
    public required string FullName { get; set; }   
    public string? Email { get; set; } 
    public string? PhoneNumber { get; set; } 

    public DateTime CreatedAt { get; } = DateTime.UtcNow;

    public DateTime? DeletedAt { get; private set; }

    public bool isDeleted => DeletedAt.HasValue;

    public void Delete()
    {
        DeletedAt ??= DateTime.UtcNow; // ?? assign the value only if DeletedAt is null
    }

    public void Restore()
    {
        DeletedAt = null;
    }
}