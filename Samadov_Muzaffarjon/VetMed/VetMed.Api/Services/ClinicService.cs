using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using VetMed.Api.Models;
using VetMed.Api.Storage;

namespace VetMed.Api.Services;

// Потокобезопасная блокировка уровня «много читателей / один писатель» на базе SemaphoreSlim.
// Совместима с асинхронным кодом ASP.NET Core (без привязки к потоку) и не допускает взаимных блокировок.
internal sealed class StorageAccessLock
{
    private readonly SemaphoreSlim _readerCountGate = new(1, 1);
    private readonly SemaphoreSlim _writeGate = new(1, 1);
    private int _activeReaders;

    public IDisposable AcquireRead()
    {
        _readerCountGate.Wait();
        try
        {
            if (_activeReaders == 0)
            {
                _writeGate.Wait();
            }
            _activeReaders++;
        }
        finally
        {
            _readerCountGate.Release();
        }

        return new Releaser(this, isWrite: false);
    }

    public async Task<IDisposable> AcquireReadAsync(CancellationToken cancellationToken = default)
    {
        await _readerCountGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_activeReaders == 0)
            {
                await _writeGate.WaitAsync(cancellationToken).ConfigureAwait(false);
            }
            _activeReaders++;
        }
        finally
        {
            _readerCountGate.Release();
        }

        return new Releaser(this, isWrite: false);
    }

    public IDisposable AcquireWrite()
    {
        _writeGate.Wait();
        return new Releaser(this, isWrite: true);
    }

    public async Task<IDisposable> AcquireWriteAsync(CancellationToken cancellationToken = default)
    {
        await _writeGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        return new Releaser(this, isWrite: true);
    }

    private void ReleaseRead()
    {
        _readerCountGate.Wait();
        try
        {
            _activeReaders--;
            if (_activeReaders == 0)
            {
                _writeGate.Release();
            }
        }
        finally
        {
            _readerCountGate.Release();
        }
    }

    private void ReleaseWrite()
    {
        _writeGate.Release();
    }

    private sealed class Releaser : IDisposable
    {
        private readonly StorageAccessLock _owner;
        private readonly bool _isWrite;
        private int _disposed;

        public Releaser(StorageAccessLock owner, bool isWrite)
        {
            _owner = owner;
            _isWrite = isWrite;
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) != 0)
            {
                return;
            }

            if (_isWrite)
            {
                _owner.ReleaseWrite();
            }
            else
            {
                _owner.ReleaseRead();
            }
        }
    }
}

// Основной сервис клиники — отвечает за всю логику работы:
// приёмы, осмотры, аптека, счета, проверка ошибок и сохранение данных.
public class ClinicService
{
    private static readonly ConditionalWeakTable<IClinicStorage, StorageAccessLock> StorageLocks = new();
    private static readonly ConcurrentDictionary<string, StorageAccessLock> FilePathLocks = new(
        OperatingSystem.IsLinux() ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase);

    private readonly IClinicStorage _storage;
    private readonly StorageAccessLock _accessLock;

    // Внедрение зависимости (DI): сервис работает через интерфейс IClinicStorage,
    // не привязываясь жёстко к конкретному способу хранения.
    public ClinicService(IClinicStorage storage)
    {
        _storage = storage ?? throw new ArgumentNullException(nameof(storage));
        _accessLock = ResolveLock(_storage);
    }

    private static StorageAccessLock ResolveLock(IClinicStorage storage)
    {
        if (storage is JsonClinicStorage jsonStorage)
        {
            return FilePathLocks.GetOrAdd(jsonStorage.StorageKey, _ => new StorageAccessLock());
        }

        return StorageLocks.GetValue(storage, _ => new StorageAccessLock());
    }

    private TResult RunRead<TResult>(Func<TResult> action)
    {
        using (_accessLock.AcquireRead())
        {
            return action();
        }
    }

    private TResult RunWrite<TResult>(Func<TResult> action)
    {
        using (_accessLock.AcquireWrite())
        {
            return action();
        }
    }

    internal async Task<TResult> RunReadAsync<TResult>(Func<TResult> action, CancellationToken cancellationToken = default)
    {
        using (await _accessLock.AcquireReadAsync(cancellationToken).ConfigureAwait(false))
        {
            return action();
        }
    }

    internal async Task<TResult> RunWriteAsync<TResult>(Func<TResult> action, CancellationToken cancellationToken = default)
    {
        using (await _accessLock.AcquireWriteAsync(cancellationToken).ConfigureAwait(false))
        {
            return action();
        }
    }

    private static string MakeId(string prefix)
    {
        return $"{prefix}-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}-{Guid.NewGuid().ToString("N")[..4]}";
    }

    public ClinicState GetState() => RunRead(() => _storage.Load());

    public ClinicState ResetState() => RunWrite(() => _storage.Reset());

    // Демонстрация полиморфизма: обходим все объекты клиники через базовый тип BaseEntity
    public List<EntitySummaryItem> GetOopSummary() => RunRead(() =>
    {
        var state = _storage.Load();
        var result = new List<EntitySummaryItem>();

        foreach (BaseEntity item in state.GetAllEntities())
        {
            result.Add(new EntitySummaryItem
            {
                Id = item.Id,
                Category = item.EntityCategory,
                Summary = item.GetShortInfo()
            });
        }

        return result;
    });

    // Демонстрация полиморфизма правил ухода за разными видами животных (PetCareRule)
    public List<PetCareSummaryItem> GetCareProtocols() => RunRead(() =>
    {
        var state = _storage.Load();
        var result = new List<PetCareSummaryItem>();

        foreach (var pet in state.Pets)
        {
            PetCareRule rule = pet.GetCareRule();
            result.Add(new PetCareSummaryItem
            {
                PetId = pet.Id,
                PetName = pet.Name,
                Species = pet.Species,
                SpeciesGroup = rule.SpeciesGroup,
                CheckupIntervalDays = rule.CheckupIntervalDays,
                RecommendedFeeRub = rule.RecommendedFeeRub,
                Advice = rule.BuildAdvice(pet)
            });
        }

        return result;
    });

    public Owner CreateOwner(CreateOwnerRequest req, out ClinicState state)
    {
        var result = RunWrite(() =>
        {
            var currentState = _storage.Load();
            var owner = new Owner(
                MakeId("own"),
                req.FullName ?? "",
                req.Phone ?? "",
                req.Email,
                req.Address,
                DateTime.Now.ToString("yyyy-MM-dd"),
                req.LoyaltyTier);

            currentState.Owners.Insert(0, owner);
            _storage.Save(currentState);
            return (Owner: owner, State: currentState);
        });

        state = result.State;
        return result.Owner;
    }

    public Pet CreatePet(CreatePatientRequest req, out ClinicState state)
    {
        var result = RunWrite(() =>
        {
            var currentState = _storage.Load();
            FindOwner(currentState, req.OwnerId);

            var pet = new Pet(
                MakeId("pet"),
                req.OwnerId ?? "",
                req.Name ?? "",
                req.Species ?? "",
                req.Breed,
                req.Color,
                req.Gender,
                req.Sterilized ?? false,
                req.BirthDate,
                req.WeightKg ?? 1.0,
                req.BloodType,
                req.MicrochipNumber,
                req.Allergies,
                req.Diet,
                req.InsurancePolicy,
                req.CageNumber,
                req.PhotoUrl,
                req.Status);

            currentState.Pets.Insert(0, pet);
            _storage.Save(currentState);
            return (Pet: pet, State: currentState);
        });

        state = result.State;
        return result.Pet;
    }

    public Pet UpdatePet(string id, UpdatePatientRequest req, out ClinicState state)
    {
        var result = RunWrite(() =>
        {
            var currentState = _storage.Load();
            var pet = FindPet(currentState, id);

            pet.UpdateProfile(req.WeightKg, req.Status, req.Allergies, req.Diet, req.CageNumber);
            _storage.Save(currentState);
            return (Pet: pet, State: currentState);
        });

        state = result.State;
        return result.Pet;
    }

    public Appointment CreateAppointment(CreateAppointmentRequest req, out ClinicState state)
    {
        var result = RunWrite(() =>
        {
            var currentState = _storage.Load();
            FindPet(currentState, req.PetId);
            FindVet(currentState, req.VeterinarianId);

            var appointment = new Appointment(
                MakeId("apt"),
                req.PetId ?? "",
                req.VeterinarianId ?? "",
                req.Date ?? "",
                req.TimeSlot ?? "",
                req.ServiceType,
                req.Reason ?? "",
                "Запланирован",
                req.Notes);

            // Проверяем, не занято ли уже это время у выбранного врача или у самого пациента
            foreach (var existing in currentState.Appointments)
            {
                if (existing.IsTimeConflict(appointment.VeterinarianId, appointment.Date, appointment.TimeSlot))
                {
                    throw new ConflictError("Выбранное время у данного врача уже занято");
                }

                if (existing.IsPetTimeConflict(appointment.PetId, appointment.Date, appointment.TimeSlot))
                {
                    throw new ConflictError("У выбранного пациента уже есть запись на это время");
                }
            }

            currentState.Appointments.Insert(0, appointment);
            _storage.Save(currentState);
            return (Appointment: appointment, State: currentState);
        });

        state = result.State;
        return result.Appointment;
    }

    public Appointment UpdateAppointmentStatus(string id, string? status, out ClinicState state)
    {
        var result = RunWrite(() =>
        {
            var currentState = _storage.Load();
            var appointment = currentState.Appointments.FirstOrDefault(a => a.Id == id)
                ?? throw new NotFoundError("Запись не найдена");

            appointment.ChangeStatus(status ?? "");
            _storage.Save(currentState);
            return (Appointment: appointment, State: currentState);
        });

        state = result.State;
        return result.Appointment;
    }

    public MedicalRecordResult CreateMedicalRecord(CreateMedicalRecordRequest req) => RunWrite(() =>
    {
        var state = _storage.Load();
        var pet = FindPet(state, req.PetId);
        FindVet(state, req.VeterinarianId);
        var owner = req.CreateInvoice == true ? FindOwner(state, pet.OwnerId) : null;

        if (req.ConsultationFeeRub.HasValue && req.ConsultationFeeRub.Value < 0)
        {
            throw new ValidationError("Стоимость приёма не может быть отрицательной.");
        }

        var prescriptions = req.Prescriptions ?? new List<PrescriptionItem>();
        var requestedByMed = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var rx in prescriptions)
        {
            if (rx is null)
            {
                throw new ValidationError("Список назначений содержит пустую позицию.");
            }

            if (rx.DurationDays <= 0)
            {
                throw new ValidationError("Длительность курса назначения должна быть больше нуля.");
            }

            if (rx.DispensedQty < 0)
            {
                throw new ValidationError("Количество выдаваемого препарата не может быть отрицательным.");
            }

            if (rx.DispensedQty > 0 || !string.IsNullOrWhiteSpace(rx.MedicationId))
            {
                var med = state.Medications.FirstOrDefault(m => m.Id == rx.MedicationId)
                    ?? throw new NotFoundError($"Препарат «{rx.MedicationName}» не найден на складе");

                if (rx.DispensedQty > 0)
                {
                    requestedByMed.TryGetValue(med.Id, out var totalRequested);
                    totalRequested += rx.DispensedQty;
                    if (totalRequested > med.StockQty)
                    {
                        throw new ValidationError($"Недостаточно препарата «{med.Name}» на складе (осталось: {med.StockQty} {med.Unit}).");
                    }
                    requestedByMed[med.Id] = totalRequested;
                }
            }
            else if (string.IsNullOrWhiteSpace(rx.MedicationName))
            {
                throw new ValidationError("Укажите препарат в назначении.");
            }
        }

        double temperatureC = req.TemperatureC ?? 38.5;
        double weight = req.WeightKg ?? pet.WeightKg;
        int heartRateBpm = req.HeartRateBpm ?? 95;

        var record = new MedicalRecord(
            MakeId("rec"),
            pet.Id,
            req.VeterinarianId ?? "",
            req.VisitDate,
            req.Complaints,
            req.Diagnosis ?? "",
            temperatureC,
            weight,
            heartRateBpm,
            req.TreatmentPlan,
            prescriptions);

        // Списываем выписанные препараты со склада и считаем их стоимость
        decimal medsTotal = 0;
        foreach (var rx in prescriptions)
        {
            if (rx.DispensedQty <= 0)
            {
                continue;
            }

            var med = state.Medications.First(m => m.Id == rx.MedicationId);
            med.Dispense(rx.DispensedQty);
            medsTotal += med.UnitPriceRub * rx.DispensedQty;
        }

        pet.UpdateWeight(weight);
        state.MedicalRecords.Insert(0, record);

        // Если включено автовыставление счёта — применяем политику скидки владельца (IDiscountPolicy)
        Invoice? invoice = null;
        if (owner != null)
        {
            IDiscountPolicy discount = owner.GetDiscountPolicy();

            decimal rawSum = (req.ConsultationFeeRub ?? 0) + medsTotal;
            decimal finalSum = discount.CalculateTotal(rawSum);

            string title = $"Осмотр: {record.Diagnosis}";
            if (prescriptions.Count > 0)
            {
                title += $" + препараты ({prescriptions.Count} поз.)";
            }
            if (discount.DiscountPercent > 0)
            {
                title += $" · скидка {discount.DiscountPercent}% ({discount.TierName})";
            }

            invoice = new Invoice(MakeId("inv"), owner.Id, pet.Id, record.VisitDate, title, finalSum, "Ожидает оплаты");
            state.Invoices.Insert(0, invoice);
        }

        _storage.Save(state);
        return new MedicalRecordResult { Record = record, Invoice = invoice, State = state };
    });

    public Vaccination CreateVaccination(CreateVaccinationRequest req, out ClinicState state)
    {
        var result = RunWrite(() =>
        {
            var currentState = _storage.Load();
            FindPet(currentState, req.PetId);
            FindVet(currentState, req.VeterinarianId);

            var vaccination = new Vaccination(
                MakeId("vac"),
                req.PetId ?? "",
                req.VeterinarianId ?? "",
                req.Kind,
                req.VaccineName ?? "",
                req.AdministeredDate,
                req.NextDueDate,
                req.BatchNumber);

            currentState.Vaccinations.Insert(0, vaccination);
            _storage.Save(currentState);
            return (Vaccination: vaccination, State: currentState);
        });

        state = result.State;
        return result.Vaccination;
    }

    public Medication CreateMedication(CreateMedicationRequest req, out ClinicState state)
    {
        var result = RunWrite(() =>
        {
            var currentState = _storage.Load();
            var med = new Medication(
                MakeId("med"),
                req.Name ?? "",
                req.ActiveIngredient ?? "",
                req.Manufacturer,
                req.Category ?? "",
                req.DosageForm,
                req.Unit,
                req.StockQty ?? 0,
                req.MinThreshold ?? 5,
                req.StorageCondition,
                req.BatchNumber,
                req.PrescriptionRequired ?? false,
                req.ExpiryDate,
                req.UnitPriceRub ?? 0);

            currentState.Medications.Insert(0, med);
            _storage.Save(currentState);
            return (Medication: med, State: currentState);
        });

        state = result.State;
        return result.Medication;
    }

    public Medication AdjustMedicationStock(string id, int delta, out ClinicState state)
    {
        var result = RunWrite(() =>
        {
            var currentState = _storage.Load();
            var med = currentState.Medications.FirstOrDefault(m => m.Id == id)
                ?? throw new NotFoundError("Препарат не найден");

            med.ChangeStock(delta);
            _storage.Save(currentState);
            return (Medication: med, State: currentState);
        });

        state = result.State;
        return result.Medication;
    }

    public LabTest CreateLabTest(CreateLabTestRequest req, out ClinicState state)
    {
        var result = RunWrite(() =>
        {
            var currentState = _storage.Load();
            FindPet(currentState, req.PetId);
            FindVet(currentState, req.VeterinarianId);

            var labTest = new LabTest(
                MakeId("lab"),
                req.PetId ?? "",
                req.VeterinarianId ?? "",
                DateTime.Now.ToString("yyyy-MM-dd"),
                req.TestType ?? "",
                req.SampleType,
                "Назначен",
                req.ResultSummary,
                false);

            currentState.LabTests.Insert(0, labTest);
            _storage.Save(currentState);
            return (LabTest: labTest, State: currentState);
        });

        state = result.State;
        return result.LabTest;
    }

    public LabTest UpdateLabTest(string id, UpdateLabTestRequest req, out ClinicState state)
    {
        var result = RunWrite(() =>
        {
            var currentState = _storage.Load();
            var labTest = currentState.LabTests.FirstOrDefault(l => l.Id == id)
                ?? throw new NotFoundError("Исследование не найдено");

            labTest.UpdateProgress(req.Status, req.ResultSummary, req.IsAbnormal);
            _storage.Save(currentState);
            return (LabTest: labTest, State: currentState);
        });

        state = result.State;
        return result.LabTest;
    }

    public InpatientTask CreateInpatientTask(CreateInpatientTaskRequest req, out ClinicState state)
    {
        var result = RunWrite(() =>
        {
            var currentState = _storage.Load();
            var pet = FindPet(currentState, req.PetId);

            if (pet.Status != "Стационар" && pet.Status != "Наблюдение")
            {
                throw new ValidationError("Процедуры стационара можно назначать только пациентам со статусом «Стационар» или «Наблюдение».");
            }

            var task = new InpatientTask(
                MakeId("inp"),
                req.PetId ?? "",
                req.Time,
                req.Procedure ?? "",
                req.Notes,
                false);

            currentState.InpatientTasks.Insert(0, task);
            _storage.Save(currentState);
            return (Task: task, State: currentState);
        });

        state = result.State;
        return result.Task;
    }

    public InpatientTask ToggleInpatientTask(string id, out ClinicState state)
    {
        var result = RunWrite(() =>
        {
            var currentState = _storage.Load();
            var task = currentState.InpatientTasks.FirstOrDefault(t => t.Id == id)
                ?? throw new NotFoundError("Задача не найдена");

            task.ToggleDone();
            _storage.Save(currentState);
            return (Task: task, State: currentState);
        });

        state = result.State;
        return result.Task;
    }

    public Invoice CreateInvoice(CreateInvoiceRequest req, out ClinicState state)
    {
        var result = RunWrite(() =>
        {
            var currentState = _storage.Load();
            var owner = FindOwner(currentState, req.OwnerId);
            var pet = FindPet(currentState, req.PetId);

            if (pet.OwnerId != owner.Id)
            {
                throw new ValidationError("Выбранный питомец не принадлежит указанному владельцу");
            }

            if (!req.AmountRub.HasValue || req.AmountRub.Value <= 0)
            {
                throw new ValidationError("Сумма счёта должна быть больше нуля.");
            }

            var invoice = new Invoice(
                MakeId("inv"),
                owner.Id,
                pet.Id,
                DateTime.Now.ToString("yyyy-MM-dd"),
                req.Title ?? "",
                req.AmountRub.Value,
                "Ожидает оплаты");

            currentState.Invoices.Insert(0, invoice);
            _storage.Save(currentState);
            return (Invoice: invoice, State: currentState);
        });

        state = result.State;
        return result.Invoice;
    }

    public Invoice UpdateInvoiceStatus(string id, string? status, out ClinicState state)
    {
        var result = RunWrite(() =>
        {
            var currentState = _storage.Load();
            var invoice = currentState.Invoices.FirstOrDefault(i => i.Id == id)
                ?? throw new NotFoundError("Счет не найден");

            invoice.ChangeStatus(status ?? "");
            _storage.Save(currentState);
            return (Invoice: invoice, State: currentState);
        });

        state = result.State;
        return result.Invoice;
    }

    private static Owner FindOwner(ClinicState state, string? ownerId)
    {
        return state.Owners.FirstOrDefault(o => o.Id == ownerId)
            ?? throw new NotFoundError("Владелец не найден");
    }

    private static Pet FindPet(ClinicState state, string? petId)
    {
        return state.Pets.FirstOrDefault(p => p.Id == petId)
            ?? throw new NotFoundError("Пациент не найден");
    }

    private static Veterinarian FindVet(ClinicState state, string? vetId)
    {
        return state.Veterinarians.FirstOrDefault(v => v.Id == vetId)
            ?? throw new NotFoundError("Ветеринарный врач не найден");
    }
}
