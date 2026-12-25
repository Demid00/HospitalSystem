// AppointmentDateTimeValidator.cs
using Hospital.Domain.ValueObjects.Base;
using Hospital.Domain.ValueObjects.Exceptions;

namespace Hospital.Domain.ValueObjects.Validators;

public class AppointmentDateTimeValidator : IValidator<DateTime>
{
    public void Validate(DateTime value)
    {
        var time = TimeOnly.FromDateTime(value);
        if (time < new TimeOnly(8, 0) || time > new TimeOnly(18, 0))
            throw new InvalidAppointmentDateTimeException("Время приёма должно быть между 08:00 и 18:00.");
    }
}