using Kolos_Szablon.DTOs;

namespace Kolos_Szablon.Services;

public interface IPatientService
{
    Task<List<PatientGetDto>> GetPatientsAsync(string? search);
    
    Task AssignBedAsync(string pesel, CreateBedAssignmentDto dto);
}