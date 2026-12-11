namespace GymManagement.ViewModels.Membership;

public class MembershipViewModel
{
    public int MemberId { get; set; }
    public string MemberName { get; set; } = default!;
    public int PlanId { get; set; }
    public string PlanName { get; set; } = default!;
    public DateTime StartDate{ get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = default!;

    //endDate - DateTime.Now => TotalDays
    //EndDate - DateTime.Now -- > remaining time as a time span
    //Convert the remaining time into days
    //(int) -- > convert the result into int
    //Max (e, .. ) -- > membership expired -- > replace negative numbers with 0
    public int RemainingDays => Math.Max(0, (int)Math.Ceiling((EndDate - DateTime.Now).TotalDays));
}
