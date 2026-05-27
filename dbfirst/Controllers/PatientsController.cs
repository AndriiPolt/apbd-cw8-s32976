using dbfirst.DTOs;
using dbfirst.Exceptions;
using dbfirst.Services;
using Microsoft.AspNetCore.Mvc;

namespace dbfirst.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PatientsController : ControllerBase
{
    private readonly IDbService _dbService;

    public PatientsController(IDbService dbService)
    {
        _dbService = dbService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPatients([FromQuery] string? search)
    {
        var res = await _dbService.GetPatientsAsync(search);

        return Ok(res);
    }

    [Route("{pesel}/bedassignments")]
    [HttpPost]
    public async Task<IActionResult> AssignBed(string pesel, AssignBedDto assignBedDto)
    {
        try
        {
            await _dbService.AssignBedAsync(pesel, assignBedDto);

            return Created();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch (BadRequestException e)
        {
            return BadRequest(e.Message);
        }
    }
}