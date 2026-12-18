using Hospital.Domain.Entities;
using Hospital.Domain.Enums;

namespace Hospital.Domain.Exceptions;

public class AppointmentCannotBeCancelledException(Appointment appointment, string? reason = null)
    : DomainException($"Appointment {appointment.Id} cannot be cancelled in status {appointment.Status}."
        + (reason is null ? "" : $" {reason}"))
{
    public Appointment Appointment { get; } = appointment;
    public AppointmentStatus Status => Appointment.Status;
}