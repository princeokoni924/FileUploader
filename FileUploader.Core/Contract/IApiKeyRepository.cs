using FileUploader.Core.Entities;

namespace FileUploader.Core.Contract
{
    public interface IApiKeyRepository
    {
        Task<ApiKey?> GetApiKeyAsync(string key);
        Task<ApiKey> CreateApiKeyAsync(Guid userId, DateTime? expiresAt = null);
        Task<bool> DeactivateApiKey(string key);
    }
}
