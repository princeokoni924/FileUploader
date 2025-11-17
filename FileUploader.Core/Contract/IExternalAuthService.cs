using FileUploader.Core.Entities.Externals;

namespace FileUploader.Core.Contract
{
    public interface IExternalAuthService
    {
        Task<ExternalUserInfo> ValidateExternalTokenAsync(string provider, string token);
    }
}
