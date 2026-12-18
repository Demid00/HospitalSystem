using Hospital.Domain.Entities;

namespace Hospital.Domain.Exceptions;

public class ProcedureAlreadyCompletedException(PrescribedProcedure procedure)
    : DomainException($"Procedure {procedure.Id} \"{procedure.ProcedureName}\" was already completed at {procedure.CompletedAt:O}.")
{
    public PrescribedProcedure Procedure { get; } = procedure;
}