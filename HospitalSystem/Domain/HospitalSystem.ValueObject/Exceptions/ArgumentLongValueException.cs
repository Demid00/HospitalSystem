// ArgumentLongValueException.cs
namespace Hospital.Domain.ValueObjects.Exceptions;

public class ArgumentLongValueException(string paramName, string value, int maxLength)
    : FormatException($"У параметра \"{paramName}\" длина '{value}' ({value.Length}) больше максимально допустимой длины {maxLength}.");