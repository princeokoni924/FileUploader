using FileUploader.Core.Contract;
using FileUploader.Core.Contract.FactoryService;
using FileUploader.Core.Entities;
using FileUploader.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FileUploader.Infrastructure.Services
{
    public class ApiKeyRepository (DataPersistenceDbContxt _ctxt, IFactoryService _factory): IApiKeyRepository
    {
        public async Task<ApiKey> CreateApiKeyAsync(Guid userId, DateTime? expiresAt = null)
        {
            var apiKey = new ApiKey
            {
               Key = string.Concat(userId, Guid.NewGuid().ToString("N").Substring(0,20)),
               UserId =  userId,// await _ctxt.Users.FirstOrDefaultAsync(u=>u.Id == userId),
                ExpiredDate = expiresAt,
                IsActive = true
            };
              var repository =  _factory.GetRepositoryService<ApiKey>();
            var save = await repository.AddAsync(apiKey);
            return save;
        }

        public async Task<bool> DeactivateApiKey(string key)
        {
            var getKey = await _ctxt.ApiKeys.FirstOrDefaultAsync(a=>a.Key == key);  
            if(getKey == null) 
                return false;
            getKey.IsActive = false;
           await _ctxt.SaveChangesAsync();
            return true;
        }

        public async Task<ApiKey?> GetApiKeyAsync(string key)
        {
         return await _ctxt.ApiKeys.FirstOrDefaultAsync(a => a.Key == key & a.IsActive);
        }
    }
}
