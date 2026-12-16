using GymManagement.Entities.Enums;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace GymManagement.ViewModels.Member;

public class CreateMemberViewModel
{


    /*
    IFormFile : interface c#
    Represent a file uploaded by user and provides access to its info and content

    FileName -- > Get the original name of the uploaded file

    Length -- > Get the size in bytes

    ContentType -- > Get The MIME TYPE [image/jpeg , application/pdf]

    OpenReadStream () -- > Open a stream to read the uploaded file's content to read file byte by byte

    CopyToAsync() --> copies the uploaded file content to another stream
    
    */
    [Required(ErrorMessage ="Profile photo is required")]
    [DisplayName("Profile Photo")]
    public IFormFile PhotoFile { get; set; } = default!;

    [Required(ErrorMessage = "Name is requered")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contains letters and spaces")]
    public string Name { get; set; } = default!;

    [Required(ErrorMessage = "Email is requered")]
    [StringLength(100, ErrorMessage = "Email can not be longer than 100")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = default!;

    [Required(ErrorMessage = "Phone is requered")]
    [DataType(DataType.PhoneNumber)]
    [RegularExpression(@"^(010|011|012|015)\d{8}", ErrorMessage = "Phone number must be avalid egyptian mobile number")]
    public string Phone { get; set; } = default!;


    [Required(ErrorMessage = "Date Of Birth is requered")]
    [DataType(DataType.Date)]
    [DisplayName("Date of birth")]
    public DateOnly DateOfBirth { get; set; }

    [Required(ErrorMessage = "Gender is requered")]
    [EnumDataType(typeof(Gender), ErrorMessage = "Gender is requered [Female , Male]")]
    public Gender Gender { get; set; }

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
