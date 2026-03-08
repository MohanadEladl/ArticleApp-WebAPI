namespace WebApplication1.Dtos.UserDto;

public class NewUserAccountDto
{
    public string UserName { get; set; }

    public string Email { get; set; }

    public string Token { get; set; }
    
    public int Countdown { get; set; }
}