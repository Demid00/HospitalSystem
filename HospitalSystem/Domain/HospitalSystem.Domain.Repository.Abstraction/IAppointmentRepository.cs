using Hospital.Domain.Entities;

namespace Hospital.Domain.Repositories;

public interface IAppointmentRepository : IRepository<Appointment, Guid>
{
    Task<IReadOnlyList<Appointment>> GetByDoctorAsync(Guid doctorId, CancellationToken ct);
    Task<IReadOnlyList<Appointment>> GetByDoctorInRangeAsync(Guid doctorId, DateTime from, DateTime to, CancellationToken ct);
    Task<IReadOnlyList<Appointment>> GetFutureByDoctorAsync(Guid doctorId, DateTime now, CancellationToken ct);
    Task<IReadOnlyList<Appointment>> GetByPatientAsync(Guid patientId, CancellationToken ct);
    Task<Appointment?> GetBySlotAsync(Guid slotId, CancellationToken ct);
    Task<bool> HasCompletedAppointmentAsync(Guid doctorId, Guid patientId, CancellationToken ct);
}