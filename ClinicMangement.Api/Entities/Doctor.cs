using ClinicManagement.Api.Entities.Enum;

namespace ClinicManagement.Api.Entities;

public class Doctor : BaseEntity
{
    public string FullName { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public string Email { get; set; } = default!;
    public DoctorRank Title { get; set; } = default!;
    public DateTime YearsOfExperience { get; set; }

    public int ClinicId { get; set; }
    public Clinic Clinic { get; set; } = default!;
}
