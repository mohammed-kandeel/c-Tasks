namespace GymManagement.ViewModels.Member
{
    public class MemberDetailsViewModel : MemberViewModel
    {
        public string DateOfBirth { get; set; } = default!;
        public string Address { get; set; } = default!;
        public string? PlanName { get; set; } = default!;
        // Active - Upcoming
        public string? Membershipstatus { get; set; } = default!;
        public string? MembershipStartDate { get; set; } = default!;
        public string? MembershipEndDate { get; set; } = default!;

    }
}
