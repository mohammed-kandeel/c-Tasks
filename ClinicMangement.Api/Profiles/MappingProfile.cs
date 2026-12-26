using AutoMapper;
using ClinicMangement.Api.DTOs.Clinics;
using ClinicMangement.Api.DTOs.Doctors;
using ClinicMangement.Api.Entities;
using ClinicMangement.Api.Entities.Enum;
namespace ClinicMangement.Api.Profiles;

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

        CreateMap<CreateDoctorDto, Doctor>()
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => Enum.Parse<DoctorRank>(src.Title, true)));

        CreateMap<UpdateDoctorDto, Doctor>()
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => Enum.Parse<DoctorRank>(src.Title, true)));
    }
}