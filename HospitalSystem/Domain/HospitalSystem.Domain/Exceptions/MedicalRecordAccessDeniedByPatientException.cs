using Hospital.Domain.Entities;

namespace Hospital.Domain.Exceptions;

public class MedicalRecordAccessDeniedByPatientException(MedicalRecord record, Patient patient)
    : DomainException($"Patient \"{patient.Name}\" (id = {patient.Id}) cannot access medical record {record.Id}.")
{
    public MedicalRecord MedicalRecord { get; } = record;
    public Patient Patient { get; } = patient;
}