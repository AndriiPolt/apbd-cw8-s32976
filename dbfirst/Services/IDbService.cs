using dbfirst.DTOs;

namespace dbfirst.Services;

public interface IDbService
{
    Task<IEnumerable<GetPatientDto>> GetPatientsAsync(string? search);
    Task AssignBedAsync(string pesel, AssignBedDto assignBedDto);
}