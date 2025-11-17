using FileUploader.Core.Entities;
using FileUploader.Core.ManuelMapping.Response;

namespace FileUploader.Core.Contract
{
    public interface IJwtService
    {
        Task<TokenResponse> GenerateTokena(Users user);
    }
}
