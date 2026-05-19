using System.ComponentModel.DataAnnotations;

namespace ServiceContracts.Attributes;

public class MinimumDateAttribute(int minimumYear) : ValidationAttribute
{
    private readonly int _minimumYear = minimumYear;

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null) return ValidationResult.Success;

        DateTime date = (DateTime)value;

        if (date.Year < _minimumYear)
        {
            return new ValidationResult($"Year must be at least {_minimumYear}");
        }

        if (date > DateTime.Now)
        {
            return new ValidationResult("Date of birth cannot be in the future");
        }

        return ValidationResult.Success;
    }
}