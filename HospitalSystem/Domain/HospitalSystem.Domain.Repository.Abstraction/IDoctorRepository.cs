using Hospital.Domain.Entities;
using Hospital.Domain.ValueObjects;

namespace Hospital.Domain.Repositories;

public interface IDoctorRepository : IRepository<Doctor, Guid>
{
    Task<Doctor?> GetByEmailAsync(Email email, CancellationToken ct);
    Task<bool> ExistsByEmailAsync(Email email, CancellationToken ct);
    Task<Doctor?> GetWithScheduleAsync(Guid doctorId, CancellationToken ct);
    Task<IReadOnlyList<Doctor>> GetActiveDoctorsAsync(CancellationToken ct);
    Task<IReadOnlyList<Doctor>> GetBySpecializationAsync(Specialization specialization, CancellationToken ct);
}