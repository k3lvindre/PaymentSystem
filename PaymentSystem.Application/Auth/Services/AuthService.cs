using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using PaymentSystem.Application.Common.Exceptions;
using PaymentSystem.Application.Common.Models;
using System.Text;

namespace PaymentSystem.Application.Auth.Services
{
    public class AuthService(IConfiguration configuration) : IAuthService
    {
        private readonly IConfiguration _configuration = configuration;

        public string GenerateToken()
            => new JsonWebTokenHandler().CreateToken(CreateSecurityTokenDescription());

        private SymmetricSecurityKey SecurityKey()
            => new(Encoding.UTF8.GetBytes(_configuration["JwtToken:SecretKey"]!));

        private SecurityTokenDescriptor CreateSecurityTokenDescription()
        {
            var expiration = Convert.ToInt32(_configuration["JwtToken:ExpiryInMinutes"]);

            var signingCred = new SigningCredentials(SecurityKey(),
                SecurityAlgorithms.HmacSha256);

            return new SecurityTokenDescriptor
            {
                SigningCredentials = signingCred,
                Expires = DateTime.UtcNow.AddMinutes(Convert.ToInt32(expiration))
            };
        }

        public async Task<bool> ValidateTokenAsync(string token)
        {
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = SecurityKey(),
                ValidateIssuer = false, // Change if needed
                ValidateAudience = false, // Change if needed
                ValidateLifetime = true // Change if needed
            };

            var result = await new JsonWebTokenHandler().ValidateTokenAsync(token, validationParameters);
            if (!result.IsValid) throw new UnauthorizedException(new ErrorResponseDto { Message = "Unauthorized." });

            return true;
        }
    }
}
