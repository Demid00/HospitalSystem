// EmailValidator.cs
using System.Net.Mail;
using Hospital.Domain.ValueObjects.Base;
using Hospital.Domain.ValueObjects.Exceptions;

namespace Hospital.Domain.ValueObjects.Validators;

public class EmailValidator : IValidator<string>
{
    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentNullOrWhiteSpaceException(nameof(value));

        if (!MailAddress.TryCreate(value, out var addr) || addr.Address != value)
            throw new InvalidEmailFormatException(value);
    }
}