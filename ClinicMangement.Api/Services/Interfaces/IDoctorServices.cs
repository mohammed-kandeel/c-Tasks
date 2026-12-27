using ClinicManagement.Api.DTOs.Clinics;
using ClinicManagement.Api.DTOs.Doctors;

namespace ClinicManagement.Api.Services.Interfaces;

public interface IDoctorServices
{
    Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default);
    Task<DoctorDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
