using Hospital.Domain.Entities;

namespace Hospital.Domain.Exceptions;

public class SlotNotBookedException(ScheduleSlot slot)
    : DomainException($"Slot {slot.Id} at {slot.Slot.Value:O} is not booked.")
{
    public ScheduleSlot Slot { get; } = slot;
}