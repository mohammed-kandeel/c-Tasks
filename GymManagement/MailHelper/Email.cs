namespace GymManagement.MailHelper;

public class Email  // user defined data type [Email -- > To , subject , body]
{
    public string To { get; set; } = default!;
    public string Subject { get; set; } = default!;
    public string Body { get; set; } = default!;// html
}
