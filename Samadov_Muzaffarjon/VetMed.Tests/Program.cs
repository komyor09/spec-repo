using System.Text;
using VetMed.Api.Models;
using VetMed.Api.Services;
using VetMed.Api.Storage;

namespace VetMed.Tests;

internal static class Program
{
    private static int _passed;
    private static int _failed;

    private static int Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("=== Проверка ООП-кода клиники «ВетМед» (.NET 8) ===");

        Test("1. Наследование и полиморфизм (BaseEntity, Person, ClinicEvent)", TestPolymorphism);
        Test("2. Полиморфизм правил ухода за животными (PetCareRule)", TestPetCareRules);
        Test("3. Инкапсуляция и проверка ошибок склада и статусов", TestEncapsulation);
        Test("4. Иерархия ошибок ClinicError (400 / 404 / 409)", TestErrors);
        Test("5. Интерфейс скидок IDiscountPolicy (Стандарт / Забота+ / VIP)", TestDiscounts);
        Test("6. Полный сценарий: приём, списание лекарства и расчёт счёта", TestFullWorkflow);
        Test("7. Хранилище JSON: старый формат без Prescriptions и с Prescriptions: null", TestLegacyAndNullPrescriptions);
        Test("8. Хранилище JSON: сохранение, повторная загрузка и восстановление при сбое", TestStorageSaveReloadAndRecovery);
        Test("9. Валидация: отклонение пустых обязательных полей", TestEmptyRequiredFieldsRejected);
        Test("10. Валидация: отклонение недопустимых числовых значений и форматов", TestInvalidNumbersAndFormatsRejected);
        Test("11. Связи: обработка несуществующих объектов и несовпадения владельца", TestMissingRelatedEntitiesRejected);
        Test("12. Склад: защита от отрицательного остатка и некорректной выдачи", TestPharmacyStockGuards);
        Test("13. Статусы: переходы приёмов, анализов и защита от повторной оплаты", TestStatusTransitionsAndDoublePaymentGuard);
        Test("14. Рабочий сценарий: регистрация, приём, осмотр и оплата счёта", TestValidBusinessWorkflow);
        Test("15. Конкурентность: параллельные изменения разных объектов без потери данных", TestConcurrentDifferentEntitiesNoLostUpdates);
        Test("16. Конкурентность: параллельные обновления одного объекта (склад, запись, счёт)", TestConcurrentSameEntityConsistency);
        Test("17. Конкурентность: одновременные чтения и записи без взаимных блокировок", TestConcurrentReadsAndWritesNoDeadlock);
        Test("18. Конкурентность: совместная работа сброса и операций изменения", TestConcurrentResetAndMutations);
        Test("19. Стационар: назначение процедур только для «Стационар» и «Наблюдение»", TestInpatientStatusGuard);

        Console.WriteLine();
        Console.WriteLine($"Итого: пройдено {_passed}, ошибок {_failed}");
        return _failed == 0 ? 0 : 1;
    }

    private static void TestPolymorphism()
    {
        var owner = new Owner("own-1", "Анна Соколова", "+79990001122", null, null, null, "VIP-полис");
        var vet = new Veterinarian("vet-1", "Др. Мария Ковалёва", "Терапевт", "Каб. 102", 9, "Пн-Пт");
        var pet = new Pet("pet-1", owner.Id, "Оливер", "Собака", "Ретривер", null, "Самец", true, null, 29.4, null, null, null, null, null, null, null, "Здоров");

        // Полиморфизм: складываем разные классы в один список BaseEntity
        var entities = new List<BaseEntity> { owner, vet, pet };
        foreach (BaseEntity item in entities)
        {
            Check(!string.IsNullOrWhiteSpace(item.GetShortInfo()), "GetShortInfo() не должен быть пустым");
        }

        var people = new List<Person> { owner, vet };
        Check(people[0].GetRoleInfo().Contains("VIP-полис"), "У владельца должен отображаться полис");
        Check(people[1].GetRoleInfo().Contains("Каб. 102"), "У врача должен отображаться кабинет");
    }

    private static void TestPetCareRules()
    {
        PetCareRule dogRule = PetCareRule.ForSpecies("Собака");
        PetCareRule catRule = PetCareRule.ForSpecies("Кошка");
        PetCareRule birdRule = PetCareRule.ForSpecies("Птица");

        Check(dogRule is DogCareRule && dogRule.RecommendedFeeRub == 1800, "Для собаки выбирается DogCareRule");
        Check(catRule is CatCareRule && catRule.RecommendedFeeRub == 1600, "Для кошки выбирается CatCareRule");
        Check(birdRule is ExoticCareRule && birdRule.CheckupIntervalDays == 120, "Для птицы выбирается ExoticCareRule");
    }

    private static void TestEncapsulation()
    {
        var med = new Medication("med-1", "Синулокс", "Амоксициллин", "Zoetis", "Антибиотики", "Табл.", "уп.", 3, 5, "До +25", "LOT-1", true, "2027-08-01", 680);
        med.Dispense(2);
        Check(med.StockQty == 1, "После списания 2 из 3 должен остаться 1");

        ExpectError<ValidationError>(() => med.Dispense(5), "Нельзя списать больше остатка на складе");
        ExpectError<ValidationError>(() => med.ChangeStock(-10), "Остаток не может стать отрицательным");

        var apt = new Appointment("apt-1", "pet-1", "vet-1", "2026-12-01", "11:00", null, "Осмотр");
        ExpectError<ValidationError>(() => apt.ChangeStatus("НеверныйСтатус"), "Неверный статус должен вызывать ошибку");
    }

    private static void TestErrors()
    {
        ClinicError e400 = new ValidationError("Ошибка 400");
        ClinicError e404 = new NotFoundError("Ошибка 404");
        ClinicError e409 = new ConflictError("Ошибка 409");

        Check(e400.StatusCode == 400 && e404.StatusCode == 404 && e409.StatusCode == 409, "Коды ошибок должны быть 400, 404, 409");
    }

    private static void TestDiscounts()
    {
        IDiscountPolicy vip = DiscountFactory.GetByTier("VIP-полис");
        IDiscountPolicy care = DiscountFactory.GetByTier("Забота+");
        IDiscountPolicy std = DiscountFactory.GetByTier("Стандарт");

        Check(vip.CalculateTotal(1000) == 900, "VIP должен давать скидку 10%");
        Check(care.CalculateTotal(1000) == 950, "Забота+ должен давать скидку 5%");
        Check(std.CalculateTotal(1000) == 1000, "Стандарт без скидки");
    }

    private static void TestFullWorkflow()
    {
        var storage = new MemoryStorage();
        var service = new ClinicService(storage);

        // Проверка конфликта расписания (409)
        ExpectError<ConflictError>(() => service.CreateAppointment(new CreateAppointmentRequest
        {
            PetId = "pet-1",
            VeterinarianId = "vet-3",
            Date = "2026-11-22",
            TimeSlot = "13:30",
            Reason = "Повторный приём"
        }, out _), "Занятое время у врача должно вызывать ConflictError");

        // Создание осмотра с выпиской Синулокса (680 р) + приём (1800 р) со скидкой 10% (VIP) -> 2232 р
        var res = service.CreateMedicalRecord(new CreateMedicalRecordRequest
        {
            PetId = "pet-1",
            VeterinarianId = "vet-1",
            Diagnosis = "Контрольный осмотр",
            WeightKg = 29.8,
            CreateInvoice = true,
            ConsultationFeeRub = 1800,
            Prescriptions = new List<PrescriptionItem>
            {
                new PrescriptionItem { MedicationId = "med-1", MedicationName = "Синулокс 50 мг", Dosage = "1 табл", Frequency = "2 р/д", DurationDays = 5, DispensedQty = 1 }
            }
        });

        Check(res.Invoice != null && res.Invoice.AmountRub == 2232, "Сумма счёта с VIP-скидкой должна быть 2232 руб.");
        Check(res.State.Medications.First(m => m.Id == "med-1").StockQty == 23, "Остаток Синулокса должен уменьшиться с 24 до 23");
    }

    private static void TestLegacyAndNullPrescriptions()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"vetmed-json-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        var tempFile = Path.Combine(tempDir, "clinic-db.json");

        try
        {
            const string legacyJson = """
            {
              "owners": [
                { "id": "own-test", "fullName": "Тест Владелец", "phone": "+79990000001", "loyaltyTier": "Стандарт" }
              ],
              "veterinarians": [
                { "id": "vet-test", "fullName": "Др. Тест", "specialization": "Терапевт", "cabinet": "101", "experienceYears": 5, "workDays": "Пн-Пт" }
              ],
              "pets": [
                { "id": "pet-test", "ownerId": "own-test", "name": "Рекс", "species": "Собака", "weightKg": 12.5, "status": "Здоров" }
              ],
              "medicalRecords": [
                {
                  "id": "rec-no-rx",
                  "petId": "pet-test",
                  "veterinarianId": "vet-test",
                  "visitDate": "2026-11-20",
                  "diagnosis": "Старая запись без prescriptions"
                },
                {
                  "id": "rec-null-rx",
                  "petId": "pet-test",
                  "veterinarianId": "vet-test",
                  "visitDate": "2026-11-21",
                  "diagnosis": "Запись с null prescriptions",
                  "prescriptions": null
                },
                {
                  "id": "rec-null-item",
                  "petId": "pet-test",
                  "veterinarianId": "vet-test",
                  "visitDate": "2026-11-22",
                  "diagnosis": "Запись с null-элементом",
                  "prescriptions": [
                    null,
                    { "medicationId": "med-1", "medicationName": "Синулокс", "dosage": "1 табл", "frequency": "2 р/д", "durationDays": 5, "dispensedQty": 1 }
                  ]
                }
              ]
            }
            """;

            File.WriteAllText(tempFile, legacyJson, Encoding.UTF8);

            var storage = JsonClinicStorage.CreateForFile(tempFile);
            var loaded = storage.Load();

            Check(loaded.Owners.Count == 1 && loaded.Owners[0].Id == "own-test", "Корректная база не должна заменяться SeedData");
            Check(loaded.MedicalRecords.Count == 3, "Все 3 медицинские записи должны загрузиться");

            var recNoRx = loaded.MedicalRecords.First(r => r.Id == "rec-no-rx");
            var recNullRx = loaded.MedicalRecords.First(r => r.Id == "rec-null-rx");
            var recNullItem = loaded.MedicalRecords.First(r => r.Id == "rec-null-item");

            Check(recNoRx.Prescriptions != null && recNoRx.Prescriptions.Count == 0, "Отсутствующее свойство prescriptions должно давать пустой список");
            Check(recNullRx.Prescriptions != null && recNullRx.Prescriptions.Count == 0, "Явное prescriptions: null должно заменяться пустым списком");
            Check(recNullItem.Prescriptions != null && recNullItem.Prescriptions.Count == 1, "Null-элементы внутри prescriptions должны удаляться");
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }

    private static void TestStorageSaveReloadAndRecovery()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"vetmed-save-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        var tempFile = Path.Combine(tempDir, "clinic-db.json");

        try
        {
            var storage = JsonClinicStorage.CreateForFile(tempFile);
            var service = new ClinicService(storage);

            var res = service.CreateMedicalRecord(new CreateMedicalRecordRequest
            {
                PetId = "pet-1",
                VeterinarianId = "vet-1",
                Diagnosis = "Тестовая запись для проверки хранения",
                WeightKg = 29.5,
                Prescriptions = new List<PrescriptionItem>
                {
                    new PrescriptionItem { MedicationId = "med-1", MedicationName = "Синулокс 50 мг", Dosage = "1 табл", Frequency = "2 р/д", DurationDays = 5, DispensedQty = 1 }
                }
            });

            var reloaded = JsonClinicStorage.CreateForFile(tempFile).Load();
            var savedRecord = reloaded.MedicalRecords.FirstOrDefault(r => r.Id == res.Record.Id)
                ?? throw new Exception("Сохранённая медицинская запись должна загружаться повторно");
            Check(savedRecord.Prescriptions.Count == 1, "Список Prescriptions должен сохраняться и загружаться");
            Check(savedRecord.Prescriptions[0].MedicationName == "Синулокс 50 мг", "Поля PrescriptionItem должны сохраняться без искажений");

            File.WriteAllText(tempFile, "{ broken json", Encoding.UTF8);
            var recovered = storage.Load();
            Check(recovered.Pets.Count > 0 && recovered.Owners.Count > 0, "При повреждении JSON должна выполняться загрузка SeedData");
            Check(Directory.GetFiles(tempDir, "clinic-db.backup-*.json").Length == 1, "Должна создаваться резервная копия повреждённого файла");
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }

    private static void TestEmptyRequiredFieldsRejected()
    {
        var service = new ClinicService(new MemoryStorage());

        ExpectError<ValidationError>(() => service.CreateOwner(new CreateOwnerRequest
        {
            FullName = "   ",
            Phone = "+79991112233"
        }, out _), "Пустое ФИО владельца должно отклоняться");

        ExpectError<ValidationError>(() => service.CreateOwner(new CreateOwnerRequest
        {
            FullName = "Иван Петров",
            Phone = "   "
        }, out _), "Пустой телефон владельца должен отклоняться");

        ExpectError<ValidationError>(() => service.CreatePet(new CreatePatientRequest
        {
            OwnerId = "own-1",
            Name = "   ",
            Species = "Кошка",
            WeightKg = 4.2
        }, out _), "Пустая кличка питомца должно отклоняться");

        ExpectError<ValidationError>(() => service.CreateAppointment(new CreateAppointmentRequest
        {
            PetId = "pet-1",
            VeterinarianId = "vet-1",
            Date = "2026-12-10",
            TimeSlot = "10:00",
            Reason = "   "
        }, out _), "Пустая причина приёма должна отклоняться");

        ExpectError<ValidationError>(() => service.CreateMedicalRecord(new CreateMedicalRecordRequest
        {
            PetId = "pet-1",
            VeterinarianId = "vet-1",
            Diagnosis = "   "
        }), "Пустой диагноз должен отклоняться");

        ExpectError<ValidationError>(() => service.CreateMedication(new CreateMedicationRequest
        {
            Name = "   ",
            ActiveIngredient = "Амоксициллин",
            Category = "Антибиотики"
        }, out _), "Пустое название препарата должно отклоняться");

        ExpectError<ValidationError>(() => service.CreateInvoice(new CreateInvoiceRequest
        {
            OwnerId = "own-1",
            PetId = "pet-1",
            Title = "   ",
            AmountRub = 1500
        }, out _), "Пустое описание счёта должно отклоняться");
    }

    private static void TestInvalidNumbersAndFormatsRejected()
    {
        var service = new ClinicService(new MemoryStorage());

        ExpectError<ValidationError>(() => service.CreateOwner(new CreateOwnerRequest
        {
            FullName = "Мария Иванова",
            Phone = "abc",
            Email = "bad-email"
        }, out _), "Некорректный телефон/email должны отклоняться");

        ExpectError<ValidationError>(() => service.CreatePet(new CreatePatientRequest
        {
            OwnerId = "own-1",
            Name = "Бадди",
            Species = "Собака",
            WeightKg = 0
        }, out _), "Нулевой вес питомца должен отклоняться");

        ExpectError<ValidationError>(() => service.UpdatePet("pet-1", new UpdatePatientRequest
        {
            WeightKg = -3.5
        }, out _), "Отрицательный вес при обновлении должен отклоняться");

        ExpectError<ValidationError>(() => service.CreateAppointment(new CreateAppointmentRequest
        {
            PetId = "pet-1",
            VeterinarianId = "vet-1",
            Date = "2026-99-99",
            TimeSlot = "10:00",
            Reason = "Осмотр"
        }, out _), "Некорректная дата приёма должна отклоняться");

        ExpectError<ValidationError>(() => service.CreateAppointment(new CreateAppointmentRequest
        {
            PetId = "pet-1",
            VeterinarianId = "vet-1",
            Date = "2026-12-10",
            TimeSlot = "25:99",
            Reason = "Осмотр"
        }, out _), "Некорректное время приёма должно отклоняться");

        ExpectError<ValidationError>(() => service.CreateMedicalRecord(new CreateMedicalRecordRequest
        {
            PetId = "pet-1",
            VeterinarianId = "vet-1",
            Diagnosis = "Гастрит",
            TemperatureC = 55.0
        }), "Заведомо нереалистичная температура должна отклоняться");

        ExpectError<ValidationError>(() => service.CreateMedicalRecord(new CreateMedicalRecordRequest
        {
            PetId = "pet-1",
            VeterinarianId = "vet-1",
            Diagnosis = "Гастрит",
            HeartRateBpm = 0
        }), "Нулевая ЧСС должна отклоняться");

        ExpectError<ValidationError>(() => service.CreateVaccination(new CreateVaccinationRequest
        {
            PetId = "pet-1",
            VeterinarianId = "vet-1",
            VaccineName = "Нобивак",
            AdministeredDate = "2026-12-10",
            NextDueDate = "2026-12-01"
        }, out _), "Дата следующей вакцинации раньше даты введения должна отклоняться");

        ExpectError<ValidationError>(() => service.CreateInvoice(new CreateInvoiceRequest
        {
            OwnerId = "own-1",
            PetId = "pet-1",
            Title = "Осмотр",
            AmountRub = 0
        }, out _), "Нулевая сумма счёта должна отклоняться");
    }

    private static void TestMissingRelatedEntitiesRejected()
    {
        var service = new ClinicService(new MemoryStorage());

        ExpectError<NotFoundError>(() => service.CreatePet(new CreatePatientRequest
        {
            OwnerId = "own-missing",
            Name = "Снежок",
            Species = "Кошка",
            WeightKg = 4.0
        }, out _), "Регистрация питомца с несуществующим владельцем должна возвращать NotFoundError");

        ExpectError<NotFoundError>(() => service.CreateAppointment(new CreateAppointmentRequest
        {
            PetId = "pet-missing",
            VeterinarianId = "vet-1",
            Date = "2026-12-10",
            TimeSlot = "10:00",
            Reason = "Осмотр"
        }, out _), "Запись с несуществующим питомцем должна возвращать NotFoundError");

        ExpectError<NotFoundError>(() => service.CreateAppointment(new CreateAppointmentRequest
        {
            PetId = "pet-1",
            VeterinarianId = "vet-missing",
            Date = "2026-12-10",
            TimeSlot = "10:00",
            Reason = "Осмотр"
        }, out _), "Запись с несуществующим врачом должна возвращать NotFoundError");

        ExpectError<NotFoundError>(() => service.CreateMedicalRecord(new CreateMedicalRecordRequest
        {
            PetId = "pet-1",
            VeterinarianId = "vet-1",
            Diagnosis = "Отит",
            Prescriptions = new List<PrescriptionItem>
            {
                new PrescriptionItem { MedicationId = "med-missing", MedicationName = "Неизвестный препарат", Dosage = "1", Frequency = "1 р/д", DurationDays = 5, DispensedQty = 1 }
            }
        }), "Назначение несуществующего препарата должно возвращать NotFoundError");

        ExpectError<ValidationError>(() => service.CreateInvoice(new CreateInvoiceRequest
        {
            OwnerId = "own-2",
            PetId = "pet-1",
            Title = "Осмотр",
            AmountRub = 1500
        }, out _), "Счёт с чужим владельцем питомца должен отклоняться");
    }

    private static void TestPharmacyStockGuards()
    {
        var storage = new MemoryStorage();
        var service = new ClinicService(storage);

        ExpectError<ValidationError>(() => service.CreateMedication(new CreateMedicationRequest
        {
            Name = "ТестПрепарат",
            ActiveIngredient = "Вещество",
            Category = "Антибиотики",
            StockQty = -5,
            MinThreshold = 5,
            UnitPriceRub = 500
        }, out _), "Отрицательный начальный остаток должен отклоняться");

        ExpectError<ValidationError>(() => service.AdjustMedicationStock("med-1", 0, out _),
            "Нулевое изменение остатка должно отклоняться");

        ExpectError<ValidationError>(() => service.AdjustMedicationStock("med-1", -999, out _),
            "Списание больше текущего остатка должно отклоняться");

        int stockBefore = service.GetState().Medications.First(m => m.Id == "med-1").StockQty;
        ExpectError<ValidationError>(() => service.CreateMedicalRecord(new CreateMedicalRecordRequest
        {
            PetId = "pet-1",
            VeterinarianId = "vet-1",
            Diagnosis = "Тест списания",
            Prescriptions = new List<PrescriptionItem>
            {
                new PrescriptionItem { MedicationId = "med-1", MedicationName = "Синулокс 50 мг", Dosage = "1", Frequency = "2 р/д", DurationDays = 5, DispensedQty = 1 },
                new PrescriptionItem { MedicationId = "med-5", MedicationName = "Мелоксикам Вет", Dosage = "1", Frequency = "1 р/д", DurationDays = 5, DispensedQty = 999 }
            }
        }), "Выдача больше остатка должна отклоняться без частичного списания");

        int stockAfter = service.GetState().Medications.First(m => m.Id == "med-1").StockQty;
        Check(stockAfter == stockBefore, "При ошибке в одном из назначений остатки других препаратов не должны изменяться");

        ExpectError<ValidationError>(() => service.CreateMedicalRecord(new CreateMedicalRecordRequest
        {
            PetId = "pet-1",
            VeterinarianId = "vet-1",
            Diagnosis = "Тест отрицательного количества",
            Prescriptions = new List<PrescriptionItem>
            {
                new PrescriptionItem { MedicationId = "med-1", MedicationName = "Синулокс 50 мг", Dosage = "1", Frequency = "2 р/д", DurationDays = 5, DispensedQty = -1 }
            }
        }), "Отрицательное количество выдачи в рецепте должно отклоняться");
    }

    private static void TestStatusTransitionsAndDoublePaymentGuard()
    {
        var service = new ClinicService(new MemoryStorage());

        // Завершённый и отменённый приёмы нельзя возвращать в работу
        ExpectError<ConflictError>(() => service.UpdateAppointmentStatus("apt-1", "На приеме", out _),
            "Завершённый приём нельзя снова перевести в статус «На приеме»");
        ExpectError<ConflictError>(() => service.UpdateAppointmentStatus("apt-3", "Завершен", out _),
            "Нельзя завершить приём напрямую из статуса «Запланирован»");

        // Конфликт времени для одного и того же пациента
        ExpectError<ConflictError>(() => service.CreateAppointment(new CreateAppointmentRequest
        {
            PetId = "pet-4",
            VeterinarianId = "vet-1",
            Date = "2026-11-22",
            TimeSlot = "13:30",
            Reason = "Параллельный приём"
        }, out _), "Нельзя записать одного пациента к разным врачам на одно и то же время");

        // Защита от повторной оплаты уже оплаченного счёта (inv-1 уже Оплачен в SeedData)
        ExpectError<ConflictError>(() => service.UpdateInvoiceStatus("inv-1", "Оплачен", out _),
            "Повторная оплата уже оплаченного счёта должна отклоняться как ConflictError");
        ExpectError<ConflictError>(() => service.UpdateInvoiceStatus("inv-1", "Отменен", out _),
            "Нельзя отменить уже оплаченный счёт");

        // Ожидающий счёт можно оплатить один раз, но второй раз — уже ошибка
        service.UpdateInvoiceStatus("inv-3", "Оплачен", out _);
        ExpectError<ConflictError>(() => service.UpdateInvoiceStatus("inv-3", "Оплачен", out _),
            "Повторный перевод только что оплаченного счёта в «Оплачен» должен отклоняться");
    }

    private static void TestValidBusinessWorkflow()
    {
        var service = new ClinicService(new MemoryStorage());

        var owner = service.CreateOwner(new CreateOwnerRequest
        {
            FullName = "Екатерина Новикова",
            Phone = "+7 (916) 555-44-33",
            Email = "novikova@example.ru",
            LoyaltyTier = "Забота+"
        }, out _);

        var pet = service.CreatePet(new CreatePatientRequest
        {
            OwnerId = owner.Id,
            Name = "Луна",
            Species = "Кошка",
            Gender = "Самка",
            BirthDate = "2023-06-15",
            WeightKg = 4.1,
            Status = "Здоров"
        }, out _);

        var apt = service.CreateAppointment(new CreateAppointmentRequest
        {
            PetId = pet.Id,
            VeterinarianId = "vet-1",
            Date = "2026-12-15",
            TimeSlot = "9:30",
            ServiceType = "Первичный осмотр",
            Reason = "Профилактический осмотр"
        }, out _);
        Check(apt.TimeSlot == "09:30", "Время приёма должно нормализоваться к формату ЧЧ:ММ");

        service.UpdateAppointmentStatus(apt.Id, "На приеме", out _);
        var doneApt = service.UpdateAppointmentStatus(apt.Id, "Завершен", out _);
        Check(doneApt.Status == "Завершен", "Допустимая цепочка статусов приёма должна успешно завершаться");

        var medResult = service.CreateMedicalRecord(new CreateMedicalRecordRequest
        {
            PetId = pet.Id,
            VeterinarianId = "vet-1",
            VisitDate = "2026-12-15",
            Diagnosis = "Клинически здорова",
            TemperatureC = 38.6,
            WeightKg = 4.2,
            HeartRateBpm = 140,
            CreateInvoice = true,
            ConsultationFeeRub = 1600,
            Prescriptions = new List<PrescriptionItem>
            {
                new PrescriptionItem { MedicationId = "med-11", MedicationName = "Мильбемакс для кошек", Dosage = "1 табл", Frequency = "Однократно", DurationDays = 1, DispensedQty = 1 }
            }
        });

        Check(medResult.Invoice != null && medResult.Invoice.Status == "Ожидает оплаты",
            "При осмотре должен создаваться неоплаченный счёт");
        service.UpdateInvoiceStatus(medResult.Invoice!.Id, "Оплачен", out var finalState);
        Check(finalState.Invoices.First(i => i.Id == medResult.Invoice.Id).Status == "Оплачен",
            "Счёт должен переходить в статус «Оплачен» при первой оплате");
        Check(finalState.Medications.First(m => m.Id == "med-11").StockQty == 20,
            "Остаток Мильбемакса должен корректно уменьшиться с 21 до 20");
    }

    private static void TestConcurrentDifferentEntitiesNoLostUpdates()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"vetmed-conc-diff-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        var tempFile = Path.Combine(tempDir, "clinic-db.json");

        try
        {
            var initialStorage = JsonClinicStorage.CreateForFile(tempFile);
            var initialState = initialStorage.Load();
            int initialOwners = initialState.Owners.Count;
            int initialMeds = initialState.Medications.Count;
            int initialTasks = initialState.InpatientTasks.Count;

            const int ownersToCreate = 6;
            const int medsToCreate = 6;
            const int tasksToCreate = 6;

            var startGate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var jobs = new List<Task>();

            for (int i = 0; i < ownersToCreate; i++)
            {
                int index = i;
                jobs.Add(Task.Run(async () =>
                {
                    await startGate.Task;
                    var service = new ClinicService(JsonClinicStorage.CreateForFile(tempFile));
                    service.CreateOwner(new CreateOwnerRequest
                    {
                        FullName = $"Параллельный владелец #{index}",
                        Phone = $"+799900010{index:D2}",
                        LoyaltyTier = "Стандарт"
                    }, out _);
                }));
            }

            for (int i = 0; i < medsToCreate; i++)
            {
                int index = i;
                jobs.Add(Task.Run(async () =>
                {
                    await startGate.Task;
                    var service = new ClinicService(JsonClinicStorage.CreateForFile(tempFile));
                    service.CreateMedication(new CreateMedicationRequest
                    {
                        Name = $"Параллельный препарат #{index}",
                        ActiveIngredient = "Тестовое вещество",
                        Category = "Антибиотики",
                        StockQty = 10,
                        MinThreshold = 2,
                        UnitPriceRub = 350
                    }, out _);
                }));
            }

            for (int i = 0; i < tasksToCreate; i++)
            {
                int index = i;
                jobs.Add(Task.Run(async () =>
                {
                    await startGate.Task;
                    var service = new ClinicService(JsonClinicStorage.CreateForFile(tempFile));
                    service.CreateInpatientTask(new CreateInpatientTaskRequest
                    {
                        PetId = "pet-1",
                        Time = $"1{index}:00",
                        Procedure = $"Параллельная процедура #{index}"
                    }, out _);
                }));
            }

            startGate.SetResult();
            bool completed = Task.WaitAll(jobs.ToArray(), TimeSpan.FromSeconds(15));
            Check(completed, "Параллельные операции создания разных объектов должны завершиться без взаимной блокировки");

            var reloaded = JsonClinicStorage.CreateForFile(tempFile).Load();
            Check(reloaded.Owners.Count == initialOwners + ownersToCreate,
                $"Все {ownersToCreate} параллельно созданных владельцев должны сохраниться без потерь");
            Check(reloaded.Medications.Count == initialMeds + medsToCreate,
                $"Все {medsToCreate} параллельно созданных препаратов должны сохраниться без потерь");
            Check(reloaded.InpatientTasks.Count == initialTasks + tasksToCreate,
                $"Все {tasksToCreate} параллельно созданных задач стационара должны сохраниться без потерь");
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }

    private static void TestConcurrentSameEntityConsistency()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"vetmed-conc-same-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        var tempFile = Path.Combine(tempDir, "clinic-db.json");

        try
        {
            var initialState = JsonClinicStorage.CreateForFile(tempFile).Load();
            int initialMedStock = initialState.Medications.First(m => m.Id == "med-1").StockQty;

            // 1. Параллельное пополнение и списание одного препарата
            const int plusOps = 12;
            const int minusOps = 6;
            var stockGate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var stockTasks = new List<Task>();

            for (int i = 0; i < plusOps; i++)
            {
                stockTasks.Add(Task.Run(async () =>
                {
                    await stockGate.Task;
                    var service = new ClinicService(JsonClinicStorage.CreateForFile(tempFile));
                    service.AdjustMedicationStock("med-1", 1, out _);
                }));
            }

            for (int i = 0; i < minusOps; i++)
            {
                stockTasks.Add(Task.Run(async () =>
                {
                    await stockGate.Task;
                    var service = new ClinicService(JsonClinicStorage.CreateForFile(tempFile));
                    service.AdjustMedicationStock("med-1", -1, out _);
                }));
            }

            stockGate.SetResult();
            Check(Task.WaitAll(stockTasks.ToArray(), TimeSpan.FromSeconds(15)),
                "Параллельные изменения остатка одного препарата должны завершиться без deadlock");

            var afterStockState = JsonClinicStorage.CreateForFile(tempFile).Load();
            int expectedStock = initialMedStock + plusOps - minusOps;
            int actualStock = afterStockState.Medications.First(m => m.Id == "med-1").StockQty;
            Check(actualStock == expectedStock,
                $"Итоговый остаток препарата должен быть {expectedStock}, фактически {actualStock}");

            // 2. Гонка за один слот записи у врача: победить должен ровно 1 запрос
            const int bookingAttempts = 8;
            int bookingWins = 0;
            int bookingConflicts = 0;
            var bookingGate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var bookingTasks = new List<Task>();

            for (int i = 0; i < bookingAttempts; i++)
            {
                int idx = i;
                bookingTasks.Add(Task.Run(async () =>
                {
                    await bookingGate.Task;
                    var service = new ClinicService(JsonClinicStorage.CreateForFile(tempFile));
                    try
                    {
                        service.CreateAppointment(new CreateAppointmentRequest
                        {
                            PetId = idx % 2 == 0 ? "pet-1" : "pet-2",
                            VeterinarianId = "vet-1",
                            Date = "2026-12-22",
                            TimeSlot = "14:00",
                            Reason = $"Гонка записи #{idx}"
                        }, out _);
                        Interlocked.Increment(ref bookingWins);
                    }
                    catch (ConflictError)
                    {
                        Interlocked.Increment(ref bookingConflicts);
                    }
                }));
            }

            bookingGate.SetResult();
            Check(Task.WaitAll(bookingTasks.ToArray(), TimeSpan.FromSeconds(15)),
                "Параллельные попытки записи на один слот должны завершиться вовремя");
            Check(bookingWins == 1 && bookingConflicts == bookingAttempts - 1,
                $"На один слот должна пройти ровно 1 запись (успехов: {bookingWins}, конфликтов: {bookingConflicts})");

            // 3. Гонка повторной оплаты одного счёта (inv-3 в SeedData ожидает оплаты)
            const int payAttempts = 8;
            int payWins = 0;
            int payConflicts = 0;
            var payGate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var payTasks = new List<Task>();

            for (int i = 0; i < payAttempts; i++)
            {
                payTasks.Add(Task.Run(async () =>
                {
                    await payGate.Task;
                    var service = new ClinicService(JsonClinicStorage.CreateForFile(tempFile));
                    try
                    {
                        service.UpdateInvoiceStatus("inv-3", "Оплачен", out _);
                        Interlocked.Increment(ref payWins);
                    }
                    catch (ConflictError)
                    {
                        Interlocked.Increment(ref payConflicts);
                    }
                }));
            }

            payGate.SetResult();
            Check(Task.WaitAll(payTasks.ToArray(), TimeSpan.FromSeconds(15)),
                "Параллельные попытки оплаты одного счёта должны завершиться вовремя");
            Check(payWins == 1 && payConflicts == payAttempts - 1,
                $"Оплата одного счёта должна пройти ровно 1 раз (успехов: {payWins}, конфликтов: {payConflicts})");
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }

    private static void TestConcurrentReadsAndWritesNoDeadlock()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"vetmed-conc-rw-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        var tempFile = Path.Combine(tempDir, "clinic-db.json");

        try
        {
            var sharedStorage = JsonClinicStorage.CreateForFile(tempFile);
            int initialStock = sharedStorage.Load().Medications.First(m => m.Id == "med-2").StockQty;

            const int writerCount = 10;
            const int readerCount = 16;
            const int readsPerReader = 5;

            var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var tasks = new List<Task>();

            for (int i = 0; i < writerCount; i++)
            {
                int idx = i;
                tasks.Add(Task.Run(async () =>
                {
                    await gate.Task;
                    var service = new ClinicService(sharedStorage);
                    service.AdjustMedicationStock("med-2", 1, out _);
                    service.CreateOwner(new CreateOwnerRequest
                    {
                        FullName = $"Читатель-Писатель #{idx}",
                        Phone = $"+799955500{idx:D2}"
                    }, out _);
                }));
            }

            for (int r = 0; r < readerCount; r++)
            {
                tasks.Add(Task.Run(async () =>
                {
                    await gate.Task;
                    var service = new ClinicService(sharedStorage);
                    for (int step = 0; step < readsPerReader; step++)
                    {
                        var state = service.GetState();
                        var summary = service.GetOopSummary();
                        var protocols = service.GetCareProtocols();
                        Check(state.Pets.Count > 0 && summary.Count > 0 && protocols.Count > 0,
                            "Параллельное чтение не должно возвращать пустое или повреждённое состояние");
                    }
                }));
            }

            gate.SetResult();
            Check(Task.WaitAll(tasks.ToArray(), TimeSpan.FromSeconds(15)),
                "Одновременные чтения и записи должны завершиться без взаимных блокировок");

            var finalState = JsonClinicStorage.CreateForFile(tempFile).Load();
            int actualStock = finalState.Medications.First(m => m.Id == "med-2").StockQty;
            Check(actualStock == initialStock + writerCount,
                $"После {writerCount} записей при параллельном чтении остаток med-2 должен быть {initialStock + writerCount}, фактически {actualStock}");
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }

    private static void TestConcurrentResetAndMutations()
    {
        var service = new ClinicService(new MemoryStorage());
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var tasks = new List<Task>();

        for (int i = 0; i < 6; i++)
        {
            tasks.Add(Task.Run(async () =>
            {
                await gate.Task;
                service.AdjustMedicationStock("med-1", 1, out _);
            }));
        }

        for (int i = 0; i < 2; i++)
        {
            tasks.Add(Task.Run(async () =>
            {
                await gate.Task;
                service.ResetState();
            }));
        }

        for (int i = 0; i < 6; i++)
        {
            tasks.Add(Task.Run(async () =>
            {
                await gate.Task;
                var summary = service.GetOopSummary();
                var protocols = service.GetCareProtocols();
                Check(summary.Count > 0 && protocols.Count > 0,
                    "Чтения во время параллельного сброса должны оставаться согласованными");
            }));
        }

        gate.SetResult();
        Check(Task.WaitAll(tasks.ToArray(), TimeSpan.FromSeconds(15)),
            "Параллельный ResetState с чтениями и записями должен завершиться без взаимной блокировки");

        var finalState = service.GetState();
        Check(finalState.Pets.Count > 0 && finalState.Owners.Count > 0,
            "После параллельного ResetState база должна оставаться в корректном состоянии");
    }

    private static void TestInpatientStatusGuard()
    {
        var service = new ClinicService(new MemoryStorage());

        ExpectError<ValidationError>(() => service.CreateInpatientTask(new CreateInpatientTaskRequest
        {
            PetId = "pet-2", // статус «Здоров» в SeedData
            Time = "16:00",
            Procedure = "Контроль температуры"
        }, out _), "Нельзя назначать процедуры стационара питомцу со статусом «Здоров»");

        var task = service.CreateInpatientTask(new CreateInpatientTaskRequest
        {
            PetId = "pet-1", // статус «Наблюдение» в SeedData
            Time = "17:00",
            Procedure = "Инфузия 30 мл"
        }, out _);
        Check(task.PetId == "pet-1", "Процедура должна создаваться для питомца под наблюдением/в стационаре");
    }

    private static void Test(string title, Action run)
    {
        try
        {
            run();
            _passed++;
            Console.WriteLine($"[OK] {title}");
        }
        catch (Exception ex)
        {
            _failed++;
            Console.WriteLine($"[FAIL] {title}: {ex.Message}");
        }
    }

    private static void Check(bool ok, string error)
    {
        if (!ok) throw new Exception(error);
    }

    private static void ExpectError<T>(Action action, string error) where T : Exception
    {
        try
        {
            action();
        }
        catch (T)
        {
            return;
        }
        throw new Exception(error);
    }

    // Тестовое хранилище в оперативной памяти (чтобы не менять реальный clinic-db.json)
    private class MemoryStorage : IClinicStorage
    {
        private ClinicState _state = SeedData.Create();
        public ClinicState Load() => _state;
        public void Save(ClinicState state) => _state = state;
        public ClinicState Reset() => _state = SeedData.Create();
    }
}
