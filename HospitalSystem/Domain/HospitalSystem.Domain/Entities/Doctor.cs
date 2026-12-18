using Hospital.Domain.Base;
using Hospital.Domain.Enums;
using Hospital.Domain.Exceptions;
using Hospital.Domain.ValueObjects;

namespace Hospital.Domain.Entities;

public class Doctor : Entity<Guid>
{
    private readonly List<ScheduleSlot> _schedule = new();

    public FullName Name { get; private set; }
    public Email Email { get; private set; }
    public PhoneNumber PhoneNumber { get; private set; }
    public Specialization Specialization { get; private set; }
    public CabinetNumber CabinetNumber { get; private set; }
    public Description? Description { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public IReadOnlyCollection<ScheduleSlot> Schedule => _schedule.AsReadOnly();

    private Doctor() { } // для EF

    public Doctor(Guid id, FullName name, Email email, PhoneNumber phoneNumber,
                  Specialization specialization, CabinetNumber cabinetNumber,
                  Description? description, DateTime createdAt)
        : base(id)
    {
        Name = name ?? throw new ArgumentNullValueException(nameof(name));
        Email = email ?? throw new ArgumentNullValueException(nameof(email));
        PhoneNumber = phoneNumber ?? throw new ArgumentNullValueException(nameof(phoneNumber));
        Specialization = specialization ?? throw new ArgumentNullValueException(nameof(specialization));
        CabinetNumber = cabinetNumber ?? throw new ArgumentNullValueException(nameof(cabinetNumber));
        Description = description;
        CreatedAt = createdAt;
        IsActive = true;
    }

    // ============================================================
    // 1. ПРОСМОТР РАСПИСАНИЯ (только чтение)
    // ============================================================

    public IReadOnlyCollection<ScheduleSlot> GetSchedule() => _schedule.AsReadOnly();

    public IReadOnlyCollection<ScheduleSlot> GetSchedule(DateTime from, DateTime to)
    {
        if (to <= from)
            throw new ArgumentException("'to' must be after 'from'.", nameof(to));

        return _schedule
            .Where(s => s.Slot.Value >= from && s.Slot.Value <= to)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyCollection<ScheduleSlot> GetAvailableSlots(DateTime from, DateTime to)
    {
        if (to <= from)
            throw new ArgumentException("'to' must be after 'from'.", nameof(to));

        return _schedule
            .Where(s => s.IsAvailable && s.Slot.Value >= from && s.Slot.Value <= to)
            .ToList()
            .AsReadOnly();
    }

    public ScheduleSlot GetSlot(Guid slotId)
    {
        return _schedule.FirstOrDefault(s => s.Id == slotId)
            ?? throw new SlotNotFoundException(slotId);
    }

    // ============================================================
    // 2. ЗАГРУЗКА РАСПИСАНИЯ (инфраструктура/репозиторий)
    // ============================================================

    /// <summary>
    /// Загрузить расписание (вызывается репозиторием при гидрации).
    /// Врач сам его не меняет.
    /// </summary>
    internal void LoadSchedule(IEnumerable<ScheduleSlot> slots)
    {
        _schedule.Clear();
        _schedule.AddRange(slots);
    }

    // ============================================================
    // 3. БРОНИРОВАНИЕ (internal — только из Patient.BookAppointment)
    // ============================================================

    internal ScheduleSlot ReserveSlot(Guid slotId, Guid appointmentId, DateTime now)
    {
        if (!IsActive)
            throw new DoctorIsInactiveException(this);

        var slot = GetSlot(slotId);

        if (!slot.IsAvailable)
            throw new SlotAlreadyBookedException(slot, slot.AppointmentId!.Value);

        if (slot.Slot.Value <= now)
            throw new SlotInPastException(slot, now);

        slot.Book(appointmentId);
        return slot;
    }

    internal void ReleaseSlot(Guid slotId)
    {
        var slot = GetSlot(slotId);
        slot.Release();
    }

    // ============================================================
    // 4. ВЫЗОВ МЕДКАРТЫ ПАЦИЕНТА
    // ============================================================

    public void EnsureCanAccessMedicalRecord(MedicalRecord record,
                                             IReadOnlyCollection<Appointment> doctorAppointments)
    {
        if (!IsActive)
            throw new DoctorIsInactiveException(this);

        if (record is null)
            throw new ArgumentNullValueException(nameof(record));

        var hasCompletedAppointment = doctorAppointments.Any(a =>
            a.DoctorId == Id &&
            a.PatientId == record.PatientId &&
            a.Status == AppointmentStatus.Completed);

        if (!hasCompletedAppointment)
            throw new MedicalRecordAccessDeniedException(record, this);
    }

    // ============================================================
    // 5. ВЕДЕНИЕ МЕДКАРТЫ
    // ============================================================

    public PrescribedProcedure PrescribeProcedure(MedicalRecord record,
                                                  string procedureName,
                                                  string? notes,
                                                  DateTime now,
                                                  IReadOnlyCollection<Appointment> doctorAppointments)
    {
        EnsureCanAccessMedicalRecord(record, doctorAppointments);
        return record.AddPrescribedProcedure(procedureName, notes, now);
    }

    public void CompleteProcedure(MedicalRecord record,
                                  Guid procedureId,
                                  DateTime completedAt,
                                  IReadOnlyCollection<Appointment> doctorAppointments)
    {
        EnsureCanAccessMedicalRecord(record, doctorAppointments);
        record.CompleteProcedure(procedureId, completedAt);
    }

    public void UpdateMedicalRecord(MedicalRecord record,
                                    Diagnosis? diagnosis,
                                    Treatment? treatment,
                                    Conclusion? conclusion,
                                    DateTime now,
                                    IReadOnlyCollection<Appointment> doctorAppointments)
    {
        EnsureCanAccessMedicalRecord(record, doctorAppointments);

        if (diagnosis is not null) record.UpdateDiagnosis(diagnosis, now);
        if (treatment is not null) record.UpdateTreatment(treatment, now);
        if (conclusion is not null) record.UpdateConclusion(conclusion, now);
    }

    // ============================================================
    // 6. ДЕАКТИВАЦИЯ С ОТМЕНОЙ БУДУЩИХ ЗАПИСЕЙ
    // ============================================================

    public IReadOnlyCollection<Appointment> Deactivate(DateTime now,
                                                       IReadOnlyCollection<Appointment> doctorAppointments,
                                                       CancellationReason? reason = null)
    {
        if (!IsActive)
            return Array.Empty<Appointment>();

        IsActive = false;

        var futureAppointments = doctorAppointments
            .Where(a => a.DoctorId == Id
                     && a.Status == AppointmentStatus.Booked
                     && a.TimeSlot.Value > now)
            .ToList();

        var cancellationReason = reason ?? new CancellationReason("Врач недоступен");

        foreach (var appointment in futureAppointments)
        {
            appointment.Cancel(cancellationReason, now);
            ReleaseSlot(appointment.SlotId);
        }

        return futureAppointments.AsReadOnly();
    }

    // ============================================================
    // 7. ПРОЧЕЕ
    // ============================================================

    public void UpdateContactInfo(Email email, PhoneNumber phoneNumber)
    {
        Email = email ?? throw new ArgumentNullValueException(nameof(email));
        PhoneNumber = phoneNumber ?? throw new ArgumentNullValueException(nameof(phoneNumber));
    }

    public void UpdateCabinet(CabinetNumber cabinetNumber)
    {
        CabinetNumber = cabinetNumber ?? throw new ArgumentNullValueException(nameof(cabinetNumber));
    }

    public void UpdateDescription(Description? description) => Description = description;

    public void Activate()
    {
        if (IsActive) return;
        IsActive = true;
    }
}