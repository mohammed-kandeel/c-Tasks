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
    private readonly IMembershipRepository _membershipRepository;
    private readonly IAttachmentService _attachmentService;
    private const string PhotosFolder = "MemberPictures";
    //ctor
    public MemberService(
        IMemberRepository memberRepository,
        IMapper mapper,
        IMembershipRepository membershipRepository,
        IAttachmentService attachmentService
        )
    {
        _memberRepository = memberRepository;
        _mapper = mapper;
        _membershipRepository = membershipRepository;
        _attachmentService = attachmentService;
    }

    
    //meths
    public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
    {
        var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16);

        if (!isOldEnough)
            return false;

        if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone || m.Email == model.Email, ct))
            return false;

        await using var photoStream = model.PhotoFile.OpenReadStream();
        var photo = await _attachmentService.UploadAsync(photoStream, model.PhotoFile.FileName, PhotosFolder, ct);
        if (string.IsNullOrEmpty(photo))
            return false;

        var member = _mapper.Map<Member>(model);
        member.Photo = photo; //name of photo

        var result = await _memberRepository.AddAsync(member, ct) > 0;
        if (!result)//adding to db failed [rollback --> delete the uploaded img]
            _attachmentService.Delete(photo, PhotosFolder);
        return true;
    }
    public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
    {
        var members = await _memberRepository.GetAllAsync(ct);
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
        var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, tracking: true, ct: ct);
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
    public async Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default)
    {
        var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, ct: ct);
        if (member is null)
            return false;

        if (await _membershipRepository.AnyAsync(m => m.MemberId == memberId && m.EndDate > DateTime.Now, ct))
            return false;

        var result = await _memberRepository.DeleteAsync(member, ct) > 0;
        if (result && member.Photo is not null)
            _attachmentService.Delete(member.Photo, PhotosFolder);

        return result;
    }

    public async Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default)
    {
        return await _memberRepository.GetPhotoAsync(memberId, ct);
    }


}
