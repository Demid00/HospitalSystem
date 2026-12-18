using Hospital.Domain.Entities;

namespace Hospital.Domain.Repositories;

public interface IMedicalRecordRepository : IRepository<MedicalRecord, Guid>
{
    Task<MedicalRecord?> GetByAppointmentIdAsync(Guid appointmentId, CancellationToken ct);
    Task<MedicalRecord?> GetWithProceduresAsync(Guid recordId, CancellationToken ct);
    Task<IReadOnlyList<MedicalRecord>> GetByPatientAsync(Guid patientId, CancellationToken ct);
}