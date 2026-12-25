// DescriptionValidator.cs — отдельный файл
using Hospital.Domain.ValueObjects.Base;
using Hospital.Domain.ValueObjects.Exceptions;

namespace Hospital.Domain.ValueObjects.Validators;

public class DescriptionValidator : IValidator<string?>
{
    public static int MaxLength => 1000;

    public void Validate(string? value)
    {
        if (value is null) return;
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentNullOrWhiteSpaceException(nameof(value));
        if (value.Length > MaxLength)
            throw new ArgumentLongValueException(nameof(value), value, MaxLength);
    }
}