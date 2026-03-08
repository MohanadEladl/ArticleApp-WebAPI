using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using WebApplication1.Interfaces;
using WebApplication1.Models;

namespace WebApplication1.Service;

public class TokenService : ITokenService
{
    private readonly IConfiguration _config;
    private readonly SymmetricSecurityKey _key;
    private readonly UserManager<AccountUser> _userManager;
    private readonly RoleManager<IdentityRole<int>> _roleManager;
    
    public TokenService(IConfiguration config
        , UserManager<AccountUser> userManager
        , RoleManager<IdentityRole<int>> roleManager)
    {
        _config = config;
        _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:SigningKey"]));
        _userManager = userManager;
        _roleManager = roleManager;
    }
    
    public async Task<string> CreateToken(AccountUser accountUser)
    {
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Email, accountUser.Email),
            new Claim(JwtRegisteredClaimNames.GivenName, accountUser.UserName),
            new Claim(ClaimTypes.Sid, accountUser.Id.ToString())
        };

        var roles = await _userManager.GetRolesAsync(accountUser);
        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }
            
        var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha512Signature);
            
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.Now.AddDays(7),
            SigningCredentials = creds,
            Issuer = _config["Jwt:Issuer"],
            Audience = _config["Jwt:Audience"]
        };
            
        var tokenHandler = new JwtSecurityTokenHandler();
            
        var token = tokenHandler.CreateToken(tokenDescriptor);
            
        return tokenHandler.WriteToken(token);
    }
}