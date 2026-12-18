using Hospital.Domain.Entities;

namespace Hospital.Domain.Exceptions;

public class AppointmentAccessDeniedException(Appointment appointment, Patient patient)
    : DomainException($"Patient \"{patient.Name}\" (id = {patient.Id}) cannot access appointment {appointment.Id}.")
{
    public Appointment Appointment { get; } = appointment;
    public Patient Patient { get; } = patient;
}