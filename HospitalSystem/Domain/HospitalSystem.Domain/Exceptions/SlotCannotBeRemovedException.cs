using Hospital.Domain.Entities;

namespace Hospital.Domain.Exceptions;

public class SlotCannotBeRemovedException(ScheduleSlot slot, string reason)
    : DomainException($"Slot {slot.Id} cannot be removed: {reason}")
{
    public ScheduleSlot Slot { get; } = slot;
    public string Reason { get; } = reason;
}