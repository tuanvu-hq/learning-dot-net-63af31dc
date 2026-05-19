using System.ComponentModel.DataAnnotations;
using Entities;
using ServiceContracts.Attributes;
using ServiceContracts.Enums;

namespace ServiceContracts.DTO;

public class PersonAddRequest
{
    [Required(ErrorMessage = "Person name cannot be blank")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Person name should be between 2 and 100 characters")]
    [RegularExpression("^[a-zA-Z ]*$", ErrorMessage = "Person name should contain only alphabets")]
    public string? PersonName { get; set; }

    [Required(ErrorMessage = "Email cannot be blank")]
    [EmailAddress(ErrorMessage = "Email has to be in valid format")]
    [DataType(DataType.EmailAddress)]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Date of Birth is required")]
    [DataType(DataType.Date)]
    [MinimumDate(1900, ErrorMessage = "Date of birth must be between 1900 and today")]
    public DateTime? DateOfBirth { get; set; }

    [Required(ErrorMessage = "Please select a gender")]
    public GenderOptions? Gender { get; set; }

    [Required(ErrorMessage = "Please select a country")]
    public Guid? CountryID { get; set; }

    [StringLength(200, ErrorMessage = "Address is too long")]
    [DataType(DataType.MultilineText)]
    public string? Address { get; set; }

    public bool ReceiveNewsLetters { get; set; }

    public Person ToPerson()
    {
        return new Person()
        {
            PersonID = Guid.NewGuid(),
            PersonName = PersonName,
            Email = Email,
            DateOfBirth = DateOfBirth,
            Gender = Gender.ToString(),
            CountryID = CountryID,
            Address = Address,
            ReceiveNewsLetters = ReceiveNewsLetters
        };
    }
}