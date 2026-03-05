using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PsyBook.Src.v1.Dtos;
using PsyBook.Src.v1.Services;

namespace PsyBook.Src.v1.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class PatientsController : ControllerBase
{
    private readonly PatientService _patientsService;

    public PatientsController(PatientService patientsService)
    {
        _patientsService = patientsService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        try
        {
            var res = await _patientsService.GetByUserAsync();
            return Ok(res);
        }
        catch (Exception ex)
        {
            return Problem();
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var patient = await _patientsService.GetByIdAsync(id);
        return patient is null ? NotFound() : Ok(patient);
    }

    [HttpPost]
    public async Task<ActionResult<PatientDTO>> Create(CreatePatientRequestDTO dto)
    {
        try
        {
            var res = await _patientsService.CreateAsync(dto);
            return Ok(res);
        }
        catch (Exception ex)
        {
            return Problem();
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePatientDTO req)
    {
        try
        {
            var ok = await _patientsService.UpdateAsync(id, req);
            return ok ? NoContent() : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var ok = await _patientsService.DeleteAsync(id);
        return ok ? NoContent() : NotFound();
    }
}
