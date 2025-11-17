using FileUploader.Core.Contract;
using FileUploader.Core.Entities.Externals;
using FileUploader.Core.Exceptions;
using System.Net.Http.Json;

namespace FileUploader.Infrastructure.Services
{
    public class ExternalAuthService(IHttpClientFactory _clientFactory) : IExternalAuthService
    {
        public async Task<ExternalUserInfo> ValidateExternalTokenAsync(string provider, string Idtoken)
        {
            return provider.ToLower() switch
            {
                "google"=> await ValidateGoogleTokenAsync(Idtoken),
                "facebook" => await ValidateFacebookTokenAsync(Idtoken),
                _=> null!
            };
        }

        // Validate Google Token
        private async Task<ExternalUserInfo> ValidateGoogleTokenAsync(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                throw new CustomException("Token is missing");
            }
            // https://oauth2.googleapis.com/
            var client = _clientFactory.CreateClient();
          var response =await client.GetAsync($"https://oauth2.googleapis.com/tokeninfo?id_token={token}");
            if(!response.IsSuccessStatusCode)
            {
                throw new CustomException("Invalid Google credentials");
            }

            GoogleTokenPayload? payload;
            try
            {
                payload = await response.Content.ReadFromJsonAsync<GoogleTokenPayload>();
            }
            catch
            {
                throw new CustomException("Unable to parse Google token response");
            }
            if (payload == null || string.IsNullOrEmpty(payload.Email) || string.IsNullOrEmpty(payload.Sub))
            {
                throw new CustomException("Invalid Google token payload");
            }
            return new ExternalUserInfo
            {
                Provider = "Google",
                ProviderId = payload.Sub,
                Email = payload.Email,
                Name = payload.Name
            };
        }


        // Validate Facebook Token
        private async Task<ExternalUserInfo> ValidateFacebookTokenAsync(string accessToken)
        {
            var client = _clientFactory.CreateClient();
            var response = await client.GetAsync($"https://graph.facebook.com/me?fields=id,name,email&access_token={accessToken}");
            if(!response.IsSuccessStatusCode)
            {
                throw new CustomException("Invalid Facebook credentials");
            }
            var payload = await response.Content.ReadFromJsonAsync<FacebookUserPayload>();
            if(payload == null || string.IsNullOrEmpty(payload.Eamil) || string.IsNullOrEmpty(payload.Id))
            {
                throw new CustomException("Invalid Facebook token payload");
            }
            return new ExternalUserInfo
            {
                Provider = "Facebook",
                ProviderId = payload.Id,
                Email = payload.Eamil,
                Name = payload.Name
            };
        }

    }
}
