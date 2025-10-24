using AuthService.Domain.DomainModels;
using AuthService.Domain.Interfaces;
using AuthService.Shared.Dtos;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthService.ServiceLayer
{
    public class AutheService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly IConfiguration _configuration;

        public AutheService(IAuthRepository authRepository, IConfiguration configuration)
        {
            _authRepository = authRepository;
            _configuration = configuration;
        }

        public async Task<AuthResult> RegisterAsync(RegisterDto dto)
        {
            var user = new User { UserName = dto.UserName, FullName = dto.FullName };
            var result = await _authRepository.RegisterUserAsync(user, dto.Password);

            if (!result.Succeeded)
                return new AuthResult { Success = false, Error = string.Join(", ", result.Errors.Select(e => e.Description)) };

            var token = GenerateJwtToken(user);
            return new AuthResult { Success = true, Token = token };
        }

        public async Task<AuthResult> LoginAsync(LoginDto dto)
        {
            var user = await _authRepository.GetUserByNameAsync(dto.UserName);
            if (user == null) return new AuthResult { Success = false, Error = "User not found" };

            var isValid = await _authRepository.CheckPasswordAsync(user, dto.Password);
            if (!isValid) return new AuthResult { Success = false, Error = "Wrong password" };

            var token = GenerateJwtToken(user);
            return new AuthResult { Success = true, Token = token };
        }

        private string GenerateJwtToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:Secret"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
