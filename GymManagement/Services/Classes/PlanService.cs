using AutoMapper;
using GymManagement.Repositories.Interfaces;
using GymManagement.Services.Interfaces;
using GymManagement.ViewModels.Plan;
namespace GymManagement.Services.Classes;

public class PlanService : IPlanService
{
    private readonly IplanRepositiory _planRepositiory;
    private readonly IMemberShipRepositiory _memberShipRepositiory;
    private readonly IMapper _mapper;

    public PlanService(IplanRepositiory planRepositiory, IMemberShipRepositiory memberShipRepositiory,IMapper mapper)
    {
        _planRepositiory = planRepositiory;
        _memberShipRepositiory = memberShipRepositiory;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct)
    {
        var plans = await _planRepositiory.GetAllAsync(ct);
        return _mapper.Map<IEnumerable<PlanViewModel>>(plans);
        //return plans.Select(p => new PlanViewModel()
        //{
        //    Id = p.Id,
        //    Description = p.Description,
        //    DurationDays = p.DurationDays,
        //    Name = p.Name,
        //    IsActive = p.IsActive,
        //    Price = p.Price
        //}).OrderBy(p => p.DurationDays);
    }
    public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct)
    {
        if (id <= 0)
            return null;

        var plan = await _planRepositiory.GetPlanByIdAsync(id, ct);

        if (plan is null || !plan.IsActive)
            return null;

        if (await HasCurrentMembershipsAsync(id, ct))
            return null;
        return _mapper.Map<UpdatePlanViewModel>(plan);

        //return new UpdatePlanViewModel()
        //{
        //    PlanName = plan.Name,
        //    Price = plan.Price,
        //    Description = plan.Description,
        //    DurationDays = plan.DurationDays
        //};

    }
    public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct)
    {
        if (id <= 0)
            return false;

        var plan = await _planRepositiory.GetPlanByIdAsync(id, ct);
        if (plan is null || !plan.IsActive)
            return false;

        if (await HasCurrentMembershipsAsync(id, ct))
            return false;

         _mapper.Map(model,plan);

        return await _planRepositiory.UpdateAsync(ct) > 0;

        //plan.Name = model.PlanName;
        //plan.Price = model.Price;
        //plan.Description = model.Description;
        //plan.DurationDays = model.DurationDays;
        //plan.UpdatedAt = DateTime.Now;
    }
    public async Task<bool> ToggleStatusAsync(int id, CancellationToken ct)
    {
        var plan = await _planRepositiory.GetPlanByIdAsync(id, ct);
        if (plan is null || (plan.IsActive && await HasCurrentMembershipsAsync(id, ct)))
            return false;

        plan.IsActive = !plan.IsActive;
        plan.UpdatedAt = DateTime.Now;

        return await _planRepositiory.UpdateAsync(ct) > 0;
    }
    private async Task<bool> HasCurrentMembershipsAsync(int planId, CancellationToken ct)
    {
        return await _memberShipRepositiory.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);
    }
}
