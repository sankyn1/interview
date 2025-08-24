using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Interview.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Interview.WebApi.Controllers;

public record RegisterRequest(string Email, string Password, string FullName, string Role);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, DateTime ExpiresAt, string Email, string[] Roles);

[ApiController]
[Route("api/[controller]")]
public class AuthController(UserManager<ApplicationUser> userMgr,
                            SignInManager<ApplicationUser> signInMgr,
                            IConfiguration config) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req)
    {
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = req.Email,
            Email = req.Email,
            FullName = req.FullName,
            EmailConfirmed = true
        };
        var result = await userMgr.CreateAsync(user, req.Password);
        if (!result.Succeeded) return BadRequest(result.Errors);

        if (!string.IsNullOrWhiteSpace(req.Role))
            await userMgr.AddToRoleAsync(user, req.Role);

        return Ok(new { user.Email, req.Role });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var user = await userMgr.FindByEmailAsync(req.Email);
        if (user is null) return Unauthorized();

        var pass = await signInMgr.CheckPasswordSignInAsync(user, req.Password, false);
        if (!pass.Succeeded) return Unauthorized();

        var roles = await userMgr.GetRolesAsync(user);

        var jwt = BuildJwt(user, roles);
        return Ok(jwt);
    }

    private AuthResponse BuildJwt(ApplicationUser user, IList<string> roles)
    {
        var jwtSection = config.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email ?? ""),
            new(ClaimTypes.Name, user.Email ?? "")
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var expires = DateTime.UtcNow.AddMinutes(double.Parse(jwtSection["ExpiresMinutes"]!));
        var token = new JwtSecurityToken(
            issuer: jwtSection["Issuer"],
            audience: jwtSection["Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: creds);

        var tokenStr = new JwtSecurityTokenHandler().WriteToken(token);
        return new AuthResponse(tokenStr, expires, user.Email ?? "", roles.ToArray());
    }
}
