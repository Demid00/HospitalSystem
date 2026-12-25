// InvalidEmailFormatException.cs
namespace Hospital.Domain.ValueObjects.Exceptions;

public class InvalidEmailFormatException(string email)
    : FormatException($"Email '{email}' имеет неверный формат.");