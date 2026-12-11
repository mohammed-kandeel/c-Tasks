using AutoMapper;
using GymManagement.Entities;
using GymManagement.ViewModels.Member;
using GymManagement.ViewModels.Membership;
using GymManagement.ViewModels.Plan;
namespace GymManagement.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        MapPlan();
        MapMember();
        MapMemberShip();
    }

    private void MapMember()
    {
        #region Info

        //AutoMap peri maps properties with matching names automatically

        //CreateMap<Member, MemberViewModel>().ReverseMap();
        // xx CreateMap<MemberViewModel,Member>();
        // use  CreateMap<Member, MemberViewModel>().ReverseMap();  to map both ways
        // ReverseMap(): Creates a reverse mapping automatically, allowing mapping in both directions.
        // Member -> MemberViewModel and MemberViewModel -> Member.
        // Instead of creating two separate CreateMap() configurations, use ReverseMap().

        //CreateMap<Member, MemberViewModel>(MemberList.Destination);
        //CreateMap<Member, MemberViewModel>(MemberList.Source);
        //CreateMap<Member, MemberViewModel>(MemberList.None);

        // MemberList.Destination: Validates that all destination properties have a mapping.
        // MemberList.Source: Validates that all source properties are mapped to the destination.
        // MemberList.None: Disables mapping validation for both source and destination.
        #endregion

        CreateMap<Member, MemberViewModel>()
            .ForMember(dest => dest.Gender,
            options => options.MapFrom(src => src.Gender.ToString()));

        /*
            Gender = MemberViewModel.Gender.ToString(),

            DateOfBirth = MemberViewModel.DateOfBirth.ToString("dd/MM/yyyy"),
        
            Address = $"{MemberViewModel.Address.BuildingNumber} - {MemberViewModel.Address.Street} - {MemberViewModel.Address.City}",
            
            PlanName = MemberViewModel.MemberSubscriptions.FirstOrDefault()?.Plan.Name,
            
            Membershipstatus = membership is null ? null :
                (membership.StartDate <= DateTime.Now ? "Active" : "Upcoming"),

            MembershipStartDate = membership?.StartDate.ToString("dd/MM/yyyy") , 

            MembershipEndDate = membership?.EndDate.ToString("dd/MM/yyyy") 
         */
        CreateMap<Member, MemberDetailsViewModel>()
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
            .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
            .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.MemberSubscriptions.Select(ms => ms.Plan.Name).FirstOrDefault()))

            .ForMember(dest => dest.MembershipStartDate,
                opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().StartDate.ToShortDateString() : null))

            .ForMember(dest => dest.MembershipEndDate,
                opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().EndDate.ToShortDateString() : null))

            .ForMember(dest => dest.Membershipstatus, opt => opt.Ignore());

        CreateMap<CreateMemberViewModel, Member>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
            {
                City = src.City,
                Street = src.Street,
                BuildingNumber = src.BuildingNumber
            }));

        CreateMap<Member, UpdateMemberViewModel>()
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
            .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
            .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber));


        //Member.Address.City [destination has complex / nested properties]
        CreateMap<UpdateMemberViewModel, Member>()
            .ForMember(dest => dest.Name, opt => opt.Ignore())
            .AfterMap((src, dest) =>
            {
                dest.Address.City = src.City;
                dest.Address.Street = src.Street;
                dest.Address.BuildingNumber = src.BuildingNumber;
                dest.UpdatedAt = DateTime.Now;
            });

        //CreateMap<UpdateMemberViewModel, Member>()
        //    .ForMember(dest => dest.Name, opt => opt.Ignore())
        //    .ForPath(dest => dest.Address.City, opt => opt.MapFrom(src => src.City))
        //    .ForPath(dest => dest.Address.Street, opt => opt.MapFrom(src => src.Street));
    }
    private void MapPlan()
    {
        CreateMap<Plan, PlanViewModel>();
        CreateMap<Plan, UpdatePlanViewModel>()
            .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Name)).ReverseMap();
    }

    private void MapMemberShip()
    {
        CreateMap<Membership, MembershipViewModel>()
            .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Plan.Name))
            .ForMember(d => d.MemberName, o => o.MapFrom(s => s.Member.Name));
        /*
         if the property name = object name + property name
         (Member + Name = MemberName) , AutoMapper flattens to it automatically
         Flattening only works from a. nested source to a flat destiantion
        */


        CreateMap<Plan, PlanSelectListViewModel>();
        CreateMap<Member, MemberSelectListViewModel>();
    }

}
