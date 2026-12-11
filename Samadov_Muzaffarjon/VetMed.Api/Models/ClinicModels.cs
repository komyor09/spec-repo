using System.Globalization;
using System.Net.Mail;
using System.Text.Json.Serialization;

namespace VetMed.Api.Models;

internal static class ClinicValidation
{
    public static string ValidateIsoDate(string value, string errorMessage)
    {
        var trimmed = value.Trim();
        if (!DateOnly.TryParseExact(trimmed, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        {
            throw new ValidationError(errorMessage);
        }

        return trimmed;
    }

    public static DateOnly ParseIsoDate(string value, string errorMessage)
    {
        var trimmed = value.Trim();
        if (!DateOnly.TryParseExact(trimmed, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
        {
            throw new ValidationError(errorMessage);
        }

        return parsed;
    }

    public static string ValidateTimeHHmm(string value, string errorMessage)
    {
        var trimmed = value.Trim();
        if (!TimeOnly.TryParseExact(trimmed, new[] { "HH:mm", "H:mm" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
        {
            throw new ValidationError(errorMessage);
        }

        return parsed.ToString("HH:mm", CultureInfo.InvariantCulture);
    }

    public static void ValidateEmail(string email)
    {
        if (email.Any(char.IsWhiteSpace) ||
            !MailAddress.TryCreate(email, out var address) ||
            address.Address != email ||
            !address.Host.Contains('.'))
        {
            throw new ValidationError("Укажите корректный адрес электронной почты");
        }
    }
}

// Владелец питомца (наследуется от Person -> BaseEntity)
public class Owner : Person
{
    [JsonInclude] public string Phone { get; private set; } = "";
    [JsonInclude] public string Email { get; private set; } = "";
    [JsonInclude] public string Address { get; private set; } = "";
    [JsonInclude] public string RegisteredAt { get; private set; } = "";
    [JsonInclude] public string LoyaltyTier { get; private set; } = "Стандарт";

    [JsonIgnore] public override string EntityCategory => "Владелец";

    public Owner() { }

    public Owner(string id, string fullName, string phone, string? email, string? address, string? registeredAt, string? loyaltyTier)
        : base(id, fullName)
    {
        if (string.IsNullOrWhiteSpace(phone))
        {
            throw new ValidationError("Укажите ФИО и телефон владельца");
        }

        var trimmedPhone = phone.Trim();
        if (trimmedPhone.Count(char.IsDigit) < 5)
        {
            throw new ValidationError("Укажите корректный номер телефона владельца");
        }

        var trimmedEmail = (email ?? "").Trim();
        if (!string.IsNullOrEmpty(trimmedEmail))
        {
            ClinicValidation.ValidateEmail(trimmedEmail);
        }

        var tier = string.IsNullOrWhiteSpace(loyaltyTier) ? "Стандарт" : loyaltyTier.Trim();
        if (tier != "Стандарт" && tier != "Забота+" && tier != "VIP-полис")
        {
            throw new ValidationError("Недопустимая программа обслуживания: " + tier);
        }

        var normalizedRegisteredAt = string.IsNullOrWhiteSpace(registeredAt)
            ? DateTime.Now.ToString("yyyy-MM-dd")
            : ClinicValidation.ValidateIsoDate(registeredAt, "Некорректная дата регистрации (ожидается ГГГГ-ММ-ДД)");

        Phone = trimmedPhone;
        Email = trimmedEmail;
        Address = (address ?? "").Trim();
        RegisteredAt = normalizedRegisteredAt;
        LoyaltyTier = tier;
    }

    public IDiscountPolicy GetDiscountPolicy()
    {
        return DiscountFactory.GetByTier(LoyaltyTier);
    }

    public override string GetRoleInfo() => $"Владелец ({LoyaltyTier})";
    public override string GetShortInfo() => $"{FullName} · {Phone} [{LoyaltyTier}]";
}

// Ветеринарный врач (наследуется от Person -> BaseEntity)
public class Veterinarian : Person
{
    [JsonInclude] public string Specialization { get; private set; } = "";
    [JsonInclude] public string Cabinet { get; private set; } = "";
    [JsonInclude] public int ExperienceYears { get; private set; }
    [JsonInclude] public string WorkDays { get; private set; } = "";
    [JsonInclude] public string? AvatarUrl { get; private set; }

    [JsonIgnore] public override string EntityCategory => "Ветеринарный врач";

    public Veterinarian() { }

    public Veterinarian(string id, string fullName, string specialization, string cabinet, int experienceYears, string workDays, string? avatarUrl = null)
        : base(id, fullName)
    {
        Specialization = specialization.Trim();
        Cabinet = cabinet.Trim();
        ExperienceYears = Math.Max(0, experienceYears);
        WorkDays = workDays.Trim();
        AvatarUrl = string.IsNullOrWhiteSpace(avatarUrl) ? null : avatarUrl.Trim();
    }

    public override string GetRoleInfo() => $"{Specialization} ({Cabinet})";
    public override string GetShortInfo() => $"{FullName} — {Specialization}, стаж {ExperienceYears} лет";
}

// Пациент клиники (питомец)
public class Pet : BaseEntity
{
    [JsonInclude] public string OwnerId { get; private set; } = "";
    [JsonInclude] public string Name { get; private set; } = "";
    [JsonInclude] public string Species { get; private set; } = "";
    [JsonInclude] public string Breed { get; private set; } = "Метис";
    [JsonInclude] public string Color { get; private set; } = "Не указан";
    [JsonInclude] public string Gender { get; private set; } = "Самец";
    [JsonInclude] public bool Sterilized { get; private set; }
    [JsonInclude] public string BirthDate { get; private set; } = "2024-01-01";
    [JsonInclude] public double WeightKg { get; private set; }
    [JsonInclude] public string BloodType { get; private set; } = "Не типируется";
    [JsonInclude] public string MicrochipNumber { get; private set; } = "";
    [JsonInclude] public string Allergies { get; private set; } = "Не выявлены";
    [JsonInclude] public string Diet { get; private set; } = "Стандартный рацион";
    [JsonInclude] public string? InsurancePolicy { get; private set; }
    [JsonInclude] public string? CageNumber { get; private set; }
    [JsonInclude] public string? PhotoUrl { get; private set; }
    [JsonInclude] public string Status { get; private set; } = "Здоров";

    [JsonIgnore] public override string EntityCategory => "Пациент";

    public Pet() { }

    public Pet(
        string id, string ownerId, string name, string species, string? breed, string? color,
        string? gender, bool sterilized, string? birthDate, double weightKg, string? bloodType,
        string? microchipNumber, string? allergies, string? diet, string? insurancePolicy,
        string? cageNumber, string? photoUrl, string? status)
        : base(id)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(ownerId) || string.IsNullOrWhiteSpace(species))
        {
            throw new ValidationError("Заполните кличку, вид и владельца питомца");
        }

        var normalizedGender = string.IsNullOrWhiteSpace(gender) ? "Самец" : gender.Trim();
        if (normalizedGender != "Самец" && normalizedGender != "Самка")
        {
            throw new ValidationError("Недопустимый пол питомца: " + normalizedGender);
        }

        var normalizedStatus = string.IsNullOrWhiteSpace(status) ? "Здоров" : status.Trim();
        ValidatePetStatus(normalizedStatus);

        var normalizedBirthDate = string.IsNullOrWhiteSpace(birthDate)
            ? "2024-01-01"
            : ClinicValidation.ValidateIsoDate(birthDate, "Некорректная дата рождения питомца (ожидается ГГГГ-ММ-ДД)");

        UpdateWeight(weightKg);

        OwnerId = ownerId.Trim();
        Name = name.Trim();
        Species = species.Trim();
        Breed = string.IsNullOrWhiteSpace(breed) ? "Метис" : breed.Trim();
        Color = string.IsNullOrWhiteSpace(color) ? "Не указан" : color.Trim();
        Gender = normalizedGender;
        Sterilized = sterilized;
        BirthDate = normalizedBirthDate;
        BloodType = string.IsNullOrWhiteSpace(bloodType) ? "Не типируется" : bloodType.Trim();
        MicrochipNumber = string.IsNullOrWhiteSpace(microchipNumber) ? "643098100" + new Random().Next(100000, 999999) : microchipNumber.Trim();
        Allergies = string.IsNullOrWhiteSpace(allergies) ? "Не выявлены" : allergies.Trim();
        Diet = string.IsNullOrWhiteSpace(diet) ? "Стандартный рацион" : diet.Trim();
        InsurancePolicy = string.IsNullOrWhiteSpace(insurancePolicy) ? null : insurancePolicy.Trim();
        CageNumber = string.IsNullOrWhiteSpace(cageNumber) ? null : cageNumber.Trim();
        PhotoUrl = string.IsNullOrWhiteSpace(photoUrl) ? null : photoUrl.Trim();
        Status = normalizedStatus;
    }

    public PetCareRule GetCareRule()
    {
        return PetCareRule.ForSpecies(Species);
    }

    public void UpdateWeight(double newWeightKg)
    {
        if (!double.IsFinite(newWeightKg) || newWeightKg <= 0)
        {
            throw new ValidationError("Вес питомца должен быть больше нуля.");
        }

        if (newWeightKg > 500)
        {
            throw new ValidationError("Вес питомца не может превышать 500 кг.");
        }

        WeightKg = newWeightKg;
    }

    public void UpdateProfile(double? weightKg, string? status, string? allergies, string? diet, string? cageNumber)
    {
        if (!weightKg.HasValue && status == null && allergies == null && diet == null && cageNumber == null)
        {
            throw new ValidationError("Укажите хотя бы одно поле для обновления карточки пациента.");
        }

        if (weightKg.HasValue)
        {
            UpdateWeight(weightKg.Value);
        }
        if (status != null)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                throw new ValidationError("Статус пациента не может быть пустым.");
            }
            var trimmedStatus = status.Trim();
            ValidatePetStatus(trimmedStatus);
            Status = trimmedStatus;
        }
        if (allergies != null)
        {
            Allergies = string.IsNullOrWhiteSpace(allergies) ? "Не выявлены" : allergies.Trim();
        }
        if (diet != null)
        {
            if (string.IsNullOrWhiteSpace(diet))
            {
                throw new ValidationError("Рацион пациента не может быть пустым.");
            }
            Diet = diet.Trim();
        }
        if (cageNumber != null)
        {
            CageNumber = string.IsNullOrWhiteSpace(cageNumber) ? null : cageNumber.Trim();
        }
    }

    private static void ValidatePetStatus(string status)
    {
        if (status != "Здоров" && status != "Наблюдение" && status != "Стационар")
        {
            throw new ValidationError("Недопустимый статус пациента: " + status);
        }
    }

    public override string GetShortInfo() => $"{Name} ({Species}, {Breed}) — {WeightKg:0.##} кг [{Status}]";
}

// Запись на приём (наследуется от ClinicEvent -> BaseEntity)
public class Appointment : ClinicEvent
{
    [JsonInclude] public string Date { get; private set; } = "";
    [JsonInclude] public string TimeSlot { get; private set; } = "";
    [JsonInclude] public string ServiceType { get; private set; } = "Первичный осмотр";
    [JsonInclude] public string Reason { get; private set; } = "";
    [JsonInclude] public string Status { get; private set; } = "Запланирован";
    [JsonInclude] public string? Notes { get; private set; }

    [JsonIgnore] public override string EntityCategory => "Запись на приём";

    public Appointment() { }

    public Appointment(string id, string petId, string veterinarianId, string date, string timeSlot, string? serviceType, string reason, string? status = "Запланирован", string? notes = null)
        : base(id, petId, veterinarianId)
    {
        if (string.IsNullOrWhiteSpace(date) || string.IsNullOrWhiteSpace(timeSlot) || string.IsNullOrWhiteSpace(reason))
        {
            throw new ValidationError("Заполните все поля записи на прием");
        }

        var normalizedDate = ClinicValidation.ValidateIsoDate(date, "Некорректный формат даты приёма (ожидается ГГГГ-ММ-ДД)");
        var normalizedTime = ClinicValidation.ValidateTimeHHmm(timeSlot, "Некорректный формат времени приёма (ожидается ЧЧ:ММ)");
        var normalizedServiceType = string.IsNullOrWhiteSpace(serviceType) ? "Первичный осмотр" : serviceType.Trim();
        if (normalizedServiceType != "Первичный осмотр" &&
            normalizedServiceType != "Повторный прием" &&
            normalizedServiceType != "Вакцинация" &&
            normalizedServiceType != "УЗИ / Диагностика" &&
            normalizedServiceType != "Хирургия / Стоматология")
        {
            throw new ValidationError("Недопустимый тип услуги: " + normalizedServiceType);
        }

        var normalizedStatus = string.IsNullOrWhiteSpace(status) ? "Запланирован" : status.Trim();
        ValidateAppointmentStatus(normalizedStatus);

        Date = normalizedDate;
        TimeSlot = normalizedTime;
        ServiceType = normalizedServiceType;
        Reason = reason.Trim();
        Status = normalizedStatus;
        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
    }

    public void ChangeStatus(string newStatus)
    {
        if (string.IsNullOrWhiteSpace(newStatus))
        {
            throw new ValidationError("Не указан новый статус");
        }

        var trimmed = newStatus.Trim();
        ValidateAppointmentStatus(trimmed);

        var allowed = Status switch
        {
            "Запланирован" => trimmed == "В клинике" || trimmed == "На приеме" || trimmed == "Отменен",
            "В клинике" => trimmed == "На приеме" || trimmed == "Отменен",
            "На приеме" => trimmed == "Завершен",
            _ => false
        };

        if (!allowed)
        {
            throw new ConflictError($"Нельзя перевести приём из статуса «{Status}» в статус «{trimmed}».");
        }

        Status = trimmed;
    }

    private static void ValidateAppointmentStatus(string status)
    {
        if (status != "Запланирован" && status != "В клинике" && status != "На приеме" && status != "Завершен" && status != "Отменен")
        {
            throw new ValidationError("Недопустимый статус приёма: " + status);
        }
    }

    public bool IsTimeConflict(string vetId, string date, string timeSlot)
    {
        return Status != "Отменен" && VeterinarianId == vetId && Date == date && TimeSlot == timeSlot;
    }

    public bool IsPetTimeConflict(string petId, string date, string timeSlot)
    {
        return Status != "Отменен" && PetId == petId && Date == date && TimeSlot == timeSlot;
    }

    public override string GetEventTitle() => $"{ServiceType}: {Date} в {TimeSlot}";
    public override string GetShortInfo() => $"{GetEventTitle()} [{Status}] — {Reason}";
}

// Строка рецепта в осмотре
public class PrescriptionItem
{
    public string MedicationId { get; set; } = "";
    public string MedicationName { get; set; } = "";
    public string Dosage { get; set; } = "";
    public string Frequency { get; set; } = "";
    public int DurationDays { get; set; }
    public int DispensedQty { get; set; }
}

// Протокол осмотра (наследуется от ClinicEvent -> BaseEntity)
public class MedicalRecord : ClinicEvent
{
    private List<PrescriptionItem> _prescriptions = new();

    [JsonInclude] public string VisitDate { get; private set; } = "";
    [JsonInclude] public string Complaints { get; private set; } = "";
    [JsonInclude] public string Diagnosis { get; private set; } = "";
    [JsonInclude] public double TemperatureC { get; private set; }
    [JsonInclude] public double WeightKg { get; private set; }
    [JsonInclude] public int HeartRateBpm { get; private set; }
    [JsonInclude] public string TreatmentPlan { get; private set; } = "";

    [JsonInclude]
    public List<PrescriptionItem> Prescriptions
    {
        get => _prescriptions;
        private set => _prescriptions = NormalizePrescriptions(value);
    }

    [JsonIgnore] public override string EntityCategory => "Протокол осмотра";

    public MedicalRecord() { }

    public MedicalRecord(
        string id, string petId, string veterinarianId, string? visitDate, string? complaints,
        string diagnosis, double temperatureC, double weightKg, int heartRateBpm,
        string? treatmentPlan, List<PrescriptionItem>? prescriptions)
        : base(id, petId, veterinarianId)
    {
        if (string.IsNullOrWhiteSpace(diagnosis))
        {
            throw new ValidationError("Укажите пациента, врача и диагноз");
        }

        if (!double.IsFinite(temperatureC) || temperatureC < 20.0 || temperatureC > 46.0)
        {
            throw new ValidationError("Температура тела должна быть в диапазоне от 20.0 до 46.0 °C.");
        }

        if (!double.IsFinite(weightKg) || weightKg <= 0 || weightKg > 500)
        {
            throw new ValidationError("Вес питомца должен быть больше нуля и не превышать 500 кг.");
        }

        if (heartRateBpm < 10 || heartRateBpm > 600)
        {
            throw new ValidationError("ЧСС должна быть в диапазоне от 10 до 600 уд/мин.");
        }

        VisitDate = string.IsNullOrWhiteSpace(visitDate)
            ? DateTime.Now.ToString("yyyy-MM-dd")
            : ClinicValidation.ValidateIsoDate(visitDate, "Некорректная дата осмотра (ожидается ГГГГ-ММ-ДД)");
        Complaints = string.IsNullOrWhiteSpace(complaints) ? "Плановый осмотр" : complaints.Trim();
        Diagnosis = diagnosis.Trim();
        TemperatureC = temperatureC;
        WeightKg = weightKg;
        HeartRateBpm = heartRateBpm;
        TreatmentPlan = string.IsNullOrWhiteSpace(treatmentPlan) ? "Наблюдение в динамике" : treatmentPlan.Trim();
        Prescriptions = prescriptions ?? new List<PrescriptionItem>();
    }

    public void EnsurePrescriptions()
    {
        _prescriptions = NormalizePrescriptions(_prescriptions);
    }

    private static List<PrescriptionItem> NormalizePrescriptions(List<PrescriptionItem>? items)
    {
        if (items == null)
        {
            return new List<PrescriptionItem>();
        }

        items.RemoveAll(item => item is null);
        return items;
    }

    public override string GetEventTitle() => $"Осмотр {VisitDate}: {Diagnosis}";
    public override string GetShortInfo() => $"{GetEventTitle()} (T={TemperatureC:0.0}°C, вес={WeightKg:0.##} кг)";
}

// Вакцинация (наследуется от ClinicEvent -> BaseEntity)
public class Vaccination : ClinicEvent
{
    [JsonInclude] public string Kind { get; private set; } = "Вакцинация";
    [JsonInclude] public string VaccineName { get; private set; } = "";
    [JsonInclude] public string AdministeredDate { get; private set; } = "";
    [JsonInclude] public string NextDueDate { get; private set; } = "";
    [JsonInclude] public string BatchNumber { get; private set; } = "";

    [JsonIgnore] public override string EntityCategory => "Вакцинация и профилактика";

    public Vaccination() { }

    public Vaccination(string id, string petId, string veterinarianId, string? kind, string vaccineName, string? administeredDate, string? nextDueDate, string? batchNumber)
        : base(id, petId, veterinarianId)
    {
        if (string.IsNullOrWhiteSpace(vaccineName))
        {
            throw new ValidationError("Укажите препарат, пациента и врача");
        }

        var normalizedKind = string.IsNullOrWhiteSpace(kind) ? "Вакцинация" : kind.Trim();
        if (normalizedKind != "Вакцинация" && normalizedKind != "Дегельминтизация" && normalizedKind != "Обработка от клещей")
        {
            throw new ValidationError("Недопустимый тип профилактической процедуры: " + normalizedKind);
        }

        var normalizedAdminDate = string.IsNullOrWhiteSpace(administeredDate)
            ? DateTime.Now.ToString("yyyy-MM-dd")
            : ClinicValidation.ValidateIsoDate(administeredDate, "Некорректная дата проведения процедуры (ожидается ГГГГ-ММ-ДД)");

        var normalizedNextDueDate = string.IsNullOrWhiteSpace(nextDueDate)
            ? DateTime.Now.AddDays(365).ToString("yyyy-MM-dd")
            : ClinicValidation.ValidateIsoDate(nextDueDate, "Некорректная дата следующей процедуры (ожидается ГГГГ-ММ-ДД)");

        var adminParsed = ClinicValidation.ParseIsoDate(normalizedAdminDate, "Некорректная дата проведения процедуры");
        var nextParsed = ClinicValidation.ParseIsoDate(normalizedNextDueDate, "Некорректная дата следующей процедуры");
        if (nextParsed < adminParsed)
        {
            throw new ValidationError("Дата следующей процедуры не может быть раньше даты проведения.");
        }

        Kind = normalizedKind;
        VaccineName = vaccineName.Trim();
        AdministeredDate = normalizedAdminDate;
        NextDueDate = normalizedNextDueDate;
        BatchNumber = string.IsNullOrWhiteSpace(batchNumber) ? "VAC-" + new Random().Next(1000, 9999) : batchNumber.Trim();
    }

    public override string GetEventTitle() => $"{Kind}: {VaccineName}";
    public override string GetShortInfo() => $"{GetEventTitle()} (сделано {AdministeredDate}, след. {NextDueDate})";
}

// Лабораторный анализ (наследуется от ClinicEvent -> BaseEntity)
public class LabTest : ClinicEvent
{
    [JsonInclude] public string OrderedDate { get; private set; } = "";
    [JsonInclude] public string TestType { get; private set; } = "";
    [JsonInclude] public string SampleType { get; private set; } = "Биоматериал";
    [JsonInclude] public string Status { get; private set; } = "Назначен";
    [JsonInclude] public string ResultSummary { get; private set; } = "";
    [JsonInclude] public bool IsAbnormal { get; private set; }

    [JsonIgnore] public override string EntityCategory => "Лабораторное исследование";

    public LabTest() { }

    public LabTest(string id, string petId, string veterinarianId, string? orderedDate, string testType, string? sampleType, string? status = "Назначен", string? resultSummary = null, bool isAbnormal = false)
        : base(id, petId, veterinarianId)
    {
        if (string.IsNullOrWhiteSpace(testType))
        {
            throw new ValidationError("Укажите пациента, врача и вид исследования");
        }

        var normalizedStatus = string.IsNullOrWhiteSpace(status) ? "Назначен" : status.Trim();
        ValidateLabStatus(normalizedStatus);

        OrderedDate = string.IsNullOrWhiteSpace(orderedDate)
            ? DateTime.Now.ToString("yyyy-MM-dd")
            : ClinicValidation.ValidateIsoDate(orderedDate, "Некорректная дата назначения исследования (ожидается ГГГГ-ММ-ДД)");
        TestType = testType.Trim();
        SampleType = string.IsNullOrWhiteSpace(sampleType) ? "Биоматериал" : sampleType.Trim();
        Status = normalizedStatus;
        ResultSummary = string.IsNullOrWhiteSpace(resultSummary) ? "Ожидает забора или обработки" : resultSummary.Trim();
        IsAbnormal = isAbnormal;
    }

    public void UpdateProgress(string? status, string? resultSummary, bool? isAbnormal)
    {
        if (status == null && resultSummary == null && !isAbnormal.HasValue)
        {
            throw new ValidationError("Укажите данные для обновления исследования.");
        }

        if (status != null)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                throw new ValidationError("Статус анализа не может быть пустым.");
            }

            var trimmed = status.Trim();
            ValidateLabStatus(trimmed);

            var allowed = Status switch
            {
                "Назначен" => trimmed == "В работе" || trimmed == "Готово",
                "В работе" => trimmed == "Готово",
                _ => false
            };

            if (!allowed)
            {
                throw new ConflictError($"Нельзя перевести исследование из статуса «{Status}» в статус «{trimmed}».");
            }

            Status = trimmed;
        }
        if (resultSummary != null)
        {
            if (string.IsNullOrWhiteSpace(resultSummary))
            {
                throw new ValidationError("Заключение исследования не может быть пустым.");
            }
            ResultSummary = resultSummary.Trim();
        }
        if (isAbnormal.HasValue)
        {
            IsAbnormal = isAbnormal.Value;
        }
    }

    private static void ValidateLabStatus(string status)
    {
        if (status != "Назначен" && status != "В работе" && status != "Готово")
        {
            throw new ValidationError("Недопустимый статус анализа: " + status);
        }
    }

    public override string GetEventTitle() => TestType;
    public override string GetShortInfo() => $"{TestType} [{Status}]";
}

// Препарат на складе аптеки
public class Medication : BaseEntity
{
    [JsonInclude] public string Name { get; private set; } = "";
    [JsonInclude] public string ActiveIngredient { get; private set; } = "";
    [JsonInclude] public string Manufacturer { get; private set; } = "ВетФарм";
    [JsonInclude] public string Category { get; private set; } = "";
    [JsonInclude] public string DosageForm { get; private set; } = "Упаковка";
    [JsonInclude] public string Unit { get; private set; } = "уп.";
    [JsonInclude] public int StockQty { get; private set; }
    [JsonInclude] public int MinThreshold { get; private set; }
    [JsonInclude] public string StorageCondition { get; private set; } = "До +25 °C";
    [JsonInclude] public string BatchNumber { get; private set; } = "";
    [JsonInclude] public bool PrescriptionRequired { get; private set; }
    [JsonInclude] public string ExpiryDate { get; private set; } = "2028-01-01";
    [JsonInclude] public decimal UnitPriceRub { get; private set; }

    [JsonIgnore] public override string EntityCategory => "Препарат аптеки";

    public Medication() { }

    public Medication(
        string id, string name, string activeIngredient, string? manufacturer, string category,
        string? dosageForm, string? unit, int stockQty, int minThreshold, string? storageCondition,
        string? batchNumber, bool prescriptionRequired, string? expiryDate, decimal unitPriceRub)
        : base(id)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(activeIngredient) || string.IsNullOrWhiteSpace(category))
        {
            throw new ValidationError("Укажите название, действующее вещество и категорию");
        }

        if (stockQty < 0)
        {
            throw new ValidationError("Остаток препарата на складе не может быть отрицательным.");
        }

        if (minThreshold < 1)
        {
            throw new ValidationError("Минимальный порог остатка должен быть не меньше 1.");
        }

        if (unitPriceRub < 0)
        {
            throw new ValidationError("Цена препарата не может быть отрицательной.");
        }

        var normalizedExpiryDate = string.IsNullOrWhiteSpace(expiryDate)
            ? "2028-01-01"
            : ClinicValidation.ValidateIsoDate(expiryDate, "Некорректный формат срока годности (ожидается ГГГГ-ММ-ДД)");

        Name = name.Trim();
        ActiveIngredient = activeIngredient.Trim();
        Manufacturer = string.IsNullOrWhiteSpace(manufacturer) ? "ВетФарм" : manufacturer.Trim();
        Category = category.Trim();
        DosageForm = string.IsNullOrWhiteSpace(dosageForm) ? "Упаковка" : dosageForm.Trim();
        Unit = string.IsNullOrWhiteSpace(unit) ? "уп." : unit.Trim();
        StockQty = stockQty;
        MinThreshold = minThreshold;
        StorageCondition = string.IsNullOrWhiteSpace(storageCondition) ? "До +25 °C" : storageCondition.Trim();
        BatchNumber = string.IsNullOrWhiteSpace(batchNumber) ? "LOT-" + new Random().Next(1000, 9999) : batchNumber.Trim();
        PrescriptionRequired = prescriptionRequired;
        ExpiryDate = normalizedExpiryDate;
        UnitPriceRub = unitPriceRub;
    }

    // Инкапсуляция: списать лекарство можно только через метод с проверкой остатка
    public void Dispense(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ValidationError("Количество списания должно быть больше нуля.");
        }

        if (quantity > StockQty)
        {
            throw new ValidationError($"Недостаточно препарата «{Name}» на складе (осталось: {StockQty} {Unit}).");
        }

        StockQty -= quantity;
    }

    public void ChangeStock(int delta)
    {
        if (delta == 0)
        {
            throw new ValidationError("Изменение остатка должно отличаться от нуля.");
        }

        if (StockQty + delta < 0)
        {
            throw new ValidationError($"Нельзя списать больше остатка препарата «{Name}» (осталось: {StockQty} {Unit}).");
        }

        StockQty += delta;
    }

    public bool IsLowStock() => StockQty <= MinThreshold;
    public override string GetShortInfo() => $"{Name} ({Category}) — остаток {StockQty} {Unit}";
}

// Процедура в стационаре
public class InpatientTask : BaseEntity
{
    [JsonInclude] public string PetId { get; private set; } = "";
    [JsonInclude] public string Time { get; private set; } = "12:00";
    [JsonInclude] public string Procedure { get; private set; } = "";
    [JsonInclude] public string Notes { get; private set; } = "";
    [JsonInclude] public bool Completed { get; private set; }

    [JsonIgnore] public override string EntityCategory => "Процедура стационара";

    public InpatientTask() { }

    public InpatientTask(string id, string petId, string? time, string procedure, string? notes, bool completed = false)
        : base(id)
    {
        if (string.IsNullOrWhiteSpace(petId) || string.IsNullOrWhiteSpace(procedure))
        {
            throw new ValidationError("Укажите пациента и процедуру");
        }

        var normalizedTime = string.IsNullOrWhiteSpace(time)
            ? "12:00"
            : ClinicValidation.ValidateTimeHHmm(time, "Некорректный формат времени процедуры (ожидается ЧЧ:ММ)");

        PetId = petId.Trim();
        Time = normalizedTime;
        Procedure = procedure.Trim();
        Notes = (notes ?? "").Trim();
        Completed = completed;
    }

    public void ToggleDone()
    {
        Completed = !Completed;
    }

    public override string GetShortInfo() => $"{Time} · {Procedure} ({(Completed ? "Выполнено" : "Ожидает")})";
}

// Счёт на оплату
public class Invoice : BaseEntity
{
    [JsonInclude] public string OwnerId { get; private set; } = "";
    [JsonInclude] public string PetId { get; private set; } = "";
    [JsonInclude] public string Date { get; private set; } = "";
    [JsonInclude] public string Title { get; private set; } = "";
    [JsonInclude] public decimal AmountRub { get; private set; }
    [JsonInclude] public string Status { get; private set; } = "Ожидает оплаты";

    [JsonIgnore] public override string EntityCategory => "Счёт на оплату";

    public Invoice() { }

    public Invoice(string id, string ownerId, string petId, string? date, string title, decimal amountRub, string? status = "Ожидает оплаты")
        : base(id)
    {
        if (string.IsNullOrWhiteSpace(ownerId) || string.IsNullOrWhiteSpace(petId) || string.IsNullOrWhiteSpace(title))
        {
            throw new ValidationError("Укажите владельца, питомца и описание счета");
        }

        if (amountRub < 0)
        {
            throw new ValidationError("Сумма счёта не может быть отрицательной.");
        }

        var normalizedDate = string.IsNullOrWhiteSpace(date)
            ? DateTime.Now.ToString("yyyy-MM-dd")
            : ClinicValidation.ValidateIsoDate(date, "Некорректная дата счёта (ожидается ГГГГ-ММ-ДД)");

        var normalizedStatus = string.IsNullOrWhiteSpace(status) ? "Ожидает оплаты" : status.Trim();
        ValidateInvoiceStatus(normalizedStatus);

        OwnerId = ownerId.Trim();
        PetId = petId.Trim();
        Date = normalizedDate;
        Title = title.Trim();
        AmountRub = amountRub;
        Status = normalizedStatus;
    }

    public void ChangeStatus(string status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            throw new ValidationError("Не указан статус счета");
        }

        var trimmed = status.Trim();
        ValidateInvoiceStatus(trimmed);

        if (Status == "Оплачен")
        {
            throw new ConflictError(trimmed == "Оплачен"
                ? "Счёт уже оплачен."
                : "Нельзя изменить статус уже оплаченного счёта.");
        }

        if (Status == "Отменен")
        {
            throw new ConflictError("Нельзя изменить статус отменённого счёта.");
        }

        if (trimmed == Status)
        {
            throw new ConflictError($"Счёт уже находится в статусе «{Status}».");
        }

        Status = trimmed;
    }

    private static void ValidateInvoiceStatus(string status)
    {
        if (status != "Ожидает оплаты" && status != "Оплачен" && status != "Отменен")
        {
            throw new ValidationError("Недопустимый статус счёта: " + status);
        }
    }

    public override string GetShortInfo() => $"{Title} — {AmountRub:0} ₽ [{Status}]";
}

// Общее состояние базы данных клиники (сохраняется в clinic-db.json)
public class ClinicState
{
    public List<Owner> Owners { get; set; } = new();
    public List<Veterinarian> Veterinarians { get; set; } = new();
    public List<Pet> Pets { get; set; } = new();
    public List<Appointment> Appointments { get; set; } = new();
    public List<MedicalRecord> MedicalRecords { get; set; } = new();
    public List<Vaccination> Vaccinations { get; set; } = new();
    public List<Medication> Medications { get; set; } = new();
    public List<LabTest> LabTests { get; set; } = new();
    public List<InpatientTask> InpatientTasks { get; set; } = new();
    public List<Invoice> Invoices { get; set; } = new();

    // Собираем все объекты клиники в один полиморфный список BaseEntity
    public List<BaseEntity> GetAllEntities()
    {
        var all = new List<BaseEntity>();
        all.AddRange(Owners);
        all.AddRange(Veterinarians);
        all.AddRange(Pets);
        all.AddRange(Appointments);
        all.AddRange(MedicalRecords);
        all.AddRange(Vaccinations);
        all.AddRange(Medications);
        all.AddRange(LabTests);
        all.AddRange(InpatientTasks);
        all.AddRange(Invoices);
        return all;
    }
}
