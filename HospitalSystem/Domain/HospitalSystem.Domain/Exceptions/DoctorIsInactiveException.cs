namespace Hospital.Domain.Exceptions;

public class DoctorIsInactiveException(Guid doctorId)
    : DomainException($"Doctor {doctorId} is inactive.");