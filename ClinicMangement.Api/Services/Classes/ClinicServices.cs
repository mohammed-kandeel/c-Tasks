using AutoMapper;
using ClinicManagement.Api.DTOs.Clinics;
using ClinicManagement.Api.Entities;
using ClinicManagement.Api.Exceptions;
using ClinicManagement.Api.Repositories.Interfaces;
using ClinicManagement.Api.Services.Interfaces;
namespace ClinicManagement.Api.Services.Classes;

public class ClinicServices : IClinicServices
{
    private readonly IGenericRepository<Clinic> _clinicRepository;
    private readonly IMapper _mapper;

    public ClinicServices(IGenericRepository<Clinic> clinicRepository, IMapper mapper)
    {
        _clinicRepository = clinicRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
    {
        var clinics = await _clinicRepository.GetAllAsync(ct);
        return _mapper.Map<IEnumerable<ClinicDto>>(clinics);
    }

    public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var clinic = await _clinicRepository.GetByIdAsync(id, ct);
        return _mapper.Map<ClinicDto>(clinic);
    }
    public async Task<ClinicDto> CreateAsync(CreateClinicDto dto, CancellationToken ct = default)
    {
        if (await _clinicRepository.AnyAsync(c => c.Name == dto.Name))
            throw new ConflictException($"Can not create clinic with duplicated name : {dto.Name}");

        var clinic = _mapper.Map<Clinic>(dto);
        await _clinicRepository.AddAsync(clinic, ct);
        return _mapper.Map<ClinicDto>(clinic);
    }

    public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct = default)
    {
        var clinic = await _clinicRepository.GetByIdAsync(id, ct);
        if (clinic is null) return false;
        
        if (await _clinicRepository.AnyAsync(c => c.Name == dto.Name && c.Id != id))
            throw new ConflictException($"Can not update clinic with duplicated name : {dto.Name}");

        _mapper.Map(dto, clinic);
        await _clinicRepository.UpdateAsync(clinic, ct);
        return true;
    }
    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var clinic = await _clinicRepository.GetByIdAsync(id, ct);
        if (clinic is null) return false;
        return await _clinicRepository.DeleteAsync(clinic, ct) > 0;
    }

    public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto dto, CancellationToken ct = default)
    {
        var clinic = await _clinicRepository.GetByIdAsync(id, ct);
        if (clinic is null) return false;
        _mapper.Map(dto, clinic);
        await _clinicRepository.UpdateAsync(clinic, ct);
        return true;
    }
}
