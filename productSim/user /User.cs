using System.ComponentModel.DataAnnotations;
public abstract class User
{   
    [Key]
    public string UserId { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }
    public UserRole Role { get; set; }

    public User ( string userId , string userName , string password , UserRole role)
    {
        UserId   = UserId;
        UserName = userName;
        Password = password ; 
        Role = role ; 
    }

        


}