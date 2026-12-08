using AutoMapper;
using GymManagement.Repositories.Interfaces;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.MemberShip;
namespace GymManagement.Services.Classes;

public class MemberShipService : IMemberShipService
{
    //fields
    private readonly IMemberShipRepositiory _memberShipRepositiory;
    private readonly IplanRepositiory _planRepositiory;
    private readonly IMemberRepository _memberRepository;
    private readonly IMapper _mapper;
    //ctor
    public MemberShipService(IMemberShipRepositiory memberShipRepositiory, IplanRepositiory planRepositiory, IMemberRepository memberRepository, IMapper mapper)
    {
        _memberShipRepositiory = memberShipRepositiory;
        _planRepositiory = planRepositiory;
        _memberRepository = memberRepository;
        _mapper = mapper;
    }
    //meths
    public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default)
    {
        var now = DateTime.Now;
        // get Active and upcoming memberships
        //var memberShips = await _memberShipRepositiory.GetAllMemberShipsWithMemberAndPlanAsync(m => m.EndDate >= now, ct);


        // get all memberships
        var memberShips = await _memberShipRepositiory.GetAllMemberShipsWithMemberAndPlanAsync(ct: ct);
        return _mapper.Map<IEnumerable<MemberShipViewModel>>(memberShips);

    }

    public async Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel model, CancellationToken ct = default)
    {
        //if (!await _memberRepository.AnyAsync(m => m.Id == model.MemberId, ct))
        //    return false;

        //var plan = await _planRepositiory.GetPlanByIdAsync(model.PlanId, ct);
        //if (plan is null || plan.IsActive == false)
        //    return false;

        //var now = DateTime.Now;
        //var startDate = model.StartDate ?? now;
        
        //if (startDate.Date < now.Date)
        //    return false;

        //var latestEndDate = await _memberShipRepositiory.GetLatestEndDateAsync(model.MemberId, now, ct);

        //if (latestEndDate.HasValue && startDate < latestEndDate.Value)
        //    startDate = latestEndDate.Value;

        //var enti

        throw new NotImplementedException();
    }

    public Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropdownAsync(CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropdownAsync(CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}
