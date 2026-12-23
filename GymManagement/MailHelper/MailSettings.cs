namespace GymManagement.MailHelper;

public class MailSettings
{
    public string Email { get; set; } = default!; // sender
    public string DisplayName { get; set; } = default!; // Route Gym
    public string Password { get; set; } = default!; // App Password    
    /*
    Gmail -- > smtp.gmail.com
    Outlook --- > smtp.office465.com
    */
    public string Host { get; set; } = default!;

    //Communication end point on the server
    /*
      port 25 --> Traditional SMTP [Server to server] [Not used in website sending emails]

      Port 465 --> implict TLS [SSL / TLS]
      
      Port 587 --> SMTP With TLS
     */
    public int Port { get; set; }
}
