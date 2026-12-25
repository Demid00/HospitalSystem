using Hospital.Domain.Base;
using Hospital.Domain.Enums;
using Hospital.Domain.Exceptions;
using Hospital.Domain.ValueObjects;

namespace Hospital.Domain.Entities;

public class Doctor : Entity<Guid>
{
    private readonly ICollection<ScheduleSlot> _schedule = new List<ScheduleSlot>();
    private readonly ICollection<Appointment> _appointments = new List<Appointment>();

    public FullName Name { get; private set; }
    public Email Email { get; private set; }
    public PhoneNumber PhoneNumber { get; private set; }
    public Specialization Specialization { get; private set; }
    public CabinetNumber CabinetNumber { get; private set; }
    public Description? Description { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public IReadOnlyCollection<ScheduleSlot> Schedule => _schedule.ToList().AsReadOnly();
    public IReadOnlyCollection<Appointment> Appointments => _appointments.ToList().AsReadOnly();

    protected Doctor() { } // для EF

    protected Doctor(Guid id, FullName name, Email email, PhoneNumber phoneNumber,
                     Specialization specialization, CabinetNumber cabinetNumber,
                     Description? description)
        : base(id)
    {
        Name = name ?? throw new ArgumentNullValueException(nameof(name));
        Email = email ?? throw new ArgumentNullValueException(nameof(email));
        PhoneNumber = phoneNumber ?? throw new ArgumentNullValueException(nameof(phoneNumber));
        Specialization = specialization ?? throw new ArgumentNullValueException(nameof(specialization));
        CabinetNumber = cabinetNumber ?? throw new ArgumentNullValueException(nameof(cabinetNumber));
        Description = description;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public Doctor(FullName name, Email email, PhoneNumber phoneNumber,
                  Specialization specialization, CabinetNumber cabinetNumber,
                  Description? description)
        : this(Guid.NewGuid(), name, email, phoneNumber, specialization, cabinetNumber, description)
    {
    }

    // ============================================================
    // РАСПИСАНИЕ — только просмотр
    // ============================================================

    public IReadOnlyCollection<ScheduleSlot> GetSchedule() => _schedule.ToList().AsReadOnly();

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

    public ScheduleSlot GetSlot(AppointmentDateTime dateTime)
    {
        return _schedule.FirstOrDefault(s => s.Slot == dateTime)
            ?? throw new SlotNotFoundException(this, dateTime);
    }

    // ============================================================
    // ЗАГРУЗКА (инфраструктура)
    // ============================================================

    internal void LoadSchedule(IEnumerable<ScheduleSlot> slots)
    {
        _schedule.Clear();
        foreach (var slot in slots)
            _schedule.Add(slot);
    }

    internal void LoadAppointments(IEnumerable<Appointment> appointments)
    {
        _appointments.Clear();
        foreach (var appointment in appointments)
            _appointments.Add(appointment);
    }

    // ============================================================
    // БРОНИРОВАНИЕ — как Event.RegisterAttendee
    // ============================================================

    public Appointment BookAppointment(Patient patient, AppointmentDateTime slotTime)
    {
        if (patient is null)
            throw new ArgumentNullValueException(nameof(patient));

        if (!IsActive)
            throw new DoctorIsInactiveException(this);

        if (!patient.IsActive)
            throw new PatientIsInactiveException(patient);

        var slot = GetSlot(slotTime);

        if (!slot.IsAvailable)
            throw new SlotAlreadyBookedException(slot, slot.Appointment!);

        if (slot.Slot.Value <= DateTime.UtcNow)
            throw new SlotInPastException(slot);

        var appointment = new Appointment(
            Guid.NewGuid(),
            patient,
            this,
            slot,
            DateTime.UtcNow);

        slot.Book(appointment);
        _appointments.Add(appointment);

        return appointment;
    }

    // ============================================================
    // ОТМЕНА — как Event.RemoveRegistration
    // ============================================================

    internal void RemoveAppointment(Appointment appointment, Patient requester,
                                    CancellationReason? reason)
    {
        if (appointment.Patient != requester)
            throw new AppointmentAccessDeniedException(appointment, requester);

        if (!_appointments.Contains(appointment))
            throw new AppointmentNotFoundException(this, appointment);

        appointment.Cancel(reason, DateTime.UtcNow);
        appointment.Slot.Release();
        _appointments.Remove(appointment);
    }

    // ============================================================
    // ЗАВЕРШЕНИЕ
    // ============================================================

    internal void CompleteAppointment(Appointment appointment)
    {
        if (!_appointments.Contains(appointment))
            throw new AppointmentNotFoundException(this, appointment);

        appointment.Complete(DateTime.UtcNow);
    }

    // ============================================================
    // ДЕАКТИВАЦИЯ — каскадная отмена будущих записей
    // ============================================================

    internal void Deactivate()
    {
        if (!IsActive)
            return;

        IsActive = false;

        var futureAppointments = _appointments
            .Where(a => a.Status == AppointmentStatus.Booked
                     && a.TimeSlot.Value > DateTime.UtcNow)
            .ToList();

        var reason = new CancellationReason("Врач недоступен");

        foreach (var appointment in futureAppointments)
        {
            appointment.Cancel(reason, DateTime.UtcNow);
            appointment.Slot.Release();
            _appointments.Remove(appointment);
        }
    }

    // ============================================================
    // ВЫЗОВ МЕДКАРТЫ ПАЦИЕНТА
    // ============================================================

    public void EnsureCanAccessMedicalRecord(MedicalRecord record)
    {
        if (record is null)
            throw new ArgumentNullValueException(nameof(record));

        if (!IsActive)
            throw new DoctorIsInactiveException(this);

        var hasCompletedAppointment = _appointments.Any(a =>
            a.Patient == record.Patient &&
            a.Status == AppointmentStatus.Completed);

        if (!hasCompletedAppointment)
            throw new MedicalRecordAccessDeniedByDoctorException(record, this);
    }

    // ============================================================
    // ВЕДЕНИЕ МЕДКАРТЫ
    // ============================================================

    public PrescribedProcedure PrescribeProcedure(MedicalRecord record,
                                                  string procedureName,
                                                  string? notes)
    {
        EnsureCanAccessMedicalRecord(record);
        return record.AddPrescribedProcedure(procedureName, notes);
    }

    public void CompleteProcedure(MedicalRecord record, PrescribedProcedure procedure)
    {
        EnsureCanAccessMedicalRecord(record);
        record.CompleteProcedure(procedure);
    }

    public void UpdateMedicalRecord(MedicalRecord record,
                                    Diagnosis? diagnosis,
                                    Treatment? treatment,
                                    Conclusion? conclusion)
    {
        EnsureCanAccessMedicalRecord(record);

        if (diagnosis is not null) record.UpdateDiagnosis(diagnosis);
        if (treatment is not null) record.UpdateTreatment(treatment);
        if (conclusion is not null) record.UpdateConclusion(conclusion);
    }

    // ============================================================
    // ПРОЧЕЕ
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