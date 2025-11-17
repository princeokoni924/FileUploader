using FileUploader.Core.Contract;
using FileUploader.Core.Contract.FactoryService;
using FileUploader.Core.Dtos.ExternalLogin;
using FileUploader.Core.Dtos.UsersDto;
using FileUploader.Core.Entities;
using FileUploader.Core.Entities.Externals;
using FileUploader.Core.Exceptions;
using FileUploader.Core.ManuelMapping.Response;
using FileUploader.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.CodeDom;
namespace FileUploader.Infrastructure.Services
{
    
    public class AppUserService (IFactoryService _factory,
        DataPersistenceDbContxt _ctxt,
        IApiKeyRepository _apiKey,
        IJwtService _tokenService,
        IExternalAuthService _auth): IAppUserService
    {
        //private readonly IApiKeyRepository _apiKey = apiKey;
        public async Task<Users> GetUserByEmailAsync(string email)
        {
            
                
              var getUserEmail =  await _ctxt.Users.Include(u => u.ApiKeys)
                .FirstOrDefaultAsync(u=>u.Email == email);
            
                return getUserEmail!;
           
        }

        public async Task<ResponseServiceDto> RegisterUserAsync(UserCreateDto dto)
        {
            var existingUser = await UserAlreadyExistAsync(dto.Email);
            if (existingUser != null)
            {
                throw new Exception($"User with {dto.Email} already exist");
            }

            // Check if user already exists
            //var existingUser = await _ctxt.Users
            //    .AsNoTracking()
            //    .FirstOrDefaultAsync(u => u.Email == dto.Email);

            //if (existingUser != null)
            //    throw new Exception($"User with {dto.Email} already exists");

            var user = new Users
            {
               
             Email = dto.Email,
             Name = dto.Name,
             Password = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };
            
            var repository = _factory.GetRepositoryService<Users>();
            var saveRecord = await repository.AddAsync(user);
            if(saveRecord != null)
            {
                // Assign an API key to the newly registered user
                await _apiKey.CreateApiKeyAsync(saveRecord.Id);
            }

            var mappedUserWithKey = await _ctxt.Users.Include(key => key.ApiKeys)
                .FirstOrDefaultAsync(id=>id.Id == saveRecord!.Id);
            return MapEntityToDto(mappedUserWithKey!);
        }

        private async Task<Users?> UserAlreadyExistAsync(string email)
        {
            return await _ctxt.Users.AsNoTracking()
                .FirstOrDefaultAsync(userEmail =>userEmail.Email == email);
            
        }

        private ResponseServiceDto MapEntityToDto(Users user)
        {
            var responseDto = new ResponseServiceDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                ApiKeys = []
            };
            foreach (var apiKey in user.ApiKeys)
            {
                var apiKeyDto = new ApiKeyDto
                {
                    Id = apiKey.Id,
                    Key = apiKey.Key
                };
                responseDto.ApiKeys.Add(apiKeyDto);
            }
            return responseDto;
        }

        public async Task<TokenResponse> LoginAsync(LoginDto login)
        {
            var user = await _ctxt.Users.FirstOrDefaultAsync(user => user.Email == login.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(login.Password, user.Password))
            {
              throw new CustomException("Invalid email or password");
            }
            return await _tokenService.GenerateTokena(user);
        }

        public async Task<TokenResponse> ExternalLoginAsync(ExternalLoginDto external)
        {
            ExternalUserInfo externalUser;
            try
            {
                externalUser = await _auth.ValidateExternalTokenAsync(external.Provider, external.IdToken);
            }
            catch (CustomException ex)
            {
                throw new CustomException($"login failed {ex.Message}");
            }
          
           if(external == null)
                throw new CustomException("Invalid Login Token");

           var user = await GetByProviderAsync(externalUser.Provider, externalUser.ProviderId);
            if(user == null && !string.IsNullOrEmpty(externalUser.Email))
            {
                user = await GetUserByEmailAsync(externalUser.Email);
                if (user != null)
                {
                    user.Provider = externalUser.Provider;
                    user.ProviderId = externalUser.ProviderId;
                    await _factory.GetRepositoryService<Users>()//.UpdateAsync(user);
                        .UpdateAsync(user);
                }
            }
            //  Create new user if none found
            if (user == null)
            {
                user = new Users
                {
                    Name = externalUser.Name,
                    Email = externalUser.Email,
                    Provider = externalUser.Provider,
                    ProviderId = externalUser.ProviderId
                };
                await _factory.GetRepositoryService<Users>().AddAsync(user);
            }

            //  Generate JWT
            var token = _tokenService.GenerateTokena(user);

            return await token;
        
        }

        public async Task<Users?> GetByProviderAsync(string provider, string providerId)
        {
            return await _ctxt.Users
                .FirstOrDefaultAsync(u => u.Provider == provider && u.ProviderId == providerId);
        }


        //public async Task AddAsync(Users user)
        //{
        //    _ctxt.Users.Add(user);
        //    await _ctxt.SaveChangesAsync();
        //}

        //public async Task UpdateAsync(Users user)
        //{
        //    _ctxt.Users.Update(user);
        //    await _ctxt.SaveChangesAsync();
        //}
        //private ResponseServiceDto MapEntityToDto(Users user)
        //{
        //    return new ResponseServiceDto
        //    {
        //        Id = user.Id,
        //        Name = user.Name,
        //        Email = user.Email,
        //        ApiKeys = user.ApiKeys.Select(a => new ApiKeyDto
        //        {

        //            Key = a.Key
        //        }).ToList()
        //    };
        //}
    }
}
