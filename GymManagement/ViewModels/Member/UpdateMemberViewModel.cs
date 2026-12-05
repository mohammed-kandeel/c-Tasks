using GymManagement.Entities.Enums;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels.Member
{
    public class UpdateMemberViewModel
    {
        [ReadOnly(true)]
        public string ?Name { get; set; }

        [Required(ErrorMessage = "Email is requered")]
        [StringLength(100, ErrorMessage = "Email can not be longer than 100")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone is requered")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(010|011|012|015)\d{8}", ErrorMessage = "Phone number must be avalid egyptian mobile number")]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Bilding Number is required")]
        [Range(1, 9000, ErrorMessage = "Building Number be between 1 and 9000")]
        [DisplayName("Building No.")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street Number is required")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 150")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Street can only contains letters and spaces")]
        public string Street { get; set; } = default!;

        [Required(ErrorMessage = "City Number is required")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "City must be between 2 and 150")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contains letters and spaces")]
        public string City { get; set; } = default!;
    }
}
