using Hospital.Domain.Base;
using Hospital.Domain.Enums;
using Hospital.Domain.Exceptions;
using Hospital.Domain.ValueObjects;

namespace Hospital.Domain.Entities;

public class Appointment : Entity<Guid>
{
    public Guid PatientId { get; private set; }
    public Guid DoctorId { get; private set; }
    public Guid SlotId { get; private set; }
    public AppointmentDateTime TimeSlot { get; private set; }
    public AppointmentStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public DateTime? CancelledAt { get; private set; }
    public CancellationReason? CancellationReason { get; private set; }

    private Appointment() { } // для EF

    public Appointment(Guid id, Guid patientId, Guid doctorId, Guid slotId,
                       AppointmentDateTime timeSlot, DateTime createdAt)
        : base(id)
    {
        if (patientId == Guid.Empty) throw new ArgumentNullValueException(nameof(patientId));
        if (doctorId == Guid.Empty) throw new ArgumentNullValueException(nameof(doctorId));
        if (slotId == Guid.Empty) throw new ArgumentNullValueException(nameof(slotId));

        PatientId = patientId;
        DoctorId = doctorId;
        SlotId = slotId;
        TimeSlot = timeSlot ?? throw new ArgumentNullValueException(nameof(timeSlot));
        CreatedAt = createdAt;
        Status = AppointmentStatus.Booked;
    }

    public void Cancel(CancellationReason? reason, DateTime cancelledAt)
    {
        if (Status != AppointmentStatus.Booked)
            throw new AppointmentCannotBeCancelledException(this);

        if (cancelledAt >= TimeSlot.Value)
            throw new AppointmentCannotBeCancelledException(this,
                "Cannot cancel after the appointment has started.");

        Status = AppointmentStatus.Cancelled;
        CancelledAt = cancelledAt;
        CancellationReason = reason;
    }

    public void Complete(DateTime completedAt)
    {
        if (Status != AppointmentStatus.Booked)
            throw new AppointmentCannotBeCompletedException(this);

        if (completedAt < TimeSlot.Value)
            throw new AppointmentCannotBeCompletedException(this,
                "Cannot complete before the appointment has started.");

        Status = AppointmentStatus.Completed;
        CompletedAt = completedAt;
    }
}