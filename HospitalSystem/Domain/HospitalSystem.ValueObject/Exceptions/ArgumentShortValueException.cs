// ArgumentShortValueException.cs
namespace Hospital.Domain.ValueObjects.Exceptions;

public class ArgumentShortValueException(string paramName, string value, int minLength)
    : FormatException($"У параметра \"{paramName}\" длина '{value}' ({value.Length}) меньше минимально допустимой длины {minLength}.");