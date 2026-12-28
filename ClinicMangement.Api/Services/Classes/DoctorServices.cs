using AutoMapper;
using ClinicManagement.Api.DTOs.Doctors;
using ClinicManagement.Api.Entities;
using ClinicManagement.Api.Exceptions;
using ClinicManagement.Api.Repositories.Interfaces;
using ClinicManagement.Api.Services.Interfaces;
namespace ClinicManagement.Api.Services.Classes;

public class DoctorServices : IDoctorServices
{
    private readonly IGenericRepository<Doctor> _doctorRepository;
    private readonly IMapper _mapper;

    public DoctorServices(IGenericRepository<Doctor> doctorRepository, IMapper mapper)
    {
        _doctorRepository = doctorRepository;
        _mapper = mapper;
    }
    public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
    {
        var doctors = await _doctorRepository.GetAllAsync(ct);
        return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
    }

    public async Task<DoctorDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var doctor = await _doctorRepository.GetByIdAsync(id, ct);
        return _mapper.Map<DoctorDto>(doctor);
    }

    public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
    {
        if (await _doctorRepository.AnyAsync((c => c.FullName == dto.FullName), ct))
            throw new ConflictException($"Can not create Doctor with duplicated name : {dto.FullName}");

        if (await _doctorRepository.AnyAsync((c => c.Email == dto.Email), ct))
            throw new ConflictException($"Can not create Doctor with duplicated email : {dto.Email}");

        if (await _doctorRepository.AnyAsync((c => c.Phone == dto.Phone), ct))
            throw new ConflictException($"Can not create Doctor with duplicated phone : {dto.Phone}");

        var doctor = _mapper.Map<Doctor>(dto);
        await _doctorRepository.AddAsync(doctor, ct);
        return _mapper.Map<DoctorDto>(doctor);
    }
    public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
    {
        var doctor = await _doctorRepository.GetByIdAsync(id, ct);
        if (doctor is null) return false;

        if (await _doctorRepository.AnyAsync((c => c.FullName == dto.FullName && c.Id != id), ct))
            throw new ConflictException($"Can not update Doctor with duplicated name : {dto.FullName}");

        if (await _doctorRepository.AnyAsync((c => c.Phone == dto.Phone && c.Id != id), ct))
            throw new ConflictException($"Can not update Doctor with duplicated phone : {dto.Phone}");

        if (await _doctorRepository.AnyAsync((c => c.Email == dto.Email && c.Id != id), ct))
            throw new ConflictException($"Can not update Doctor with duplicated email : {dto.Email}");

        _mapper.Map(dto, doctor);
        await _doctorRepository.UpdateAsync(doctor, ct);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var doctor = await _doctorRepository.GetByIdAsync(id, ct);
        if (doctor is null) return false;
        return await _doctorRepository.DeleteAsync(doctor, ct) > 0;
    }
}