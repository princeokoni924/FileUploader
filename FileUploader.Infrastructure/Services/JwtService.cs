using FileUploader.Core.Contract;
using FileUploader.Core.Entities;
using FileUploader.Core.Entities.Appsetings;
using FileUploader.Core.ManuelMapping.Response;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FileUploader.Infrastructure.Services
{
    public class JwtService: IJwtService
    {
        private readonly JwtSetting _jwtSettings;
        public JwtService(IOptions<JwtSetting> jwtOptions)
        {
            _jwtSettings = jwtOptions.Value;
        }

        public async Task<TokenResponse> GenerateTokena(Users user)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub,user.Id .ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            };

            // endcode secret key
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken
                (
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(_jwtSettings.ExpiryInMinutes),
                signingCredentials: credentials
                );
            //return new JwtSecurityTokenHandler().WriteToken(token);
           var response = new TokenResponse
            {
               TokenKey = new JwtSecurityTokenHandler().WriteToken(token),
                Expiration = token.ValidTo.ToString()
            };
            return await  Task.FromResult(response);
        }
    }
}
