// InvalidAppointmentDateTimeException.cs
namespace Hospital.Domain.ValueObjects.Exceptions;

public class InvalidAppointmentDateTimeException(string message)
    : FormatException(message);