using FileUploader.Core.Contract;
using FileUploader.Core.Dtos.ExternalLogin;
using FileUploader.Core.Dtos.UsersDto;
using Microsoft.AspNetCore.Mvc;

namespace FileUploader.Api.Controllers
{
    public class UserController(IAppUserService _user):BaseController
    {
        [HttpPost("register-user")]
        public IActionResult CreateUser(UserCreateDto dto)
        {
            
                var newUser = _user.RegisterUserAsync(dto);
                return Ok(new
                {
                    message = $"User with email: {dto.Email} and name: {dto.Name} created successfully",
                    newUser
                });
            
            
        }

        [HttpPost("login")]
        public IActionResult LoginUser(LoginDto dto)
        {
            var user = _user.LoginAsync(dto);
            
            return Ok(new
            {
                message = "User logged in successfully",
                user
            });
        }

        [HttpPost("external-login")]
        public async Task<IActionResult> ExternalLogin([FromBody] ExternalLoginDto dto)
        {
            var tokenResponse = await _user.ExternalLoginAsync(dto);
            return Ok(tokenResponse);
        }
        //[HttpPost("{userId}/apiKey/assign")]
        //public async Task<IActionResult> AssignApiKeyToUser(Guid userId, DateTime? expiresAt = null)
        //{
        //    var apiKey = await _api.CreateApiKeyAsync(userId, expiresAt);
        //    return Ok(new
        //    {
        //        message = "API Key created successfully",
        //        apiKey.Key,
        //        apiKey.ExpiredDate,
        //        apiKey.IsActive
        //    });
        //}
    }
}
