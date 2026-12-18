using Hospital.Domain.Entities;

namespace Hospital.Domain.Exceptions;

public class SlotAlreadyBookedException(ScheduleSlot slot, Guid appointmentId)
    : DomainException($"Slot {slot.Id} at {slot.Slot.Value:O} is already booked by appointment {appointmentId}.")
{
    public ScheduleSlot Slot { get; } = slot;
    public Guid AppointmentId { get; } = appointmentId;
}