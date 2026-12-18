using Hospital.Domain.Base;
using Hospital.Domain.Exceptions;

namespace Hospital.Domain.Entities;

public class PrescribedProcedure : Entity<Guid>
{
    public Guid MedicalRecordId { get; private set; }
    public string ProcedureName { get; private set; }
    public string? Notes { get; private set; }
    public DateTime PrescribedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    public bool IsCompleted => CompletedAt.HasValue;

    private PrescribedProcedure() { } // для EF

    internal PrescribedProcedure(Guid id, Guid medicalRecordId, string procedureName,
                                 string? notes, DateTime prescribedAt)
        : base(id)
    {
        if (medicalRecordId == Guid.Empty)
            throw new ArgumentNullValueException(nameof(medicalRecordId));

        if (string.IsNullOrWhiteSpace(procedureName))
            throw new ArgumentNullValueException(nameof(procedureName));

        MedicalRecordId = medicalRecordId;
        ProcedureName = procedureName.Trim();
        Notes = notes?.Trim();
        PrescribedAt = prescribedAt;
    }

    internal void Complete(DateTime completedAt)
    {
        if (IsCompleted)
            throw new ProcedureAlreadyCompletedException(this);

        if (completedAt < PrescribedAt)
            throw new ArgumentException(
                "Completion time cannot be earlier than prescription time.",
                nameof(completedAt));

        CompletedAt = completedAt;
    }
}