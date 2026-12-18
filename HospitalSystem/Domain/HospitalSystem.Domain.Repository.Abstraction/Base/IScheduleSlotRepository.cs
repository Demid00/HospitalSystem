using Hospital.Domain.Entities;
using Hospital.Domain.Repositories;

public interface IScheduleSlotRepository : IRepository<ScheduleSlot, Guid>
{
    Task<IReadOnlyList<ScheduleSlot>> GetByDoctorAsync(Guid doctorId, CancellationToken ct);
    Task<IReadOnlyList<ScheduleSlot>> GetAvailableByDoctorInRangeAsync(Guid doctorId, DateTime from, DateTime to, CancellationToken ct);
    Task<ScheduleSlot?> GetByDoctorAndTimeAsync(Guid doctorId, DateTime time, CancellationToken ct);
}