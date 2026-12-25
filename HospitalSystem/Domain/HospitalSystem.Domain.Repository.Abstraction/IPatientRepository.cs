using Hospital.Domain.Entities;
using Hospital.Domain.ValueObjects;

namespace Hospital.Domain.Repositories;

public interface IPatientRepository : IRepository<Patient, Guid>
{
    Task<Patient?> GetByEmailAsync(Email email, CancellationToken ct);
    Task<bool> ExistsByEmailAsync(Email email, CancellationToken ct);
    Task<Patient?> GetWithAppointmentsAsync(Guid patientId, CancellationToken ct);
}