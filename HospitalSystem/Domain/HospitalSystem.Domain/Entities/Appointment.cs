using Hospital.Domain.Base;
using Hospital.Domain.Enums;
using Hospital.Domain.Exceptions;
using Hospital.Domain.ValueObjects;

namespace Hospital.Domain.Entities;

public class Appointment : Entity<Guid>
{
    public Patient Patient { get; private set; }
    public Doctor Doctor { get; private set; }
    public ScheduleSlot Slot { get; private set; }
    public AppointmentDateTime TimeSlot { get; private set; }
    public AppointmentStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public DateTime? CancelledAt { get; private set; }
    public CancellationReason? CancellationReason { get; private set; }

    protected Appointment() { } // для EF

    internal Appointment(Guid id, Patient patient, Doctor doctor,
                         ScheduleSlot slot, DateTime createdAt)
        : base(id)
    {
        Patient = patient ?? throw new ArgumentNullValueException(nameof(patient));
        Doctor = doctor ?? throw new ArgumentNullValueException(nameof(doctor));
        Slot = slot ?? throw new ArgumentNullValueException(nameof(slot));
        TimeSlot = slot.Slot;
        CreatedAt = createdAt;
        Status = AppointmentStatus.Booked;
    }

    internal void Cancel(CancellationReason? reason, DateTime cancelledAt)
    {
        if (Status != AppointmentStatus.Booked)
            throw new AppointmentCannotBeCancelledException(this);

        if (cancelledAt >= TimeSlot.Value)
            throw new AppointmentCannotBeCancelledException(this);

        Status = AppointmentStatus.Cancelled;
        CancelledAt = cancelledAt;
        CancellationReason = reason;
    }

    internal void Complete(DateTime completedAt)
    {
        if (Status != AppointmentStatus.Booked)
            throw new AppointmentCannotBeCompletedException(this);

        if (completedAt < TimeSlot.Value)
            throw new AppointmentCannotBeCompletedException(this);

        Status = AppointmentStatus.Completed;
        CompletedAt = completedAt;
    }
}