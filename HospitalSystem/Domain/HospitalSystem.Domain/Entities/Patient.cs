using Hospital.Domain.Base;
using Hospital.Domain.Enums;
using Hospital.Domain.Exceptions;
using Hospital.Domain.ValueObjects;

namespace Hospital.Domain.Entities;

public class Patient : Entity<Guid>
{
    public FullName Name { get; private set; }
    public Email Email { get; private set; }
    public PhoneNumber PhoneNumber { get; private set; }
    public DateOnly BirthDate { get; private set; }
    public InsurancePolicy? InsurancePolicy { get; private set; }
    public string? Allergies { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Patient() { } // для EF

    public Patient(Guid id, FullName name, Email email, PhoneNumber phoneNumber,
                   DateOnly birthDate, InsurancePolicy? insurancePolicy,
                   string? allergies, DateTime createdAt)
        : base(id)
    {
        Name = name ?? throw new ArgumentNullValueException(nameof(name));
        Email = email ?? throw new ArgumentNullValueException(nameof(email));
        PhoneNumber = phoneNumber ?? throw new ArgumentNullValueException(nameof(phoneNumber));

        if (birthDate == default)
            throw new ArgumentException("Birth date is required.", nameof(birthDate));
        if (birthDate > DateOnly.FromDateTime(DateTime.UtcNow))
            throw new ArgumentException("Birth date cannot be in the future.", nameof(birthDate));

        BirthDate = birthDate;
        InsurancePolicy = insurancePolicy;
        Allergies = allergies?.Trim();
        CreatedAt = createdAt;
        IsActive = true;
    }

    // ============================================================
    // 1. ПОИСК ВРАЧА ПО СПЕЦИАЛИЗАЦИИ
    // ============================================================

    public IReadOnlyCollection<Doctor> FindDoctorsBySpecialization(
        Specialization specialization,
        IReadOnlyCollection<Doctor> allDoctors)
    {
        if (specialization is null)
            throw new ArgumentNullValueException(nameof(specialization));

        return allDoctors
            .Where(d => d.IsActive && d.Specialization.Equals(specialization))
            .ToList()
            .AsReadOnly();
    }

    // ============================================================
    // 2. ЗАПИСЬ К ВРАЧУ
    // ============================================================

    public Appointment BookAppointment(Doctor doctor, Guid slotId, DateTime now)
    {
        if (!IsActive)
            throw new PatientIsInactiveException(this);

        if (doctor is null)
            throw new ArgumentNullValueException(nameof(doctor));

        if (!doctor.IsActive)
            throw new DoctorIsInactiveException(doctor);

        var slot = doctor.GetSlot(slotId);

        if (!slot.IsAvailable)
            throw new SlotAlreadyBookedException(slot, slot.AppointmentId!.Value);

        if (slot.Slot.Value <= now)
            throw new SlotInPastException(slot, now);

        var appointment = new Appointment(
            Guid.NewGuid(),
            patientId: Id,
            doctorId: doctor.Id,
            slotId: slot.Id,
            timeSlot: slot.Slot,
            createdAt: now);

        doctor.ReserveSlot(slot.Id, appointment.Id, now);

        return appointment;
    }

    // ============================================================
    // 3. ОТМЕНА ЗАПИСИ
    // ============================================================

    public void CancelAppointment(Appointment appointment,
                                  Doctor doctor,
                                  CancellationReason? reason,
                                  DateTime now)
    {
        if (appointment is null)
            throw new ArgumentNullValueException(nameof(appointment));

        if (appointment.PatientId != Id)
            throw new AppointmentAccessDeniedException(appointment, this);

        if (doctor is null)
            throw new ArgumentNullValueException(nameof(doctor));

        appointment.Cancel(reason, now);
        doctor.ReleaseSlot(appointment.SlotId);
    }

    // ============================================================
    // 4. ПРОСМОТР СВОЕЙ МЕДКАРТЫ
    // ============================================================

    public void EnsureCanAccessMedicalRecord(MedicalRecord record)
    {
        if (record is null)
            throw new ArgumentNullValueException(nameof(record));

        if (record.PatientId != Id)
            throw new MedicalRecordAccessDeniedByDoctorException(record, this);
    }

    // ============================================================
    // 5. ПРОЧЕЕ
    // ============================================================

    public void UpdateContactInfo(Email email, PhoneNumber phoneNumber)
    {
        Email = email ?? throw new ArgumentNullValueException(nameof(email));
        PhoneNumber = phoneNumber ?? throw new ArgumentNullValueException(nameof(phoneNumber));
    }

    public void UpdateInsurancePolicy(InsurancePolicy? insurancePolicy)
        => InsurancePolicy = insurancePolicy;

    public void UpdateAllergies(string? allergies) => Allergies = allergies?.Trim();

    public void Deactivate()
    {
        if (!IsActive) return;
        IsActive = false;
    }

    public void Activate()
    {
        if (IsActive) return;
        IsActive = true;
    }
}