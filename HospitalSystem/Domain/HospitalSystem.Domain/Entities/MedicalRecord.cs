using Hospital.Domain.Base;
using Hospital.Domain.Exceptions;
using Hospital.Domain.ValueObjects;

namespace Hospital.Domain.Entities;

public class MedicalRecord : Entity<Guid>
{
    private readonly ICollection<PrescribedProcedure> _prescribedProcedures = new List<PrescribedProcedure>();

    public Patient Patient { get; private set; }
    public Appointment Appointment { get; private set; }
    public Complaints Complaints { get; private set; }
    public Diagnosis Diagnosis { get; private set; }
    public Treatment? Treatment { get; private set; }
    public Conclusion? Conclusion { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public IReadOnlyCollection<PrescribedProcedure> PrescribedProcedures
        => _prescribedProcedures.ToList().AsReadOnly();

    protected MedicalRecord() { } // для EF

    protected MedicalRecord(Guid id, Patient patient, Appointment appointment,
                            Complaints complaints, Diagnosis diagnosis,
                            Treatment? treatment, Conclusion? conclusion)
        : base(id)
    {
        Patient = patient ?? throw new ArgumentNullValueException(nameof(patient));
        Appointment = appointment ?? throw new ArgumentNullValueException(nameof(appointment));
        Complaints = complaints ?? throw new ArgumentNullValueException(nameof(complaints));
        Diagnosis = diagnosis ?? throw new ArgumentNullValueException(nameof(diagnosis));
        Treatment = treatment;
        Conclusion = conclusion;
        CreatedAt = DateTime.UtcNow;
    }

    public MedicalRecord(Patient patient, Appointment appointment,
                         Complaints complaints, Diagnosis diagnosis,
                         Treatment? treatment, Conclusion? conclusion)
        : this(Guid.NewGuid(), patient, appointment, complaints, diagnosis, treatment, conclusion)
    {
    }

    internal void UpdateDiagnosis(Diagnosis diagnosis)
    {
        Diagnosis = diagnosis ?? throw new ArgumentNullValueException(nameof(diagnosis));
        UpdatedAt = DateTime.UtcNow;
    }

    internal void UpdateTreatment(Treatment? treatment)
    {
        Treatment = treatment;
        UpdatedAt = DateTime.UtcNow;
    }

    internal void UpdateConclusion(Conclusion? conclusion)
    {
        Conclusion = conclusion;
        UpdatedAt = DateTime.UtcNow;
    }

    internal PrescribedProcedure AddPrescribedProcedure(string procedureName, string? notes)
    {
        var procedure = new PrescribedProcedure(Guid.NewGuid(), this, procedureName, notes);
        _prescribedProcedures.Add(procedure);
        UpdatedAt = DateTime.UtcNow;
        return procedure;
    }

    internal void CompleteProcedure(PrescribedProcedure procedure)
    {
        if (!_prescribedProcedures.Contains(procedure))
            throw new ProcedureNotFoundException(this, procedure);

        procedure.Complete(DateTime.UtcNow);
        UpdatedAt = DateTime.UtcNow;
    }
}