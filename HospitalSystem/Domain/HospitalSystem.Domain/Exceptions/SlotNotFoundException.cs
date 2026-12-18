namespace Hospital.Domain.Exceptions;

public class SlotNotFoundException(Guid slotId)
    : DomainException($"Slot {slotId} not found.")
{
    public Guid SlotId { get; } = slotId;
}