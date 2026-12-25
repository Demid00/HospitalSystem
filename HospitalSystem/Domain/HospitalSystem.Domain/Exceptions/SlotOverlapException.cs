namespace Hospital.Domain.Exceptions;

public class SlotOverlapException(Guid doctorId, DateTime start)
    : DomainException($"Doctor {doctorId} already has a slot overlapping {start:O}.");