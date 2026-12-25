using Hospital.Domain.Entities;

namespace Hospital.Domain.Exceptions;

public class MedicalRecordAccessDeniedByDoctorException(MedicalRecord record, Doctor doctor)
    : DomainException($"Doctor \"{doctor.Name}\" (id = {doctor.Id}) cannot access medical record {record.Id} of patient {record.PatientId}.")
{
    public MedicalRecord MedicalRecord { get; } = record;
    public Doctor Doctor { get; } = doctor;
}