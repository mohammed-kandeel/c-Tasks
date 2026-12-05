using AutoMapper;
using GymManagement.Entities;
using GymManagement.Repositories.Interfaces;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Member;
namespace GymManagement.Services.Classes;

public class MemberService : IMemberService
{
    //fields
    private readonly IMemberRepository _memberRepository;
    private readonly IMapper _mapper;

    //ctor
    public MemberService(IMemberRepository memberRepository, IMapper mapper)
    {
        _memberRepository = memberRepository;
        _mapper = mapper;
    }

    //meths
    public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
    {
        var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16);

        if (!isOldEnough)
            return false;

        if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone || m.Email == model.Email, ct))
            return false;

        var member = _mapper.Map<Member>(model);
        return await _memberRepository.AddAsync(member, ct) > 0;
    }
    public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
    {
        var members = await _memberRepository.GetAllMembersAsync(ct);
        var viewModel = _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);
        //return members.Select(m => new MemberViewModel
        //{
        //    Id = m.Id,
        //    Name = m.Name,
        //    Email = m.Email,
        //    Phone = m.Phone,
        //    Gender = m.Gender.ToString()
        //});

        return viewModel;
    }
    public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct)
    {
        var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMembershipAsync(memberId, DateTime.Now, ct);
        if (member is null)
            return null;

        var viewModel = _mapper.Map<MemberDetailsViewModel>(member);

        var membership = member.MemberSubscriptions.FirstOrDefault();
        if (membership is not null)
            viewModel.Membershipstatus = membership.StartDate <= DateTime.Now ? "Active" : "Upcoming";

        return viewModel;
        //return new MemberDetailsViewModel
        //{
        //    Id = MemberViewModel.Id,
        //    Name = MemberViewModel.Name,
        //    Email = MemberViewModel.Email,
        //    Phone = MemberViewModel.Phone,
        //    Gender = MemberViewModel.Gender.ToString(),
        //    DateOfBirth = MemberViewModel.DateOfBirth.ToString("dd/MM/yyyy"),
        //    Address = $"{MemberViewModel.Address.BuildingNumber} - {MemberViewModel.Address.Street} - {MemberViewModel.Address.City}",
        //    PlanName = MemberViewModel.MemberSubscriptions.FirstOrDefault()?.Plan.Name,
        //    Membershipstatus = membership is null ? null :
        //        (membership.StartDate <= DateTime.Now ? "Active" : "Upcoming"),
        //    MembershipStartDate = membership?.StartDate.ToString("dd/MM/yyyy") , 
        //    MembershipEndDate = membership?.EndDate.ToString("dd/MM/yyyy") 
        //};
    }
    public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
    {
        var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, ct: ct);
        return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
    }
    public async Task<bool> UpdateDetailsMemberAsync(int memberId, UpdateMemberViewModel model, CancellationToken ct = default)
    {
        var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, ct: ct);
        if (member is null)
            return false;

        if (await _memberRepository.AnyAsync(m => m.Id != memberId && (m.Phone == model.Phone || m.Email == model.Email), ct))
            return false;

        //Map the new values from the vm into the existing member entity [Tracked entity]
        //_mapper.Map<UpdateMemberViewModel, Member>(model, member);
        _mapper.Map(model, member);

        //Create a new Member obj and map the vm data inside it
        //_mapper.Map<Member>(model);

        return await _memberRepository.UpdateAsync(ct) > 0;
    }
}
