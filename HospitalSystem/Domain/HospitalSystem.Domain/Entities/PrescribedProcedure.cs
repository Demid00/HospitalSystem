using Hospital.Domain.Base;
using Hospital.Domain.Exceptions;
using HospitalSystem.Domain.ValueObjects.Exceptions;

namespace Hospital.Domain.Entities;

public class PrescribedProcedure : Entity<Guid>
{
    public MedicalRecord MedicalRecord { get; private set; }
    public string ProcedureName { get; private set; }
    public string? Notes { get; private set; }
    public DateTime PrescribedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    public bool IsCompleted => CompletedAt.HasValue;

    protected PrescribedProcedure() { } // для EF

    internal PrescribedProcedure(Guid id, MedicalRecord medicalRecord,
                                 string procedureName, string? notes)
        : base(id)
    {
        MedicalRecord = medicalRecord ?? throw new ArgumentNullValueException(nameof(medicalRecord));

        if (string.IsNullOrWhiteSpace(procedureName))
            throw new ArgumentNullOrWhiteSpaceException(nameof(procedureName));

        ProcedureName = procedureName.Trim();
        Notes = notes?.Trim();
        PrescribedAt = DateTime.UtcNow;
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