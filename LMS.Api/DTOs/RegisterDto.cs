namespace LMS.Api.DTOs;
public class RegisterDto{
    public String Name{get; set;} = string.Empty;
    public String Email{get; set;} = string.Empty;
    public String Password{get; set;} = string.Empty;
    public string Role{get; set;} = string.Empty;
}