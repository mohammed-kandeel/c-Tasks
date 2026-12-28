using AutoMapper;
using ClinicManagement.Api.DTOs.Patient;
using ClinicManagement.Api.Entities;
using ClinicManagement.Api.Exceptions;
using ClinicManagement.Api.Repositories.Interfaces;
using ClinicManagement.Api.Services.Interfaces;
namespace ClinicManagement.Api.Services.Classes;

public class PatientService : IPatientService
{
    private readonly IGenericRepository<Patient> _PatientRepository;
    private readonly IMapper _mapper;

    public PatientService(IGenericRepository<Patient> PatientRepository, IMapper mapper)
    {
        _PatientRepository = PatientRepository;
        _mapper = mapper;
    }
    public async Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default)
    {
        var patient = await _PatientRepository.GetAllAsync(ct);
        return _mapper.Map<IEnumerable<PatientDto>>(patient);
    }
    public async Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var patient = await _PatientRepository.GetByIdAsync(id, ct);
        return _mapper.Map<PatientDto>(patient);
    }
    public async Task<PatientDto> CreateAsync(CreatePatientDto dto, CancellationToken ct = default)
    {
        if (await _PatientRepository.AnyAsync(p => p.Phone == dto.Phone, ct))
            throw new ConflictException($"Can not create patient with duplicated phone : {dto.Phone}");

        var patient = _mapper.Map<Patient>(dto);
        await _PatientRepository.AddAsync(patient, ct);
        return _mapper.Map<PatientDto>(patient);
    }
    public async Task<bool> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct = default)
    {
        var patient = await _PatientRepository.GetByIdAsync(id, ct);
        if (patient is null) return false;

        if (await _PatientRepository.AnyAsync(p => p.Phone == dto.Phone && p.Id != id, ct))
        throw new ConflictException($"Can not update patient with duplicated phone : {dto.Phone}");

        _mapper.Map(dto, patient);
        return await _PatientRepository.UpdateAsync(patient, ct) > 0;
    }
    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var patient = await _PatientRepository.GetByIdAsync(id, ct);
        if (patient is null) return false;
        return await _PatientRepository.DeleteAsync(patient, ct) > 0;
    }
}
