using Hospital.Domain.Entities;

namespace Hospital.Domain.Exceptions;

public class DoctorIsInactiveException(Doctor doctor)
    : DomainException($"Doctor \"{doctor.Name}\" (id = {doctor.Id}) is inactive.")
{
    public Doctor Doctor { get; } = doctor;
}