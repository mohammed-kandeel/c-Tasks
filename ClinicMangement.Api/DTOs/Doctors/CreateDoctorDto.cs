using ClinicManagement.Api.Entities.Enum;
namespace ClinicManagement.Api.DTOs.Doctors;

public class CreateDoctorDto
{
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public DoctorRank Title { get; set; } 
    public DateTime YearsOfExperience { get; set; }
    public int ClinicId { get; set; }
}
