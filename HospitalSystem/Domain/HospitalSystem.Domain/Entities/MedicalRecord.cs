using Hospital.Domain.Base;
using Hospital.Domain.Exceptions;
using Hospital.Domain.ValueObjects;

namespace Hospital.Domain.Entities;

public class MedicalRecord : Entity<Guid>
{
    private readonly List<PrescribedProcedure> _prescribedProcedures = new();

    public Guid PatientId { get; private set; }
    public Guid AppointmentId { get; private set; }
    public Complaints Complaints { get; private set; }
    public Diagnosis Diagnosis { get; private set; }
    public Treatment? Treatment { get; private set; }
    public Conclusion? Conclusion { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public IReadOnlyCollection<PrescribedProcedure> PrescribedProcedures
        => _prescribedProcedures.AsReadOnly();

    private MedicalRecord() { } // для EF

    public MedicalRecord(Guid id, Guid patientId, Guid appointmentId,
                         Complaints complaints, Diagnosis diagnosis,
                         Treatment? treatment, Conclusion? conclusion, DateTime createdAt)
        : base(id)
    {
        if (patientId == Guid.Empty)
            throw new ArgumentNullValueException(nameof(patientId));
        if (appointmentId == Guid.Empty)
            throw new ArgumentNullValueException(nameof(appointmentId));

        PatientId = patientId;
        AppointmentId = appointmentId;
        Complaints = complaints ?? throw new ArgumentNullValueException(nameof(complaints));
        Diagnosis = diagnosis ?? throw new ArgumentNullValueException(nameof(diagnosis));
        Treatment = treatment;
        Conclusion = conclusion;
        CreatedAt = createdAt;
    }

    public void UpdateDiagnosis(Diagnosis diagnosis, DateTime now)
    {
        Diagnosis = diagnosis ?? throw new ArgumentNullValueException(nameof(diagnosis));
        UpdatedAt = now;
    }

    public void UpdateTreatment(Treatment? treatment, DateTime now)
    {
        Treatment = treatment;
        UpdatedAt = now;
    }

    public void UpdateConclusion(Conclusion? conclusion, DateTime now)
    {
        Conclusion = conclusion;
        UpdatedAt = now;
    }

    public PrescribedProcedure AddPrescribedProcedure(string procedureName,
                                                     string? notes, DateTime now)
    {
        var procedure = new PrescribedProcedure(
            Guid.NewGuid(), Id, procedureName, notes, now);
        _prescribedProcedures.Add(procedure);
        UpdatedAt = now;
        return procedure;
    }

    public void CompleteProcedure(Guid prescribedProcedureId, DateTime completedAt)
    {
        var proc = _prescribedProcedures.FirstOrDefault(p => p.Id == prescribedProcedureId)
            ?? throw new ProcedureNotFoundException(this, prescribedProcedureId);

        proc.Complete(completedAt);
        UpdatedAt = completedAt;
    }
}