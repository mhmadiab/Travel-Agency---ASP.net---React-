using System.ComponentModel.DataAnnotations;
namespace backend.DTO;


public class UpdateCustomerDTO : IValidatableObject
{
    [Required(ErrorMessage = "FullName is required.")]
    [MaxLength(150, ErrorMessage = "FullName cannot exceed 150 characters.")]
    public required string FullName { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    [RegularExpression(@"^\+?[0-9]+$", ErrorMessage = "Phone number must contain only digits and an optional leading + sign.")]
    public string? PhoneNumber { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if(string.IsNullOrWhiteSpace(Email)  && string.IsNullOrWhiteSpace(PhoneNumber))
        {
            yield return new ValidationResult("At least one contact method is required.", new[] { nameof(Email), nameof(PhoneNumber) });
        }
    }
}