using System.ComponentModel.DataAnnotations;

namespace SchollLibraryMini.Web.Validation;

[AttributeUsage(AttributeTargets.Property)]
public class ValidPlayerRangeAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var minPlayersProperty = validationContext.ObjectType.GetProperty("MinPlayers");
        if (minPlayersProperty == null || value == null)
        {
            return ValidationResult.Success;
        }

        var minPlayers = (int)minPlayersProperty.GetValue(validationContext.ObjectInstance)!;
        var maxPlayers = (int)value;

        if (maxPlayers < minPlayers)
        {
            return new ValidationResult("Максималният брой играчи не може да е по-малък от минималния.");
        }

        return ValidationResult.Success;
    }
}
