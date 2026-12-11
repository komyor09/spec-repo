using Microsoft.AspNetCore.Mvc;
using VetMed.Api.Models;
using VetMed.Api.Services;

namespace VetMed.Api.Controllers;

// Общий базовый контроллер с доступом к ClinicService.
// Обработка ошибок централизована в ApiExceptionMiddleware и настройках [ApiController].
public abstract class BaseClinicController : ControllerBase
{
    protected readonly ClinicService _service;

    protected BaseClinicController(ClinicService service)
    {
        _service = service;
    }

    protected IActionResult Run(Func<IActionResult> action) => action();
}

[ApiController]
[Route("api/clinic")]
public class ClinicController : BaseClinicController
{
    public ClinicController(ClinicService service) : base(service) { }

    [HttpGet("state")]
    public IActionResult GetState() => Run(() => Ok(_service.GetState()));

    [HttpPost("reset")]
    public IActionResult ResetState() => Run(() => Ok(_service.ResetState()));

    [HttpGet("oop-summary")]
    public IActionResult GetOopSummary() => Run(() => Ok(_service.GetOopSummary()));

    [HttpGet("care-protocols")]
    public IActionResult GetCareProtocols() => Run(() => Ok(_service.GetCareProtocols()));
}

[ApiController]
[Route("api/owners")]
public class OwnersController : BaseClinicController
{
    public OwnersController(ClinicService service) : base(service) { }

    [HttpPost]
    public IActionResult Create([FromBody] CreateOwnerRequest req) => Run(() =>
    {
        var owner = _service.CreateOwner(req, out var state);
        return StatusCode(201, new { owner, state });
    });
}

[ApiController]
[Route("api/patients")]
public class PatientsController : BaseClinicController
{
    public PatientsController(ClinicService service) : base(service) { }

    [HttpPost]
    public IActionResult Create([FromBody] CreatePatientRequest req) => Run(() =>
    {
        var pet = _service.CreatePet(req, out var state);
        return StatusCode(201, new { pet, state });
    });

    [HttpPatch("{id}")]
    public IActionResult Update(string id, [FromBody] UpdatePatientRequest req) => Run(() =>
    {
        var pet = _service.UpdatePet(id, req, out var state);
        return Ok(new { pet, state });
    });
}

[ApiController]
[Route("api/appointments")]
public class AppointmentsController : BaseClinicController
{
    public AppointmentsController(ClinicService service) : base(service) { }

    [HttpPost]
    public IActionResult Create([FromBody] CreateAppointmentRequest req) => Run(() =>
    {
        var appointment = _service.CreateAppointment(req, out var state);
        return StatusCode(201, new { appointment, state });
    });

    [HttpPatch("{id}/status")]
    public IActionResult UpdateStatus(string id, [FromBody] UpdateStatusRequest req) => Run(() =>
    {
        var appointment = _service.UpdateAppointmentStatus(id, req.Status, out var state);
        return Ok(new { appointment, state });
    });
}

[ApiController]
[Route("api/medical-records")]
public class MedicalRecordsController : BaseClinicController
{
    public MedicalRecordsController(ClinicService service) : base(service) { }

    [HttpPost]
    public IActionResult Create([FromBody] CreateMedicalRecordRequest req) => Run(() =>
    {
        var res = _service.CreateMedicalRecord(req);
        if (res.Invoice != null)
        {
            return StatusCode(201, new { record = res.Record, invoice = res.Invoice, state = res.State });
        }
        return StatusCode(201, new { record = res.Record, state = res.State });
    });
}

[ApiController]
[Route("api/vaccinations")]
public class VaccinationsController : BaseClinicController
{
    public VaccinationsController(ClinicService service) : base(service) { }

    [HttpPost]
    public IActionResult Create([FromBody] CreateVaccinationRequest req) => Run(() =>
    {
        var vaccination = _service.CreateVaccination(req, out var state);
        return StatusCode(201, new { vaccination, state });
    });
}

[ApiController]
[Route("api/medications")]
public class MedicationsController : BaseClinicController
{
    public MedicationsController(ClinicService service) : base(service) { }

    [HttpPost]
    public IActionResult Create([FromBody] CreateMedicationRequest req) => Run(() =>
    {
        var medication = _service.CreateMedication(req, out var state);
        return StatusCode(201, new { medication, state });
    });

    [HttpPatch("{id}/stock")]
    public IActionResult AdjustStock(string id, [FromBody] AdjustStockRequest req) => Run(() =>
    {
        var medication = _service.AdjustMedicationStock(id, req.Delta ?? 0, out var state);
        return Ok(new { medication, state });
    });
}

[ApiController]
[Route("api/lab-tests")]
public class LabTestsController : BaseClinicController
{
    public LabTestsController(ClinicService service) : base(service) { }

    [HttpPost]
    public IActionResult Create([FromBody] CreateLabTestRequest req) => Run(() =>
    {
        var labTest = _service.CreateLabTest(req, out var state);
        return StatusCode(201, new { labTest, state });
    });

    [HttpPatch("{id}")]
    public IActionResult Update(string id, [FromBody] UpdateLabTestRequest req) => Run(() =>
    {
        var labTest = _service.UpdateLabTest(id, req, out var state);
        return Ok(new { labTest, state });
    });
}

[ApiController]
[Route("api/inpatient-tasks")]
public class InpatientTasksController : BaseClinicController
{
    public InpatientTasksController(ClinicService service) : base(service) { }

    [HttpPost]
    public IActionResult Create([FromBody] CreateInpatientTaskRequest req) => Run(() =>
    {
        var task = _service.CreateInpatientTask(req, out var state);
        return StatusCode(201, new { task, state });
    });

    [HttpPatch("{id}/toggle")]
    public IActionResult Toggle(string id) => Run(() =>
    {
        var task = _service.ToggleInpatientTask(id, out var state);
        return Ok(new { task, state });
    });
}

[ApiController]
[Route("api/invoices")]
public class InvoicesController : BaseClinicController
{
    public InvoicesController(ClinicService service) : base(service) { }

    [HttpPost]
    public IActionResult Create([FromBody] CreateInvoiceRequest req) => Run(() =>
    {
        var invoice = _service.CreateInvoice(req, out var state);
        return StatusCode(201, new { invoice, state });
    });

    [HttpPatch("{id}/status")]
    public IActionResult UpdateStatus(string id, [FromBody] UpdateStatusRequest req) => Run(() =>
    {
        var invoice = _service.UpdateInvoiceStatus(id, req.Status, out var state);
        return Ok(new { invoice, state });
    });
}
