namespace WebApplication1.Dtos.UserDto;

public class ResetPasswordDto
{
    public string Token { get; set; }
    public string Email { get; set; }
    public string NewPassword { get; set; }
}