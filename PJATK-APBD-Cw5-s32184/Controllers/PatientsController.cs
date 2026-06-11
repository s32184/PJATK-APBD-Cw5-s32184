using Kolos_Szablon.DTOs;
using Kolos_Szablon.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Kolos_Szablon.Services;

namespace Kolos_Szablon.Controllers;

[ApiController]
[Route("api/patients")]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _service;

    public PatientsController(IPatientService service)
    {
        _service = service;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetPatients(
        [FromQuery] string? search)
    {
        var result = await _service.GetPatientsAsync(search);

        if (!result.Any())
        {
            return NotFound("No patients found");
        }

        return Ok(result);
    }
    
    [HttpPost("{pesel}/bedassignments")]
    public async Task<IActionResult> AssignBed(
        string pesel,
        CreateBedAssignmentDto dto)
    {
        try
        {
            await _service.AssignBedAsync(pesel, dto);

            return Created();
        }
        catch (NotFoundException  ex)
        {
            return NotFound(ex.Message);
        }
    }
}