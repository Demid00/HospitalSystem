using Hospital.Domain.Base;
using Hospital.Domain.Exceptions;
using Hospital.Domain.ValueObjects;

namespace Hospital.Domain.Entities;

public class ScheduleSlot : Entity<Guid>
{
    public Guid DoctorId { get; private set; }
    public AppointmentDateTime Slot { get; private set; }
    public Guid? AppointmentId { get; private set; }

    public bool IsBooked => AppointmentId.HasValue;
    public bool IsAvailable => !IsBooked;

    private ScheduleSlot() { } // для EF

    public ScheduleSlot(Guid id, Guid doctorId, AppointmentDateTime slot) : base(id)
    {
        if (doctorId == Guid.Empty)
            throw new ArgumentNullValueException(nameof(doctorId));

        DoctorId = doctorId;
        Slot = slot ?? throw new ArgumentNullValueException(nameof(slot));
    }

    internal void Book(Guid appointmentId)
    {
        if (appointmentId == Guid.Empty)
            throw new ArgumentNullValueException(nameof(appointmentId));

        if (IsBooked)
            throw new SlotAlreadyBookedException(this, AppointmentId!.Value);

        AppointmentId = appointmentId;
    }

    internal void Release()
    {
        if (!IsBooked)
            throw new SlotNotBookedException(this);

        AppointmentId = null;
    }
}