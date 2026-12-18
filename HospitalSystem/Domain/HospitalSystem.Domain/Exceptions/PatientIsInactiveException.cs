using Hospital.Domain.Entities;

namespace Hospital.Domain.Exceptions;

public class PatientIsInactiveException(Patient patient)
    : DomainException($"Patient \"{patient.Name}\" (id = {patient.Id}) is inactive.")
{
    public Patient Patient { get; } = patient;
}