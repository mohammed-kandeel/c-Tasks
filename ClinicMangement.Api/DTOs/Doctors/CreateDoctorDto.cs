namespace ClinicMangement.Api.DTOs.Doctors;

public class CreateDoctorDto
{
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Title { get; set; } = null!;
    public DateTime YearsOfExperience { get; set; }
    public int ClinicId { get; set; }
}
