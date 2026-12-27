using AutoMapper;
using ClinicManagement.Api.DTOs.Doctors;
using ClinicManagement.Api.Entities;
using ClinicManagement.Api.Repositories.Interfaces;
using ClinicManagement.Api.Services.Interfaces;
namespace ClinicManagement.Api.Services.Classes;

public class DoctorServices : IDoctorServices
{
    private readonly IGenericRepository<Doctor> _genericRepository;
    private readonly IMapper _mapper;

    public DoctorServices(IGenericRepository<Doctor> genericRepository, IMapper mapper)
    {
        _genericRepository = genericRepository;
        _mapper = mapper;
    }
    public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
    {
        var doctors = await _genericRepository.GetAllAsync(ct);
        return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
    }

    public async Task<DoctorDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var doctor = await _genericRepository.GetByIdAsync(id, ct);
        return _mapper.Map<DoctorDto>(doctor);
    }

    public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
    {
        // check for name duplication next session


        var doctor = _mapper.Map<Doctor>(dto);
        await _genericRepository.AddAsync(doctor, ct);
        return _mapper.Map<DoctorDto>(doctor);
    }
    public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
    {
        var doctor = await _genericRepository.GetByIdAsync(id, ct);
        if (doctor is null) return false;
        _mapper.Map(dto, doctor);
        await _genericRepository.UpdateAsync(doctor, ct);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var doctor = await _genericRepository.GetByIdAsync(id, ct);
        if (doctor is null) return false;
        return await _genericRepository.DeleteAsync(doctor, ct) > 0;
    }
}