// InvalidPhoneNumberFormatException.cs
namespace Hospital.Domain.ValueObjects.Exceptions;

public class InvalidPhoneNumberFormatException(string phone)
    : FormatException($"Телефон '{phone}' имеет неверный формат.");