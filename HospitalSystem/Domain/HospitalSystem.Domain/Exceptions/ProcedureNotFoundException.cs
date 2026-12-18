using Hospital.Domain.Entities;

namespace Hospital.Domain.Exceptions;

public class ProcedureNotFoundException(MedicalRecord record, Guid procedureId)
    : DomainException($"Procedure {procedureId} not found in medical record {record.Id}.")
{
    public MedicalRecord MedicalRecord { get; } = record;
    public Guid ProcedureId { get; } = procedureId;
}