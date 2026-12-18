using Hospital.Domain.Entities;

namespace Hospital.Domain.Exceptions;

public class SlotInPastException(ScheduleSlot slot, DateTime now)
    : DomainException($"Slot {slot.Id} at {slot.Slot.Value:O} is in the past (now = {now:O}).")
{
    public ScheduleSlot Slot { get; } = slot;
    public DateTime Now { get; } = now;
}