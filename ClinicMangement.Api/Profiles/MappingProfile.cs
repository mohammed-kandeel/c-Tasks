using AutoMapper;
using ClinicManagement.Api.DTOs.Clinics;
using ClinicManagement.Api.DTOs.Doctors;
using ClinicManagement.Api.Entities;
namespace ClinicManagement.Api.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        MapClinics();
        MapDoctor();
    }

    private void MapClinics()
    {
        CreateMap<Clinic, ClinicDto>();
        CreateMap<CreateClinicDto, Clinic>();
        CreateMap<UpdateClinicDto, Clinic>();
        CreateMap<UpdateClinicStatusDto, Clinic>();
    }
    private void MapDoctor()
    {
        CreateMap<Doctor, DoctorDto>()
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title.ToString()));
        CreateMap<CreateDoctorDto, Doctor>();
        CreateMap<UpdateDoctorDto, Doctor>();
    }
}