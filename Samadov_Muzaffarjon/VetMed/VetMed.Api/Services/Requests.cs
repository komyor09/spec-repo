using VetMed.Api.Models;

namespace VetMed.Api.Services;

// Обычные классы входных данных (DTO) для запросов от интерфейса
public class CreateOwnerRequest
{
    public string? FullName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? LoyaltyTier { get; set; }
}

public class CreatePatientRequest
{
    public string? OwnerId { get; set; }
    public string? Name { get; set; }
    public string? Species { get; set; }
    public string? Breed { get; set; }
    public string? Color { get; set; }
    public string? Gender { get; set; }
    public bool? Sterilized { get; set; }
    public string? BirthDate { get; set; }
    public double? WeightKg { get; set; }
    public string? BloodType { get; set; }
    public string? MicrochipNumber { get; set; }
    public string? Allergies { get; set; }
    public string? Diet { get; set; }
    public string? InsurancePolicy { get; set; }
    public string? CageNumber { get; set; }
    public string? PhotoUrl { get; set; }
    public string? Status { get; set; }
}

public class UpdatePatientRequest
{
    public double? WeightKg { get; set; }
    public string? Status { get; set; }
    public string? Allergies { get; set; }
    public string? Diet { get; set; }
    public string? CageNumber { get; set; }
}

public class CreateAppointmentRequest
{
    public string? PetId { get; set; }
    public string? VeterinarianId { get; set; }
    public string? Date { get; set; }
    public string? TimeSlot { get; set; }
    public string? ServiceType { get; set; }
    public string? Reason { get; set; }
    public string? Notes { get; set; }
}

public class UpdateStatusRequest
{
    public string? Status { get; set; }
}

public class CreateMedicalRecordRequest
{
    public string? PetId { get; set; }
    public string? VeterinarianId { get; set; }
    public string? VisitDate { get; set; }
    public string? Complaints { get; set; }
    public string? Diagnosis { get; set; }
    public double? TemperatureC { get; set; }
    public double? WeightKg { get; set; }
    public int? HeartRateBpm { get; set; }
    public string? TreatmentPlan { get; set; }
    public List<PrescriptionItem>? Prescriptions { get; set; }
    public bool? CreateInvoice { get; set; }
    public decimal? ConsultationFeeRub { get; set; }
}

public class CreateVaccinationRequest
{
    public string? PetId { get; set; }
    public string? Kind { get; set; }
    public string? VaccineName { get; set; }
    public string? AdministeredDate { get; set; }
    public string? NextDueDate { get; set; }
    public string? BatchNumber { get; set; }
    public string? VeterinarianId { get; set; }
}

public class CreateMedicationRequest
{
    public string? Name { get; set; }
    public string? ActiveIngredient { get; set; }
    public string? Manufacturer { get; set; }
    public string? Category { get; set; }
    public string? DosageForm { get; set; }
    public string? Unit { get; set; }
    public int? StockQty { get; set; }
    public int? MinThreshold { get; set; }
    public string? StorageCondition { get; set; }
    public string? BatchNumber { get; set; }
    public bool? PrescriptionRequired { get; set; }
    public string? ExpiryDate { get; set; }
    public decimal? UnitPriceRub { get; set; }
}

public class AdjustStockRequest
{
    public int? Delta { get; set; }
}

public class CreateLabTestRequest
{
    public string? PetId { get; set; }
    public string? VeterinarianId { get; set; }
    public string? TestType { get; set; }
    public string? SampleType { get; set; }
    public string? ResultSummary { get; set; }
}

public class UpdateLabTestRequest
{
    public string? Status { get; set; }
    public string? ResultSummary { get; set; }
    public bool? IsAbnormal { get; set; }
}

public class CreateInpatientTaskRequest
{
    public string? PetId { get; set; }
    public string? Time { get; set; }
    public string? Procedure { get; set; }
    public string? Notes { get; set; }
}

public class CreateInvoiceRequest
{
    public string? OwnerId { get; set; }
    public string? PetId { get; set; }
    public string? Title { get; set; }
    public decimal? AmountRub { get; set; }
}

public class EntitySummaryItem
{
    public string Id { get; set; } = "";
    public string Category { get; set; } = "";
    public string Summary { get; set; } = "";
}

public class PetCareSummaryItem
{
    public string PetId { get; set; } = "";
    public string PetName { get; set; } = "";
    public string Species { get; set; } = "";
    public string SpeciesGroup { get; set; } = "";
    public int CheckupIntervalDays { get; set; }
    public decimal RecommendedFeeRub { get; set; }
    public string Advice { get; set; } = "";
}

public class MedicalRecordResult
{
    public MedicalRecord Record { get; set; } = new();
    public Invoice? Invoice { get; set; }
    public ClinicState State { get; set; } = new();
}
