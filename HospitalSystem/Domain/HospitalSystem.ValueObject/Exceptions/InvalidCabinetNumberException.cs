// InvalidCabinetNumberException.cs
namespace Hospital.Domain.ValueObjects.Exceptions;

public class InvalidCabinetNumberException(int value)
    : FormatException($"Номер кабинета {value} вне диапазона (1–999).");