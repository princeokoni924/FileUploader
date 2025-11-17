using FileUploader.Core.Dtos.ExternalLogin;
using FileUploader.Core.Dtos.UsersDto;
using FileUploader.Core.Entities;
using FileUploader.Core.ManuelMapping.Response;

namespace FileUploader.Core.Contract
{
    public interface IAppUserService
    {
        Task<Users> GetUserByEmailAsync(string email);
        Task<TokenResponse> LoginAsync(LoginDto login);
        Task<ResponseServiceDto> RegisterUserAsync(UserCreateDto dto);
        Task<TokenResponse> ExternalLoginAsync(ExternalLoginDto external);
        Task<Users?> GetByProviderAsync(string provider, string providerId);
    }
}
